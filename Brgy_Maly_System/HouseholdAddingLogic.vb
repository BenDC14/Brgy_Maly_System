Imports MySql.Data.MySqlClient

''' <summary>
''' Household Adding Logic - Handles all household and address business logic
''' Works with streetnames, address, and household tables.
''' </summary>
Public Class HouseholdAddingLogic

    Public Class HouseholdResult
        Public Property IsSuccess As Boolean
        Public Property Message As String
        Public Property ErrorCode As Integer
        Public Property HouseholdId As Integer
        Public Property AddressId As Integer

        Public Sub New()
            IsSuccess = False
            Message = ""
            ErrorCode = 0
            HouseholdId = -1
            AddressId = -1
        End Sub
    End Class

    Public Class HouseholdAddressData
        Public Property StreetName As String
        Public Property HouseNumber As String
        Public Property BlockNumber As String
        Public Property LotNumber As String
        Public Property PhaseNumber As String
        Public Property AreaNumber As String
    End Class

    Public Function ValidateHouseholdData(data As HouseholdAddressData) As HouseholdResult
        Dim result As New HouseholdResult()

        If data Is Nothing OrElse String.IsNullOrWhiteSpace(data.StreetName) Then
            result.Message = "Street Name is required."
            result.ErrorCode = 1
            Return result
        End If

        result.IsSuccess = True
        result.Message = "Validation passed."
        result.ErrorCode = 0
        Return result
    End Function

    Public Function AddHouseholdWithAddress(data As HouseholdAddressData) As HouseholdResult
        Dim result As New HouseholdResult()
        Dim connection As MySqlConnection = Nothing

        Try
            Dim validationResult = ValidateHouseholdData(data)
            If Not validationResult.IsSuccess Then
                Return validationResult
            End If

            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then
                result.Message = "Unable to connect to database."
                result.ErrorCode = 3
                Return result
            End If

            Dim transaction As MySqlTransaction = connection.BeginTransaction()

            Try
                ' Auto-register new street name if needed
                Dim canonicalStreet As String = StreetNameLogic.EnsureStreetNameExists(data.StreetName, connection, transaction)

                Dim addressQuery As String =
                    "INSERT INTO address (HouseNumber, BlockNumber, LotNumber, PhaseNumber, AreaNumber, StreetName) " &
                    "VALUES (@HouseNumber, @BlockNumber, @LotNumber, @PhaseNumber, @AreaNumber, @StreetName)"

                Dim addressId As Long = 0

                Using addressCmd As New MySqlCommand(addressQuery, connection, transaction)
                    addressCmd.Parameters.AddWithValue("@HouseNumber", DbNullOrTrim(data.HouseNumber))
                    addressCmd.Parameters.AddWithValue("@BlockNumber", DbNullOrTrim(data.BlockNumber))
                    addressCmd.Parameters.AddWithValue("@LotNumber", DbNullOrTrim(data.LotNumber))
                    addressCmd.Parameters.AddWithValue("@PhaseNumber", DbNullOrTrim(data.PhaseNumber))
                    addressCmd.Parameters.AddWithValue("@AreaNumber", DbNullOrTrim(data.AreaNumber))
                    addressCmd.Parameters.AddWithValue("@StreetName", canonicalStreet)

                    addressCmd.ExecuteNonQuery()
                    addressId = addressCmd.LastInsertedId
                End Using

                Dim householdQuery As String =
                    "INSERT INTO household (AddressID, Is_Archived) VALUES (@AddressID, 0)"

                Using householdCmd As New MySqlCommand(householdQuery, connection, transaction)
                    householdCmd.Parameters.AddWithValue("@AddressID", addressId)
                    householdCmd.ExecuteNonQuery()
                    result.HouseholdId = CInt(householdCmd.LastInsertedId)
                End Using

                GlobalAuditLogger.Log("HouseholdAdding_Form", "ADD HOUSEHOLD",
                    LogInForm.CurrentUsername & " added household (ID: " & result.HouseholdId & ", Street: " & canonicalStreet & ")",
                    connection, transaction)

                transaction.Commit()

                result.IsSuccess = True
                result.Message = "Household added successfully."
                result.ErrorCode = 0
                result.AddressId = CInt(addressId)

            Catch ex As Exception
                transaction.Rollback()
                result.Message = "Error adding household: " & ex.Message
                result.ErrorCode = 3
                Debug.WriteLine("Error in AddHouseholdWithAddress transaction: " & ex.Message)
            End Try

        Catch ex As MySqlException
            result.Message = "Database error: " & ex.Message
            result.ErrorCode = 3
        Catch ex As Exception
            result.Message = "An error occurred: " & ex.Message
            result.ErrorCode = 3
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return result
    End Function

    Public Function GetHouseholdWithAddress(householdId As Integer) As DataTable
        Dim dataTable As New DataTable()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable

            Dim query As String =
                "SELECT h.HouseholdID, a.AddressID, a.StreetName, a.HouseNumber, a.BlockNumber, a.LotNumber, a.PhaseNumber, a.AreaNumber, " &
                StreetNameLogic.SQL_FULL_ADDRESS_EXPR & " AS FullAddress " &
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
            Debug.WriteLine("Error getting household: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return dataTable
    End Function

    Public Function GetAllHouseholds() As DataTable
        Dim dataTable As New DataTable()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable

            Dim query As String =
                "SELECT h.HouseholdID, a.AddressID, a.StreetName, a.HouseNumber, a.BlockNumber, a.LotNumber, a.PhaseNumber, a.AreaNumber, " &
                StreetNameLogic.SQL_FULL_ADDRESS_EXPR & " AS FullAddress " &
                "FROM household h " &
                "INNER JOIN address a ON h.AddressID = a.AddressID " &
                "WHERE IFNULL(h.Is_Archived, 0) = 0 " &
                "ORDER BY a.StreetName, a.HouseNumber"

            Using cmd As New MySqlCommand(query, connection)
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

    Public Function SearchHouseholds(searchTerm As String) As DataTable
        Dim dataTable As New DataTable()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable

            Dim query As String =
                "SELECT h.HouseholdID, a.AddressID, a.StreetName, a.HouseNumber, a.BlockNumber, a.LotNumber, a.PhaseNumber, a.AreaNumber, " &
                StreetNameLogic.SQL_FULL_ADDRESS_EXPR & " AS FullAddress " &
                "FROM household h " &
                "INNER JOIN address a ON h.AddressID = a.AddressID " &
                "WHERE IFNULL(h.Is_Archived, 0) = 0 " &
                "AND (a.StreetName LIKE @Search OR IFNULL(a.HouseNumber,'') LIKE @Search OR " &
                "     IFNULL(a.BlockNumber,'') LIKE @Search OR IFNULL(a.LotNumber,'') LIKE @Search OR " &
                "     IFNULL(a.PhaseNumber,'') LIKE @Search OR IFNULL(a.AreaNumber,'') LIKE @Search) " &
                "ORDER BY a.StreetName, a.HouseNumber"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@Search", "%" & searchTerm.Trim() & "%")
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

    Public Function DeleteHousehold(householdId As Integer) As HouseholdResult
        Dim result As New HouseholdResult()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then
                result.Message = "Unable to connect to database."
                result.ErrorCode = 3
                Return result
            End If

            Dim transaction As MySqlTransaction = connection.BeginTransaction()
            Try
                Dim query As String = "UPDATE household SET Is_Archived = 1 WHERE HouseholdID = @HouseholdID"
                Using cmd As New MySqlCommand(query, connection, transaction)
                    cmd.Parameters.AddWithValue("@HouseholdID", householdId)
                    cmd.ExecuteNonQuery()
                End Using

                GlobalAuditLogger.Log("HouseholdAdding_Form", "ARCHIVE HOUSEHOLD",
                    LogInForm.CurrentUsername & " archived household (ID: " & householdId & ")",
                    connection, transaction)

                transaction.Commit()
                result.IsSuccess = True
                result.Message = "Household archived successfully."
                result.ErrorCode = 0
            Catch ex As Exception
                transaction.Rollback()
                result.Message = "Error archiving household: " & ex.Message
                result.ErrorCode = 3
            End Try
        Catch ex As Exception
            result.Message = "Error: " & ex.Message
            result.ErrorCode = 3
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return result
    End Function

    Private Function DbNullOrTrim(val As String) As Object
        If String.IsNullOrWhiteSpace(val) Then Return DBNull.Value
        Return val.Trim()
    End Function
End Class
