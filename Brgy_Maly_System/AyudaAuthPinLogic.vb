Imports MySql.Data.MySqlClient
Imports System.Text

''' <summary>
''' Business logic for the Ayuda Authorization PIN system.
''' Only accounts with IsBarangayCaptain = 1 can set the PIN.
''' All Super Admin accounts must verify the PIN to access AyudaAdd_Form.
''' PIN is hashed with MD5 before storage (same as account passwords).
''' </summary>
Public Class AyudaAuthPinLogic

    ' ── Result types ─────────────────────────────────────────────────────────────

    Public Class PinResult
        Public Property IsSuccess As Boolean
        Public Property Message As String
        Public Sub New(success As Boolean, msg As String)
            IsSuccess = success
            Message = msg
        End Sub
    End Class

    Public Class PinStatusInfo
        ''' <summary>True if a PIN has been set in the database.</summary>
        Public Property IsPinSet As Boolean
        ''' <summary>When the PIN was last set.</summary>
        Public Property SetAt As DateTime?
        ''' <summary>When the PIN expires (Nothing = not set yet).</summary>
        Public Property ExpiresAt As DateTime?
        ''' <summary>True if the PIN exists but is past its expiry date.</summary>
        Public ReadOnly Property IsExpired As Boolean
            Get
                If Not IsPinSet Then Return False
                If Not ExpiresAt.HasValue Then Return False
                Return DateTime.Now > ExpiresAt.Value
            End Get
        End Property
        ''' <summary>Days remaining until expiry. Nothing if no expiry set.</summary>
        Public ReadOnly Property DaysRemaining As Integer?
            Get
                If Not ExpiresAt.HasValue Then Return Nothing
                Dim diff As Integer = CInt((ExpiresAt.Value - DateTime.Now).TotalDays)
                Return Math.Max(0, diff)
            End Get
        End Property
    End Class

    ' ── Hashing ──────────────────────────────────────────────────────────────────

    ''' <summary>
    ''' Hashes a plain-text PIN using MD5 — consistent with the rest of the system.
    ''' </summary>
    Private Shared Function HashPin(pin As String) As String
        Using md5 As New System.Security.Cryptography.MD5CryptoServiceProvider()
            Dim inputBytes As Byte() = Encoding.UTF8.GetBytes(pin)
            Dim hashBytes As Byte() = md5.ComputeHash(inputBytes)
            Dim sb As New StringBuilder()
            For Each b In hashBytes
                sb.Append(b.ToString("X2"))
            Next
            Return sb.ToString()
        End Using
    End Function

    ' ── Validation ───────────────────────────────────────────────────────────────

    ''' <summary>
    ''' Validates a candidate PIN before saving:
    ''' - Must be at least 8 characters
    ''' - Must not be the same as the current user's username
    ''' - Confirm PIN must match New PIN
    ''' Returns an empty string if valid, or the error message.
    ''' </summary>
    Public Shared Function ValidateNewPin(newPin As String, confirmPin As String) As String
        If String.IsNullOrWhiteSpace(newPin) Then
            Return "PIN cannot be empty."
        End If

        If newPin.Length < 8 Then
            Return "PIN must be at least 8 characters long."
        End If

        If newPin.Trim().ToLower() = LogInForm.CurrentUsername.Trim().ToLower() Then
            Return "PIN cannot be the same as your username."
        End If

        If newPin <> confirmPin Then
            Return "New PIN and Confirm PIN do not match."
        End If

        Return "" ' valid
    End Function

    ' ── Set PIN ──────────────────────────────────────────────────────────────────

    ''' <summary>
    ''' Saves a new Ayuda Authorization PIN set by the Barangay Captain.
    ''' Deletes any existing PIN row and inserts a fresh one.
    ''' expireDays: 0 = no expiry, 7 = weekly, 30 = monthly
    ''' </summary>
    Public Function SetPin(plainPin As String, expireDays As Integer) As PinResult
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then
                Return New PinResult(False, "Cannot connect to database.")
            End If

            Dim pinHash As String = HashPin(plainPin)

            ' Calculate expiry
            Dim expiresAt As Object = DBNull.Value
            If expireDays > 0 Then
                expiresAt = DateTime.Now.AddDays(expireDays)
            End If

            ' Delete old PIN (only one row ever exists)
            Using delCmd As New MySqlCommand("DELETE FROM AyudaAuthorizationPin", connection)
                delCmd.ExecuteNonQuery()
            End Using

            ' Insert new PIN
            Dim insertQuery As String =
                "INSERT INTO AyudaAuthorizationPin (PinHash, SetByUserId, SetAt, ExpiresAt) " &
                "VALUES (@PinHash, @SetByUserId, NOW(), @ExpiresAt)"

            Using cmd As New MySqlCommand(insertQuery, connection)
                cmd.Parameters.AddWithValue("@PinHash", pinHash)
                cmd.Parameters.AddWithValue("@SetByUserId", LogInForm.CurrentUserID)
                cmd.Parameters.AddWithValue("@ExpiresAt", expiresAt)
                cmd.ExecuteNonQuery()
            End Using

            GlobalAuditLogger.Log("AyudaAuthPin_Form", "SET AYUDA PIN",
                LogInForm.CurrentUsername & " set a new Ayuda Authorization PIN." &
                If(expireDays > 0, " Expires in " & expireDays & " days.", " No expiry set."))

            Return New PinResult(True, "Ayuda Authorization PIN has been set successfully.")

        Catch ex As Exception
            Debug.WriteLine("SetPin Error: " & ex.Message)
            Return New PinResult(False, "Error saving PIN: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
    End Function

    ' ── Verify PIN ───────────────────────────────────────────────────────────────

    ''' <summary>
    ''' Verifies a plain-text PIN entered by a Super Admin against the stored hash.
    ''' Returns False if no PIN is set, PIN is expired, or PIN does not match.
    ''' </summary>
    Public Function VerifyPin(plainPin As String) As PinResult
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then
                Return New PinResult(False, "Cannot connect to database.")
            End If

            Dim query As String =
                "SELECT PinHash, ExpiresAt FROM AyudaAuthorizationPin ORDER BY PinID DESC LIMIT 1"

            Using cmd As New MySqlCommand(query, connection)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If Not reader.Read() Then
                        Return New PinResult(False, "No Ayuda Authorization PIN has been set yet." & vbCrLf &
                                                    "Please ask the Barangay Captain to set a PIN first.")
                    End If

                    ' Check expiry
                    If Not IsDBNull(reader("ExpiresAt")) Then
                        Dim expiresAt As DateTime = CDate(reader("ExpiresAt"))
                        If DateTime.Now > expiresAt Then
                            Return New PinResult(False, "The Ayuda Authorization PIN has expired." & vbCrLf &
                                                        "Please ask the Barangay Captain to set a new PIN.")
                        End If
                    End If

                    ' Check hash
                    Dim storedHash As String = reader("PinHash").ToString()
                    Dim enteredHash As String = HashPin(plainPin)

                    If enteredHash.Equals(storedHash, StringComparison.OrdinalIgnoreCase) Then
                        GlobalAuditLogger.Log("AyudaAuthPin_Form", "AYUDA PIN VERIFIED",
                            LogInForm.CurrentUsername & " successfully verified the Ayuda Authorization PIN.")
                        Return New PinResult(True, "Authorization successful.")
                    Else
                        GlobalAuditLogger.Log("AyudaAuthPin_Form", "AYUDA PIN FAILED",
                            LogInForm.CurrentUsername & " entered an incorrect Ayuda Authorization PIN.")
                        Return New PinResult(False, "Incorrect PIN. Access denied.")
                    End If
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("VerifyPin Error: " & ex.Message)
            Return New PinResult(False, "Error verifying PIN: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
    End Function

    ' ── Get PIN Status ────────────────────────────────────────────────────────────

    ''' <summary>
    ''' Returns metadata about the current stored PIN (set date, expiry, expired flag).
    ''' Used by the form to display status to the Barangay Captain.
    ''' </summary>
    Public Function GetPinStatus() As PinStatusInfo
        Dim info As New PinStatusInfo()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return info

            Dim query As String =
                "SELECT SetAt, ExpiresAt FROM AyudaAuthorizationPin ORDER BY PinID DESC LIMIT 1"

            Using cmd As New MySqlCommand(query, connection)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        info.IsPinSet = True
                        info.SetAt = CDate(reader("SetAt"))
                        If Not IsDBNull(reader("ExpiresAt")) Then
                            info.ExpiresAt = CDate(reader("ExpiresAt"))
                        End If
                    End If
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("GetPinStatus Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return info
    End Function

    ' ── Check Captain Flag ────────────────────────────────────────────────────────

    ''' <summary>
    ''' Checks the IsBarangayCaptain flag from the DB for the given UserId.
    ''' Used at login time to populate LogInForm.IsBarangayCaptain.
    ''' </summary>
    Public Shared Function LoadIsCaptainFlag(userId As Integer) As Boolean
        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return False

            Using cmd As New MySqlCommand(
                "SELECT IsBarangayCaptain FROM UserAccounts WHERE UserId = @UserId LIMIT 1",
                connection)
                cmd.Parameters.AddWithValue("@UserId", userId)
                Dim val = cmd.ExecuteScalar()
                If val IsNot Nothing AndAlso Not IsDBNull(val) Then
                    Return CBool(val)
                End If
            End Using
        Catch ex As Exception
            Debug.WriteLine("LoadIsCaptainFlag Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
        Return False
    End Function

End Class
