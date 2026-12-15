Imports MySql.Data.MySqlClient
Imports System.Data

''' <summary>
''' Business Logic and parameterised ADO.NET data layer for the Report Type feature.
''' All SQL lives here. The UI layer must contain no database code.
''' </summary>
Public Class NewReportTypeLogic

    ' ─────────────────────────────────────────────────────────────────────────────
    ' READ — Report Types (parent table)
    ' ─────────────────────────────────────────────────────────────────────────────

    Public Function GetReportTypes() As DataTable
        Dim dt As New DataTable()
        Dim connection As MySqlConnection = Nothing

        dt.Columns.Add("ReportTypeId", GetType(Integer))
        dt.Columns.Add("ReportTypeName", GetType(String))

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dt

            ' Using ReportName as ReportTypeName so the form doesn't break
            Dim query As String =
                "SELECT ReportTypeId, ReportName AS ReportTypeName " &
                "FROM   reporttype " &
                "ORDER BY ReportName ASC"

            Using cmd As New MySqlCommand(query, connection)
                Using adapter As New MySqlDataAdapter(cmd)
                    dt.Clear()
                    adapter.Fill(dt)
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("GetReportTypes Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso
               connection.State = ConnectionState.Open Then connection.Close()
        End Try

        Return dt
    End Function

    Public Function GetReportTypeIdByName(reportTypeName As String) As Integer
        Dim connection As MySqlConnection = Nothing

        Try
            If String.IsNullOrWhiteSpace(reportTypeName) Then Return -1

            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return -1

            Using cmd As New MySqlCommand(
                    "SELECT ReportTypeId FROM reporttype " &
                    "WHERE  ReportName = @ReportTypeName LIMIT 1",
                    connection)
                cmd.Parameters.AddWithValue("@ReportTypeName", reportTypeName.Trim())
                Dim result As Object = cmd.ExecuteScalar()
                If result IsNot Nothing Then Return CInt(result)
            End Using

        Catch ex As Exception
            Debug.WriteLine("GetReportTypeIdByName Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso
               connection.State = ConnectionState.Open Then connection.Close()
        End Try

        Return -1
    End Function

    ' ─────────────────────────────────────────────────────────────────────────────
    ' READ — Report Sub-Types (child table, filtered by parent)
    ' ─────────────────────────────────────────────────────────────────────────────

    Public Function GetReportSubTypes(reportTypeId As Integer) As DataTable
        Dim dt As New DataTable()
        Dim connection As MySqlConnection = Nothing

        dt.Columns.Add("ReportsSubTypeId", GetType(Integer))
        dt.Columns.Add("ReportTypeId", GetType(Integer))
        dt.Columns.Add("ReportSubTypeName", GetType(String))

        Try
            If reportTypeId <= 0 Then Return dt

            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dt

            ' Using ReportSubTypeId AS ReportsSubTypeId so the form doesn't break
            Dim query As String =
                "SELECT ReportSubTypeId AS ReportsSubTypeId, ReportTypeId, ReportSubTypeName " &
                "FROM   reportsubtype " &
                "WHERE  ReportTypeId = @ReportTypeId " &
                "ORDER BY ReportSubTypeName ASC"

            Using cmd As New MySqlCommand(query, connection)
                Using adapter As New MySqlDataAdapter(cmd)
                    cmd.Parameters.AddWithValue("@ReportTypeId", reportTypeId)
                    dt.Clear()
                    adapter.Fill(dt)
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("GetReportSubTypes Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso
               connection.State = ConnectionState.Open Then connection.Close()
        End Try

        Return dt
    End Function

    Public Function GetSubTypeIdByName(reportTypeId As Integer,
                                       subTypeName As String) As Integer
        Dim connection As MySqlConnection = Nothing

        Try
            If reportTypeId <= 0 OrElse String.IsNullOrWhiteSpace(subTypeName) Then Return -1

            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return -1

            Using cmd As New MySqlCommand(
                    "SELECT ReportSubTypeId FROM reportsubtype " &
                    "WHERE  ReportTypeId = @ReportTypeId " &
                    "AND    ReportSubTypeName = @ReportSubTypeName " &
                    "LIMIT  1",
                    connection)
                cmd.Parameters.AddWithValue("@ReportTypeId", reportTypeId)
                cmd.Parameters.AddWithValue("@ReportSubTypeName", subTypeName.Trim())
                Dim result As Object = cmd.ExecuteScalar()
                If result IsNot Nothing Then Return CInt(result)
            End Using

        Catch ex As Exception
            Debug.WriteLine("GetSubTypeIdByName Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso
               connection.State = ConnectionState.Open Then connection.Close()
        End Try

        Return -1
    End Function

    ' ─────────────────────────────────────────────────────────────────────────────
    ' INSERT — Add a new Report Type
    ' ─────────────────────────────────────────────────────────────────────────────

    Public Function AddReportType(reportTypeName As String) As Integer
        Dim connection As MySqlConnection = Nothing

        Try
            If String.IsNullOrWhiteSpace(reportTypeName) Then Return -1

            Dim trimmed As String = reportTypeName.Trim()

            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return -1

            Using checkCmd As New MySqlCommand(
                    "SELECT ReportTypeId FROM reporttype " &
                    "WHERE  ReportName = @ReportTypeName LIMIT 1",
                    connection)
                checkCmd.Parameters.AddWithValue("@ReportTypeName", trimmed)
                Dim existing As Object = checkCmd.ExecuteScalar()
                If existing IsNot Nothing AndAlso Not IsDBNull(existing) Then
                    Return CInt(existing)
                End If
            End Using

            Using cmd As New MySqlCommand(
                    "INSERT INTO reporttype (ReportName) VALUES (@ReportTypeName)",
                    connection)
                cmd.Parameters.AddWithValue("@ReportTypeName", trimmed)
                cmd.ExecuteNonQuery()

                Dim newId As Long = cmd.LastInsertedId

                If newId = 0 Then
                    Throw New Exception("Table 'reporttype' is missing AUTO_INCREMENT on its Primary Key.")
                End If

                GlobalAuditLogger.Log("NewReportType_Form", "ADD REPORT TYPE",
                    LogInForm.CurrentUsername & " added new report type: " & trimmed)

                Return CInt(newId)
            End Using

        Catch ex As Exception
            MsgBox("System Error in AddReportType: " & vbCrLf & ex.Message, MsgBoxStyle.Critical, "SQL Error")
            Debug.WriteLine("AddReportType Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso
               connection.State = ConnectionState.Open Then connection.Close()
        End Try

        Return -1
    End Function

    ' ─────────────────────────────────────────────────────────────────────────────
    ' INSERT — Add a new Report Sub-Type
    ' ─────────────────────────────────────────────────────────────────────────────

    Public Function AddReportSubType(reportTypeId As Integer,
                                     reportSubTypeName As String) As Integer
        Dim connection As MySqlConnection = Nothing

        Try
            If reportTypeId <= 0 Then Return -1
            If String.IsNullOrWhiteSpace(reportSubTypeName) Then Return -1

            Dim trimmed As String = reportSubTypeName.Trim()

            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return -1

            Using checkCmd As New MySqlCommand(
                    "SELECT ReportSubTypeId FROM reportsubtype " &
                    "WHERE  ReportTypeId = @ReportTypeId " &
                    "AND    ReportSubTypeName = @ReportSubTypeName " &
                    "LIMIT  1",
                    connection)
                checkCmd.Parameters.AddWithValue("@ReportTypeId", reportTypeId)
                checkCmd.Parameters.AddWithValue("@ReportSubTypeName", trimmed)
                Dim existing As Object = checkCmd.ExecuteScalar()
                If existing IsNot Nothing AndAlso Not IsDBNull(existing) Then
                    Return CInt(existing)
                End If
            End Using

            Using cmd As New MySqlCommand(
                    "INSERT INTO reportsubtype (ReportTypeId, ReportSubTypeName) " &
                    "VALUES (@ReportTypeId, @ReportSubTypeName)",
                    connection)
                cmd.Parameters.AddWithValue("@ReportTypeId", reportTypeId)
                cmd.Parameters.AddWithValue("@ReportSubTypeName", trimmed)
                cmd.ExecuteNonQuery()

                Dim newId As Long = cmd.LastInsertedId

                If newId = 0 Then
                    Throw New Exception("Table 'reportsubtype' is missing AUTO_INCREMENT on its Primary Key.")
                End If

                GlobalAuditLogger.Log("NewReportType_Form", "ADD REPORT SUBTYPE",
                    LogInForm.CurrentUsername & " added new report sub-type under Report Type ID: " & reportTypeId)

                Return CInt(newId)
            End Using

        Catch ex As Exception
            MsgBox("System Error in AddReportSubType: " & vbCrLf & ex.Message, MsgBoxStyle.Critical, "SQL Error")
            Debug.WriteLine("AddReportSubType Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso
               connection.State = ConnectionState.Open Then connection.Close()
        End Try

        Return -1
    End Function

    ' ─────────────────────────────────────────────────────────────────────────────
    ' UPDATE — Rename a Report Type
    ' ─────────────────────────────────────────────────────────────────────────────

    Public Function UpdateReportType(reportTypeId As Integer,
                                     newTypeName As String) As Boolean
        Dim connection As MySqlConnection = Nothing

        Try
            If reportTypeId <= 0 OrElse String.IsNullOrWhiteSpace(newTypeName) Then
                Return False
            End If

            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return False

            Using cmd As New MySqlCommand(
                    "UPDATE reporttype " &
                    "SET    ReportName   = @ReportTypeName " &
                    "WHERE  ReportTypeId = @ReportTypeId",
                    connection)
                cmd.Parameters.AddWithValue("@ReportTypeName", newTypeName.Trim())
                cmd.Parameters.AddWithValue("@ReportTypeId", reportTypeId)
                cmd.ExecuteNonQuery()

                GlobalAuditLogger.Log("NewReportType_Form", "UPDATE REPORT TYPE",
                    LogInForm.CurrentUsername & " updated report type (ID: " & reportTypeId & ")")

                Return True
            End Using

        Catch ex As Exception
            Debug.WriteLine("UpdateReportType Error: " & ex.Message)
            Return False
        Finally
            If connection IsNot Nothing AndAlso
               connection.State = ConnectionState.Open Then connection.Close()
        End Try
    End Function

    ' ─────────────────────────────────────────────────────────────────────────────
    ' UPDATE — Rename a Report Sub-Type
    ' ─────────────────────────────────────────────────────────────────────────────

    Public Function UpdateReportSubType(reportsSubTypeId As Integer,
                                        newSubTypeName As String) As Boolean
        Dim connection As MySqlConnection = Nothing

        Try
            If reportsSubTypeId <= 0 OrElse String.IsNullOrWhiteSpace(newSubTypeName) Then
                Return False
            End If

            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return False

            Using cmd As New MySqlCommand(
                    "UPDATE reportsubtype " &
                    "SET    ReportSubTypeName = @ReportSubTypeName " &
                    "WHERE  ReportSubTypeId   = @ReportsSubTypeId",
                    connection)
                cmd.Parameters.AddWithValue("@ReportSubTypeName", newSubTypeName.Trim())
                cmd.Parameters.AddWithValue("@ReportsSubTypeId", reportsSubTypeId)
                cmd.ExecuteNonQuery()

                GlobalAuditLogger.Log("NewReportType_Form", "UPDATE REPORT SUBTYPE",
                    LogInForm.CurrentUsername & " updated report sub-type (ID: " & reportsSubTypeId & ")")

                Return True
            End Using

        Catch ex As Exception
            Debug.WriteLine("UpdateReportSubType Error: " & ex.Message)
            Return False
        Finally
            If connection IsNot Nothing AndAlso
               connection.State = ConnectionState.Open Then connection.Close()
        End Try
    End Function

End Class
