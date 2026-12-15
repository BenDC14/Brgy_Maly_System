Imports MySql.Data.MySqlClient
Imports System.IO
Imports System.Text

Public Class ReportsMainLogic

    ' ============================================================================
    ' LOAD COMBO BOXES
    ' ============================================================================

    Public Function GetReportTypes() As DataTable
        Dim dt As New DataTable()
        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dt
            Using cmd As New MySqlCommand(
                    "SELECT ReportTypeId, ReportName AS ReportTypeName " &
                    "FROM reporttype ORDER BY ReportName", connection)
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dt)
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("GetReportTypes Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
        Return dt
    End Function

    Public Function GetReportSubTypes(reportTypeId As Integer) As DataTable
        Dim dt As New DataTable()
        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dt
            Using cmd As New MySqlCommand(
                    "SELECT ReportSubTypeId AS ReportsSubTypeId, ReportTypeId, ReportSubTypeName " &
                    "FROM reportsubtype WHERE ReportTypeId = @Id ORDER BY ReportSubTypeName", connection)
                cmd.Parameters.AddWithValue("@Id", reportTypeId)
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dt)
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine("GetReportSubTypes Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
        Return dt
    End Function

    ' ============================================================================
    ' REPORT COLUMN DEFINITIONS
    ' Defines which columns to show per report scenario.
    ' Returns a list of (ColumnName, Header, FillWeight) tuples.
    ' ColumnName must EXACTLY match the SQL alias returned by GetReportPreview.
    ' ============================================================================

    Public Class ReportColumn
        Public Property Name As String
        Public Property Header As String
        Public Property FillWeight As Integer
        Public Sub New(n As String, h As String, w As Integer)
            Name = n : Header = h : FillWeight = w
        End Sub
    End Class

    Public Function GetColumnDefinitions(subTypeName As String, typeName As String) As List(Of ReportColumn)
        Dim cols As New List(Of ReportColumn)()

        If typeName.Contains("household") Then
            If subTypeName.Contains("member") Then
                cols.Add(New ReportColumn("HouseholdNo", "Household Address", 160))
                cols.Add(New ReportColumn("FirstName", "First Name", 100))
                cols.Add(New ReportColumn("LastName", "Last Name", 100))
                cols.Add(New ReportColumn("MiddleName", "Middle Name", 80))
                cols.Add(New ReportColumn("Sex", "Sex", 45))
                cols.Add(New ReportColumn("Age", "Age", 40))
                cols.Add(New ReportColumn("CivilStatus", "Civil Status", 80))
                cols.Add(New ReportColumn("ResidencyDuration", "Residency", 90))
                cols.Add(New ReportColumn("ContactNo", "Contact #", 90))
                cols.Add(New ReportColumn("Street", "Street", 140))
            Else
                cols.Add(New ReportColumn("Street", "Street Name", 160))
                cols.Add(New ReportColumn("HouseNumber", "House #", 80))
                cols.Add(New ReportColumn("BlockNumber", "Block #", 70))
                cols.Add(New ReportColumn("LotNumber", "Lot #", 70))
                cols.Add(New ReportColumn("PhaseNumber", "Phase #", 80))
                cols.Add(New ReportColumn("AreaNumber", "Area #", 70))
                cols.Add(New ReportColumn("MemberCount", "Members", 60))
            End If

        ElseIf typeName.Contains("education") OrElse
               subTypeName.Contains("education") OrElse
               subTypeName.Contains("elementary") OrElse
               subTypeName.Contains("high school") OrElse
               subTypeName.Contains("college") OrElse
               subTypeName.Contains("graduate") OrElse
               subTypeName.Contains("vocational") Then
            cols.Add(New ReportColumn("FirstName", "First Name", 100))
            cols.Add(New ReportColumn("LastName", "Last Name", 100))
            cols.Add(New ReportColumn("Sex", "Sex", 45))
            cols.Add(New ReportColumn("Age", "Age", 40))
            cols.Add(New ReportColumn("EducationLevel", "Education Level", 120))
            cols.Add(New ReportColumn("EducationStatus", "Education Status", 120))
            cols.Add(New ReportColumn("HouseholdNo", "Household Address", 150))

        ElseIf subTypeName.Contains("senior") OrElse subTypeName.Contains("60") Then
            cols.Add(New ReportColumn("FirstName", "First Name", 100))
            cols.Add(New ReportColumn("LastName", "Last Name", 100))
            cols.Add(New ReportColumn("Sex", "Sex", 45))
            cols.Add(New ReportColumn("DateOfBirth", "Date of Birth", 100))
            cols.Add(New ReportColumn("Age", "Age", 40))
            cols.Add(New ReportColumn("ResidencyDuration", "Residency", 90))
            cols.Add(New ReportColumn("CivilStatus", "Civil Status", 80))
            cols.Add(New ReportColumn("ContactNo", "Contact #", 90))
            cols.Add(New ReportColumn("HouseholdNo", "Household Address", 150))

        ElseIf subTypeName.Contains("pwd") OrElse subTypeName.Contains("disability") Then
            cols.Add(New ReportColumn("FirstName", "First Name", 100))
            cols.Add(New ReportColumn("LastName", "Last Name", 100))
            cols.Add(New ReportColumn("Sex", "Sex", 45))
            cols.Add(New ReportColumn("Age", "Age", 40))
            cols.Add(New ReportColumn("Category", "Category", 80))
            cols.Add(New ReportColumn("AdditionalInfo", "PWD Details", 120))
            cols.Add(New ReportColumn("CivilStatus", "Civil Status", 80))
            cols.Add(New ReportColumn("HouseholdNo", "Household Address", 150))

        ElseIf subTypeName.Contains("student") OrElse subTypeName.Contains("out of school") Then
            cols.Add(New ReportColumn("FirstName", "First Name", 100))
            cols.Add(New ReportColumn("LastName", "Last Name", 100))
            cols.Add(New ReportColumn("Sex", "Sex", 45))
            cols.Add(New ReportColumn("DateOfBirth", "Date of Birth", 100))
            cols.Add(New ReportColumn("Age", "Age", 40))
            cols.Add(New ReportColumn("Category", "Category", 100))
            cols.Add(New ReportColumn("HouseholdNo", "Household Address", 150))

        ElseIf subTypeName.Contains("male") AndAlso Not subTypeName.Contains("female") Then
            cols.Add(New ReportColumn("FirstName", "First Name", 100))
            cols.Add(New ReportColumn("LastName", "Last Name", 100))
            cols.Add(New ReportColumn("Sex", "Sex", 45))
            cols.Add(New ReportColumn("DateOfBirth", "Date of Birth", 100))
            cols.Add(New ReportColumn("Age", "Age", 40))
            cols.Add(New ReportColumn("CivilStatus", "Civil Status", 80))
            cols.Add(New ReportColumn("ContactNo", "Contact #", 90))
            cols.Add(New ReportColumn("HouseholdNo", "Household Address", 150))

        ElseIf subTypeName.Contains("female") Then
            cols.Add(New ReportColumn("FirstName", "First Name", 100))
            cols.Add(New ReportColumn("LastName", "Last Name", 100))
            cols.Add(New ReportColumn("Sex", "Sex", 45))
            cols.Add(New ReportColumn("DateOfBirth", "Date of Birth", 100))
            cols.Add(New ReportColumn("Age", "Age", 40))
            cols.Add(New ReportColumn("CivilStatus", "Civil Status", 80))
            cols.Add(New ReportColumn("ContactNo", "Contact #", 90))
            cols.Add(New ReportColumn("HouseholdNo", "Household Address", 150))

        ElseIf subTypeName.Contains("voter") Then
            cols.Add(New ReportColumn("FirstName", "First Name", 100))
            cols.Add(New ReportColumn("LastName", "Last Name", 100))
            cols.Add(New ReportColumn("Sex", "Sex", 45))
            cols.Add(New ReportColumn("Age", "Age", 40))
            cols.Add(New ReportColumn("ResidencyDuration", "Residency", 90))
            cols.Add(New ReportColumn("CivilStatus", "Civil Status", 80))
            cols.Add(New ReportColumn("ContactNo", "Contact #", 90))
            cols.Add(New ReportColumn("HouseholdNo", "Household Address", 150))

        Else
            ' All category-based and fallback
            cols.Add(New ReportColumn("FirstName", "First Name", 100))
            cols.Add(New ReportColumn("LastName", "Last Name", 100))
            cols.Add(New ReportColumn("Sex", "Sex", 45))
            cols.Add(New ReportColumn("Age", "Age", 40))
            cols.Add(New ReportColumn("ResidencyDuration", "Residency", 90))
            cols.Add(New ReportColumn("Category", "Category", 100))
            cols.Add(New ReportColumn("AdditionalInfo", "Additional Info", 120))
            cols.Add(New ReportColumn("CivilStatus", "Civil Status", 80))
            cols.Add(New ReportColumn("HouseholdNo", "Household Address", 150))
        End If

        Return cols
    End Function

    ' ============================================================================
    ' GET REPORT PREVIEW
    ' SQL aliases MUST match the ReportColumn.Name values above exactly.
    ' ============================================================================

    Public Function GetReportPreview(reportTypeId As Integer,
                                     reportSubTypeId As Integer,
                                     fromDate As Date,
                                     toDate As Date,
                                     searchTerm As String,
                                     ByRef outSubTypeName As String,
                                     ByRef outTypeName As String) As DataTable
        Dim dt As New DataTable()
        Dim connection As MySqlConnection = Nothing

        outSubTypeName = ""
        outTypeName = ""

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dt

            Using nameCmd As New MySqlCommand(
                    "SELECT rs.ReportSubTypeName, rt.ReportName " &
                    "FROM reportsubtype rs " &
                    "INNER JOIN reporttype rt ON rs.ReportTypeId = rt.ReportTypeId " &
                    "WHERE rs.ReportSubTypeId = @SubTypeId LIMIT 1", connection)
                nameCmd.Parameters.AddWithValue("@SubTypeId", reportSubTypeId)
                Using reader = nameCmd.ExecuteReader()
                    If reader.Read() Then
                        outSubTypeName = reader.GetString(0).Trim()
                        outTypeName = reader.GetString(1).Trim()
                    End If
                End Using
            End Using

            Dim subN As String = outSubTypeName.ToLower()
            Dim typeN As String = outTypeName.ToLower()
            Dim toDateEnd As Date = toDate.Date.AddDays(1).AddSeconds(-1)
            Dim query As String = ""

            ' ── HOUSEHOLD ─────────────────────────────────────────────────────
            If typeN.Contains("household") Then
                If subN.Contains("member") Then
                    query =
                        "SELECT IFNULL(" & StreetNameLogic.SQL_FULL_ADDRESS_EXPR & ", 'Unassigned') AS HouseholdNo, " &
                        "r.LastName, r.FirstName, IFNULL(r.MiddleName, '') AS MiddleName, r.Sex, " &
                        "TIMESTAMPDIFF(YEAR, r.DateOfBirth, CURDATE()) AS Age, " &
                        StreetNameLogic.SQL_RESIDENCY_DURATION_EXPR & " AS ResidencyDuration, " &
                        "r.CivilStatus, r.ContactNumber AS ContactNo, " &
                        "a.StreetName AS Street " &
                        "FROM residents r " &
                        "INNER JOIN household h ON r.HouseholdId = h.HouseholdID " &
                        "LEFT JOIN address a ON h.AddressID = a.AddressID " &
                        "WHERE (r.Is_Archived = 0 OR r.Is_Archived IS NULL) " &
                        "AND IFNULL(r.ResidentStatus, 'Active') = 'Active' " &
                        "AND IFNULL(h.Is_Archived, 0) = 0 " &
                        "AND r.DateRegistered BETWEEN @From AND @To "
                    If Not String.IsNullOrWhiteSpace(searchTerm) Then
                        query &= "AND (r.FirstName LIKE @Search OR r.LastName LIKE @Search " &
                                 "OR a.StreetName LIKE @Search) "
                    End If
                    query &= "ORDER BY a.StreetName, r.LastName, r.FirstName, r.MiddleName"
                Else
                    query =
                        "SELECT a.StreetName AS Street, IFNULL(a.HouseNumber,'') AS HouseNumber, " &
                        "IFNULL(a.BlockNumber,'') AS BlockNumber, IFNULL(a.LotNumber,'') AS LotNumber, " &
                        "IFNULL(a.PhaseNumber,'') AS PhaseNumber, IFNULL(a.AreaNumber,'') AS AreaNumber, " &
                        "COUNT(r.ResidentId) AS MemberCount " &
                        "FROM household h " &
                        "LEFT JOIN address a ON h.AddressID = a.AddressID " &
                        "LEFT JOIN residents r ON r.HouseholdId = h.HouseholdID " &
                        "  AND (r.Is_Archived = 0 OR r.Is_Archived IS NULL) " &
                        "  AND IFNULL(r.ResidentStatus, 'Active') = 'Active' " &
                        "WHERE IFNULL(h.Is_Archived, 0) = 0 " &
                        "AND h.DateRegistered BETWEEN @From AND @To "
                    If Not String.IsNullOrWhiteSpace(searchTerm) Then
                        query &= "AND (a.StreetName LIKE @Search OR IFNULL(a.HouseNumber,'') LIKE @Search " &
                                 "OR IFNULL(a.PhaseNumber,'') LIKE @Search OR IFNULL(a.AreaNumber,'') LIKE @Search) "
                    End If
                    query &= "GROUP BY h.HouseholdID, a.StreetName, a.HouseNumber, a.BlockNumber, a.LotNumber, a.PhaseNumber, a.AreaNumber ORDER BY a.StreetName"
                End If

                ' ── EDUCATION ─────────────────────────────────────────────────────
            ElseIf typeN.Contains("education") OrElse subN.Contains("education") OrElse
                   subN.Contains("elementary") OrElse subN.Contains("high school") OrElse
                   subN.Contains("college") OrElse subN.Contains("graduate") OrElse
                   subN.Contains("vocational") Then
                query =
                    "SELECT r.LastName, r.FirstName, IFNULL(r.MiddleName, '') AS MiddleName, r.Sex, " &
                    "TIMESTAMPDIFF(YEAR, r.DateOfBirth, CURDATE()) AS Age, " &
                    "e.EducationLevel, e.EducationStatus, " &
                    "IFNULL(" & StreetNameLogic.SQL_FULL_ADDRESS_EXPR & ", 'Unassigned') AS HouseholdNo " &
                    "FROM residents r " &
                    "INNER JOIN education e ON e.ResidentID = r.ResidentId " &
                    "LEFT JOIN household h ON r.HouseholdId = h.HouseholdID " &
                    "LEFT JOIN address a ON h.AddressID = a.AddressID " &
                    "WHERE (r.Is_Archived = 0 OR r.Is_Archived IS NULL) " &
                    "AND IFNULL(r.ResidentStatus, 'Active') = 'Active' " &
                    "AND e.DateRegistered BETWEEN @From AND @To "
                If subN.Contains("elementary") Then
                    query &= "AND LOWER(e.EducationLevel) LIKE '%elementary%' "
                ElseIf subN.Contains("high school") Then
                    query &= "AND LOWER(e.EducationLevel) LIKE '%high school%' "
                ElseIf subN.Contains("college") Then
                    query &= "AND LOWER(e.EducationLevel) LIKE '%college%' "
                ElseIf subN.Contains("graduate") Then
                    query &= "AND LOWER(e.EducationLevel) LIKE '%graduate%' "
                ElseIf subN.Contains("vocational") Then
                    query &= "AND LOWER(e.EducationLevel) LIKE '%vocational%' "
                End If
                If Not String.IsNullOrWhiteSpace(searchTerm) Then
                    query &= "AND (r.FirstName LIKE @Search OR r.LastName LIKE @Search " &
                             "OR e.EducationLevel LIKE @Search) "
                End If
                query &= "ORDER BY r.LastName, r.FirstName, r.MiddleName"

                ' ── SENIOR CITIZEN ────────────────────────────────────────────────
            ElseIf subN.Contains("senior") OrElse subN.Contains("60") Then
                query =
                    "SELECT r.LastName, r.FirstName, IFNULL(r.MiddleName, '') AS MiddleName, r.Sex, r.DateOfBirth, " &
                    "TIMESTAMPDIFF(YEAR, r.DateOfBirth, CURDATE()) AS Age, " &
                    StreetNameLogic.SQL_RESIDENCY_DURATION_EXPR & " AS ResidencyDuration, " &
                    "r.CivilStatus, r.ContactNumber AS ContactNo, " &
                    "IFNULL(" & StreetNameLogic.SQL_FULL_ADDRESS_EXPR & ", 'Unassigned') AS HouseholdNo " &
                    "FROM residents r " &
                    "LEFT JOIN household h ON r.HouseholdId = h.HouseholdID " &
                    "LEFT JOIN address a ON h.AddressID = a.AddressID " &
                    "WHERE (r.Is_Archived = 0 OR r.Is_Archived IS NULL) " &
                    "AND IFNULL(r.ResidentStatus, 'Active') = 'Active' " &
                    "AND TIMESTAMPDIFF(YEAR, r.DateOfBirth, CURDATE()) >= 60 " &
                    "AND r.DateRegistered BETWEEN @From AND @To "
                If Not String.IsNullOrWhiteSpace(searchTerm) Then
                    query &= "AND (r.FirstName LIKE @Search OR r.LastName LIKE @Search) "
                End If
                query &= "ORDER BY r.LastName, r.FirstName, r.MiddleName"

                ' ── PWD ───────────────────────────────────────────────────────────
            ElseIf subN.Contains("pwd") OrElse subN.Contains("disability") Then
                query =
                    "SELECT r.LastName, r.FirstName, IFNULL(r.MiddleName, '') AS MiddleName, r.Sex, " &
                    "TIMESTAMPDIFF(YEAR, r.DateOfBirth, CURDATE()) AS Age, " &
                    "c.Category, rc.AdditionalInfo, r.CivilStatus, " &
                    "IFNULL(" & StreetNameLogic.SQL_FULL_ADDRESS_EXPR & ", 'Unassigned') AS HouseholdNo " &
                    "FROM residents r " &
                    "INNER JOIN residentcategory rc ON rc.ResidentId = r.ResidentId " &
                    "INNER JOIN categories c ON c.CategoryId = rc.CategoryId " &
                    "LEFT JOIN household h ON r.HouseholdId = h.HouseholdID " &
                    "LEFT JOIN address a ON h.AddressID = a.AddressID " &
                    "WHERE (r.Is_Archived = 0 OR r.Is_Archived IS NULL) " &
                    "AND IFNULL(r.ResidentStatus, 'Active') = 'Active' " &
                    "AND LOWER(c.Category) LIKE '%pwd%' " &
                    "AND rc.DateRegistered BETWEEN @From AND @To "
                If Not String.IsNullOrWhiteSpace(searchTerm) Then
                    query &= "AND (r.FirstName LIKE @Search OR r.LastName LIKE @Search) "
                End If
                query &= "ORDER BY r.LastName, r.FirstName, r.MiddleName"

                ' ── STUDENT ───────────────────────────────────────────────────────
            ElseIf subN.Contains("student") Then
                query =
                    "SELECT r.LastName, r.FirstName, IFNULL(r.MiddleName, '') AS MiddleName, r.Sex, r.DateOfBirth, " &
                    "TIMESTAMPDIFF(YEAR, r.DateOfBirth, CURDATE()) AS Age, " &
                    "c.Category, IFNULL(" & StreetNameLogic.SQL_FULL_ADDRESS_EXPR & ", 'Unassigned') AS HouseholdNo " &
                    "FROM residents r " &
                    "INNER JOIN residentcategory rc ON rc.ResidentId = r.ResidentId " &
                    "INNER JOIN categories c ON c.CategoryId = rc.CategoryId " &
                    "LEFT JOIN household h ON r.HouseholdId = h.HouseholdID " &
                    "LEFT JOIN address a ON h.AddressID = a.AddressID " &
                    "WHERE (r.Is_Archived = 0 OR r.Is_Archived IS NULL) " &
                    "AND IFNULL(r.ResidentStatus, 'Active') = 'Active' " &
                    "AND LOWER(c.Category) LIKE '%student%' " &
                    "AND rc.DateRegistered BETWEEN @From AND @To "
                If Not String.IsNullOrWhiteSpace(searchTerm) Then
                    query &= "AND (r.FirstName LIKE @Search OR r.LastName LIKE @Search) "
                End If
                query &= "ORDER BY r.LastName, r.FirstName, r.MiddleName"

                ' ── OUT OF SCHOOL CHILDREN ────────────────────────────────────────
            ElseIf subN.Contains("out of school") Then
                query =
                    "SELECT r.LastName, r.FirstName, IFNULL(r.MiddleName, '') AS MiddleName, r.Sex, r.DateOfBirth, " &
                    "TIMESTAMPDIFF(YEAR, r.DateOfBirth, CURDATE()) AS Age, " &
                    "c.Category, IFNULL(" & StreetNameLogic.SQL_FULL_ADDRESS_EXPR & ", 'Unassigned') AS HouseholdNo " &
                    "FROM residents r " &
                    "INNER JOIN residentcategory rc ON rc.ResidentId = r.ResidentId " &
                    "INNER JOIN categories c ON c.CategoryId = rc.CategoryId " &
                    "LEFT JOIN household h ON r.HouseholdId = h.HouseholdID " &
                    "LEFT JOIN address a ON h.AddressID = a.AddressID " &
                    "WHERE (r.Is_Archived = 0 OR r.Is_Archived IS NULL) " &
                    "AND IFNULL(r.ResidentStatus, 'Active') = 'Active' " &
                    "AND LOWER(c.Category) LIKE '%out of school%' " &
                    "AND rc.DateRegistered BETWEEN @From AND @To "
                If Not String.IsNullOrWhiteSpace(searchTerm) Then
                    query &= "AND (r.FirstName LIKE @Search OR r.LastName LIKE @Search) "
                End If
                query &= "ORDER BY r.LastName, r.FirstName, r.MiddleName"

                ' ── MALE ──────────────────────────────────────────────────────────
            ElseIf subN.Contains("male") AndAlso Not subN.Contains("female") Then
                query =
                    "SELECT r.LastName, r.FirstName, IFNULL(r.MiddleName, '') AS MiddleName, r.Sex, r.DateOfBirth, " &
                    "TIMESTAMPDIFF(YEAR, r.DateOfBirth, CURDATE()) AS Age, " &
                    "r.CivilStatus, r.ContactNumber AS ContactNo, " &
                    "IFNULL(" & StreetNameLogic.SQL_FULL_ADDRESS_EXPR & ", 'Unassigned') AS HouseholdNo " &
                    "FROM residents r " &
                    "LEFT JOIN household h ON r.HouseholdId = h.HouseholdID " &
                    "LEFT JOIN address a ON h.AddressID = a.AddressID " &
                    "WHERE (r.Is_Archived = 0 OR r.Is_Archived IS NULL) " &
                    "AND IFNULL(r.ResidentStatus, 'Active') = 'Active' " &
                    "AND LOWER(r.Sex) = 'male' " &
                    "AND r.DateRegistered BETWEEN @From AND @To "
                If Not String.IsNullOrWhiteSpace(searchTerm) Then
                    query &= "AND (r.FirstName LIKE @Search OR r.LastName LIKE @Search) "
                End If
                query &= "ORDER BY r.LastName, r.FirstName, r.MiddleName"

                ' ── FEMALE ────────────────────────────────────────────────────────
            ElseIf subN.Contains("female") Then
                query =
                    "SELECT r.LastName, r.FirstName, IFNULL(r.MiddleName, '') AS MiddleName, r.Sex, r.DateOfBirth, " &
                    "TIMESTAMPDIFF(YEAR, r.DateOfBirth, CURDATE()) AS Age, " &
                    "r.CivilStatus, r.ContactNumber AS ContactNo, " &
                    "IFNULL(" & StreetNameLogic.SQL_FULL_ADDRESS_EXPR & ", 'Unassigned') AS HouseholdNo " &
                    "FROM residents r " &
                    "LEFT JOIN household h ON r.HouseholdId = h.HouseholdID " &
                    "LEFT JOIN address a ON h.AddressID = a.AddressID " &
                    "WHERE (r.Is_Archived = 0 OR r.Is_Archived IS NULL) " &
                    "AND IFNULL(r.ResidentStatus, 'Active') = 'Active' " &
                    "AND LOWER(r.Sex) = 'female' " &
                    "AND r.DateRegistered BETWEEN @From AND @To "
                If Not String.IsNullOrWhiteSpace(searchTerm) Then
                    query &= "AND (r.FirstName LIKE @Search OR r.LastName LIKE @Search) "
                End If
                query &= "ORDER BY r.LastName, r.FirstName, r.MiddleName"

                ' ── VOTER ─────────────────────────────────────────────────────────
            ElseIf subN.Contains("voter") Then
                query =
                    "SELECT r.LastName, r.FirstName, IFNULL(r.MiddleName, '') AS MiddleName, r.Sex, " &
                    "TIMESTAMPDIFF(YEAR, r.DateOfBirth, CURDATE()) AS Age, " &
                    StreetNameLogic.SQL_RESIDENCY_DURATION_EXPR & " AS ResidencyDuration, " &
                    "r.CivilStatus, r.ContactNumber AS ContactNo, " &
                    "IFNULL(" & StreetNameLogic.SQL_FULL_ADDRESS_EXPR & ", 'Unassigned') AS HouseholdNo " &
                    "FROM residents r " &
                    "LEFT JOIN household h ON r.HouseholdId = h.HouseholdID " &
                    "LEFT JOIN address a ON h.AddressID = a.AddressID " &
                    "WHERE (r.Is_Archived = 0 OR r.Is_Archived IS NULL) " &
                    "AND IFNULL(r.ResidentStatus, 'Active') = 'Active' " &
                    "AND r.Voter = 1 " &
                    "AND r.DateRegistered BETWEEN @From AND @To "
                If Not String.IsNullOrWhiteSpace(searchTerm) Then
                    query &= "AND (r.FirstName LIKE @Search OR r.LastName LIKE @Search) "
                End If
                query &= "ORDER BY r.LastName, r.FirstName, r.MiddleName"

                ' ── ALL OTHER CATEGORIES ──────────────────────────────────────────
            Else
                Dim categoryKeyword As String = outSubTypeName.Trim()
                query =
                    "SELECT r.LastName, r.FirstName, IFNULL(r.MiddleName, '') AS MiddleName, r.Sex, " &
                    "TIMESTAMPDIFF(YEAR, r.DateOfBirth, CURDATE()) AS Age, " &
                    StreetNameLogic.SQL_RESIDENCY_DURATION_EXPR & " AS ResidencyDuration, " &
                    "c.Category, rc.AdditionalInfo, r.CivilStatus, " &
                    "IFNULL(" & StreetNameLogic.SQL_FULL_ADDRESS_EXPR & ", 'Unassigned') AS HouseholdNo " &
                    "FROM residents r " &
                    "INNER JOIN residentcategory rc ON rc.ResidentId = r.ResidentId " &
                    "INNER JOIN categories c ON c.CategoryId = rc.CategoryId " &
                    "LEFT JOIN household h ON r.HouseholdId = h.HouseholdID " &
                    "LEFT JOIN address a ON h.AddressID = a.AddressID " &
                    "WHERE (r.Is_Archived = 0 OR r.Is_Archived IS NULL) " &
                    If(subN.Contains("deceased"), "", "AND IFNULL(r.ResidentStatus, 'Active') = 'Active' ") &
                    "AND LOWER(c.Category) LIKE @CatKeyword " &
                    "AND rc.DateRegistered BETWEEN @From AND @To "
                If Not String.IsNullOrWhiteSpace(searchTerm) Then
                    query &= "AND (r.FirstName LIKE @Search OR r.LastName LIKE @Search) "
                End If
                query &= "ORDER BY r.LastName, r.FirstName, r.MiddleName"

                Using cmd As New MySqlCommand(query, connection)
                    cmd.Parameters.AddWithValue("@CatKeyword", "%" & categoryKeyword & "%")
                    cmd.Parameters.AddWithValue("@From", fromDate.Date)
                    cmd.Parameters.AddWithValue("@To", toDateEnd)
                    If Not String.IsNullOrWhiteSpace(searchTerm) Then
                        cmd.Parameters.AddWithValue("@Search", "%" & searchTerm.Trim() & "%")
                    End If
                    Using adapter As New MySqlDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                End Using
                Return dt
            End If

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@From", fromDate.Date)
                cmd.Parameters.AddWithValue("@To", toDateEnd)
                If Not String.IsNullOrWhiteSpace(searchTerm) Then
                    cmd.Parameters.AddWithValue("@Search", "%" & searchTerm.Trim() & "%")
                End If
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dt)
                End Using
            End Using

        Catch ex As Exception
            MsgBox("Error loading report data: " & ex.Message, MsgBoxStyle.Critical, "Report Error")
            Debug.WriteLine("GetReportPreview Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try

        Return dt
    End Function

    ' ============================================================================
    ' VALIDATION
    ' ============================================================================

    Public Function ValidateReportSelection(hasReportType As Boolean,
                                            hasReportSubType As Boolean,
                                            fromDate As Date,
                                            toDate As Date) As String
        If Not hasReportType Then Return "Please select a report type."
        If Not hasReportSubType Then Return "Please select a report sub type."
        If fromDate.Date > toDate.Date Then Return "The From date cannot be later than the To date."
        Return ""
    End Function

    ' ============================================================================
    ' BUILD HTML REPORT
    ' ============================================================================

    Public Function BuildReportHtml(reportTypeName As String,
                                    reportSubTypeName As String,
                                    fromDate As Date,
                                    toDate As Date,
                                    headers As List(Of String),
                                    rows As List(Of List(Of String))) As String
        Dim sb As New StringBuilder()

        sb.AppendLine("<!DOCTYPE html>")
        sb.AppendLine("<html>")
        sb.AppendLine("<head>")
        sb.AppendLine("  <meta charset=""UTF-8"">")
        sb.AppendLine("  <title>Barangay Maly Report</title>")
        sb.AppendLine("  <style>")
        sb.AppendLine("    body { font-family: Arial, sans-serif; font-size: 13px; margin: 24px; color: #1a1a2e; }")
        sb.AppendLine("    h1   { font-size: 22px; color: #2c5f2e; margin-bottom: 4px; }")
        sb.AppendLine("    h2   { font-size: 16px; color: #2c5f2e; margin-top: 28px; margin-bottom: 8px;")
        sb.AppendLine("           border-bottom: 2px solid #2c5f2e; padding-bottom: 4px; }")
        sb.AppendLine("    .meta-card { background-color: #f0fff4; border: 1px solid #a8d5b5;")
        sb.AppendLine("                 border-radius: 6px; padding: 16px 20px; margin-bottom: 24px; }")
        sb.AppendLine("    .meta-card table { border-collapse: collapse; width: 100%; }")
        sb.AppendLine("    .meta-card td       { padding: 6px 12px; font-size: 13px; }")
        sb.AppendLine("    .meta-card td.lbl   { font-weight: bold; color: #2c5f2e; width: 200px; white-space: nowrap; }")
        sb.AppendLine("    .meta-card td.val   { color: #333; }")
        sb.AppendLine("    .data-table         { border-collapse: collapse; width: 100%; margin-bottom: 32px; }")
        sb.AppendLine("    .data-table th      { background-color: #2c5f2e; color: #fff; padding: 8px 10px;")
        sb.AppendLine("                          text-align: left; font-size: 12px; border: 1px solid #1a3d1e; }")
        sb.AppendLine("    .data-table td      { padding: 6px 10px; border: 1px solid #b2d8b2; font-size: 12px; }")
        sb.AppendLine("    .data-table tr:nth-child(even) { background-color: #f0fff4; }")
        sb.AppendLine("    .data-table tr:hover { background-color: #d4edda; }")
        sb.AppendLine("    .no-data { color: #888; font-style: italic; padding: 10px 0; }")
        sb.AppendLine("    .footer  { margin-top: 32px; font-size: 11px; color: #888;")
        sb.AppendLine("               border-top: 1px solid #ccc; padding-top: 8px; }")
        sb.AppendLine("    .badge { display:inline-block; background:#2c5f2e; color:#fff;")
        sb.AppendLine("             border-radius:12px; padding:2px 12px; font-size:12px; margin-left:8px; }")
        sb.AppendLine("  </style>")
        sb.AppendLine("</head><body>")

        sb.AppendLine("  <h1>&#127807; Barangay Maly — Population &amp; Household Report</h1>")
        sb.AppendLine("  <p style=""margin-top:0;color:#555;font-size:12px;"">")
        sb.AppendLine("    Generated on: " & Format(Now, "MMMM dd, yyyy  hh:mm:ss tt") &
                      " &nbsp;|&nbsp; Exported by: <strong>" &
                      System.Net.WebUtility.HtmlEncode(LogInForm.CurrentUsername) & "</strong></p>")

        sb.AppendLine("  <div class=""meta-card""><table>")
        sb.AppendLine("    <tr><td class=""lbl"">&#128203; Report Type:</td>")
        sb.AppendLine("        <td class=""val"">" & System.Net.WebUtility.HtmlEncode(reportTypeName) & "</td>")
        sb.AppendLine("        <td class=""lbl"">&#128195; Sub-Type:</td>")
        sb.AppendLine("        <td class=""val"">" & System.Net.WebUtility.HtmlEncode(reportSubTypeName) & "</td></tr>")
        sb.AppendLine("    <tr><td class=""lbl"">&#128197; From:</td>")
        sb.AppendLine("        <td class=""val"">" & fromDate.ToString("MMMM dd, yyyy") & "</td>")
        sb.AppendLine("        <td class=""lbl"">&#128197; To:</td>")
        sb.AppendLine("        <td class=""val"">" & toDate.ToString("MMMM dd, yyyy") & "</td></tr>")
        sb.AppendLine("    <tr><td class=""lbl"">&#128100; Total Records:</td>")
        sb.AppendLine("        <td class=""val"" colspan=""3""><span class=""badge"">" & rows.Count & "</span></td></tr>")
        sb.AppendLine("  </table></div>")

        sb.AppendLine("  <h2>&#128200; " & System.Net.WebUtility.HtmlEncode(reportSubTypeName) & " Records</h2>")

        If rows.Count = 0 Then
            sb.AppendLine("  <p class=""no-data"">No records found for the selected filters.</p>")
        Else
            sb.AppendLine("  <table class=""data-table"" border=""1"">")
            sb.AppendLine("    <thead><tr>")
            For Each h As String In headers
                sb.AppendLine("      <th>" & System.Net.WebUtility.HtmlEncode(h) & "</th>")
            Next
            sb.AppendLine("    </tr></thead><tbody>")
            For Each row As List(Of String) In rows
                sb.AppendLine("    <tr>")
                For Each cell As String In row
                    sb.AppendLine("      <td>" & System.Net.WebUtility.HtmlEncode(cell) & "</td>")
                Next
                sb.AppendLine("    </tr>")
            Next
            sb.AppendLine("    </tbody></table>")
        End If

        sb.AppendLine("  <div class=""footer"">Barangay Maly Management System &mdash; Confidential &nbsp;|&nbsp; " &
                      System.Net.WebUtility.HtmlEncode(LogInForm.CurrentUsername) &
                      " &nbsp;|&nbsp; " & Format(Now, "yyyy-MM-dd HH:mm:ss") & "</div>")
        sb.AppendLine("</body></html>")

        Return sb.ToString()
    End Function

    ' ============================================================================
    ' SAVE GENERATED REPORT LOG
    ' ============================================================================

    Public Function SaveGeneratedReport(reportTypeId As Integer,
                                        reportSubTypeId As Integer,
                                        generatedBy As Integer,
                                        fileName As String,
                                        filePath As String,
                                        status As String) As Boolean
        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return False
            Using cmd As New MySqlCommand(
                    "INSERT INTO generatedreports " &
                    "(ReportTypeId, ReportsSubTypeId, GeneratedBy, Date, FileName, FilePath, Status) " &
                    "VALUES (@ReportTypeId, @ReportsSubTypeId, @GeneratedBy, NOW(), @FileName, @FilePath, @Status)",
                    connection)
                cmd.Parameters.AddWithValue("@ReportTypeId", reportTypeId)
                cmd.Parameters.AddWithValue("@ReportsSubTypeId", reportSubTypeId)
                cmd.Parameters.AddWithValue("@GeneratedBy", generatedBy)
                cmd.Parameters.AddWithValue("@FileName", fileName)
                cmd.Parameters.AddWithValue("@FilePath", filePath)
                cmd.Parameters.AddWithValue("@Status", status)
                cmd.ExecuteNonQuery()
                GlobalAuditLogger.Log("ReportsMain_Form", "GENERATE REPORT",
                    LogInForm.CurrentUsername & " generated: " & fileName)
                Return True
            End Using
        Catch ex As Exception
            Debug.WriteLine("SaveGeneratedReport Error: " & ex.Message)
            Return False
        Finally
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then connection.Close()
        End Try
    End Function

End Class
