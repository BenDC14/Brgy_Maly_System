' ================================================================================
' FILE: HouseholdFamilyResidentsLogic.vb
' LAYER: Business Logic & Parameterized ADO.NET Data Layer
' PURPOSE: Handles all database operations for HouseholdFamilyResidents_Form.
'          Uses only the minimum resident columns needed for a family-context
'          add/edit (no full ResidentAdding audit trail or education table needed).
'
' Minimal columns written:
'   residents : LastName, FirstName, MiddleName, Suffix, DateOfBirth,
'               Sex, CivilStatus, ContactNumber, EmailAddress,
'               HouseholdId, Is_Archived
'   residentcategory : ResidentId, CategoryId, AdditionalInfo
'   familymembers    : FamilyId, ResidentId, RelationshipType  (ADD_MODE only)
' ================================================================================
Imports MySql.Data.MySqlClient
Imports System.Data

Public Class HouseholdFamilyResidentsLogic

    ' ============================================================================
    ' DTOs
    ' ============================================================================

    ''' <summary>
    ''' The absolute minimum resident data set required by the residents table.
    ''' Matches the form's fields exactly — nothing more, nothing less.
    ''' </summary>
    Public Class MinimalResidentData
        Public Property ResidentId As Integer = -1
        Public Property LastName As String = ""
        Public Property FirstName As String = ""
        Public Property MiddleName As String = ""
        Public Property Suffix As String = ""
        Public Property DateOfBirth As Date = Date.Today
        Public Property ResidencyStartDate As Date? = Nothing
        Public Property Sex As String = ""
        Public Property CivilStatus As String = ""
        Public Property ContactNumber As String = ""
        Public Property EmailAddress As String = ""
        Public Property AdditionalInfo As String = ""
        Public Property ResidentStatus As String = "Active"
        Public Property HouseholdId As Integer = -1
        Public Property HouseholdNumber As String = ""
        Public Property NewHouseholdText As String = ""
        Public Property SelectedCategoryIds As New List(Of Integer)()
    End Class

    ''' <summary>Operation outcome returned to the UI layer.</summary>
    Public Class SaveResult
        Public Property IsSuccess As Boolean = False
        Public Property Message As String = ""
        Public Property ResidentId As Integer = -1
        Public Property HouseholdChanged As Boolean = False
        Public Property PromotedToNewFamilyId As Integer = -1
        Public Property OldFamilyIdForSplit As Integer = -1
        Public Property EffectiveHouseholdId As Integer = -1
    End Class

    ' ============================================================================
    ' READ — Load minimal profile for EDIT_MODE
    ' ============================================================================

    ''' <summary>
    ''' Returns the minimal resident data required to pre-populate the form
    ''' fields in EDIT_MODE.  Also fetches the HouseholdNumber for display
    ''' and the list of checked CategoryIds.
    ''' </summary>
    Public Function GetMinimalResidentById(residentId As Integer) As MinimalResidentData
        Dim data As New MinimalResidentData()
        Dim connection As MySqlConnection = Nothing

        Try
            If residentId <= 0 Then Return data

            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return data

            ' ── Core resident row ─────────────────────────────────────────────────
            Dim resQuery As String =
                "SELECT r.ResidentId, r.LastName, r.FirstName, r.MiddleName, r.Suffix, " &
                "r.DateOfBirth, r.ResidencyStartDate, r.Sex, r.CivilStatus, IFNULL(r.ResidentStatus, 'Active') AS ResidentStatus, r.ContactNumber, r.EmailAddress, " &
                "r.HouseholdId, " & StreetNameLogic.SQL_FULL_ADDRESS_EXPR & " AS HouseholdNumber " &
                "FROM residents r " &
                "LEFT JOIN household h ON r.HouseholdId = h.HouseholdID " &
                "LEFT JOIN address a ON h.AddressID = a.AddressID " &
                "WHERE r.ResidentId = @ResidentId " &
                "LIMIT 1"

            Using cmd As New MySqlCommand(resQuery, connection)
                cmd.Parameters.AddWithValue("@ResidentId", residentId)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        data.ResidentId = CInt(reader("ResidentId"))
                        data.LastName = DbStr(reader("LastName"))
                        data.FirstName = DbStr(reader("FirstName"))
                        data.MiddleName = DbStr(reader("MiddleName"))
                        data.Suffix = DbStr(reader("Suffix"))
                        data.DateOfBirth = If(IsDBNull(reader("DateOfBirth")),
                                                  Date.Today, CDate(reader("DateOfBirth")))
                        data.ResidencyStartDate = If(IsDBNull(reader("ResidencyStartDate")),
                                                  CType(Nothing, Date?), CType(CDate(reader("ResidencyStartDate")).Date, Date?))
                        data.Sex = DbStr(reader("Sex"))
                        data.CivilStatus = DbStr(reader("CivilStatus"))
                        data.ResidentStatus = ResidentAddingLogic.NormalizeStatus(DbStr(reader("ResidentStatus")))
                        data.ContactNumber = DbStr(reader("ContactNumber"))
                        data.EmailAddress = DbStr(reader("EmailAddress"))
                        data.HouseholdId = If(IsDBNull(reader("HouseholdId")),
                                                  -1, CInt(reader("HouseholdId")))
                        data.HouseholdNumber = DbStr(reader("HouseholdNumber"))
                    End If
                End Using
            End Using

            If data.ResidentId <= 0 Then Return data  ' not found

            ' ── Category IDs ──────────────────────────────────────────────────────
            Using cmd As New MySqlCommand(
                    "SELECT CategoryId, AdditionalInfo " &
                    "FROM residentcategory WHERE ResidentId = @ResidentId",
                    connection)
                cmd.Parameters.AddWithValue("@ResidentId", residentId)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    data.SelectedCategoryIds = New List(Of Integer)()
                    While reader.Read()
                        data.SelectedCategoryIds.Add(CInt(reader("CategoryId")))
                        ' Take the first non-blank AdditionalInfo found
                        If String.IsNullOrWhiteSpace(data.AdditionalInfo) AndAlso
                           Not IsDBNull(reader("AdditionalInfo")) Then
                            data.AdditionalInfo = reader("AdditionalInfo").ToString()
                        End If
                    End While
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("GetMinimalResidentById Error: " & ex.Message)
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_resident_write")
            If connection IsNot Nothing AndAlso
               connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return data
    End Function

    ' ============================================================================
    ' READ — HouseholdNumber by HouseholdId  (for ADD_MODE pre-fill)
    ' ============================================================================

    ''' <summary>
    ''' Returns the HouseholdNumber string for a given HouseholdId.
    ''' Used in ADD_MODE to pre-fill the read-only household display field.
    ''' </summary>
    Public Function GetHouseholdNumberById(householdId As Integer) As String
        Dim connection As MySqlConnection = Nothing
        Try
            If householdId <= 0 Then Return ""
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return ""
            Using cmd As New MySqlCommand(
                    "SELECT " & StreetNameLogic.SQL_FULL_ADDRESS_EXPR & " AS FullAddress " &
                    "FROM household h " &
                    "INNER JOIN address a ON h.AddressID = a.AddressID " &
                    "WHERE h.HouseholdID = @Id LIMIT 1",
                    connection)
                cmd.Parameters.AddWithValue("@Id", householdId)
                Dim result As Object = cmd.ExecuteScalar()
                Return If(result IsNot Nothing AndAlso Not IsDBNull(result), result.ToString(), "")
            End Using
        Catch ex As Exception
            Debug.WriteLine("GetHouseholdNumberById Error: " & ex.Message)
            Return ""
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_resident_write")
            If connection IsNot Nothing AndAlso
               connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
    End Function

    ' ============================================================================
    ' READ — Categories CheckedListBox population
    ' ============================================================================

    ''' <summary>Returns all rows from the categories table ordered alphabetically.</summary>
    Public Function GetAllHouseholds() As DataTable
        Dim dt As New DataTable()
        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dt
            Dim query As String =
                "SELECT h.HouseholdID, " &
                StreetNameLogic.SQL_FULL_ADDRESS_EXPR & " AS FullAddress " &
                "FROM household h " &
                "INNER JOIN address a ON h.AddressID = a.AddressID " &
                "WHERE IFNULL(h.Is_Archived, 0) = 0 " &
                "ORDER BY a.StreetName, a.HouseNumber"
            Using cmd As New MySqlCommand(query, connection)
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dt)
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("GetAllHouseholds Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
        Return dt
    End Function

    Public Function GetCategories() As DataTable
        Dim dt As New DataTable()
        Dim connection As MySqlConnection = Nothing
        dt.Columns.Add("CategoryId", GetType(Integer))
        dt.Columns.Add("Category", GetType(String))
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dt
            Using cmd As New MySqlCommand(
                    "SELECT CategoryId, Category FROM categories ORDER BY Category ASC",
                    connection)
                Using adapter As New MySqlDataAdapter(cmd)
                    dt.Clear() : adapter.Fill(dt)
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("GetCategories Error: " & ex.Message)
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_resident_write")
            If connection IsNot Nothing AndAlso
               connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
        Return dt
    End Function

    ' ============================================================================
    ' INSERT — ADD_MODE
    ' Inserts the resident, saves categories, then links them to the family.
    ' ============================================================================

    ''' <summary>
    ''' Inserts a new row into <c>residents</c>, saves <c>residentcategory</c>
    ''' rows, and inserts a row into <c>familymembers</c> with RelationshipType
    ''' defaulting to "Member" (the caller can later use Edit-Position to refine).
    ''' All three writes share a single transaction.
    ''' </summary>
    Public Function InsertResident(data As MinimalResidentData,
                                   familyId As Integer) As SaveResult
        Dim result As New SaveResult()
        Dim connection As MySqlConnection = Nothing
        Dim transaction As MySqlTransaction = Nothing

        Try
            ' Validate minimum required fields
            Dim valMsg As String = ValidateMinimal(data)
            If valMsg <> "" Then
                result.Message = valMsg
                Return result
            End If

            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then
                result.Message = "Unable to connect to database."
                Return result
            End If

            Dim lockAcquired As Boolean = ConnectDB_Module.AcquireNamedLock(connection, "brgy_resident_write", 10)
            If Not lockAcquired Then
                result.Message = "Another user is currently saving a resident record. Please try again."
                Return result
            End If

            transaction = connection.BeginTransaction()

            Try
                Dim dupMsg As String = ""
                If ResidentAddingLogic.IsDuplicateResident(connection, transaction, data.FirstName, data.LastName, data.MiddleName, data.DateOfBirth, -1, dupMsg) Then
                    transaction.Rollback()
                    result.Message = dupMsg
                    Return result
                End If

                If data.HouseholdId = -999 OrElse (data.HouseholdId <= 0 AndAlso Not String.IsNullOrWhiteSpace(data.NewHouseholdText)) Then
                    data.HouseholdId = ResidentAddingLogic.CreateQuickHousehold(data.NewHouseholdText, connection, transaction)
                    If data.HouseholdId <= 0 Then
                        transaction.Rollback()
                        result.Message = "Unable to create the new household. Please provide at least the street name."
                        Return result
                    End If
                End If

                If String.Equals(ResidentAddingLogic.NormalizeStatus(data.ResidentStatus), "Deceased", StringComparison.OrdinalIgnoreCase) Then
                    data.SelectedCategoryIds = New List(Of Integer)()
                End If

                ' ── INSERT residents ──────────────────────────────────────────────
                Dim insertSql As String =
                    "INSERT INTO residents " &
                    "(LastName, FirstName, MiddleName, Suffix, DateOfBirth, ResidencyStartDate, " &
                    " Sex, CivilStatus, ResidentStatus, ContactNumber, EmailAddress, HouseholdId, Is_Archived) " &
                    "VALUES " &
                    "(@LastName, @FirstName, @MiddleName, @Suffix, @DateOfBirth, @ResidencyStartDate, " &
                    " @Sex, @CivilStatus, @ResidentStatus, @ContactNumber, @EmailAddress, @HouseholdId, 0)"

                Dim newResidentId As Long

                Using cmd As New MySqlCommand(insertSql, connection, transaction)
                    BindMinimalParams(cmd, data)
                    cmd.ExecuteNonQuery()
                    newResidentId = cmd.LastInsertedId
                End Using

                ' ── INSERT residentcategory rows ──────────────────────────────────
                SaveCategories(connection, transaction, CInt(newResidentId),
                               data.SelectedCategoryIds, data.AdditionalInfo)

                Dim makeHead As Boolean = ResidentAddingLogic.IsHeadCategorySelectedShared(connection, transaction, data.SelectedCategoryIds)
                If makeHead Then
                    Using insFh As New MySqlCommand("INSERT INTO familyhead (ResidentId, FamilyName) VALUES (@R, @FN)", connection, transaction)
                        insFh.Parameters.AddWithValue("@R", CInt(newResidentId))
                        insFh.Parameters.AddWithValue("@FN", data.LastName.Trim())
                        insFh.ExecuteNonQuery()
                    End Using
                ElseIf familyId > 0 Then
                    ' Duplicate guard
                    Using chk As New MySqlCommand(
                            "SELECT COUNT(*) FROM familymembers " &
                            "WHERE FamilyId=@F AND ResidentId=@R",
                            connection, transaction)
                        chk.Parameters.AddWithValue("@F", familyId)
                        chk.Parameters.AddWithValue("@R", CInt(newResidentId))
                        If CInt(chk.ExecuteScalar()) = 0 Then
                            Using lnk As New MySqlCommand(
                                    "INSERT INTO familymembers " &
                                    "(FamilyId, ResidentId, RelationshipType) " &
                                    "VALUES (@FamilyId, @ResidentId, 'Member')",
                                    connection, transaction)
                                lnk.Parameters.AddWithValue("@FamilyId", familyId)
                                lnk.Parameters.AddWithValue("@ResidentId", CInt(newResidentId))
                                lnk.ExecuteNonQuery()
                            End Using
                        End If
                    End Using
                End If


                ' === LOG AUDIT TRAIL ===
                GlobalAuditLogger.Log("HouseholdFamilyResidents_Form", "ADD RESIDENT TO HOUSEHOLD",
                    LogInForm.CurrentUsername & " added resident to household (Household ID: " & data.HouseholdId & "): " & data.FirstName & " " & data.LastName,
                    connection, transaction)



                transaction.Commit()

                result.IsSuccess = True
                result.Message = "Resident added and linked to family successfully."
                result.ResidentId = CInt(newResidentId)

            Catch ex As Exception
                If transaction IsNot Nothing Then transaction.Rollback()
                result.Message = "Error saving resident: " & ex.Message
                Debug.WriteLine("InsertResident transaction error: " & ex.Message)
            End Try

        Catch ex As Exception
            result.Message = "Database error: " & ex.Message
            Debug.WriteLine("InsertResident error: " & ex.Message)
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_resident_write")
            If connection IsNot Nothing AndAlso
               connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return result
    End Function

    ' ============================================================================
    ' UPDATE — EDIT_MODE
    ' Updates the minimal resident fields and refreshes category assignments.
    ' ============================================================================

    ''' <summary>
    ''' Updates only the minimal columns for an existing resident and re-saves
    ''' their category links (delete-then-insert pattern).
    ''' HouseholdId is intentionally NOT updated here — use the full
    ''' ResidentAdding form or a dedicated household-transfer workflow.
    ''' </summary>
    Public Function UpdateResident(data As MinimalResidentData) As SaveResult
        Dim result As New SaveResult()
        Dim connection As MySqlConnection = Nothing
        Dim transaction As MySqlTransaction = Nothing

        Try
            If data.ResidentId <= 0 Then
                result.Message = "Invalid resident ID for update."
                Return result
            End If

            Dim valMsg As String = ValidateMinimal(data)
            If valMsg <> "" Then
                result.Message = valMsg
                Return result
            End If

            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then
                result.Message = "Unable to connect to database."
                Return result
            End If

            Dim lockAcquired As Boolean = ConnectDB_Module.AcquireNamedLock(connection, "brgy_resident_write", 10)
            If Not lockAcquired Then
                result.Message = "Another user is currently saving a resident record. Please try again."
                Return result
            End If

            transaction = connection.BeginTransaction()

            Try
                Dim dupMsg As String = ""
                If ResidentAddingLogic.IsDuplicateResident(connection, transaction, data.FirstName, data.LastName, data.MiddleName, data.DateOfBirth, data.ResidentId, dupMsg) Then
                    transaction.Rollback()
                    result.Message = dupMsg
                    Return result
                End If

                If data.HouseholdId = -999 OrElse (data.HouseholdId <= 0 AndAlso Not String.IsNullOrWhiteSpace(data.NewHouseholdText)) Then
                    data.HouseholdId = ResidentAddingLogic.CreateQuickHousehold(data.NewHouseholdText, connection, transaction)
                    If data.HouseholdId <= 0 Then
                        transaction.Rollback()
                        result.Message = "Unable to create the new household. Please provide at least the street name."
                        Return result
                    End If
                End If

                Dim oldHouseholdId As Integer = -1
                Using ohCmd As New MySqlCommand("SELECT IFNULL(HouseholdId, -1) FROM residents WHERE ResidentId = @Id LIMIT 1", connection, transaction)
                    ohCmd.Parameters.AddWithValue("@Id", data.ResidentId)
                    Dim obj = ohCmd.ExecuteScalar()
                    If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then oldHouseholdId = CInt(obj)
                End Using

                Dim oldMemFamId As Integer = -1
                Using omCmd As New MySqlCommand("SELECT FamilyId FROM familymembers WHERE ResidentId = @R LIMIT 1", connection, transaction)
                    omCmd.Parameters.AddWithValue("@R", data.ResidentId)
                    Dim obj = omCmd.ExecuteScalar()
                    If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then oldMemFamId = CInt(obj)
                End Using

                Dim normalizedStatus As String = ResidentAddingLogic.NormalizeStatus(data.ResidentStatus)
                If String.Equals(normalizedStatus, "Deceased", StringComparison.OrdinalIgnoreCase) Then
                    data.SelectedCategoryIds = New List(Of Integer)()
                End If

                ' ── UPDATE residents (supports household transfer & status) ──────────
                Dim updateSql As String =
                    "UPDATE residents SET " &
                    "LastName       = @LastName, " &
                    "FirstName      = @FirstName, " &
                    "MiddleName     = @MiddleName, " &
                    "Suffix         = @Suffix, " &
                    "DateOfBirth    = @DateOfBirth, " &
                    "ResidencyStartDate = @ResidencyStartDate, " &
                    "Sex            = @Sex, " &
                    "CivilStatus    = @CivilStatus, " &
                    "ResidentStatus = @ResidentStatus, " &
                    "ContactNumber  = @ContactNumber, " &
                    "EmailAddress   = @EmailAddress, " &
                    "HouseholdId    = @HouseholdId " &
                    "WHERE ResidentId = @ResidentId"

                Using cmd As New MySqlCommand(updateSql, connection, transaction)
                    BindMinimalParams(cmd, data)
                    cmd.Parameters.AddWithValue("@ResidentId", data.ResidentId)
                    cmd.ExecuteNonQuery()
                End Using

                ' ── Refresh residentcategory (delete-then-insert) ─────────────────
                Using del As New MySqlCommand(
                        "DELETE FROM residentcategory WHERE ResidentId = @ResidentId",
                        connection, transaction)
                    del.Parameters.AddWithValue("@ResidentId", data.ResidentId)
                    del.ExecuteNonQuery()
                End Using

                SaveCategories(connection, transaction, data.ResidentId,
                               data.SelectedCategoryIds, data.AdditionalInfo)

                Dim makeHead As Boolean = ResidentAddingLogic.IsHeadCategorySelectedShared(connection, transaction, data.SelectedCategoryIds)
                ResidentAddingLogic.HandleHouseholdAndFamilyTransition(connection, transaction, data.ResidentId, oldHouseholdId, data.HouseholdId, data.LastName, makeHead, normalizedStatus, "HouseholdFamilyResidents_Form")

                Dim newHeadFamId As Integer = -1
                If oldMemFamId > 0 AndAlso makeHead Then
                    Using nfCmd As New MySqlCommand("SELECT FamilyId FROM familyhead WHERE ResidentId = @R LIMIT 1", connection, transaction)
                        nfCmd.Parameters.AddWithValue("@R", data.ResidentId)
                        Dim obj = nfCmd.ExecuteScalar()
                        If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then newHeadFamId = CInt(obj)
                    End Using
                End If

                ' === LOG AUDIT TRAIL ===
                GlobalAuditLogger.Log("HouseholdFamilyResidents_Form", "UPDATE HOUSEHOLD RESIDENT",
                    LogInForm.CurrentUsername & " updated household resident (ID: " & data.ResidentId & "): " & data.FirstName & " " & data.LastName,
                    connection, transaction)

                transaction.Commit()

                result.IsSuccess = True
                result.Message = "Resident updated successfully."
                result.ResidentId = data.ResidentId
                result.HouseholdChanged = (oldHouseholdId > 0 AndAlso oldHouseholdId <> data.HouseholdId)
                result.EffectiveHouseholdId = data.HouseholdId
                If oldMemFamId > 0 AndAlso newHeadFamId > 0 AndAlso newHeadFamId <> oldMemFamId Then
                    result.PromotedToNewFamilyId = newHeadFamId
                    result.OldFamilyIdForSplit = oldMemFamId
                End If

            Catch ex As Exception
                If transaction IsNot Nothing Then transaction.Rollback()
                result.Message = "Error updating resident: " & ex.Message
                Debug.WriteLine("UpdateResident transaction error: " & ex.Message)
            End Try

        Catch ex As Exception
            result.Message = "Database error: " & ex.Message
            Debug.WriteLine("UpdateResident error: " & ex.Message)
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_resident_write")
            If connection IsNot Nothing AndAlso
               connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return result
    End Function

    ' ============================================================================
    ' PRIVATE HELPERS
    ' ============================================================================

    ''' <summary>Validates the absolute minimum fields. Returns "" on pass.</summary>
    Private Function ValidateMinimal(data As MinimalResidentData) As String
        If String.IsNullOrWhiteSpace(data.LastName) Then Return "Last Name is required."
        If String.IsNullOrWhiteSpace(data.FirstName) Then Return "First Name is required."
        If String.IsNullOrWhiteSpace(data.Sex) Then Return "Sex is required."
        If data.HouseholdId <= 0 AndAlso String.IsNullOrWhiteSpace(data.NewHouseholdText) Then
            Return "Please select a valid household or enter a new household address."
        End If
        If data.HouseholdId = -999 AndAlso String.IsNullOrWhiteSpace(data.NewHouseholdText) Then
            Return "Please enter the new household address."
        End If
        If data.ResidencyStartDate.HasValue Then
            If data.ResidencyStartDate.Value.Date > DateTime.Today Then
                Return "Residency start date cannot be in the future."
            End If
            If data.ResidencyStartDate.Value.Date < data.DateOfBirth.Date Then
                Return "Residency start date cannot be earlier than the resident's date of birth."
            End If
        End If
        Return ""
    End Function

    ''' <summary>Binds all minimal INSERT/UPDATE parameters to a command.</summary>
    Private Sub BindMinimalParams(cmd As MySqlCommand, data As MinimalResidentData)
        cmd.Parameters.AddWithValue("@LastName", data.LastName.Trim())
        cmd.Parameters.AddWithValue("@FirstName", data.FirstName.Trim())
        cmd.Parameters.AddWithValue("@MiddleName", NullIfBlank(data.MiddleName))
        cmd.Parameters.AddWithValue("@Suffix", NullIfBlank(data.Suffix))
        cmd.Parameters.AddWithValue("@DateOfBirth", data.DateOfBirth)
        cmd.Parameters.AddWithValue("@ResidencyStartDate", If(data.ResidencyStartDate.HasValue, CObj(data.ResidencyStartDate.Value.Date), DBNull.Value))
        cmd.Parameters.AddWithValue("@Sex", data.Sex.Trim())
        cmd.Parameters.AddWithValue("@CivilStatus", NullIfBlank(data.CivilStatus))
        cmd.Parameters.AddWithValue("@ResidentStatus", ResidentAddingLogic.NormalizeStatus(data.ResidentStatus))
        cmd.Parameters.AddWithValue("@ContactNumber", NullIfBlank(data.ContactNumber))
        cmd.Parameters.AddWithValue("@EmailAddress", NullIfBlank(data.EmailAddress))
        cmd.Parameters.AddWithValue("@HouseholdId", data.HouseholdId)
    End Sub

    Public Function GetRemainingFamilyMembersForSplit(oldFamilyId As Integer, excludeResidentId As Integer) As DataTable
        Dim dt As New DataTable()
        Dim connection As MySqlConnection = Nothing
        Try
            If oldFamilyId <= 0 Then Return dt
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dt
            Dim sql As String =
                "SELECT r.ResidentId, " & StreetNameLogic.SQL_RESIDENT_LN_FN_MN & " AS FullName, " &
                "fm.RelationshipType, IFNULL(r.ResidentStatus, 'Active') AS ResidentStatus " &
                "FROM familymembers fm " &
                "INNER JOIN residents r ON fm.ResidentId = r.ResidentId " &
                "WHERE fm.FamilyId = @FamId AND r.ResidentId <> @ExId AND IFNULL(r.Is_Archived, 0) = 0 " &
                "ORDER BY " & StreetNameLogic.SQL_FAMILY_ROLE_ORDER("fm.RelationshipType") & ", r.LastName, r.FirstName"
            Using cmd As New MySqlCommand(sql, connection)
                cmd.Parameters.AddWithValue("@FamId", oldFamilyId)
                cmd.Parameters.AddWithValue("@ExId", excludeResidentId)
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dt)
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("GetRemainingFamilyMembersForSplit Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
        Return dt
    End Function

    Public Function MoveMembersToNewFamily(memberRows As List(Of KeyValuePair(Of Integer, String)),
                                           oldFamilyId As Integer,
                                           newFamilyId As Integer,
                                           newHouseholdId As Integer) As Boolean
        Dim connection As MySqlConnection = Nothing
        Dim transaction As MySqlTransaction = Nothing
        Try
            If memberRows Is Nothing OrElse memberRows.Count = 0 OrElse newFamilyId <= 0 Then Return True
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return False
            Dim lockAcquired As Boolean = ConnectDB_Module.AcquireNamedLock(connection, "brgy_family_write", 10)
            If Not lockAcquired Then Return False

            transaction = connection.BeginTransaction()
            For Each kvp In memberRows
                Dim resId As Integer = kvp.Key
                Dim rel As String = If(String.IsNullOrWhiteSpace(kvp.Value), "Member", kvp.Value.Trim())
                Using origCmd As New MySqlCommand(
                    "UPDATE residents SET HouseholdId = @HH, OriginFamilyId = @OFam, OriginRelationship = @ORel WHERE ResidentId = @R",
                    connection, transaction)
                    origCmd.Parameters.AddWithValue("@HH", newHouseholdId)
                    origCmd.Parameters.AddWithValue("@OFam", oldFamilyId)
                    origCmd.Parameters.AddWithValue("@ORel", rel)
                    origCmd.Parameters.AddWithValue("@R", resId)
                    origCmd.ExecuteNonQuery()
                End Using
                Using updFm As New MySqlCommand(
                    "UPDATE familymembers SET FamilyId = @NFam WHERE ResidentId = @R AND FamilyId = @OFam",
                    connection, transaction)
                    updFm.Parameters.AddWithValue("@NFam", newFamilyId)
                    updFm.Parameters.AddWithValue("@R", resId)
                    updFm.Parameters.AddWithValue("@OFam", oldFamilyId)
                    updFm.ExecuteNonQuery()
                End Using
            Next
            GlobalAuditLogger.Log("HouseholdFamilyResidents_Form", "MOVE FAMILY MEMBERS",
                LogInForm.CurrentUsername & " moved " & memberRows.Count & " member(s) from Family " & oldFamilyId & " to Family " & newFamilyId,
                connection, transaction)
            transaction.Commit()
            Return True
        Catch ex As Exception
            If transaction IsNot Nothing Then transaction.Rollback()
            Debug.WriteLine("MoveMembersToNewFamily Error: " & ex.Message)
            Return False
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
    End Function

    ''' <summary>
    ''' Inserts one residentcategory row per CategoryId.
    ''' Safe to call with an empty list (no-op).
    ''' </summary>
    Private Sub SaveCategories(connection As MySqlConnection,
                               transaction As MySqlTransaction,
                               residentId As Integer,
                               categoryIds As List(Of Integer),
                               additionalInfo As String)
        If categoryIds Is Nothing OrElse categoryIds.Count = 0 Then Return

        Dim sql As String =
            "INSERT INTO residentcategory (ResidentId, CategoryId, AdditionalInfo) " &
            "VALUES (@ResidentId, @CategoryId, @AdditionalInfo)"

        For Each catId As Integer In categoryIds
            Using cmd As New MySqlCommand(sql, connection, transaction)
                cmd.Parameters.AddWithValue("@ResidentId", residentId)
                cmd.Parameters.AddWithValue("@CategoryId", catId)
                cmd.Parameters.AddWithValue("@AdditionalInfo", NullIfBlank(additionalInfo))
                cmd.ExecuteNonQuery()
            End Using
        Next
    End Sub

    Private Shared Function NullIfBlank(value As String) As Object
        Return If(String.IsNullOrWhiteSpace(value), CObj(DBNull.Value), value.Trim())
    End Function

    Private Shared Function DbStr(value As Object) As String
        Return If(value Is Nothing OrElse IsDBNull(value), "", value.ToString())
    End Function

End Class
