Imports MySql.Data.MySqlClient

''' <summary>
''' Resident Main Logic - Handles resident viewing and management business logic
''' Separated from UI form logic for reusability and maintainability
''' DATABASE: barangay_maly
''' </summary>
Public Class ResidentMainLogic

    ''' <summary>
    ''' Result class for resident operations
    ''' </summary>
    Public Class ResidentResult
        Public Property IsSuccess As Boolean
        Public Property Message As String
        Public Property ErrorCode As Integer

        Public Sub New()
            IsSuccess = False
            Message = ""
            ErrorCode = 0
        End Sub
        ''' <summary>
    ''' Update a resident's ResidentStatus (Active, Inactive, Deceased) cleanly.
    ''' </summary>
    Public Function UpdateResidentStatus(residentId As Integer, newStatus As String) As ResidentResult
        Dim result As New ResidentResult()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then
                result.Message = "Unable to connect to database."
                result.ErrorCode = 3
                Return result
            End If

            Dim normalized As String = If(String.IsNullOrWhiteSpace(newStatus), "Active", newStatus.Trim())
            Dim query As String = "UPDATE residents SET ResidentStatus = @Status, Is_Archived = 0 WHERE ResidentId = @ResidentId"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@Status", normalized)
                cmd.Parameters.AddWithValue("@ResidentId", residentId)
                Dim rowsAffected = cmd.ExecuteNonQuery()

                If rowsAffected > 0 Then
                    result.IsSuccess = True
                    result.Message = "Resident status updated to " & normalized & "."
                    result.ErrorCode = 0
                    GlobalAuditLogger.Log("ResidentMain_Form", "UPDATE RESIDENT STATUS",
                        LogInForm.CurrentUsername & " updated resident (ID: " & residentId & ") status to " & normalized)
                Else
                    result.Message = "Failed to update resident status."
                    result.ErrorCode = 1
                End If
            End Using

        Catch ex As Exception
            result.Message = "Error: " & ex.Message
            result.ErrorCode = 3
            Debug.WriteLine("Error updating resident status: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return result
    End Function

End Class

    ''' <summary>
    ''' Get active or archived residents with full formatted household address.
    ''' </summary>
    Public Function GetAllResidents(Optional includeArchived As Boolean = False) As DataTable
        Dim dataTable As New DataTable()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable

            Dim query As String =
                "SELECT r.ResidentId, " & StreetNameLogic.SQL_RESIDENT_LN_FN_MN & " AS FullName, " &
                "r.DateOfBirth, " & StreetNameLogic.SQL_RESIDENCY_DURATION_EXPR & " AS ResidencyDuration, r.Sex, r.CivilStatus, " &
                "r.ContactNumber, IFNULL(r.ResidentStatus, 'Active') AS ResidentStatus, " & StreetNameLogic.SQL_FULL_ADDRESS_EXPR & " AS HouseholdAddress " &
                "FROM residents r " &
                "LEFT JOIN household h ON r.HouseholdId = h.HouseholdID " &
                "LEFT JOIN address a ON h.AddressID = a.AddressID " &
                "WHERE IFNULL(r.Is_Archived, 0) = @IsArchived " &
                If(includeArchived, "", "AND IFNULL(r.ResidentStatus, 'Active') = 'Active' ") &
                "ORDER BY r.LastName, r.FirstName, r.MiddleName"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@IsArchived", If(includeArchived, 1, 0))
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dataTable)
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("Error getting all residents: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return dataTable
    End Function

    ''' <summary>
    ''' Search active or archived residents by name, contact, or household address.
    ''' </summary>
    Public Function SearchResidents(searchTerm As String, Optional includeArchived As Boolean = False) As DataTable
        Dim dataTable As New DataTable()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable

            Dim query As String =
                "SELECT r.ResidentId, " & StreetNameLogic.SQL_RESIDENT_LN_FN_MN & " AS FullName, " &
                "r.DateOfBirth, " & StreetNameLogic.SQL_RESIDENCY_DURATION_EXPR & " AS ResidencyDuration, r.Sex, r.CivilStatus, " &
                "r.ContactNumber, IFNULL(r.ResidentStatus, 'Active') AS ResidentStatus, " & StreetNameLogic.SQL_FULL_ADDRESS_EXPR & " AS HouseholdAddress " &
                "FROM residents r " &
                "LEFT JOIN household h ON r.HouseholdId = h.HouseholdID " &
                "LEFT JOIN address a ON h.AddressID = a.AddressID " &
                "WHERE IFNULL(r.Is_Archived, 0) = @IsArchived AND " &
                If(includeArchived, "", "IFNULL(r.ResidentStatus, 'Active') = 'Active' AND ") &
                "(r.FirstName LIKE @Search OR r.LastName LIKE @Search OR IFNULL(r.MiddleName, '') LIKE @Search " &
                "OR CONCAT(r.LastName, ', ', r.FirstName) LIKE @Search OR CONCAT(r.FirstName, ' ', r.LastName) LIKE @Search " &
                "OR r.ContactNumber LIKE @Search " &
                "OR a.StreetName LIKE @Search OR a.HouseNumber LIKE @Search OR a.BlockNumber LIKE @Search " &
                "OR a.LotNumber LIKE @Search OR a.PhaseNumber LIKE @Search OR a.AreaNumber LIKE @Search) " &
                "ORDER BY r.LastName, r.FirstName, r.MiddleName"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@IsArchived", If(includeArchived, 1, 0))
                cmd.Parameters.AddWithValue("@Search", "%" & searchTerm & "%")
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dataTable)
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("Error searching residents: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return dataTable
    End Function

    Public Function GetResidentCounts() As Tuple(Of Integer, Integer)
        Dim counts = GetResidentTabCounts()
        Return Tuple.Create(counts.Item1, counts.Item4)
    End Function

    Public Function GetResidentTabCounts() As Tuple(Of Integer, Integer, Integer, Integer)
        Dim activeCount As Integer = 0
        Dim inactiveCount As Integer = 0
        Dim deceasedCount As Integer = 0
        Dim archivedCount As Integer = 0
        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return Tuple.Create(0, 0, 0, 0)

            Dim sql As String =
                "SELECT " &
                "SUM(CASE WHEN IFNULL(Is_Archived, 0) = 0 AND IFNULL(ResidentStatus, 'Active') = 'Active' THEN 1 ELSE 0 END) AS ActiveCount, " &
                "SUM(CASE WHEN IFNULL(Is_Archived, 0) = 0 AND ResidentStatus = 'Inactive' THEN 1 ELSE 0 END) AS InactiveCount, " &
                "SUM(CASE WHEN IFNULL(Is_Archived, 0) = 0 AND ResidentStatus = 'Deceased' THEN 1 ELSE 0 END) AS DeceasedCount, " &
                "SUM(CASE WHEN IFNULL(Is_Archived, 0) = 1 THEN 1 ELSE 0 END) AS ArchivedCount " &
                "FROM residents"

            Using cmd As New MySqlCommand(sql, connection)
                Using rdr As MySqlDataReader = cmd.ExecuteReader()
                    If rdr.Read() Then
                        activeCount = If(IsDBNull(rdr("ActiveCount")), 0, Convert.ToInt32(rdr("ActiveCount")))
                        inactiveCount = If(IsDBNull(rdr("InactiveCount")), 0, Convert.ToInt32(rdr("InactiveCount")))
                        deceasedCount = If(IsDBNull(rdr("DeceasedCount")), 0, Convert.ToInt32(rdr("DeceasedCount")))
                        archivedCount = If(IsDBNull(rdr("ArchivedCount")), 0, Convert.ToInt32(rdr("ArchivedCount")))
                    End If
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("GetResidentTabCounts Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
        Return Tuple.Create(activeCount, inactiveCount, deceasedCount, archivedCount)
    End Function

    ''' <summary>
    ''' Returns a single page of active, inactive, deceased, or archived residents using SQL LIMIT/OFFSET,
    ''' plus the total matching record count in totalRecords.
    ''' </summary>
    Public Function GetResidentsPaged(includeArchived As Boolean, searchTerm As String, pageNumber As Integer, pageSize As Integer, ByRef totalRecords As Integer, Optional statusFilter As String = "") As DataTable
        Dim dataTable As New DataTable()
        totalRecords = 0
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable

            Dim safeSize As Integer = Math.Max(1, pageSize)
            Dim safePage As Integer = Math.Max(1, pageNumber)
            Dim hasSearch As Boolean = Not String.IsNullOrWhiteSpace(searchTerm)

            Dim effectiveFilter As String = If(String.IsNullOrWhiteSpace(statusFilter), If(includeArchived, "Archived", "Active"), statusFilter.Trim())
            Dim whereSql As String
            If String.Equals(effectiveFilter, "Archived", StringComparison.OrdinalIgnoreCase) Then
                whereSql = "WHERE IFNULL(r.Is_Archived, 0) = 1 "
            ElseIf String.Equals(effectiveFilter, "Inactive", StringComparison.OrdinalIgnoreCase) Then
                whereSql = "WHERE IFNULL(r.Is_Archived, 0) = 0 AND r.ResidentStatus = 'Inactive' "
            ElseIf String.Equals(effectiveFilter, "Deceased", StringComparison.OrdinalIgnoreCase) Then
                whereSql = "WHERE IFNULL(r.Is_Archived, 0) = 0 AND r.ResidentStatus = 'Deceased' "
            Else
                whereSql = "WHERE IFNULL(r.Is_Archived, 0) = 0 AND IFNULL(r.ResidentStatus, 'Active') = 'Active' "
            End If

            If hasSearch Then
                whereSql &=
                    "AND (r.FirstName LIKE @Search OR r.LastName LIKE @Search OR IFNULL(r.MiddleName, '') LIKE @Search " &
                    "OR CONCAT(r.LastName, ', ', r.FirstName) LIKE @Search OR CONCAT(r.FirstName, ' ', r.LastName) LIKE @Search " &
                    "OR r.ContactNumber LIKE @Search " &
                    "OR a.StreetName LIKE @Search OR a.HouseNumber LIKE @Search OR a.BlockNumber LIKE @Search " &
                    "OR a.LotNumber LIKE @Search OR a.PhaseNumber LIKE @Search OR a.AreaNumber LIKE @Search) "
            End If

            Dim countSql As String =
                "SELECT COUNT(*) " &
                "FROM residents r " &
                "LEFT JOIN household h ON r.HouseholdId = h.HouseholdID " &
                "LEFT JOIN address a ON h.AddressID = a.AddressID " &
                whereSql

            Using countCmd As New MySqlCommand(countSql, connection)
                If hasSearch Then countCmd.Parameters.AddWithValue("@Search", "%" & searchTerm.Trim() & "%")
                Dim obj = countCmd.ExecuteScalar()
                totalRecords = If(obj IsNot Nothing AndAlso Not IsDBNull(obj), Convert.ToInt32(obj), 0)
            End Using

            Dim totalPages As Integer = Math.Max(1, CInt(Math.Ceiling(totalRecords / CDbl(safeSize))))
            If safePage > totalPages Then safePage = totalPages
            Dim offset As Integer = (safePage - 1) * safeSize

            Dim dataSql As String =
                "SELECT r.ResidentId, " & StreetNameLogic.SQL_RESIDENT_LN_FN_MN & " AS FullName, " &
                "r.DateOfBirth, " & StreetNameLogic.SQL_RESIDENCY_DURATION_EXPR & " AS ResidencyDuration, r.Sex, r.CivilStatus, " &
                "r.ContactNumber, IFNULL(r.ResidentStatus, 'Active') AS ResidentStatus, " & StreetNameLogic.SQL_FULL_ADDRESS_EXPR & " AS HouseholdAddress " &
                "FROM residents r " &
                "LEFT JOIN household h ON r.HouseholdId = h.HouseholdID " &
                "LEFT JOIN address a ON h.AddressID = a.AddressID " &
                whereSql &
                "ORDER BY r.LastName, r.FirstName, r.MiddleName " &
                "LIMIT @Limit OFFSET @Offset"

            Using cmd As New MySqlCommand(dataSql, connection)
                If hasSearch Then cmd.Parameters.AddWithValue("@Search", "%" & searchTerm.Trim() & "%")
                cmd.Parameters.AddWithValue("@Limit", safeSize)
                cmd.Parameters.AddWithValue("@Offset", offset)
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dataTable)
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("GetResidentsPaged Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return dataTable
    End Function

    ''' <summary>
    ''' Get resident by ID with full details
    ''' </summary>
    Public Function GetResidentById(residentId As Integer) As DataTable
        Dim dataTable As New DataTable()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable

            Dim query As String = "SELECT * FROM residents WHERE ResidentId = @ResidentId"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@ResidentId", residentId)
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dataTable)
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("Error getting resident by ID: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return dataTable
    End Function

    ''' <summary>
    ''' Archive (mark as archived) resident
    ''' </summary>
    Public Function ArchiveResident(residentId As Integer) As ResidentResult
        Dim result As New ResidentResult()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then
                result.Message = "Unable to connect to database."
                result.ErrorCode = 3
                Return result
            End If

            ' === CORRECTED - Using Is_Archived instead of IsActive ===
            Dim query As String = "UPDATE residents SET Is_Archived = 1 WHERE ResidentId = @ResidentId"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@ResidentId", residentId)
                Dim rowsAffected = cmd.ExecuteNonQuery()

                If rowsAffected > 0 Then
                    result.IsSuccess = True
                    result.Message = "Resident archived successfully."
                    result.ErrorCode = 0
                    ' === LOG AUDIT TRAIL ===
                    GlobalAuditLogger.Log("ResidentMain_Form", "ARCHIVE RESIDENT",
                    LogInForm.CurrentUsername & " archived resident (ID: " & residentId & ")")

                Else
                    result.Message = "Failed to archive resident."
                    result.ErrorCode = 1
                End If
            End Using

        Catch ex As Exception
            result.Message = "Error: " & ex.Message
            result.ErrorCode = 3
            Debug.WriteLine("Error archiving resident: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return result
    End Function

    ''' <summary>
    ''' Retrieve / restore an archived resident back to active status.
    ''' </summary>
    Public Function RestoreResident(residentId As Integer) As ResidentResult
        Dim result As New ResidentResult()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then
                result.Message = "Unable to connect to database."
                result.ErrorCode = 3
                Return result
            End If

            Dim query As String = "UPDATE residents SET Is_Archived = 0 WHERE ResidentId = @ResidentId"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@ResidentId", residentId)
                Dim rowsAffected = cmd.ExecuteNonQuery()

                If rowsAffected > 0 Then
                    result.IsSuccess = True
                    result.Message = "Resident retrieved and restored to Active Residents successfully."
                    result.ErrorCode = 0
                    GlobalAuditLogger.Log("ResidentMain_Form", "RESTORE RESIDENT",
                        LogInForm.CurrentUsername & " retrieved archived resident (ID: " & residentId & ")")
                Else
                    result.Message = "Failed to retrieve resident."
                    result.ErrorCode = 1
                End If
            End Using

        Catch ex As Exception
            result.Message = "Error: " & ex.Message
            result.ErrorCode = 3
            Debug.WriteLine("Error restoring resident: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return result
    End Function

    ''' <summary>
    ''' Update a resident's ResidentStatus (Active, Inactive, Deceased) cleanly.
    ''' </summary>
    Public Function UpdateResidentStatus(residentId As Integer, newStatus As String) As ResidentResult
        Dim result As New ResidentResult()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then
                result.Message = "Unable to connect to database."
                result.ErrorCode = 3
                Return result
            End If

            Dim normalized As String = If(String.IsNullOrWhiteSpace(newStatus), "Active", newStatus.Trim())
            Dim query As String = "UPDATE residents SET ResidentStatus = @Status, Is_Archived = 0 WHERE ResidentId = @ResidentId"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@Status", normalized)
                cmd.Parameters.AddWithValue("@ResidentId", residentId)
                Dim rowsAffected = cmd.ExecuteNonQuery()

                If rowsAffected > 0 Then
                    result.IsSuccess = True
                    result.Message = "Resident status updated to " & normalized & "."
                    result.ErrorCode = 0
                    GlobalAuditLogger.Log("ResidentMain_Form", "UPDATE RESIDENT STATUS",
                        LogInForm.CurrentUsername & " updated resident (ID: " & residentId & ") status to " & normalized)
                Else
                    result.Message = "Failed to update resident status."
                    result.ErrorCode = 1
                End If
            End Using

        Catch ex As Exception
            result.Message = "Error: " & ex.Message
            result.ErrorCode = 3
            Debug.WriteLine("Error updating resident status: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return result
    End Function

End Class
