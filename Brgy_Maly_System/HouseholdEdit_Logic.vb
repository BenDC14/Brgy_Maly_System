Imports MySql.Data.MySqlClient
Imports System.Data

Public Class HouseholdEdit_Logic

    Public Class HouseholdEditResult
        Public Property IsSuccess As Boolean
        Public Property Message As String
        Public Property ErrorCode As Integer

        Public Sub New()
            IsSuccess = False
            Message = ""
            ErrorCode = 0
        End Sub
    End Class

    Public Class HouseholdAddressData
        Public Property HouseholdID As Integer
        Public Property AddressID As Integer
        Public Property StreetName As String
        Public Property HouseNumber As String
        Public Property BlockNumber As String
        Public Property LotNumber As String
        Public Property PhaseNumber As String
        Public Property AreaNumber As String
    End Class

    Public Function GetHouseholdById(householdId As Integer) As HouseholdAddressData
        Dim data As New HouseholdAddressData()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return data

            Dim query As String =
                "SELECT h.HouseholdID, a.AddressID, a.StreetName, " &
                "a.HouseNumber, a.BlockNumber, a.LotNumber, a.PhaseNumber, a.AreaNumber " &
                "FROM household h " &
                "INNER JOIN address a ON h.AddressID = a.AddressID " &
                "WHERE h.HouseholdID = @HouseholdID LIMIT 1"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@HouseholdID", householdId)

                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        data.HouseholdID = SafeInt(reader("HouseholdID"))
                        data.AddressID = SafeInt(reader("AddressID"))
                        data.StreetName = SafeString(reader("StreetName"))
                        data.HouseNumber = SafeString(reader("HouseNumber"))
                        data.BlockNumber = SafeString(reader("BlockNumber"))
                        data.LotNumber = SafeString(reader("LotNumber"))
                        data.PhaseNumber = SafeString(reader("PhaseNumber"))
                        data.AreaNumber = SafeString(reader("AreaNumber"))
                    End If
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("GetHouseholdById Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return data
    End Function

    Public Function GetFamilyHeadsByHousehold(householdId As Integer, Optional searchTerm As String = "") As DataTable
        Dim dataTable As New DataTable()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable

            Dim query As String =
                "SELECT r.ResidentId, " &
                "CONCAT(r.FirstName, ' ', IFNULL(NULLIF(r.MiddleName, ''), ''), ' ', r.LastName) AS FullName, " &
                "r.FirstName, r.MiddleName, r.LastName, r.Sex, r.CivilStatus, r.ContactNumber " &
                "FROM residents r " &
                "WHERE r.HouseholdId = @HouseholdID " &
                "AND (r.Is_Archived = 0 OR r.Is_Archived IS NULL) " &
                "AND (" &
                "EXISTS (" &
                "SELECT 1 FROM residentcategory rc " &
                "INNER JOIN categories c ON rc.CategoryId = c.CategoryId " &
                "WHERE rc.ResidentId = r.ResidentId " &
                "AND LOWER(c.Category) IN ('head', 'family head', 'family heads')" &
                ") " &
                "OR EXISTS (" &
                "SELECT 1 FROM familyhead fh WHERE fh.ResidentId = r.ResidentId" &
                ")" &
                ") "

            If Not String.IsNullOrWhiteSpace(searchTerm) Then
                query &= "AND (r.FirstName LIKE @Search OR r.MiddleName LIKE @Search OR r.LastName LIKE @Search OR r.ContactNumber LIKE @Search) "
            End If

            query &= "ORDER BY r.LastName, r.FirstName"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@HouseholdID", householdId)

                If Not String.IsNullOrWhiteSpace(searchTerm) Then
                    cmd.Parameters.AddWithValue("@Search", "%" & searchTerm.Trim() & "%")
                End If

                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dataTable)
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("GetFamilyHeadsByHousehold Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return dataTable
    End Function

    Public Function GetNonHeadResidentsByHousehold(householdId As Integer, Optional searchTerm As String = "") As DataTable
        Dim dataTable As New DataTable()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable

            Dim query As String =
                "SELECT r.ResidentId, " &
                "CONCAT(r.FirstName, ' ', IFNULL(NULLIF(r.MiddleName, ''), ''), ' ', r.LastName) AS FullName, " &
                "r.FirstName, r.MiddleName, r.LastName, r.Sex, r.CivilStatus, r.ContactNumber " &
                "FROM residents r " &
                "WHERE r.HouseholdId = @HouseholdID " &
                "AND (r.Is_Archived = 0 OR r.Is_Archived IS NULL) " &
                "AND NOT EXISTS (" &
                "SELECT 1 FROM residentcategory rc " &
                "INNER JOIN categories c ON rc.CategoryId = c.CategoryId " &
                "WHERE rc.ResidentId = r.ResidentId " &
                "AND LOWER(c.Category) IN ('head', 'family head', 'family heads')" &
                ") " &
                "AND NOT EXISTS (" &
                "SELECT 1 FROM familyhead fh WHERE fh.ResidentId = r.ResidentId" &
                ") "

            If Not String.IsNullOrWhiteSpace(searchTerm) Then
                query &= "AND (r.FirstName LIKE @Search OR r.MiddleName LIKE @Search OR r.LastName LIKE @Search OR r.ContactNumber LIKE @Search) "
            End If

            query &= "ORDER BY r.LastName, r.FirstName"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@HouseholdID", householdId)

                If Not String.IsNullOrWhiteSpace(searchTerm) Then
                    cmd.Parameters.AddWithValue("@Search", "%" & searchTerm.Trim() & "%")
                End If

                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dataTable)
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("GetNonHeadResidentsByHousehold Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return dataTable
    End Function

    Public Function UpdateAddress(data As HouseholdAddressData) As HouseholdEditResult
        Dim result As New HouseholdEditResult()
        Dim connection As MySqlConnection = Nothing
        Dim transaction As MySqlTransaction = Nothing

        Try
            If data Is Nothing Then
                result.Message = "No household data was provided."
                result.ErrorCode = 1
                Return result
            End If

            If data.AddressID <= 0 Then
                result.Message = "Invalid address ID."
                result.ErrorCode = 1
                Return result
            End If

            If String.IsNullOrWhiteSpace(data.StreetName) Then
                result.Message = "Street Name is required."
                result.ErrorCode = 1
                Return result
            End If

            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then
                result.Message = "Unable to connect to database."
                result.ErrorCode = 3
                Return result
            End If

            transaction = connection.BeginTransaction()

            Dim canonicalStreet As String = StreetNameLogic.EnsureStreetNameExists(data.StreetName, connection, transaction)

            Dim query As String =
                "UPDATE address SET " &
                "StreetName = @StreetName, " &
                "HouseNumber = @HouseNumber, " &
                "BlockNumber = @BlockNumber, " &
                "LotNumber = @LotNumber, " &
                "PhaseNumber = @PhaseNumber, " &
                "AreaNumber = @AreaNumber " &
                "WHERE AddressID = @AddressID"

            Using cmd As New MySqlCommand(query, connection, transaction)
                cmd.Parameters.AddWithValue("@StreetName", canonicalStreet)
                cmd.Parameters.AddWithValue("@HouseNumber", DbValue(data.HouseNumber))
                cmd.Parameters.AddWithValue("@BlockNumber", DbValue(data.BlockNumber))
                cmd.Parameters.AddWithValue("@LotNumber", DbValue(data.LotNumber))
                cmd.Parameters.AddWithValue("@PhaseNumber", DbValue(data.PhaseNumber))
                cmd.Parameters.AddWithValue("@AreaNumber", DbValue(data.AreaNumber))
                cmd.Parameters.AddWithValue("@AddressID", data.AddressID)
                cmd.ExecuteNonQuery()
            End Using

            GlobalAuditLogger.Log("HouseholdEdit_Form", "UPDATE ADDRESS",
                    LogInForm.CurrentUsername & " updated household address details (Household ID: " & data.HouseholdID & ")",
                    connection, transaction)

            transaction.Commit()

            result.IsSuccess = True
            result.Message = "Household address updated successfully."
            result.ErrorCode = 0

        Catch ex As Exception
            Try
                If transaction IsNot Nothing Then transaction.Rollback()
            Catch rollbackEx As Exception
                Debug.WriteLine("UpdateAddress Rollback Error: " & rollbackEx.Message)
            End Try

            result.IsSuccess = False
            result.Message = "Error updating household address: " & ex.Message
            result.ErrorCode = 3
            Debug.WriteLine("UpdateAddress Error: " & ex.Message)

        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return result
    End Function

    Public Function UpdateHousehold(data As HouseholdAddressData) As HouseholdEditResult
        Return UpdateAddress(data)
    End Function

    Private Function DbValue(value As String) As Object
        If String.IsNullOrWhiteSpace(value) Then
            Return DBNull.Value
        End If
        Return value.Trim()
    End Function

    Private Function SafeString(value As Object) As String
        If value Is Nothing OrElse IsDBNull(value) Then
            Return ""
        End If
        Return value.ToString()
    End Function

    Private Function SafeInt(value As Object) As Integer
        If value Is Nothing OrElse IsDBNull(value) Then
            Return 0
        End If
        Return CInt(value)
    End Function

End Class
