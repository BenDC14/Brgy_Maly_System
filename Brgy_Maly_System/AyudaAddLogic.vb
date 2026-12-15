Imports MySql.Data.MySqlClient
Imports System.Collections.Generic

''' <summary>
''' Business logic for AyudaAdd_Form.
''' Handles database operations for adding, editing, loading, and searching ayuda programs.
''' </summary>
Public Class AyudaAddLogic

    ''' <summary>
    ''' Represents a resident shown in CLBTargetPeople for enlistment.
    ''' ToString() is what the CheckedListBox displays as the item label.
    ''' </summary>
    Public Class ResidentBeneficiaryItem
        Public Property ResidentId As Integer
        Public Property FullName As String
        Public Property LastAidTitle As String = ""
        Public Property LastAidType As String = ""
        Public Property LastAidDate As DateTime? = Nothing
        Public Property LastFoodAidDate As DateTime? = Nothing
        Public Property ShowFoodSixMonthFlag As Boolean = False

        Public ReadOnly Property ClaimedFoodWithinSixMonths As Boolean
            Get
                Return LastFoodAidDate.HasValue AndAlso LastFoodAidDate.Value.Date >= DateTime.Today.AddMonths(-6)
            End Get
        End Property

        Public Overrides Function ToString() As String
            Dim label As String
            If LastAidDate.HasValue Then
                Dim aidLabel As String = If(String.IsNullOrWhiteSpace(LastAidTitle), LastAidType, $"{LastAidTitle} - {LastAidType}")
                label = $"{FullName}  —  Last: {aidLabel} ({LastAidDate.Value:MMM dd, yyyy})"
            Else
                label = $"{FullName}  —  No prior ayuda"
            End If

            If ShowFoodSixMonthFlag AndAlso ClaimedFoodWithinSixMonths Then
                label &= $"  [Food Aid < 6 mos: {LastFoodAidDate.Value:MMM dd, yyyy}]"
            End If

            Return label
        End Function
    End Class

    ''' <summary>
    ''' Standard result object used by AddAyuda and UpdateAyuda.
    ''' </summary>
    Public Class AyudaResult
        Public Property IsSuccess As Boolean
        Public Property Message As String
        Public Property ErrorCode As Integer
        Public Property AidId As Integer

        Public Sub New()
            IsSuccess = False
            Message = ""
            ErrorCode = 0
            AidId = -1
        End Sub
    End Class

    ''' <summary>
    ''' Container for ayuda information from the form.
    ''' </summary>
    Public Class AyudaData
        Public Property AidId As Integer
        Public Property CategoryId As Integer
        Public Property source_agency As String
        Public Property program_title As String
        Public Property assistance_type As String
        Public Property provision_details As String
        Public Property max_slots As Integer
        Public Property start_date As Date
        Public Property end_date As Date
        Public Property is_active As Boolean
    End Class

    ' ── Category & Resident Loading ───────────────────────────────────────────────

    ''' <summary>
    ''' Loads all categories for cbcategories.
    ''' </summary>
    Public Function GetAllCategories() As DataTable
        Dim dataTable As New DataTable()
        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable
            Dim query As String = "SELECT CategoryId, Category FROM categories ORDER BY Category"
            Using cmd As New MySqlCommand(query, connection)
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dataTable)
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("GetAllCategories Error: " & ex.Message)
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_ayuda_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
        Return dataTable
    End Function

    ''' <summary>
    ''' Loads residents filtered by CategoryId for the beneficiary CLBTargetPeople,
    ''' including their latest claimed ayuda (across all types) and latest Food Assistance date.
    ''' If categoryId &lt;= 0, loads ALL active residents (no filter).
    ''' </summary>
    Public Function GetResidentsByCategoryForEnlistment(categoryId As Integer) As List(Of ResidentBeneficiaryItem)
        Dim list As New List(Of ResidentBeneficiaryItem)()
        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return list

            Dim historyByRes = LoadClaimHistoryByResident(connection)

            Dim query As String
            If categoryId > 0 Then
                query =
                    "SELECT DISTINCT r.ResidentID, " &
                    StreetNameLogic.SQL_RESIDENT_LN_FN_MN & " AS FullName " &
                    "FROM residents r " &
                    "INNER JOIN residentcategory rc ON r.ResidentId = rc.ResidentId " &
                    "WHERE rc.CategoryId = @CatId " &
                    "AND IFNULL(r.Is_Archived, 0) = 0 " &
                    "AND IFNULL(r.ResidentStatus, 'Active') = 'Active' " &
                    "ORDER BY r.LastName, r.FirstName, r.MiddleName"
            Else
                query =
                    "SELECT ResidentID, " &
                    StreetNameLogic.SQL_RESIDENT_LN_FN_MN.Replace("r.", "") & " AS FullName " &
                    "FROM residents " &
                    "WHERE IFNULL(Is_Archived, 0) = 0 " &
                    "AND IFNULL(ResidentStatus, 'Active') = 'Active' " &
                    "ORDER BY LastName, FirstName, MiddleName"
            End If

            Using cmd As New MySqlCommand(query, connection)
                If categoryId > 0 Then cmd.Parameters.AddWithValue("@CatId", categoryId)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        Dim resId As Integer = CInt(reader("ResidentID"))
                        Dim item As New ResidentBeneficiaryItem With {
                            .ResidentId = resId,
                            .FullName = reader("FullName").ToString().Trim()
                        }
                        If historyByRes.ContainsKey(resId) AndAlso historyByRes(resId).Count > 0 Then
                            Dim firstInfo = historyByRes(resId)(0)
                            item.LastAidTitle = firstInfo.Item2
                            item.LastAidType = firstInfo.Item3
                            item.LastAidDate = firstInfo.Item4
                            For Each h In historyByRes(resId)
                                If h.Item3.IndexOf("food", StringComparison.OrdinalIgnoreCase) >= 0 Then
                                    item.LastFoodAidDate = h.Item4
                                    Exit For
                                End If
                            Next
                        End If
                        list.Add(item)
                    End While
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("GetResidentsByCategoryForEnlistment Error: " & ex.Message)
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_ayuda_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
        Return list
    End Function

    ''' <summary>
    ''' Loads claim history rows keyed by ResidentId, sorted newest first.
    ''' Tuple fields: (AidId, ProgramTitle, AssistanceType, ClaimDate)
    ''' </summary>
    Private Function LoadClaimHistoryByResident(connection As MySqlConnection) As Dictionary(Of Integer, List(Of Tuple(Of Integer, String, String, DateTime)))
        Dim map As New Dictionary(Of Integer, List(Of Tuple(Of Integer, String, String, DateTime)))()
        Dim seenKeys As New HashSet(Of String)()

        Dim claimHistorySql As String =
            "SELECT c.ResidentId, c.AidId, c.program_title, c.assistance_type, c.claim_date " &
            "FROM (" &
            "    SELECT ra.ResidentId, ra.AidId, IFNULL(ba.program_title, '') AS program_title, IFNULL(ba.assistance_type, '') AS assistance_type, ra.AidDate AS claim_date " &
            "    FROM residentaid ra " &
            "    INNER JOIN barangayaid ba ON ra.AidId = ba.AidId " &
            "    WHERE IFNULL(ra.Is_Archived, 0) = 0 " &
            "    UNION ALL " &
            "    SELECT ar.ResidentID AS ResidentId, ar.AidId, IFNULL(ba.program_title, '') AS program_title, IFNULL(ba.assistance_type, '') AS assistance_type, IFNULL(ar.ProcessedDate, ba.end_date) AS claim_date " &
            "    FROM ayudarecordings ar " &
            "    INNER JOIN barangayaid ba ON ar.AidId = ba.AidId " &
            "    WHERE LOWER(ar.Status) IN ('claimed', 'received') " &
            ") c " &
            "ORDER BY c.claim_date DESC, c.AidId DESC"

        Using histCmd As New MySqlCommand(claimHistorySql, connection)
            Using rdr As MySqlDataReader = histCmd.ExecuteReader()
                While rdr.Read()
                    Dim resId As Integer = Convert.ToInt32(rdr("ResidentId"))
                    Dim aidId As Integer = If(IsDBNull(rdr("AidId")), 0, Convert.ToInt32(rdr("AidId")))
                    Dim title As String = rdr("program_title").ToString().Trim()
                    Dim aidType As String = rdr("assistance_type").ToString().Trim()
                    Dim claimDate As DateTime = If(IsDBNull(rdr("claim_date")), DateTime.MinValue, Convert.ToDateTime(rdr("claim_date")))
                    If claimDate = DateTime.MinValue Then Continue While

                    Dim dedupKey As String = resId.ToString() & ":" & aidId.ToString() & ":" & claimDate.ToString("yyyy-MM-dd")
                    If seenKeys.Contains(dedupKey) Then Continue While
                    seenKeys.Add(dedupKey)

                    If Not map.ContainsKey(resId) Then
                        map(resId) = New List(Of Tuple(Of Integer, String, String, DateTime))()
                    End If
                    map(resId).Add(Tuple.Create(aidId, title, aidType, claimDate))
                End While
            End Using
        End Using
        Return map
    End Function

    ''' <summary>
    ''' Loads active residents for the redesigned bottom DataGridView with Address, Contact #,
    ''' Last Ayuda 1, Last Ayuda 2, sorted: No Prior Ayuda first (alphabetical LN, FN MN),
    ''' then residents with prior ayuda (alphabetical LN, FN MN).
    ''' </summary>
    Public Function GetBeneficiariesWithHistory(categoryId As Integer,
                                                Optional aidId As Integer = -1,
                                                Optional searchTerm As String = "") As DataTable
        Dim dt As New DataTable()
        dt.Columns.Add("Selected", GetType(Boolean))
        dt.Columns.Add("ResidentId", GetType(Integer))
        dt.Columns.Add("FullName", GetType(String))
        dt.Columns.Add("Address", GetType(String))
        dt.Columns.Add("ContactNumber", GetType(String))
        dt.Columns.Add("LastAyuda1", GetType(String))
        dt.Columns.Add("LastAyuda2", GetType(String))
        dt.Columns.Add("PriorCount", GetType(Integer))
        dt.Columns.Add("LastFoodAidDate", GetType(Object))
        dt.Columns.Add("LastSort", GetType(String))
        dt.Columns.Add("FirstSort", GetType(String))
        dt.Columns.Add("MidSort", GetType(String))

        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dt

            Dim historyByRes = LoadClaimHistoryByResident(connection)

            Dim whereCat As String = If(categoryId > 0,
                "INNER JOIN residentcategory rc ON r.ResidentId = rc.ResidentId ", "")
            Dim catClause As String = If(categoryId > 0, "AND rc.CategoryId = @CatId ", "")
            Dim searchClause As String = ""
            If Not String.IsNullOrWhiteSpace(searchTerm) Then
                searchClause =
                    "AND (r.FirstName LIKE @Search OR r.LastName LIKE @Search OR IFNULL(r.MiddleName, '') LIKE @Search " &
                    "OR CONCAT(r.LastName, ', ', r.FirstName) LIKE @Search OR IFNULL(r.ContactNumber, '') LIKE @Search " &
                    "OR IFNULL(a.StreetName, '') LIKE @Search OR IFNULL(a.HouseNumber, '') LIKE @Search) "
            End If

            Dim query As String =
                "SELECT DISTINCT r.ResidentId, r.LastName, r.FirstName, IFNULL(r.MiddleName, '') AS MiddleName, " &
                StreetNameLogic.SQL_RESIDENT_LN_FN_MN & " AS FullName, " &
                "IFNULL(NULLIF(" & StreetNameLogic.SQL_FULL_ADDRESS_EXPR & ", ''), 'N/A') AS Address, " &
                "IFNULL(NULLIF(r.ContactNumber, ''), 'N/A') AS ContactNumber " &
                "FROM residents r " &
                whereCat &
                "LEFT JOIN household h ON r.HouseholdId = h.HouseholdID " &
                "LEFT JOIN address a ON h.AddressID = a.AddressID " &
                "WHERE IFNULL(r.Is_Archived, 0) = 0 " &
                "AND IFNULL(r.ResidentStatus, 'Active') = 'Active' " &
                catClause & searchClause &
                "ORDER BY r.LastName ASC, r.FirstName ASC, r.MiddleName ASC"

            Dim rawDt As New DataTable()
            Using cmd As New MySqlCommand(query, connection)
                If categoryId > 0 Then cmd.Parameters.AddWithValue("@CatId", categoryId)
                If Not String.IsNullOrWhiteSpace(searchTerm) Then
                    cmd.Parameters.AddWithValue("@Search", "%" & searchTerm.Trim() & "%")
                End If
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(rawDt)
                End Using
            End Using

            Dim noPriorRows As New List(Of DataRow)()
            Dim priorRows As New List(Of DataRow)()

            For Each src As DataRow In rawDt.Rows
                Dim resId As Integer = Convert.ToInt32(src("ResidentId"))
                Dim dst As DataRow = dt.NewRow()
                dst("Selected") = False
                dst("ResidentId") = resId
                dst("FullName") = src("FullName").ToString().Trim()
                dst("Address") = src("Address").ToString().Trim()
                dst("ContactNumber") = src("ContactNumber").ToString().Trim()
                dst("LastSort") = src("LastName").ToString()
                dst("FirstSort") = src("FirstName").ToString()
                dst("MidSort") = src("MiddleName").ToString()

                Dim last1 As String = "None"
                Dim last2 As String = "None"
                Dim priorCnt As Integer = 0
                Dim lastFood As Object = DBNull.Value

                If historyByRes.ContainsKey(resId) Then
                    Dim hist = historyByRes(resId)
                    priorCnt = hist.Count
                    If hist.Count >= 1 Then
                        Dim h1 = hist(0)
                        Dim lbl1 As String = If(String.IsNullOrWhiteSpace(h1.Item2), h1.Item3, h1.Item2)
                        last1 = $"{lbl1} ({h1.Item4:MMM dd, yyyy})"
                    End If
                    If hist.Count >= 2 Then
                        Dim h2 = hist(1)
                        Dim lbl2 As String = If(String.IsNullOrWhiteSpace(h2.Item2), h2.Item3, h2.Item2)
                        last2 = $"{lbl2} ({h2.Item4:MMM dd, yyyy})"
                    End If
                    For Each h In hist
                        If h.Item3.IndexOf("food", StringComparison.OrdinalIgnoreCase) >= 0 Then
                            lastFood = h.Item4
                            Exit For
                        End If
                    Next
                End If

                dst("LastAyuda1") = last1
                dst("LastAyuda2") = last2
                dst("PriorCount") = priorCnt
                dst("LastFoodAidDate") = lastFood

                If priorCnt = 0 Then
                    noPriorRows.Add(dst)
                Else
                    priorRows.Add(dst)
                End If
            Next

            For Each r In noPriorRows : dt.Rows.Add(r) : Next
            For Each r In priorRows : dt.Rows.Add(r) : Next

        Catch ex As Exception
            Debug.WriteLine("GetBeneficiariesWithHistory Error: " & ex.Message)
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_ayuda_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
        Return dt
    End Function

    ''' <summary>
    ''' Fetches selected beneficiaries (by explicit ID list or AidId) formatted for Print/Export.
    ''' Columns: ResidentId, FullName (LN, FN MN), Address, ContactNumber.
    ''' </summary>
    Public Function GetSelectedBeneficiariesForExport(Optional residentIds As List(Of Integer) = Nothing,
                                                      Optional aidId As Integer = -1) As DataTable
        Dim dt As New DataTable()
        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dt

            Dim targetIds As New List(Of Integer)()
            If residentIds IsNot Nothing AndAlso residentIds.Count > 0 Then
                targetIds.AddRange(residentIds.Distinct())
            ElseIf aidId > 0 Then
                targetIds.AddRange(GetEnlistedResidentIds(aidId))
            End If

            If targetIds.Count = 0 Then Return dt

            Dim idParams As New List(Of String)()
            For i As Integer = 0 To targetIds.Count - 1
                idParams.Add("@Id" & i)
            Next

            Dim query As String =
                "SELECT r.ResidentId, " &
                StreetNameLogic.SQL_RESIDENT_LN_FN_MN & " AS FullName, " &
                "IFNULL(NULLIF(" & StreetNameLogic.SQL_FULL_ADDRESS_EXPR & ", ''), 'N/A') AS Address, " &
                "IFNULL(NULLIF(r.ContactNumber, ''), 'N/A') AS ContactNumber " &
                "FROM residents r " &
                "LEFT JOIN household h ON r.HouseholdId = h.HouseholdID " &
                "LEFT JOIN address a ON h.AddressID = a.AddressID " &
                "WHERE r.ResidentId IN (" & String.Join(",", idParams) & ") " &
                "ORDER BY r.LastName ASC, r.FirstName ASC, r.MiddleName ASC"

            Using cmd As New MySqlCommand(query, connection)
                For i As Integer = 0 To targetIds.Count - 1
                    cmd.Parameters.AddWithValue("@Id" & i, targetIds(i))
                Next
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dt)
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("GetSelectedBeneficiariesForExport Error: " & ex.Message)
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_ayuda_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
        Return dt
    End Function

    ' ── Smart Random Selection Algorithm ─────────────────────────────────────────

    ''' <summary>
    ''' Returns up to <paramref name="count"/> ResidentIDs from the given category,
    ''' prioritised by fairness across past ayudas:
    '''   - For Food Assistance:
    '''       1) Residents who never claimed Food Assistance (randomized)
    '''       2) Residents who claimed Food Assistance more than 6 months ago (oldest first)
    '''       3) Fallback: Residents who claimed Food Assistance within the last 6 months (oldest first; sets recentFoodCount)
    '''   - For other assistance types:
    '''       1) Residents who never received ayuda in this category
    '''       2) Residents whose most recent ayuda is oldest
    ''' </summary>
    Public Function GetResidentsPrioritizedByAyudaHistory(
            categoryId As Integer,
            count As Integer,
            Optional assistanceType As String = "",
            Optional ByRef recentFoodCount As Integer = 0) As List(Of Integer)

        recentFoodCount = 0
        Dim list As New List(Of Integer)()
        If count <= 0 Then Return list

        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return list

            Dim historyByRes = LoadClaimHistoryByResident(connection)

            Dim eligibleQuery As String
            If categoryId > 0 Then
                eligibleQuery =
                    "SELECT DISTINCT r.ResidentID " &
                    "FROM residents r " &
                    "INNER JOIN residentcategory rc ON r.ResidentID = rc.ResidentId " &
                    "WHERE rc.CategoryId = @CatId " &
                    "AND IFNULL(r.Is_Archived, 0) = 0 " &
                    "AND IFNULL(r.ResidentStatus, 'Active') = 'Active'"
            Else
                eligibleQuery =
                    "SELECT ResidentID " &
                    "FROM residents " &
                    "WHERE IFNULL(Is_Archived, 0) = 0 " &
                    "AND IFNULL(ResidentStatus, 'Active') = 'Active'"
            End If

            Dim eligibleIds As New List(Of Integer)()
            Using cmd As New MySqlCommand(eligibleQuery, connection)
                If categoryId > 0 Then cmd.Parameters.AddWithValue("@CatId", categoryId)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        eligibleIds.Add(Convert.ToInt32(reader("ResidentID")))
                    End While
                End Using
            End Using

            If eligibleIds.Count = 0 Then Return list

            Dim rng As New Random()
            Dim isFood As Boolean = (If(assistanceType, "").IndexOf("food", StringComparison.OrdinalIgnoreCase) >= 0)

            If isFood Then
                Dim sixMonthsCutoff As DateTime = DateTime.Today.AddMonths(-6)
                Dim tierNoPrior As New List(Of Integer)()
                Dim tierPriorNoFood As New List(Of Integer)()
                Dim tierFoodOlder As New List(Of Tuple(Of Integer, DateTime))()
                Dim tierFoodRecent As New List(Of Tuple(Of Integer, DateTime))()

                For Each resId In eligibleIds
                    If Not historyByRes.ContainsKey(resId) OrElse historyByRes(resId).Count = 0 Then
                        tierNoPrior.Add(resId)
                    Else
                        Dim latestFoodDate As DateTime? = Nothing
                        For Each h In historyByRes(resId)
                            If h.Item3.IndexOf("food", StringComparison.OrdinalIgnoreCase) >= 0 Then
                                latestFoodDate = h.Item4
                                Exit For
                            End If
                        Next
                        If Not latestFoodDate.HasValue Then
                            tierPriorNoFood.Add(resId)
                        ElseIf latestFoodDate.Value.Date < sixMonthsCutoff Then
                            tierFoodOlder.Add(Tuple.Create(resId, latestFoodDate.Value))
                        Else
                            tierFoodRecent.Add(Tuple.Create(resId, latestFoodDate.Value))
                        End If
                    End If
                Next

                For Each id In tierNoPrior.OrderBy(Function(x) rng.Next())
                    If list.Count >= count Then Exit For
                    list.Add(id)
                Next
                For Each id In tierPriorNoFood.OrderBy(Function(x) rng.Next())
                    If list.Count >= count Then Exit For
                    list.Add(id)
                Next
                For Each item In tierFoodOlder.OrderBy(Function(t) t.Item2).ThenBy(Function(t) rng.Next())
                    If list.Count >= count Then Exit For
                    list.Add(item.Item1)
                Next
                For Each item In tierFoodRecent.OrderBy(Function(t) t.Item2).ThenBy(Function(t) rng.Next())
                    If list.Count >= count Then Exit For
                    list.Add(item.Item1)
                    recentFoodCount += 1
                Next
            Else
                ' Strict fairness: select ALL residents with No Prior Ayuda first (shuffled),
                ' and only pick randomly from prior recipients once all No-Prior residents are selected.
                Dim tierNoPrior As New List(Of Integer)()
                Dim tierWithPrior As New List(Of Integer)()

                For Each resId In eligibleIds
                    If Not historyByRes.ContainsKey(resId) OrElse historyByRes(resId).Count = 0 Then
                        tierNoPrior.Add(resId)
                    Else
                        tierWithPrior.Add(resId)
                    End If
                Next

                For Each id In tierNoPrior.OrderBy(Function(x) rng.Next())
                    If list.Count >= count Then Exit For
                    list.Add(id)
                Next
                For Each id In tierWithPrior.OrderBy(Function(x) rng.Next())
                    If list.Count >= count Then Exit For
                    list.Add(id)
                Next
            End If

        Catch ex As Exception
            Debug.WriteLine("GetResidentsPrioritizedByAyudaHistory Error: " & ex.Message)
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_ayuda_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
        Return list
    End Function

    ' ── Ayuda Loading & Search (LIFO — newest first) ──────────────────────────────

    ''' <summary>
    ''' Loads all ayuda records with category name joined.
    ''' LIFO: newest AidId shown first.
    ''' </summary>
    Public Function GetAllAyudas() As DataTable
        Dim dataTable As New DataTable()
        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable
            Dim query As String =
                "SELECT ba.AidId, IFNULL(ba.CategoryId, 0) AS CategoryId, IFNULL(c.Category, 'All') AS Category, ba.source_agency, " &
                "ba.program_title, ba.assistance_type, ba.provision_details, " &
                "ba.max_slots, ba.start_date, ba.end_date, ba.is_active " &
                "FROM barangayaid ba " &
                "LEFT JOIN categories c ON ba.CategoryId = c.CategoryId " &
                "ORDER BY ba.AidId DESC"
            Using cmd As New MySqlCommand(query, connection)
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dataTable)
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("GetAllAyudas Error: " & ex.Message)
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_ayuda_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
        Return dataTable
    End Function

    ''' <summary>
    ''' Searches ayuda records. LIFO: newest AidId shown first.
    ''' </summary>
    Public Function SearchAyudas(searchTerm As String) As DataTable
        Dim dataTable As New DataTable()
        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable
            Dim query As String =
                "SELECT ba.AidId, IFNULL(ba.CategoryId, 0) AS CategoryId, IFNULL(c.Category, 'All') AS Category, ba.source_agency, " &
                "ba.program_title, ba.assistance_type, ba.provision_details, " &
                "ba.max_slots, ba.start_date, ba.end_date, ba.is_active " &
                "FROM barangayaid ba " &
                "LEFT JOIN categories c ON ba.CategoryId = c.CategoryId " &
                "WHERE ba.program_title LIKE @Search " &
                "OR ba.source_agency LIKE @Search " &
                "OR ba.assistance_type LIKE @Search " &
                "OR IFNULL(c.Category, 'All') LIKE @Search " &
                "ORDER BY ba.AidId DESC"
            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@Search", "%" & searchTerm & "%")
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dataTable)
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("SearchAyudas Error: " & ex.Message)
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_ayuda_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
        Return dataTable
    End Function

    ' ── Distribution Status & Beneficiaries ───────────────────────────────────────

    ''' <summary>
    ''' Details regarding the current distribution state of an ayuda program.
    ''' </summary>
    Public Class AyudaDistributionInfo
        Public Property AidId As Integer
        Public Property MaxSlots As Integer
        Public Property ClaimedCount As Integer
        Public Property StartDate As Date
        Public Property EndDate As Date
        Public Property IsActive As Boolean

        Public ReadOnly Property RemainingSlots As Integer
            Get
                Return Math.Max(0, MaxSlots - ClaimedCount)
            End Get
        End Property

        Public ReadOnly Property IsFullyDistributed As Boolean
            Get
                Return MaxSlots > 0 AndAlso ClaimedCount >= MaxSlots
            End Get
        End Property

        ''' <summary>
        ''' An Ayuda is only considered really active if is_active = 1 (True) AND end_date has not passed.
        ''' </summary>
        Public ReadOnly Property IsReallyActive As Boolean
            Get
                Return IsActive AndAlso EndDate >= DateTime.Today
            End Get
        End Property

        Public ReadOnly Property IsOngoing As Boolean
            Get
                Dim today As Date = DateTime.Today
                Return IsActive AndAlso EndDate >= today AndAlso StartDate <= today
            End Get
        End Property

        Public ReadOnly Property IsExpiredWithUnclaimed As Boolean
            Get
                Return EndDate < DateTime.Today AndAlso ClaimedCount < MaxSlots
            End Get
        End Property
    End Class

    ''' <summary>
    ''' Fetches the distribution status for an ayuda program including total slots and claimed count.
    ''' </summary>
    Public Function GetAyudaDistributionInfo(aidId As Integer) As AyudaDistributionInfo
        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return Nothing

            Dim query As String =
                "SELECT ba.AidId, ba.max_slots, ba.start_date, ba.end_date, ba.is_active, " &
                "       COALESCE(c.claimed_count, 0) AS claimed_count " &
                "FROM barangayaid ba " &
                "LEFT JOIN ( " &
                "    SELECT AidId, COUNT(*) AS claimed_count " &
                "    FROM ayudarecordings " &
                "    WHERE Status IN ('Claimed', 'Received') " &
                "    GROUP BY AidId " &
                ") c ON ba.AidId = c.AidId " &
                "WHERE ba.AidId = @AidId"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@AidId", aidId)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        Dim info As New AyudaDistributionInfo()
                        info.AidId = reader.GetInt32("AidId")
                        info.MaxSlots = If(IsDBNull(reader("max_slots")), 0, Convert.ToInt32(reader("max_slots")))
                        info.StartDate = If(IsDBNull(reader("start_date")), DateTime.MinValue, Convert.ToDateTime(reader("start_date")))
                        info.EndDate = If(IsDBNull(reader("end_date")), DateTime.MinValue, Convert.ToDateTime(reader("end_date")))
                        info.IsActive = If(IsDBNull(reader("is_active")), False, Convert.ToBoolean(reader("is_active")))
                        info.ClaimedCount = If(IsDBNull(reader("claimed_count")), 0, Convert.ToInt32(reader("claimed_count")))
                        Return info
                    End If
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("GetAyudaDistributionInfo Error: " & ex.Message)
            Return Nothing
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_ayuda_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
        Return Nothing
    End Function

    ''' <summary>
    ''' Retrieves Resident IDs that have already claimed/received an ayuda program.
    ''' </summary>
    Public Function GetClaimedResidentIds(aidId As Integer) As HashSet(Of Integer)
        Dim result As New HashSet(Of Integer)()
        Dim connection As MySqlConnection = Nothing
        Try
            If aidId <= 0 Then Return result
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return result
            Dim query As String =
                "SELECT DISTINCT ResidentID FROM ayudarecordings " &
                "WHERE AidId = @AidId AND LOWER(Status) IN ('claimed', 'received')"
            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@AidId", aidId)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        result.Add(reader.GetInt32("ResidentID"))
                    End While
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("GetClaimedResidentIds Error: " & ex.Message)
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_ayuda_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
        Return result
    End Function

    ''' <summary>
    ''' Retrieves the list of Resident IDs enrolled in an ayuda program from ayudarecordings.
    ''' </summary>
    Public Function GetEnlistedResidentIds(aidId As Integer) As List(Of Integer)
        Dim list As New List(Of Integer)()
        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return list
            Dim query As String = "SELECT ResidentID FROM ayudarecordings WHERE AidId = @AidId"
            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@AidId", aidId)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        list.Add(reader.GetInt32("ResidentID"))
                    End While
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("GetEnlistedResidentIds Error: " & ex.Message)
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_ayuda_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
        Return list
    End Function

    ''' <summary>
    ''' Returns True if the program is active (is_active = 1) AND today falls within start_date and end_date.
    ''' </summary>
    Public Function IsAyudaOngoing(aidId As Integer) As Boolean
        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return False
            Dim query As String =
                "SELECT COUNT(*) FROM barangayaid " &
                "WHERE AidId = @AidId " &
                "AND is_active = 1 " &
                "AND start_date <= CURDATE() " &
                "AND end_date >= CURDATE()"
            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@AidId", aidId)
                Return CInt(cmd.ExecuteScalar()) > 0
            End Using
        Catch ex As Exception
            Debug.WriteLine("IsAyudaOngoing Error: " & ex.Message)
            Return False
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_ayuda_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
    End Function

    ''' <summary>
    ''' Automatically sets is_active = 0 for ayudas where:
    '''   (a) end_date has already passed  — program expired
    '''   (b) claimed/received count &gt;= max_slots — all slots filled
    ''' Called on form load so the DGV always shows up-to-date availability.
    ''' </summary>
    Public Sub AutoDeactivateExpiredAndFullAyudas()
        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return

            ' (a) Expired by date
            Using cmd As New MySqlCommand(
                "UPDATE barangayaid SET is_active = 0 " &
                "WHERE is_active = 1 AND end_date < CURDATE()",
                connection)
                cmd.ExecuteNonQuery()
            End Using

            ' (b) All slots claimed/received
            Using cmd As New MySqlCommand(
                "UPDATE barangayaid ba " &
                "INNER JOIN ( " &
                "    SELECT AidId, COUNT(*) AS claimed " &
                "    FROM ayudarecordings " &
                "    WHERE Status IN ('Claimed', 'Received') " &
                "    GROUP BY AidId " &
                ") claims ON ba.AidId = claims.AidId " &
                "SET ba.is_active = 0 " &
                "WHERE ba.is_active = 1 " &
                "AND claims.claimed >= ba.max_slots",
                connection)
                cmd.ExecuteNonQuery()
            End Using

        Catch ex As Exception
            Debug.WriteLine("AutoDeactivateExpiredAndFullAyudas Error: " & ex.Message)
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_ayuda_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
    End Sub

    ' ── Validation ────────────────────────────────────────────────────────────────

    ''' <summary>
    ''' Validates ayuda data before saving or updating.
    ''' End date must be strictly AFTER start date (same-day programs are not allowed).
    ''' </summary>
    Public Function ValidateAyudaData(data As AyudaData) As AyudaResult
        Dim result As New AyudaResult()
        Try
            If data.CategoryId < 0 Then
                result.Message = "Resident Category is required."
                result.ErrorCode = 1
                Return result
            End If
            If String.IsNullOrWhiteSpace(data.source_agency) Then
                result.Message = "Source Agency / Giver is required."
                result.ErrorCode = 1
                Return result
            End If
            If String.IsNullOrWhiteSpace(data.program_title) Then
                result.Message = "Program Name is required."
                result.ErrorCode = 1
                Return result
            End If
            If String.IsNullOrWhiteSpace(data.assistance_type) Then
                result.Message = "Assistance Type is required."
                result.ErrorCode = 1
                Return result
            End If
            If String.IsNullOrWhiteSpace(data.provision_details) Then
                result.Message = "Assistance Provision is required."
                result.ErrorCode = 1
                Return result
            End If
            ' End date must be STRICTLY after start date
            If data.end_date.Date <= data.start_date.Date Then
                result.Message = "Term End must be at least one day after Term Start. Same-day programs are not allowed."
                result.ErrorCode = 1
                Return result
            End If
            result.IsSuccess = True
            result.Message = "Validation passed."
            result.ErrorCode = 0
        Catch ex As Exception
            result.Message = "Validation error: " & ex.Message
            result.ErrorCode = 3
            Debug.WriteLine("ValidateAyudaData Error: " & ex.Message)
        End Try
        Return result
    End Function

    ''' <summary>
    ''' Checks if a program name already exists.
    ''' </summary>
    Public Function DoesProgramTitleExist(programTitle As String, Optional excludedAidId As Integer = -1) As Boolean
        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return False
            Dim query As String =
                "SELECT COUNT(*) FROM barangayaid " &
                "WHERE program_title = @ProgramTitle " &
                "AND (@ExcludedAidId <= 0 OR AidId <> @ExcludedAidId)"
            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@ProgramTitle", programTitle)
                cmd.Parameters.AddWithValue("@ExcludedAidId", excludedAidId)
                Return CInt(cmd.ExecuteScalar()) > 0
            End Using
        Catch ex As Exception
            Debug.WriteLine("DoesProgramTitleExist Error: " & ex.Message)
            Return False
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_ayuda_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
    End Function

    ' ── Add / Update ──────────────────────────────────────────────────────────────

    ''' <summary>
    ''' Inserts a new ayuda program into barangayaid and enlists selected residents.
    ''' </summary>
    Public Function AddAyuda(data As AyudaData, selectedResidentIds As List(Of Integer)) As AyudaResult
        Dim result As New AyudaResult()
        Dim connection As MySqlConnection = Nothing
        Dim transaction As MySqlTransaction = Nothing
        Try
            Dim validationResult As AyudaResult = ValidateAyudaData(data)
            If Not validationResult.IsSuccess Then Return validationResult

            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then
                result.Message = "Unable to connect to database."
                result.ErrorCode = 3
                Return result
            End If

            If Not ConnectDB_Module.AcquireNamedLock(connection, "brgy_ayuda_write", 10) Then
                result.Message = "Another user is currently saving an ayuda program. Please try again."
                result.ErrorCode = 3
                Return result
            End If

            If DoesProgramTitleExist(data.program_title) Then
                result.Message = "Program Name already exists. Please use a different name."
                result.ErrorCode = 2
                Return result
            End If

            transaction = connection.BeginTransaction()

            Dim insertQuery As String =
                "INSERT INTO barangayaid " &
                "(source_agency, program_title, assistance_type, provision_details, max_slots, start_date, end_date, is_active, CategoryId) " &
                "VALUES " &
                "(@SourceAgency, @ProgramTitle, @AssistanceType, @ProvisionDetails, @MaxSlots, @StartDate, @EndDate, @IsActive, @CategoryId)"

            Using cmd As New MySqlCommand(insertQuery, connection, transaction)
                cmd.Parameters.AddWithValue("@SourceAgency", data.source_agency)
                cmd.Parameters.AddWithValue("@ProgramTitle", data.program_title)
                cmd.Parameters.AddWithValue("@AssistanceType", data.assistance_type)
                cmd.Parameters.AddWithValue("@ProvisionDetails", data.provision_details)
                cmd.Parameters.AddWithValue("@MaxSlots", data.max_slots)
                cmd.Parameters.AddWithValue("@StartDate", data.start_date.Date)
                cmd.Parameters.AddWithValue("@EndDate", data.end_date.Date)
                cmd.Parameters.AddWithValue("@IsActive", If(data.is_active, 1, 0))
                cmd.Parameters.AddWithValue("@CategoryId", If(data.CategoryId > 0, CObj(data.CategoryId), DBNull.Value))
                cmd.ExecuteNonQuery()
                result.AidId = CInt(cmd.LastInsertedId)
            End Using

            If selectedResidentIds IsNot Nothing AndAlso selectedResidentIds.Count > 0 Then
                SaveEnlistedBeneficiaries(result.AidId, selectedResidentIds, connection, transaction)
            End If

            GlobalAuditLogger.Log("AyudaAdd_Form", "ADD AYUDA PROGRAM",
                LogInForm.CurrentUsername & " created new ayuda program: " & data.program_title,
                connection, transaction)

            transaction.Commit()

            result.IsSuccess = True
            result.Message = "Ayuda program added successfully."
            result.ErrorCode = 0

        Catch ex As MySqlException
            If transaction IsNot Nothing Then Try : transaction.Rollback() : Catch : End Try
            result.Message = "Database error: " & ex.Message
            result.ErrorCode = 3
            Debug.WriteLine("AddAyuda MySQL Error: " & ex.Message)
        Catch ex As Exception
            If transaction IsNot Nothing Then Try : transaction.Rollback() : Catch : End Try
            result.Message = "Error adding ayuda: " & ex.Message
            result.ErrorCode = 3
            Debug.WriteLine("AddAyuda Error: " & ex.Message)
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_ayuda_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
        Return result
    End Function

    ''' <summary>
    ''' Updates an existing ayuda program and optionally updates the enlisted beneficiary list.
    ''' </summary>
    Public Function UpdateAyuda(data As AyudaData, selectedResidentIds As List(Of Integer), Optional updateBeneficiaries As Boolean = True) As AyudaResult
        Dim result As New AyudaResult()
        Dim connection As MySqlConnection = Nothing
        Dim transaction As MySqlTransaction = Nothing
        Try
            Dim validationResult As AyudaResult = ValidateAyudaData(data)
            If Not validationResult.IsSuccess Then Return validationResult

            If data.AidId <= 0 Then
                result.Message = "Invalid ayuda selected."
                result.ErrorCode = 1
                Return result
            End If

            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then
                result.Message = "Unable to connect to database."
                result.ErrorCode = 3
                Return result
            End If

            If Not ConnectDB_Module.AcquireNamedLock(connection, "brgy_ayuda_write", 10) Then
                result.Message = "Another user is currently saving an ayuda program. Please try again."
                result.ErrorCode = 3
                Return result
            End If

            If DoesProgramTitleExist(data.program_title, data.AidId) Then
                result.Message = "Program Name already exists. Please use a different name."
                result.ErrorCode = 2
                Return result
            End If

            transaction = connection.BeginTransaction()

            Dim updateQuery As String =
                "UPDATE barangayaid SET " &
                "source_agency = @SourceAgency, " &
                "program_title = @ProgramTitle, " &
                "assistance_type = @AssistanceType, " &
                "provision_details = @ProvisionDetails, " &
                "max_slots = @MaxSlots, " &
                "start_date = @StartDate, " &
                "end_date = @EndDate, " &
                "is_active = @IsActive, " &
                "CategoryId = @CategoryId " &
                "WHERE AidId = @AidId"

            Using cmd As New MySqlCommand(updateQuery, connection, transaction)
                cmd.Parameters.AddWithValue("@SourceAgency", data.source_agency)
                cmd.Parameters.AddWithValue("@ProgramTitle", data.program_title)
                cmd.Parameters.AddWithValue("@AssistanceType", data.assistance_type)
                cmd.Parameters.AddWithValue("@ProvisionDetails", data.provision_details)
                cmd.Parameters.AddWithValue("@MaxSlots", data.max_slots)
                cmd.Parameters.AddWithValue("@StartDate", data.start_date.Date)
                cmd.Parameters.AddWithValue("@EndDate", data.end_date.Date)
                cmd.Parameters.AddWithValue("@IsActive", If(data.is_active, 1, 0))
                cmd.Parameters.AddWithValue("@CategoryId", If(data.CategoryId > 0, CObj(data.CategoryId), DBNull.Value))
                cmd.Parameters.AddWithValue("@AidId", data.AidId)
                cmd.ExecuteNonQuery()
            End Using

            If updateBeneficiaries AndAlso selectedResidentIds IsNot Nothing Then
                SaveEnlistedBeneficiaries(data.AidId, selectedResidentIds, connection, transaction)
            End If

            GlobalAuditLogger.Log("AyudaAdd_Form", "UPDATE AYUDA PROGRAM",
                LogInForm.CurrentUsername & " updated ayuda program (ID: " & data.AidId & "): " & data.program_title,
                connection, transaction)

            transaction.Commit()

            result.IsSuccess = True
            result.Message = "Ayuda program updated successfully."
            result.ErrorCode = 0
            result.AidId = data.AidId

        Catch ex As MySqlException
            If transaction IsNot Nothing Then Try : transaction.Rollback() : Catch : End Try
            result.Message = "Database error: " & ex.Message
            result.ErrorCode = 3
            Debug.WriteLine("UpdateAyuda MySQL Error: " & ex.Message)
        Catch ex As Exception
            If transaction IsNot Nothing Then Try : transaction.Rollback() : Catch : End Try
            result.Message = "Error updating ayuda: " & ex.Message
            result.ErrorCode = 3
            Debug.WriteLine("UpdateAyuda Error: " & ex.Message)
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_ayuda_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
        Return result
    End Function

    ' ── Beneficiary Enlistment ────────────────────────────────────────────────────

    ''' <summary>
    ''' Saves selected residents as 'Enlisted' into ayudarecordings.
    ''' Deletes old Enlisted records first, then re-inserts the new selection.
    ''' </summary>
    Private Sub SaveEnlistedBeneficiaries(aidId As Integer, residentIds As List(Of Integer),
                                          connection As MySqlConnection, transaction As MySqlTransaction)
        Try
            Dim claimedSet As New HashSet(Of Integer)()
            Using claimedCmd As New MySqlCommand(
                "SELECT DISTINCT ResidentID FROM ayudarecordings WHERE AidId = @AidId AND LOWER(Status) IN ('claimed', 'received')",
                connection, transaction)
                claimedCmd.Parameters.AddWithValue("@AidId", aidId)
                Using rdr As MySqlDataReader = claimedCmd.ExecuteReader()
                    While rdr.Read()
                        claimedSet.Add(Convert.ToInt32(rdr("ResidentID")))
                    End While
                End Using
            End Using

            Using delCmd As New MySqlCommand(
                "DELETE FROM ayudarecordings WHERE AidId = @AidId AND Status = 'Enlisted'",
                connection, transaction)
                delCmd.Parameters.AddWithValue("@AidId", aidId)
                delCmd.ExecuteNonQuery()
            End Using

            For Each resId As Integer In residentIds.Distinct()
                If claimedSet.Contains(resId) Then Continue For
                Using insCmd As New MySqlCommand(
                    "INSERT INTO ayudarecordings (AidId, ResidentID, Status, ProcessedBy, ProcessedDate) " &
                    "VALUES (@AidId, @ResId, 'Enlisted', @By, NOW())",
                    connection, transaction)
                    insCmd.Parameters.AddWithValue("@AidId", aidId)
                    insCmd.Parameters.AddWithValue("@ResId", resId)
                    insCmd.Parameters.AddWithValue("@By", LogInForm.CurrentUserID)
                    insCmd.ExecuteNonQuery()
                End Using
            Next

        Catch ex As Exception
            Debug.WriteLine("SaveEnlistedBeneficiaries Error: " & ex.Message)
            Throw
        End Try
    End Sub

End Class
