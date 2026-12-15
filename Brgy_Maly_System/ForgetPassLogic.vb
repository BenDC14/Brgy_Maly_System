Imports MySql.Data.MySqlClient
Imports System.Text

''' <summary>
''' Forget Password Logic - Handles user verification using their multi-text-number security code.
''' </summary>
Public Class ForgetPassLogic

    Public Class PasswordResetResult
        Public Property IsSuccess As Boolean
        Public Property Message As String
        Public Property ErrorCode As Integer
        Public Property Username As String

        Public Sub New()
            IsSuccess = False
            Message = ""
            ErrorCode = 0
            Username = ""
        End Sub
    End Class

    ''' <summary>
    ''' Verifies user account (Admin or Super Admin) using Username AND Multi-Text-Number Security Code
    ''' </summary>
    Public Function SearchUserWithSecurityKey(username As String, securityKey As String) As PasswordResetResult
        Dim result As New PasswordResetResult()
        Dim connection As MySqlConnection = Nothing

        Try
            If String.IsNullOrWhiteSpace(username) Then
                result.ErrorCode = 1
                result.Message = "Please enter your username."
                Return result
            End If

            If String.IsNullOrWhiteSpace(securityKey) Then
                result.ErrorCode = 1
                result.Message = "Please enter your Account Unique Security Code."
                Return result
            End If

            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then
                result.ErrorCode = 3
                result.Message = "Unable to connect to database."
                Return result
            End If

            ' Encrypt the inputted key to compare against database hex string
            Dim encryptedInputKey As String = ManageAllAccountsLogic.EncryptSecurityKey(securityKey.Trim())

            ' Query user matching Username AND SecurityKey
            Dim query As String =
                "SELECT UserId, Username, FirstName, LastName, Role, SecurityKey FROM UserAccounts " &
                "WHERE Username = @Username " &
                "AND (SecurityKey = @EncKey OR SecurityKey = @PlainKey) LIMIT 1"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@Username", username.Trim())
                cmd.Parameters.AddWithValue("@EncKey", encryptedInputKey)
                cmd.Parameters.AddWithValue("@PlainKey", securityKey.Trim())

                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        result.IsSuccess = True
                        result.Username = reader("Username").ToString()
                        result.Message = "Identity verified successfully! Please enter your new password."
                        result.ErrorCode = 0
                    Else
                        result.IsSuccess = False
                        result.ErrorCode = 1
                        result.Message = "Invalid Username or Security Code. Password reset denied."
                    End If
                End Using
            End Using

        Catch ex As Exception
            result.ErrorCode = 3
            result.Message = "Database error: " & ex.Message
            Debug.WriteLine("SearchUserWithSecurityKey Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return result
    End Function

    Public Function ValidatePasswords(newPassword As String, confirmPassword As String) As PasswordResetResult
        Dim result As New PasswordResetResult()

        If String.IsNullOrWhiteSpace(newPassword) OrElse String.IsNullOrWhiteSpace(confirmPassword) Then
            result.ErrorCode = 1
            result.Message = "Please enter both new password fields."
            Return result
        End If

        If newPassword <> confirmPassword Then
            result.ErrorCode = 2
            result.Message = "Passwords do not match."
            Return result
        End If

        If newPassword.Length < 6 Then
            result.ErrorCode = 1
            result.Message = "Password must be at least 6 characters long."
            Return result
        End If

        result.IsSuccess = True
        result.Message = "Passwords are valid."
        result.ErrorCode = 0
        Return result
    End Function

    Public Function UpdatePassword(username As String, newPassword As String) As PasswordResetResult
        Dim result As New PasswordResetResult()
        Dim connection As MySqlConnection = Nothing

        Try
            If String.IsNullOrWhiteSpace(username) OrElse String.IsNullOrWhiteSpace(newPassword) Then
                result.ErrorCode = 1
                result.Message = "Username and password are required."
                Return result
            End If

            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then
                result.ErrorCode = 3
                result.Message = "Unable to connect to database."
                Return result
            End If

            Dim hashedPassword As String = HashPassword(newPassword)

            Dim query As String = "UPDATE UserAccounts SET Password = @Password, UpdatedAt = NOW() WHERE Username = @Username"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@Password", hashedPassword)
                cmd.Parameters.AddWithValue("@Username", username)

                Dim rowsAffected As Integer = cmd.ExecuteNonQuery()

                If rowsAffected > 0 Then
                    GlobalAuditLogger.Log("ForgetPass", "RESET PASSWORD",
                    "User reset password for account: " & username)

                    result.IsSuccess = True
                    result.Message = "Password has been updated successfully."
                    result.ErrorCode = 0
                Else
                    GlobalAuditLogger.Log("ForgetPass", "RESET PASSWORD",
                    "User failed to reset password for account: " & username)
                    result.ErrorCode = 1
                    result.Message = "Failed to update password. User account not found."
                End If
            End Using

        Catch ex As Exception
            result.ErrorCode = 3
            result.Message = "Database error: " & ex.Message
            Debug.WriteLine("UpdatePassword Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return result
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
