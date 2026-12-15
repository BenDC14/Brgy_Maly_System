Imports System.Data
Imports MySql.Data.MySqlClient

''' <summary>
''' Manages the streetnames lookup table and shared household address formatting
''' across the Barangay Maly Information Management System.
''' </summary>
Public Class StreetNameLogic

    ''' <summary>
    ''' SQL expression building a clean formatted address string from address columns aliased as 'a'.
    ''' Avoids double-prefixing values that already start with House/Block/Blk/Lot/Phase/Area.
    ''' </summary>
    Public Const SQL_FULL_ADDRESS_EXPR As String =
        "CONCAT_WS(', ', " &
        "NULLIF(TRIM(a.StreetName), ''), " &
        "CASE WHEN NULLIF(TRIM(a.HouseNumber), '') IS NOT NULL THEN CASE WHEN LOWER(TRIM(a.HouseNumber)) REGEXP '^(house|no\\.?|#)' THEN TRIM(a.HouseNumber) ELSE CONCAT('House ', TRIM(a.HouseNumber)) END END, " &
        "CASE WHEN NULLIF(TRIM(a.BlockNumber), '') IS NOT NULL THEN CASE WHEN LOWER(TRIM(a.BlockNumber)) REGEXP '^(blk|block)' THEN TRIM(a.BlockNumber) ELSE CONCAT('Blk ', TRIM(a.BlockNumber)) END END, " &
        "CASE WHEN NULLIF(TRIM(a.LotNumber), '') IS NOT NULL THEN CASE WHEN LOWER(TRIM(a.LotNumber)) REGEXP '^lot' THEN TRIM(a.LotNumber) ELSE CONCAT('Lot ', TRIM(a.LotNumber)) END END, " &
        "CASE WHEN NULLIF(TRIM(a.PhaseNumber), '') IS NOT NULL THEN CASE WHEN LOWER(TRIM(a.PhaseNumber)) REGEXP '^(ph|phase)' THEN TRIM(a.PhaseNumber) ELSE CONCAT('Phase ', TRIM(a.PhaseNumber)) END END, " &
        "CASE WHEN NULLIF(TRIM(a.AreaNumber), '') IS NOT NULL THEN CASE WHEN LOWER(TRIM(a.AreaNumber)) REGEXP '^area' THEN TRIM(a.AreaNumber) ELSE CONCAT('Area ', TRIM(a.AreaNumber)) END END)"

    ''' <summary>
    ''' SQL expression formatting a resident aliased as 'r' in Last Name, First Name Middle Name format.
    ''' </summary>
    Public Const SQL_RESIDENT_LN_FN_MN As String =
        "TRIM(CONCAT(r.LastName, ', ', r.FirstName, CASE WHEN NULLIF(TRIM(IFNULL(r.MiddleName, '')), '') IS NOT NULL THEN CONCAT(' ', TRIM(r.MiddleName)) ELSE '' END))"

    ''' <summary>
    ''' SQL expression computing human-readable length of residency in Barangay Maly from r.ResidencyStartDate.
    ''' Returns '—' when not recorded, '&lt; 1 mo' under a month, or 'X yr(s), Y mo(s)'.
    ''' </summary>
    Public Const SQL_RESIDENCY_DURATION_EXPR As String =
        "CASE " &
        "WHEN r.ResidencyStartDate IS NULL OR r.ResidencyStartDate > CURDATE() THEN '—' " &
        "WHEN TIMESTAMPDIFF(MONTH, r.ResidencyStartDate, CURDATE()) = 0 THEN '< 1 mo' " &
        "WHEN TIMESTAMPDIFF(MONTH, r.ResidencyStartDate, CURDATE()) < 12 THEN " &
        "  CONCAT(TIMESTAMPDIFF(MONTH, r.ResidencyStartDate, CURDATE()), IF(TIMESTAMPDIFF(MONTH, r.ResidencyStartDate, CURDATE()) = 1, ' mo', ' mos')) " &
        "WHEN MOD(TIMESTAMPDIFF(MONTH, r.ResidencyStartDate, CURDATE()), 12) = 0 THEN " &
        "  CONCAT(FLOOR(TIMESTAMPDIFF(MONTH, r.ResidencyStartDate, CURDATE()) / 12), IF(FLOOR(TIMESTAMPDIFF(MONTH, r.ResidencyStartDate, CURDATE()) / 12) = 1, ' yr', ' yrs')) " &
        "ELSE " &
        "  CONCAT(FLOOR(TIMESTAMPDIFF(MONTH, r.ResidencyStartDate, CURDATE()) / 12), IF(FLOOR(TIMESTAMPDIFF(MONTH, r.ResidencyStartDate, CURDATE()) / 12) = 1, ' yr ', ' yrs '), " &
        "         MOD(TIMESTAMPDIFF(MONTH, r.ResidencyStartDate, CURDATE()), 12), IF(MOD(TIMESTAMPDIFF(MONTH, r.ResidencyStartDate, CURDATE()), 12) = 1, ' mo', ' mos')) " &
        "END"

    ''' <summary>
    ''' Computes human-readable length of residency in Barangay Maly from a ResidencyStartDate value.
    ''' Matches SQL_RESIDENCY_DURATION_EXPR formatting.
    ''' </summary>
    Public Shared Function FormatResidencyDuration(startDate As Date?) As String
        If Not startDate.HasValue Then Return "—"
        Dim s As Date = startDate.Value.Date
        Dim today As Date = DateTime.Today
        If s > today Then Return "—"

        Dim totalMonths As Integer = (today.Year - s.Year) * 12 + (today.Month - s.Month)
        If today.Day < s.Day Then totalMonths -= 1
        If totalMonths < 0 Then Return "—"
        If totalMonths = 0 Then Return "< 1 mo"

        Dim years As Integer = totalMonths \ 12
        Dim months As Integer = totalMonths Mod 12

        If years = 0 Then
            Return $"{months} {If(months = 1, "mo", "mos")}"
        ElseIf months = 0 Then
            Return $"{years} {If(years = 1, "yr", "yrs")}"
        Else
            Return $"{years} {If(years = 1, "yr", "yrs")} {months} {If(months = 1, "mo", "mos")}"
        End If
    End Function

    ''' <summary>
    ''' Standard hierarchy CASE expression ordering family roles:
    ''' Head -> Wife/Husband -> Son/Daughter -> Grand Son/Grand Daughter -> Mother/Father -> In laws -> Others.
    ''' </summary>
    Public Shared Function SQL_FAMILY_ROLE_ORDER(Optional columnExpr As String = "Position") As String
        Dim col As String = If(String.IsNullOrWhiteSpace(columnExpr), "Position", columnExpr.Trim())
        Return "CASE " &
               $"WHEN LOWER(TRIM({col})) IN ('head', 'former head') THEN 0 " &
               $"WHEN LOWER(TRIM({col})) IN ('wife', 'husband', 'spouse') THEN 1 " &
               $"WHEN LOWER(TRIM({col})) IN ('son', 'daughter', 'child') THEN 2 " &
               $"WHEN LOWER(TRIM({col})) IN ('grand son', 'grandson', 'grand daughter', 'granddaughter', 'grandchild') THEN 3 " &
               $"WHEN LOWER(TRIM({col})) IN ('mother', 'father', 'parent') THEN 4 " &
               $"WHEN LOWER(TRIM({col})) IN ('in laws', 'in-laws', 'in law', 'in-law') THEN 5 " &
               "ELSE 6 END"
    End Function

    Private Shared Function PrefixIfNeeded(value As String, prefix As String, ParamArray existingPrefixes As String()) As String
        Dim clean As String = If(value, "").Trim()
        If String.IsNullOrEmpty(clean) Then Return ""
        For Each p In existingPrefixes
            If clean.StartsWith(p, StringComparison.OrdinalIgnoreCase) Then Return clean
        Next
        Return prefix & " " & clean
    End Function

    Public Shared Function FormatAddress(streetName As String,
                                         houseNo As String,
                                         blockNo As String,
                                         lotNo As String,
                                         phaseNo As String,
                                         areaNo As String) As String
        Dim parts As New List(Of String)()
        If Not String.IsNullOrWhiteSpace(streetName) Then parts.Add(streetName.Trim())
        Dim h As String = PrefixIfNeeded(houseNo, "House", "House", "No.", "#")
        Dim b As String = PrefixIfNeeded(blockNo, "Blk", "Blk", "Block")
        Dim l As String = PrefixIfNeeded(lotNo, "Lot", "Lot")
        Dim ph As String = PrefixIfNeeded(phaseNo, "Phase", "Phase", "Ph")
        Dim ar As String = PrefixIfNeeded(areaNo, "Area", "Area")
        If h <> "" Then parts.Add(h)
        If b <> "" Then parts.Add(b)
        If l <> "" Then parts.Add(l)
        If ph <> "" Then parts.Add(ph)
        If ar <> "" Then parts.Add(ar)
        Return String.Join(", ", parts)
    End Function

    Public Shared Function FormatResidentName(lastName As String, firstName As String, Optional middleName As String = "") As String
        Dim ln As String = If(lastName, "").Trim()
        Dim fn As String = If(firstName, "").Trim()
        Dim mn As String = If(middleName, "").Trim()
        Dim firstPart As String = If(String.IsNullOrEmpty(mn), fn, fn & " " & mn).Trim()
        If String.IsNullOrEmpty(ln) Then Return firstPart
        If String.IsNullOrEmpty(firstPart) Then Return ln
        Return ln & ", " & firstPart
    End Function

    Public Function GetActiveStreetNames() As List(Of String)
        Dim list As New List(Of String)()
        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return list

            Dim query As String =
                "SELECT StreetName FROM streetnames " &
                "WHERE IFNULL(IsActive, 1) = 1 " &
                "ORDER BY StreetName ASC"

            Using cmd As New MySqlCommand(query, connection)
                Using rdr As MySqlDataReader = cmd.ExecuteReader()
                    While rdr.Read()
                        Dim nameVal As String = If(IsDBNull(rdr("StreetName")), "", rdr("StreetName").ToString().Trim())
                        If Not String.IsNullOrEmpty(nameVal) Then
                            list.Add(nameVal)
                        End If
                    End While
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("GetActiveStreetNames Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
        Return list
    End Function

    Public Function GetAllStreetNamesTable() As DataTable
        Dim dt As New DataTable()
        dt.Columns.Add("StreetId", GetType(Integer))
        dt.Columns.Add("StreetName", GetType(String))
        dt.Columns.Add("IsActive", GetType(Boolean))

        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dt

            Dim query As String =
                "SELECT StreetId, StreetName, IsActive " &
                "FROM streetnames " &
                "ORDER BY StreetName ASC"

            Using cmd As New MySqlCommand(query, connection)
                Using adapter As New MySqlDataAdapter(cmd)
                    dt.Clear()
                    adapter.Fill(dt)
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("GetAllStreetNamesTable Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
        Return dt
    End Function

    Public Function GetStreetIdByName(streetName As String) As Integer
        Dim connection As MySqlConnection = Nothing
        Try
            If String.IsNullOrWhiteSpace(streetName) Then Return -1
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return -1

            Using cmd As New MySqlCommand("SELECT StreetId FROM streetnames WHERE LOWER(TRIM(StreetName)) = LOWER(@Name) LIMIT 1", connection)
                cmd.Parameters.AddWithValue("@Name", streetName.Trim())
                Dim res = cmd.ExecuteScalar()
                If res IsNot Nothing AndAlso Not IsDBNull(res) Then
                    Return CInt(res)
                End If
            End Using
        Catch ex As Exception
            Debug.WriteLine("GetStreetIdByName Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
        Return -1
    End Function

    ''' <summary>
    ''' Ensures a street name exists (and is active) in the streetnames lookup table.
    ''' Used automatically when a user selects "Others" or imports a new street name via Excel.
    ''' </summary>
    Public Shared Function EnsureStreetNameExists(streetName As String,
                                                  Optional connection As MySqlConnection = Nothing,
                                                  Optional transaction As MySqlTransaction = Nothing) As String
        Dim cleanName As String = If(streetName, "").Trim()
        If String.IsNullOrEmpty(cleanName) Then Return ""

        Dim ownConn As Boolean = (connection Is Nothing)
        Try
            If ownConn Then
                connection = ConnectDB_Module.GetDatabaseConnection()
                If connection Is Nothing Then Return cleanName
            End If

            Dim existingId As Integer = -1
            Dim canonicalName As String = cleanName

            Using chkCmd As New MySqlCommand(
                "SELECT StreetId, StreetName FROM streetnames WHERE LOWER(TRIM(StreetName)) = LOWER(@Name) LIMIT 1",
                connection, transaction)
                chkCmd.Parameters.AddWithValue("@Name", cleanName)
                Using rdr As MySqlDataReader = chkCmd.ExecuteReader()
                    If rdr.Read() Then
                        existingId = CInt(rdr("StreetId"))
                        canonicalName = rdr("StreetName").ToString().Trim()
                    End If
                End Using
            End Using

            If existingId > 0 Then
                Using actCmd As New MySqlCommand(
                    "UPDATE streetnames SET IsActive = 1 WHERE StreetId = @Id AND IsActive = 0",
                    connection, transaction)
                    actCmd.Parameters.AddWithValue("@Id", existingId)
                    actCmd.ExecuteNonQuery()
                End Using
                Return canonicalName
            Else
                Using insCmd As New MySqlCommand(
                    "INSERT INTO streetnames (StreetName, IsActive) VALUES (@Name, 1)",
                    connection, transaction)
                    insCmd.Parameters.AddWithValue("@Name", cleanName)
                    insCmd.ExecuteNonQuery()
                End Using
                Return cleanName
            End If
        Catch ex As Exception
            Debug.WriteLine("EnsureStreetNameExists Error: " & ex.Message)
            Return cleanName
        Finally
            If ownConn AndAlso connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
    End Function

    Public Function AddStreetName(streetName As String) As Integer
        Dim connection As MySqlConnection = Nothing
        Try
            Dim cleanName As String = If(streetName, "").Trim()
            If String.IsNullOrWhiteSpace(cleanName) Then Return -1

            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return -1

            Using chkCmd As New MySqlCommand("SELECT StreetId FROM streetnames WHERE LOWER(TRIM(StreetName)) = LOWER(@Name) LIMIT 1", connection)
                chkCmd.Parameters.AddWithValue("@Name", cleanName)
                Dim existing = chkCmd.ExecuteScalar()
                If existing IsNot Nothing AndAlso Not IsDBNull(existing) Then
                    Return 0 ' Duplicate
                End If
            End Using

            Using insCmd As New MySqlCommand("INSERT INTO streetnames (StreetName, IsActive) VALUES (@Name, 1); SELECT LAST_INSERT_ID();", connection)
                insCmd.Parameters.AddWithValue("@Name", cleanName)
                Dim newIdObj = insCmd.ExecuteScalar()
                GlobalAuditLogger.Log("AddNewStreetName_Form", "ADD STREET NAME",
                    LogInForm.CurrentUsername & " added new street name: " & cleanName)
                If newIdObj IsNot Nothing AndAlso Not IsDBNull(newIdObj) Then
                    Return CInt(newIdObj)
                End If
            End Using
        Catch ex As Exception
            Debug.WriteLine("AddStreetName Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
        Return -1
    End Function

    Public Function UpdateStreetName(streetId As Integer, newName As String) As Boolean
        Dim connection As MySqlConnection = Nothing
        Dim transaction As MySqlTransaction = Nothing
        Try
            Dim cleanNew As String = If(newName, "").Trim()
            If streetId <= 0 OrElse String.IsNullOrWhiteSpace(cleanNew) Then Return False

            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return False

            transaction = connection.BeginTransaction()

            Dim oldName As String = ""
            Using oldCmd As New MySqlCommand("SELECT StreetName FROM streetnames WHERE StreetId = @Id LIMIT 1", connection, transaction)
                oldCmd.Parameters.AddWithValue("@Id", streetId)
                Dim oldObj = oldCmd.ExecuteScalar()
                If oldObj Is Nothing OrElse IsDBNull(oldObj) Then
                    transaction.Rollback()
                    Return False
                End If
                oldName = oldObj.ToString().Trim()
            End Using

            Using updCmd As New MySqlCommand("UPDATE streetnames SET StreetName = @NewName WHERE StreetId = @Id", connection, transaction)
                updCmd.Parameters.AddWithValue("@NewName", cleanNew)
                updCmd.Parameters.AddWithValue("@Id", streetId)
                updCmd.ExecuteNonQuery()
            End Using

            If Not String.IsNullOrEmpty(oldName) Then
                Using addrCmd As New MySqlCommand("UPDATE address SET StreetName = @NewName WHERE TRIM(StreetName) = @OldName", connection, transaction)
                    addrCmd.Parameters.AddWithValue("@NewName", cleanNew)
                    addrCmd.Parameters.AddWithValue("@OldName", oldName)
                    addrCmd.ExecuteNonQuery()
                End Using
            End If

            GlobalAuditLogger.Log("AddNewStreetName_Form", "UPDATE STREET NAME",
                LogInForm.CurrentUsername & " renamed street '" & oldName & "' to '" & cleanNew & "'",
                connection, transaction)

            transaction.Commit()
            Return True
        Catch ex As Exception
            Try
                If transaction IsNot Nothing Then transaction.Rollback()
            Catch
            End Try
            Debug.WriteLine("UpdateStreetName Error: " & ex.Message)
            Return False
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
    End Function

End Class
