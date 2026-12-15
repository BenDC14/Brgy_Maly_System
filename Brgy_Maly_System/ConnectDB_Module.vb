Imports MySql.Data.MySqlClient
Imports System.Configuration

''' <summary>
''' Database Connection Module with Enhanced Security
''' </summary>
Module ConnectDB_Module
    Private _residencySchemaChecked As Boolean = False
    Private ReadOnly _schemaCheckLock As New Object()

    ''' <summary>
    ''' Ensures residents.ResidencyStartDate exists (idempotent once-per-session check).
    ''' </summary>
    Private Sub EnsureResidencySchema(connection As MySqlConnection)
        If _residencySchemaChecked OrElse connection Is Nothing OrElse connection.State <> ConnectionState.Open Then Return
        SyncLock _schemaCheckLock
            If _residencySchemaChecked Then Return
            Try
                Using chkCmd As New MySqlCommand(
                    "SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS " &
                    "WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'residents' AND COLUMN_NAME = 'ResidencyStartDate'",
                    connection)
                    Dim existsObj = chkCmd.ExecuteScalar()
                    Dim exists As Integer = If(existsObj IsNot Nothing AndAlso Not IsDBNull(existsObj), Convert.ToInt32(existsObj), 0)
                    If exists = 0 Then
                        Using altCmd As New MySqlCommand(
                            "ALTER TABLE residents ADD COLUMN ResidencyStartDate DATE NULL AFTER DateOfBirth",
                            connection)
                            altCmd.ExecuteNonQuery()
                        End Using
                    End If
                End Using
                _residencySchemaChecked = True
            Catch ex As Exception
                Debug.WriteLine("EnsureResidencySchema Error: " & ex.Message)
            End Try
        End SyncLock
    End Sub

    ''' <summary>
    ''' Get secure database connection with timeout and pooling
    ''' </summary>
    Public Function GetDatabaseConnection(Optional showErrorDialog As Boolean = True) As MySqlConnection
        Dim cfg As DbConfigSettings = DbConfigManager.LoadConfig()
        Dim connectionString As String = DbConfigManager.BuildConnectionString(cfg, 8, True)

        For attempt As Integer = 1 To 2
            Try
                Dim connection As New MySqlConnection(connectionString)
                connection.Open()
                EnsureResidencySchema(connection)
                Return connection
            Catch ex As MySqlException
                If attempt = 1 Then
                    Try
                        MySqlConnection.ClearAllPools()
                    Catch
                    End Try
                    Continue For
                End If
                If showErrorDialog Then
                    MessageBox.Show("Database connection failed: " & ex.Message & vbCrLf & vbCrLf &
                                  "Please verify that the Server PC and MySQL service are running, or contact a Super Admin to check Server Settings.",
                                  "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
                Return Nothing
            Catch ex As Exception
                If showErrorDialog Then
                    MessageBox.Show("An unexpected error occurred: " & ex.Message,
                                  "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
                Return Nothing
            End Try
        Next
        Return Nothing
    End Function

    ''' <summary>
    ''' Acquires a session-level MariaDB/MySQL named mutex lock to prevent multi-PC race conditions.
    ''' </summary>
    Public Function AcquireNamedLock(connection As MySqlConnection, lockName As String, Optional timeoutSeconds As Integer = 10) As Boolean
        If connection Is Nothing OrElse connection.State <> ConnectionState.Open Then Return False
        Try
            Using cmd As New MySqlCommand("SELECT GET_LOCK(@Name, @Timeout)", connection)
                cmd.Parameters.AddWithValue("@Name", lockName)
                cmd.Parameters.AddWithValue("@Timeout", timeoutSeconds)
                Dim res = cmd.ExecuteScalar()
                Return res IsNot Nothing AndAlso Not IsDBNull(res) AndAlso Convert.ToInt32(res) = 1
            End Using
        Catch ex As Exception
            Debug.WriteLine("AcquireNamedLock Error: " & ex.Message)
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Releases a previously acquired MariaDB/MySQL named mutex lock.
    ''' </summary>
    Public Sub ReleaseNamedLock(connection As MySqlConnection, lockName As String)
        If connection Is Nothing OrElse connection.State <> ConnectionState.Open Then Return
        Try
            Using cmd As New MySqlCommand("DO RELEASE_LOCK(@Name)", connection)
                cmd.Parameters.AddWithValue("@Name", lockName)
                cmd.ExecuteNonQuery()
            End Using
        Catch ex As Exception
            Debug.WriteLine("ReleaseNamedLock Error: " & ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' Close database connection safely
    ''' </summary>
    Public Sub CloseConnection(connection As MySqlConnection)
        If connection IsNot Nothing Then
            Try
                If connection.State = ConnectionState.Open Then
                    connection.Close()
                End If
                connection.Dispose()
            Catch ex As Exception
                ' Log error but don't throw
                Debug.WriteLine("Error closing connection: " & ex.Message)
            End Try
        End If
    End Sub

End Module
