Imports MySql.Data.MySqlClient
Imports System.Data

Public Class ResidentAddingLogic

    Public Class ResidentOperationResult
        Public Property IsSuccess As Boolean
        Public Property Message As String
        Public Property ErrorCode As Integer
        Public Property ResidentId As Integer

        Public Sub New()
            IsSuccess = False
            Message = ""
            ErrorCode = 0
            ResidentId = -1
        End Sub
    End Class

    Public Class ResidentData
        Public Property ResidentId As Integer
        Public Property FirstName As String
        Public Property LastName As String
        Public Property MiddleName As String
        Public Property Suffix As String
        Public Property DateOfBirth As Date
        Public Property ResidencyStartDate As Date?
        Public Property PlaceOfBirth As String
        Public Property Sex As String
        Public Property CivilStatus As String
        Public Property Religion As String
        Public Property Citizenship As String
        Public Property Occupation As String
        Public Property ContactNumber As String
        Public Property EmailAddress As String
        Public Property Voter As Boolean
        Public Property ResidentStatus As String
        Public Property HouseholdId As Integer
        Public Property NewHouseholdText As String
        Public Property EducationLevel As String
        Public Property EducationalStatus As String
        Public Property AdditionalInfo As String
        Public Property SelectedCategoryIds As List(Of Integer)

        Public Sub New()
            SelectedCategoryIds = New List(Of Integer)()
            AdditionalInfo = ""
            ResidentStatus = "Active"
            NewHouseholdText = ""
        End Sub
    End Class

    Public Function GetCategoriesTable() As DataTable
        Dim dataTable As New DataTable()
        Dim connection As MySqlConnection = Nothing

        dataTable.Columns.Add("CategoryId", GetType(Integer))
        dataTable.Columns.Add("Category", GetType(String))

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable

            Dim query As String =
                "SELECT CategoryId, Category " &
                "FROM categories " &
                "ORDER BY Category ASC"

            Using cmd As New MySqlCommand(query, connection)
                Using adapter As New MySqlDataAdapter(cmd)
                    dataTable.Clear()
                    adapter.Fill(dataTable)
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("GetCategoriesTable Error: " & ex.Message)
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_resident_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return dataTable
    End Function

    Public Function GetSeniorCategoryId() As Integer
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return -1

            Dim query As String =
                "SELECT CategoryId FROM categories " &
                "WHERE LOWER(Category) IN ('senior', 'senior citizen', 'senior citizens', 'seniors') LIMIT 1"

            Using cmd As New MySqlCommand(query, connection)
                Dim result = cmd.ExecuteScalar()
                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    Return CInt(result)
                End If
            End Using

        Catch ex As Exception
            Debug.WriteLine("GetSeniorCategoryId Error: " & ex.Message)
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_resident_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return -1
    End Function

    Public Function GetAllHouseholds() As DataTable
        Dim dataTable As New DataTable()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable

            Dim query As String =
                "SELECT h.HouseholdID, " &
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
            Debug.WriteLine("GetAllHouseholds Error: " & ex.Message)
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_resident_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return dataTable
    End Function

    Public Function GetHouseholdAddress(householdId As Integer) As String
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return ""

            Dim query As String =
                "SELECT " & StreetNameLogic.SQL_FULL_ADDRESS_EXPR & " AS FullAddress " &
                "FROM household h " &
                "INNER JOIN address a ON h.AddressID = a.AddressID " &
                "WHERE h.HouseholdID = @HouseholdID"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@HouseholdID", householdId)
                Dim result = cmd.ExecuteScalar()

                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    Return result.ToString()
                End If
            End Using

        Catch ex As Exception
            Debug.WriteLine("GetHouseholdAddress Error: " & ex.Message)
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_resident_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return ""
    End Function

    Public Function GetResidentById(residentId As Integer) As ResidentData
        Dim data As New ResidentData()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return data

            Using cmd As New MySqlCommand("SELECT * FROM residents WHERE ResidentId = @ResidentId", connection)
                cmd.Parameters.AddWithValue("@ResidentId", residentId)

                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        data.ResidentId = CInt(reader("ResidentId"))
                        data.FirstName = DBNullToString(reader("FirstName"))
                        data.LastName = DBNullToString(reader("LastName"))
                        data.MiddleName = DBNullToString(reader("MiddleName"))
                        data.Suffix = DBNullToString(reader("Suffix"))
                        data.DateOfBirth = If(IsDBNull(reader("DateOfBirth")), Today, CDate(reader("DateOfBirth")))
                        If HasColumn(reader, "ResidencyStartDate") AndAlso Not IsDBNull(reader("ResidencyStartDate")) Then
                            data.ResidencyStartDate = CDate(reader("ResidencyStartDate")).Date
                        Else
                            data.ResidencyStartDate = Nothing
                        End If
                        data.PlaceOfBirth = DBNullToString(reader("PlaceOfBirth"))
                        data.Sex = DBNullToString(reader("Sex"))
                        data.CivilStatus = DBNullToString(reader("CivilStatus"))
                        data.Religion = DBNullToString(reader("Religion"))
                        data.Citizenship = DBNullToString(reader("Citizenship"))
                        data.Occupation = DBNullToString(reader("Occupation"))
                        data.ContactNumber = DBNullToString(reader("ContactNumber"))
                        data.EmailAddress = DBNullToString(reader("EmailAddress"))
                        data.Voter = If(IsDBNull(reader("Voter")), False, CBool(reader("Voter")))
                        data.ResidentStatus = If(HasColumn(reader, "ResidentStatus") AndAlso Not IsDBNull(reader("ResidentStatus")) AndAlso Not String.IsNullOrWhiteSpace(reader("ResidentStatus").ToString()), reader("ResidentStatus").ToString().Trim(), "Active")
                        data.HouseholdId = If(IsDBNull(reader("HouseholdId")), -1, CInt(reader("HouseholdId")))
                    End If
                End Using
            End Using

            Using cmd As New MySqlCommand(
                "SELECT EducationLevel, EducationStatus " &
                "FROM education " &
                "WHERE ResidentID = @ResidentID LIMIT 1", connection)

                cmd.Parameters.AddWithValue("@ResidentID", residentId)

                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        data.EducationLevel = DBNullToString(reader("EducationLevel"))
                        data.EducationalStatus = DBNullToString(reader("EducationStatus"))
                    End If
                End Using
            End Using

            Using cmd As New MySqlCommand(
                "SELECT CategoryId, AdditionalInfo " &
                "FROM residentcategory " &
                "WHERE ResidentId = @ResidentId", connection)

                cmd.Parameters.AddWithValue("@ResidentId", residentId)

                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    data.SelectedCategoryIds = New List(Of Integer)()

                    While reader.Read()
                        data.SelectedCategoryIds.Add(CInt(reader("CategoryId")))

                        If String.IsNullOrWhiteSpace(data.AdditionalInfo) AndAlso Not IsDBNull(reader("AdditionalInfo")) Then
                            data.AdditionalInfo = reader("AdditionalInfo").ToString()
                        End If
                    End While
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("GetResidentById Error: " & ex.Message)
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_resident_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return data
    End Function

    Public Function ValidateResidentData(data As ResidentData) As ResidentOperationResult
        Dim result As New ResidentOperationResult()

        If String.IsNullOrWhiteSpace(data.FirstName) Then
            result.Message = "First name is required."
            result.ErrorCode = 1
            Return result
        End If

        If String.IsNullOrWhiteSpace(data.LastName) Then
            result.Message = "Last name is required."
            result.ErrorCode = 1
            Return result
        End If

        If String.IsNullOrWhiteSpace(data.Sex) Then
            result.Message = "Sex is required."
            result.ErrorCode = 1
            Return result
        End If

        If data.HouseholdId <= 0 AndAlso String.IsNullOrWhiteSpace(data.NewHouseholdText) Then
            result.Message = "Please select a valid household or enter a new household address."
            result.ErrorCode = 1
            Return result
        End If

        If data.HouseholdId = -999 AndAlso String.IsNullOrWhiteSpace(data.NewHouseholdText) Then
            result.Message = "Please enter the new household address."
            result.ErrorCode = 1
            Return result
        End If

        If data.ResidencyStartDate.HasValue Then
            If data.ResidencyStartDate.Value.Date > DateTime.Today Then
                result.Message = "Residency start date cannot be in the future."
                result.ErrorCode = 1
                Return result
            End If
            If data.ResidencyStartDate.Value.Date < data.DateOfBirth.Date Then
                result.Message = "Residency start date cannot be earlier than the resident's date of birth."
                result.ErrorCode = 1
                Return result
            End If
        End If

        result.IsSuccess = True
        result.Message = "Validation passed."
        result.ErrorCode = 0
        Return result
    End Function

    Public Function AddResident(data As ResidentData) As ResidentOperationResult
        Dim result As New ResidentOperationResult()
        Dim connection As MySqlConnection = Nothing
        Dim transaction As MySqlTransaction = Nothing

        Try
            Dim validationResult As ResidentOperationResult = ValidateResidentData(data)
            If Not validationResult.IsSuccess Then
                Return validationResult
            End If

            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then
                result.Message = "Unable to connect to the database."
                result.ErrorCode = 3
                Return result
            End If

            Dim lockAcquired As Boolean = ConnectDB_Module.AcquireNamedLock(connection, "brgy_resident_write", 10)
            If Not lockAcquired Then
                result.Message = "Another user is currently saving a resident record. Please try again."
                result.ErrorCode = 3
                Return result
            End If

            transaction = connection.BeginTransaction()

            Try
                Dim dupMsg As String = ""
                If IsDuplicateResident(connection, transaction, data.FirstName, data.LastName, data.MiddleName, data.DateOfBirth, -1, dupMsg) Then
                    transaction.Rollback()
                    result.Message = dupMsg
                    result.ErrorCode = 2
                    Return result
                End If

                If data.HouseholdId = -999 OrElse (data.HouseholdId <= 0 AndAlso Not String.IsNullOrWhiteSpace(data.NewHouseholdText)) Then
                    data.HouseholdId = CreateQuickHousehold(data.NewHouseholdText, connection, transaction)
                    If data.HouseholdId <= 0 Then
                        transaction.Rollback()
                        result.Message = "Unable to create the new household. Please provide at least the street name."
                        result.ErrorCode = 1
                        Return result
                    End If
                End If

                If String.Equals(NormalizeStatus(data.ResidentStatus), "Deceased", StringComparison.OrdinalIgnoreCase) Then
                    data.SelectedCategoryIds = New List(Of Integer)()
                End If

                Dim residentId As Long

                Dim insertResidentSql As String =
                    "INSERT INTO residents " &
                    "(FirstName, LastName, MiddleName, Suffix, DateOfBirth, ResidencyStartDate, PlaceOfBirth, " &
                    "Sex, CivilStatus, Religion, Citizenship, Occupation, ContactNumber, " &
                    "EmailAddress, Voter, ResidentStatus, HouseholdId, Is_Archived) " &
                    "VALUES " &
                    "(@FirstName, @LastName, @MiddleName, @Suffix, @DateOfBirth, @ResidencyStartDate, @PlaceOfBirth, " &
                    "@Sex, @CivilStatus, @Religion, @Citizenship, @Occupation, @ContactNumber, " &
                    "@EmailAddress, @Voter, @ResidentStatus, @HouseholdId, 0)"

                Using cmd As New MySqlCommand(insertResidentSql, connection, transaction)
                    AddResidentParameters(cmd, data)
                    cmd.ExecuteNonQuery()
                    residentId = cmd.LastInsertedId
                End Using

                SaveEducation(connection, transaction, CInt(residentId), data)
                SaveCategoriesByIds(connection, transaction, CInt(residentId), data)
                SaveFamilyHeadIfNeeded(connection, transaction, CInt(residentId), data)

                ' === LOG AUDIT TRAIL ===
                GlobalAuditLogger.Log("ResidentAdding_Form", "ADD RESIDENT",
                    LogInForm.CurrentUsername & " Added new resident: " & data.FirstName & " " & data.LastName,
                    connection, transaction)

                transaction.Commit()

                result.IsSuccess = True
                result.Message = "Resident added successfully."
                result.ErrorCode = 0
                result.ResidentId = CInt(residentId)

            Catch ex As Exception
                If transaction IsNot Nothing Then transaction.Rollback()

                result.Message = "Error adding resident: " & ex.Message
                result.ErrorCode = 3
                Debug.WriteLine("AddResident transaction error: " & ex.Message)
            End Try

        Catch ex As Exception
            result.Message = "Error: " & ex.Message
            result.ErrorCode = 3
            Debug.WriteLine("AddResident error: " & ex.Message)
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_resident_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return result
    End Function

    Public Function UpdateResident(data As ResidentData) As ResidentOperationResult
        Dim result As New ResidentOperationResult()
        Dim connection As MySqlConnection = Nothing
        Dim transaction As MySqlTransaction = Nothing

        Try
            Dim validationResult As ResidentOperationResult = ValidateResidentData(data)
            If Not validationResult.IsSuccess Then
                Return validationResult
            End If

            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then
                result.Message = "Unable to connect to the database."
                result.ErrorCode = 3
                Return result
            End If

            Dim lockAcquired As Boolean = ConnectDB_Module.AcquireNamedLock(connection, "brgy_resident_write", 10)
            If Not lockAcquired Then
                result.Message = "Another user is currently saving a resident record. Please try again."
                result.ErrorCode = 3
                Return result
            End If

            transaction = connection.BeginTransaction()

            Try
                Dim dupMsg As String = ""
                If IsDuplicateResident(connection, transaction, data.FirstName, data.LastName, data.MiddleName, data.DateOfBirth, data.ResidentId, dupMsg) Then
                    transaction.Rollback()
                    result.Message = dupMsg
                    result.ErrorCode = 2
                    Return result
                End If

                Dim oldHouseholdId As Integer = -1
                Using oldCmd As New MySqlCommand("SELECT IFNULL(HouseholdId, -1) FROM residents WHERE ResidentId = @Id LIMIT 1", connection, transaction)
                    oldCmd.Parameters.AddWithValue("@Id", data.ResidentId)
                    Dim obj = oldCmd.ExecuteScalar()
                    If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then oldHouseholdId = CInt(obj)
                End Using

                If data.HouseholdId = -999 OrElse (data.HouseholdId <= 0 AndAlso Not String.IsNullOrWhiteSpace(data.NewHouseholdText)) Then
                    data.HouseholdId = CreateQuickHousehold(data.NewHouseholdText, connection, transaction)
                    If data.HouseholdId <= 0 Then
                        transaction.Rollback()
                        result.Message = "Unable to create the new household. Please provide at least the street name."
                        result.ErrorCode = 1
                        Return result
                    End If
                End If

                Dim normalizedStatus As String = NormalizeStatus(data.ResidentStatus)
                If String.Equals(normalizedStatus, "Deceased", StringComparison.OrdinalIgnoreCase) Then
                    data.SelectedCategoryIds = New List(Of Integer)()
                End If

                Dim updateResidentSql As String =
                    "UPDATE residents SET " &
                    "FirstName = @FirstName, " &
                    "LastName = @LastName, " &
                    "MiddleName = @MiddleName, " &
                    "Suffix = @Suffix, " &
                    "DateOfBirth = @DateOfBirth, " &
                    "ResidencyStartDate = @ResidencyStartDate, " &
                    "PlaceOfBirth = @PlaceOfBirth, " &
                    "Sex = @Sex, " &
                    "CivilStatus = @CivilStatus, " &
                    "Religion = @Religion, " &
                    "Citizenship = @Citizenship, " &
                    "Occupation = @Occupation, " &
                    "ContactNumber = @ContactNumber, " &
                    "EmailAddress = @EmailAddress, " &
                    "Voter = @Voter, " &
                    "ResidentStatus = @ResidentStatus, " &
                    "HouseholdId = @HouseholdId " &
                    "WHERE ResidentId = @ResidentId"

                Using cmd As New MySqlCommand(updateResidentSql, connection, transaction)
                    AddResidentParameters(cmd, data)
                    cmd.Parameters.AddWithValue("@ResidentId", data.ResidentId)
                    cmd.ExecuteNonQuery()
                End Using

                SaveEducation(connection, transaction, data.ResidentId, data)

                Using deleteCmd As New MySqlCommand(
                    "DELETE FROM residentcategory WHERE ResidentId = @ResidentId",
                    connection, transaction)

                    deleteCmd.Parameters.AddWithValue("@ResidentId", data.ResidentId)
                    deleteCmd.ExecuteNonQuery()
                End Using

                SaveCategoriesByIds(connection, transaction, data.ResidentId, data)
                Dim makeHead As Boolean = IsHeadCategorySelected(connection, transaction, data.SelectedCategoryIds)
                HandleHouseholdAndFamilyTransition(connection, transaction, data.ResidentId, oldHouseholdId, data.HouseholdId, data.LastName, makeHead, normalizedStatus, "ResidentAdding_Form")

                ' === LOG AUDIT TRAIL ===
                GlobalAuditLogger.Log("ResidentAdding_Form", "UPDATE RESIDENT",
                    LogInForm.CurrentUsername & " updated resident record (ID: " & data.ResidentId & "): " & data.FirstName & " " & data.LastName,
                    connection, transaction)

                transaction.Commit()


                result.IsSuccess = True
                result.Message = "Resident updated successfully."
                result.ErrorCode = 0
                result.ResidentId = data.ResidentId

            Catch ex As Exception
                If transaction IsNot Nothing Then transaction.Rollback()

                result.Message = "Error updating resident: " & ex.Message
                result.ErrorCode = 3
                Debug.WriteLine("UpdateResident transaction error: " & ex.Message)
            End Try

        Catch ex As Exception
            result.Message = "Error: " & ex.Message
            result.ErrorCode = 3
            Debug.WriteLine("UpdateResident error: " & ex.Message)
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_resident_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return result
    End Function

    Private Sub AddResidentParameters(cmd As MySqlCommand, data As ResidentData)
        cmd.Parameters.AddWithValue("@FirstName", data.FirstName.Trim())
        cmd.Parameters.AddWithValue("@LastName", data.LastName.Trim())
        cmd.Parameters.AddWithValue("@MiddleName", NullIfBlank(data.MiddleName))
        cmd.Parameters.AddWithValue("@Suffix", NullIfBlank(data.Suffix))
        cmd.Parameters.AddWithValue("@DateOfBirth", data.DateOfBirth)
        cmd.Parameters.AddWithValue("@ResidencyStartDate", If(data.ResidencyStartDate.HasValue, CObj(data.ResidencyStartDate.Value.Date), DBNull.Value))
        cmd.Parameters.AddWithValue("@PlaceOfBirth", NullIfBlank(data.PlaceOfBirth))
        cmd.Parameters.AddWithValue("@Sex", data.Sex.Trim())
        cmd.Parameters.AddWithValue("@CivilStatus", NullIfBlank(data.CivilStatus))
        cmd.Parameters.AddWithValue("@Religion", NullIfBlank(data.Religion))
        cmd.Parameters.AddWithValue("@Citizenship", NullIfBlank(data.Citizenship))
        cmd.Parameters.AddWithValue("@Occupation", NullIfBlank(data.Occupation))
        cmd.Parameters.AddWithValue("@ContactNumber", NullIfBlank(data.ContactNumber))
        cmd.Parameters.AddWithValue("@EmailAddress", NullIfBlank(data.EmailAddress))
        cmd.Parameters.AddWithValue("@Voter", data.Voter)
        cmd.Parameters.AddWithValue("@ResidentStatus", NormalizeStatus(data.ResidentStatus))
        cmd.Parameters.AddWithValue("@HouseholdId", data.HouseholdId)
    End Sub

    Private Sub SaveEducation(connection As MySqlConnection,
                              transaction As MySqlTransaction,
                              residentId As Integer,
                              data As ResidentData)

        Dim hasEdu As Boolean = (Not String.IsNullOrWhiteSpace(data.EducationLevel)) OrElse (Not String.IsNullOrWhiteSpace(data.EducationalStatus))
        Dim levelVal As String = If(String.IsNullOrWhiteSpace(data.EducationLevel), "N/A", data.EducationLevel.Trim())
        Dim statusVal As String = If(String.IsNullOrWhiteSpace(data.EducationalStatus), "N/A", data.EducationalStatus.Trim())

        Dim educationExists As Integer
        Using checkCmd As New MySqlCommand(
            "SELECT COUNT(*) FROM education WHERE ResidentID = @ResidentID",
            connection, transaction)

            checkCmd.Parameters.AddWithValue("@ResidentID", residentId)
            educationExists = CInt(checkCmd.ExecuteScalar())
        End Using

        If Not hasEdu Then
            If educationExists > 0 Then
                Using delCmd As New MySqlCommand("DELETE FROM education WHERE ResidentID = @ResidentID", connection, transaction)
                    delCmd.Parameters.AddWithValue("@ResidentID", residentId)
                    delCmd.ExecuteNonQuery()
                End Using
            End If
            Return
        End If

        If educationExists > 0 Then
            Using cmd As New MySqlCommand(
                "UPDATE education " &
                "SET EducationLevel = @EducationLevel, EducationStatus = @EducationStatus " &
                "WHERE ResidentID = @ResidentID",
                connection, transaction)

                cmd.Parameters.AddWithValue("@EducationLevel", levelVal)
                cmd.Parameters.AddWithValue("@EducationStatus", statusVal)
                cmd.Parameters.AddWithValue("@ResidentID", residentId)
                cmd.ExecuteNonQuery()
            End Using
        Else
            Using cmd As New MySqlCommand(
                "INSERT INTO education (ResidentID, EducationLevel, EducationStatus) " &
                "VALUES (@ResidentID, @EducationLevel, @EducationStatus)",
                connection, transaction)

                cmd.Parameters.AddWithValue("@ResidentID", residentId)
                cmd.Parameters.AddWithValue("@EducationLevel", levelVal)
                cmd.Parameters.AddWithValue("@EducationStatus", statusVal)
                cmd.ExecuteNonQuery()
            End Using
        End If
    End Sub

    Private Sub SaveCategoriesByIds(connection As MySqlConnection,
                                    transaction As MySqlTransaction,
                                    residentId As Integer,
                                    data As ResidentData)

        If data.SelectedCategoryIds Is Nothing OrElse data.SelectedCategoryIds.Count = 0 Then
            Return
        End If

        Dim insertSql As String =
            "INSERT INTO residentcategory (ResidentId, CategoryId, AdditionalInfo) " &
            "VALUES (@ResidentId, @CategoryId, @AdditionalInfo)"

        For Each categoryId As Integer In data.SelectedCategoryIds
            Using cmd As New MySqlCommand(insertSql, connection, transaction)
                cmd.Parameters.AddWithValue("@ResidentId", residentId)
                cmd.Parameters.AddWithValue("@CategoryId", categoryId)
                cmd.Parameters.AddWithValue("@AdditionalInfo", NullIfBlank(data.AdditionalInfo))
                cmd.ExecuteNonQuery()
            End Using
        Next
    End Sub

    Private Sub SaveFamilyHeadIfNeeded(connection As MySqlConnection,
                                       transaction As MySqlTransaction,
                                       residentId As Integer,
                                       data As ResidentData)

        Dim isHead As Boolean = IsHeadCategorySelected(connection, transaction, data.SelectedCategoryIds)

        If Not isHead Then
            Using deleteCmd As New MySqlCommand(
                "DELETE FROM familyhead WHERE ResidentId = @ResidentId",
                connection, transaction)

                deleteCmd.Parameters.AddWithValue("@ResidentId", residentId)
                deleteCmd.ExecuteNonQuery()
            End Using

            Return
        End If

        Dim existingCount As Integer

        Using checkCmd As New MySqlCommand(
            "SELECT COUNT(*) FROM familyhead WHERE ResidentId = @ResidentId",
            connection, transaction)

            checkCmd.Parameters.AddWithValue("@ResidentId", residentId)
            existingCount = CInt(checkCmd.ExecuteScalar())
        End Using

        If existingCount > 0 Then
            Using updateCmd As New MySqlCommand(
                "UPDATE familyhead SET FamilyName = @FamilyName WHERE ResidentId = @ResidentId",
                connection, transaction)

                updateCmd.Parameters.AddWithValue("@FamilyName", data.LastName.Trim())
                updateCmd.Parameters.AddWithValue("@ResidentId", residentId)
                updateCmd.ExecuteNonQuery()
            End Using
        Else
            Using insertCmd As New MySqlCommand(
                "INSERT INTO familyhead (ResidentId, FamilyName) VALUES (@ResidentId, @FamilyName)",
                connection, transaction)

                insertCmd.Parameters.AddWithValue("@ResidentId", residentId)
                insertCmd.Parameters.AddWithValue("@FamilyName", data.LastName.Trim())
                insertCmd.ExecuteNonQuery()
            End Using

            Using delMemCmd As New MySqlCommand(
                "DELETE FROM familymembers WHERE ResidentId = @ResidentId",
                connection, transaction)
                delMemCmd.Parameters.AddWithValue("@ResidentId", residentId)
                delMemCmd.ExecuteNonQuery()
            End Using
        End If
    End Sub

    Private Function IsHeadCategorySelected(connection As MySqlConnection,
                                            transaction As MySqlTransaction,
                                            selectedCategoryIds As List(Of Integer)) As Boolean

        If selectedCategoryIds Is Nothing OrElse selectedCategoryIds.Count = 0 Then
            Return False
        End If

        Dim query As String =
            "SELECT COUNT(*) " &
            "FROM categories " &
            "WHERE CategoryId = @CategoryId " &
            "AND LOWER(Category) IN ('head', 'family head', 'family heads')"

        For Each categoryId As Integer In selectedCategoryIds
            Using cmd As New MySqlCommand(query, connection, transaction)
                cmd.Parameters.AddWithValue("@CategoryId", categoryId)

                If CInt(cmd.ExecuteScalar()) > 0 Then
                    Return True
                End If
            End Using
        Next

        Return False
    End Function

    Public Shared Function NormalizeStatus(status As String) As String
        If String.IsNullOrWhiteSpace(status) Then Return "Active"
        Dim s As String = status.Trim()
        If s.Equals("Inactive", StringComparison.OrdinalIgnoreCase) Then Return "Inactive"
        If s.Equals("Deceased", StringComparison.OrdinalIgnoreCase) Then Return "Deceased"
        Return "Active"
    End Function

    Public Shared Function IsDuplicateResident(connection As MySqlConnection,
                                                transaction As MySqlTransaction,
                                                firstName As String,
                                                lastName As String,
                                                middleName As String,
                                                dob As Date,
                                                Optional excludeResidentId As Integer = -1,
                                                Optional ByRef warningMessage As String = "") As Boolean
        warningMessage = ""
        Dim cleanFirst As String = If(firstName, "").Trim()
        Dim cleanLast As String = If(lastName, "").Trim()
        Dim cleanMiddle As String = If(middleName, "").Trim()

        Dim sql As String =
            "SELECT ResidentId, LastName, FirstName, IFNULL(MiddleName, '') AS MiddleName, " &
            "DateOfBirth, IFNULL(ResidentStatus, 'Active') AS ResidentStatus, IFNULL(Is_Archived, 0) AS Is_Archived " &
            "FROM residents " &
            "WHERE LOWER(TRIM(FirstName)) = LOWER(TRIM(@FN)) " &
            "AND LOWER(TRIM(LastName)) = LOWER(TRIM(@LN)) " &
            "AND DATE(DateOfBirth) = DATE(@DOB) " &
            "AND ResidentId <> @ExcludeId"

        Using cmd As New MySqlCommand(sql, connection, transaction)
            cmd.Parameters.AddWithValue("@FN", cleanFirst)
            cmd.Parameters.AddWithValue("@LN", cleanLast)
            cmd.Parameters.AddWithValue("@DOB", dob.Date)
            cmd.Parameters.AddWithValue("@ExcludeId", excludeResidentId)

            Using rdr = cmd.ExecuteReader()
                While rdr.Read()
                    Dim exMiddle As String = rdr("MiddleName").ToString().Trim()
                    Dim exStatus As String = rdr("ResidentStatus").ToString().Trim()
                    Dim isArch As Boolean = (Convert.ToInt32(rdr("Is_Archived")) = 1)
                    Dim exFull As String = $"{rdr("LastName")}, {rdr("FirstName")}" & If(String.IsNullOrWhiteSpace(exMiddle), "", " " & exMiddle)
                    Dim stateText As String = If(isArch, "Archived", exStatus)

                    Dim exactMiddle As Boolean = String.Equals(exMiddle, cleanMiddle, StringComparison.OrdinalIgnoreCase)
                    Dim eitherMissingMiddle As Boolean = String.IsNullOrWhiteSpace(exMiddle) OrElse String.IsNullOrWhiteSpace(cleanMiddle)

                    If exactMiddle OrElse eitherMissingMiddle Then
                        warningMessage = $"Duplicate resident warning: '{exFull}' (Born {dob:MMM dd, yyyy}, Status: {stateText}) already exists with the same Name and Date of Birth."
                        Return True
                    Else
                        warningMessage = $"Possible duplicate resident warning: '{exFull}' (Born {dob:MMM dd, yyyy}, Status: {stateText}) already exists with the same First Name, Last Name, and Date of Birth."
                        Return True
                    End If
                End While
            End Using
        End Using
        Return False
    End Function

    Public Shared Function CreateQuickHousehold(addressInput As String,
                                                connection As MySqlConnection,
                                                transaction As MySqlTransaction) As Integer
        If String.IsNullOrWhiteSpace(addressInput) Then Return -1
        Dim parts As String() = addressInput.Split(","c)
        Dim street As String = parts(0).Trim()
        If String.IsNullOrWhiteSpace(street) Then Return -1

        Dim houseNo As String = ""
        Dim blkNo As String = ""
        Dim lotNo As String = ""
        Dim phaseNo As String = ""
        Dim areaNo As String = ""

        For i As Integer = 1 To parts.Length - 1
            Dim tok As String = parts(i).Trim()
            If tok = "" Then Continue For
            Dim lowerTok As String = tok.ToLowerInvariant()
            If lowerTok.StartsWith("house ") OrElse lowerTok.StartsWith("h#") Then
                houseNo = tok.Substring(tok.IndexOf(" "c) + 1).Trim()
            ElseIf lowerTok.StartsWith("blk ") OrElse lowerTok.StartsWith("block ") Then
                blkNo = tok.Substring(tok.IndexOf(" "c) + 1).Trim()
            ElseIf lowerTok.StartsWith("lot ") Then
                lotNo = tok.Substring(tok.IndexOf(" "c) + 1).Trim()
            ElseIf lowerTok.StartsWith("phase ") Then
                phaseNo = tok.Substring(tok.IndexOf(" "c) + 1).Trim()
            ElseIf lowerTok.StartsWith("area ") Then
                areaNo = tok.Substring(tok.IndexOf(" "c) + 1).Trim()
            ElseIf houseNo = "" Then
                houseNo = tok
            ElseIf blkNo = "" Then
                blkNo = tok
            ElseIf lotNo = "" Then
                lotNo = tok
            End If
        Next

        Dim canonicalStreet As String = StreetNameLogic.EnsureStreetNameExists(street, connection, transaction)
        Dim addrSql As String =
            "INSERT INTO address (HouseNumber, BlockNumber, LotNumber, PhaseNumber, AreaNumber, StreetName) " &
            "VALUES (@H, @B, @L, @P, @A, @S)"
        Dim addressId As Long
        Using addrCmd As New MySqlCommand(addrSql, connection, transaction)
            addrCmd.Parameters.AddWithValue("@H", If(houseNo = "", CObj(DBNull.Value), houseNo))
            addrCmd.Parameters.AddWithValue("@B", If(blkNo = "", CObj(DBNull.Value), blkNo))
            addrCmd.Parameters.AddWithValue("@L", If(lotNo = "", CObj(DBNull.Value), lotNo))
            addrCmd.Parameters.AddWithValue("@P", If(phaseNo = "", CObj(DBNull.Value), phaseNo))
            addrCmd.Parameters.AddWithValue("@A", If(areaNo = "", CObj(DBNull.Value), areaNo))
            addrCmd.Parameters.AddWithValue("@S", canonicalStreet)
            addrCmd.ExecuteNonQuery()
            addressId = addrCmd.LastInsertedId
        End Using

        Using hhCmd As New MySqlCommand("INSERT INTO household (AddressID, Is_Archived) VALUES (@AId, 0)", connection, transaction)
            hhCmd.Parameters.AddWithValue("@AId", addressId)
            hhCmd.ExecuteNonQuery()
            Return CInt(hhCmd.LastInsertedId)
        End Using
    End Function

    Public Shared Function IsHeadCategorySelectedShared(connection As MySqlConnection,
                                                        transaction As MySqlTransaction,
                                                        selectedCategoryIds As List(Of Integer)) As Boolean
        If selectedCategoryIds Is Nothing OrElse selectedCategoryIds.Count = 0 Then Return False
        Dim query As String =
            "SELECT COUNT(*) FROM categories WHERE CategoryId = @CategoryId " &
            "AND LOWER(Category) IN ('head', 'family head', 'family heads')"
        For Each categoryId As Integer In selectedCategoryIds
            Using cmd As New MySqlCommand(query, connection, transaction)
                cmd.Parameters.AddWithValue("@CategoryId", categoryId)
                If CInt(cmd.ExecuteScalar()) > 0 Then Return True
            End Using
        Next
        Return False
    End Function

    Public Shared Sub HandleHouseholdAndFamilyTransition(connection As MySqlConnection,
                                                         transaction As MySqlTransaction,
                                                         residentId As Integer,
                                                         oldHouseholdId As Integer,
                                                         newHouseholdId As Integer,
                                                         lastName As String,
                                                         isHeadSelected As Boolean,
                                                         residentStatus As String,
                                                         sourceForm As String)
        Dim isDeceased As Boolean = String.Equals(residentStatus, "Deceased", StringComparison.OrdinalIgnoreCase)

        Dim existingHeadFamId As Integer = -1
        Using fhCmd As New MySqlCommand("SELECT FamilyId FROM familyhead WHERE ResidentId = @R LIMIT 1", connection, transaction)
            fhCmd.Parameters.AddWithValue("@R", residentId)
            Dim obj = fhCmd.ExecuteScalar()
            If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then existingHeadFamId = CInt(obj)
        End Using

        Dim oldMemFamId As Integer = -1
        Dim oldMemRel As String = ""
        Using fmCmd As New MySqlCommand("SELECT FamilyId, RelationshipType FROM familymembers WHERE ResidentId = @R LIMIT 1", connection, transaction)
            fmCmd.Parameters.AddWithValue("@R", residentId)
            Using rdr = fmCmd.ExecuteReader()
                If rdr.Read() Then
                    oldMemFamId = CInt(rdr("FamilyId"))
                    oldMemRel = If(IsDBNull(rdr("RelationshipType")), "Member", rdr("RelationshipType").ToString())
                End If
            End Using
        End Using

        Dim householdChanged As Boolean = (oldHouseholdId > 0 AndAlso newHouseholdId > 0 AndAlso oldHouseholdId <> newHouseholdId)

        ' Keep a Deceased head in familyhead until succession is triggered so the family record isn't orphaned.
        If existingHeadFamId > 0 AndAlso isDeceased Then
            Return
        End If

        ' Lookup family head in the destination household (excluding this resident)
        Dim destHeadFamId As Integer = -1
        If newHouseholdId > 0 Then
            Dim destSql As String =
                "SELECT fh.FamilyId FROM familyhead fh " &
                "INNER JOIN residents r ON fh.ResidentId = r.ResidentId " &
                "WHERE r.HouseholdId = @HH AND fh.ResidentId <> @R AND IFNULL(r.Is_Archived, 0) = 0 " &
                "ORDER BY CASE WHEN IFNULL(r.ResidentStatus, 'Active') = 'Active' THEN 0 ELSE 1 END, fh.FamilyId ASC LIMIT 1"
            Using dCmd As New MySqlCommand(destSql, connection, transaction)
                dCmd.Parameters.AddWithValue("@HH", newHouseholdId)
                dCmd.Parameters.AddWithValue("@R", residentId)
                Dim obj = dCmd.ExecuteScalar()
                If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then destHeadFamId = CInt(obj)
            End Using
        End If

        ' Case 1: Promoted to Head OR moving to an empty household without a Head
        If isHeadSelected OrElse (householdChanged AndAlso existingHeadFamId <= 0 AndAlso destHeadFamId <= 0) Then
            If oldMemFamId > 0 Then
                Using origCmd As New MySqlCommand(
                    "UPDATE residents SET OriginFamilyId = @OFam, OriginRelationship = @ORel WHERE ResidentId = @R",
                    connection, transaction)
                    origCmd.Parameters.AddWithValue("@OFam", oldMemFamId)
                    origCmd.Parameters.AddWithValue("@ORel", If(oldMemRel = "", "Member", oldMemRel))
                    origCmd.Parameters.AddWithValue("@R", residentId)
                    origCmd.ExecuteNonQuery()
                End Using
                Using delCmd As New MySqlCommand("DELETE FROM familymembers WHERE ResidentId = @R", connection, transaction)
                    delCmd.Parameters.AddWithValue("@R", residentId)
                    delCmd.ExecuteNonQuery()
                End Using
            End If

            If existingHeadFamId > 0 Then
                Using upCmd As New MySqlCommand("UPDATE familyhead SET FamilyName = @FN WHERE FamilyId = @FID", connection, transaction)
                    upCmd.Parameters.AddWithValue("@FN", If(lastName, "").Trim())
                    upCmd.Parameters.AddWithValue("@FID", existingHeadFamId)
                    upCmd.ExecuteNonQuery()
                End Using
            Else
                Using insCmd As New MySqlCommand("INSERT INTO familyhead (ResidentId, FamilyName) VALUES (@R, @FN)", connection, transaction)
                    insCmd.Parameters.AddWithValue("@R", residentId)
                    insCmd.Parameters.AddWithValue("@FN", If(lastName, "").Trim())
                    insCmd.ExecuteNonQuery()
                End Using
            End If

            If householdChanged OrElse oldMemFamId > 0 Then
                GlobalAuditLogger.Log(sourceForm, "FAMILY TRANSITION",
                    LogInForm.CurrentUsername & " transitioned Resident ID " & residentId & " to Head in Household ID " & newHouseholdId,
                    connection, transaction)
            End If
            Return
        End If

        ' Case 2: Resident moved household as a Member (and destination already has a Head)
        If householdChanged Then
            If oldMemFamId > 0 AndAlso oldMemFamId <> destHeadFamId Then
                Using origCmd As New MySqlCommand(
                    "UPDATE residents SET OriginFamilyId = @OFam, OriginRelationship = @ORel WHERE ResidentId = @R",
                    connection, transaction)
                    origCmd.Parameters.AddWithValue("@OFam", oldMemFamId)
                    origCmd.Parameters.AddWithValue("@ORel", If(oldMemRel = "", "Member", oldMemRel))
                    origCmd.Parameters.AddWithValue("@R", residentId)
                    origCmd.ExecuteNonQuery()
                End Using
                Using delCmd As New MySqlCommand("DELETE FROM familymembers WHERE ResidentId = @R AND FamilyId = @OldFam", connection, transaction)
                    delCmd.Parameters.AddWithValue("@R", residentId)
                    delCmd.Parameters.AddWithValue("@OldFam", oldMemFamId)
                    delCmd.ExecuteNonQuery()
                End Using
            End If

            ' If the former Head stepped down (Head unchecked) and moved into another family, check member count
            If existingHeadFamId > 0 AndAlso destHeadFamId > 0 Then
                Dim remaining As Integer
                Using cntCmd As New MySqlCommand("SELECT COUNT(*) FROM familymembers WHERE FamilyId = @FID", connection, transaction)
                    cntCmd.Parameters.AddWithValue("@FID", existingHeadFamId)
                    remaining = CInt(cntCmd.ExecuteScalar())
                End Using
                If remaining = 0 Then
                    Using delFhCmd As New MySqlCommand("DELETE FROM familyhead WHERE ResidentId = @R", connection, transaction)
                        delFhCmd.Parameters.AddWithValue("@R", residentId)
                        delFhCmd.ExecuteNonQuery()
                    End Using
                End If
            End If

            If destHeadFamId > 0 Then
                Using chkCmd As New MySqlCommand("SELECT COUNT(*) FROM familymembers WHERE FamilyId = @FID AND ResidentId = @R", connection, transaction)
                    chkCmd.Parameters.AddWithValue("@FID", destHeadFamId)
                    chkCmd.Parameters.AddWithValue("@R", residentId)
                    If CInt(chkCmd.ExecuteScalar()) = 0 Then
                        Using insMem As New MySqlCommand("INSERT INTO familymembers (FamilyId, ResidentId, RelationshipType) VALUES (@FID, @R, 'Member')", connection, transaction)
                            insMem.Parameters.AddWithValue("@FID", destHeadFamId)
                            insMem.Parameters.AddWithValue("@R", residentId)
                            insMem.ExecuteNonQuery()
                        End Using
                    End If
                End Using
            End If

            GlobalAuditLogger.Log(sourceForm, "HOUSEHOLD TRANSFER",
                LogInForm.CurrentUsername & " transferred Resident ID " & residentId & " from Household " & oldHouseholdId & " to Household " & newHouseholdId,
                connection, transaction)
        Else
            ' Same household: if user unchecked Head and wasn't deceased, remove familyhead only if no dependents remain
            If existingHeadFamId > 0 AndAlso Not isHeadSelected Then
                Using delCmd As New MySqlCommand("DELETE FROM familyhead WHERE ResidentId = @R", connection, transaction)
                    delCmd.Parameters.AddWithValue("@R", residentId)
                    delCmd.ExecuteNonQuery()
                End Using
            End If
        End If
    End Sub

    Private Function HasColumn(reader As IDataRecord, columnName As String) As Boolean
        For i As Integer = 0 To reader.FieldCount - 1
            If reader.GetName(i).Equals(columnName, StringComparison.OrdinalIgnoreCase) Then Return True
        Next
        Return False
    End Function

    Private Function NullIfBlank(value As String) As Object
        If String.IsNullOrWhiteSpace(value) Then
            Return DBNull.Value
        End If

        Return value.Trim()
    End Function

    Private Function DBNullToString(value As Object) As String
        If value Is Nothing OrElse IsDBNull(value) Then
            Return ""
        End If

        Return value.ToString()
    End Function

End Class