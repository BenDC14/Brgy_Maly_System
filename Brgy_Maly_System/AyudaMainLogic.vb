Imports MySql.Data.MySqlClient
Imports System.Data

''' <summary>
''' Resident Main Logic - Handles resident viewing and management business logic
''' Separated from UI form logic for reusability and maintainability
''' DATABASE: barangay_maly
''' </summary>
Public Class AyudaMainLogic

    ''' <summary>
    ''' Result class for resident operations
    ''' </summary>
    Public Class AyudaResult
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
    ''' Get active or archived resident ayudas with essential information
    ''' </summary>
    Public Function GetAllResidentAids(Optional includeArchived As Boolean = False) As DataTable
        Dim dataTable As New DataTable()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable

            Dim query As String = "SELECT ra.ResidentAidId, " & StreetNameLogic.SQL_RESIDENT_LN_FN_MN & " AS ResidentName, " &
                                 "ba.program_title AS ProgramTitle, ba.assistance_type AS AssistanceType, " &
                                 "ra.AidDate, ra.Quantity, ra.Description " &
                                 "FROM residentaid ra " &
                                 "INNER JOIN residents r ON ra.ResidentId = r.ResidentId " &
                                 "INNER JOIN barangayaid ba ON ra.AidId = ba.AidId " &
                                 "WHERE IFNULL(ra.Is_Archived, 0) = @IsArchived " &
                                 "ORDER BY ra.AidDate DESC, r.LastName, r.FirstName, r.MiddleName"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@IsArchived", If(includeArchived, 1, 0))
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dataTable)
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("GetAllResidentAids Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return dataTable
    End Function

    ''' <summary>
    ''' Search active or archived resident ayudas by Resident Name or Program Title
    ''' </summary>
    Public Function SearchResidentAids(searchTerm As String, Optional includeArchived As Boolean = False) As DataTable
        Dim dataTable As New DataTable()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable

            Dim query As String = "SELECT ra.ResidentAidId, " & StreetNameLogic.SQL_RESIDENT_LN_FN_MN & " AS ResidentName, " &
                                 "ba.program_title AS ProgramTitle, ba.assistance_type AS AssistanceType, " &
                                 "ra.AidDate, ra.Quantity, ra.Description " &
                                 "FROM residentaid ra " &
                                 "INNER JOIN residents r ON ra.ResidentId = r.ResidentId " &
                                 "INNER JOIN barangayaid ba ON ra.AidId = ba.AidId " &
                                 "WHERE IFNULL(ra.Is_Archived, 0) = @IsArchived AND " &
                                 "(CONCAT(r.FirstName, ' ', r.LastName) LIKE @SearchTerm OR CONCAT(r.LastName, ', ', r.FirstName) LIKE @SearchTerm " &
                                 "OR r.LastName LIKE @SearchTerm OR r.FirstName LIKE @SearchTerm " &
                                 "OR ba.program_title LIKE @SearchTerm OR ba.assistance_type LIKE @SearchTerm) " &
                                 "ORDER BY ra.AidDate DESC, r.LastName, r.FirstName, r.MiddleName"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@IsArchived", If(includeArchived, 1, 0))
                cmd.Parameters.AddWithValue("@SearchTerm", "%" & searchTerm & "%")
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dataTable)
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("SearchResidentAids Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return dataTable
    End Function

    Public Function GetResidentAidCounts() As Tuple(Of Integer, Integer)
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
                "FROM residentaid"

            Using cmd As New MySqlCommand(sql, connection)
                Using rdr As MySqlDataReader = cmd.ExecuteReader()
                    If rdr.Read() Then
                        activeCount = If(IsDBNull(rdr("ActiveCount")), 0, Convert.ToInt32(rdr("ActiveCount")))
                        archivedCount = If(IsDBNull(rdr("ArchivedCount")), 0, Convert.ToInt32(rdr("ArchivedCount")))
                    End If
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("GetResidentAidCounts Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
        Return Tuple.Create(activeCount, archivedCount)
    End Function

    ''' <summary>
    ''' Returns a single page of active or archived ayuda claim records using SQL LIMIT/OFFSET,
    ''' plus the total matching record count in totalRecords.
    ''' </summary>
    Public Function GetResidentAidsPaged(includeArchived As Boolean, searchTerm As String, pageNumber As Integer, pageSize As Integer, ByRef totalRecords As Integer) As DataTable
        Dim dataTable As New DataTable()
        totalRecords = 0
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable

            Dim safeSize As Integer = Math.Max(1, pageSize)
            Dim safePage As Integer = Math.Max(1, pageNumber)
            Dim hasSearch As Boolean = Not String.IsNullOrWhiteSpace(searchTerm)

            Dim whereSql As String = "WHERE IFNULL(ra.Is_Archived, 0) = @IsArchived "
            If hasSearch Then
                whereSql &=
                    "AND (CONCAT(r.FirstName, ' ', r.LastName) LIKE @Search OR CONCAT(r.LastName, ', ', r.FirstName) LIKE @Search " &
                    "OR r.LastName LIKE @Search OR r.FirstName LIKE @Search " &
                    "OR ba.program_title LIKE @Search OR ba.assistance_type LIKE @Search) "
            End If

            Dim countSql As String =
                "SELECT COUNT(*) " &
                "FROM residentaid ra " &
                "INNER JOIN residents r ON ra.ResidentId = r.ResidentId " &
                "INNER JOIN barangayaid ba ON ra.AidId = ba.AidId " &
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
                "SELECT ra.ResidentAidId, " & StreetNameLogic.SQL_RESIDENT_LN_FN_MN & " AS ResidentName, " &
                "ba.program_title AS ProgramTitle, ba.assistance_type AS AssistanceType, " &
                "ra.AidDate, ra.Quantity, ra.Description " &
                "FROM residentaid ra " &
                "INNER JOIN residents r ON ra.ResidentId = r.ResidentId " &
                "INNER JOIN barangayaid ba ON ra.AidId = ba.AidId " &
                whereSql &
                "ORDER BY ra.AidDate DESC, r.LastName, r.FirstName, r.MiddleName " &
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
            Debug.WriteLine("GetResidentAidsPaged Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return dataTable
    End Function

    ''' <summary>
    ''' Soft-archive resident aid record (Is_Archived = 1)
    ''' </summary>
    Public Function ArchiveResidentAid(residentAidId As Integer) As AyudaResult
        Dim result As New AyudaResult()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then
                result.Message = "Unable to connect to database."
                result.ErrorCode = 3
                Return result
            End If

            Dim query As String = "UPDATE residentaid SET Is_Archived = 1 WHERE ResidentAidId = @ResidentAidId"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@ResidentAidId", residentAidId)
                Dim rowsAffected = cmd.ExecuteNonQuery()

                If rowsAffected > 0 Then
                    GlobalAuditLogger.Log("AyudaMain_Form", "ARCHIVE AID CLAIM",
                        LogInForm.CurrentUsername & " archived resident aid claim (ResidentAidId: " & residentAidId & ")")
                    result.IsSuccess = True
                    result.Message = "Ayuda record archived successfully."
                    result.ErrorCode = 0
                Else
                    result.Message = "Failed to archive record."
                    result.ErrorCode = 1
                End If
            End Using

        Catch ex As Exception
            result.Message = "Error: " & ex.Message
            result.ErrorCode = 3
            Debug.WriteLine("ArchiveResidentAid Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return result
    End Function

    ''' <summary>
    ''' Retrieve / restore an archived resident aid record back to active status.
    ''' </summary>
    Public Function RestoreResidentAid(residentAidId As Integer) As AyudaResult
        Dim result As New AyudaResult()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then
                result.Message = "Unable to connect to database."
                result.ErrorCode = 3
                Return result
            End If

            Dim query As String = "UPDATE residentaid SET Is_Archived = 0 WHERE ResidentAidId = @ResidentAidId"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@ResidentAidId", residentAidId)
                Dim rowsAffected = cmd.ExecuteNonQuery()

                If rowsAffected > 0 Then
                    GlobalAuditLogger.Log("AyudaMain_Form", "RESTORE AID CLAIM",
                        LogInForm.CurrentUsername & " retrieved archived resident aid claim (ResidentAidId: " & residentAidId & ")")
                    result.IsSuccess = True
                    result.Message = "Ayuda record retrieved and restored to Active Records successfully."
                    result.ErrorCode = 0
                Else
                    result.Message = "Failed to retrieve record."
                    result.ErrorCode = 1
                End If
            End Using

        Catch ex As Exception
            result.Message = "Error: " & ex.Message
            result.ErrorCode = 3
            Debug.WriteLine("RestoreResidentAid Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return result
    End Function

End Class