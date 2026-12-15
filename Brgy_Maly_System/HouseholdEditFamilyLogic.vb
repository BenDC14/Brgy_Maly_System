' ================================================================================
' FILE: HouseholdEditFamilyLogic.vb
' LAYER: Business Logic & Parameterized ADO.NET Data Layer
' ================================================================================
Imports System.Data
Imports System.Transactions
Imports MySql.Data.MySqlClient

Public Class HouseholdEditFamilyLogic

    Public Class FamilyInformation
        Public Property FamilyId As Integer
        Public Property HeadResidentId As Integer
        Public Property HouseholdId As Integer
        Public Property HouseholdNumber As String
        Public Property FamilyName As String
        Public Property FamilyHeadFullName As String
        Public Property HeadStatus As String
        Public Property TotalFamilyMembers As Integer
    End Class

    Public Class ExistingFamilyMembershipInfo
        Public Property FamilyId As Integer
        Public Property FamilyName As String = ""
        Public Property Role As String = ""
        Public Property IsHead As Boolean = False
    End Class

    Public Function GetFamilyInformation(familyId As Integer) As FamilyInformation
        Dim info As New FamilyInformation()
        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return info
            Dim query As String =
                "SELECT fh.FamilyId, fh.ResidentId AS HeadResidentId, fh.FamilyName, " &
                "r.HouseholdId, " & StreetNameLogic.SQL_FULL_ADDRESS_EXPR & " AS HouseholdNumber, " &
                StreetNameLogic.SQL_RESIDENT_LN_FN_MN & " AS FamilyHeadFullName, " &
                "IFNULL(r.ResidentStatus, 'Active') AS HeadStatus, " &
                "(1 + IFNULL((SELECT COUNT(*) FROM familymembers fm INNER JOIN residents mr ON fm.ResidentId = mr.ResidentId WHERE fm.FamilyId = fh.FamilyId AND IFNULL(mr.Is_Archived, 0) = 0), 0)) AS TotalFamilyMembers " &
                "FROM familyhead fh " &
                "INNER JOIN residents r ON fh.ResidentId = r.ResidentId " &
                "LEFT JOIN household h ON r.HouseholdId = h.HouseholdID " &
                "LEFT JOIN address a ON h.AddressID = a.AddressID " &
                "WHERE fh.FamilyId = @FamilyId LIMIT 1"
            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@FamilyId", familyId)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        info.FamilyId = CInt(reader("FamilyId"))
                        info.HeadResidentId = CInt(reader("HeadResidentId"))
                        info.FamilyName = If(IsDBNull(reader("FamilyName")), "", reader("FamilyName").ToString())
                        info.HouseholdId = If(IsDBNull(reader("HouseholdId")), -1, CInt(reader("HouseholdId")))
                        info.HouseholdNumber = If(IsDBNull(reader("HouseholdNumber")), "", reader("HouseholdNumber").ToString())
                        info.FamilyHeadFullName = If(IsDBNull(reader("FamilyHeadFullName")), "", reader("FamilyHeadFullName").ToString())
                        info.HeadStatus = If(IsDBNull(reader("HeadStatus")), "Active", reader("HeadStatus").ToString())
                        info.TotalFamilyMembers = If(IsDBNull(reader("TotalFamilyMembers")), 1, CInt(reader("TotalFamilyMembers")))
                    End If
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("GetFamilyInformation Error: " & ex.Message)
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_family_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
        Return info
    End Function

    Public Function GetMovedOutRelativesCount(familyId As Integer) As Integer
        If familyId <= 0 Then Return 0
        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return 0
            Dim sql As String =
                "SELECT COUNT(*) FROM residents r " &
                "WHERE r.OriginFamilyId = @FamilyId AND IFNULL(r.Is_Archived, 0) = 0 " &
                "AND r.ResidentId NOT IN (SELECT ResidentId FROM familyhead WHERE FamilyId = @FamilyId) " &
                "AND r.ResidentId NOT IN (SELECT ResidentId FROM familymembers WHERE FamilyId = @FamilyId)"
            Using cmd As New MySqlCommand(sql, connection)
                cmd.Parameters.AddWithValue("@FamilyId", familyId)
                Dim obj = cmd.ExecuteScalar()
                Return If(obj IsNot Nothing AndAlso Not IsDBNull(obj), Convert.ToInt32(obj), 0)
            End Using
        Catch ex As Exception
            Debug.WriteLine("GetMovedOutRelativesCount Error: " & ex.Message)
            Return 0
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_family_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
    End Function

    Public Function GetFamilyMembers(familyId As Integer, Optional includeMovedOut As Boolean = False) As DataTable
        Dim dataTable As New DataTable()
        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable

            Dim movedOutUnion As String = ""
            If includeMovedOut Then
                movedOutUnion =
                    "UNION ALL " &
                    "SELECT -2 AS FamilyMemberId, r.ResidentId, " &
                    StreetNameLogic.SQL_RESIDENT_LN_FN_MN & " AS FullName, r.DateOfBirth, " &
                    "CONCAT(IFNULL(NULLIF(r.OriginRelationship, ''), 'Relative'), ' (Moved Out)') AS RelationshipType, " &
                    "r.Sex, r.CivilStatus, r.ContactNumber, " &
                    "CONCAT(IFNULL(r.ResidentStatus, 'Active'), ' — ', IFNULL(" & StreetNameLogic.SQL_FULL_ADDRESS_EXPR & ", 'Own Family')) AS ResidentStatus, " &
                    "0 AS IsHead, 1 AS IsMovedOut, 99 AS RoleRank, " &
                    "r.LastName AS SortLast, r.FirstName AS SortFirst, IFNULL(r.MiddleName, '') AS SortMid " &
                    "FROM residents r " &
                    "LEFT JOIN household h ON r.HouseholdId = h.HouseholdID " &
                    "LEFT JOIN address a ON h.AddressID = a.AddressID " &
                    "WHERE r.OriginFamilyId = @FamilyId AND IFNULL(r.Is_Archived, 0) = 0 " &
                    "AND r.ResidentId NOT IN (SELECT ResidentId FROM familyhead WHERE FamilyId = @FamilyId) " &
                    "AND r.ResidentId NOT IN (SELECT ResidentId FROM familymembers WHERE FamilyId = @FamilyId) "
            End If

            Dim query As String =
                "SELECT FamilyMemberId, ResidentId, FullName, DateOfBirth, RelationshipType, Sex, CivilStatus, ContactNumber, ResidentStatus, IsHead, IsMovedOut FROM (" &
                "SELECT -1 AS FamilyMemberId, r.ResidentId, " &
                StreetNameLogic.SQL_RESIDENT_LN_FN_MN & " AS FullName, r.DateOfBirth, " &
                "'Head' AS RelationshipType, r.Sex, r.CivilStatus, r.ContactNumber, " &
                "IFNULL(r.ResidentStatus, 'Active') AS ResidentStatus, 1 AS IsHead, 0 AS IsMovedOut, 0 AS RoleRank, " &
                "r.LastName AS SortLast, r.FirstName AS SortFirst, IFNULL(r.MiddleName, '') AS SortMid " &
                "FROM familyhead fh INNER JOIN residents r ON fh.ResidentId = r.ResidentId " &
                "WHERE fh.FamilyId = @FamilyId AND IFNULL(r.Is_Archived, 0) = 0 " &
                "UNION ALL " &
                "SELECT fm.FamilyMemberId, r.ResidentId, " &
                StreetNameLogic.SQL_RESIDENT_LN_FN_MN & " AS FullName, r.DateOfBirth, " &
                "fm.RelationshipType, r.Sex, r.CivilStatus, r.ContactNumber, " &
                "IFNULL(r.ResidentStatus, 'Active') AS ResidentStatus, 0 AS IsHead, 0 AS IsMovedOut, " &
                StreetNameLogic.SQL_FAMILY_ROLE_ORDER("fm.RelationshipType") & " AS RoleRank, " &
                "r.LastName AS SortLast, r.FirstName AS SortFirst, IFNULL(r.MiddleName, '') AS SortMid " &
                "FROM familymembers fm INNER JOIN residents r ON fm.ResidentId = r.ResidentId " &
                "WHERE fm.FamilyId = @FamilyId AND IFNULL(r.Is_Archived, 0) = 0 " &
                movedOutUnion &
                ") t " &
                "ORDER BY IsMovedOut ASC, RoleRank ASC, SortLast ASC, SortFirst ASC, SortMid ASC"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@FamilyId", familyId)
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dataTable)
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("GetFamilyMembers Error: " & ex.Message)
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_family_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
        Return dataTable
    End Function

    Public Function GetRelationshipTypes() As DataTable
        Dim dataTable As New DataTable()
        Dim connection As MySqlConnection = Nothing
        dataTable.Columns.Add("RelationshipId", GetType(Integer))
        dataTable.Columns.Add("Relationship", GetType(String))
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable
            Using cmd As New MySqlCommand(
                    "SELECT RelationshipId, Relationship FROM relationship " &
                    "WHERE LOWER(TRIM(Relationship)) NOT IN ('head', 'family head', 'family heads') " &
                    "ORDER BY Relationship ASC",
                    connection)
                Using adapter As New MySqlDataAdapter(cmd)
                    dataTable.Clear() : adapter.Fill(dataTable)
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("GetRelationshipTypes Error: " & ex.Message)
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_family_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
        Return dataTable
    End Function

    Public Function GetResidentsByHousehold(householdId As Integer) As DataTable
        Dim dataTable As New DataTable()
        Dim connection As MySqlConnection = Nothing
        dataTable.Columns.Add("ResidentId", GetType(Integer))
        dataTable.Columns.Add("FullName", GetType(String))
        Try
            If householdId <= 0 Then Return dataTable
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable
            Dim query As String =
                "SELECT r.ResidentId, " &
                StreetNameLogic.SQL_RESIDENT_LN_FN_MN & " AS FullName " &
                "FROM residents r " &
                "WHERE r.HouseholdId = @HouseholdId AND (r.Is_Archived IS NULL OR r.Is_Archived = 0) " &
                "AND IFNULL(r.ResidentStatus, 'Active') = 'Active' " &
                "ORDER BY r.LastName, r.FirstName, r.MiddleName"
            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@HouseholdId", householdId)
                Using adapter As New MySqlDataAdapter(cmd)
                    dataTable.Clear() : adapter.Fill(dataTable)
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("GetResidentsByHousehold Error: " & ex.Message)
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_family_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
        Return dataTable
    End Function

    Public Function GetResidentCurrentFamily(residentId As Integer,
                                             Optional excludeFamilyId As Integer = -1) As ExistingFamilyMembershipInfo
        Dim connection As MySqlConnection = Nothing
        Try
            If residentId <= 0 Then Return Nothing
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return Nothing

            Using cmdHead As New MySqlCommand(
                    "SELECT FamilyId, FamilyName FROM familyhead WHERE ResidentId = @R AND FamilyId <> @Excl LIMIT 1",
                    connection)
                cmdHead.Parameters.AddWithValue("@R", residentId)
                cmdHead.Parameters.AddWithValue("@Excl", excludeFamilyId)
                Using rdr = cmdHead.ExecuteReader()
                    If rdr.Read() Then
                        Return New ExistingFamilyMembershipInfo With {
                            .FamilyId = CInt(rdr("FamilyId")),
                            .FamilyName = If(IsDBNull(rdr("FamilyName")), "", rdr("FamilyName").ToString()),
                            .Role = "Head",
                            .IsHead = True
                        }
                    End If
                End Using
            End Using

            Using cmdMem As New MySqlCommand(
                    "SELECT fm.FamilyId, IFNULL(fh.FamilyName, '') AS FamilyName, fm.RelationshipType " &
                    "FROM familymembers fm " &
                    "LEFT JOIN familyhead fh ON fm.FamilyId = fh.FamilyId " &
                    "WHERE fm.ResidentId = @R AND fm.FamilyId <> @Excl LIMIT 1",
                    connection)
                cmdMem.Parameters.AddWithValue("@R", residentId)
                cmdMem.Parameters.AddWithValue("@Excl", excludeFamilyId)
                Using rdr = cmdMem.ExecuteReader()
                    If rdr.Read() Then
                        Return New ExistingFamilyMembershipInfo With {
                            .FamilyId = CInt(rdr("FamilyId")),
                            .FamilyName = rdr("FamilyName").ToString(),
                            .Role = If(IsDBNull(rdr("RelationshipType")), "Member", rdr("RelationshipType").ToString()),
                            .IsHead = False
                        }
                    End If
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("GetResidentCurrentFamily Error: " & ex.Message)
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_family_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
        Return Nothing
    End Function

    Public Function FamilyAlreadyHasActiveSpouseRole(familyId As Integer,
                                                     roleName As String,
                                                     Optional excludeMemberId As Integer = -1) As Boolean
        Dim cleanRel As String = If(roleName, "").Trim()
        If Not (cleanRel.Equals("Wife", StringComparison.OrdinalIgnoreCase) OrElse
                cleanRel.Equals("Husband", StringComparison.OrdinalIgnoreCase)) Then
            Return False
        End If

        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return False
            Using cmd As New MySqlCommand(
                    "SELECT COUNT(*) FROM familymembers fm " &
                    "INNER JOIN residents r ON fm.ResidentId = r.ResidentId " &
                    "WHERE fm.FamilyId = @F " &
                    "AND LOWER(TRIM(fm.RelationshipType)) = LOWER(@Rel) " &
                    "AND fm.FamilyMemberId <> @ExclId " &
                    "AND IFNULL(r.Is_Archived, 0) = 0 " &
                    "AND IFNULL(r.ResidentStatus, 'Active') <> 'Deceased'",
                    connection)
                cmd.Parameters.AddWithValue("@F", familyId)
                cmd.Parameters.AddWithValue("@Rel", cleanRel)
                cmd.Parameters.AddWithValue("@ExclId", excludeMemberId)
                Return CInt(cmd.ExecuteScalar()) > 0
            End Using
        Catch ex As Exception
            Debug.WriteLine("FamilyAlreadyHasActiveSpouseRole Error: " & ex.Message)
            Return False
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_family_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
    End Function

    Public Function AddFamilyMember(familyId As Integer,
                                    residentId As Integer,
                                    relationshipType As String) As Boolean
        Dim err As String = ""
        Return AddFamilyMember(familyId, residentId, relationshipType, False, err)
    End Function

    Public Function AddFamilyMember(familyId As Integer,
                                    residentId As Integer,
                                    relationshipType As String,
                                    allowTransferFromOtherFamily As Boolean,
                                    ByRef errorMessage As String) As Boolean
        errorMessage = ""
        Dim connection As MySqlConnection = Nothing
        Dim transaction As MySqlTransaction = Nothing
        Try
            If familyId <= 0 OrElse residentId <= 0 Then
                errorMessage = "Invalid family or resident."
                Return False
            End If
            If String.IsNullOrWhiteSpace(relationshipType) Then
                errorMessage = "Please select a relationship type."
                Return False
            End If
            Dim cleanRel As String = relationshipType.Trim()
            If cleanRel.Equals("Head", StringComparison.OrdinalIgnoreCase) OrElse
               cleanRel.Equals("Family Head", StringComparison.OrdinalIgnoreCase) Then
                errorMessage = "Use 'Transfer Head' to assign a Family Head."
                Return False
            End If

            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then
                errorMessage = "Unable to connect to database."
                Return False
            End If

            If Not ConnectDB_Module.AcquireNamedLock(connection, "brgy_family_write", 10) Then
                errorMessage = "Another user is currently updating family records. Please try again."
                Return False
            End If

            Using cmd As New MySqlCommand(
                    "SELECT FamilyName FROM familyhead WHERE ResidentId=@R LIMIT 1",
                    connection)
                cmd.Parameters.AddWithValue("@R", residentId)
                Dim headFamObj = cmd.ExecuteScalar()
                If headFamObj IsNot Nothing AndAlso Not IsDBNull(headFamObj) Then
                    errorMessage = $"This resident is currently the Head of the '{headFamObj}' family. Transfer that family's Head first before moving them."
                    Return False
                End If
            End Using

            Using cmd As New MySqlCommand(
                    "SELECT COUNT(*) FROM familymembers WHERE FamilyId=@F AND ResidentId=@R",
                    connection)
                cmd.Parameters.AddWithValue("@F", familyId)
                cmd.Parameters.AddWithValue("@R", residentId)
                If CInt(cmd.ExecuteScalar()) > 0 Then
                    errorMessage = "This resident is already a member of this family."
                    Return False
                End If
            End Using

            If FamilyAlreadyHasActiveSpouseRole(familyId, cleanRel) Then
                errorMessage = $"This family already has an active {cleanRel}. Remove or update the existing {cleanRel} first."
                Return False
            End If

            Dim oldFamId As Integer = -1
            Dim oldFamName As String = ""
            Dim oldRel As String = ""
            Using cmdOther As New MySqlCommand(
                    "SELECT fm.FamilyId, IFNULL(fh.FamilyName, '') AS FamilyName, fm.RelationshipType " &
                    "FROM familymembers fm LEFT JOIN familyhead fh ON fm.FamilyId = fh.FamilyId " &
                    "WHERE fm.ResidentId = @R AND fm.FamilyId <> @F LIMIT 1",
                    connection)
                cmdOther.Parameters.AddWithValue("@R", residentId)
                cmdOther.Parameters.AddWithValue("@F", familyId)
                Using rdr = cmdOther.ExecuteReader()
                    If rdr.Read() Then
                        oldFamId = CInt(rdr("FamilyId"))
                        oldFamName = rdr("FamilyName").ToString()
                        oldRel = If(IsDBNull(rdr("RelationshipType")), "Member", rdr("RelationshipType").ToString())
                    End If
                End Using
            End Using

            If oldFamId > 0 AndAlso Not allowTransferFromOtherFamily Then
                errorMessage = $"This resident is already registered as '{oldRel}' in the '{oldFamName}' family (Family ID {oldFamId}). Confirm transfer to move them into this family."
                Return False
            End If

            transaction = connection.BeginTransaction()

            If oldFamId > 0 Then
                Using origCmd As New MySqlCommand(
                        "UPDATE residents SET OriginFamilyId = @OFam, OriginRelationship = @ORel WHERE ResidentId = @R",
                        connection, transaction)
                    origCmd.Parameters.AddWithValue("@OFam", oldFamId)
                    origCmd.Parameters.AddWithValue("@ORel", If(oldRel = "", "Member", oldRel))
                    origCmd.Parameters.AddWithValue("@R", residentId)
                    origCmd.ExecuteNonQuery()
                End Using
                Using delOldCmd As New MySqlCommand(
                        "DELETE FROM familymembers WHERE ResidentId = @R AND FamilyId <> @F",
                        connection, transaction)
                    delOldCmd.Parameters.AddWithValue("@R", residentId)
                    delOldCmd.Parameters.AddWithValue("@F", familyId)
                    delOldCmd.ExecuteNonQuery()
                End Using
            End If

            Using cmd As New MySqlCommand(
                    "INSERT INTO familymembers (FamilyId, ResidentId, RelationshipType) " &
                    "VALUES (@FamilyId, @ResidentId, @RelationshipType)",
                    connection, transaction)
                cmd.Parameters.AddWithValue("@FamilyId", familyId)
                cmd.Parameters.AddWithValue("@ResidentId", residentId)
                cmd.Parameters.AddWithValue("@RelationshipType", cleanRel)
                Dim ok As Boolean = (cmd.ExecuteNonQuery() > 0)
                If ok Then
                    Dim act As String = If(oldFamId > 0, "TRANSFER FAMILY MEMBER", "ADD FAMILY MEMBER")
                    GlobalAuditLogger.Log("HouseholdEditFamily_Form", act,
                        LogInForm.CurrentUsername & " added family member (Resident ID: " & residentId & ") as " & cleanRel & " to Family ID: " & familyId,
                        connection, transaction)
                    transaction.Commit()
                Else
                    transaction.Rollback()
                    errorMessage = "Failed to add family member."
                End If
                Return ok
            End Using

        Catch ex As Exception
            If transaction IsNot Nothing Then Try : transaction.Rollback() : Catch : End Try
            Debug.WriteLine("AddFamilyMember Error: " & ex.Message)
            errorMessage = "Database error: " & ex.Message
            Return False
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_family_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
    End Function

    Public Function UpdateFamilyMemberRelationship(familyMemberId As Integer,
                                                   newRelationshipType As String) As Boolean
        Dim err As String = ""
        Return UpdateFamilyMemberRelationship(familyMemberId, newRelationshipType, err)
    End Function

    Public Function UpdateFamilyMemberRelationship(familyMemberId As Integer,
                                                   newRelationshipType As String,
                                                   ByRef errorMessage As String) As Boolean
        errorMessage = ""
        Dim connection As MySqlConnection = Nothing
        Try
            If familyMemberId <= 0 Then
                errorMessage = "Invalid family member selected."
                Return False
            End If
            If String.IsNullOrWhiteSpace(newRelationshipType) Then
                errorMessage = "Please select a relationship type."
                Return False
            End If
            Dim cleanRel As String = newRelationshipType.Trim()
            If cleanRel.Equals("Head", StringComparison.OrdinalIgnoreCase) OrElse
               cleanRel.Equals("Family Head", StringComparison.OrdinalIgnoreCase) Then
                errorMessage = "Use 'Transfer Head' to assign a Family Head."
                Return False
            End If

            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then
                errorMessage = "Unable to connect to database."
                Return False
            End If

            If Not ConnectDB_Module.AcquireNamedLock(connection, "brgy_family_write", 10) Then
                errorMessage = "Another user is currently updating family records. Please try again."
                Return False
            End If

            Dim targetFamilyId As Integer = -1
            Using famCmd As New MySqlCommand("SELECT FamilyId FROM familymembers WHERE FamilyMemberId = @Id LIMIT 1", connection)
                famCmd.Parameters.AddWithValue("@Id", familyMemberId)
                Dim obj = famCmd.ExecuteScalar()
                If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then targetFamilyId = CInt(obj)
            End Using

            If targetFamilyId > 0 AndAlso FamilyAlreadyHasActiveSpouseRole(targetFamilyId, cleanRel, familyMemberId) Then
                errorMessage = $"This family already has an active {cleanRel}."
                Return False
            End If

            Using cmd As New MySqlCommand(
                    "UPDATE familymembers SET RelationshipType=@R WHERE FamilyMemberId=@Id",
                    connection)
                cmd.Parameters.AddWithValue("@R", cleanRel)
                cmd.Parameters.AddWithValue("@Id", familyMemberId)
                Dim ok As Boolean = (cmd.ExecuteNonQuery() > 0)
                If ok Then
                    GlobalAuditLogger.Log("HouseholdEditFamily_Form", "UPDATE RELATIONSHIP",
                        LogInForm.CurrentUsername & " updated relationship type for Family Member ID: " & familyMemberId)
                Else
                    errorMessage = "No family member record updated."
                End If
                Return ok
            End Using
        Catch ex As Exception
            Debug.WriteLine("UpdateFamilyMemberRelationship Error: " & ex.Message)
            errorMessage = "Database error: " & ex.Message
            Return False
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_family_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
    End Function

    Public Function TransferFamilyHead(familyId As Integer,
                                       newHeadResidentId As Integer,
                                       previousHeadNewRelationship As String) As Boolean
        Dim connection As MySqlConnection = Nothing
        Dim transaction As MySqlTransaction = Nothing
        Try
            If familyId <= 0 OrElse newHeadResidentId <= 0 Then Return False
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return False
            If Not ConnectDB_Module.AcquireNamedLock(connection, "brgy_family_write", 10) Then Return False
            transaction = connection.BeginTransaction()

            Dim oldHeadId As Integer = -1
            Using fhCmd As New MySqlCommand("SELECT ResidentId FROM familyhead WHERE FamilyId = @F LIMIT 1", connection, transaction)
                fhCmd.Parameters.AddWithValue("@F", familyId)
                Dim obj = fhCmd.ExecuteScalar()
                If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then oldHeadId = CInt(obj)
            End Using
            If oldHeadId <= 0 OrElse oldHeadId = newHeadResidentId Then
                transaction.Rollback()
                Return False
            End If

            ' Block promoting someone who is already Head of another family
            Using chkOtherHead As New MySqlCommand("SELECT COUNT(*) FROM familyhead WHERE ResidentId = @NewHead AND FamilyId <> @F", connection, transaction)
                chkOtherHead.Parameters.AddWithValue("@NewHead", newHeadResidentId)
                chkOtherHead.Parameters.AddWithValue("@F", familyId)
                If CInt(chkOtherHead.ExecuteScalar()) > 0 Then
                    transaction.Rollback()
                    Return False
                End If
            End Using

            ' If newHeadResidentId is currently in any OTHER family's familymembers, record origin & move them out
            Dim otherFamId As Integer = -1
            Dim otherRel As String = ""
            Using cmdOtherMem As New MySqlCommand("SELECT FamilyId, RelationshipType FROM familymembers WHERE ResidentId = @NewHead AND FamilyId <> @F LIMIT 1", connection, transaction)
                cmdOtherMem.Parameters.AddWithValue("@NewHead", newHeadResidentId)
                cmdOtherMem.Parameters.AddWithValue("@F", familyId)
                Using rdr = cmdOtherMem.ExecuteReader()
                    If rdr.Read() Then
                        otherFamId = CInt(rdr("FamilyId"))
                        otherRel = If(IsDBNull(rdr("RelationshipType")), "Member", rdr("RelationshipType").ToString())
                    End If
                End Using
            End Using
            If otherFamId > 0 Then
                Using upOrig As New MySqlCommand("UPDATE residents SET OriginFamilyId = @OFam, OriginRelationship = @ORel WHERE ResidentId = @NewHead", connection, transaction)
                    upOrig.Parameters.AddWithValue("@OFam", otherFamId)
                    upOrig.Parameters.AddWithValue("@ORel", If(otherRel = "", "Member", otherRel))
                    upOrig.Parameters.AddWithValue("@NewHead", newHeadResidentId)
                    upOrig.ExecuteNonQuery()
                End Using
                Using delOtherMem As New MySqlCommand("DELETE FROM familymembers WHERE ResidentId = @NewHead AND FamilyId <> @F", connection, transaction)
                    delOtherMem.Parameters.AddWithValue("@NewHead", newHeadResidentId)
                    delOtherMem.Parameters.AddWithValue("@F", familyId)
                    delOtherMem.ExecuteNonQuery()
                End Using
            End If

            Dim newHeadLastName As String = ""
            Using lnCmd As New MySqlCommand("SELECT LastName FROM residents WHERE ResidentId = @R LIMIT 1", connection, transaction)
                lnCmd.Parameters.AddWithValue("@R", newHeadResidentId)
                Dim obj = lnCmd.ExecuteScalar()
                If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then newHeadLastName = obj.ToString().Trim()
            End Using

            Using upFh As New MySqlCommand("UPDATE familyhead SET ResidentId = @NewHead, FamilyName = IF(@NewLN <> '', @NewLN, FamilyName) WHERE FamilyId = @F", connection, transaction)
                upFh.Parameters.AddWithValue("@NewHead", newHeadResidentId)
                upFh.Parameters.AddWithValue("@NewLN", newHeadLastName)
                upFh.Parameters.AddWithValue("@F", familyId)
                upFh.ExecuteNonQuery()
            End Using

            Using delNewMem As New MySqlCommand("DELETE FROM familymembers WHERE ResidentId = @NewHead AND FamilyId = @F", connection, transaction)
                delNewMem.Parameters.AddWithValue("@NewHead", newHeadResidentId)
                delNewMem.Parameters.AddWithValue("@F", familyId)
                delNewMem.ExecuteNonQuery()
            End Using

            Dim relForOld As String = If(String.IsNullOrWhiteSpace(previousHeadNewRelationship), "Former Head", previousHeadNewRelationship.Trim())
            Using chkOld As New MySqlCommand("SELECT COUNT(*) FROM familymembers WHERE ResidentId = @OldHead AND FamilyId = @F", connection, transaction)
                chkOld.Parameters.AddWithValue("@OldHead", oldHeadId)
                chkOld.Parameters.AddWithValue("@F", familyId)
                If CInt(chkOld.ExecuteScalar()) = 0 Then
                    Using insOld As New MySqlCommand("INSERT INTO familymembers (FamilyId, ResidentId, RelationshipType) VALUES (@F, @OldHead, @Rel)", connection, transaction)
                        insOld.Parameters.AddWithValue("@F", familyId)
                        insOld.Parameters.AddWithValue("@OldHead", oldHeadId)
                        insOld.Parameters.AddWithValue("@Rel", relForOld)
                        insOld.ExecuteNonQuery()
                    End Using
                End If
            End Using

            ' Sync "Head" category in residentcategory
            Dim headCatId As Integer = -1
            Using hcCmd As New MySqlCommand("SELECT CategoryId FROM categories WHERE LOWER(Category) IN ('head','family head','family heads') LIMIT 1", connection, transaction)
                Dim obj = hcCmd.ExecuteScalar()
                If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then headCatId = CInt(obj)
            End Using
            If headCatId > 0 Then
                Using delOldCat As New MySqlCommand("DELETE FROM residentcategory WHERE ResidentId = @OldHead AND CategoryId = @Cat", connection, transaction)
                    delOldCat.Parameters.AddWithValue("@OldHead", oldHeadId)
                    delOldCat.Parameters.AddWithValue("@Cat", headCatId)
                    delOldCat.ExecuteNonQuery()
                End Using
                Using chkNewCat As New MySqlCommand("SELECT COUNT(*) FROM residentcategory WHERE ResidentId = @NewHead AND CategoryId = @Cat", connection, transaction)
                    chkNewCat.Parameters.AddWithValue("@NewHead", newHeadResidentId)
                    chkNewCat.Parameters.AddWithValue("@Cat", headCatId)
                    If CInt(chkNewCat.ExecuteScalar()) = 0 Then
                        Using insNewCat As New MySqlCommand("INSERT INTO residentcategory (ResidentId, CategoryId) VALUES (@NewHead, @Cat)", connection, transaction)
                            insNewCat.Parameters.AddWithValue("@NewHead", newHeadResidentId)
                            insNewCat.Parameters.AddWithValue("@Cat", headCatId)
                            insNewCat.ExecuteNonQuery()
                        End Using
                    End If
                End Using
            End If

            GlobalAuditLogger.Log("HouseholdEditFamily_Form", "TRANSFER FAMILY HEAD",
                LogInForm.CurrentUsername & " transferred Head of Family " & familyId & " from Resident " & oldHeadId & " to Resident " & newHeadResidentId,
                connection, transaction)

            transaction.Commit()
            Return True
        Catch ex As Exception
            If transaction IsNot Nothing Then transaction.Rollback()
            Debug.WriteLine("TransferFamilyHead Error: " & ex.Message)
            Return False
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_family_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
    End Function

End Class
