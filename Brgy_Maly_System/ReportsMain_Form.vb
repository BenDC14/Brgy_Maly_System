Imports System.Drawing.Drawing2D

Public Class ReportsMain_Form
    Private responsiveManager As ReportsMainResponsiveManager
    Private reportLogic As New ReportsMainLogic()

    Private currentReportData As DataTable = Nothing
    Private selectedReportTypeName As String = ""
    Private selectedReportSubTypeName As String = ""
    Private _suppressSubTypeEvent As Boolean = False

    ' ============================================================================
    ' FORM LOAD
    ' ============================================================================

    Private Sub ReportsMain_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ApplyGradient(FillPanel, "#EDFFE9", "#FFFFFF")

            RoundButtonCorners(btnNewReportType, 20)
            RoundButtonCorners(btnSearch, 20)
            RoundButtonCorners(btnGenerate, 20)
            RoundButtonCorners(btnViewGeneratedReports, 20)

            responsiveManager = New ReportsMainResponsiveManager(Me)
            responsiveManager.Initialize()

            ConfigureDataGridView()
            ConfigureComboBoxes()
            LoadReportTypes()

            ' Default date range: Jan 1 2020 to today
            ' This ensures existing records (DateRegistered set by ALTER TABLE) are visible
            dtpFrom.Value = New DateTime(2020, 1, 1)
            dtpLatest.Value = Date.Today

            ApplyPermissions()

        Catch ex As Exception
            MsgBox("Error loading reports form: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub ApplyPermissions()
        ' Add New Report Type — CanAdd on ReportsMain_Form
        btnNewReportType.Visible = LogInForm.CanAdd("ReportsMain_Form")
        ' Generate & export report — CanEdit on ReportsMain_Form
        btnGenerate.Visible = LogInForm.CanEdit("ReportsMain_Form")
        ' View Generated Reports — CanView on ViewGeneratedReports_Form
        btnViewGeneratedReports.Visible = LogInForm.CanView("ViewGeneratedReports_Form")
    End Sub

    ' ============================================================================
    ' COMBO BOX SETUP
    ' ============================================================================

    Private Sub ConfigureComboBoxes()
        cbReportType.DropDownStyle = ComboBoxStyle.DropDownList
        cbReportSubType.DropDownStyle = ComboBoxStyle.DropDownList
        cbDownloadType.DropDownStyle = ComboBoxStyle.DropDownList

        cbDownloadType.Items.Clear()
        cbDownloadType.Items.Add("Excel")
        cbDownloadType.Items.Add("Word")
        cbDownloadType.SelectedIndex = 0
    End Sub

    Private Sub LoadReportTypes()
        Try
            cbReportType.DataSource = Nothing
            cbReportType.Items.Clear()
            cbReportType.DisplayMember = ""
            cbReportType.ValueMember = ""

            Dim dt As DataTable = reportLogic.GetReportTypes()

            If dt IsNot Nothing AndAlso dt.Columns.Contains("ReportTypeName") Then
                cbReportType.DataSource = dt
                cbReportType.DisplayMember = "ReportTypeName"
                cbReportType.ValueMember = "ReportTypeId"
                cbReportType.SelectedIndex = -1
            End If

            _suppressSubTypeEvent = True
            cbReportSubType.DataSource = Nothing
            cbReportSubType.Items.Clear()
            cbReportSubType.DisplayMember = ""
            cbReportSubType.ValueMember = ""
            _suppressSubTypeEvent = False

        Catch ex As Exception
            MsgBox("Error loading report types: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    ' ============================================================================
    ' COMBO BOX EVENTS — cascade + auto-load
    ' ============================================================================

    Private Sub cbReportType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbReportType.SelectedIndexChanged
        Try
            _suppressSubTypeEvent = True
            cbReportSubType.DataSource = Nothing
            cbReportSubType.Items.Clear()
            cbReportSubType.DisplayMember = ""
            cbReportSubType.ValueMember = ""
            _suppressSubTypeEvent = False

            currentReportData = Nothing
            dgvReports.DataSource = Nothing

            If cbReportType.SelectedIndex < 0 OrElse cbReportType.SelectedValue Is Nothing Then Return
            If TypeOf cbReportType.SelectedValue Is DataRowView Then Return

            Dim reportTypeId As Integer = CInt(cbReportType.SelectedValue)
            Dim dt As DataTable = reportLogic.GetReportSubTypes(reportTypeId)

            If dt IsNot Nothing AndAlso dt.Columns.Contains("ReportSubTypeName") Then
                _suppressSubTypeEvent = True
                cbReportSubType.DataSource = dt
                cbReportSubType.DisplayMember = "ReportSubTypeName"
                cbReportSubType.ValueMember = "ReportsSubTypeId"
                cbReportSubType.SelectedIndex = -1
                _suppressSubTypeEvent = False
            End If

        Catch ex As Exception
            Debug.WriteLine("cbReportType_SelectedIndexChanged Error: " & ex.Message)
        End Try
    End Sub

    Private Sub cbReportSubType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbReportSubType.SelectedIndexChanged
        If _suppressSubTypeEvent Then Return
        If cbReportSubType.SelectedIndex < 0 OrElse cbReportSubType.SelectedValue Is Nothing Then Return
        If TypeOf cbReportSubType.SelectedValue Is DataRowView Then Return

        ' Auto-load when sub-type is selected
        LoadPreviewData()
    End Sub

    ' ============================================================================
    ' DGV SETUP
    ' ============================================================================

    Private Sub ConfigureDataGridView()
        ' Use shared helper — sets AutoGenerateColumns=False, clears columns, applies styling
        DataGridViewHelper.ApplyStandardStyling(dgvReports)

        dgvReports.AllowUserToResizeRows = False
        dgvReports.EnableHeadersVisualStyles = False
        dgvReports.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvReports.MultiSelect = False
        dgvReports.ReadOnly = True

        With dgvReports
            .BackgroundColor = Color.White
            .BorderStyle = BorderStyle.None
            .GridColor = Color.FromArgb(220, 220, 220)
            .ColumnHeadersHeight = 40
            .RowTemplate.Height = 35
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            ' Fill mode only works properly when AutoGenerateColumns=False
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        End With
    End Sub

    ''' <summary>
    ''' Rebuilds DGV columns from the logic's column definitions for the selected sub-type.
    ''' Must be called BEFORE setting DataSource so AutoSizeColumnsMode=Fill is preserved.
    ''' </summary>
    Private Sub RebuildDgvColumns(subTypeName As String, typeName As String)
        dgvReports.DataSource = Nothing
        dgvReports.Columns.Clear()

        Dim colDefs As List(Of ReportsMainLogic.ReportColumn) =
            reportLogic.GetColumnDefinitions(subTypeName.ToLower().Trim(), typeName.ToLower().Trim())

        For Each col As ReportsMainLogic.ReportColumn In colDefs
            Dim tc As New DataGridViewTextBoxColumn With {
                .Name = col.Name,
                .HeaderText = col.Header,
                .DataPropertyName = col.Name,
                .ReadOnly = True,
                .FillWeight = col.FillWeight
            }
            tc.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
            dgvReports.Columns.Add(tc)
        Next
    End Sub

    ' ============================================================================
    ' LOAD PREVIEW DATA
    ' ============================================================================

    Private Sub LoadPreviewData()
        Try
            Dim validationError As String = ValidateSelections()
            If Not String.IsNullOrWhiteSpace(validationError) Then
                MsgBox(validationError, MsgBoxStyle.Information, "Validation")
                Return
            End If

            Dim reportTypeId As Integer = CInt(cbReportType.SelectedValue)
            Dim reportSubTypeId As Integer = CInt(cbReportSubType.SelectedValue)

            ' GetReportPreview fills selectedReportSubTypeName and selectedReportTypeName via ByRef
            currentReportData = reportLogic.GetReportPreview(
                reportTypeId,
                reportSubTypeId,
                dtpFrom.Value.Date,
                dtpLatest.Value.Date,
                txtSearch.Text.Trim(),
                selectedReportSubTypeName,
                selectedReportTypeName
            )

            ' MUST rebuild columns BEFORE binding DataSource
            ' so AutoSizeColumnsMode=Fill and DataPropertyName mapping work correctly
            RebuildDgvColumns(selectedReportSubTypeName, selectedReportTypeName)

            dgvReports.DataSource = currentReportData

            If currentReportData Is Nothing OrElse currentReportData.Rows.Count = 0 Then
                MsgBox("No records found for this report.", MsgBoxStyle.Information, "No Data")
            End If

        Catch ex As Exception
            MsgBox("Error loading report preview: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    ' ============================================================================
    ' SEARCH BUTTON
    ' ============================================================================

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadPreviewData()
    End Sub

    ' ============================================================================
    ' VALIDATION
    ' ============================================================================

    Private Function ValidateSelections() As String
        Dim hasReportType As Boolean =
            cbReportType.SelectedIndex >= 0 AndAlso
            cbReportType.SelectedValue IsNot Nothing AndAlso
            Not TypeOf cbReportType.SelectedValue Is DataRowView

        Dim hasReportSubType As Boolean =
            cbReportSubType.SelectedIndex >= 0 AndAlso
            cbReportSubType.SelectedValue IsNot Nothing AndAlso
            Not TypeOf cbReportSubType.SelectedValue Is DataRowView

        Return reportLogic.ValidateReportSelection(
            hasReportType,
            hasReportSubType,
            dtpFrom.Value.Date,
            dtpLatest.Value.Date
        )
    End Function

    ' ============================================================================
    ' GENERATE BUTTON — Word/Excel picker → HTML preview (same as AyudaAudit)
    ' ============================================================================

    Private Sub btnGenerate_Click(sender As Object, e As EventArgs) Handles btnGenerate.Click
        Try
            If Not LogInForm.CanEdit("ReportsMain_Form") Then
                MsgBox("You do not have permission to generate or export reports.", MsgBoxStyle.Exclamation, "Access Denied")
                Return
            End If

            ' Validate
            Dim validationError As String = ValidateSelections()
            If Not String.IsNullOrWhiteSpace(validationError) Then
                MsgBox(validationError, MsgBoxStyle.Information, "Validation")
                Return
            End If

            ' Make sure data is loaded
            If currentReportData Is Nothing OrElse currentReportData.Rows.Count = 0 Then
                LoadPreviewData()
            End If

            If currentReportData Is Nothing OrElse currentReportData.Rows.Count = 0 Then
                MsgBox("No records found for this report. Please adjust your filters.", MsgBoxStyle.Information, "No Data")
                Return
            End If

            ' Choose format
            Dim chosenFormat As String = ShowFormatChoiceDialog()
            If chosenFormat Is Nothing Then Return

            ' Snapshot DGV into headers + rows
            Dim headers As New List(Of String)()
            Dim rows As New List(Of List(Of String))()

            For Each col As DataGridViewColumn In dgvReports.Columns
                If col.Visible Then headers.Add(col.HeaderText)
            Next

            For Each row As DataGridViewRow In dgvReports.Rows
                If row.IsNewRow Then Continue For
                Dim rowData As New List(Of String)()
                For Each col As DataGridViewColumn In dgvReports.Columns
                    If col.Visible Then
                        Dim v = row.Cells(col.Index).Value
                        rowData.Add(If(v Is Nothing OrElse IsDBNull(v), "", v.ToString()))
                    End If
                Next
                rows.Add(rowData)
            Next

            selectedReportTypeName = cbReportType.Text
            selectedReportSubTypeName = cbReportSubType.Text

            ' Build HTML
            Dim htmlContent As String = reportLogic.BuildReportHtml(
                selectedReportTypeName,
                selectedReportSubTypeName,
                dtpFrom.Value.Date,
                dtpLatest.Value.Date,
                headers,
                rows
            )

            ' Write temp file
            Dim tempPath As String = IO.Path.Combine(
                IO.Path.GetTempPath(),
                "BrgyMalyReport_" & Format(Now, "HHmmss") & ".html")

            IO.File.WriteAllText(tempPath, htmlContent, System.Text.Encoding.UTF8)

            ' Show preview → if user saves
            Dim confirmed As Boolean = ShowPrintPreviewForm(tempPath, chosenFormat)

            If confirmed Then
                Dim filterLabel As String = If(chosenFormat = "XLS",
                                               "Excel Workbook (*.xls)|*.xls",
                                               "Word Document (*.doc)|*.doc")
                Using sfd As New SaveFileDialog()
                    sfd.Title = "Save Report"
                    sfd.Filter = filterLabel
                    sfd.FileName = "BrgyMalyReport_" & selectedReportSubTypeName.Replace(" ", "_") &
                                   "_" & Format(Now, "yyyyMMdd_HHmmss")

                    If sfd.ShowDialog() = DialogResult.OK Then
                        IO.File.WriteAllText(sfd.FileName, htmlContent, System.Text.Encoding.UTF8)

                        reportLogic.SaveGeneratedReport(
                            CInt(cbReportType.SelectedValue),
                            CInt(cbReportSubType.SelectedValue),
                            LogInForm.CurrentUserID,
                            IO.Path.GetFileName(sfd.FileName),
                            sfd.FileName,
                            chosenFormat
                        )

                        MsgBox("Report saved successfully!" & vbCrLf & sfd.FileName,
                               MsgBoxStyle.Information, "Export Complete")
                    End If
                End Using
            End If

            ' Cleanup temp
            Try
                If IO.File.Exists(tempPath) Then IO.File.Delete(tempPath)
            Catch
            End Try

        Catch ex As Exception
            MsgBox("Error generating report: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    ' ============================================================================
    ' SHOW FORMAT CHOICE DIALOG (Excel / Word)
    ' ============================================================================

    Private Function ShowFormatChoiceDialog() As String
        Dim result As String = Nothing

        Using dlg As New Form()
            dlg.Text = "Choose Export Format"
            dlg.Size = New System.Drawing.Size(420, 220)
            dlg.StartPosition = FormStartPosition.CenterParent
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog
            dlg.MaximizeBox = False
            dlg.MinimizeBox = False
            dlg.BackColor = Color.FromArgb(240, 255, 244)
            dlg.Font = New Font("Arial", 10)

            Dim lbl As New Label()
            lbl.Text = "Select the format you want to export the report in:"
            lbl.AutoSize = False
            lbl.Size = New System.Drawing.Size(380, 40)
            lbl.Location = New System.Drawing.Point(20, 18)
            lbl.Font = New Font("Arial", 10, FontStyle.Bold)
            lbl.ForeColor = Color.FromArgb(44, 95, 46)
            dlg.Controls.Add(lbl)

            Dim btnExcel As New Button()
            btnExcel.Text = "📊  Excel (.xls)"
            btnExcel.Size = New System.Drawing.Size(170, 60)
            btnExcel.Location = New System.Drawing.Point(20, 72)
            btnExcel.BackColor = Color.FromArgb(44, 95, 46)
            btnExcel.ForeColor = Color.White
            btnExcel.FlatStyle = FlatStyle.Flat
            btnExcel.FlatAppearance.BorderSize = 0
            btnExcel.Font = New Font("Arial", 11, FontStyle.Bold)
            btnExcel.Cursor = Cursors.Hand
            AddHandler btnExcel.Click, Sub(s, ev)
                                           result = "XLS"
                                           dlg.Close()
                                       End Sub
            dlg.Controls.Add(btnExcel)

            Dim btnWord As New Button()
            btnWord.Text = "📄  Word (.doc)"
            btnWord.Size = New System.Drawing.Size(170, 60)
            btnWord.Location = New System.Drawing.Point(210, 72)
            btnWord.BackColor = Color.FromArgb(26, 61, 143)
            btnWord.ForeColor = Color.White
            btnWord.FlatStyle = FlatStyle.Flat
            btnWord.FlatAppearance.BorderSize = 0
            btnWord.Font = New Font("Arial", 11, FontStyle.Bold)
            btnWord.Cursor = Cursors.Hand
            AddHandler btnWord.Click, Sub(s, ev)
                                          result = "DOC"
                                          dlg.Close()
                                      End Sub
            dlg.Controls.Add(btnWord)

            Dim lnkCancel As New LinkLabel()
            lnkCancel.Text = "Cancel"
            lnkCancel.AutoSize = True
            lnkCancel.Location = New System.Drawing.Point(180, 155)
            lnkCancel.Font = New Font("Arial", 9)
            lnkCancel.LinkColor = Color.FromArgb(44, 95, 46)
            AddHandler lnkCancel.LinkClicked, Sub(s, ev)
                                                  result = Nothing
                                                  dlg.Close()
                                              End Sub
            dlg.Controls.Add(lnkCancel)

            dlg.ShowDialog(Me)
        End Using

        Return result
    End Function

    ' ============================================================================
    ' SHOW HTML PREVIEW (same as AyudaAudit)
    ' ============================================================================

    Private Function ShowPrintPreviewForm(tempHtmlPath As String,
                                          formatLabel As String) As Boolean
        Dim userConfirmed As Boolean = False

        Using preview As New Form()
            preview.Text = "Print Preview — Barangay Maly Report  [" & formatLabel & "]"
            preview.WindowState = FormWindowState.Maximized
            preview.StartPosition = FormStartPosition.CenterScreen
            preview.BackColor = Color.FromArgb(240, 255, 244)
            preview.Font = New Font("Arial", 10)

            Dim toolbar As New Panel()
            toolbar.Height = 56
            toolbar.Dock = DockStyle.Top
            toolbar.BackColor = Color.FromArgb(44, 95, 46)
            toolbar.Padding = New Padding(8, 8, 8, 8)
            preview.Controls.Add(toolbar)

            Dim lblTitle As New Label()
            lblTitle.Text = "📋  Report Preview"
            lblTitle.Font = New Font("Arial", 13, FontStyle.Bold)
            lblTitle.ForeColor = Color.White
            lblTitle.AutoSize = True
            lblTitle.Location = New System.Drawing.Point(16, 14)
            toolbar.Controls.Add(lblTitle)

            Dim btnSaveNow As New Button()
            btnSaveNow.Text = "💾  Save Report"
            btnSaveNow.Size = New System.Drawing.Size(160, 36)
            btnSaveNow.BackColor = Color.White
            btnSaveNow.ForeColor = Color.FromArgb(44, 95, 46)
            btnSaveNow.FlatStyle = FlatStyle.Flat
            btnSaveNow.FlatAppearance.BorderSize = 0
            btnSaveNow.Font = New Font("Arial", 10, FontStyle.Bold)
            btnSaveNow.Cursor = Cursors.Hand
            btnSaveNow.Location = New System.Drawing.Point(preview.Width - 340, 10)
            AddHandler preview.Resize, Sub(s, ev)
                                           btnSaveNow.Location = New System.Drawing.Point(preview.ClientSize.Width - 340, 10)
                                       End Sub
            AddHandler btnSaveNow.Click, Sub(s, ev)
                                             userConfirmed = True
                                             preview.Close()
                                         End Sub
            toolbar.Controls.Add(btnSaveNow)

            Dim btnCancelPreview As New Button()
            btnCancelPreview.Text = "✖  Cancel"
            btnCancelPreview.Size = New System.Drawing.Size(130, 36)
            btnCancelPreview.BackColor = Color.FromArgb(180, 60, 60)
            btnCancelPreview.ForeColor = Color.White
            btnCancelPreview.FlatStyle = FlatStyle.Flat
            btnCancelPreview.FlatAppearance.BorderSize = 0
            btnCancelPreview.Font = New Font("Arial", 10, FontStyle.Bold)
            btnCancelPreview.Cursor = Cursors.Hand
            btnCancelPreview.Location = New System.Drawing.Point(preview.Width - 180, 10)
            AddHandler preview.Resize, Sub(s, ev)
                                           btnCancelPreview.Location = New System.Drawing.Point(preview.ClientSize.Width - 180, 10)
                                       End Sub
            AddHandler btnCancelPreview.Click, Sub(s, ev)
                                                   userConfirmed = False
                                                   preview.Close()
                                               End Sub
            toolbar.Controls.Add(btnCancelPreview)

            Dim wb As New WebBrowser()
            wb.Dock = DockStyle.Fill
            wb.ScrollBarsEnabled = True
            wb.IsWebBrowserContextMenuEnabled = False
            wb.WebBrowserShortcutsEnabled = False
            wb.ScriptErrorsSuppressed = True
            preview.Controls.Add(wb)

            AddHandler preview.Shown, Sub(s, ev)
                                          wb.Navigate(New Uri(tempHtmlPath))
                                      End Sub

            preview.ShowDialog(Me)
        End Using

        Return userConfirmed
    End Function

    ' ============================================================================
    ' OTHER BUTTONS
    ' ============================================================================

    Private Sub btnViewGeneratedReports_Click(sender As Object, e As EventArgs) Handles btnViewGeneratedReports.Click
        Try
            If Not LogInForm.CanView("ViewGeneratedReports_Form") Then
                MsgBox("You do not have permission to view generated reports.", MsgBoxStyle.Exclamation, "Access Denied")
                Return
            End If

            If Dashboard_Layout.CurrentInstance IsNot Nothing Then
                Dim viewReport As New ViewGeneratedReports_Form()
                Dashboard_Layout.CurrentInstance.LoadContentPanel(viewReport)
            Else
                MsgBox("Error: Dashboard not initialized.", MsgBoxStyle.Critical, "Error")
            End If
        Catch ex As Exception
            MsgBox("Error loading form: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub btnNewReportType_Click(sender As Object, e As EventArgs) Handles btnNewReportType.Click
        Try
            If Not LogInForm.CanAdd("ReportsMain_Form") Then
                MsgBox("You do not have permission to manage report types.", MsgBoxStyle.Exclamation, "Access Denied")
                Return
            End If

            If Dashboard_Layout.CurrentInstance IsNot Nothing Then
                Dim newReportTypeDialog As New NewReportType_Form()
                newReportTypeDialog.ShowDialog()
                LoadReportTypes()
            Else
                MsgBox("Error: Dashboard not initialized.", MsgBoxStyle.Critical, "Error")
            End If
        Catch ex As Exception
            MsgBox("Error loading form: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    ' ============================================================================
    ' VISUAL HELPERS
    ' ============================================================================

    Private Sub ApplyGradient(pnl As Control, ByVal startColorHex As String, ByVal endColorHex As String)
        Dim startColor = ColorTranslator.FromHtml(startColorHex)
        Dim endColor = ColorTranslator.FromHtml(endColorHex)
        AddHandler pnl.Paint,
            Sub(sender, e)
                Using brush As New LinearGradientBrush(New Point(0, 0), New Point(pnl.Width, 0), startColor, endColor)
                    e.Graphics.FillRectangle(brush, pnl.ClientRectangle)
                End Using
            End Sub
    End Sub

    Private Sub RoundButtonCorners(btn As Button, ByVal radius As Integer)
        ApplyButtonRoundedRegion(btn, radius)
        AddHandler btn.Resize,
        Sub(s, args)
            ApplyButtonRoundedRegion(btn, radius)
        End Sub
    End Sub

    Private Sub ApplyButtonRoundedRegion(btn As Button, radius As Integer)
        If btn Is Nothing Then Return
        If btn.Width <= 0 OrElse btn.Height <= 0 Then Return
        Using p As New System.Drawing.Drawing2D.GraphicsPath()
            p.AddArc(0, 0, radius, radius, 180, 90)
            p.AddArc(btn.Width - radius, 0, radius, radius, 270, 90)
            p.AddArc(btn.Width - radius, btn.Height - radius, radius, radius, 0, 90)
            p.AddArc(0, btn.Height - radius, radius, radius, 90, 90)
            p.CloseFigure()
            btn.Region = New Region(p)
        End Using
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        If responsiveManager IsNot Nothing Then responsiveManager.Cleanup()
        MyBase.OnFormClosing(e)
    End Sub

End Class
