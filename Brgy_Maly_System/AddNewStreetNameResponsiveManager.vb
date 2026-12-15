Imports Microsoft.Win32

''' <summary>
''' Responsive UI Manager for AddNewStreetName_Form (520x250 baseline against 1920x1080).
''' Re-scales and re-centers cleanly on startup and live DisplaySettingsChanged events.
''' </summary>
Public Class AddNewStreetNameResponsiveManager

    Private Const REF_W As Integer = 520
    Private Const REF_H As Integer = 250
    Private Const REF_SCREEN_W As Integer = 1920
    Private Const REF_SCREEN_H As Integer = 1080

    Private ReadOnly _form As AddNewStreetName_Form
    Private _scale As Single = 1.0F

    Public Sub New(form As AddNewStreetName_Form)
        _form = form
    End Sub

    Public Sub Initialize()
        _form.AutoScaleMode = AutoScaleMode.None
        ApplyScaleAndCenter()
        AddHandler SystemEvents.DisplaySettingsChanged, AddressOf OnDisplaySettingsChanged
    End Sub

    Public Sub ApplyScaleAndCenter()
        If _form Is Nothing OrElse _form.IsDisposed Then Return

        Dim scr As Screen = Screen.FromControl(_form)
        Dim sw As Integer = scr.WorkingArea.Width
        Dim sh As Integer = scr.WorkingArea.Height

        If sw < REF_SCREEN_W OrElse sh < REF_SCREEN_H Then
            _scale = Math.Max(0.75F, Math.Min(CSng(sw) / REF_SCREEN_W, CSng(sh) / REF_SCREEN_H))
        Else
            _scale = 1.0F
        End If

        Dim fw As Integer = Math.Min(CInt(REF_W * _scale), sw - 30)
        Dim fh As Integer = Math.Min(CInt(REF_H * _scale), sh - 30)

        _form.ClientSize = New Size(fw, fh)
        _form.FillPanel.Location = New Point(0, 0)
        _form.FillPanel.Size = New Size(fw, fh)

        _form.StartPosition = FormStartPosition.Manual
        _form.Location = New Point(
            scr.WorkingArea.Left + (sw - fw) \ 2,
            scr.WorkingArea.Top + (sh - fh) \ 2)

        ScaleControls()
    End Sub

    Private Sub OnDisplaySettingsChanged(sender As Object, e As EventArgs)
        If _form Is Nothing OrElse _form.IsDisposed OrElse Not _form.IsHandleCreated Then Return
        If _form.InvokeRequired Then
            _form.BeginInvoke(New MethodInvoker(AddressOf ApplyScaleAndCenter))
        Else
            ApplyScaleAndCenter()
        End If
    End Sub

    Private Sub ScaleControls()
        Dim s As Single = CSng(_form.ClientSize.Width) / CSng(REF_W)
        Dim sy As Single = CSng(_form.ClientSize.Height) / CSng(REF_H)
        Dim sf As Single = Math.Max(0.75F, Math.Min(s, sy))

        _form.ExitBtn.Size = New Size(CInt(32 * s), CInt(30 * sy))
        _form.ExitBtn.Location = New Point(_form.ClientSize.Width - _form.ExitBtn.Width - 1, 0)
        _form.ExitBtn.Cursor = Cursors.Hand

        _form.lblTitle.Location = New Point(CInt(108 * s), CInt(22 * sy))
        _form.lblTitle.Font = New Font("Arial", 19.0F * sf, FontStyle.Bold)
        _form.lblTitle.AutoSize = True

        _form.lblStreet.Location = New Point(CInt(21 * s), CInt(78 * sy))
        _form.lblStreet.Font = New Font("Arial", 13.5F * sf, FontStyle.Bold)
        _form.lblStreet.AutoSize = True

        _form.cbStreet.Location = New Point(CInt(24 * s), CInt(106 * sy))
        _form.cbStreet.Size = New Size(CInt(238 * s), CInt(28 * sy))
        _form.cbStreet.Font = New Font("Arial", 13.0F * sf, FontStyle.Regular)

        _form.txtStreetName.Location = New Point(CInt(272 * s), CInt(106 * sy))
        _form.txtStreetName.Size = New Size(CInt(222 * s), CInt(27 * sy))
        _form.txtStreetName.Font = New Font("Arial", 13.0F * sf, FontStyle.Regular)

        _form.btnAddStreet.Location = New Point(CInt(24 * s), CInt(170 * sy))
        _form.btnAddStreet.Size = New Size(CInt(215 * s), CInt(46 * sy))
        _form.btnAddStreet.Font = New Font("Arial Narrow", 13.5F * sf, FontStyle.Bold Or FontStyle.Italic)

        _form.btnEditStreet.Location = New Point(CInt(279 * s), CInt(170 * sy))
        _form.btnEditStreet.Size = New Size(CInt(215 * s), CInt(46 * sy))
        _form.btnEditStreet.Font = New Font("Arial Narrow", 13.5F * sf, FontStyle.Bold Or FontStyle.Italic)
    End Sub

    Public Sub Cleanup()
        RemoveHandler SystemEvents.DisplaySettingsChanged, AddressOf OnDisplaySettingsChanged
    End Sub

End Class
