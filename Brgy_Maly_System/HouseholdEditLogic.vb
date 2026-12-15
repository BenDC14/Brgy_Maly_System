Imports MySql.Data.MySqlClient

''' <summary>
''' Household Edit Logic - Handles household editing business logic
''' Separated from UI form logic for reusability and maintainability
''' </summary>
Public Class HouseholdEditLogic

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
                "SELECT h.HouseholdID, a.AddressID, a.StreetName, a.HouseNumber, a.BlockNumber, " &
                "a.LotNumber, a.PhaseNumber, a.AreaNumber " &
                "FROM household h " &
                "INNER JOIN address a ON h.AddressID = a.AddressID " &
                "WHERE h.HouseholdID = @HouseholdID"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@HouseholdID", householdId)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        data.HouseholdID = CInt(reader("HouseholdID"))
                        data.AddressID = CInt(reader("AddressID"))
                        data.StreetName = If(IsDBNull(reader("StreetName")), "", reader("StreetName").ToString())
                        data.HouseNumber = If(IsDBNull(reader("HouseNumber")), "", reader("HouseNumber").ToString())
                        data.BlockNumber = If(IsDBNull(reader("BlockNumber")), "", reader("BlockNumber").ToString())
                        data.LotNumber = If(IsDBNull(reader("LotNumber")), "", reader("LotNumber").ToString())
                        data.PhaseNumber = If(IsDBNull(reader("PhaseNumber")), "", reader("PhaseNumber").ToString())
                        data.AreaNumber = If(IsDBNull(reader("AreaNumber")), "", reader("AreaNumber").ToString())
                    End If
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("Error getting household by ID: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return data
    End Function

    Public Function UpdateHousehold(data As HouseholdAddressData) As HouseholdEditResult
        Dim result As New HouseholdEditResult()
        Dim connection As MySqlConnection = Nothing

        Try
            If data Is Nothing OrElse String.IsNullOrWhiteSpace(data.StreetName) Then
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

            Dim transaction As MySqlTransaction = connection.BeginTransaction()

            Try
                Dim canonicalStreet As String = StreetNameLogic.EnsureStreetNameExists(data.StreetName, connection, transaction)

                Dim addressQuery As String =
                    "UPDATE address SET StreetName = @StreetName, HouseNumber = @HouseNumber, " &
                    "BlockNumber = @BlockNumber, LotNumber = @LotNumber, PhaseNumber = @PhaseNumber, " &
                    "AreaNumber = @AreaNumber WHERE AddressID = @AddressID"

                Using addressCmd As New MySqlCommand(addressQuery, connection, transaction)
                    addressCmd.Parameters.AddWithValue("@StreetName", canonicalStreet)
                    addressCmd.Parameters.AddWithValue("@HouseNumber", If(String.IsNullOrWhiteSpace(data.HouseNumber), DBNull.Value, data.HouseNumber.Trim()))
                    addressCmd.Parameters.AddWithValue("@BlockNumber", If(String.IsNullOrWhiteSpace(data.BlockNumber), DBNull.Value, data.BlockNumber.Trim()))
                    addressCmd.Parameters.AddWithValue("@LotNumber", If(String.IsNullOrWhiteSpace(data.LotNumber), DBNull.Value, data.LotNumber.Trim()))
                    addressCmd.Parameters.AddWithValue("@PhaseNumber", If(String.IsNullOrWhiteSpace(data.PhaseNumber), DBNull.Value, data.PhaseNumber.Trim()))
                    addressCmd.Parameters.AddWithValue("@AreaNumber", If(String.IsNullOrWhiteSpace(data.AreaNumber), DBNull.Value, data.AreaNumber.Trim()))
                    addressCmd.Parameters.AddWithValue("@AddressID", data.AddressID)
                    addressCmd.ExecuteNonQuery()
                End Using

                GlobalAuditLogger.Log("HouseholdEdit_Form", "UPDATE HOUSEHOLD",
                    LogInForm.CurrentUsername & " updated household address (Household ID: " & data.HouseholdID & ")",
                    connection, transaction)

                transaction.Commit()

                result.IsSuccess = True
                result.Message = "Household updated successfully."
                result.ErrorCode = 0

            Catch ex As Exception
                transaction.Rollback()
                result.Message = "Error updating household: " & ex.Message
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

End Class
