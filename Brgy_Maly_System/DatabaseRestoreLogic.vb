Imports MySql.Data.MySqlClient
Imports System.Diagnostics
Imports System.IO

Public Class DatabaseRestoreLogic

    Public Class BackupFileInfo
        Public Property BackupId As Integer
        Public Property FileName As String
        Public Property FilePath As String
        Public Property BackupDateTime As String
        Public Property BackupStatus As String

        Public Sub New()
            BackupId = -1
            FileName = ""
            FilePath = ""
            BackupDateTime = ""
            BackupStatus = ""
        End Sub
    End Class

    Public Class RestoreResult
        Public Property IsSuccess As Boolean
        Public Property BackupId As Integer
        Public Property RestoreFileName As String
        Public Property RestoreFilePath As String
        Public Property RestoreStatus As String
        Public Property ErrorMessage As String

        Public Sub New()
            IsSuccess = False
            BackupId = -1
            RestoreFileName = ""
            RestoreFilePath = ""
            RestoreStatus = "Failed"
            ErrorMessage = ""
        End Sub
    End Class

    Public Function ValidateSqlFile(filePath As String) As String
        If String.IsNullOrWhiteSpace(filePath) Then
            Return "Please select a backup file."
        End If

        If Not File.Exists(filePath) Then
            Return "Selected file does not exist."
        End If

        Dim ext As String = Path.GetExtension(filePath).ToLower()

        If ext <> ".brgy" Then
            Return "Invalid file type. Please select a valid .brgy backup file created by this system."
        End If

        Dim fileInfo As New FileInfo(filePath)

        If fileInfo.Length <= 20 Then
            Return "Selected backup file is empty or corrupted."
        End If

        ' Verify the BRGY magic header (first 4 bytes must be 'B','R','G','Y')
        Dim magic() As Byte = {&H42, &H52, &H47, &H59}
        Dim header(3) As Byte
        Using fs As New FileStream(filePath, FileMode.Open, FileAccess.Read)
            fs.Read(header, 0, 4)
        End Using

        For i As Integer = 0 To 3
            If header(i) <> magic(i) Then
                Return "This file is not a valid system backup. It may be corrupted or from another source."
            End If
        Next

        Return ""
    End Function

    Public Function GetBackupFileInfo(filePath As String) As BackupFileInfo
        Dim info As New BackupFileInfo()
        Dim connection As MySqlConnection = Nothing

        Try
            info.FilePath = filePath
            info.FileName = Path.GetFileName(filePath)

            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return info

            ' Match by file path or file name (supports .brgy extension)
            Dim query As String =
                "SELECT BackupId, FileName, FilePath, BackupDateTime, BackupStatus " &
                "FROM backuplogs " &
                "WHERE FilePath = @FilePath OR FileName = @FileName " &
                "ORDER BY BackupDateTime DESC " &
                "LIMIT 1"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@FilePath", filePath)
                cmd.Parameters.AddWithValue("@FileName", info.FileName)

                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        info.BackupId = CInt(reader("BackupId"))
                        info.FileName = reader("FileName").ToString()
                        info.FilePath = reader("FilePath").ToString()
                        info.BackupDateTime = If(IsDBNull(reader("BackupDateTime")), "", CDate(reader("BackupDateTime")).ToString("yyyy-MM-dd hh:mm tt"))
                        info.BackupStatus = If(IsDBNull(reader("BackupStatus")), "", reader("BackupStatus").ToString())
                    Else
                        info.BackupDateTime = File.GetCreationTime(filePath).ToString("yyyy-MM-dd hh:mm tt")
                        info.BackupStatus = "Unknown / External Backup File"
                    End If
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("GetBackupFileInfo Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return info
    End Function

    Public Function RestoreDatabase(filePath As String, restoredBy As Integer) As RestoreResult
        Dim result As New RestoreResult()
        result.RestoreFilePath = filePath
        result.RestoreFileName = Path.GetFileName(filePath)

        ' Temp plain SQL file written during restore (deleted after)
        Dim tempSqlPath As String = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") & ".sql")

        Try
            ' Step 1: Validate the .brgy file (magic header + extension check)
            Dim validationError As String = ValidateSqlFile(filePath)

            If Not String.IsNullOrWhiteSpace(validationError) Then
                result.RestoreStatus = "Failed"
                result.ErrorMessage = validationError
                SaveRestoreLog(result.BackupId, restoredBy, result.RestoreFileName, result.RestoreFilePath, result.RestoreStatus, result.ErrorMessage)
                Return result
            End If

            ' Step 2: Decrypt the .brgy file to plain SQL bytes
            Dim sqlBytes As Byte() = DatabaseBackupLogic.DecryptBackupFile(filePath)

            If sqlBytes Is Nothing OrElse sqlBytes.Length = 0 Then
                result.RestoreStatus = "Failed"
                result.ErrorMessage = "Failed to decrypt backup file. The file may be corrupted or was not created by this system."
                SaveRestoreLog(result.BackupId, restoredBy, result.RestoreFileName, result.RestoreFilePath, result.RestoreStatus, result.ErrorMessage)
                Return result
            End If

            ' Step 3: Write decrypted SQL to a secure temp file
            File.WriteAllBytes(tempSqlPath, sqlBytes)

            ' Step 4: Look up backup log record
            Dim backupInfo As BackupFileInfo = GetBackupFileInfo(filePath)
            result.BackupId = backupInfo.BackupId

            ' Step 5: Find mysql.exe
            Dim mysqlPath As String = FindMySqlPath()

            If String.IsNullOrWhiteSpace(mysqlPath) Then
                Dim cfgCheck As DbConfigSettings = DbConfigManager.LoadConfig()
                Dim isRemote As Boolean = Not (cfgCheck.Server.Equals("localhost", StringComparison.OrdinalIgnoreCase) OrElse cfgCheck.Server = "127.0.0.1")
                result.RestoreStatus = "Failed"
                result.ErrorMessage = If(isRemote,
                    "Database Restore requires mysql.exe on this PC or must be performed directly on the Server PC (" & cfgCheck.Server & ").",
                    "mysql.exe was not found. Please install MySQL/XAMPP or add mysql.exe to PATH.")
                SaveRestoreLog(result.BackupId, restoredBy, result.RestoreFileName, result.RestoreFilePath, result.RestoreStatus, result.ErrorMessage)
                Return result
            End If

            ' Step 6: Run mysql.exe against the temp plain SQL
            Dim cfg As DbConfigSettings = DbConfigManager.LoadConfig()
            Dim arguments As String =
                "--host=""" & cfg.Server & """ " &
                "--port=" & cfg.Port.ToString() & " " &
                "--user=""" & cfg.Username & """ " &
                If(String.IsNullOrEmpty(cfg.Password), "", "--password=""" & cfg.Password & """ ") &
                """" & cfg.Database & """"

            Dim processInfo As New ProcessStartInfo()
            processInfo.FileName = mysqlPath
            processInfo.Arguments = arguments
            processInfo.UseShellExecute = False
            processInfo.CreateNoWindow = True
            processInfo.RedirectStandardInput = True
            processInfo.RedirectStandardError = True
            processInfo.RedirectStandardOutput = True

            Using process As Process = Process.Start(processInfo)
                Dim sqlText As String = System.Text.Encoding.UTF8.GetString(sqlBytes)
                process.StandardInput.WriteLine(sqlText)
                process.StandardInput.Close()

                Dim errorOutput As String = process.StandardError.ReadToEnd()
                process.WaitForExit()

                If process.ExitCode = 0 Then
                    result.IsSuccess = True
                    result.RestoreStatus = "Success"
                    result.ErrorMessage = ""
                Else
                    result.IsSuccess = False
                    result.RestoreStatus = "Failed"
                    result.ErrorMessage = If(String.IsNullOrWhiteSpace(errorOutput), "Restore process failed.", errorOutput)
                End If
            End Using

            SaveRestoreLog(result.BackupId, restoredBy, result.RestoreFileName, result.RestoreFilePath, result.RestoreStatus, result.ErrorMessage)

        Catch ex As Exception
            result.IsSuccess = False
            result.RestoreStatus = "Failed"
            result.ErrorMessage = ex.Message
            SaveRestoreLog(result.BackupId, restoredBy, result.RestoreFileName, result.RestoreFilePath, result.RestoreStatus, result.ErrorMessage)
        Finally
            ' Step 7: Always delete the temp plain SQL — never leave it on disk
            Try
                If File.Exists(tempSqlPath) Then File.Delete(tempSqlPath)
            Catch
            End Try
        End Try

        Return result
    End Function

    Private Function FindMySqlPath() As String
        Dim commonPaths As String() = {
            Path.Combine(Application.StartupPath, "mysql.exe"),
            "C:\xampp\mysql\bin\mysql.exe",
            "C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe",
            "C:\Program Files\MySQL\MySQL Server 5.7\bin\mysql.exe"
        }

        For Each p As String In commonPaths
            If File.Exists(p) Then Return p
        Next

        Dim pathEnv As String = Environment.GetEnvironmentVariable("PATH")
        If Not String.IsNullOrWhiteSpace(pathEnv) Then
            For Each dirPath As String In pathEnv.Split(Path.PathSeparator)
                Try
                    Dim candidate As String = Path.Combine(dirPath.Trim(), "mysql.exe")
                    If File.Exists(candidate) Then Return candidate
                Catch
                End Try
            Next
        End If

        Return ""
    End Function

    Public Function SaveRestoreLog(backupId As Integer, restoredBy As Integer, restoreFileName As String, restoreFilePath As String, restoreStatus As String, errorMessage As String) As Boolean
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return False

            Dim query As String =
                "INSERT INTO restorelogs " &
                "(BackupId, RestoredBy, RestoreDateTime, RestoreFileName, RestoreFilePath, RestoreStatus, ErrorMessage) " &
                "VALUES " &
                "(@BackupId, @RestoredBy, NOW(), @RestoreFileName, @RestoreFilePath, @RestoreStatus, @ErrorMessage)"

            Using cmd As New MySqlCommand(query, connection)
                If backupId > 0 Then
                    cmd.Parameters.AddWithValue("@BackupId", backupId)
                Else
                    cmd.Parameters.AddWithValue("@BackupId", DBNull.Value)
                End If

                cmd.Parameters.AddWithValue("@RestoredBy", restoredBy)
                cmd.Parameters.AddWithValue("@RestoreFileName", restoreFileName)
                cmd.Parameters.AddWithValue("@RestoreFilePath", restoreFilePath)
                cmd.Parameters.AddWithValue("@RestoreStatus", restoreStatus)
                cmd.Parameters.AddWithValue("@ErrorMessage", If(String.IsNullOrWhiteSpace(errorMessage), DBNull.Value, errorMessage))

                cmd.ExecuteNonQuery()
                ' === OPTIONAL: Mirror to global audit trail ===
                GlobalAuditLogger.Log("DatabaseRestore_Form", "DATABASE RESTORE",
                LogInForm.CurrentUsername & " restored database from: " & restoreFileName & " [Status: " & restoreStatus & "]")

                Return True
            End Using

        Catch ex As Exception
            Debug.WriteLine("SaveRestoreLog Error: " & ex.Message)
            Return False
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
    End Function

End Class