Imports Microsoft.Win32

''' <summary>
''' Responsive manager for AyudaAuthPin_Form.
''' Follows the same fixed-dialog pattern as AddNewCategoryResponsiveManager:
'''   - Scales the form to the screen at startup (no resize loop)
'''   - Centres the form on screen (StartPosition = Manual)
'''   - Scales every control using (designerPx * scale)
'''
''' Designer ClientSize: 517 x 301
''' Designer reference screen: 1920 x 1080
''' </summary>
Public Class AyudaAuthPinResponsiveManager

    ' ── reference dimensions ──────────────────────────────────────────────────────
    Private Const REF_W As Integer = 517
    Private Const REF_H As Integer = 301
    Private Const REF_SCREEN_W As Integer = 1920
    Private Const REF_SCREEN_H As Integer = 1080

    Private ReadOnly _form As AyudaAuthPin_Form
    Private _scale As Single = 1.0F

    Public Sub New(form As AyudaAuthPin_Form)
        _form = form
    End Sub

    ' ── Initialization ────────────────────────────────────────────────────────────

    Public Sub Initialize()
        _form.AutoScaleMode = AutoScaleMode.None
        ApplyScaleAndCenter()
        AddHandler SystemEvents.DisplaySettingsChanged, AddressOf OnDisplaySettingsChanged
    End Sub

    Private Sub OnDisplaySettingsChanged(sender As Object, e As EventArgs)
        If _form Is Nothing OrElse _form.IsDisposed OrElse Not _form.IsHandleCreated Then Return
        If _form.InvokeRequired Then
            _form.BeginInvoke(New MethodInvoker(AddressOf ApplyScaleAndCenter))
        Else
            ApplyScaleAndCenter()
        End If
    End Sub

    Public Sub ApplyScaleAndCenter()
        Dim screen As Screen = Screen.FromControl(_form)
        Dim sw As Integer = screen.WorkingArea.Width
        Dim sh As Integer = screen.WorkingArea.Height

        If sw < REF_SCREEN_W OrElse sh < REF_SCREEN_H Then
            _scale = Math.Min(CSng(sw) / REF_SCREEN_W,
                              CSng(sh) / REF_SCREEN_H)
        Else
            _scale = 1.0F
        End If

        Dim fw As Integer = CInt(REF_W * _scale)
        Dim fh As Integer = CInt(REF_H * _scale)
        _form.ClientSize = New Size(fw, fh)

        _form.fillpanel.Dock = DockStyle.Fill

        _form.StartPosition = FormStartPosition.Manual
        _form.Location = New Point(
            screen.WorkingArea.Left + (sw - fw) \ 2,
            screen.WorkingArea.Top + (sh - fh) \ 2)

        ScaleControls()
    End Sub

    ' ── Scale all controls from their designer pixel positions ────────────────────

    Private Sub ScaleControls()
        Dim s As Single = _scale

        ' ExitBtn — designer: (486, 0) / (31, 30)
        _form.ExitBtn.Location = New Point(CInt(486 * s), CInt(0 * s))
        _form.ExitBtn.Size = New Size(CInt(31 * s), CInt(30 * s))
        _form.ExitBtn.Cursor = Cursors.Hand

        ' AuthPinLbl — bounded left of ExitBtn with zero overlap
        _form.AuthPinLbl.AutoSize = False
        _form.AuthPinLbl.Location = New Point(CInt(16 * s), CInt(8 * s))
        _form.AuthPinLbl.Size = New Size(CInt(460 * s), CInt(38 * s))
        _form.AuthPinLbl.Font = New Font("Arial", 12.5F * s, FontStyle.Bold)
        _form.AuthPinLbl.TextAlign = ContentAlignment.MiddleCenter
        _form.AuthPinLbl.AutoEllipsis = True

        ' pwdlbl — designer: (22, 66)
        _form.pwdlbl.Location = New Point(CInt(22 * s), CInt(66 * s))
        _form.pwdlbl.Font = New Font("Arial Narrow", 13.0F * s, FontStyle.Bold Or FontStyle.Italic)
        _form.pwdlbl.AutoSize = True

        ' pintxtbox — designer: (27, 94) / (411, 35)
        _form.pintxtbox.Location = New Point(CInt(27 * s), CInt(94 * s))
        _form.pintxtbox.Size = New Size(CInt(411 * s), CInt(35 * s))
        _form.pintxtbox.Font = New Font("Arial", 13.0F * s, FontStyle.Regular)

        ' SeePinBtn — designer: (444, 94) / (39, 35)
        _form.SeePinBtn.Location = New Point(CInt(444 * s), CInt(94 * s))
        _form.SeePinBtn.Size = New Size(CInt(39 * s), CInt(35 * s))
        _form.SeePinBtn.SizeMode = PictureBoxSizeMode.StretchImage
        _form.SeePinBtn.Cursor = Cursors.Hand

        ' confirmpinlbl — designer: (22, 150)
        _form.confirmpinlbl.Location = New Point(CInt(22 * s), CInt(150 * s))
        _form.confirmpinlbl.Font = New Font("Arial Narrow", 13.0F * s, FontStyle.Bold Or FontStyle.Italic)
        _form.confirmpinlbl.AutoSize = True

        ' confirmpintxtbox — designer: (27, 178) / (411, 35)
        _form.confirmpintxtbox.Location = New Point(CInt(27 * s), CInt(178 * s))
        _form.confirmpintxtbox.Size = New Size(CInt(411 * s), CInt(35 * s))
        _form.confirmpintxtbox.Font = New Font("Arial", 13.0F * s, FontStyle.Regular)

        ' SeePinBtn2 — designer: (444, 178) / (39, 35)
        _form.SeePinBtn2.Location = New Point(CInt(444 * s), CInt(178 * s))
        _form.SeePinBtn2.Size = New Size(CInt(39 * s), CInt(35 * s))
        _form.SeePinBtn2.SizeMode = PictureBoxSizeMode.StretchImage
        _form.SeePinBtn2.Cursor = Cursors.Hand

        ' btnSavePin — designer: (174, 234) / (166, 46)
        _form.btnSavePin.Location = New Point(CInt(174 * s), CInt(234 * s))
        _form.btnSavePin.Size = New Size(CInt(166 * s), CInt(46 * s))
        _form.btnSavePin.Font = New Font("Arial", 12.0F * s, FontStyle.Bold)
        _form.btnSavePin.Cursor = Cursors.Hand
    End Sub

    ' ── Cleanup ───────────────────────────────────────────────────────────────────

    Public Sub Cleanup()
        RemoveHandler SystemEvents.DisplaySettingsChanged, AddressOf OnDisplaySettingsChanged
    End Sub

End Class
