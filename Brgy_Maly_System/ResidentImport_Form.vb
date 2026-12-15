Imports System.Data
Imports System.IO
Imports System.Threading.Tasks
Imports System.Windows.Forms

Public Class ResidentImport_Form

    Private _logic As New ResidentImportLogic()
    Private _loadedDataTable As DataTable = Nothing
    Private _currentSummary As ResidentImportLogic.ImportSummary = Nothing
    Private _responsiveManager As ResidentImportResponsiveManager

    Private Sub ResidentImport_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UIUtilities.ApplyGradient(fillpanel, "#EDFFE9", "#FFFFFF")
        UIUtilities.RoundButtonCorners(btnBack, 20)
        UIUtilities.RoundButtonCorners(btnBrowse, 20)
        UIUtilities.RoundButtonCorners(btnDownloadTemplate, 20)
        UIUtilities.RoundButtonCorners(btnImport, 20)
        UIUtilities.RoundButtonCorners(btnExportFailed, 20)

        ConfigureResultsGrid()
        ApplyPermissions()

        _responsiveManager = New ResidentImportResponsiveManager(Me)
        _responsiveManager.Initialize()
    End Sub

    Private Sub ApplyPermissions()
        Dim canImport As Boolean = LogInForm.CanAdd("ResidentImport_Form")
        btnBrowse.Enabled = canImport
        btnDownloadTemplate.Enabled = canImport
        btnImport.Visible = canImport
        If Not canImport Then
            lblProgress.Text = "View-Only: You do not have permission to import residents."
        End If
    End Sub

    Private Sub ConfigureResultsGrid()
        DataGridViewHelper.ApplyStandardStyling(dgvResults)
        dgvResults.Columns.Clear()

        DataGridViewHelper.AddTextColumn(dgvResults, "RowNumber", "Row #", "RowNumber", 75, True)
        DataGridViewHelper.AddTextColumn(dgvResults, "ResidentName", "Resident Name", "ResidentName", 220, True)
        DataGridViewHelper.AddTextColumn(dgvResults, "CategoriesSummary", "Categories", "CategoriesSummary", 160, True)
        DataGridViewHelper.AddTextColumn(dgvResults, "Status", "Status", "Status", 110, True)

        Dim detailsCol As New DataGridViewTextBoxColumn()
        detailsCol.Name = "Message"
        detailsCol.HeaderText = "Details / Reason"
        detailsCol.DataPropertyName = "Message"
        detailsCol.ReadOnly = True
        detailsCol.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        dgvResults.Columns.Add(detailsCol)
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Try
            If Dashboard_Layout.CurrentInstance IsNot Nothing Then
                Dashboard_Layout.CurrentInstance.LoadContentPanel(New ResidentMain_Form())
            Else
                Me.Close()
            End If
        Catch ex As Exception
            MsgBox("Navigation error: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub btnDownloadTemplate_Click(sender As Object, e As EventArgs) Handles btnDownloadTemplate.Click
        Using sfd As New SaveFileDialog()
            sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx"
            sfd.FileName = "ResidentImportTemplate.xlsx"
            sfd.Title = "Save Resident Import Template"

            If sfd.ShowDialog() = DialogResult.OK Then
                Try
                    _logic.GenerateTemplate(sfd.FileName)
                    MsgBox("Template downloaded successfully!" & vbCrLf & sfd.FileName, MsgBoxStyle.Information, "Template Downloaded")
                Catch ex As Exception
                    MsgBox("Failed to generate template: " & ex.Message, MsgBoxStyle.Critical, "Error")
                End Try
            End If
        End Using
    End Sub

    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        Using ofd As New OpenFileDialog()
            ofd.Filter = "Supported Import Files (*.xlsx;*.csv)|*.xlsx;*.csv|Excel Workbook (*.xlsx)|*.xlsx|CSV File (*.csv)|*.csv"
            ofd.Title = "Select Resident Import File"

            If ofd.ShowDialog() = DialogResult.OK Then
                txtFilePath.Text = ofd.FileName
                LoadAndValidateSelectedFile(ofd.FileName)
            End If
        End Using
    End Sub

    Private Sub LoadAndValidateSelectedFile(filePath As String)
        Try
            Cursor = Cursors.WaitCursor
            lblProgress.Text = "Reading file contents..."
            Application.DoEvents()

            _loadedDataTable = _logic.ReadFileToDataTable(filePath)

            If _loadedDataTable Is Nothing OrElse _loadedDataTable.Rows.Count = 0 Then
                btnImport.Enabled = False
                lblProgress.Text = "Status: Selected file contains no data rows."
                MsgBox("The selected file does not contain any data rows.", MsgBoxStyle.Exclamation, "Empty File")
                Return
            End If

            btnImport.Enabled = True
            lblProgress.Text = $"Status: Ready to import {_loadedDataTable.Rows.Count} row(s) from {Path.GetFileName(filePath)}."
            prgImport.Value = 0

            dgvResults.Rows.Clear()
            lblSummary.Text = $"Total Rows Loaded: {_loadedDataTable.Rows.Count} | Succeeded: 0 | Skipped: 0 | Failed: 0"
            btnExportFailed.Enabled = False

        Catch ex As Exception
            btnImport.Enabled = False
            lblProgress.Text = "Status: Error reading file."
            MsgBox("Error reading file: " & ex.Message, MsgBoxStyle.Critical, "File Read Error")
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Async Sub btnImport_Click(sender As Object, e As EventArgs) Handles btnImport.Click
        If Not LogInForm.CanAdd("ResidentImport_Form") Then
            MsgBox("You do not have permission to import residents.", MsgBoxStyle.Exclamation, "Access Denied")
            Return
        End If

        If _loadedDataTable Is Nothing OrElse _loadedDataTable.Rows.Count = 0 Then
            MsgBox("Please select a valid file first.", MsgBoxStyle.Exclamation, "No File")
            Return
        End If

        Dim confirmMsg As String = $"Are you sure you want to import {_loadedDataTable.Rows.Count} resident record(s) into the database?"
        If MsgBox(confirmMsg, MsgBoxStyle.Question Or MsgBoxStyle.YesNo, "Confirm Import") <> MsgBoxResult.Yes Then
            Return
        End If

        SetImportingState(True)

        prgImport.Minimum = 0
        prgImport.Maximum = _loadedDataTable.Rows.Count
        prgImport.Value = 0

        Dim progressHandler As Action(Of Integer, Integer) = Sub(current, total)
                                                                 If Me.InvokeRequired Then
                                                                     Me.Invoke(Sub()
                                                                                   prgImport.Value = Math.Min(current, prgImport.Maximum)
                                                                                   lblProgress.Text = $"Processing row {current} of {total}..."
                                                                               End Sub)
                                                                 Else
                                                                     prgImport.Value = Math.Min(current, prgImport.Maximum)
                                                                     lblProgress.Text = $"Processing row {current} of {total}..."
                                                                 End If
                                                             End Sub

        Try
            _currentSummary = Await Task.Run(Function()
                                                 Return _logic.ImportResidents(_loadedDataTable, progressHandler)
                                             End Function)

            DisplayImportResults(_currentSummary)

        Catch ex As Exception
            MsgBox("Fatal error during import: " & ex.Message, MsgBoxStyle.Critical, "Import Error")
            lblProgress.Text = "Status: Import stopped due to an error."
        Finally
            SetImportingState(False)
        End Try
    End Sub

    Private Sub SetImportingState(isImporting As Boolean)
        btnImport.Enabled = Not isImporting
        btnBrowse.Enabled = Not isImporting
        btnDownloadTemplate.Enabled = Not isImporting
        btnBack.Enabled = Not isImporting
        Cursor = If(isImporting, Cursors.WaitCursor, Cursors.Default)
    End Sub

    Private Sub DisplayImportResults(summary As ResidentImportLogic.ImportSummary)
        dgvResults.Rows.Clear()

        If summary Is Nothing Then Return

        lblProgress.Text = $"Import complete! Succeeded: {summary.SuccessCount}, Skipped: {summary.SkippedCount}, Failed: {summary.FailedCount}."
        lblSummary.Text = $"Total: {summary.TotalRows}  |  Succeeded: {summary.SuccessCount}  |  Skipped: {summary.SkippedCount}  |  Failed: {summary.FailedCount}"

        For Each item In summary.Details
            Dim rowIndex As Integer = dgvResults.Rows.Add(item.RowNumber, item.ResidentName, item.CategoriesSummary, item.Status, item.Message)
            Dim row As DataGridViewRow = dgvResults.Rows(rowIndex)

            Select Case item.Status
                Case "Success"
                    row.Cells("Status").Style.BackColor = Color.FromArgb(212, 237, 218)
                    row.Cells("Status").Style.ForeColor = Color.FromArgb(21, 87, 36)
                Case "Skipped"
                    row.Cells("Status").Style.BackColor = Color.FromArgb(255, 243, 205)
                    row.Cells("Status").Style.ForeColor = Color.FromArgb(133, 100, 4)
                Case "Failed"
                    row.Cells("Status").Style.BackColor = Color.FromArgb(248, 215, 218)
                    row.Cells("Status").Style.ForeColor = Color.FromArgb(114, 28, 36)
            End Select
        Next

        btnExportFailed.Enabled = (summary.FailedCount > 0)

        If summary.FailedCount = 0 Then
            MsgBox($"All {summary.SuccessCount} resident(s) imported successfully!", MsgBoxStyle.Information, "Import Successful")
        Else
            MsgBox($"Import completed with {summary.FailedCount} failed row(s)." & vbCrLf &
                   $"Succeeded: {summary.SuccessCount}" & vbCrLf &
                   $"Skipped: {summary.SkippedCount}" & vbCrLf &
                   "You can click 'Export Failed Rows' to review and re-import.", MsgBoxStyle.Exclamation, "Import Completed With Issues")
        End If
    End Sub

    Private Sub btnExportFailed_Click(sender As Object, e As EventArgs) Handles btnExportFailed.Click
        If _currentSummary Is Nothing OrElse _currentSummary.FailedCount = 0 OrElse _loadedDataTable Is Nothing Then
            MsgBox("No failed rows to export.", MsgBoxStyle.Information, "Notice")
            Return
        End If

        Dim failedItems = _currentSummary.Details.Where(Function(d) d.Status = "Failed").ToList()

        Using sfd As New SaveFileDialog()
            sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx"
            sfd.FileName = $"Failed_Residents_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
            sfd.Title = "Save Failed Rows For Correction"

            If sfd.ShowDialog() = DialogResult.OK Then
                Try
                    _logic.ExportFailedRows(failedItems, _loadedDataTable, sfd.FileName)
                    MsgBox("Failed rows exported successfully!" & vbCrLf & sfd.FileName, MsgBoxStyle.Information, "Export Successful")
                Catch ex As Exception
                    MsgBox("Error exporting failed rows: " & ex.Message, MsgBoxStyle.Critical, "Export Error")
                End Try
            End If
        End Using
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        _responsiveManager?.Cleanup()
        MyBase.OnFormClosing(e)
    End Sub

End Class

