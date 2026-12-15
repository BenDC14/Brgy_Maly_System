Imports MySql.Data.MySqlClient

''' <summary>
''' Household Main Logic - Handles all household viewing and management business logic
''' Separated from UI form logic for reusability and maintainability
''' </summary>
Public Class HouseholdMainLogic

    ''' <summary>
    ''' Result class for household operations
    ''' </summary>
    Public Class HouseholdResult
        Public Property IsSuccess As Boolean
        Public Property Message As String
        Public Property ErrorCode As Integer

        Public Sub New()
            IsSuccess = False
            Message = ""
            ErrorCode = 0
        End Sub
    End Class

    ''' <summary>
    ''' Get active or archived households with essential address information
    ''' </summary>
    Public Function GetAllHouseholds(Optional includeArchived As Boolean = False) As DataTable
        Dim dataTable As New DataTable()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable

            Dim query As String =
                "SELECT h.HouseholdID, a.StreetName, a.HouseNumber, a.BlockNumber, a.LotNumber, a.PhaseNumber, a.AreaNumber " &
                "FROM household h " &
                "INNER JOIN address a ON h.AddressID = a.AddressID " &
                "WHERE IFNULL(h.Is_Archived, 0) = @IsArchived " &
                "ORDER BY a.StreetName, a.BlockNumber, a.LotNumber, a.HouseNumber"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@IsArchived", If(includeArchived, 1, 0))
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dataTable)
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("Error getting all households: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return dataTable
    End Function

    ''' <summary>
    ''' Search active or archived households by street, house, block, lot, phase, or area
    ''' </summary>
    Public Function SearchHouseholds(searchTerm As String, Optional includeArchived As Boolean = False) As DataTable
        Dim dataTable As New DataTable()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable

            Dim query As String =
                "SELECT h.HouseholdID, a.StreetName, a.HouseNumber, a.BlockNumber, a.LotNumber, a.PhaseNumber, a.AreaNumber " &
                "FROM household h " &
                "INNER JOIN address a ON h.AddressID = a.AddressID " &
                "WHERE IFNULL(h.Is_Archived, 0) = @IsArchived AND " &
                "(a.StreetName LIKE @Search OR a.HouseNumber LIKE @Search OR a.BlockNumber LIKE @Search OR " &
                " a.LotNumber LIKE @Search OR a.PhaseNumber LIKE @Search OR a.AreaNumber LIKE @Search) " &
                "ORDER BY a.StreetName, a.BlockNumber, a.LotNumber, a.HouseNumber"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@IsArchived", If(includeArchived, 1, 0))
                cmd.Parameters.AddWithValue("@Search", "%" & searchTerm & "%")
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dataTable)
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("Error searching households: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return dataTable
    End Function

    Public Function GetHouseholdCounts() As Tuple(Of Integer, Integer)
        Dim activeCount As Integer = 0
        Dim archivedCount As Integer = 0
        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return Tuple.Create(0, 0)

            Dim sql As String =
                "SELECT " &
                "SUM(CASE WHEN IFNULL(Is_Archived, 0) = 0 THEN 1 ELSE 0 END) AS ActiveCount, " &
                "SUM(CASE WHEN IFNULL(Is_Archived, 0) = 1 THEN 1 ELSE 0 END) AS ArchivedCount " &
                "FROM household"

            Using cmd As New MySqlCommand(sql, connection)
                Using rdr As MySqlDataReader = cmd.ExecuteReader()
                    If rdr.Read() Then
                        activeCount = If(IsDBNull(rdr("ActiveCount")), 0, Convert.ToInt32(rdr("ActiveCount")))
                        archivedCount = If(IsDBNull(rdr("ArchivedCount")), 0, Convert.ToInt32(rdr("ArchivedCount")))
                    End If
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("GetHouseholdCounts Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
        Return Tuple.Create(activeCount, archivedCount)
    End Function

    ''' <summary>
    ''' Returns a single page of active or archived households using SQL LIMIT/OFFSET,
    ''' plus the total matching record count in totalRecords.
    ''' </summary>
    Public Function GetHouseholdsPaged(includeArchived As Boolean, searchTerm As String, pageNumber As Integer, pageSize As Integer, ByRef totalRecords As Integer) As DataTable
        Dim dataTable As New DataTable()
        totalRecords = 0
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable

            Dim safeSize As Integer = Math.Max(1, pageSize)
            Dim safePage As Integer = Math.Max(1, pageNumber)
            Dim hasSearch As Boolean = Not String.IsNullOrWhiteSpace(searchTerm)

            Dim whereSql As String = "WHERE IFNULL(h.Is_Archived, 0) = @IsArchived "
            If hasSearch Then
                whereSql &=
                    "AND (a.StreetName LIKE @Search OR a.HouseNumber LIKE @Search OR a.BlockNumber LIKE @Search " &
                    "OR a.LotNumber LIKE @Search OR a.PhaseNumber LIKE @Search OR a.AreaNumber LIKE @Search) "
            End If

            Dim countSql As String =
                "SELECT COUNT(*) " &
                "FROM household h " &
                "INNER JOIN address a ON h.AddressID = a.AddressID " &
                whereSql

            Using countCmd As New MySqlCommand(countSql, connection)
                countCmd.Parameters.AddWithValue("@IsArchived", If(includeArchived, 1, 0))
                If hasSearch Then countCmd.Parameters.AddWithValue("@Search", "%" & searchTerm.Trim() & "%")
                Dim obj = countCmd.ExecuteScalar()
                totalRecords = If(obj IsNot Nothing AndAlso Not IsDBNull(obj), Convert.ToInt32(obj), 0)
            End Using

            Dim totalPages As Integer = Math.Max(1, CInt(Math.Ceiling(totalRecords / CDbl(safeSize))))
            If safePage > totalPages Then safePage = totalPages
            Dim offset As Integer = (safePage - 1) * safeSize

            Dim dataSql As String =
                "SELECT h.HouseholdID, a.StreetName, a.HouseNumber, a.BlockNumber, a.LotNumber, a.PhaseNumber, a.AreaNumber " &
                "FROM household h " &
                "INNER JOIN address a ON h.AddressID = a.AddressID " &
                whereSql &
                "ORDER BY a.StreetName, a.BlockNumber, a.LotNumber, a.HouseNumber " &
                "LIMIT @Limit OFFSET @Offset"

            Using cmd As New MySqlCommand(dataSql, connection)
                cmd.Parameters.AddWithValue("@IsArchived", If(includeArchived, 1, 0))
                If hasSearch Then cmd.Parameters.AddWithValue("@Search", "%" & searchTerm.Trim() & "%")
                cmd.Parameters.AddWithValue("@Limit", safeSize)
                cmd.Parameters.AddWithValue("@Offset", offset)
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dataTable)
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("GetHouseholdsPaged Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return dataTable
    End Function

    ''' <summary>
    ''' Get full household details by ID
    ''' </summary>
    Public Function GetHouseholdById(householdId As Integer) As DataTable
        Dim dataTable As New DataTable()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable

            Dim query As String =
                "SELECT h.HouseholdID, a.AddressID, a.HouseNumber, a.BlockNumber, " &
                "a.LotNumber, a.PhaseNumber, a.AreaNumber, a.StreetName, IFNULL(h.Is_Archived, 0) AS Is_Archived " &
                "FROM household h " &
                "INNER JOIN address a ON h.AddressID = a.AddressID " &
                "WHERE h.HouseholdID = @HouseholdID"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@HouseholdID", householdId)
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dataTable)
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("Error getting household by ID: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return dataTable
    End Function

    ''' <summary>
    ''' Soft-archive household (sets Is_Archived = 1 so it can be retrieved later).
    ''' </summary>
    Public Function ArchiveHousehold(householdId As Integer) As HouseholdResult
        Dim result As New HouseholdResult()
        Dim connection As MySqlConnection = Nothing
        Dim transaction As MySqlTransaction = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then
                result.Message = "Unable to connect to database."
                result.ErrorCode = 3
                Return result
            End If

            transaction = connection.BeginTransaction()

            Try
                Dim archiveQuery As String = "UPDATE household SET Is_Archived = 1 WHERE HouseholdID = @HouseholdID"
                Dim rowsAffected As Integer = 0
                Using archiveCmd As New MySqlCommand(archiveQuery, connection, transaction)
                    archiveCmd.Parameters.AddWithValue("@HouseholdID", householdId)
                    rowsAffected = archiveCmd.ExecuteNonQuery()
                End Using

                If rowsAffected = 0 Then
                    transaction.Rollback()
                    result.Message = "Household record not found."
                    result.ErrorCode = 1
                    Return result
                End If

                GlobalAuditLogger.Log("HouseholdMain_Form", "ARCHIVE HOUSEHOLD",
                    LogInForm.CurrentUsername & " archived household (ID: " & householdId & ")",
                    connection, transaction)

                transaction.Commit()

                result.IsSuccess = True
                result.Message = "Household archived successfully."
                result.ErrorCode = 0

            Catch ex As Exception
                Try : transaction.Rollback() : Catch : End Try
                result.Message = "Error archiving household: " & ex.Message
                result.ErrorCode = 3
                Debug.WriteLine("Error in archive transaction: " & ex.Message)
            End Try

        Catch ex As Exception
            result.Message = "Error: " & ex.Message
            result.ErrorCode = 3
            Debug.WriteLine("Error in ArchiveHousehold: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return result
    End Function

    ''' <summary>
    ''' Retrieve / restore an archived household back to active status.
    ''' </summary>
    Public Function RestoreHousehold(householdId As Integer) As HouseholdResult
        Dim result As New HouseholdResult()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then
                result.Message = "Unable to connect to database."
                result.ErrorCode = 3
                Return result
            End If

            Dim query As String = "UPDATE household SET Is_Archived = 0 WHERE HouseholdID = @HouseholdID"
            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@HouseholdID", householdId)
                Dim rowsAffected = cmd.ExecuteNonQuery()

                If rowsAffected > 0 Then
                    result.IsSuccess = True
                    result.Message = "Household retrieved and restored to Active Households successfully."
                    result.ErrorCode = 0
                    GlobalAuditLogger.Log("HouseholdMain_Form", "RESTORE HOUSEHOLD",
                        LogInForm.CurrentUsername & " retrieved archived household (ID: " & householdId & ")")
                Else
                    result.Message = "Failed to retrieve household."
                    result.ErrorCode = 1
                End If
            End Using

        Catch ex As Exception
            result.Message = "Error: " & ex.Message
            result.ErrorCode = 3
            Debug.WriteLine("Error restoring household: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return result
    End Function

End Class
