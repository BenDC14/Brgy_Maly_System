Imports MySql.Data.MySqlClient
Imports System.Data

Public Class HouseholdViewFamilyLogic

    Public Class HouseholdInfoItem
        Public Property HouseholdID As Integer
        Public Property StreetName As String = ""
        Public Property HouseNumber As String = ""
        Public Property BlockNumber As String = ""
        Public Property LotNumber As String = ""
        Public Property PhaseNumber As String = ""
        Public Property AreaNumber As String = ""
    End Class

    Public Function GetHouseholdInfo(householdId As Integer) As HouseholdInfoItem
        If householdId <= 0 Then Return Nothing
        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return Nothing

            Dim query As String =
                "SELECT h.HouseholdID, IFNULL(a.StreetName, '') AS StreetName, " &
                "IFNULL(a.HouseNumber, '') AS HouseNumber, IFNULL(a.BlockNumber, '') AS BlockNumber, " &
                "IFNULL(a.LotNumber, '') AS LotNumber, IFNULL(a.PhaseNumber, '') AS PhaseNumber, " &
                "IFNULL(a.AreaNumber, '') AS AreaNumber " &
                "FROM household h " &
                "INNER JOIN address a ON h.AddressID = a.AddressID " &
                "WHERE h.HouseholdID = @HouseholdID LIMIT 1"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@HouseholdID", householdId)
                Using rdr As MySqlDataReader = cmd.ExecuteReader()
                    If rdr.Read() Then
                        Return New HouseholdInfoItem With {
                            .HouseholdID = Convert.ToInt32(rdr("HouseholdID")),
                            .StreetName = rdr("StreetName").ToString().Trim(),
                            .HouseNumber = rdr("HouseNumber").ToString().Trim(),
                            .BlockNumber = rdr("BlockNumber").ToString().Trim(),
                            .LotNumber = rdr("LotNumber").ToString().Trim(),
                            .PhaseNumber = rdr("PhaseNumber").ToString().Trim(),
                            .AreaNumber = rdr("AreaNumber").ToString().Trim()
                        }
                    End If
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("GetHouseholdInfo Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
        Return Nothing
    End Function

    Public Function GetFamilyHeads(Optional householdId As Integer = -1) As DataTable
        Dim dataTable As New DataTable()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable

            Dim query As String =
                "SELECT " &
                "fh.FamilyId, " &
                "fh.ResidentId, " &
                "IFNULL(r.HouseholdId, 0) AS HouseholdId, " &
                "fh.FamilyName, " &
                StreetNameLogic.SQL_RESIDENT_LN_FN_MN & " AS FamilyHead, " &
                "(1 + IFNULL((" &
                "SELECT COUNT(*) FROM familymembers fm " &
                "INNER JOIN residents mr ON fm.ResidentId = mr.ResidentId " &
                "WHERE fm.FamilyId = fh.FamilyId AND (mr.Is_Archived = 0 OR mr.Is_Archived IS NULL)" &
                "), 0)) AS TotalFamilyMembers " &
                "FROM familyhead fh " &
                "INNER JOIN residents r ON fh.ResidentId = r.ResidentId " &
                "WHERE (r.Is_Archived = 0 OR r.Is_Archived IS NULL) "

            If householdId > 0 Then
                query &= "AND r.HouseholdId = @HouseholdId "
            End If

            query &= "ORDER BY fh.FamilyName, r.LastName, r.FirstName, r.MiddleName"

            Using cmd As New MySqlCommand(query, connection)
                If householdId > 0 Then
                    cmd.Parameters.AddWithValue("@HouseholdId", householdId)
                End If

                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dataTable)
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("GetFamilyHeads Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return dataTable
    End Function

    Public Function GetMovedOutRelativesCount(familyId As Integer) As Integer
        If familyId <= 0 Then Return 0
        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return 0
            Dim sql As String =
                "SELECT COUNT(*) FROM residents r " &
                "WHERE r.OriginFamilyId = @FamilyId AND IFNULL(r.Is_Archived, 0) = 0 " &
                "AND r.ResidentId NOT IN (SELECT ResidentId FROM familyhead WHERE FamilyId = @FamilyId) " &
                "AND r.ResidentId NOT IN (SELECT ResidentId FROM familymembers WHERE FamilyId = @FamilyId)"
            Using cmd As New MySqlCommand(sql, connection)
                cmd.Parameters.AddWithValue("@FamilyId", familyId)
                Dim obj = cmd.ExecuteScalar()
                Return If(obj IsNot Nothing AndAlso Not IsDBNull(obj), Convert.ToInt32(obj), 0)
            End Using
        Catch ex As Exception
            Debug.WriteLine("GetMovedOutRelativesCount Error: " & ex.Message)
            Return 0
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
    End Function

    Public Function GetFamilyMembersByFamilyId(familyId As Integer, Optional includeMovedOut As Boolean = False) As DataTable
        Dim dataTable As New DataTable()
        If familyId <= 0 Then Return dataTable

        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable

            Dim movedOutUnion As String = ""
            If includeMovedOut Then
                movedOutUnion =
                    "UNION ALL " &
                    "SELECT r.ResidentId, " & StreetNameLogic.SQL_RESIDENT_LN_FN_MN & " AS FullName, r.DateOfBirth, " &
                    "CONCAT(IFNULL(NULLIF(r.OriginRelationship, ''), 'Relative'), ' (Moved Out)') AS Position, " &
                    "CONCAT(IFNULL(r.ResidentStatus, 'Active'), ' — ', IFNULL(" & StreetNameLogic.SQL_FULL_ADDRESS_EXPR & ", 'Own Family')) AS ResidentStatus, " &
                    "99 AS RoleRank, 1 AS IsMovedOut, r.LastName, r.FirstName, IFNULL(r.MiddleName, '') AS MiddleName " &
                    "FROM residents r " &
                    "LEFT JOIN household h ON r.HouseholdId = h.HouseholdID " &
                    "LEFT JOIN address a ON h.AddressID = a.AddressID " &
                    "WHERE r.OriginFamilyId = @FamilyId AND IFNULL(r.Is_Archived, 0) = 0 " &
                    "AND r.ResidentId NOT IN (SELECT ResidentId FROM familyhead WHERE FamilyId = @FamilyId) " &
                    "AND r.ResidentId NOT IN (SELECT ResidentId FROM familymembers WHERE FamilyId = @FamilyId) "
            End If

            Dim query As String =
                "SELECT ResidentId, FullName, DateOfBirth, Position, ResidentStatus, IsMovedOut FROM (" &
                "SELECT r.ResidentId, " & StreetNameLogic.SQL_RESIDENT_LN_FN_MN & " AS FullName, r.DateOfBirth, " &
                "'Head' AS Position, IFNULL(r.ResidentStatus, 'Active') AS ResidentStatus, 0 AS RoleRank, 0 AS IsMovedOut, r.LastName, r.FirstName, IFNULL(r.MiddleName, '') AS MiddleName " &
                "FROM familyhead fh " &
                "INNER JOIN residents r ON fh.ResidentId = r.ResidentId " &
                "WHERE fh.FamilyId = @FamilyId AND IFNULL(r.Is_Archived, 0) = 0 " &
                "UNION ALL " &
                "SELECT r.ResidentId, " & StreetNameLogic.SQL_RESIDENT_LN_FN_MN & " AS FullName, r.DateOfBirth, " &
                "fm.RelationshipType AS Position, IFNULL(r.ResidentStatus, 'Active') AS ResidentStatus, " &
                StreetNameLogic.SQL_FAMILY_ROLE_ORDER("fm.RelationshipType") & " AS RoleRank, 0 AS IsMovedOut, r.LastName, r.FirstName, IFNULL(r.MiddleName, '') AS MiddleName " &
                "FROM familymembers fm " &
                "INNER JOIN residents r ON fm.ResidentId = r.ResidentId " &
                "WHERE fm.FamilyId = @FamilyId AND IFNULL(r.Is_Archived, 0) = 0 " &
                movedOutUnion &
                ") t " &
                "ORDER BY IsMovedOut ASC, RoleRank ASC, LastName ASC, FirstName ASC, MiddleName ASC"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@FamilyId", familyId)
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dataTable)
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("GetFamilyMembersByFamilyId Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
        Return dataTable
    End Function

    ''' <summary>
    ''' Loads all claimed ayudas for a specific resident (from active residentaid records and claimed ayudarecordings).
    ''' Supports live search by program title, assistance type, or date claimed.
    ''' </summary>
    Public Function GetResidentAyudaHistory(residentId As Integer, Optional searchTerm As String = "") As DataTable
        Dim dataTable As New DataTable()
        If residentId <= 0 Then Return dataTable

        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable

            Dim query As String =
                "SELECT ProgramTitle, AssistanceType, DATE_FORMAT(ClaimDateRaw, '%b %d, %Y') AS DateClaimed, Quantity " &
                "FROM (" &
                "    SELECT IFNULL(ba.program_title, '') AS ProgramTitle, " &
                "           IFNULL(ba.assistance_type, '') AS AssistanceType, " &
                "           ra.AidDate AS ClaimDateRaw, " &
                "           ra.Quantity AS Quantity " &
                "    FROM residentaid ra " &
                "    INNER JOIN barangayaid ba ON ra.AidId = ba.AidId " &
                "    WHERE ra.ResidentId = @ResidentId AND IFNULL(ra.Is_Archived, 0) = 0 " &
                "    UNION ALL " &
                "    SELECT IFNULL(ba.program_title, '') AS ProgramTitle, " &
                "           IFNULL(ba.assistance_type, '') AS AssistanceType, " &
                "           IFNULL(ar.ProcessedDate, ba.end_date) AS ClaimDateRaw, " &
                "           1 AS Quantity " &
                "    FROM ayudarecordings ar " &
                "    INNER JOIN barangayaid ba ON ar.AidId = ba.AidId " &
                "    WHERE ar.ResidentID = @ResidentId AND LOWER(ar.Status) = 'claimed' " &
                "      AND NOT EXISTS (" &
                "          SELECT 1 FROM residentaid ra2 " &
                "          WHERE ra2.ResidentId = ar.ResidentID AND ra2.AidId = ar.AidId AND IFNULL(ra2.Is_Archived, 0) = 0" &
                "      ) " &
                ") combined "

            If Not String.IsNullOrWhiteSpace(searchTerm) Then
                query &= "WHERE ProgramTitle LIKE @Search OR AssistanceType LIKE @Search OR DATE_FORMAT(ClaimDateRaw, '%b %d, %Y') LIKE @Search "
            End If

            query &= "ORDER BY ClaimDateRaw DESC"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@ResidentId", residentId)
                If Not String.IsNullOrWhiteSpace(searchTerm) Then
                    cmd.Parameters.AddWithValue("@Search", "%" & searchTerm.Trim() & "%")
                End If
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dataTable)
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("GetResidentAyudaHistory Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
        Return dataTable
    End Function

End Class