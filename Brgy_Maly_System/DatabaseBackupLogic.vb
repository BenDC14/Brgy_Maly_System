Imports MySql.Data.MySqlClient
Imports System.Diagnostics
Imports System.IO
Imports System.Security.Cryptography
Imports System.Text

''' <summary>
''' Handles encrypted database backup.
'''
''' Flow:
'''   1. Run mysqldump → produce a plain .sql temp file
'''   2. Encrypt the .sql bytes using AES-256-CBC with a fixed system key
'''   3. Write a custom .brgy file:
'''         [4-byte magic header] + [16-byte IV] + [AES-encrypted SQL bytes]
'''   4. Delete the temp .sql file
'''   5. The resulting .brgy file is binary garbage to any text editor
'''
''' The BRGY_MAGIC bytes are checked on restore to prevent loading
''' an arbitrary file into the database.
''' </summary>
Public Class DatabaseBackupLogic

    ' ── Encryption constants ──────────────────────────────────────────────────────
    ' 32-byte (256-bit) AES key — change this before deployment but NEVER after
    ' (changing it will make existing .brgy backups unrestorable)
    Private Shared ReadOnly AES_KEY As Byte() =
        Encoding.UTF8.GetBytes("BrgyMaly@EncKey!2026#Secure$Safe")  ' exactly 32 chars

    ' 4-byte magic header written at the start of every .brgy file
    Private Shared ReadOnly BRGY_MAGIC As Byte() = {&H42, &H52, &H47, &H59}  ' "BRGY"

    ' File extension for encrypted backups
    Private Const BRGY_EXT As String = ".brgy"

    Public Class BackupResult
        Public Property IsSuccess As Boolean
        Public Property FileName As String
        Public Property FilePath As String
        Public Property Status As String
        Public Property ErrorMessage As String

        Public Sub New()
            IsSuccess = False
            FileName = ""
            FilePath = ""
            Status = "Failed"
            ErrorMessage = ""
        End Sub
    End Class

    ' ── Validation ────────────────────────────────────────────────────────────────

    Public Function ValidateBackupInput(fileName As String, folderPath As String) As String
        If String.IsNullOrWhiteSpace(fileName) Then
            Return "Please enter a file name."
        End If

        For Each invalidChar As Char In Path.GetInvalidFileNameChars()
            If fileName.Contains(invalidChar) Then
                Return "File name contains invalid characters."
            End If
        Next

        If String.IsNullOrWhiteSpace(folderPath) Then
            Return "Please select a backup folder."
        End If

        If Not Directory.Exists(folderPath) Then
            Return "Selected backup folder does not exist."
        End If

        Return ""
    End Function

    ''' <summary>
    ''' Returns the final encrypted backup file path (.brgy extension).
    ''' </summary>
    Public Function BuildBackupFilePath(folderPath As String, fileName As String) As String
        Dim cleanFileName As String = fileName.Trim()

        ' Strip any user-typed extension — always use .brgy
        Dim nameWithoutExt As String = Path.GetFileNameWithoutExtension(cleanFileName)
        If String.IsNullOrWhiteSpace(nameWithoutExt) Then nameWithoutExt = cleanFileName

        Return Path.Combine(folderPath, nameWithoutExt & BRGY_EXT)
    End Function

    ' ── Main backup entry point ───────────────────────────────────────────────────

    Public Function StartBackup(fileName As String, folderPath As String, description As String, backupBy As Integer) As BackupResult
        Dim result As New BackupResult()
        Dim encryptedFilePath As String = BuildBackupFilePath(folderPath, fileName)
        Dim tempSqlPath As String = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") & ".sql")

        result.FileName = Path.GetFileName(encryptedFilePath)
        result.FilePath = encryptedFilePath

        Try
            Dim validationError As String = ValidateBackupInput(fileName, folderPath)

            If Not String.IsNullOrWhiteSpace(validationError) Then
                result.Status = "Failed"
                result.ErrorMessage = validationError
                SaveBackupLog(backupBy, result.FilePath, result.FileName, description, result.Status, result.ErrorMessage)
                Return result
            End If

            Dim mysqldumpPath As String = FindMySqlDumpPath()

            If String.IsNullOrWhiteSpace(mysqldumpPath) Then
                Dim cfgCheck As DbConfigSettings = DbConfigManager.LoadConfig()
                Dim isRemote As Boolean = Not (cfgCheck.Server.Equals("localhost", StringComparison.OrdinalIgnoreCase) OrElse cfgCheck.Server = "127.0.0.1")
                result.Status = "Failed"
                result.ErrorMessage = If(isRemote,
                    "Database Backup requires mysqldump.exe on this PC or must be performed directly on the Server PC (" & cfgCheck.Server & ").",
                    "mysqldump.exe was not found. Please install MySQL/XAMPP or add mysqldump to PATH.")
                SaveBackupLog(backupBy, result.FilePath, result.FileName, description, result.Status, result.ErrorMessage)
                Return result
            End If

            ' Step 1: Run mysqldump to a TEMP plain .sql file
            Dim cfg As DbConfigSettings = DbConfigManager.LoadConfig()
            Dim arguments As String =
                "--host=""" & cfg.Server & """ " &
                "--port=" & cfg.Port.ToString() & " " &
                "--user=""" & cfg.Username & """ " &
                If(String.IsNullOrEmpty(cfg.Password), "", "--password=""" & cfg.Password & """ ") &
                "--databases """ & cfg.Database & """ " &
                "--result-file=""" & tempSqlPath & """"

            Dim processInfo As New ProcessStartInfo()
            processInfo.FileName = mysqldumpPath
            processInfo.Arguments = arguments
            processInfo.UseShellExecute = False
            processInfo.CreateNoWindow = True
            processInfo.RedirectStandardError = True
            processInfo.RedirectStandardOutput = True

            Dim errorOutput As String = ""

            Using process As Process = Process.Start(processInfo)
                errorOutput = process.StandardError.ReadToEnd()
                process.WaitForExit()

                If process.ExitCode <> 0 OrElse Not File.Exists(tempSqlPath) Then
                    result.IsSuccess = False
                    result.Status = "Failed"
                    result.ErrorMessage = If(String.IsNullOrWhiteSpace(errorOutput), "Backup process failed.", errorOutput)
                    SaveBackupLog(backupBy, result.FilePath, result.FileName, description, result.Status, result.ErrorMessage)
                    Return result
                End If
            End Using

            ' Step 2: Read the plain SQL bytes
            Dim sqlBytes As Byte() = File.ReadAllBytes(tempSqlPath)

            ' Step 3: Encrypt and write to the .brgy file
            EncryptToFile(sqlBytes, encryptedFilePath)

            ' Step 4: Delete the temp plain SQL immediately
            If File.Exists(tempSqlPath) Then File.Delete(tempSqlPath)

            result.IsSuccess = True
            result.Status = "Success"
            result.ErrorMessage = ""

            SaveBackupLog(backupBy, result.FilePath, result.FileName, description, result.Status, result.ErrorMessage)

        Catch ex As Exception
            result.IsSuccess = False
            result.Status = "Failed"
            result.ErrorMessage = ex.Message

            ' Clean up temp file on error
            Try
                If File.Exists(tempSqlPath) Then File.Delete(tempSqlPath)
            Catch
            End Try

            SaveBackupLog(backupBy, result.FilePath, result.FileName, description, result.Status, result.ErrorMessage)
        End Try

        Return result
    End Function

    ' ── AES Encryption ────────────────────────────────────────────────────────────

    ''' <summary>
    ''' Encrypts plainBytes using AES-256-CBC and writes to outputPath.
    ''' File format: [BRGY magic 4 bytes] + [IV 16 bytes] + [AES ciphertext]
    ''' </summary>
    Private Sub EncryptToFile(plainBytes As Byte(), outputPath As String)
        Using aes As Aes = Aes.Create()
            aes.KeySize = 256
            aes.BlockSize = 128
            aes.Mode = CipherMode.CBC
            aes.Padding = PaddingMode.PKCS7
            aes.Key = AES_KEY
            aes.GenerateIV()   ' fresh random IV for each backup

            Using fs As New FileStream(outputPath, FileMode.Create, FileAccess.Write)
                ' Write magic header so we can identify this as a valid .brgy file
                fs.Write(BRGY_MAGIC, 0, BRGY_MAGIC.Length)
                ' Write IV (needed for decryption)
                fs.Write(aes.IV, 0, aes.IV.Length)
                ' Write AES-encrypted SQL
                Using encryptor As ICryptoTransform = aes.CreateEncryptor()
                    Using cs As New CryptoStream(fs, encryptor, CryptoStreamMode.Write)
                        cs.Write(plainBytes, 0, plainBytes.Length)
                        cs.FlushFinalBlock()
                    End Using
                End Using
            End Using
        End Using
    End Sub

    ' ── mysqldump locator ─────────────────────────────────────────────────────────

    Private Function FindMySqlDumpPath() As String
        Dim commonPaths As String() = {
            Path.Combine(Application.StartupPath, "mysqldump.exe"),
            "C:\xampp\mysql\bin\mysqldump.exe",
            "C:\Program Files\MySQL\MySQL Server 8.0\bin\mysqldump.exe",
            "C:\Program Files\MySQL\MySQL Server 5.7\bin\mysqldump.exe"
        }

        For Each p As String In commonPaths
            If File.Exists(p) Then Return p
        Next

        Dim pathEnv As String = Environment.GetEnvironmentVariable("PATH")
        If Not String.IsNullOrWhiteSpace(pathEnv) Then
            For Each dirPath As String In pathEnv.Split(Path.PathSeparator)
                Try
                    Dim candidate As String = Path.Combine(dirPath.Trim(), "mysqldump.exe")
                    If File.Exists(candidate) Then Return candidate
                Catch
                End Try
            Next
        End If

        Return ""
    End Function

    ' ── Backup log ───────────────────────────────────────────────────────────────

    Public Function SaveBackupLog(backupBy As Integer, filePath As String, fileName As String, description As String, backupStatus As String, errorMessage As String) As Boolean
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return False

            Dim query As String =
                "INSERT INTO backuplogs " &
                "(BackupBy, FilePath, FileName, Description, BackupDateTime, BackupStatus, ErrorMessage) " &
                "VALUES " &
                "(@BackupBy, @FilePath, @FileName, @Description, NOW(), @BackupStatus, @ErrorMessage)"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@BackupBy", backupBy)
                cmd.Parameters.AddWithValue("@FilePath", filePath)
                cmd.Parameters.AddWithValue("@FileName", fileName)
                cmd.Parameters.AddWithValue("@Description", If(String.IsNullOrWhiteSpace(description), DBNull.Value, description))
                cmd.Parameters.AddWithValue("@BackupStatus", backupStatus)
                cmd.Parameters.AddWithValue("@ErrorMessage", If(String.IsNullOrWhiteSpace(errorMessage), DBNull.Value, errorMessage))

                cmd.ExecuteNonQuery()
                GlobalAuditLogger.Log("DatabaseBackup_Form", "DATABASE BACKUP",
                LogInForm.CurrentUsername & " performed a database backup: " & fileName & " [Status: " & backupStatus & "]")

                Return True
            End Using

        Catch ex As Exception
            Debug.WriteLine("SaveBackupLog Error: " & ex.Message)
            Return False
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
    End Function

    ' ── Public decryption helper (used by DatabaseRestoreLogic) ──────────────────

    ''' <summary>
    ''' Decrypts a .brgy file back to plain SQL bytes.
    ''' Returns Nothing if the file is not a valid .brgy backup.
    ''' </summary>
    Public Shared Function DecryptBackupFile(brgyFilePath As String) As Byte()
        Try
            Dim fileBytes As Byte() = File.ReadAllBytes(brgyFilePath)

            ' Verify magic header
            If fileBytes.Length < BRGY_MAGIC.Length + 16 Then Return Nothing

            For i As Integer = 0 To BRGY_MAGIC.Length - 1
                If fileBytes(i) <> BRGY_MAGIC(i) Then
                    Return Nothing   ' Not a valid .brgy file
                End If
            Next

            ' Extract IV (bytes 4-19)
            Dim iv(15) As Byte
            Array.Copy(fileBytes, BRGY_MAGIC.Length, iv, 0, 16)

            ' Extract ciphertext (bytes 20+)
            Dim cipherLength As Integer = fileBytes.Length - BRGY_MAGIC.Length - 16
            Dim cipherBytes(cipherLength - 1) As Byte
            Array.Copy(fileBytes, BRGY_MAGIC.Length + 16, cipherBytes, 0, cipherLength)

            ' Decrypt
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
                    Return ms.ToArray()
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("DecryptBackupFile Error: " & ex.Message)
            Return Nothing
        End Try
    End Function

End Class