' ================================================================================
' FILE: Dashboard1_Logic.vb
' LAYER: Business Logic & Parameterized SQL Dashboard Aggregator
'
' Operations:
'   GetTotalResidents    — COUNT(*) from residents filtered by year (DateRegistered)
'   GetTotalHouseholds   — COUNT(*) from household filtered by year (DateRegistered)
'   GetTotalByCategory   — COUNT via residentcategory JOIN categories filtered by year
'   GetPopulationByAge   — Age bracket grouping filtered by year (DateRegistered)
'   GetPopulationBySex   — GROUP BY Sex count filtered by year (DateRegistered)
' ================================================================================
Imports MySql.Data.MySqlClient
Imports System.Data

Public Class Dashboard1_Logic

    ' ============================================================================
    ' SCALAR — Total Residents filtered by year
    ' ============================================================================

    ''' <summary>
    ''' Returns the total count of non-archived residents registered in the given year.
    ''' Pass year = 0 for all-time total.
    ''' </summary>
    Public Function GetTotalResidents(Optional year As Integer = 0) As Integer
        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return 0

            Dim query As String
            If year > 0 Then
                query = "SELECT COUNT(*) " &
                        "FROM   residents " &
                        "WHERE  (Is_Archived IS NULL OR Is_Archived = 0) " &
                        "  AND  IFNULL(ResidentStatus, 'Active') = 'Active' " &
                        "  AND  YEAR(DateRegistered) = @Year"
            Else
                query = "SELECT COUNT(*) " &
                        "FROM   residents " &
                        "WHERE  (Is_Archived IS NULL OR Is_Archived = 0) " &
                        "  AND  IFNULL(ResidentStatus, 'Active') = 'Active'"
            End If

            Using cmd As New MySqlCommand(query, connection)
                If year > 0 Then cmd.Parameters.AddWithValue("@Year", year)
                Dim result As Object = cmd.ExecuteScalar()
                Return If(result IsNot Nothing AndAlso Not IsDBNull(result), CInt(result), 0)
            End Using

        Catch ex As Exception
            Debug.WriteLine("GetTotalResidents Error: " & ex.Message)
            Return 0
        Finally
            If connection IsNot Nothing AndAlso
               connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
    End Function

    ' ============================================================================
    ' SCALAR — Total Households filtered by year
    ' ============================================================================

    ''' <summary>
    ''' Returns the total count of households registered in the given year.
    ''' Pass year = 0 for all-time total.
    ''' </summary>
    Public Function GetTotalHouseholds(Optional year As Integer = 0) As Integer
        Dim connection As MySqlConnection = Nothing
        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return 0

            Dim query As String
            If year > 0 Then
                query = "SELECT COUNT(*) FROM household WHERE IFNULL(Is_Archived, 0) = 0 AND YEAR(DateRegistered) = @Year"
            Else
                query = "SELECT COUNT(*) FROM household WHERE IFNULL(Is_Archived, 0) = 0"
            End If

            Using cmd As New MySqlCommand(query, connection)
                If year > 0 Then cmd.Parameters.AddWithValue("@Year", year)
                Dim result As Object = cmd.ExecuteScalar()
                Return If(result IsNot Nothing AndAlso Not IsDBNull(result), CInt(result), 0)
            End Using

        Catch ex As Exception
            Debug.WriteLine("GetTotalHouseholds Error: " & ex.Message)
            Return 0
        Finally
            If connection IsNot Nothing AndAlso
               connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
    End Function

    ' ============================================================================
    ' SCALAR — Total by Category filtered by year
    ' keyword values: "student", "senior", "pwd"
    ' ============================================================================

    ''' <summary>
    ''' Returns the count of non-archived residents tagged with a given category
    ''' keyword registered in the given year.
    ''' Pass year = 0 for all-time total.
    ''' </summary>
    Public Function GetTotalByCategory(categoryKeyword As String,
                                       Optional year As Integer = 0) As Integer
        Dim connection As MySqlConnection = Nothing
        Try
            If String.IsNullOrWhiteSpace(categoryKeyword) Then Return 0

            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return 0

            Dim query As String
            If year > 0 Then
                query = "SELECT COUNT(DISTINCT rc.ResidentId) " &
                        "FROM   residentcategory rc " &
                        "INNER JOIN categories c ON rc.CategoryId = c.CategoryId " &
                        "INNER JOIN residents  r ON rc.ResidentId = r.ResidentId " &
                        "WHERE  LOWER(c.Category) LIKE @Keyword " &
                        "  AND  (r.Is_Archived IS NULL OR r.Is_Archived = 0) " &
                        "  AND  IFNULL(r.ResidentStatus, 'Active') = 'Active' " &
                        "  AND  YEAR(r.DateRegistered) = @Year"
            Else
                query = "SELECT COUNT(DISTINCT rc.ResidentId) " &
                        "FROM   residentcategory rc " &
                        "INNER JOIN categories c ON rc.CategoryId = c.CategoryId " &
                        "INNER JOIN residents  r ON rc.ResidentId = r.ResidentId " &
                        "WHERE  LOWER(c.Category) LIKE @Keyword " &
                        "  AND  (r.Is_Archived IS NULL OR r.Is_Archived = 0) " &
                        "  AND  IFNULL(r.ResidentStatus, 'Active') = 'Active'"
            End If

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@Keyword", "%" & categoryKeyword.Trim().ToLower() & "%")
                If year > 0 Then cmd.Parameters.AddWithValue("@Year", year)
                Dim result As Object = cmd.ExecuteScalar()
                Return If(result IsNot Nothing AndAlso Not IsDBNull(result), CInt(result), 0)
            End Using

        Catch ex As Exception
            Debug.WriteLine($"GetTotalByCategory({categoryKeyword}) Error: " & ex.Message)
            Return 0
        Finally
            If connection IsNot Nothing AndAlso
               connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
    End Function

    ' ============================================================================
    ' DATASET — Population by Age Bracket filtered by year
    ' ============================================================================

    ''' <summary>
    ''' Returns population counts grouped into age brackets for the bar chart,
    ''' filtered by the year the resident was registered (DateRegistered).
    ''' Pass year = 0 for all-time.
    ''' </summary>
    Public Function GetPopulationByAge(Optional year As Integer = 0) As DataTable
        Dim dt As New DataTable()
        Dim connection As MySqlConnection = Nothing

        dt.Columns.Add("AgeBracket", GetType(String))
        dt.Columns.Add("Count", GetType(Integer))

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dt

            Dim yearFilter As String = If(year > 0, "  AND  YEAR(DateRegistered) = @Year ", "")

            Dim query As String =
                "SELECT " &
                "  CASE " &
                "    WHEN TIMESTAMPDIFF(YEAR, DateOfBirth, CURDATE()) BETWEEN 0  AND 12 THEN '0-12 Child' " &
                "    WHEN TIMESTAMPDIFF(YEAR, DateOfBirth, CURDATE()) BETWEEN 13 AND 17 THEN '13-17 Teen' " &
                "    WHEN TIMESTAMPDIFF(YEAR, DateOfBirth, CURDATE()) BETWEEN 18 AND 35 THEN '18-35 Young Adult' " &
                "    WHEN TIMESTAMPDIFF(YEAR, DateOfBirth, CURDATE()) BETWEEN 36 AND 59 THEN '36-59 Adult' " &
                "    WHEN TIMESTAMPDIFF(YEAR, DateOfBirth, CURDATE()) >= 60             THEN '60+ Senior' " &
                "    ELSE 'Unknown' " &
                "  END AS AgeBracket, " &
                "  COUNT(*) AS Count " &
                "FROM  residents " &
                "WHERE (Is_Archived IS NULL OR Is_Archived = 0) " &
                "  AND  IFNULL(ResidentStatus, 'Active') = 'Active' " &
                "  AND  DateOfBirth IS NOT NULL " &
                yearFilter &
                "GROUP BY AgeBracket " &
                "ORDER BY " &
                "  CASE AgeBracket " &
                "    WHEN '0-12 Child'        THEN 1 " &
                "    WHEN '13-17 Teen'        THEN 2 " &
                "    WHEN '18-35 Young Adult' THEN 3 " &
                "    WHEN '36-59 Adult'       THEN 4 " &
                "    WHEN '60+ Senior'        THEN 5 " &
                "    ELSE 6 " &
                "  END"

            Using cmd As New MySqlCommand(query, connection)
                If year > 0 Then cmd.Parameters.AddWithValue("@Year", year)
                Using adapter As New MySqlDataAdapter(cmd)
                    dt.Clear()
                    adapter.Fill(dt)
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("GetPopulationByAge Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso
               connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return dt
    End Function

    ' ============================================================================
    ' DATASET — Population by Sex filtered by year
    ' ============================================================================

    ''' <summary>
    ''' Returns population counts grouped by Sex for the doughnut chart,
    ''' filtered by the year the resident was registered (DateRegistered).
    ''' Pass year = 0 for all-time.
    ''' </summary>
    Public Function GetPopulationBySex(Optional year As Integer = 0) As DataTable
        Dim dt As New DataTable()
        Dim connection As MySqlConnection = Nothing

        dt.Columns.Add("Sex", GetType(String))
        dt.Columns.Add("Count", GetType(Integer))

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dt

            Dim yearFilter As String = If(year > 0, "  AND  YEAR(DateRegistered) = @Year ", "")

            Dim query As String =
                "SELECT Sex, COUNT(*) AS Count " &
                "FROM   residents " &
                "WHERE  (Is_Archived IS NULL OR Is_Archived = 0) " &
                "  AND   IFNULL(ResidentStatus, 'Active') = 'Active' " &
                "  AND   Sex IS NOT NULL " &
                "  AND   TRIM(Sex) <> '' " &
                yearFilter &
                "GROUP BY Sex " &
                "ORDER BY Sex ASC"

            Using cmd As New MySqlCommand(query, connection)
                If year > 0 Then cmd.Parameters.AddWithValue("@Year", year)
                Using adapter As New MySqlDataAdapter(cmd)
                    dt.Clear()
                    adapter.Fill(dt)
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("GetPopulationBySex Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso
               connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return dt
    End Function

End Class
