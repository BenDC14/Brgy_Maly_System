Imports System.Collections.Generic
Imports System.Transactions
Imports MySql.Data.MySqlClient

Public Class ManageAllAccountsLogic

    Public Class FormPermissionData
        Public Property FormID As Integer
        Public Property CanView As Boolean
        Public Property CanAdd As Boolean
        Public Property CanEdit As Boolean
        Public Property CanDelete As Boolean
    End Class

    Public Class AdminModuleDef
        Public Property FormName As String
        Public Property FormClass As String
        Public Property AllowView As Boolean
        Public Property AllowAdd As Boolean
        Public Property AllowEdit As Boolean
        Public Property AllowDelete As Boolean

        Public Sub New(name As String, formClass As String, allowView As Boolean, allowAdd As Boolean, allowEdit As Boolean, allowDelete As Boolean)
            Me.FormName = name
            Me.FormClass = formClass
            Me.AllowView = allowView
            Me.AllowAdd = allowAdd
            Me.AllowEdit = allowEdit
            Me.AllowDelete = allowDelete
        End Sub
    End Class

    Public Shared ReadOnly CanonicalAdminModules As New List(Of AdminModuleDef) From {
        New AdminModuleDef("Resident Management", "ResidentMain_Form", True, True, True, True),
        New AdminModuleDef("Resident Import", "ResidentImport_Form", True, True, False, False),
        New AdminModuleDef("Household Management", "HouseholdMain_Form", True, True, True, True),
        New AdminModuleDef("Household Import", "HouseholdImport_Form", True, True, False, False),
        New AdminModuleDef("Household Families", "HouseholdViewFamily_Form", True, True, True, False),
        New AdminModuleDef("Ayuda Distribution", "AyudaMain_Form", True, True, False, True),
        New AdminModuleDef("Ayuda Audit", "AyudaAudit_Form", True, False, False, True),
        New AdminModuleDef("Reports Generation", "ReportsMain_Form", True, True, True, False),
        New AdminModuleDef("View Generated Reports", "ViewGeneratedReports_Form", True, False, False, False)
    }

    Private Shared ReadOnly CIPHER_KEY As Byte() = System.Text.Encoding.UTF8.GetBytes("BrgyMalyKey2026!")

    ''' <summary>
    ''' Generates a multi-text-number Security Code (e.g. SEC-8A9K-4X2P) for Admin and Super Admin accounts
    ''' </summary>
    Public Shared Function GenerateSecurityKey() As String
        Const chars As String = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789"
        Dim random As New Random()
        Dim part1 As New System.Text.StringBuilder()
        Dim part2 As New System.Text.StringBuilder()

        For i As Integer = 1 To 4
            part1.Append(chars(random.Next(chars.Length)))
            part2.Append(chars(random.Next(chars.Length)))
        Next

        Return "SEC-" & part1.ToString() & "-" & part2.ToString()
    End Function

    ''' <summary>
    ''' Encrypts readable Security Key into scrambled Hex string for DB storage
    ''' </summary>
    Public Shared Function EncryptSecurityKey(plainText As String) As String
        If String.IsNullOrWhiteSpace(plainText) Then Return ""
        Try
            Dim bytes As Byte() = System.Text.Encoding.UTF8.GetBytes(plainText)
            For i As Integer = 0 To bytes.Length - 1
                bytes(i) = bytes(i) Xor CIPHER_KEY(i Mod CIPHER_KEY.Length)
            Next
            Return BitConverter.ToString(bytes).Replace("-", "")
        Catch ex As Exception
            Debug.WriteLine("EncryptSecurityKey Error: " & ex.Message)
            Return plainText
        End Try
    End Function

    ''' <summary>
    ''' Decrypts database Hex string back into readable Security Key for Super Admin UI
    ''' </summary>
    Public Shared Function DecryptSecurityKey(hexText As String) As String
        If String.IsNullOrWhiteSpace(hexText) Then Return ""
        Try
            If hexText.Length Mod 2 <> 0 Then Return hexText
            Dim bytes(hexText.Length \ 2 - 1) As Byte
            For i As Integer = 0 To bytes.Length - 1
                bytes(i) = Convert.ToByte(hexText.Substring(i * 2, 2), 16)
            Next
            For i As Integer = 0 To bytes.Length - 1
                bytes(i) = bytes(i) Xor CIPHER_KEY(i Mod CIPHER_KEY.Length)
            Next
            Return System.Text.Encoding.UTF8.GetString(bytes)
        Catch ex As Exception
            Debug.WriteLine("DecryptSecurityKey Error: " & ex.Message)
            Return hexText
        End Try
    End Function

    Public Function GetAllAdminAccounts() As DataTable
        Dim dataTable As New DataTable()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable

            Dim query As String =
                "SELECT UserId, FirstName, LastName, Username, Role, SecurityKey, IsActive, IsBarangayCaptain, CreatedAt " &
                "FROM UserAccounts " &
                "WHERE (Role = 'Admin' OR Role = 'Super Admin') " &
                "AND UserId <> @CurrentUserId " &
                "ORDER BY FirstName"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@CurrentUserId", LogInForm.CurrentUserID)
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dataTable)
                End Using
            End Using

            ' Decrypt Security Keys for UI Display
            For Each row As DataRow In dataTable.Rows
                If Not IsDBNull(row("SecurityKey")) Then
                    row("SecurityKey") = DecryptSecurityKey(row("SecurityKey").ToString())
                End If
            Next

        Catch ex As Exception
            Debug.WriteLine("GetAllAdminAccounts Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return dataTable
    End Function

    Public Function SearchAdminAccounts(searchTerm As String) As DataTable
        Dim dataTable As New DataTable()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable

            Dim encryptedSearch As String = EncryptSecurityKey(searchTerm)

            Dim query As String =
                "SELECT UserId, FirstName, LastName, Username, Role, SecurityKey, IsActive, IsBarangayCaptain, CreatedAt " &
                "FROM UserAccounts " &
                "WHERE (Role = 'Admin' OR Role = 'Super Admin') " &
                "AND UserId <> @CurrentUserId " &
                "AND (FirstName LIKE @Search OR LastName LIKE @Search OR Username LIKE @Search OR SecurityKey LIKE @EncSearch) " &
                "ORDER BY FirstName"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@CurrentUserId", LogInForm.CurrentUserID)
                cmd.Parameters.AddWithValue("@Search", "%" & searchTerm & "%")
                cmd.Parameters.AddWithValue("@EncSearch", "%" & encryptedSearch & "%")

                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dataTable)
                End Using
            End Using

            For Each row As DataRow In dataTable.Rows
                If Not IsDBNull(row("SecurityKey")) Then
                    row("SecurityKey") = DecryptSecurityKey(row("SecurityKey").ToString())
                End If
            Next

        Catch ex As Exception
            Debug.WriteLine("SearchAdminAccounts Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return dataTable
    End Function

    Public Function ValidateAccountData(firstName As String, lastName As String, username As String, password As String, role As String, isAddMode As Boolean) As String
        If String.IsNullOrWhiteSpace(firstName) Then
            Return "Please enter first name."
        End If

        If String.IsNullOrWhiteSpace(lastName) Then
            Return "Please enter last name."
        End If

        If String.IsNullOrWhiteSpace(username) Then
            Return "Please enter username."
        End If

        If isAddMode AndAlso String.IsNullOrWhiteSpace(password) Then
            Return "Please enter password."
        End If

        ' Password strength rules (apply when a new password is being set)
        If Not String.IsNullOrWhiteSpace(password) Then
            If password.Length < 8 Then
                Return "Password must be at least 8 characters long."
            End If
            If password.Trim().ToLower() = username.Trim().ToLower() Then
                Return "Password cannot be the same as the username."
            End If
        End If

        If String.IsNullOrWhiteSpace(role) Then
            Return "Please select a role."
        End If

        Return ""
    End Function

    Public Function CanCurrentUserModifyTarget(targetUserId As Integer, targetRole As String, targetIsCaptain As Boolean, targetUsername As String) As Boolean
        If targetUserId <= 0 OrElse targetUserId = LogInForm.CurrentUserID Then
            Return False
        End If

        Dim cleanRole As String = If(targetRole, "").Trim()
        Dim cleanUser As String = If(targetUsername, "").Trim()
        Dim isTargetSuper As Boolean = cleanRole.Equals("Super Admin", StringComparison.OrdinalIgnoreCase)
        Dim isRecovery As Boolean = cleanUser.Equals("RecoveryAdmin", StringComparison.OrdinalIgnoreCase)

        If LogInForm.IsBarangayCaptain Then
            Return True
        End If

        ' Non-captain Super Admins cannot modify other Super Admins, Captain, or RecoveryAdmin
        If isTargetSuper OrElse targetIsCaptain OrElse isRecovery Then
            Return False
        End If

        Return True
    End Function

    Public Function CanCurrentUserArchiveTarget(targetUserId As Integer, targetRole As String, targetIsCaptain As Boolean, targetUsername As String) As Boolean
        Dim cleanUser As String = If(targetUsername, "").Trim()
        If cleanUser.Equals("RecoveryAdmin", StringComparison.OrdinalIgnoreCase) Then
            Return False
        End If

        Return CanCurrentUserModifyTarget(targetUserId, targetRole, targetIsCaptain, targetUsername)
    End Function

    Private Function CanCurrentUserModifyById(connection As MySqlConnection, targetUserId As Integer, forArchive As Boolean) As Boolean
        If targetUserId <= 0 OrElse targetUserId = LogInForm.CurrentUserID Then
            Return False
        End If

        Using cmd As New MySqlCommand(
            "SELECT Role, IsBarangayCaptain, Username FROM UserAccounts WHERE UserId = @UserId LIMIT 1",
            connection)
            cmd.Parameters.AddWithValue("@UserId", targetUserId)
            Using rdr As MySqlDataReader = cmd.ExecuteReader()
                If Not rdr.Read() Then
                    Return False
                End If
                Dim role As String = If(IsDBNull(rdr("Role")), "", rdr("Role").ToString())
                Dim isCap As Boolean = Not IsDBNull(rdr("IsBarangayCaptain")) AndAlso CBool(rdr("IsBarangayCaptain"))
                Dim uname As String = If(IsDBNull(rdr("Username")), "", rdr("Username").ToString())

                If forArchive Then
                    Return CanCurrentUserArchiveTarget(targetUserId, role, isCap, uname)
                Else
                    Return CanCurrentUserModifyTarget(targetUserId, role, isCap, uname)
                End If
            End Using
        End Using
    End Function

    Private Sub EnsureCanonicalFormsInDb(connection As MySqlConnection)
        For Each modDef In CanonicalAdminModules
            Dim foundId As Integer = -1
            Dim isActive As Boolean = False

            Using chkCmd As New MySqlCommand("SELECT FormID, IsActive FROM Forms WHERE FormClass = @FormClass LIMIT 1", connection)
                chkCmd.Parameters.AddWithValue("@FormClass", modDef.FormClass)
                Using rdr As MySqlDataReader = chkCmd.ExecuteReader()
                    If rdr.Read() Then
                        foundId = CInt(rdr("FormID"))
                        isActive = Not IsDBNull(rdr("IsActive")) AndAlso CBool(rdr("IsActive"))
                    End If
                End Using
            End Using

            If foundId = -1 Then
                Using insCmd As New MySqlCommand(
                    "INSERT INTO Forms (FormName, FormDescription, FormClass, IsActive, CreatedAt) " &
                    "VALUES (@FormName, @FormDescription, @FormClass, 1, NOW())",
                    connection)
                    insCmd.Parameters.AddWithValue("@FormName", modDef.FormName)
                    insCmd.Parameters.AddWithValue("@FormDescription", modDef.FormName & " Module")
                    insCmd.Parameters.AddWithValue("@FormClass", modDef.FormClass)
                    insCmd.ExecuteNonQuery()
                End Using
            ElseIf Not isActive Then
                Using actCmd As New MySqlCommand("UPDATE Forms SET IsActive = 1 WHERE FormID = @FormID", connection)
                    actCmd.Parameters.AddWithValue("@FormID", foundId)
                    actCmd.ExecuteNonQuery()
                End Using
            End If
        Next
    End Sub

    Public Function GetAllAvailableForms() As DataTable
        Dim dataTable As New DataTable()
        dataTable.Columns.Add("FormID", GetType(Integer))
        dataTable.Columns.Add("FormName", GetType(String))
        dataTable.Columns.Add("FormClass", GetType(String))
        dataTable.Columns.Add("AllowView", GetType(Boolean))
        dataTable.Columns.Add("AllowAdd", GetType(Boolean))
        dataTable.Columns.Add("AllowEdit", GetType(Boolean))
        dataTable.Columns.Add("AllowDelete", GetType(Boolean))

        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable

            EnsureCanonicalFormsInDb(connection)

            Dim formIdMap As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
            Using cmd As New MySqlCommand("SELECT FormID, FormClass FROM Forms WHERE IsActive = 1", connection)
                Using rdr As MySqlDataReader = cmd.ExecuteReader()
                    While rdr.Read()
                        Dim fClass As String = rdr("FormClass").ToString().Trim()
                        If Not formIdMap.ContainsKey(fClass) Then
                            formIdMap(fClass) = CInt(rdr("FormID"))
                        End If
                    End While
                End Using
            End Using

            For Each modDef In CanonicalAdminModules
                If formIdMap.ContainsKey(modDef.FormClass) Then
                    dataTable.Rows.Add(
                        formIdMap(modDef.FormClass),
                        modDef.FormName,
                        modDef.FormClass,
                        modDef.AllowView,
                        modDef.AllowAdd,
                        modDef.AllowEdit,
                        modDef.AllowDelete
                    )
                End If
            Next

        Catch ex As Exception
            Debug.WriteLine("GetAllAvailableForms Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return dataTable
    End Function

    Public Function GetUserPermissionRows(userId As Integer) As Dictionary(Of Integer, FormPermissionData)
        Dim permissions As New Dictionary(Of Integer, FormPermissionData)
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return permissions

            Dim query As String =
                "SELECT FormID, CanView, CanAdd, CanEdit, CanDelete " &
                "FROM UserPermissions " &
                "WHERE UserId = @UserId"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@UserId", userId)

                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        Dim permission As New FormPermissionData With {
                            .FormID = CInt(reader("FormID")),
                            .CanView = CBool(reader("CanView")),
                            .CanAdd = CBool(reader("CanAdd")),
                            .CanEdit = CBool(reader("CanEdit")),
                            .CanDelete = CBool(reader("CanDelete"))
                        }

                        permissions(permission.FormID) = permission
                    End While
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("GetUserPermissionRows Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return permissions
    End Function

    Public Function AddAdminAccount(firstName As String, lastName As String, username As String, password As String, role As String, securityKey As String, Optional isBarangayCaptain As Boolean = False) As Integer
        Dim connection As MySqlConnection = Nothing

        Try
            If Not LogInForm.IsBarangayCaptain AndAlso
               (If(role, "").Trim().Equals("Super Admin", StringComparison.OrdinalIgnoreCase) OrElse isBarangayCaptain) Then
                Return -1
            End If

            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return -1

            Dim checkQuery As String = "SELECT COUNT(*) FROM UserAccounts WHERE Username = @Username"

            Using checkCmd As New MySqlCommand(checkQuery, connection)
                checkCmd.Parameters.AddWithValue("@Username", username)

                If CInt(checkCmd.ExecuteScalar()) > 0 Then
                    Return -1
                End If
            End Using

            ' If marking as captain, clear any existing captain flag first
            If isBarangayCaptain Then
                Using clearCmd As New MySqlCommand(
                    "UPDATE UserAccounts SET IsBarangayCaptain = 0 WHERE IsBarangayCaptain = 1",
                    connection)
                    clearCmd.ExecuteNonQuery()
                End Using
            End If

            Dim hashedPassword As String = HashPassword(password)
            If String.IsNullOrWhiteSpace(securityKey) Then securityKey = GenerateSecurityKey()

            Dim encryptedKey As String = EncryptSecurityKey(securityKey)

            Dim query As String =
                "INSERT INTO UserAccounts (FirstName, LastName, Username, Password, Role, SecurityKey, IsBarangayCaptain, IsActive, CreatedAt) " &
                "VALUES (@FirstName, @LastName, @Username, @Password, @Role, @SecurityKey, @IsBarangayCaptain, 1, NOW()); " &
                "SELECT LAST_INSERT_ID();"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@FirstName", firstName)
                cmd.Parameters.AddWithValue("@LastName", lastName)
                cmd.Parameters.AddWithValue("@Username", username)
                cmd.Parameters.AddWithValue("@Password", hashedPassword)
                cmd.Parameters.AddWithValue("@Role", role)
                cmd.Parameters.AddWithValue("@SecurityKey", encryptedKey)
                cmd.Parameters.AddWithValue("@IsBarangayCaptain", If(isBarangayCaptain, 1, 0))

                Dim result = cmd.ExecuteScalar()

                GlobalAuditLogger.Log("ManageAllAccounts_Form", "ADD USER ACCOUNT",
                LogInForm.CurrentUsername & " created new user account for: " & username & " (Role: " & role & ")" &
                If(isBarangayCaptain, " [Marked as Barangay Captain]", ""))

                If result IsNot Nothing Then
                    Return CInt(result)
                End If
            End Using

        Catch ex As Exception
            Debug.WriteLine("AddAdminAccount Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return -1
    End Function

    Public Function UpdateAdminAccount(userId As Integer, firstName As String, lastName As String, username As String, password As String, role As String, securityKey As String, Optional isBarangayCaptain As Boolean = False, Optional isActive As Boolean = True) As Boolean
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return False

            If Not CanCurrentUserModifyById(connection, userId, False) Then
                Return False
            End If

            If Not LogInForm.IsBarangayCaptain AndAlso
               (If(role, "").Trim().Equals("Super Admin", StringComparison.OrdinalIgnoreCase) OrElse isBarangayCaptain) Then
                Return False
            End If

            Dim existingUsername As String = ""
            Using unameCmd As New MySqlCommand("SELECT Username FROM UserAccounts WHERE UserId = @UserId LIMIT 1", connection)
                unameCmd.Parameters.AddWithValue("@UserId", userId)
                Dim uObj = unameCmd.ExecuteScalar()
                If uObj IsNot Nothing AndAlso Not IsDBNull(uObj) Then
                    existingUsername = uObj.ToString().Trim()
                End If
            End Using

            If existingUsername.Equals("RecoveryAdmin", StringComparison.OrdinalIgnoreCase) AndAlso Not isActive Then
                isActive = True
            End If

            Dim checkQuery As String =
                "SELECT COUNT(*) FROM UserAccounts " &
                "WHERE Username = @Username AND UserId <> @UserId"

            Using checkCmd As New MySqlCommand(checkQuery, connection)
                checkCmd.Parameters.AddWithValue("@Username", username)
                checkCmd.Parameters.AddWithValue("@UserId", userId)

                If CInt(checkCmd.ExecuteScalar()) > 0 Then
                    Return False
                End If
            End Using

            ' If marking this account as captain, clear the flag on all other accounts first
            If isBarangayCaptain Then
                Using clearCmd As New MySqlCommand(
                    "UPDATE UserAccounts SET IsBarangayCaptain = 0 WHERE IsBarangayCaptain = 1 AND UserId <> @UserId",
                    connection)
                    clearCmd.Parameters.AddWithValue("@UserId", userId)
                    clearCmd.ExecuteNonQuery()
                End Using
            End If

            Dim encryptedKey As String = EncryptSecurityKey(securityKey)

            Dim query As String =
                "UPDATE UserAccounts SET " &
                "FirstName = @FirstName, " &
                "LastName = @LastName, " &
                "Username = @Username, " &
                "Role = @Role, " &
                "SecurityKey = @SecurityKey, " &
                "IsBarangayCaptain = @IsBarangayCaptain, " &
                "IsActive = @IsActive"

            If Not String.IsNullOrWhiteSpace(password) Then
                query &= ", Password = @Password"
            End If

            query &= ", UpdatedAt = NOW() WHERE UserId = @UserId"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@FirstName", firstName)
                cmd.Parameters.AddWithValue("@LastName", lastName)
                cmd.Parameters.AddWithValue("@Username", username)
                cmd.Parameters.AddWithValue("@Role", role)
                cmd.Parameters.AddWithValue("@SecurityKey", encryptedKey)
                cmd.Parameters.AddWithValue("@IsBarangayCaptain", If(isBarangayCaptain, 1, 0))
                cmd.Parameters.AddWithValue("@IsActive", If(isActive, 1, 0))

                If Not String.IsNullOrWhiteSpace(password) Then
                    cmd.Parameters.AddWithValue("@Password", HashPassword(password))
                End If

                cmd.Parameters.AddWithValue("@UserId", userId)
                cmd.ExecuteNonQuery()

                GlobalAuditLogger.Log("ManageAllAccounts_Form", "UPDATE USER ACCOUNT",
                    LogInForm.CurrentUsername & " updated user account (ID: " & userId & "): " & username &
                    If(isBarangayCaptain, " [Marked as Barangay Captain]", "") &
                    If(isActive, " [Active]", " [Archived]"))

                Return True
            End Using

        Catch ex As Exception
            Debug.WriteLine("UpdateAdminAccount Error: " & ex.Message)
            Return False
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
    End Function

    Public Function ArchiveAccount(userId As Integer) As Boolean
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return False

            If Not CanCurrentUserModifyById(connection, userId, True) Then
                Return False
            End If

            Dim query As String =
                "UPDATE UserAccounts " &
                "SET IsActive = 0, UpdatedAt = NOW() " &
                "WHERE UserId = @UserId"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@UserId", userId)
                cmd.ExecuteNonQuery()

                GlobalAuditLogger.Log("ManageAllAccounts_Form", "ARCHIVE USER ACCOUNT",
                LogInForm.CurrentUsername & " archived/deactivated user account (ID: " & userId & ")")
                Return True
            End Using

        Catch ex As Exception
            Debug.WriteLine("ArchiveAccount Error: " & ex.Message)
            Return False
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
    End Function

    Public Function AssignFormPermissionsToUser(userId As Integer, permissions As List(Of FormPermissionData), assignedBy As Integer) As Boolean
        Dim connection As MySqlConnection = Nothing

        Try
            If userId <= 0 OrElse userId = LogInForm.CurrentUserID Then Return False

            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return False

            If Not CanCurrentUserModifyById(connection, userId, False) Then
                Return False
            End If

            Dim deleteQuery As String = "DELETE FROM UserPermissions WHERE UserId = @UserId"

            Using deleteCmd As New MySqlCommand(deleteQuery, connection)
                deleteCmd.Parameters.AddWithValue("@UserId", userId)
                deleteCmd.ExecuteNonQuery()
            End Using

            For Each permission In permissions
                If permission.CanAdd OrElse permission.CanEdit OrElse permission.CanDelete Then
                    permission.CanView = True
                End If

                Dim insertQuery As String =
                    "INSERT INTO UserPermissions " &
                    "(UserId, FormID, CanView, CanAdd, CanEdit, CanDelete, AssignedBy, AssignedAt) " &
                    "VALUES " &
                    "(@UserId, @FormID, @CanView, @CanAdd, @CanEdit, @CanDelete, @AssignedBy, NOW())"

                Using insertCmd As New MySqlCommand(insertQuery, connection)
                    insertCmd.Parameters.AddWithValue("@UserId", userId)
                    insertCmd.Parameters.AddWithValue("@FormID", permission.FormID)
                    insertCmd.Parameters.AddWithValue("@CanView", If(permission.CanView, 1, 0))
                    insertCmd.Parameters.AddWithValue("@CanAdd", If(permission.CanAdd, 1, 0))
                    insertCmd.Parameters.AddWithValue("@CanEdit", If(permission.CanEdit, 1, 0))
                    insertCmd.Parameters.AddWithValue("@CanDelete", If(permission.CanDelete, 1, 0))
                    insertCmd.Parameters.AddWithValue("@AssignedBy", assignedBy)

                    insertCmd.ExecuteNonQuery()
                End Using
            Next

            Return True

        Catch ex As Exception
            Debug.WriteLine("AssignFormPermissionsToUser Error: " & ex.Message)
            Return False
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
    End Function

    Private Function HashPassword(password As String) As String
        Using md5 As New System.Security.Cryptography.MD5CryptoServiceProvider()
            Dim inputBytes As Byte() = System.Text.Encoding.UTF8.GetBytes(password)
            Dim hashBytes As Byte() = md5.ComputeHash(inputBytes)
            Dim hashString As New System.Text.StringBuilder()

            For Each b In hashBytes
                hashString.Append(b.ToString("X2"))
            Next

            Return hashString.ToString()
        End Using
    End Function

End Class
