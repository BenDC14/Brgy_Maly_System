Imports System.IO
Imports System.Security.Cryptography
Imports System.Text
Imports System.Windows.Forms
Imports MySql.Data.MySqlClient

Public Class DbConfigSettings
    Public Property Server As String = "localhost"
    Public Property Port As Integer = 3306
    Public Property Username As String = "root"
    Public Property Password As String = ""
    Public Property Database As String = "barangay_maly"
End Class

''' <summary>
''' Manages encrypted database connection settings stored in dbconfig.dat.
''' Falls back seamlessly to localhost/root/barangay_maly when no config file exists.
''' </summary>
Public Module DbConfigManager

    Private Const CONFIG_FILE_NAME As String = "dbconfig.dat"
    Private ReadOnly CONFIG_MAGIC As Byte() = {&H42, &H4D, &H44, &H42} ' "BMDB"
    Private ReadOnly AES_KEY As Byte() = Encoding.UTF8.GetBytes("BrgyMaly@DbCfg!2026#Secure$Key99") ' 32 bytes (AES-256)

    Public Function GetConfigFilePath() As String
        Return Path.Combine(Application.StartupPath, CONFIG_FILE_NAME)
    End Function

    Public Function ConfigFileExists() As Boolean
        Return File.Exists(GetConfigFilePath())
    End Function

    Public Function CreateDefaultConfig() As DbConfigSettings
        Return New DbConfigSettings() With {
            .Server = "localhost",
            .Port = 3306,
            .Username = "root",
            .Password = "",
            .Database = "barangay_maly"
        }
    End Function

    Public Function LoadConfig() As DbConfigSettings
        Dim filePath As String = GetConfigFilePath()
        If Not File.Exists(filePath) Then
            Return CreateDefaultConfig()
        End If

        Try
            Dim fileBytes As Byte() = File.ReadAllBytes(filePath)
            If fileBytes.Length <= CONFIG_MAGIC.Length + 16 Then
                Return CreateDefaultConfig()
            End If

            For i As Integer = 0 To CONFIG_MAGIC.Length - 1
                If fileBytes(i) <> CONFIG_MAGIC(i) Then
                    Return CreateDefaultConfig()
                End If
            Next

            Dim iv(15) As Byte
            Array.Copy(fileBytes, CONFIG_MAGIC.Length, iv, 0, 16)

            Dim cipherLen As Integer = fileBytes.Length - CONFIG_MAGIC.Length - 16
            Dim cipherBytes(cipherLen - 1) As Byte
            Array.Copy(fileBytes, CONFIG_MAGIC.Length + 16, cipherBytes, 0, cipherLen)

            Dim plainText As String
            Using aes As Aes = Aes.Create()
                aes.KeySize = 256
                aes.BlockSize = 128
                aes.Mode = CipherMode.CBC
                aes.Padding = PaddingMode.PKCS7
                aes.Key = AES_KEY
                aes.IV = iv

                Using ms As New MemoryStream()
                    Using decryptor As ICryptoTransform = aes.CreateDecryptor()
                        Using cs As New CryptoStream(New MemoryStream(cipherBytes), decryptor, CryptoStreamMode.Read)
                            cs.CopyTo(ms)
                        End Using
                    End Using
                    plainText = Encoding.UTF8.GetString(ms.ToArray())
                End Using
            End Using

            Return DeserializeSettings(plainText)
        Catch ex As Exception
            Debug.WriteLine("DbConfigManager.LoadConfig fallback to default: " & ex.Message)
            Return CreateDefaultConfig()
        End Try
    End Function

    Public Sub SaveConfig(settings As DbConfigSettings)
        If settings Is Nothing Then
            Throw New ArgumentNullException(NameOf(settings))
        End If

        Dim serverVal As String = If(settings.Server, "").Trim()
        Dim userVal As String = If(settings.Username, "").Trim()
        Dim dbVal As String = If(settings.Database, "").Trim()

        If String.IsNullOrWhiteSpace(serverVal) Then
            Throw New ArgumentException("Server IP or Hostname is required.")
        End If
        If settings.Port < 1 OrElse settings.Port > 65535 Then
            Throw New ArgumentException("Port must be between 1 and 65535.")
        End If
        If String.IsNullOrWhiteSpace(userVal) Then
            Throw New ArgumentException("Database username is required.")
        End If
        If String.IsNullOrWhiteSpace(dbVal) Then
            Throw New ArgumentException("Database name is required.")
        End If

        Dim normalized As New DbConfigSettings With {
            .Server = serverVal,
            .Port = settings.Port,
            .Username = userVal,
            .Password = If(settings.Password, ""),
            .Database = dbVal
        }

        Dim payloadBytes As Byte() = Encoding.UTF8.GetBytes(SerializeSettings(normalized))
        Dim filePath As String = GetConfigFilePath()

        Using aes As Aes = Aes.Create()
            aes.KeySize = 256
            aes.BlockSize = 128
            aes.Mode = CipherMode.CBC
            aes.Padding = PaddingMode.PKCS7
            aes.Key = AES_KEY
            aes.GenerateIV()

            Using fs As New FileStream(filePath, FileMode.Create, FileAccess.Write)
                fs.Write(CONFIG_MAGIC, 0, CONFIG_MAGIC.Length)
                fs.Write(aes.IV, 0, aes.IV.Length)
                Using encryptor As ICryptoTransform = aes.CreateEncryptor()
                    Using cs As New CryptoStream(fs, encryptor, CryptoStreamMode.Write)
                        cs.Write(payloadBytes, 0, payloadBytes.Length)
                        cs.FlushFinalBlock()
                    End Using
                End Using
            End Using
        End Using

        MySqlConnection.ClearAllPools()
    End Sub

    Public Function BuildConnectionString(settings As DbConfigSettings, Optional timeoutSeconds As Integer = 30, Optional enablePooling As Boolean = True) As String
        Dim cfg As DbConfigSettings = If(settings, CreateDefaultConfig())
        Dim builder As New MySqlConnectionStringBuilder() With {
            .Server = If(String.IsNullOrWhiteSpace(cfg.Server), "localhost", cfg.Server.Trim()),
            .Port = CUInt(If(cfg.Port > 0 AndAlso cfg.Port <= 65535, cfg.Port, 3306)),
            .UserID = If(String.IsNullOrWhiteSpace(cfg.Username), "root", cfg.Username.Trim()),
            .Password = If(cfg.Password, ""),
            .Database = If(String.IsNullOrWhiteSpace(cfg.Database), "barangay_maly", cfg.Database.Trim()),
            .ConnectionTimeout = CUInt(Math.Max(3, timeoutSeconds)),
            .Pooling = enablePooling,
            .AllowUserVariables = True,
            .SslMode = MySqlSslMode.Preferred
        }

        If enablePooling Then
            builder.MinimumPoolSize = 5
            builder.MaximumPoolSize = 10
        End If

        Return builder.ConnectionString
    End Function

    Public Function TestConnection(settings As DbConfigSettings, ByRef errorMessage As String) As Boolean
        errorMessage = ""
        Try
            Dim connStr As String = BuildConnectionString(settings, 8, False)
            Using conn As New MySqlConnection(connStr)
                conn.Open()
                Using cmd As New MySqlCommand("SELECT COUNT(*) FROM UserAccounts", conn)
                    cmd.CommandTimeout = 8
                    cmd.ExecuteScalar()
                End Using
            End Using
            Return True
        Catch ex As MySqlException
            errorMessage = ex.Message
            Return False
        Catch ex As Exception
            errorMessage = ex.Message
            Return False
        End Try
    End Function

    Public Function VerifySuperAdminOnTarget(settings As DbConfigSettings, adminUsername As String, adminPassword As String, ByRef verifiedUserId As Integer, ByRef errorMessage As String) As Boolean
        verifiedUserId = -1
        errorMessage = ""

        Dim cleanUser As String = If(adminUsername, "").Trim()
        If String.IsNullOrWhiteSpace(cleanUser) OrElse String.IsNullOrEmpty(adminPassword) Then
            errorMessage = "Please enter an active Super Admin username and password to save server settings."
            Return False
        End If

        Try
            Dim connStr As String = BuildConnectionString(settings, 8, False)
            Using conn As New MySqlConnection(connStr)
                conn.Open()

                Dim query As String =
                    "SELECT UserId, Password, Role, IsActive " &
                    "FROM UserAccounts " &
                    "WHERE Username = @Username " &
                    "LIMIT 1"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.CommandTimeout = 8
                    cmd.Parameters.AddWithValue("@Username", cleanUser)

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If Not reader.Read() Then
                            errorMessage = "Super Admin verification failed: Invalid username or password on the target server."
                            Return False
                        End If

                        Dim uid As Integer = CInt(reader("UserId"))
                        Dim storedPass As String = If(IsDBNull(reader("Password")), "", reader("Password").ToString())
                        Dim role As String = If(IsDBNull(reader("Role")), "", reader("Role").ToString().Trim())
                        Dim isActive As Boolean = Not IsDBNull(reader("IsActive")) AndAlso CBool(reader("IsActive"))

                        If Not LoginFormLogic.VerifyPasswordHash(adminPassword, storedPass) Then
                            errorMessage = "Super Admin verification failed: Invalid username or password on the target server."
                            Return False
                        End If

                        If Not isActive Then
                            errorMessage = "Access Denied: This Super Admin account is inactive."
                            Return False
                        End If

                        If Not role.Equals("Super Admin", StringComparison.OrdinalIgnoreCase) Then
                            errorMessage = "Access Denied: Only an active Super Admin account can save server settings."
                            Return False
                        End If

                        verifiedUserId = uid
                        Return True
                    End Using
                End Using
            End Using
        Catch ex As MySqlException
            errorMessage = "Unable to verify Super Admin on target server: " & ex.Message & vbCrLf & "Existing server configuration was not modified."
            Return False
        Catch ex As Exception
            errorMessage = "Verification error: " & ex.Message & vbCrLf & "Existing server configuration was not modified."
            Return False
        End Try
    End Function

    Private Function SerializeSettings(settings As DbConfigSettings) As String
        Dim sb As New StringBuilder()
        sb.AppendLine("Server=" & EncodeValue(settings.Server))
        sb.AppendLine("Port=" & EncodeValue(settings.Port.ToString()))
        sb.AppendLine("Username=" & EncodeValue(settings.Username))
        sb.AppendLine("Password=" & EncodeValue(settings.Password))
        sb.AppendLine("Database=" & EncodeValue(settings.Database))
        Return sb.ToString()
    End Function

    Private Function DeserializeSettings(payload As String) As DbConfigSettings
        Dim cfg As DbConfigSettings = CreateDefaultConfig()
        If String.IsNullOrWhiteSpace(payload) Then Return cfg

        Dim lines As String() = payload.Split(New String() {vbCrLf, vbLf}, StringSplitOptions.RemoveEmptyEntries)
        For Each rawLine As String In lines
            Dim eqIdx As Integer = rawLine.IndexOf("="c)
            If eqIdx <= 0 Then Continue For

            Dim key As String = rawLine.Substring(0, eqIdx).Trim()
            Dim val As String = DecodeValue(rawLine.Substring(eqIdx + 1).Trim())

            Select Case key
                Case "Server"
                    If Not String.IsNullOrWhiteSpace(val) Then cfg.Server = val.Trim()
                Case "Port"
                    Dim p As Integer
                    If Integer.TryParse(val, p) AndAlso p >= 1 AndAlso p <= 65535 Then cfg.Port = p
                Case "Username"
                    If Not String.IsNullOrWhiteSpace(val) Then cfg.Username = val.Trim()
                Case "Password"
                    cfg.Password = val
                Case "Database"
                    If Not String.IsNullOrWhiteSpace(val) Then cfg.Database = val.Trim()
            End Select
        Next

        Return cfg
    End Function

    Private Function EncodeValue(val As String) As String
        Return Convert.ToBase64String(Encoding.UTF8.GetBytes(If(val, "")))
    End Function

    Private Function DecodeValue(encoded As String) As String
        If String.IsNullOrEmpty(encoded) Then Return ""
        Return Encoding.UTF8.GetString(Convert.FromBase64String(encoded))
    End Function

End Module
