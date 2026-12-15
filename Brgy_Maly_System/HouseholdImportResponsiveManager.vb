Imports Microsoft.Win32

''' <summary>
''' Responsive UI Manager for HouseholdImport_Form (1700x1004 baseline).
''' Delegates layout calculation to ResidentImportResponsiveManager's shared layout helper.
''' </summary>
Public Class HouseholdImportResponsiveManager

    Private ReadOnly _form As HouseholdImport_Form
    Private _resizeTimer As New System.Windows.Forms.Timer()
    Private _initialized As Boolean = False

    Public Sub New(form As HouseholdImport_Form)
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
        ResidentImportResponsiveManager.ApplySharedImportLayout(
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

    Public Sub Cleanup()
        _resizeTimer.Stop()
        RemoveHandler _resizeTimer.Tick, AddressOf OnResizeTimerTick
        RemoveHandler _form.Resize, AddressOf OnFormResize
        RemoveHandler SystemEvents.DisplaySettingsChanged, AddressOf OnDisplaySettingsChanged
        _resizeTimer.Dispose()
    End Sub

End Class
