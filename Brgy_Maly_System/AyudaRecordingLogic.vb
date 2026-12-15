Imports MySql.Data.MySqlClient
Imports System.Data

''' <summary>
''' Business logic for AyudaRecording_Form.
''' Handles loading categories, loading ayudas by category,
''' loading eligible residents from ayudarecordings, and recording claims.
''' </summary>
Public Class AyudaRecordingLogic

    Public Class RecordingResult
        Public Property IsSuccess As Boolean
        Public Property Message As String
        Public Property ErrorCode As Integer
        Public Property RecordId As Integer

        Public Sub New()
            IsSuccess = False
            Message = ""
            ErrorCode = 0
            RecordId = -1
        End Sub
    End Class

    Public Class ResidentRecordingData
        Public Property ResidentAidId As Integer
        Public Property ResidentId As Integer
        Public Property AidId As Integer
        Public Property AidDate As Date
        Public Property Quantity As Integer
        Public Property Description As String
    End Class

    ''' <summary>
    ''' Loads all resident categories for cbResidentType.
    ''' </summary>
    Public Function GetAllCategories() As DataTable
        Dim dataTable As New DataTable()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable

            Dim query As String = "SELECT CategoryId, Category FROM categories ORDER BY Category"

            Using cmd As New MySqlCommand(query, connection)
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dataTable)
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("GetAllCategories Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return dataTable
    End Function

    ''' <summary>
    ''' Gets the category name using CategoryId.
    ''' </summary>
    Public Function GetCategoryNameById(categoryId As Integer) As String
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return ""

            Dim query As String = "SELECT Category FROM categories WHERE CategoryId = @CategoryId"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@CategoryId", categoryId)

                Dim result = cmd.ExecuteScalar()
                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    Return result.ToString()
                End If
            End Using

        Catch ex As Exception
            Debug.WriteLine("GetCategoryNameById Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return ""
    End Function

    ''' <summary>
    ''' Loads active ayuda programs for the selected category.
    ''' Checks if the Ayuda's Category matches OR if any enlisted resident belongs to the category.
    ''' </summary>
    Public Function GetAyudaProgramsByCategory(categoryId As Integer) As DataTable
        Dim dataTable As New DataTable()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable

            Dim query As String =
                "SELECT ba.AidId, ba.program_title, ba.source_agency, ba.assistance_type, " &
                "ba.provision_details, ba.start_date, ba.end_date, ba.max_slots, ba.CategoryId, " &
                "GREATEST(0, ba.max_slots - IFNULL(c.claimed_cnt, 0)) AS remaining_slots, " &
                "CONCAT(ba.program_title, ' (Remaining: ', GREATEST(0, ba.max_slots - IFNULL(c.claimed_cnt, 0)), ' / ', ba.max_slots, ')') AS DisplayText " &
                "FROM barangayaid ba " &
                "LEFT JOIN (SELECT AidId, COUNT(*) AS claimed_cnt FROM ayudarecordings WHERE LOWER(Status) IN ('claimed', 'received') GROUP BY AidId) c ON ba.AidId = c.AidId " &
                "WHERE (ba.CategoryId = @CategoryId OR ba.CategoryId IS NULL) " &
                "AND ba.is_active = 1 " &
                "AND ba.end_date >= CURDATE() " &
                "HAVING remaining_slots > 0 " &
                "ORDER BY ba.start_date DESC"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@CategoryId", categoryId)

                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dataTable)
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("GetAyudaProgramsByCategory Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return dataTable
    End Function

    ''' <summary>
    ''' Triggered when selecting an Ayuda in cbAyuda.
    ''' Queries the ayudarecordings table for the selected AidId to load only
    ''' the eligible residents who were enlisted and have not yet claimed.
    ''' </summary>
    Public Function GetResidentsByCategory(categoryId As Integer, aidId As Integer) As DataTable
        Dim dataTable As New DataTable()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable

            ' 1. Primary Query: Load eligible residents exclusively from ayudarecordings table
            Dim query As String =
                "SELECT DISTINCT " &
                "r.ResidentId, " &
                StreetNameLogic.SQL_RESIDENT_LN_FN_MN & " AS FullName, " &
                "IFNULL(r.ContactNumber, 'N/A') AS ContactNumber, " &
                "IFNULL(c.Category, 'N/A') AS Category " &
                "FROM ayudarecordings ar " &
                "INNER JOIN residents r ON ar.ResidentID = r.ResidentId " &
                "LEFT JOIN residentcategory rc ON r.ResidentId = rc.ResidentId " &
                "LEFT JOIN categories c ON rc.CategoryId = c.CategoryId " &
                "WHERE ar.AidId = @AidId " &
                "AND ar.Status = 'Enlisted' " & ' Strictly only eligible/enlisted residents
                "AND (rc.CategoryId = @CategoryId OR @CategoryId <= 0) " & ' Ensure it matches the selected resident type
                "AND IFNULL(r.Is_Archived, 0) = 0 " &
                "AND IFNULL(r.ResidentStatus, 'Active') = 'Active' " &
                "ORDER BY r.LastName, r.FirstName, r.MiddleName"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@AidId", aidId)
                cmd.Parameters.AddWithValue("@CategoryId", categoryId)

                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dataTable)
                End Using
            End Using

            ' The fallback query for legacy ayudas was removed as per user request to only
            ' load residents specifically enlisted for this Ayuda in the ayudarecordings table.

        Catch ex As Exception
            Debug.WriteLine("GetResidentsByCategory Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return dataTable
    End Function

    ''' <summary>
    ''' Gets provision details from the selected ayuda.
    ''' </summary>
    Public Function GetAyudaProvisionDetails(aidId As Integer) As String
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return ""

            Dim query As String = "SELECT provision_details FROM barangayaid WHERE AidId = @AidId"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@AidId", aidId)

                Dim result = cmd.ExecuteScalar()
                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    Return result.ToString()
                End If
            End Using

        Catch ex As Exception
            Debug.WriteLine("GetAyudaProvisionDetails Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return ""
    End Function

    ''' <summary>
    ''' Extracts a numeric quantity from provision details.
    ''' </summary>
    Public Function ExtractQuantityFromProvisionDetails(provisionDetails As String) As Integer
        Try
            If String.IsNullOrWhiteSpace(provisionDetails) Then Return 1

            Dim numberString As String = ""

            For Each c As Char In provisionDetails
                If Char.IsDigit(c) Then
                    numberString &= c
                ElseIf c = ","c AndAlso numberString.Length > 0 Then
                    Continue For
                ElseIf numberString.Length > 0 Then
                    Exit For
                End If
            Next

            Dim quantity As Integer
            If Integer.TryParse(numberString, quantity) AndAlso quantity > 0 Then
                Return quantity
            End If

            Return 1

        Catch ex As Exception
            Debug.WriteLine("ExtractQuantityFromProvisionDetails Error: " & ex.Message)
            Return 1
        End Try
    End Function

    ''' <summary>
    ''' Checks if resident already claimed the selected ayuda in residentaid.
    ''' </summary>
    Public Function HasResidentClaimedAyuda(residentId As Integer, aidId As Integer) As Boolean
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return False

            Dim query As String = "SELECT COUNT(*) FROM residentaid WHERE ResidentId = @ResidentId AND AidId = @AidId"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@ResidentId", residentId)
                cmd.Parameters.AddWithValue("@AidId", aidId)

                Return CInt(cmd.ExecuteScalar()) > 0
            End Using

        Catch ex As Exception
            Debug.WriteLine("HasResidentClaimedAyuda Error: " & ex.Message)
            Return False
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
    End Function

    ''' <summary>
    ''' Records a resident's ayuda claim.
    ''' Inserts into residentaid (with ProcessedBy), updates ayudarecordings status to 'Claimed',
    ''' and decrements remaining slots.
    ''' </summary>
    Public Function RecordResidentAidClaim(data As ResidentRecordingData) As RecordingResult
        Dim result As New RecordingResult()
        Dim connection As MySqlConnection = Nothing
        Dim transaction As MySqlTransaction = Nothing
        Dim lockName As String = "brgy_ayuda_claim_" & data.AidId
        Dim lockAcquired As Boolean = False

        Try
            If data.ResidentId <= 0 Then
                result.Message = "Invalid resident selected."
                result.ErrorCode = 1
                Return result
            End If

            If data.AidId <= 0 Then
                result.Message = "Invalid ayuda selected."
                result.ErrorCode = 1
                Return result
            End If

            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then
                result.Message = "Unable to connect to database."
                result.ErrorCode = 3
                Return result
            End If

            lockAcquired = ConnectDB_Module.AcquireNamedLock(connection, lockName, 10)
            If Not lockAcquired Then
                result.Message = "Server is busy processing another claim for this ayuda. Please try again."
                result.ErrorCode = 3
                Return result
            End If

            transaction = connection.BeginTransaction()

            ' Lock the barangayaid row and verify remaining slots without mutating max_slots
            Dim totalSlots As Integer = 0
            Dim isAidActive As Boolean = False
            Dim aidEndDate As Date = Date.MinValue
            Using aidCmd As New MySqlCommand(
                    "SELECT max_slots, is_active, end_date FROM barangayaid WHERE AidId = @AidId FOR UPDATE",
                    connection, transaction)
                aidCmd.Parameters.AddWithValue("@AidId", data.AidId)
                Using rdr = aidCmd.ExecuteReader()
                    If rdr.Read() Then
                        totalSlots = If(IsDBNull(rdr("max_slots")), 0, Convert.ToInt32(rdr("max_slots")))
                        isAidActive = (Not IsDBNull(rdr("is_active")) AndAlso Convert.ToBoolean(rdr("is_active")))
                        aidEndDate = If(IsDBNull(rdr("end_date")), Date.MinValue, Convert.ToDateTime(rdr("end_date")).Date)
                    End If
                End Using
            End Using

            Dim claimedCount As Integer = 0
            Using cntCmd As New MySqlCommand(
                    "SELECT COUNT(*) FROM ayudarecordings WHERE AidId = @AidId AND LOWER(Status) IN ('claimed', 'received') FOR UPDATE",
                    connection, transaction)
                cntCmd.Parameters.AddWithValue("@AidId", data.AidId)
                claimedCount = Convert.ToInt32(cntCmd.ExecuteScalar())
            End Using

            If Not isAidActive OrElse aidEndDate < DateTime.Today OrElse totalSlots <= 0 OrElse claimedCount >= totalSlots Then
                transaction.Rollback()
                result.Message = "This ayuda is no longer available. All slots may have already been claimed or the program expired."
                result.ErrorCode = 4
                Return result
            End If

            If HasResidentClaimedAyudaInTransaction(data.ResidentId, data.AidId, connection, transaction) Then
                transaction.Rollback()
                result.Message = "This resident has already claimed this ayuda (possibly recorded on another PC)."
                result.ErrorCode = 2
                Return result
            End If

            ' Lock and transition the resident's Enlisted row to Claimed atomically
            Dim enlistedUpdated As Integer = 0
            Using recCmd As New MySqlCommand(
                    "UPDATE ayudarecordings SET Status = 'Claimed', ProcessedBy = @ProcessedBy, ProcessedDate = NOW() " &
                    "WHERE AidId = @AidId AND ResidentID = @ResidentId AND Status = 'Enlisted'",
                    connection, transaction)
                recCmd.Parameters.AddWithValue("@AidId", data.AidId)
                recCmd.Parameters.AddWithValue("@ResidentId", data.ResidentId)
                recCmd.Parameters.AddWithValue("@ProcessedBy", If(LogInForm.CurrentUserID > 0, CObj(LogInForm.CurrentUserID), DBNull.Value))
                enlistedUpdated = recCmd.ExecuteNonQuery()
            End Using

            If enlistedUpdated = 0 Then
                transaction.Rollback()
                result.Message = "This resident is either not enlisted or was already claimed by another user."
                result.ErrorCode = 5
                Return result
            End If

            ' Insert claim record with ProcessedBy linking to useraccounts
            Dim insertQuery As String =
                "INSERT INTO residentaid (ResidentId, AidId, AidDate, Quantity, Description, ProcessedBy) " &
                "VALUES (@ResidentId, @AidId, @AidDate, @Quantity, @Description, @ProcessedBy)"

            Using insertCmd As New MySqlCommand(insertQuery, connection, transaction)
                insertCmd.Parameters.AddWithValue("@ResidentId", data.ResidentId)
                insertCmd.Parameters.AddWithValue("@AidId", data.AidId)
                insertCmd.Parameters.AddWithValue("@AidDate", DateTime.Now)
                insertCmd.Parameters.AddWithValue("@Quantity", data.Quantity)
                insertCmd.Parameters.AddWithValue("@Description", If(String.IsNullOrWhiteSpace(data.Description), DBNull.Value, data.Description))
                insertCmd.Parameters.AddWithValue("@ProcessedBy", If(LogInForm.CurrentUserID > 0, CObj(LogInForm.CurrentUserID), DBNull.Value))

                insertCmd.ExecuteNonQuery()
                result.RecordId = CInt(insertCmd.LastInsertedId)
            End Using

            ' Auto-deactivate only when ALL total target slots are now claimed
            If claimedCount + 1 >= totalSlots Then
                Using deactCmd As New MySqlCommand("UPDATE barangayaid SET is_active = 0 WHERE AidId = @AidId", connection, transaction)
                    deactCmd.Parameters.AddWithValue("@AidId", data.AidId)
                    deactCmd.ExecuteNonQuery()
                End Using
            End If

            LogAuditTrail(data.ResidentId, data.AidId, connection, transaction)

            transaction.Commit()

            result.IsSuccess = True
            result.Message = "Ayuda claimed successfully. Remaining slots updated."
            result.ErrorCode = 0

        Catch ex As MySqlException
            If transaction IsNot Nothing Then Try : transaction.Rollback() : Catch : End Try
            result.Message = "Database error: " & ex.Message
            result.ErrorCode = 3
            Debug.WriteLine("RecordResidentAidClaim MySQL Error: " & ex.Message)
        Catch ex As Exception
            If transaction IsNot Nothing Then Try : transaction.Rollback() : Catch : End Try
            result.Message = "Error recording ayuda claim: " & ex.Message
            result.ErrorCode = 3
            Debug.WriteLine("RecordResidentAidClaim Error: " & ex.Message)
        Finally
            If lockAcquired Then ConnectDB_Module.ReleaseNamedLock(connection, lockName)
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return result
    End Function

    Private Function HasResidentClaimedAyudaInTransaction(residentId As Integer, aidId As Integer, connection As MySqlConnection, transaction As MySqlTransaction) As Boolean
        Dim query As String = "SELECT COUNT(*) FROM residentaid WHERE ResidentId = @ResidentId AND AidId = @AidId"

        Using cmd As New MySqlCommand(query, connection, transaction)
            cmd.Parameters.AddWithValue("@ResidentId", residentId)
            cmd.Parameters.AddWithValue("@AidId", aidId)

            Return CInt(cmd.ExecuteScalar()) > 0
        End Using
    End Function

    Private Function IsResidentQualifiedForAyuda(residentId As Integer, aidId As Integer, connection As MySqlConnection, transaction As MySqlTransaction) As Boolean
        ' 1. Check if resident is listed in ayudarecordings for this AidId
        Dim query As String =
            "SELECT COUNT(*) FROM ayudarecordings WHERE ResidentID = @ResidentId AND AidId = @AidId"

        Using cmd As New MySqlCommand(query, connection, transaction)
            cmd.Parameters.AddWithValue("@ResidentId", residentId)
            cmd.Parameters.AddWithValue("@AidId", aidId)

            Dim count As Integer = CInt(cmd.ExecuteScalar())
            If count > 0 Then Return True
        End Using

        ' We no longer fall back to checking residentcategory,
        ' a resident must be explicitly enlisted in ayudarecordings.
        Return False
    End Function

    Private Sub LogAuditTrail(residentId As Integer, aidId As Integer, connection As MySqlConnection, transaction As MySqlTransaction)
        Try
            Dim userId As Integer = LogInForm.CurrentUserID
            Dim username As String = LogInForm.CurrentUsername
            Dim residentName As String = GetResidentName(residentId)
            Dim aidName As String = GetAidName(aidId)

            Dim description As String = username & " distributed the ayuda of " & residentName & " (" & aidName & ")"

            Dim auditQuery As String =
                "INSERT INTO audittrail (UserId, Username, Form, Action, Description, Timestamp) " &
                "VALUES (@UserId, @Username, @Form, @Action, @Description, NOW())"

            Using auditCmd As New MySqlCommand(auditQuery, connection, transaction)
                auditCmd.Parameters.AddWithValue("@UserId", userId)
                auditCmd.Parameters.AddWithValue("@Username", username)
                auditCmd.Parameters.AddWithValue("@Form", "AyudaRecording_Form")
                auditCmd.Parameters.AddWithValue("@Action", "Claim Ayuda")
                auditCmd.Parameters.AddWithValue("@Description", description)
                auditCmd.ExecuteNonQuery()
            End Using

        Catch ex As Exception
            Debug.WriteLine("LogAuditTrail Error: " & ex.Message)
        End Try
    End Sub

    Private Function GetResidentName(residentId As Integer) As String
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return "Unknown"

            Dim query As String = "SELECT CONCAT(FirstName, ' ', LastName) FROM residents WHERE ResidentId = @ResidentId"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@ResidentId", residentId)

                Dim result = cmd.ExecuteScalar()
                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    Return result.ToString()
                End If
            End Using

        Catch ex As Exception
            Debug.WriteLine("GetResidentName Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return "Unknown"
    End Function

    Private Function GetAidName(aidId As Integer) As String
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return "Unknown"

            Dim query As String = "SELECT program_title FROM barangayaid WHERE AidId = @AidId"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@AidId", aidId)

                Dim result = cmd.ExecuteScalar()
                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    Return result.ToString()
                End If
            End Using

        Catch ex As Exception
            Debug.WriteLine("GetAidName Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return "Unknown"
    End Function

End Class
