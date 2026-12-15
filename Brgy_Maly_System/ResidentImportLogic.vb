Imports System.Data
Imports System.Globalization
Imports System.IO
Imports System.Text
Imports MySql.Data.MySqlClient
Imports OfficeOpenXml

Public Class ResidentImportLogic

    Shared Sub New()
        Try
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial
        Catch ex As Exception
            Debug.WriteLine("EPPlus LicenseContext init error: " & ex.Message)
        End Try
    End Sub

    Public Class ImportResultItem
        Public Property RowNumber As Integer
        Public Property ResidentName As String
        Public Property CategoriesSummary As String
        Public Property Status As String ' "Success", "Skipped", "Failed"
        Public Property Message As String

        Public Sub New(rowNum As Integer, name As String, catsSummary As String, stat As String, msg As String)
            RowNumber = rowNum
            ResidentName = name
            CategoriesSummary = catsSummary
            Status = stat
            Message = msg
        End Sub
    End Class

    Public Class ImportSummary
        Public Property TotalRows As Integer = 0
        Public Property SuccessCount As Integer = 0
        Public Property SkippedCount As Integer = 0
        Public Property FailedCount As Integer = 0
        Public Property Details As New List(Of ImportResultItem)()
    End Class

    Public Shared ReadOnly TemplateHeaders As String() = {
        "LastName",
        "FirstName",
        "MiddleName",
        "Suffix",
        "DateOfBirth",
        "PlaceOfBirth",
        "Sex",
        "CivilStatus",
        "Religion",
        "Citizenship",
        "Occupation",
        "Voter",
        "ContactNumber",
        "EmailAddress",
        "EducationLevel",
        "EducationStatus",
        "Categories",
        "CategoryAdditionalInfo",
        "ResidencyStartDate"
    }

    ''' <summary>
    ''' Reads an Excel (.xlsx) or CSV (.csv) file into a DataTable
    ''' </summary>
    Public Function ReadFileToDataTable(filePath As String) As DataTable
        If String.IsNullOrWhiteSpace(filePath) OrElse Not File.Exists(filePath) Then
            Throw New FileNotFoundException("The specified file does not exist.", filePath)
        End If

        Dim extension As String = Path.GetExtension(filePath).ToLowerInvariant()

        Select Case extension
            Case ".xlsx"
                Return ReadExcelToDataTable(filePath)
            Case ".csv"
                Return ReadCsvToDataTable(filePath)
            Case Else
                Throw New NotSupportedException("Unsupported file format. Please select an Excel (.xlsx) or CSV (.csv) file.")
        End Select
    End Function

    Private Function ReadExcelToDataTable(filePath As String) As DataTable
        Dim dt As New DataTable("ResidentImport")

        Using fileStream As New FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)
            Using package As New ExcelPackage(fileStream)
                Dim worksheet As ExcelWorksheet = package.Workbook.Worksheets.FirstOrDefault()
                If worksheet Is Nothing OrElse worksheet.Dimension Is Nothing Then
                    Throw New Exception("The Excel sheet is empty.")
                End If

                Dim startRow As Integer = worksheet.Dimension.Start.Row
                Dim endRow As Integer = worksheet.Dimension.End.Row
                Dim startCol As Integer = worksheet.Dimension.Start.Column
                Dim endCol As Integer = worksheet.Dimension.End.Column

                If endRow < startRow Then
                    Throw New Exception("The Excel sheet contains no rows.")
                End If

                Dim colMap As New Dictionary(Of Integer, String)()
                For col As Integer = startCol To endCol
                    Dim headerVal As String = If(worksheet.Cells(startRow, col).Value?.ToString()?.Trim(), $"Col{col}")
                    If Not dt.Columns.Contains(headerVal) Then
                        dt.Columns.Add(headerVal, GetType(String))
                        colMap(col) = headerVal
                    Else
                        Dim uniqueName As String = $"{headerVal}_{col}"
                        dt.Columns.Add(uniqueName, GetType(String))
                        colMap(col) = uniqueName
                    End If
                Next

                For row As Integer = startRow + 1 To endRow
                    Dim newRow As DataRow = dt.NewRow()
                    Dim hasData As Boolean = False

                    For col As Integer = startCol To endCol
                        If colMap.ContainsKey(col) Then
                            Dim cell = worksheet.Cells(row, col)
                            Dim textVal As String = ""
                            If cell.Value IsNot Nothing Then
                                If TypeOf cell.Value Is DateTime Then
                                    textVal = CDate(cell.Value).ToString("yyyy-MM-dd")
                                Else
                                    textVal = cell.Value.ToString().Trim()
                                End If
                            End If

                            If Not String.IsNullOrWhiteSpace(textVal) Then
                                hasData = True
                            End If
                            newRow(colMap(col)) = textVal
                        End If
                    Next

                    If hasData Then
                        dt.Rows.Add(newRow)
                    End If
                Next
            End Using
        End Using

        Return dt
    End Function

    Private Function ReadCsvToDataTable(filePath As String) As DataTable
        Dim dt As New DataTable("ResidentImport")

        Using reader As New StreamReader(filePath, Encoding.UTF8, True)
            Dim line As String = reader.ReadLine()
            If line Is Nothing Then
                Throw New Exception("The CSV file is empty.")
            End If

            Dim headers As List(Of String) = ParseCsvLine(line)
            For i As Integer = 0 To headers.Count - 1
                Dim h As String = headers(i).Trim()
                If String.IsNullOrEmpty(h) Then h = $"Col{i + 1}"
                If Not dt.Columns.Contains(h) Then
                    dt.Columns.Add(h, GetType(String))
                Else
                    dt.Columns.Add($"{h}_{i + 1}", GetType(String))
                End If
            Next

            While (InlineAssignHelper(line, reader.ReadLine())) IsNot Nothing
                If String.IsNullOrWhiteSpace(line) Then Continue While

                Dim fields As List(Of String) = ParseCsvLine(line)
                Dim hasData As Boolean = False
                Dim newRow As DataRow = dt.NewRow()

                For i As Integer = 0 To Math.Min(fields.Count, dt.Columns.Count) - 1
                    Dim val As String = fields(i).Trim()
                    If Not String.IsNullOrWhiteSpace(val) Then hasData = True
                    newRow(i) = val
                Next

                If hasData Then
                    dt.Rows.Add(newRow)
                End If
            End While
        End Using

        Return dt
    End Function

    Private Function ParseCsvLine(line As String) As List(Of String)
        Dim result As New List(Of String)()
        Dim inQuotes As Boolean = False
        Dim currentField As New StringBuilder()

        For i As Integer = 0 To line.Length - 1
            Dim c As Char = line(i)

            If c = """"c Then
                If inQuotes AndAlso i + 1 < line.Length AndAlso line(i + 1) = """"c Then
                    currentField.Append(""""c)
                    i += 1
                Else
                    inQuotes = Not inQuotes
                End If
            ElseIf (c = ","c OrElse c = ";"c) AndAlso Not inQuotes Then
                result.Add(currentField.ToString())
                currentField.Clear()
            Else
                currentField.Append(c)
            End If
        Next

        result.Add(currentField.ToString())
        Return result
    End Function

    Private Shared Function InlineAssignHelper(Of T)(ByRef target As T, value As T) As T
        target = value
        Return value
    End Function

    Private Function GetFieldValue(row As DataRow, ParamArray possibleNames As String()) As String
        For Each name In possibleNames
            For Each col As DataColumn In row.Table.Columns
                If String.Equals(col.ColumnName.Trim(), name.Trim(), StringComparison.OrdinalIgnoreCase) Then
                    Return If(row(col) IsNot Nothing, row(col).ToString().Trim(), "")
                End If
            Next
        Next
        Return ""
    End Function

    Private Function ParseDateSafe(rawDate As String, ByRef parsedDate As Date) As Boolean
        If String.IsNullOrWhiteSpace(rawDate) Then Return False

        Dim formats As String() = {
            "yyyy-MM-dd", "MM/dd/yyyy", "M/d/yyyy", "MM-dd-yyyy", "yyyy/MM/dd",
            "dd/MM/yyyy", "d/M/yyyy", "yyyyMMdd", "MMM dd, yyyy", "MMMM dd, yyyy"
        }

        If Date.TryParseExact(rawDate.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, parsedDate) Then
            Return True
        End If

        Return Date.TryParse(rawDate.Trim(), parsedDate)
    End Function

    ''' <summary>
    ''' Executes per-row transaction resident import (Personal Information, Education, and Categories only).
    ''' Residents are imported without household assignment (HouseholdId = NULL) so staff can assign them afterward.
    ''' </summary>
    Public Function ImportResidents(dt As DataTable, progressCallback As Action(Of Integer, Integer)) As ImportSummary
        Dim summary As New ImportSummary()
        summary.TotalRows = dt.Rows.Count

        If summary.TotalRows = 0 Then
            Return summary
        End If

        ' Step 1: Pre-load categories mapping from DB
        Dim categoryCache As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)

        Try
            Using conn As MySqlConnection = ConnectDB_Module.GetDatabaseConnection()
                If conn IsNot Nothing Then
                    Using cmdCat As New MySqlCommand("SELECT CategoryId, Category FROM categories", conn)
                        Using rdr = cmdCat.ExecuteReader()
                            While rdr.Read()
                                Dim cId = Convert.ToInt32(rdr("CategoryId"))
                                Dim cName = rdr("Category").ToString().Trim()
                                If Not categoryCache.ContainsKey(cName) Then
                                    categoryCache(cName) = cId
                                End If
                            End While
                        End Using
                    End Using
                End If
            End Using
        Catch ex As Exception
            Debug.WriteLine("Error caching categories: " & ex.Message)
        End Try

        ' Step 2: Import all rows directly (no household or family columns required)
        For idx As Integer = 0 To dt.Rows.Count - 1
            Dim row As DataRow = dt.Rows(idx)
            Dim rowNum As Integer = idx + 2
            ProcessResidentRow(row, rowNum, categoryCache, summary)
            If progressCallback IsNot Nothing Then progressCallback(idx + 1, summary.TotalRows)
        Next

        Return summary
    End Function

    Private Sub ProcessResidentRow(
            row As DataRow,
            rowNum As Integer,
            categoryCache As Dictionary(Of String, Integer),
            summary As ImportSummary)

        Dim lastName As String = GetFieldValue(row, "LastName", "Last Name", "Last_Name")
        Dim firstName As String = GetFieldValue(row, "FirstName", "First Name", "First_Name")
        Dim middleName As String = GetFieldValue(row, "MiddleName", "Middle Name", "Middle_Name")
        Dim suffix As String = GetFieldValue(row, "Suffix")
        Dim rawDob As String = GetFieldValue(row, "DateOfBirth", "DOB", "BirthDate", "Birth_Date")
        Dim rawResidencyStart As String = GetFieldValue(row, "ResidencyStartDate", "Residency Start Date", "ResidencySince", "Residency Since", "DateMovedIn", "LivingSince")
        Dim placeOfBirth As String = GetFieldValue(row, "PlaceOfBirth", "Place Of Birth")
        Dim sex As String = GetFieldValue(row, "Sex", "Gender")
        Dim civilStatus As String = GetFieldValue(row, "CivilStatus", "Civil Status")
        Dim religion As String = GetFieldValue(row, "Religion")
        Dim citizenship As String = GetFieldValue(row, "Citizenship")
        Dim occupation As String = GetFieldValue(row, "Occupation")
        Dim rawVoter As String = GetFieldValue(row, "Voter")
        Dim contactNumber As String = GetFieldValue(row, "ContactNumber", "Contact Number", "Phone")
        Dim emailAddress As String = GetFieldValue(row, "EmailAddress", "Email Address", "Email")

        ' Education fields
        Dim eduLevel As String = GetFieldValue(row, "EducationLevel", "Education Level", "EducationalLevel")
        Dim eduStatus As String = GetFieldValue(row, "EducationStatus", "Education Status", "EducationalStatus")

        ' Category fields
        Dim categoriesRaw As String = GetFieldValue(row, "Categories", "Category")
        Dim categoryAddInfo As String = GetFieldValue(row, "CategoryAdditionalInfo", "AdditionalInfo", "Category_Info")
        Dim catsDisplay As String = If(String.IsNullOrWhiteSpace(categoriesRaw), "None", categoriesRaw.Trim())

        Dim fullName As String = $"{firstName} {lastName}".Trim()
        If String.IsNullOrWhiteSpace(fullName) Then fullName = $"Row #{rowNum}"

        ' Validation 1: Required Names
        If String.IsNullOrWhiteSpace(lastName) OrElse String.IsNullOrWhiteSpace(firstName) Then
            summary.FailedCount += 1
            summary.Details.Add(New ImportResultItem(rowNum, fullName, catsDisplay, "Failed", "FirstName and LastName are required."))
            Return
        End If

        ' Validation 2: DateOfBirth
        Dim dob As Date
        If Not ParseDateSafe(rawDob, dob) Then
            summary.FailedCount += 1
            summary.Details.Add(New ImportResultItem(rowNum, fullName, catsDisplay, "Failed", $"Invalid or blank DateOfBirth: '{rawDob}'. Expected format: yyyy-MM-dd or MM/dd/yyyy."))
            Return
        End If

        ' Optional ResidencyStartDate parsing & validation
        Dim residencyStart As Date? = Nothing
        If Not String.IsNullOrWhiteSpace(rawResidencyStart) Then
            Dim parsedRes As Date
            If Not ParseDateSafe(rawResidencyStart, parsedRes) Then
                summary.FailedCount += 1
                summary.Details.Add(New ImportResultItem(rowNum, fullName, catsDisplay, "Failed", $"Invalid ResidencyStartDate: '{rawResidencyStart}'. Expected format: yyyy-MM-dd or MM/dd/yyyy."))
                Return
            End If
            If parsedRes.Date > Date.Today Then
                summary.FailedCount += 1
                summary.Details.Add(New ImportResultItem(rowNum, fullName, catsDisplay, "Failed", "ResidencyStartDate cannot be in the future."))
                Return
            End If
            If parsedRes.Date < dob.Date Then
                summary.FailedCount += 1
                summary.Details.Add(New ImportResultItem(rowNum, fullName, catsDisplay, "Failed", "ResidencyStartDate cannot be earlier than DateOfBirth."))
                Return
            End If
            residencyStart = parsedRes.Date
        End If

        ' Validation 3: Sex
        Dim normalizedSex As String = "Male"
        If String.Equals(sex.Trim(), "Female", StringComparison.OrdinalIgnoreCase) OrElse String.Equals(sex.Trim(), "F", StringComparison.OrdinalIgnoreCase) Then
            normalizedSex = "Female"
        ElseIf String.Equals(sex.Trim(), "Male", StringComparison.OrdinalIgnoreCase) OrElse String.Equals(sex.Trim(), "M", StringComparison.OrdinalIgnoreCase) Then
            normalizedSex = "Male"
        Else
            summary.FailedCount += 1
            summary.Details.Add(New ImportResultItem(rowNum, fullName, catsDisplay, "Failed", $"Invalid Sex: '{sex}'. Must be 'Male' or 'Female'."))
            Return
        End If

        ' Voter parsing
        Dim isVoter As Boolean = False
        If Not String.IsNullOrWhiteSpace(rawVoter) Then
            Dim vLower = rawVoter.Trim().ToLowerInvariant()
            isVoter = (vLower = "yes" OrElse vLower = "y" OrElse vLower = "1" OrElse vLower = "true")
        End If

        ' Compute age for auto Senior Citizen tagging
        Dim age As Integer = Date.Today.Year - dob.Year
        If dob.Date > Date.Today.AddYears(-age) Then age -= 1

        ' DB Transaction execution
        Dim connection As MySqlConnection = Nothing
        Dim transaction As MySqlTransaction = Nothing

        Try
            connection = ConnectDB_Module.GetDatabaseConnection()
            If connection Is Nothing Then
                Throw New Exception("Unable to connect to database.")
            End If

            If Not ConnectDB_Module.AcquireNamedLock(connection, "brgy_resident_write", 10) Then
                Throw New Exception("Another user is currently saving resident records. Please retry.")
            End If

            transaction = connection.BeginTransaction()

            Dim dupWarning As String = ""
            If ResidentAddingLogic.IsDuplicateResident(connection, transaction, firstName, lastName, middleName, dob, -1, dupWarning) Then
                transaction.Rollback()
                summary.SkippedCount += 1
                summary.Details.Add(New ImportResultItem(rowNum, fullName, catsDisplay, "Skipped", dupWarning))
                Return
            End If

            ' 2. Insert into residents table (HouseholdId = NULL so staff assigns later)
            Dim insertResidentSql As String =
                "INSERT INTO residents " &
                "(FirstName, LastName, MiddleName, Suffix, DateOfBirth, ResidencyStartDate, PlaceOfBirth, " &
                "Sex, CivilStatus, Religion, Citizenship, Occupation, ContactNumber, " &
                "EmailAddress, Voter, HouseholdId, Is_Archived, DateRegistered) " &
                "VALUES " &
                "(@FirstName, @LastName, @MiddleName, @Suffix, @DateOfBirth, @ResidencyStartDate, @PlaceOfBirth, " &
                "@Sex, @CivilStatus, @Religion, @Citizenship, @Occupation, @ContactNumber, " &
                "@EmailAddress, @Voter, NULL, 0, NOW())"

            Dim newResidentId As Long = 0
            Using resCmd As New MySqlCommand(insertResidentSql, connection, transaction)
                resCmd.Parameters.AddWithValue("@FirstName", firstName.Trim())
                resCmd.Parameters.AddWithValue("@LastName", lastName.Trim())
                resCmd.Parameters.AddWithValue("@MiddleName", If(String.IsNullOrWhiteSpace(middleName), DBNull.Value, CObj(middleName.Trim())))
                resCmd.Parameters.AddWithValue("@Suffix", If(String.IsNullOrWhiteSpace(suffix), DBNull.Value, CObj(suffix.Trim())))
                resCmd.Parameters.AddWithValue("@DateOfBirth", dob.ToString("yyyy-MM-dd"))
                resCmd.Parameters.AddWithValue("@ResidencyStartDate", If(residencyStart.HasValue, CObj(residencyStart.Value.ToString("yyyy-MM-dd")), DBNull.Value))
                resCmd.Parameters.AddWithValue("@PlaceOfBirth", If(String.IsNullOrWhiteSpace(placeOfBirth), DBNull.Value, CObj(placeOfBirth.Trim())))
                resCmd.Parameters.AddWithValue("@Sex", normalizedSex)
                resCmd.Parameters.AddWithValue("@CivilStatus", If(String.IsNullOrWhiteSpace(civilStatus), DBNull.Value, CObj(civilStatus.Trim())))
                resCmd.Parameters.AddWithValue("@Religion", If(String.IsNullOrWhiteSpace(religion), DBNull.Value, CObj(religion.Trim())))
                resCmd.Parameters.AddWithValue("@Citizenship", If(String.IsNullOrWhiteSpace(citizenship), DBNull.Value, CObj(citizenship.Trim())))
                resCmd.Parameters.AddWithValue("@Occupation", If(String.IsNullOrWhiteSpace(occupation), DBNull.Value, CObj(occupation.Trim())))
                resCmd.Parameters.AddWithValue("@ContactNumber", If(String.IsNullOrWhiteSpace(contactNumber), DBNull.Value, CObj(contactNumber.Trim())))
                resCmd.Parameters.AddWithValue("@EmailAddress", If(String.IsNullOrWhiteSpace(emailAddress), DBNull.Value, CObj(emailAddress.Trim())))
                resCmd.Parameters.AddWithValue("@Voter", If(isVoter, 1, 0))
                resCmd.ExecuteNonQuery()
                newResidentId = resCmd.LastInsertedId
            End Using

            ' 3. Insert Education record (if provided)
            If Not String.IsNullOrWhiteSpace(eduLevel) OrElse Not String.IsNullOrWhiteSpace(eduStatus) Then
                Dim eduSql As String = "INSERT INTO education (ResidentID, EducationLevel, EducationStatus, DateRegistered) VALUES (@RID, @Level, @Status, NOW())"
                Using eduCmd As New MySqlCommand(eduSql, connection, transaction)
                    eduCmd.Parameters.AddWithValue("@RID", newResidentId)
                    eduCmd.Parameters.AddWithValue("@Level", If(String.IsNullOrWhiteSpace(eduLevel), DBNull.Value, CObj(eduLevel.Trim())))
                    eduCmd.Parameters.AddWithValue("@Status", If(String.IsNullOrWhiteSpace(eduStatus), DBNull.Value, CObj(eduStatus.Trim())))
                    eduCmd.ExecuteNonQuery()
                End Using
            End If

            ' 4. Insert Resident Categories
            Dim selectedCategoryIds As New List(Of Integer)()
            If Not String.IsNullOrWhiteSpace(categoriesRaw) Then
                Dim catNames = categoriesRaw.Split(New Char() {","c, ";"c}, StringSplitOptions.RemoveEmptyEntries)
                For Each cName In catNames
                    Dim cleanName = cName.Trim()
                    If categoryCache.ContainsKey(cleanName) Then
                        Dim catId = categoryCache(cleanName)
                        If Not selectedCategoryIds.Contains(catId) Then
                            selectedCategoryIds.Add(catId)
                        End If
                    End If
                Next
            End If

            ' Auto-assign Senior Citizen category when age >= 60
            If age >= 60 Then
                For Each kvp In categoryCache
                    If kvp.Key.Equals("Senior Citizen", StringComparison.OrdinalIgnoreCase) Then
                        If Not selectedCategoryIds.Contains(kvp.Value) Then
                            selectedCategoryIds.Add(kvp.Value)
                        End If
                        Exit For
                    End If
                Next
            End If

            For Each catId In selectedCategoryIds
                Dim catInsertSql As String = "INSERT INTO residentcategory (ResidentId, CategoryId, AdditionalInfo, DateRegistered) VALUES (@RID, @CID, @Info, NOW())"
                Using catCmd As New MySqlCommand(catInsertSql, connection, transaction)
                    catCmd.Parameters.AddWithValue("@RID", newResidentId)
                    catCmd.Parameters.AddWithValue("@CID", catId)
                    catCmd.Parameters.AddWithValue("@Info", If(String.IsNullOrWhiteSpace(categoryAddInfo), DBNull.Value, CObj(categoryAddInfo.Trim())))
                    catCmd.ExecuteNonQuery()
                End Using
            Next

            ' 5. Audit Trail
            GlobalAuditLogger.Log("ResidentImport_Form", "IMPORT RESIDENT",
                $"Imported Resident: {fullName} (Resident ID: {newResidentId}, Unassigned Household)",
                connection, transaction)

            transaction.Commit()

            summary.SuccessCount += 1
            summary.Details.Add(New ImportResultItem(rowNum, fullName, catsDisplay, "Success", $"Imported successfully (Resident ID: {newResidentId})."))

        Catch ex As Exception
            If transaction IsNot Nothing Then
                Try : transaction.Rollback() : Catch : End Try
            End If
            summary.FailedCount += 1
            summary.Details.Add(New ImportResultItem(rowNum, fullName, catsDisplay, "Failed", ex.Message))
        Finally
            ConnectDB_Module.ReleaseNamedLock(connection, "brgy_resident_write")
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
    End Sub

    ''' <summary>
    ''' Generates the official blank Excel template for Resident Import with headers and sample row.
    ''' </summary>
    Public Sub GenerateTemplate(saveFilePath As String)
        Dim dir As String = Path.GetDirectoryName(saveFilePath)
        If Not String.IsNullOrEmpty(dir) AndAlso Not Directory.Exists(dir) Then
            Directory.CreateDirectory(dir)
        End If

        If File.Exists(saveFilePath) Then
            File.Delete(saveFilePath)
        End If

        Using package As New ExcelPackage(New FileInfo(saveFilePath))
            Dim ws As ExcelWorksheet = package.Workbook.Worksheets.Add("Resident_Template")

            For col As Integer = 0 To TemplateHeaders.Length - 1
                ws.Cells(1, col + 1).Value = TemplateHeaders(col)
                ws.Cells(1, col + 1).Style.Font.Bold = True
                ws.Cells(1, col + 1).Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid
                ws.Cells(1, col + 1).Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(159, 190, 168))
                ws.Cells(1, col + 1).Style.Font.Color.SetColor(System.Drawing.Color.Black)
            Next

            ' Sample Row 1
            ws.Cells(2, 1).Value = "Dela Cruz"
            ws.Cells(2, 2).Value = "Juan"
            ws.Cells(2, 3).Value = "Santos"
            ws.Cells(2, 4).Value = "Jr."
            ws.Cells(2, 5).Value = "1980-05-15"
            ws.Cells(2, 6).Value = "San Mateo, Rizal"
            ws.Cells(2, 7).Value = "Male"
            ws.Cells(2, 8).Value = "Married"
            ws.Cells(2, 9).Value = "Catholic"
            ws.Cells(2, 10).Value = "Filipino"
            ws.Cells(2, 11).Value = "Driver"
            ws.Cells(2, 12).Value = "Yes"
            ws.Cells(2, 13).Value = "09123456789"
            ws.Cells(2, 14).Value = "juan.delacruz@example.com"
            ws.Cells(2, 15).Value = "College"
            ws.Cells(2, 16).Value = "Graduated"
            ws.Cells(2, 17).Value = "Solo Parent"
            ws.Cells(2, 18).Value = ""
            ws.Cells(2, 19).Value = "2010-03-01"

            ' Sample Row 2
            ws.Cells(3, 1).Value = "Dela Cruz"
            ws.Cells(3, 2).Value = "Maria"
            ws.Cells(3, 3).Value = "Gomez"
            ws.Cells(3, 4).Value = ""
            ws.Cells(3, 5).Value = "1983-08-20"
            ws.Cells(3, 6).Value = "San Mateo, Rizal"
            ws.Cells(3, 7).Value = "Female"
            ws.Cells(3, 8).Value = "Married"
            ws.Cells(3, 9).Value = "Catholic"
            ws.Cells(3, 10).Value = "Filipino"
            ws.Cells(3, 11).Value = "Teacher"
            ws.Cells(3, 12).Value = "Yes"
            ws.Cells(3, 13).Value = "09987654321"
            ws.Cells(3, 14).Value = "maria.delacruz@example.com"
            ws.Cells(3, 15).Value = "College"
            ws.Cells(3, 16).Value = "Graduated"
            ws.Cells(3, 17).Value = ""
            ws.Cells(3, 18).Value = ""
            ws.Cells(3, 19).Value = "2015-06-15"

            ws.Cells(ws.Dimension.Address).AutoFitColumns()
            package.Save()
        End Using
    End Sub

    ''' <summary>
    ''' Exports only the failed rows to a new Excel file for easy correction and re-import.
    ''' </summary>
    Public Sub ExportFailedRows(failedItems As List(Of ImportResultItem), originalDataTable As DataTable, saveFilePath As String)
        If failedItems Is Nothing OrElse failedItems.Count = 0 Then Return

        If File.Exists(saveFilePath) Then
            File.Delete(saveFilePath)
        End If

        Using package As New ExcelPackage(New FileInfo(saveFilePath))
            Dim ws As ExcelWorksheet = package.Workbook.Worksheets.Add("Failed_Residents")

            For col As Integer = 0 To originalDataTable.Columns.Count - 1
                ws.Cells(1, col + 1).Value = originalDataTable.Columns(col).ColumnName
                ws.Cells(1, col + 1).Style.Font.Bold = True
            Next
            Dim errorColIdx As Integer = originalDataTable.Columns.Count + 1
            ws.Cells(1, errorColIdx).Value = "ErrorReason"
            ws.Cells(1, errorColIdx).Style.Font.Bold = True
            ws.Cells(1, errorColIdx).Style.Font.Color.SetColor(System.Drawing.Color.Red)

            Dim outRow As Integer = 2
            For Each item In failedItems
                Dim originalIndex As Integer = item.RowNumber - 2
                If originalIndex >= 0 AndAlso originalIndex < originalDataTable.Rows.Count Then
                    Dim rowData = originalDataTable.Rows(originalIndex)
                    For col As Integer = 0 To originalDataTable.Columns.Count - 1
                        ws.Cells(outRow, col + 1).Value = rowData(col).ToString()
                    Next
                    ws.Cells(outRow, errorColIdx).Value = item.Message
                    outRow += 1
                End If
            Next

            ws.Cells(ws.Dimension.Address).AutoFitColumns()
            package.Save()
        End Using
    End Sub

End Class

