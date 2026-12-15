Imports System.Data
Imports System.Drawing.Printing
Imports System.IO
Imports System.Text
Imports OfficeOpenXml
Imports OfficeOpenXml.Style

''' <summary>
''' Handles Print, Print Preview, Excel (.xlsx via EPPlus), and Word (.doc) export
''' for selected beneficiaries of an Ayuda program.
''' Columns: No. | Full Name | Address | Contact Number | Signature
''' </summary>
Public Class AyudaBeneficiaryExportHelper

    Private Class PrintState
        Public Property Title As String
        Public Property MetaLine1 As String
        Public Property MetaLine2 As String
        Public Property Rows As DataTable
        Public Property RowCursor As Integer = 0
        Public Property PageNumber As Integer = 1
    End Class

    Public Shared Sub ShowExportDialog(owner As IWin32Window,
                                       programTitle As String,
                                       giver As String,
                                       assistanceType As String,
                                       provision As String,
                                       startDate As Date,
                                       endDate As Date,
                                       beneficiariesDt As DataTable)
        If beneficiariesDt Is Nothing OrElse beneficiariesDt.Rows.Count = 0 Then
            MsgBox("No beneficiaries selected to print or export.", MsgBoxStyle.Information, "No Beneficiaries")
            Return
        End If

        Using dlg As New Form()
            dlg.Text = "Print / Export Selected Beneficiaries"
            dlg.Size = New Size(500, 290)
            dlg.StartPosition = FormStartPosition.CenterParent
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog
            dlg.MaximizeBox = False
            dlg.MinimizeBox = False
            dlg.BackColor = Color.White

            Dim lblHeader As New Label() With {
                .Text = $"Program: {If(String.IsNullOrWhiteSpace(programTitle), "Ayuda Program", programTitle)}",
                .Font = New Font("Arial", 11.5F, FontStyle.Bold),
                .Location = New Point(20, 18),
                .Size = New Size(444, 24),
                .AutoEllipsis = True
            }
            Dim lblSub As New Label() With {
                .Text = $"Selected Beneficiaries: {beneficiariesDt.Rows.Count}   |   Distribution: {startDate:MMM dd, yyyy} - {endDate:MMM dd, yyyy}",
                .Font = New Font("Arial", 9.5F, FontStyle.Regular),
                .ForeColor = Color.FromArgb(75, 85, 99),
                .Location = New Point(20, 46),
                .Size = New Size(444, 20)
            }
            Dim lblPrompt As New Label() With {
                .Text = "Choose how you would like to print or save the Beneficiary List:",
                .Font = New Font("Arial", 10.0F, FontStyle.Bold),
                .Location = New Point(20, 80),
                .AutoSize = True
            }

            Dim btnPrintPreview As New Button() With {
                .Text = "Print Preview / Direct Print",
                .BackColor = Color.FromArgb(60, 137, 66),
                .ForeColor = Color.White,
                .FlatStyle = FlatStyle.Flat,
                .Font = New Font("Arial", 10.0F, FontStyle.Bold),
                .Location = New Point(20, 114),
                .Size = New Size(444, 38),
                .Cursor = Cursors.Hand
            }
            Dim btnExcel As New Button() With {
                .Text = "Export to Excel (.xlsx)",
                .BackColor = Color.FromArgb(22, 101, 52),
                .ForeColor = Color.White,
                .FlatStyle = FlatStyle.Flat,
                .Font = New Font("Arial", 10.0F, FontStyle.Bold),
                .Location = New Point(20, 160),
                .Size = New Size(216, 38),
                .Cursor = Cursors.Hand
            }
            Dim btnWord As New Button() With {
                .Text = "Export to Word (.doc)",
                .BackColor = Color.FromArgb(37, 99, 235),
                .ForeColor = Color.White,
                .FlatStyle = FlatStyle.Flat,
                .Font = New Font("Arial", 10.0F, FontStyle.Bold),
                .Location = New Point(248, 160),
                .Size = New Size(216, 38),
                .Cursor = Cursors.Hand
            }
            Dim btnClose As New Button() With {
                .Text = "Close",
                .DialogResult = DialogResult.Cancel,
                .BackColor = Color.FromArgb(229, 231, 235),
                .FlatStyle = FlatStyle.Flat,
                .Font = New Font("Arial", 9.5F, FontStyle.Bold),
                .Location = New Point(354, 210),
                .Size = New Size(110, 32)
            }

            AddHandler btnPrintPreview.Click, Sub()
                                                  PrintBeneficiaries(owner, programTitle, giver, assistanceType, provision, startDate, endDate, beneficiariesDt)
                                              End Sub
            AddHandler btnExcel.Click, Sub()
                                           Using sfd As New SaveFileDialog()
                                               sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx"
                                               sfd.FileName = BuildSafeFileName(programTitle, "Beneficiaries") & ".xlsx"
                                               If sfd.ShowDialog(dlg) = DialogResult.OK Then
                                                   If ExportToExcel(sfd.FileName, programTitle, giver, assistanceType, provision, startDate, endDate, beneficiariesDt) Then
                                                       MsgBox("Beneficiary list exported to Excel:" & vbCrLf & sfd.FileName, MsgBoxStyle.Information, "Export Complete")
                                                   End If
                                               End If
                                           End Using
                                       End Sub
            AddHandler btnWord.Click, Sub()
                                          Using sfd As New SaveFileDialog()
                                              sfd.Filter = "Word Document (*.doc)|*.doc"
                                              sfd.FileName = BuildSafeFileName(programTitle, "Beneficiaries") & ".doc"
                                              If sfd.ShowDialog(dlg) = DialogResult.OK Then
                                                  If ExportToWord(sfd.FileName, programTitle, giver, assistanceType, provision, startDate, endDate, beneficiariesDt) Then
                                                      MsgBox("Beneficiary list exported to Word:" & vbCrLf & sfd.FileName, MsgBoxStyle.Information, "Export Complete")
                                                  End If
                                              End If
                                          End Using
                                      End Sub

            dlg.Controls.AddRange({lblHeader, lblSub, lblPrompt, btnPrintPreview, btnExcel, btnWord, btnClose})
            dlg.CancelButton = btnClose
            dlg.ShowDialog(owner)
        End Using
    End Sub

    Public Shared Function ExportToExcel(filePath As String,
                                         programTitle As String,
                                         giver As String,
                                         assistanceType As String,
                                         provision As String,
                                         startDate As Date,
                                         endDate As Date,
                                         beneficiariesDt As DataTable) As Boolean
        Try
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial
            Dim fi As New FileInfo(filePath)
            If fi.Exists Then fi.Delete()

            Using package As New ExcelPackage(fi)
                Dim ws = package.Workbook.Worksheets.Add("Beneficiaries")

                ws.Cells(1, 1).Value = "BARANGAY MALY - AYUDA BENEFICIARY LIST"
                ws.Cells(1, 1, 1, 5).Merge = True
                ws.Cells(1, 1).Style.Font.Bold = True
                ws.Cells(1, 1).Style.Font.Size = 14
                ws.Cells(1, 1).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center

                ws.Cells(2, 1).Value = $"Program: {programTitle}  |  Giver: {giver}  |  Type: {assistanceType}  |  Provision: {provision}"
                ws.Cells(2, 1, 2, 5).Merge = True
                ws.Cells(2, 1).Style.Font.Bold = True

                ws.Cells(3, 1).Value = $"Distribution Schedule: {startDate:MMM dd, yyyy} to {endDate:MMM dd, yyyy}   |   Total Selected: {beneficiariesDt.Rows.Count}"
                ws.Cells(3, 1, 3, 5).Merge = True

                Dim headerRow As Integer = 5
                Dim headers As String() = {"No.", "Full Name (LN, FN MN)", "Address", "Contact Number", "Signature"}
                For col As Integer = 0 To headers.Length - 1
                    Dim cell = ws.Cells(headerRow, col + 1)
                    cell.Value = headers(col)
                    cell.Style.Font.Bold = True
                    cell.Style.Font.Color.SetColor(Color.White)
                    cell.Style.Fill.PatternType = ExcelFillStyle.Solid
                    cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(60, 137, 66))
                    cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                    cell.Style.Border.BorderAround(ExcelBorderStyle.Thin)
                Next

                Dim rowIdx As Integer = headerRow + 1
                Dim num As Integer = 1
                For Each row As DataRow In beneficiariesDt.Rows
                    Dim fullNameVal As String = If(IsDBNull(row("FullName")), "", row("FullName").ToString())
                    Dim addrVal As String = If(IsDBNull(row("Address")), "", row("Address").ToString())
                    Dim contactVal As String = If(IsDBNull(row("ContactNumber")), "", row("ContactNumber").ToString())

                    ws.Cells(rowIdx, 1).Value = num
                    ws.Cells(rowIdx, 2).Value = fullNameVal
                    ws.Cells(rowIdx, 3).Value = addrVal
                    ws.Cells(rowIdx, 4).Value = contactVal
                    ws.Cells(rowIdx, 5).Value = ""

                    ws.Cells(rowIdx, 1).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                    ws.Cells(rowIdx, 2).Style.WrapText = True
                    ws.Cells(rowIdx, 3).Style.WrapText = True
                    For c As Integer = 1 To 5
                        ws.Cells(rowIdx, c).Style.VerticalAlignment = ExcelVerticalAlignment.Center
                        ws.Cells(rowIdx, c).Style.Border.BorderAround(ExcelBorderStyle.Thin)
                    Next
                    Dim lines As Integer = Math.Max(1, CInt(Math.Ceiling(Math.Max(addrVal.Length / 42.0, fullNameVal.Length / 30.0))))
                    ws.Row(rowIdx).Height = Math.Max(24, lines * 18)
                    rowIdx += 1
                    num += 1
                Next

                ws.Column(1).Width = 8
                ws.Column(2).Width = 34
                ws.Column(3).Width = 46
                ws.Column(4).Width = 18
                ws.Column(5).Width = 22
                ws.PrinterSettings.Orientation = eOrientation.Landscape

                package.Save()
            End Using
            Return True
        Catch ex As Exception
            MsgBox("Error exporting Excel file: " & ex.Message, MsgBoxStyle.Critical, "Export Error")
            Return False
        End Try
    End Function

    Public Shared Function ExportToWord(filePath As String,
                                        programTitle As String,
                                        giver As String,
                                        assistanceType As String,
                                        provision As String,
                                        startDate As Date,
                                        endDate As Date,
                                        beneficiariesDt As DataTable) As Boolean
        Try
            Dim sb As New StringBuilder()
            sb.AppendLine("<html><head><meta charset='utf-8'><style>")
            sb.AppendLine("body{font-family:Arial,sans-serif;font-size:11pt;color:#111;margin:24px;}")
            sb.AppendLine("h2{text-align:center;margin:0 0 4px 0;color:#1b4332;}")
            sb.AppendLine(".meta{text-align:center;font-size:10pt;margin-bottom:14px;}")
            sb.AppendLine("table{width:100%;border-collapse:collapse;margin-top:8px;}")
            sb.AppendLine("th{background:#3c8942;color:#fff;padding:8px;border:1px solid #333;text-align:left;}")
            sb.AppendLine("td{padding:9px 8px;border:1px solid #444;}")
            sb.AppendLine("</style></head><body>")
            sb.AppendLine("<h2>BARANGAY MALY — AYUDA BENEFICIARY LIST</h2>")
            sb.AppendLine($"<div class='meta'><strong>Program:</strong> {System.Net.WebUtility.HtmlEncode(programTitle)} &nbsp;|&nbsp; <strong>Giver:</strong> {System.Net.WebUtility.HtmlEncode(giver)} &nbsp;|&nbsp; <strong>Type:</strong> {System.Net.WebUtility.HtmlEncode(assistanceType)}<br/>")
            sb.AppendLine($"<strong>Provision:</strong> {System.Net.WebUtility.HtmlEncode(provision)} &nbsp;|&nbsp; <strong>Schedule:</strong> {startDate:MMM dd, yyyy} - {endDate:MMM dd, yyyy} &nbsp;|&nbsp; <strong>Total Beneficiaries:</strong> {beneficiariesDt.Rows.Count}</div>")
            sb.AppendLine("<table><thead><tr><th style='width:5%;text-align:center;'>No.</th><th style='width:27%;'>Full Name</th><th style='width:36%;'>Address</th><th style='width:14%;'>Contact Number</th><th style='width:18%;'>Signature</th></tr></thead><tbody>")

            Dim num As Integer = 1
            For Each row As DataRow In beneficiariesDt.Rows
                Dim fn = System.Net.WebUtility.HtmlEncode(If(IsDBNull(row("FullName")), "", row("FullName").ToString()))
                Dim addr = System.Net.WebUtility.HtmlEncode(If(IsDBNull(row("Address")), "", row("Address").ToString()))
                Dim contact = System.Net.WebUtility.HtmlEncode(If(IsDBNull(row("ContactNumber")), "", row("ContactNumber").ToString()))
                sb.AppendLine($"<tr><td style='text-align:center;'>{num}</td><td>{fn}</td><td>{addr}</td><td>{contact}</td><td>&nbsp;</td></tr>")
                num += 1
            Next
            sb.AppendLine("</tbody></table></body></html>")

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8)
            Return True
        Catch ex As Exception
            MsgBox("Error exporting Word document: " & ex.Message, MsgBoxStyle.Critical, "Export Error")
            Return False
        End Try
    End Function

    Public Shared Sub PrintBeneficiaries(owner As IWin32Window,
                                          programTitle As String,
                                          giver As String,
                                          assistanceType As String,
                                          provision As String,
                                          startDate As Date,
                                          endDate As Date,
                                          beneficiariesDt As DataTable)
        Try
            Dim state As New PrintState With {
                .Title = "BARANGAY MALY - AYUDA BENEFICIARY LIST",
                .MetaLine1 = $"Program: {programTitle}   |   Giver: {giver}   |   Type: {assistanceType}   |   Provision: {provision}",
                .MetaLine2 = $"Distribution: {startDate:MMM dd, yyyy} to {endDate:MMM dd, yyyy}   |   Total Selected: {beneficiariesDt.Rows.Count}",
                .Rows = beneficiariesDt
            }

            Using doc As New PrintDocument()
                doc.DocumentName = BuildSafeFileName(programTitle, "Beneficiaries")
                doc.DefaultPageSettings.Landscape = True

                AddHandler doc.BeginPrint, Sub()
                                               state.RowCursor = 0
                                               state.PageNumber = 1
                                           End Sub

                AddHandler doc.PrintPage, Sub(s, e)
                                              Dim g = e.Graphics
                                              Dim left As Integer = e.MarginBounds.Left
                                              Dim top As Integer = e.MarginBounds.Top
                                              Dim width As Integer = e.MarginBounds.Width
                                              Dim y As Integer = top

                                              Using fTitle As New Font("Arial", 14.0F, FontStyle.Bold),
                                                    fMeta As New Font("Arial", 9.5F, FontStyle.Regular),
                                                    fHead As New Font("Arial", 9.5F, FontStyle.Bold),
                                                    fCell As New Font("Arial", 9.5F, FontStyle.Regular),
                                                    sfCenter As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center},
                                                    sfWrapLeft As New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center, .Trimming = StringTrimming.Word}

                                                  g.DrawString(state.Title, fTitle, Brushes.Black, New RectangleF(left, y, width, 24), sfCenter)
                                                  y += 26
                                                  g.DrawString(state.MetaLine1, fMeta, Brushes.Black, New RectangleF(left, y, width, 18), sfCenter)
                                                  y += 18
                                                  g.DrawString(state.MetaLine2, fMeta, Brushes.Black, New RectangleF(left, y, width, 18), sfCenter)
                                                  y += 24

                                                  Dim wNo As Integer = CInt(width * 0.05)
                                                  Dim wName As Integer = CInt(width * 0.25)
                                                  Dim wAddr As Integer = CInt(width * 0.39)
                                                  Dim wContact As Integer = CInt(width * 0.14)
                                                  Dim wSig As Integer = width - wNo - wName - wAddr - wContact

                                                  Dim colX As Integer() = {left, left + wNo, left + wNo + wName, left + wNo + wName + wAddr, left + wNo + wName + wAddr + wContact}
                                                  Dim colW As Integer() = {wNo, wName, wAddr, wContact, wSig}
                                                  Dim hdrs As String() = {"No.", "Full Name", "Address", "Contact Number", "Signature"}

                                                  Dim headerH As Integer = 28
                                                  Using hdrBrush As New SolidBrush(Color.FromArgb(60, 137, 66))
                                                      For i As Integer = 0 To 4
                                                          Dim rect As New Rectangle(colX(i), y, colW(i), headerH)
                                                          g.FillRectangle(hdrBrush, rect)
                                                          g.DrawRectangle(Pens.Black, rect)
                                                          g.DrawString(hdrs(i), fHead, Brushes.White, rect, sfCenter)
                                                      Next
                                                  End Using
                                                  y += headerH

                                                  While state.RowCursor < state.Rows.Rows.Count
                                                      Dim r = state.Rows.Rows(state.RowCursor)
                                                      Dim vals As String() = {
                                                          (state.RowCursor + 1).ToString(),
                                                          If(IsDBNull(r("FullName")), "", r("FullName").ToString()),
                                                          If(IsDBNull(r("Address")), "", r("Address").ToString()),
                                                          If(IsDBNull(r("ContactNumber")), "", r("ContactNumber").ToString()),
                                                          ""
                                                      }

                                                      Dim dynRowH As Integer = MeasureBeneficiaryRowHeight(g, fCell, vals(1), colW(1), vals(2), colW(2), sfWrapLeft)

                                                      If y + dynRowH > e.MarginBounds.Bottom - 20 Then
                                                          e.HasMorePages = True
                                                          state.PageNumber += 1
                                                          Return
                                                      End If

                                                      For i As Integer = 0 To 4
                                                          Dim rect As New Rectangle(colX(i), y, colW(i), dynRowH)
                                                          g.DrawRectangle(Pens.Gray, rect)
                                                          Dim textRect As New RectangleF(colX(i) + 4, y + 3, colW(i) - 8, dynRowH - 6)
                                                          g.DrawString(vals(i), fCell, Brushes.Black, textRect, If(i = 0, sfCenter, sfWrapLeft))
                                                      Next
                                                      y += dynRowH
                                                      state.RowCursor += 1
                                                  End While

                                                  g.DrawString($"Page {state.PageNumber}", fMeta, Brushes.DimGray, New RectangleF(left, e.MarginBounds.Bottom - 16, width, 16), sfCenter)
                                                  e.HasMorePages = False
                                              End Using
                                          End Sub

                Using preview As New PrintPreviewDialog()
                    preview.Document = doc
                    preview.WindowState = FormWindowState.Maximized
                    preview.ShowDialog(owner)
                End Using
            End Using
        Catch ex As Exception
            MsgBox("Error generating print preview: " & ex.Message, MsgBoxStyle.Critical, "Print Error")
        End Try
    End Sub

    Public Shared Function MeasureBeneficiaryRowHeight(g As Graphics,
                                                       fCell As Font,
                                                       fullName As String,
                                                       nameColWidth As Integer,
                                                       address As String,
                                                       addrColWidth As Integer,
                                                       Optional sf As StringFormat = Nothing) As Integer
        Dim ownsSf As Boolean = (sf Is Nothing)
        If ownsSf Then
            sf = New StringFormat() With {
                .Alignment = StringAlignment.Near,
                .LineAlignment = StringAlignment.Center,
                .Trimming = StringTrimming.Word
            }
        End If
        Try
            Dim nameSize = g.MeasureString(If(fullName, ""), fCell, Math.Max(40, nameColWidth - 10), sf)
            Dim addrSize = g.MeasureString(If(address, ""), fCell, Math.Max(40, addrColWidth - 10), sf)
            Return Math.Max(30, CInt(Math.Ceiling(Math.Max(nameSize.Height, addrSize.Height))) + 10)
        Finally
            If ownsSf Then sf.Dispose()
        End Try
    End Function

    Private Shared Function BuildSafeFileName(programTitle As String, suffix As String) As String
        Dim raw As String = If(String.IsNullOrWhiteSpace(programTitle), "Ayuda", programTitle.Trim()) & "_" & suffix
        For Each ch As Char In Path.GetInvalidFileNameChars()
            raw = raw.Replace(ch, "_"c)
        Next
        Return raw.Replace(" ", "_")
    End Function

End Class
