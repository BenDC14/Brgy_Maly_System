Imports MySql.Data.MySqlClient
Imports System.Threading
Imports System.Threading.Tasks

''' <summary>
''' NetworkTestingHub — Multi-User LAN Deployment Validation Utility
''' Barangay Maly Information Management System
'''
''' PURPOSE: Validates that the system correctly handles:
'''   1. Multi-user concurrent database connections over LAN (Port 3306)
'''   2. Concurrent write operations from Super Admin and Admin simultaneously
'''   3. Audit trail timestamp accuracy under concurrent multi-user load
'''   4. Transaction isolation preventing race conditions and data corruption
'''
''' USAGE: Call these methods from a hidden DevTools menu or a standalone
'''        test harness form before going live on the LAN.
'''
''' IMPORTANT: This file is NOT part of the production runtime.
'''            Include it only in DEBUG builds or remove before final release.
'''
''' AUDIT TRAIL TABLE SCHEMA (matches GlobalAuditLogger.vb exactly):
'''   audittrail (
'''     AuditId     INT AUTO_INCREMENT PRIMARY KEY,
'''     UserId      INT,
'''     Username    VARCHAR(100),
'''     Form        VARCHAR(100),
'''     Action      VARCHAR(100),
'''     Description TEXT,
'''     Timestamp   DATETIME
'''   )
''' </summary>
Public Module NetworkTestingHub

    ' =========================================================================
    ' REGION 1: CONFIGURATION CONSTANTS
    ' =========================================================================

    ' The server IP address of the host machine running XAMPP/MySQL.
    ' Change this to the actual LAN IP of the server PC before running.
    ' Example: "192.168.1.100"
    Private Const SERVER_HOST As String = "localhost"

    ' Standard MySQL port. Must be unblocked in Windows Firewall on the server PC.
    Private Const DB_PORT As Integer = 3306

    ' Database name matching the production database.
    Private Const DB_NAME As String = "barangay_maly"

    ' MySQL credentials. Must match the server's MySQL user grant.
    Private Const DB_USER As String = "root"
    Private Const DB_PASS As String = ""

    ' Maximum number of connection attempts before declaring failure.
    Private Const MAX_RETRY_ATTEMPTS As Integer = 3

    ' Delay in milliseconds between each retry attempt.
    Private Const RETRY_DELAY_MS As Integer = 1500

    ' =========================================================================
    ' REGION 2: TestServerConnection
    ' Verifies that a remote client machine can reach and authenticate
    ' against the MySQL server on Port 3306 over LAN.
    ' Uses MySqlConnectionStringBuilder for safe, structured string assembly.
    ' =========================================================================

    ''' <summary>
    ''' Tests a full authenticated connection to the MySQL server using
    ''' connection pooling, command timeouts, and a 3-attempt retry loop.
    ''' Call this first on both the server machine AND each client machine
    ''' before running any concurrent write tests.
    ''' </summary>
    ''' <param name="serverIp">
    '''   IP address of the host machine running XAMPP MySQL.
    '''   Pass "localhost" when testing on the server PC itself.
    '''   Pass the LAN IP (e.g. "192.168.1.100") when testing from a client PC.
    ''' </param>
    ''' <returns>
    '''   True  = connection is healthy and authenticated.
    '''   False = connection failed after all retry attempts.
    ''' </returns>
    Public Function TestServerConnection(Optional serverIp As String = SERVER_HOST) As Boolean

        ' ----- Build the connection string using MySqlConnectionStringBuilder -----
        ' This is the safe, structured alternative to raw string concatenation.
        ' It prevents injection-style bugs in connection strings.
        Dim builder As New MySqlConnectionStringBuilder()
        builder.Server = serverIp                  ' LAN IP or "localhost" on server PC
        builder.Port = DB_PORT                     ' Port 3306 - must be open in firewall
        builder.Database = DB_NAME                 ' barangay_maly
        builder.UserID = DB_USER                   ' root
        builder.Password = DB_PASS                 ' blank for local XAMPP default
        builder.Pooling = True                     ' Enable connection pooling
        builder.MinimumPoolSize = 5                ' Keep 5 connections warm in the pool
        builder.MaximumPoolSize = 100              ' Allow up to 100 concurrent connections
        builder.ConnectionTimeout = 10             ' Timeout waiting for a pool slot (seconds)
        builder.DefaultCommandTimeout = 30         ' Timeout for each SQL command (seconds)
        builder.AllowUserVariables = True          ' Allow @variable syntax used in our queries
        builder.SslMode = MySqlSslMode.Preferred   ' Use SSL when available for LAN security

        Dim connectionString As String = builder.ConnectionString
        Dim lastError As String = String.Empty

        ' ----- 3-Attempt Retry Loop -----
        ' This handles transient network blips common in LAN environments
        ' (e.g., switch negotiation delays, DHCP assignments).
        For attempt As Integer = 1 To MAX_RETRY_ATTEMPTS

            Dim conn As MySqlConnection = Nothing
            Try
                Console.WriteLine($"[NetworkTestingHub] TestServerConnection Attempt {attempt}/{MAX_RETRY_ATTEMPTS} to {serverIp}:{DB_PORT}...")

                conn = New MySqlConnection(connectionString)
                conn.Open() ' This is the actual TCP connect + MySQL handshake

                ' Ping the server to confirm the connection is truly live,
                ' not just a stale pooled connection returned from cache.
                If conn.Ping() Then
                    Console.WriteLine($"[NetworkTestingHub] Connection SUCCESSFUL on attempt {attempt}. " &
                                      $"Server version: {conn.ServerVersion}")

                    ' Log the successful diagnostic test to the audit trail
                    ' so there is a permanent record that connectivity was validated.
                    WriteAuditEntry(
                        conn, Nothing,
                        userId:=0,
                        username:="SYSTEM_DIAGNOSTIC",
                        form:="NetworkTestingHub",
                        action:="LAN_CONNECTIVITY_TEST",
                        description:=$"TestServerConnection PASSED - Server: {serverIp}:{DB_PORT} | " &
                                     $"MySQL Version: {conn.ServerVersion} | Attempt: {attempt}/{MAX_RETRY_ATTEMPTS} | " &
                                     $"Pool Max: {builder.MaximumPoolSize} | Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}"
                    )
                    Return True
                End If

            Catch ex As MySqlException
                ' MySqlException carries a specific error number we can inspect:
                '   1045 = Access denied (wrong credentials)
                '   1049 = Unknown database
                '   2003 = Can't connect to MySQL server (port blocked or XAMPP stopped)
                lastError = $"MySqlException #{ex.Number}: {ex.Message}"
                Console.WriteLine($"[NetworkTestingHub] Attempt {attempt} FAILED - {lastError}")

            Catch ex As Exception
                lastError = ex.Message
                Console.WriteLine($"[NetworkTestingHub] Attempt {attempt} FAILED - {ex.GetType().Name}: {lastError}")

            Finally
                ' Always close and return the connection to the pool cleanly.
                If conn IsNot Nothing Then
                    If conn.State = ConnectionState.Open Then conn.Close()
                    conn.Dispose()
                End If
            End Try

            ' Wait before the next retry (only if there are more attempts left).
            If attempt < MAX_RETRY_ATTEMPTS Then
                Console.WriteLine($"[NetworkTestingHub] Waiting {RETRY_DELAY_MS}ms before retry...")
                Thread.Sleep(RETRY_DELAY_MS)
            End If
        Next

        ' All attempts exhausted - report failure
        Console.WriteLine($"[NetworkTestingHub] TestServerConnection FAILED after {MAX_RETRY_ATTEMPTS} attempts. Last error: {lastError}")
        Return False

    End Function

    ' =========================================================================
    ' REGION 3: SimulateConcurrentWrites
    ' Triggers a Super Admin write and an Admin write simultaneously using
    ' parallel async Tasks to stress-test the system under concurrent load.
    ' Each write is wrapped in IsolationLevel.Serializable to prevent dirty
    ' reads, phantom reads, and race conditions on the same rows.
    ' =========================================================================

    ''' <summary>
    ''' Simulates two users (Super Admin and Admin) writing to the database
    ''' at the exact same millisecond using parallel async Tasks.
    '''
    ''' Each write is isolated inside its own MySqlTransaction at
    ''' IsolationLevel.Serializable - the strictest MySQL isolation level.
    ''' This prevents:
    '''   - Dirty reads:   Reading uncommitted data from the other transaction.
    '''   - Non-repeatable reads: Same row returning different values mid-transaction.
    '''   - Phantom reads: New rows appearing between two reads in same transaction.
    '''   - Lost updates:  One write silently overwriting the other.
    '''
    ''' Both writes target the audittrail table using the exact same
    ''' INSERT schema as GlobalAuditLogger.vb to verify that concurrent
    ''' multi-user audit entries are written with distinct, accurate timestamps.
    ''' </summary>
    ''' <param name="serverIp">LAN IP of server or "localhost" for local test.</param>
    Public Sub SimulateConcurrentWrites(Optional serverIp As String = SERVER_HOST)

        Console.WriteLine("")
        Console.WriteLine(New String("="c, 70))
        Console.WriteLine("[NetworkTestingHub] SimulateConcurrentWrites - STARTING")
        Console.WriteLine(New String("="c, 70))
        Console.WriteLine($"Target Server : {serverIp}:{DB_PORT}")
        Console.WriteLine($"Database      : {DB_NAME}")
        Console.WriteLine($"Isolation     : IsolationLevel.Serializable")
        Console.WriteLine($"Test Time     : {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}")
        Console.WriteLine(New String("-"c, 70))

        ' Define the two simulated users for the concurrent test.
        ' These mirror the real accounts in the system.
        Dim superAdminUserId As Integer = 1
        Dim superAdminUsername As String = "superadmin"

        Dim adminUserId As Integer = 2
        Dim adminUsername As String = "admin01"

        ' Results dictionary for collecting outcomes from both parallel tasks.
        ' SyncLock ensures thread-safe writes from concurrent task callbacks.
        Dim results As New Dictionary(Of String, String)()
        Dim lockObj As New Object()

        ' ----- Create a ManualResetEventSlim (Synchronization Barrier) -----
        ' Both tasks will wait at this barrier before executing their DB write.
        ' When we call startGate.Set(), BOTH tasks are released simultaneously
        ' at the exact same millisecond - this is the concurrent stress test.
        Dim startGate As New ManualResetEventSlim(False)

        ' ----- Define the Super Admin Write Task -----
        Dim superAdminTask As Task = Task.Run(
            Sub()
                ' Wait at the gate - do NOT proceed until Set() is called below.
                startGate.Wait()

                Dim outcome As String = ExecuteIsolatedAuditWrite(
                    serverIp:=serverIp,
                    userId:=superAdminUserId,
                    username:=superAdminUsername,
                    form:="NetworkTestingHub",
                    action:="CONCURRENT_WRITE_TEST",
                    description:=$"[SUPER ADMIN CONCURRENT WRITE] Simulated concurrent operation by superadmin. " &
                                 $"LAN test timestamp: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss.fffffff} UTC | " &
                                 $"Thread ID: {Thread.CurrentThread.ManagedThreadId} | " &
                                 $"Role: SuperAdmin | Isolation: Serializable"
                )

                SyncLock lockObj
                    results("SuperAdmin") = outcome
                End SyncLock
            End Sub
        )

        ' ----- Define the Admin Write Task -----
        Dim adminTask As Task = Task.Run(
            Sub()
                ' Wait at the same gate as superAdminTask.
                startGate.Wait()

                Dim outcome As String = ExecuteIsolatedAuditWrite(
                    serverIp:=serverIp,
                    userId:=adminUserId,
                    username:=adminUsername,
                    form:="NetworkTestingHub",
                    action:="CONCURRENT_WRITE_TEST",
                    description:=$"[ADMIN CONCURRENT WRITE] Simulated concurrent operation by admin01. " &
                                 $"LAN test timestamp: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss.fffffff} UTC | " &
                                 $"Thread ID: {Thread.CurrentThread.ManagedThreadId} | " &
                                 $"Role: Admin | Isolation: Serializable"
                )

                SyncLock lockObj
                    results("Admin") = outcome
                End SyncLock
            End Sub
        )

        ' ----- FIRE both tasks at the same millisecond -----
        ' Opening the gate releases both waiting threads simultaneously.
        Console.WriteLine("[NetworkTestingHub] Opening start gate - BOTH writes fire NOW...")
        Dim firedAtTimestamp As String = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss.fffffff")
        startGate.Set() ' Both tasks unblock and execute concurrently from this point.

        ' Wait for both tasks to complete (30-second overall safety timeout).
        Dim completedInTime As Boolean = Task.WaitAll({superAdminTask, adminTask}, TimeSpan.FromSeconds(30))

        ' ----- Report Results -----
        Console.WriteLine(New String("-"c, 70))
        Console.WriteLine("[NetworkTestingHub] CONCURRENT WRITE RESULTS:")
        Console.WriteLine($"  Gate Opened (UTC) : {firedAtTimestamp}")
        Console.WriteLine($"  Completed In Time : {completedInTime}")
        Console.WriteLine(New String("-"c, 70))

        For Each kvp In results
            Console.WriteLine($"  [{kvp.Key}] => {kvp.Value}")
        Next

        If Not completedInTime Then
            Console.WriteLine("[NetworkTestingHub] WARNING: One or both tasks timed out after 30 seconds.")
            Console.WriteLine("  Possible deadlock - check MySQL InnoDB status in phpMyAdmin:")
            Console.WriteLine("  Run: SHOW ENGINE INNODB STATUS; to inspect active lock waits.")
        End If

        Console.WriteLine(New String("="c, 70))
        Console.WriteLine("[NetworkTestingHub] SimulateConcurrentWrites - COMPLETE")
        Console.WriteLine(New String("="c, 70))

    End Sub

    ' =========================================================================
    ' REGION 4: ExecuteIsolatedAuditWrite (Private Implementation)
    ' The actual transactional write logic used by each concurrent task.
    ' Each call opens its own dedicated connection + Serializable transaction.
    ' =========================================================================

    ''' <summary>
    ''' Executes a single INSERT into the audittrail table inside a
    ''' dedicated MySqlTransaction at IsolationLevel.Serializable.
    '''
    ''' Each concurrent user gets their own connection from the pool,
    ''' so they do NOT block each other at the connection level.
    ''' The Serializable isolation ensures their writes are committed in a
    ''' strict, ordered, non-overlapping sequence - even if they arrive
    ''' at the same millisecond - preventing any data corruption.
    ''' </summary>
    Private Function ExecuteIsolatedAuditWrite(
            serverIp As String,
            userId As Integer,
            username As String,
            form As String,
            action As String,
            description As String) As String

        ' Build a dedicated connection string with Max Pool Size = 100
        ' to support the full concurrent user load on the LAN.
        Dim builder As New MySqlConnectionStringBuilder()
        builder.Server = serverIp
        builder.Port = DB_PORT
        builder.Database = DB_NAME
        builder.UserID = DB_USER
        builder.Password = DB_PASS
        builder.Pooling = True
        builder.MinimumPoolSize = 5
        builder.MaximumPoolSize = 100
        builder.ConnectionTimeout = 10
        builder.DefaultCommandTimeout = 30
        builder.AllowUserVariables = True
        builder.SslMode = MySqlSslMode.Preferred

        Dim conn As MySqlConnection = Nothing
        Dim transaction As MySqlTransaction = Nothing

        Try
            conn = New MySqlConnection(builder.ConnectionString)
            conn.Open()

            ' ---- BEGIN Serializable Transaction ----
            ' IsolationLevel.Serializable is the strictest MySQL isolation level.
            ' It places shared locks on all rows read, preventing any other
            ' transaction from inserting or updating rows that this transaction
            ' has examined. This eliminates:
            '   - Phantom reads (new rows appearing mid-transaction)
            '   - Non-repeatable reads (same row changing mid-transaction)
            '   - Lost updates (one write overwriting the other silently)
            transaction = conn.BeginTransaction(IsolationLevel.Serializable)

            ' ---- INSERT into audittrail ----
            ' Schema matches GlobalAuditLogger.vb exactly:
            ' (UserId, Username, Form, Action, Description, Timestamp)
            ' Using NOW() so the MySQL server records the authoritative timestamp,
            ' not the client clock - this eliminates clock-skew issues on LAN.
            Dim auditQuery As String =
                "INSERT INTO audittrail (UserId, Username, Form, Action, Description, Timestamp) " &
                "VALUES (@UserId, @Username, @Form, @Action, @Description, NOW())"

            Dim insertedAuditId As Long = 0

            Using cmd As New MySqlCommand(auditQuery, conn, transaction)
                cmd.Parameters.AddWithValue("@UserId", If(userId > 0, CObj(userId), CObj(DBNull.Value)))
                cmd.Parameters.AddWithValue("@Username", username)
                cmd.Parameters.AddWithValue("@Form", form)
                cmd.Parameters.AddWithValue("@Action", action)
                cmd.Parameters.AddWithValue("@Description", description)
                cmd.ExecuteNonQuery()

                ' Capture the AUTO_INCREMENT ID assigned by MySQL.
                ' Distinct IDs from both tasks = no row collision.
                insertedAuditId = cmd.LastInsertedId
            End Using

            ' ---- COMMIT the transaction ----
            ' Only after ExecuteNonQuery succeeds - ensures atomicity.
            ' If this line is never reached (exception), the Rollback in
            ' the Catch block below discards the entire pending write cleanly.
            transaction.Commit()

            Dim resultMsg As String = $"COMMITTED - AuditId: {insertedAuditId} | User: {username} | Thread: {Thread.CurrentThread.ManagedThreadId}"
            Console.WriteLine($"[NetworkTestingHub]   {resultMsg}")
            Return resultMsg

        Catch ex As MySqlException When ex.Number = 1213
            ' Error 1213 = ER_LOCK_DEADLOCK
            ' MySQL chose this transaction as the deadlock victim and rolled it back.
            ' This is expected MySQL behavior under extreme concurrency - not a bug.
            ' In the production app, the calling code should catch this and retry once.
            If transaction IsNot Nothing Then
                Try : transaction.Rollback() : Catch : End Try
            End If

            Dim deadlockMsg As String = $"DEADLOCK DETECTED (Error 1213) - MySQL rolled back {username}'s transaction. " &
                                        "This is normal under extreme concurrency. Retry mechanism recommended."
            Console.WriteLine($"[NetworkTestingHub]   {deadlockMsg}")
            Return deadlockMsg

        Catch ex As MySqlException
            ' Other MySQL errors: connection refused, table lock timeout, etc.
            If transaction IsNot Nothing Then
                Try : transaction.Rollback() : Catch : End Try
            End If

            Dim errMsg As String = $"MySqlException #{ex.Number} for {username}: {ex.Message}"
            Console.WriteLine($"[NetworkTestingHub]   {errMsg}")
            Return errMsg

        Catch ex As Exception
            ' Unexpected runtime errors (threading issues, object disposal race, etc.)
            If transaction IsNot Nothing Then
                Try : transaction.Rollback() : Catch : End Try
            End If

            Dim errMsg As String = $"Exception for {username}: {ex.GetType().Name} - {ex.Message}"
            Console.WriteLine($"[NetworkTestingHub]   {errMsg}")
            Return errMsg

        Finally
            ' Always release the connection back to the pool cleanly.
            ' This is critical for MaximumPoolSize = 100 to work correctly.
            If conn IsNot Nothing Then
                If conn.State = ConnectionState.Open Then conn.Close()
                conn.Dispose()
            End If
        End Try

    End Function

    ' =========================================================================
    ' REGION 5: WriteAuditEntry (Private Helper)
    ' Internal helper matching GlobalAuditLogger.vb's INSERT schema exactly.
    ' =========================================================================

    ''' <summary>
    ''' Writes a single diagnostic row to the audittrail table.
    ''' Matches the INSERT schema of GlobalAuditLogger.vb.
    ''' Accepts an optional transaction for atomic writes.
    ''' </summary>
    Private Sub WriteAuditEntry(
            conn As MySqlConnection,
            transaction As MySqlTransaction,
            userId As Integer,
            username As String,
            form As String,
            action As String,
            description As String)

        Try
            Dim query As String =
                "INSERT INTO audittrail (UserId, Username, Form, Action, Description, Timestamp) " &
                "VALUES (@UserId, @Username, @Form, @Action, @Description, NOW())"

            Using cmd As New MySqlCommand(query, conn, transaction)
                cmd.Parameters.AddWithValue("@UserId", If(userId > 0, CObj(userId), CObj(DBNull.Value)))
                cmd.Parameters.AddWithValue("@Username", username)
                cmd.Parameters.AddWithValue("@Form", form)
                cmd.Parameters.AddWithValue("@Action", action)
                cmd.Parameters.AddWithValue("@Description", description)
                cmd.ExecuteNonQuery()
            End Using

        Catch ex As Exception
            ' Non-fatal: diagnostic audit failures should never crash the test runner.
            Debug.WriteLine($"[NetworkTestingHub] WriteAuditEntry failed: {ex.Message}")
        End Try

    End Sub

    ' =========================================================================
    ' REGION 6: VerifyTimestampAccuracy
    ' Reads back the most recent concurrent test rows from audittrail
    ' and confirms each has a distinct timestamp - no data collision occurred.
    ' =========================================================================

    ''' <summary>
    ''' Reads the last N CONCURRENT_WRITE_TEST audit rows and prints their
    ''' timestamps. Confirms that:
    '''   1. Both concurrent writes created separate, distinct rows (unique AuditId).
    '''   2. Each row has a distinct timestamp (no overwrite or collision).
    '''   3. System handles simultaneous inserts without data loss.
    '''
    ''' Run this immediately AFTER SimulateConcurrentWrites completes.
    ''' </summary>
    ''' <param name="serverIp">LAN IP or "localhost".</param>
    ''' <param name="rowsToVerify">How many recent test rows to inspect. Default = 5.</param>
    Public Sub VerifyTimestampAccuracy(
            Optional serverIp As String = SERVER_HOST,
            Optional rowsToVerify As Integer = 5)

        Console.WriteLine("")
        Console.WriteLine($"[NetworkTestingHub] VerifyTimestampAccuracy - Checking last {rowsToVerify} CONCURRENT_WRITE_TEST rows...")

        Dim conn As MySqlConnection = Nothing
        Try
            Dim builder As New MySqlConnectionStringBuilder()
            builder.Server = serverIp
            builder.Port = DB_PORT
            builder.Database = DB_NAME
            builder.UserID = DB_USER
            builder.Password = DB_PASS
            builder.Pooling = True
            builder.MaximumPoolSize = 100
            builder.ConnectionTimeout = 10
            builder.AllowUserVariables = True

            conn = New MySqlConnection(builder.ConnectionString)
            conn.Open()

            ' SELECT the most recent rows written by SimulateConcurrentWrites.
            ' Filter by Form = 'NetworkTestingHub' AND Action = 'CONCURRENT_WRITE_TEST'
            ' to avoid noise from other audit entries.
            Dim query As String =
                "SELECT AuditId, Username, Action, Timestamp " &
                "FROM audittrail " &
                "WHERE Form = 'NetworkTestingHub' AND Action = 'CONCURRENT_WRITE_TEST' " &
                "ORDER BY AuditId DESC " &
                $"LIMIT {rowsToVerify}"

            Using cmd As New MySqlCommand(query, conn)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    Dim rowCount As Integer = 0
                    Dim seenTimestamps As New List(Of String)()

                    Console.WriteLine(New String("-"c, 70))
                    Console.WriteLine($"{"AuditId",-10} {"Username",-15} {"Timestamp",-26} Action")
                    Console.WriteLine(New String("-"c, 70))

                    While reader.Read()
                        Dim auditId As String = reader("AuditId").ToString()
                        Dim uname As String = reader("Username").ToString()
                        Dim ts As String = reader("Timestamp").ToString()
                        Dim act As String = reader("Action").ToString()

                        Console.WriteLine($"{auditId,-10} {uname,-15} {ts,-26} {act}")
                        seenTimestamps.Add(ts)
                        rowCount += 1
                    End While

                    Console.WriteLine(New String("-"c, 70))
                    Console.WriteLine($"Total rows found: {rowCount}")

                    If rowCount >= 2 Then
                        ' Check for timestamp uniqueness (distinct = no data race)
                        Dim uniqueTimestamps As Integer = seenTimestamps.Distinct().Count()
                        If uniqueTimestamps = rowCount Then
                            Console.WriteLine("PASS - All timestamps are DISTINCT. No concurrent write collision detected.")
                        Else
                            Console.WriteLine($"WARNING - Only {uniqueTimestamps} unique timestamps for {rowCount} rows.")
                            Console.WriteLine("  Consider upgrading Timestamp column to DATETIME(6) for microsecond precision.")
                            Console.WriteLine("  ALTER TABLE audittrail MODIFY Timestamp DATETIME(6);")
                        End If
                    ElseIf rowCount = 0 Then
                        Console.WriteLine("WARNING - No CONCURRENT_WRITE_TEST rows found. Run SimulateConcurrentWrites first.")
                    Else
                        Console.WriteLine("WARNING - Only 1 row found. One concurrent write may have failed. Review Console output above.")
                    End If

                End Using
            End Using

        Catch ex As Exception
            Console.WriteLine($"[NetworkTestingHub] VerifyTimestampAccuracy ERROR: {ex.Message}")
        Finally
            If conn IsNot Nothing Then
                If conn.State = ConnectionState.Open Then conn.Close()
                conn.Dispose()
            End If
        End Try

    End Sub

    ' =========================================================================
    ' REGION 7: RunFullDiagnosticSuite
    ' Convenience entry point that chains all 3 tests in correct sequence.
    ' =========================================================================

    ''' <summary>
    ''' Runs the complete multi-user LAN diagnostic in correct sequence:
    '''   Step 1: TestServerConnection  - verifies TCP reach and MySQL auth.
    '''   Step 2: SimulateConcurrentWrites - fires 2 parallel Serializable writes.
    '''   Step 3: VerifyTimestampAccuracy  - confirms distinct audit timestamps.
    '''
    ''' Example call from a dev-tools button or hidden menu:
    '''   NetworkTestingHub.RunFullDiagnosticSuite("192.168.1.100")
    ''' </summary>
    ''' <param name="serverIp">
    '''   LAN IP of the server PC running XAMPP.
    '''   Use "localhost" if testing on the server machine itself.
    ''' </param>
    Public Sub RunFullDiagnosticSuite(Optional serverIp As String = SERVER_HOST)

        Console.WriteLine("")
        Console.WriteLine(New String("="c, 70))
        Console.WriteLine("  BARANGAY MALY SYSTEM - LAN MULTI-USER DIAGNOSTIC SUITE")
        Console.WriteLine("  NetworkTestingHub.vb")
        Console.WriteLine($"  Target Server : {serverIp}")
        Console.WriteLine($"  Run Started   : {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}")
        Console.WriteLine(New String("="c, 70))

        ' STEP 1 - Connection validation must pass before any writes
        Console.WriteLine("")
        Console.WriteLine("-- STEP 1: TestServerConnection --")
        Dim connected As Boolean = TestServerConnection(serverIp)
        If Not connected Then
            Console.WriteLine("DIAGNOSTIC ABORTED - Cannot reach database server.")
            Console.WriteLine("Check: (1) XAMPP MySQL is running. (2) Port 3306 is open in Windows Firewall.")
            Console.WriteLine("Run the PowerShell diagnostic commands from the companion script.")
            Return
        End If

        ' STEP 2 - Fire both concurrent writes and capture outcomes
        Console.WriteLine("")
        Console.WriteLine("-- STEP 2: SimulateConcurrentWrites --")
        SimulateConcurrentWrites(serverIp)

        ' STEP 3 - Read back and verify timestamp distinctness
        Console.WriteLine("")
        Console.WriteLine("-- STEP 3: VerifyTimestampAccuracy --")
        VerifyTimestampAccuracy(serverIp, rowsToVerify:=5)

        Console.WriteLine("")
        Console.WriteLine(New String("="c, 70))
        Console.WriteLine("  DIAGNOSTIC SUITE COMPLETE")
        Console.WriteLine(New String("="c, 70))

    End Sub

End Module
