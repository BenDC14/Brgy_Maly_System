Imports MySql.Data.MySqlClient
Imports System.Data

''' <summary>
''' Business Logic Layer for AyudaEditRecording_Form.
''' Handles all parameterized ADO.NET queries against the residentaid,
''' residents, barangayaid, categories, and familyhead tables.
''' No UI references — pure data operations only.
''' DATABASE: barangay_maly
'''
''' FIXED:
'''   - r.Birthdate → r.DateOfBirth  (matches ResidentAddingLogic.vb schema)
'''   - TIMESTAMPDIFF now uses correct column name DateOfBirth
'''   - Catch block now surfaces the real SQL error message to the caller
''' </summary>
Public Class AyudaEditRecordingLogic

    ' ════════════════════════════════════════════════════════════════
    '  DATA TRANSFER OBJECTS
    ' ════════════════════════════════════════════════════════════════

    ''' <summary>
    ''' Full snapshot of a residentaid record including joined resident
    ''' and program details — used to populate the edit form on load.
    ''' </summary>
    Public Class AyudaRecordData
        ' ── Resident identity (read-only display fields) ──────────────
        Public Property ResidentId As Integer
        Public Property ResidentFullName As String = ""
        Public Property Age As Integer
        Public Property Sex As String = ""
        Public Property Category As String = ""
        Public Property HouseholdNumber As String = ""

        ' ── Editable Ayuda parameters ─────────────────────────────────
        Public Property ResidentAidId As Integer
        Public Property AidId As Integer
        Public Property ProgramTitle As String = ""
        Public Property Quantity As Integer
        Public Property AidDate As Date
        Public Property Description As String = ""
    End Class

    ''' <summary>
    ''' Standard operation result returned to the UI layer.
    ''' </summary>
    Public Class EditResult
        Public Property IsSuccess As Boolean = False
        Public Property Message As String = ""
        Public Property ErrorCode As Integer = 0
    End Class

    ' ════════════════════════════════════════════════════════════════
    '  SELECT — Load a single residentaid record by primary key
    ' ════════════════════════════════════════════════════════════════

    ''' <summary>
    ''' Fetches all display and editable values for the given ResidentAidId.
    ''' BUG FIX: Column is DateOfBirth (not Birthdate) — confirmed from ResidentAddingLogic.vb.
    ''' Returns Nothing if the record does not exist or a DB error occurs.
    ''' The ErrorMessage property on the returned Nothing is surfaced to the UI.
    ''' </summary>
    Public Function GetRecordById(residentAidId As Integer,
                                  Optional ByRef errorMessage As String = "") As AyudaRecordData
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then
                errorMessage = "Unable to connect to the database."
                Return Nothing
            End If

            ' ── FIXED: DateOfBirth is the correct column name ─────────
            ' ── FIXED: TIMESTAMPDIFF now references DateOfBirth ───────
            ' ── LEFT JOINs ensure a row is always returned even if
            '    the resident has no category or no family head entry ───
            Dim query As String =
                "SELECT " &
                "  ra.ResidentAidId, " &
                "  ra.ResidentId, " &
                "  ra.AidId, " &
                "  CONCAT(r.FirstName, ' ', r.LastName) AS ResidentFullName, " &
                "  TIMESTAMPDIFF(YEAR, r.DateOfBirth, CURDATE()) AS Age, " &
                "  COALESCE(r.Sex, '') AS Sex, " &
                "  COALESCE(c.Category, '') AS Category, " &
                "  COALESCE(fh.FamilyName, 'N/A') AS HouseholdNumber, " &
                "  ba.program_title AS ProgramTitle, " &
                "  ra.Quantity, " &
                "  ra.AidDate, " &
                "  COALESCE(ra.Description, '') AS Description " &
                "FROM residentaid ra " &
                "INNER JOIN residents r  ON ra.ResidentId = r.ResidentId " &
                "INNER JOIN barangayaid ba ON ra.AidId = ba.AidId " &
                "LEFT  JOIN residentcategory rc ON r.ResidentId = rc.ResidentId " &
                "LEFT  JOIN categories c ON rc.CategoryId = c.CategoryId " &
                "LEFT  JOIN familyhead fh ON r.ResidentId = fh.ResidentId " &
                "WHERE ra.ResidentAidId = @ResidentAidId " &
                "LIMIT 1"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@ResidentAidId", residentAidId)

                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        Return New AyudaRecordData With {
                            .ResidentAidId = SafeInt(reader, "ResidentAidId"),
                            .ResidentId = SafeInt(reader, "ResidentId"),
                            .AidId = SafeInt(reader, "AidId"),
                            .ResidentFullName = SafeStr(reader, "ResidentFullName"),
                            .Age = SafeInt(reader, "Age"),
                            .Sex = SafeStr(reader, "Sex"),
                            .Category = SafeStr(reader, "Category"),
                            .HouseholdNumber = SafeStr(reader, "HouseholdNumber"),
                            .ProgramTitle = SafeStr(reader, "ProgramTitle"),
                            .Quantity = SafeInt(reader, "Quantity"),
                            .AidDate = If(IsDBNull(reader("AidDate")),
                                                   Now, CDate(reader("AidDate"))),
                            .Description = SafeStr(reader, "Description")
                        }
                    Else
                        ' Reader returned no rows — record does not exist
                        errorMessage = "No record found with ID: " & residentAidId &
                                       ". It may have already been deleted."
                        Return Nothing
                    End If
                End Using
            End Using

        Catch ex As MySqlException
            ' Surface the real MySQL error so the user and developer can see it
            errorMessage = "Database error loading record: " & ex.Message
            Debug.WriteLine("AyudaEditRecordingLogic.GetRecordById MySQL Error: " & ex.Message)
            Return Nothing

        Catch ex As Exception
            errorMessage = "Unexpected error loading record: " & ex.Message
            Debug.WriteLine("AyudaEditRecordingLogic.GetRecordById Error: " & ex.Message)
            Return Nothing

        Finally
            If connection IsNot Nothing AndAlso
               connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return Nothing
    End Function



    ' ════════════════════════════════════════════════════════════════
    '  SUPPORTING — Get Ayuda programs for the ComboBox
    ' ════════════════════════════════════════════════════════════════

    ''' <summary>
    ''' Returns ALL ayuda programs (active AND inactive) for binding to cbAyuda.
    ''' Returning all ensures that a recipient's existing program—even if since
    ''' deactivated—still loads correctly when viewing the record.
    ''' DisplayMember = "DisplayText", ValueMember = "AidId"
    ''' </summary>
    Public Function GetAllAyudaPrograms() As DataTable
        Dim dataTable As New DataTable()
        Dim connection As MySqlConnection = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then Return dataTable

            Dim query As String =
                "SELECT AidId, program_title, " &
                "CONCAT(program_title, ' (', DATE_FORMAT(start_date, '%b %d %Y'), " &
                "       ' - ', DATE_FORMAT(end_date, '%b %d %Y'), ')') AS DisplayText " &
                "FROM barangayaid " &
                "ORDER BY start_date DESC"

            Using cmd As New MySqlCommand(query, connection)
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dataTable)
                End Using
            End Using

        Catch ex As Exception
            Debug.WriteLine("AyudaEditRecordingLogic.GetAllAyudaPrograms Error: " & ex.Message)
        Finally
            If connection IsNot Nothing AndAlso
               connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return dataTable
    End Function


    ''' <summary>Safe string reader — returns "" for DBNull.</summary>
    Private Function SafeStr(reader As MySqlDataReader, column As String) As String
        Return If(IsDBNull(reader(column)), "", reader(column).ToString().Trim())
    End Function

    ''' <summary>Safe int reader — returns 0 for DBNull.</summary>
    Private Function SafeInt(reader As MySqlDataReader, column As String) As Integer
        Return If(IsDBNull(reader(column)), 0, CInt(reader(column)))
    End Function

End Class
