Imports System.Drawing.Drawing2D
Imports Microsoft.Win32

''' <summary>
''' Responsive UI Manager for ResidentImport_Form (1700x1004 baseline).
''' Also provides shared layout math reused by HouseholdImportResponsiveManager.
''' </summary>
Public Class ResidentImportResponsiveManager

    Private Const ORIG_W As Integer = 1700
    Private Const ORIG_H As Integer = 1004

    Private ReadOnly _form As ResidentImport_Form
    Private _resizeTimer As New System.Windows.Forms.Timer()
    Private _initialized As Boolean = False

    Public Sub New(form As ResidentImport_Form)
        _form = form
    End Sub

    Public Sub Initialize()
        _form.AutoScaleMode = AutoScaleMode.None
        _form.fillpanel.Dock = DockStyle.Fill

        _resizeTimer.Interval = 30
        AddHandler _resizeTimer.Tick, AddressOf OnResizeTimerTick
        AddHandler _form.Resize, AddressOf OnFormResize
        AddHandler SystemEvents.DisplaySettingsChanged, AddressOf OnDisplaySettingsChanged

        CalculateAndApplyLayout()
        _initialized = True
    End Sub

    Private Sub OnFormResize(sender As Object, e As EventArgs)
        If Not _initialized Then Return
        _resizeTimer.Stop()
        _resizeTimer.Start()
    End Sub

    Private Sub OnResizeTimerTick(sender As Object, e As EventArgs)
        _resizeTimer.Stop()
        CalculateAndApplyLayout()
    End Sub

    Private Sub OnDisplaySettingsChanged(sender As Object, e As EventArgs)
        If _form Is Nothing OrElse _form.IsDisposed OrElse Not _form.IsHandleCreated Then Return
        If _form.InvokeRequired Then
            _form.BeginInvoke(New MethodInvoker(AddressOf CalculateAndApplyLayout))
        Else
            CalculateAndApplyLayout()
        End If
    End Sub

    Public Sub CalculateAndApplyLayout()
        ApplySharedImportLayout(
            _form,
            _form.fillpanel,
            _form.btnBack,
            _form.lblTitle,
            _form.grpFile,
            _form.lblFilePrompt,
            _form.txtFilePath,
            _form.btnBrowse,
            _form.btnDownloadTemplate,
            _form.grpAction,
            _form.btnImport,
            _form.prgImport,
            _form.lblProgress,
            _form.grpResults,
            _form.dgvResults,
            _form.lblSummary,
            _form.btnExportFailed)
    End Sub

    Friend Shared Sub ApplySharedImportLayout(
            frm As Form,
            fillPanel As Panel,
            btnBack As Button,
            lblTitle As Label,
            grpFile As GroupBox,
            lblFilePrompt As Label,
            txtFilePath As TextBox,
            btnBrowse As Button,
            btnDownloadTemplate As Button,
            grpAction As GroupBox,
            btnImport As Button,
            prgImport As ProgressBar,
            lblProgress As Label,
            grpResults As GroupBox,
            dgvResults As DataGridView,
            lblSummary As Label,
            btnExportFailed As Button)

        If frm Is Nothing OrElse frm.IsDisposed Then Return
        Dim pw As Integer = frm.ClientSize.Width
        Dim ph As Integer = frm.ClientSize.Height
        If pw < 200 OrElse ph < 200 Then Return

        Dim sx As Single = CSng(pw) / ORIG_W
        Dim sy As Single = CSng(ph) / ORIG_H
        Dim sf As Single = Math.Max(0.68F, Math.Min(sx, sy))

        fillPanel.SuspendLayout()
        Try
            fillPanel.Location = New Point(0, 0)
            fillPanel.Size = New Size(pw, ph)

            Dim padX As Integer = Math.Max(14, CInt(30 * sx))
            Dim innerW As Integer = Math.Max(200, pw - padX * 2)

            ' Header
            btnBack.Location = New Point(padX, Math.Max(10, CInt(22 * sy)))
            btnBack.Size = New Size(Math.Max(80, CInt(120 * sx)), Math.Max(28, CInt(38 * sy)))
            btnBack.Font = New Font("Arial Narrow", Math.Max(8.5F, 12.0F * sf), FontStyle.Bold)
            ApplyRounded(btnBack, Math.Max(10, CInt(18 * sf)))

            lblTitle.Location = New Point(btnBack.Right + Math.Max(12, CInt(20 * sx)), btnBack.Top + Math.Max(1, CInt(2 * sy)))
            lblTitle.Font = New Font("Arial", Math.Max(12.0F, 20.25F * sf), FontStyle.Bold)

            ' Group 1: File Selection
            Dim grpFileTop As Integer = btnBack.Bottom + Math.Max(10, CInt(16 * sy))
            Dim grpFileH As Integer = Math.Max(78, CInt(108 * sy))
            grpFile.Location = New Point(padX, grpFileTop)
            grpFile.Size = New Size(innerW, grpFileH)
            grpFile.Font = New Font("Arial", Math.Max(8.5F, 11.25F * sf), FontStyle.Bold)

            Dim gPad As Integer = Math.Max(12, CInt(20 * sx))
            lblFilePrompt.Location = New Point(gPad, Math.Max(22, CInt(28 * sy)))
            lblFilePrompt.Font = New Font("Arial", Math.Max(8.0F, 10.0F * sf), FontStyle.Regular)

            Dim dlW As Integer = Math.Max(145, CInt(235 * sx))
            Dim browseW As Integer = Math.Max(105, CInt(160 * sx))
            Dim gapBtns As Integer = Math.Max(8, CInt(14 * sx))
            Dim btnH As Integer = Math.Max(26, CInt(35 * sy))
            Dim rowY As Integer = Math.Max(lblFilePrompt.Bottom + 4, CInt(52 * sy))

            btnDownloadTemplate.Size = New Size(dlW, btnH)
            btnDownloadTemplate.Location = New Point(grpFile.Width - gPad - dlW, rowY)
            btnDownloadTemplate.Font = New Font("Arial Narrow", Math.Max(8.0F, 11.25F * sf), FontStyle.Bold)
            ApplyRounded(btnDownloadTemplate, Math.Max(10, CInt(18 * sf)))

            btnBrowse.Size = New Size(browseW, btnH)
            btnBrowse.Location = New Point(btnDownloadTemplate.Left - gapBtns - browseW, rowY)
            btnBrowse.Font = New Font("Arial Narrow", Math.Max(8.0F, 11.25F * sf), FontStyle.Bold)
            ApplyRounded(btnBrowse, Math.Max(10, CInt(18 * sf)))

            txtFilePath.Location = New Point(gPad, rowY + Math.Max(2, (btnH - txtFilePath.Height) \ 2))
            txtFilePath.Size = New Size(Math.Max(120, btnBrowse.Left - gapBtns - gPad), Math.Max(22, CInt(28 * sy)))
            txtFilePath.Font = New Font("Arial", Math.Max(8.0F, 10.5F * sf), FontStyle.Regular)

            ' Group 2: Action / Progress
            Dim grpActionTop As Integer = grpFile.Bottom + Math.Max(8, CInt(14 * sy))
            Dim grpActionH As Integer = Math.Max(74, CInt(102 * sy))
            grpAction.Location = New Point(padX, grpActionTop)
            grpAction.Size = New Size(innerW, grpActionH)
            grpAction.Font = New Font("Arial", Math.Max(8.5F, 11.25F * sf), FontStyle.Bold)

            btnImport.Location = New Point(gPad, Math.Max(26, CInt(34 * sy)))
            btnImport.Size = New Size(Math.Max(120, CInt(180 * sx)), Math.Max(30, CInt(42 * sy)))
            btnImport.Font = New Font("Arial Narrow", Math.Max(8.5F, 12.0F * sf), FontStyle.Bold)
            ApplyRounded(btnImport, Math.Max(10, CInt(18 * sf)))

            Dim prgX As Integer = btnImport.Right + Math.Max(12, CInt(18 * sx))
            prgImport.Location = New Point(prgX, Math.Max(28, CInt(38 * sy)))
            prgImport.Size = New Size(Math.Max(140, grpAction.Width - gPad - prgX), Math.Max(18, CInt(26 * sy)))

            lblProgress.Location = New Point(prgX, prgImport.Bottom + Math.Max(4, CInt(6 * sy)))
            lblProgress.Font = New Font("Arial", Math.Max(7.5F, 9.5F * sf), FontStyle.Regular)

            ' Group 3: Results
            Dim grpResultsTop As Integer = grpAction.Bottom + Math.Max(8, CInt(14 * sy))
            Dim bottomMargin As Integer = Math.Max(12, CInt(22 * sy))
            Dim grpResultsH As Integer = Math.Max(180, ph - grpResultsTop - bottomMargin)
            grpResults.Location = New Point(padX, grpResultsTop)
            grpResults.Size = New Size(innerW, grpResultsH)
            grpResults.Font = New Font("Arial", Math.Max(8.5F, 11.25F * sf), FontStyle.Bold)

            Dim exportW As Integer = Math.Max(150, CInt(220 * sx))
            Dim exportH As Integer = Math.Max(26, CInt(36 * sy))
            Dim footerPad As Integer = Math.Max(8, CInt(12 * sy))

            btnExportFailed.Size = New Size(exportW, exportH)
            btnExportFailed.Location = New Point(grpResults.Width - gPad - exportW, grpResultsH - footerPad - exportH)
            btnExportFailed.Font = New Font("Arial Narrow", Math.Max(8.0F, 11.25F * sf), FontStyle.Bold)
            ApplyRounded(btnExportFailed, Math.Max(10, CInt(18 * sf)))

            lblSummary.Location = New Point(gPad, btnExportFailed.Top + Math.Max(4, CInt(8 * sy)))
            lblSummary.Font = New Font("Arial", Math.Max(8.0F, 11.0F * sf), FontStyle.Bold)

            Dim dgvTop As Integer = Math.Max(24, CInt(30 * sy))
            dgvResults.Location = New Point(gPad, dgvTop)
            dgvResults.Size = New Size(Math.Max(160, grpResults.Width - gPad * 2), Math.Max(80, btnExportFailed.Top - dgvTop - Math.Max(8, CInt(12 * sy))))
            dgvResults.DefaultCellStyle.Font = New Font("Arial", Math.Max(8.0F, 10.0F * sf), FontStyle.Regular)
            dgvResults.ColumnHeadersDefaultCellStyle.Font = New Font("Arial", Math.Max(8.5F, 10.5F * sf), FontStyle.Bold)
            dgvResults.ColumnHeadersHeight = Math.Max(28, CInt(36 * sy))
            dgvResults.RowTemplate.Height = Math.Max(24, CInt(30 * sy))
        Finally
            fillPanel.ResumeLayout(True)
        End Try
    End Sub

    Private Shared Sub ApplyRounded(btn As Button, radius As Integer)
        If btn Is Nothing OrElse btn.Width <= 4 OrElse btn.Height <= 4 Then Return
        Using p As New GraphicsPath()
            p.AddArc(0, 0, radius, radius, 180, 90)
            p.AddArc(btn.Width - radius, 0, radius, radius, 270, 90)
            p.AddArc(btn.Width - radius, btn.Height - radius, radius, radius, 0, 90)
            p.AddArc(0, btn.Height - radius, radius, radius, 90, 90)
            p.CloseFigure()
            btn.Region = New Region(p)
        End Using
    End Sub

    Public Sub Cleanup()
        _resizeTimer.Stop()
        RemoveHandler _resizeTimer.Tick, AddressOf OnResizeTimerTick
        RemoveHandler _form.Resize, AddressOf OnFormResize
        RemoveHandler SystemEvents.DisplaySettingsChanged, AddressOf OnDisplaySettingsChanged
        _resizeTimer.Dispose()
    End Sub

End Class
