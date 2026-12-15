Imports System.Data
Imports System.IO
Imports System.Text
Imports MySql.Data.MySqlClient
Imports OfficeOpenXml

Public Class HouseholdImportLogic

    Shared Sub New()
        ' Configure EPPlus for Non-Commercial government/LGU usage
        Try
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial
        Catch ex As Exception
            Debug.WriteLine("EPPlus LicenseContext init error: " & ex.Message)
        End Try
    End Sub

    Public Class ImportResultItem
        Public Property RowNumber As Integer
        Public Property AddressSummary As String
        Public Property Status As String ' "Success", "Skipped", "Failed"
        Public Property Message As String

        Public Sub New(rowNum As Integer, addrSummary As String, stat As String, msg As String)
            RowNumber = rowNum
            AddressSummary = addrSummary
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
        "StreetName",
        "HouseNumber",
        "BlockNumber",
        "LotNumber",
        "PhaseNumber",
        "AreaNumber"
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
        Dim dt As New DataTable("HouseholdImport")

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

                ' Read Header
                Dim colMap As New Dictionary(Of Integer, String)()
                For col As Integer = startCol To endCol
                    Dim headerVal As String = If(worksheet.Cells(startRow, col).Value?.ToString()?.Trim(), $"Col{col}")
                    If Not dt.Columns.Contains(headerVal) Then
                        dt.Columns.Add(headerVal, GetType(String))
                        colMap(col) = headerVal
                    Else
                        ' Handle duplicate column names
                        Dim uniqueName As String = $"{headerVal}_{col}"
                        dt.Columns.Add(uniqueName, GetType(String))
                        colMap(col) = uniqueName
                    End If
                Next

                ' Read Rows
                For row As Integer = startRow + 1 To endRow
                    Dim newRow As DataRow = dt.NewRow()
                    Dim hasData As Boolean = False

                    For col As Integer = startCol To endCol
                        If colMap.ContainsKey(col) Then
                            Dim cellVal As Object = worksheet.Cells(row, col).Value
                            Dim textVal As String = If(cellVal IsNot Nothing, cellVal.ToString().Trim(), "")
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
        Dim dt As New DataTable("HouseholdImport")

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

    ''' <summary>
    ''' Executes the per-row transaction import of households.
    ''' </summary>
    Public Function ImportHouseholds(dt As DataTable, progressCallback As Action(Of Integer, Integer)) As ImportSummary
        Dim summary As New ImportSummary()
        summary.TotalRows = dt.Rows.Count

        If summary.TotalRows = 0 Then
            Return summary
        End If

        ' Track households created within this exact import session to prevent duplicate processing of duplicate rows in file
        Dim processedInBatch As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)

        For i As Integer = 0 To dt.Rows.Count - 1
            Dim row As DataRow = dt.Rows(i)
            Dim rowNum As Integer = i + 2 ' Row 1 is header in Excel

            Dim street As String = GetFieldValue(row, "StreetName", "Street Name", "Street_Name", "Street", "Subdivision", "Purok")
            Dim houseNum As String = GetFieldValue(row, "HouseNumber", "House Number", "House_Number")
            Dim blockNum As String = GetFieldValue(row, "BlockNumber", "Block Number", "Block_Number", "Block")
            Dim lotNum As String = GetFieldValue(row, "LotNumber", "Lot Number", "Lot_Number", "Lot")
            Dim phaseNum As String = GetFieldValue(row, "PhaseNumber", "Phase Number", "Phase_Number", "Phase")
            Dim areaNum As String = GetFieldValue(row, "AreaNumber", "Area Number", "Area_Number", "Area")

            Dim addrSummary As String = StreetNameLogic.FormatAddress(street, houseNum, blockNum, lotNum, phaseNum, areaNum)
            If String.IsNullOrWhiteSpace(addrSummary) Then addrSummary = "BLANK"

            ' Field validation: Only StreetName is strictly required
            If String.IsNullOrWhiteSpace(street) Then
                summary.FailedCount += 1
                summary.Details.Add(New ImportResultItem(rowNum, "BLANK", "Failed", "StreetName is required and cannot be blank."))
                If progressCallback IsNot Nothing Then progressCallback(i + 1, summary.TotalRows)
                Continue For
            End If

            ' Normalized key across all 6 fields to detect batch duplicates
            Dim addressKey As String = String.Join("|", New String() {
                street.Trim().ToLowerInvariant(),
                houseNum.Trim().ToLowerInvariant(),
                blockNum.Trim().ToLowerInvariant(),
                lotNum.Trim().ToLowerInvariant(),
                phaseNum.Trim().ToLowerInvariant(),
                areaNum.Trim().ToLowerInvariant()
            })

            If processedInBatch.ContainsKey(addressKey) Then
                summary.SkippedCount += 1
                summary.Details.Add(New ImportResultItem(rowNum, addrSummary, "Skipped", $"Duplicate in import file. Already created in this batch (Household ID: {processedInBatch(addressKey)})."))
                If progressCallback IsNot Nothing Then progressCallback(i + 1, summary.TotalRows)
                Continue For
            End If

            ' Database insertion with per-row transaction
            Dim connection As MySqlConnection = Nothing
            Dim transaction As MySqlTransaction = Nothing

            Try
                connection = ConnectDB_Module.GetDatabaseConnection()
                If connection Is Nothing Then
                    Throw New Exception("Unable to establish database connection.")
                End If

                transaction = connection.BeginTransaction()

                ' Check if active household with identical 6-field address already exists in DB
                Dim existingHhId As Integer = 0
                Dim checkSql As String =
                    "SELECT h.HouseholdID FROM household h " &
                    "INNER JOIN address a ON h.AddressID = a.AddressID " &
                    "WHERE IFNULL(h.Is_Archived, 0) = 0 " &
                    "AND LOWER(TRIM(IFNULL(a.StreetName, ''))) = @Street " &
                    "AND LOWER(TRIM(IFNULL(a.HouseNumber, ''))) = @House " &
                    "AND LOWER(TRIM(IFNULL(a.BlockNumber, ''))) = @Block " &
                    "AND LOWER(TRIM(IFNULL(a.LotNumber, ''))) = @Lot " &
                    "AND LOWER(TRIM(IFNULL(a.PhaseNumber, ''))) = @Phase " &
                    "AND LOWER(TRIM(IFNULL(a.AreaNumber, ''))) = @Area LIMIT 1"

                Using checkCmd As New MySqlCommand(checkSql, connection, transaction)
                    checkCmd.Parameters.AddWithValue("@Street", street.Trim().ToLowerInvariant())
                    checkCmd.Parameters.AddWithValue("@House", houseNum.Trim().ToLowerInvariant())
                    checkCmd.Parameters.AddWithValue("@Block", blockNum.Trim().ToLowerInvariant())
                    checkCmd.Parameters.AddWithValue("@Lot", lotNum.Trim().ToLowerInvariant())
                    checkCmd.Parameters.AddWithValue("@Phase", phaseNum.Trim().ToLowerInvariant())
                    checkCmd.Parameters.AddWithValue("@Area", areaNum.Trim().ToLowerInvariant())
                    Dim obj = checkCmd.ExecuteScalar()
                    If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then
                        existingHhId = Convert.ToInt32(obj)
                    End If
                End Using

                If existingHhId > 0 Then
                    transaction.Rollback()
                    processedInBatch(addressKey) = existingHhId
                    summary.SkippedCount += 1
                    summary.Details.Add(New ImportResultItem(rowNum, addrSummary, "Skipped", $"Household already exists in database (Household ID: {existingHhId})."))
                    If progressCallback IsNot Nothing Then progressCallback(i + 1, summary.TotalRows)
                    Continue For
                End If

                ' Auto-register street name in streetnames lookup table if new
                StreetNameLogic.EnsureStreetNameExists(street.Trim(), connection, transaction)

                ' 1. Insert into address table
                Dim addressSql As String =
                    "INSERT INTO address (HouseNumber, BlockNumber, LotNumber, PhaseNumber, AreaNumber, StreetName) " &
                    "VALUES (@HouseNumber, @BlockNumber, @LotNumber, @PhaseNumber, @AreaNumber, @StreetName)"

                Dim addressId As Long = 0
                Using addrCmd As New MySqlCommand(addressSql, connection, transaction)
                    addrCmd.Parameters.AddWithValue("@HouseNumber", If(String.IsNullOrWhiteSpace(houseNum), DBNull.Value, CObj(houseNum.Trim())))
                    addrCmd.Parameters.AddWithValue("@BlockNumber", If(String.IsNullOrWhiteSpace(blockNum), DBNull.Value, CObj(blockNum.Trim())))
                    addrCmd.Parameters.AddWithValue("@LotNumber", If(String.IsNullOrWhiteSpace(lotNum), DBNull.Value, CObj(lotNum.Trim())))
                    addrCmd.Parameters.AddWithValue("@PhaseNumber", If(String.IsNullOrWhiteSpace(phaseNum), DBNull.Value, CObj(phaseNum.Trim())))
                    addrCmd.Parameters.AddWithValue("@AreaNumber", If(String.IsNullOrWhiteSpace(areaNum), DBNull.Value, CObj(areaNum.Trim())))
                    addrCmd.Parameters.AddWithValue("@StreetName", street.Trim())
                    addrCmd.ExecuteNonQuery()
                    addressId = addrCmd.LastInsertedId
                End Using

                ' 2. Insert into household table
                Dim householdSql As String =
                    "INSERT INTO household (AddressID, Is_Archived, DateRegistered) " &
                    "VALUES (@AddressID, 0, NOW())"

                Dim newHouseholdId As Long = 0
                Using hhCmd As New MySqlCommand(householdSql, connection, transaction)
                    hhCmd.Parameters.AddWithValue("@AddressID", addressId)
                    hhCmd.ExecuteNonQuery()
                    newHouseholdId = hhCmd.LastInsertedId
                End Using

                ' 3. Log Audit Trail
                GlobalAuditLogger.Log("HouseholdImport_Form", "IMPORT HOUSEHOLD",
                    $"Imported Household (ID: {newHouseholdId}, Address: {addrSummary})",
                    connection, transaction)

                transaction.Commit()

                processedInBatch(addressKey) = CInt(newHouseholdId)
                summary.SuccessCount += 1
                summary.Details.Add(New ImportResultItem(rowNum, addrSummary, "Success", $"Created successfully (Household ID: {newHouseholdId})."))

            Catch ex As Exception
                If transaction IsNot Nothing Then
                    Try : transaction.Rollback() : Catch : End Try
                End If
                summary.FailedCount += 1
                summary.Details.Add(New ImportResultItem(rowNum, addrSummary, "Failed", ex.Message))
            Finally
                If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                    connection.Close()
                End If
            End Try

            If progressCallback IsNot Nothing Then
                progressCallback(i + 1, summary.TotalRows)
            End If
        Next

        Return summary
    End Function

    ''' <summary>
    ''' Generates the official blank Excel template for Household Import with headers and sample row.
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
            Dim ws As ExcelWorksheet = package.Workbook.Worksheets.Add("Household_Template")

            ' Header Styling
            For col As Integer = 0 To TemplateHeaders.Length - 1
                ws.Cells(1, col + 1).Value = TemplateHeaders(col)
                ws.Cells(1, col + 1).Style.Font.Bold = True
                ws.Cells(1, col + 1).Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid
                ws.Cells(1, col + 1).Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(159, 190, 168))
                ws.Cells(1, col + 1).Style.Font.Color.SetColor(System.Drawing.Color.Black)
            Next

            ' Sample Row 1
            ws.Cells(2, 1).Value = "Area 1 Sta. Cecilia"
            ws.Cells(2, 2).Value = "12"
            ws.Cells(2, 3).Value = "3"
            ws.Cells(2, 4).Value = "5"
            ws.Cells(2, 5).Value = "1"
            ws.Cells(2, 6).Value = "1"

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
            Dim ws As ExcelWorksheet = package.Workbook.Worksheets.Add("Failed_Households")

            ' Write Original Headers + Error Reason Column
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

