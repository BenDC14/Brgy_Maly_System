Imports System.Drawing.Drawing2D

''' <summary>
''' Ayuda Authorization PIN Form.
'''
''' Two modes set at Load time based on LogInForm.IsBarangayCaptain:
'''
'''   CAPTAIN MODE (IsBarangayCaptain = True)
'''     - Shows current PIN status in AuthPinLbl
'''     - pintxtbox  = "New PIN"
'''     - confirmpintxtbox = "Confirm PIN"  (visible)
'''     - btnSavePin.Text = "Save PIN"
'''     - Saves a new PIN to the DB (no expiry for simplicity)
'''
'''   VERIFY MODE (IsBarangayCaptain = False)
'''     - pintxtbox  = "Enter Captain PIN"
'''     - confirmpintxtbox hidden (not needed)
'''     - btnSavePin.Text = "Confirm"
'''     - On correct PIN → sets LogInForm.AyudaAuthorized = True,
'''       then navigates to AyudaAdd_Form
'''     - On wrong PIN → shows error and stays here
''' </summary>
Public Class AyudaAuthPin_Form

    Private responsiveManager As AyudaAuthPinResponsiveManager
    Private ReadOnly pinLogic As New AyudaAuthPinLogic()

    ' Track password visibility state per textbox
    Private pinVisible As Boolean = False
    Private confirmVisible As Boolean = False

    ' ── Form Load ─────────────────────────────────────────────────────────────────

    Private Sub AyudaAuthPin_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ApplyGradient(fillpanel, "#EDFFE9", "#FFFFFF")
            RoundButtonCorners(btnSavePin, 20)

            ' Mask both textboxes by default
            pintxtbox.PasswordChar = "*"c
            confirmpintxtbox.PasswordChar = "*"c

            ' ResponsiveManager handles sizing and centering (fixed-dialog pattern)
            responsiveManager = New AyudaAuthPinResponsiveManager(Me)
            responsiveManager.Initialize()

            If LogInForm.IsBarangayCaptain Then
                ShowCaptainMode()
            Else
                ShowVerifyMode()
            End If

        Catch ex As Exception
            MsgBox("Error loading form: " & ex.Message, MsgBoxStyle.Critical, "Error")
            Debug.WriteLine("AyudaAuthPin_Form_Load Error: " & ex.Message)
        End Try
    End Sub

    ' ── Mode helpers ──────────────────────────────────────────────────────────────

    Private Sub ShowCaptainMode()
        ' Show PIN status in title label
        Dim info As AyudaAuthPinLogic.PinStatusInfo = pinLogic.GetPinStatus()
        If Not info.IsPinSet Then
            AuthPinLbl.Text = "Ayuda PIN — No PIN set yet. Please create one below."
        ElseIf info.IsExpired Then
            AuthPinLbl.Text = "Ayuda PIN — EXPIRED on " & info.ExpiresAt.Value.ToString("MMM dd, yyyy") & ". Please set a new PIN."
        Else
            Dim expLine As String = If(info.ExpiresAt.HasValue,
                "Expires: " & info.ExpiresAt.Value.ToString("MMM dd, yyyy") & " (" & info.DaysRemaining.Value & " days left)",
                "No expiry set.")
            AuthPinLbl.Text = "Ayuda PIN — Last set: " & info.SetAt.Value.ToString("MMM dd, yyyy") & "   " & expLine
        End If

        pwdlbl.Text = "New PIN"
        confirmpinlbl.Text = "Confirm PIN"
        confirmpintxtbox.Visible = True
        confirmpinlbl.Visible = True
        SeePinBtn2.Visible = True
        btnSavePin.Text = "Save PIN"

        pintxtbox.Clear()
        confirmpintxtbox.Clear()
        pintxtbox.Focus()
    End Sub

    Private Sub ShowVerifyMode()
        AuthPinLbl.Text = "Ayuda Authorization — Enter Captain PIN"
        pwdlbl.Text = "Captain PIN"
        confirmpintxtbox.Visible = False
        confirmpinlbl.Visible = False
        SeePinBtn2.Visible = False
        btnSavePin.Text = "Confirm"

        pintxtbox.Clear()
        pintxtbox.Focus()
    End Sub

    ' ── Exit button ───────────────────────────────────────────────────────────────

    ''' <summary>
    ''' ExitBtn closes the form cleanly in both modes:
    '''   Captain mode  → just close (no action taken)
    '''   Verify mode   → cancel (AyudaAuthorized stays False)
    ''' </summary>


    ' ── Cancel / Save PIN / Confirm PIN ──────────────────────────────────────────

    ''' <summary>Cancel — close the PIN dialog without granting access.</summary>


    Private Sub btnSavePin_Click(sender As Object, e As EventArgs) Handles btnSavePin.Click
        Try
            If LogInForm.IsBarangayCaptain Then
                HandleSetPin()
            Else
                HandleVerifyPin()
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Error")
            Debug.WriteLine("btnSavePin_Click Error: " & ex.Message)
        End Try
    End Sub

    Private Sub HandleSetPin()
        Dim newPin As String = pintxtbox.Text
        Dim confirmPin As String = confirmpintxtbox.Text

        Dim validationError As String = AyudaAuthPinLogic.ValidateNewPin(newPin, confirmPin)
        If Not String.IsNullOrEmpty(validationError) Then
            MsgBox(validationError, MsgBoxStyle.Exclamation, "Validation Error")
            Return
        End If

        ' Save with no expiry (user can navigate here again to set a new one)
        Dim result As AyudaAuthPinLogic.PinResult = pinLogic.SetPin(newPin, 0)

        If result.IsSuccess Then
            MsgBox(result.Message, MsgBoxStyle.Information, "PIN Saved")
            pintxtbox.Clear()
            confirmpintxtbox.Clear()
            ' Refresh the title to show updated status
            ShowCaptainMode()
        Else
            MsgBox(result.Message, MsgBoxStyle.Exclamation, "Error")
        End If
    End Sub

    Private Sub HandleVerifyPin()
        Dim enteredPin As String = pintxtbox.Text

        If String.IsNullOrWhiteSpace(enteredPin) Then
            MsgBox("Please enter the PIN.", MsgBoxStyle.Exclamation, "Required")
            Return
        End If

        Dim result As AyudaAuthPinLogic.PinResult = pinLogic.VerifyPin(enteredPin)

        If result.IsSuccess Then
            ' Grant session-level authorization and close dialog
            ' Navigation back to AyudaAdd_Form is handled by the caller (Dashboard_Layout)
            LogInForm.AyudaAuthorized = True
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Else
            MsgBox(result.Message, MsgBoxStyle.Exclamation, "Access Denied")
            pintxtbox.Clear()
            pintxtbox.Focus()
        End If
    End Sub

    ' ── Allow Enter key in pintxtbox to trigger confirm ──────────────────────────

    Private Sub pintxtbox_KeyDown(sender As Object, e As KeyEventArgs) Handles pintxtbox.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnSavePin_Click(sender, e)
        End If
    End Sub

    ' ── Eye / see-password toggles ────────────────────────────────────────────────

    Private Sub SeePinBtn_Click(sender As Object, e As EventArgs) Handles SeePinBtn.Click
        pinVisible = Not pinVisible
        pintxtbox.PasswordChar = If(pinVisible, ChrW(0), "*"c)
        SeePinBtn.Image = If(pinVisible,
                             My.Resources.eyesopen,
                             My.Resources.closeeye1)
    End Sub

    Private Sub SeePinBtn2_Click(sender As Object, e As EventArgs) Handles SeePinBtn2.Click
        confirmVisible = Not confirmVisible
        confirmpintxtbox.PasswordChar = If(confirmVisible, ChrW(0), "*"c)
        SeePinBtn2.Image = If(confirmVisible,
                               My.Resources.eyesopen,
                               My.Resources.closeeye)
    End Sub

    ' ── Styling helpers ───────────────────────────────────────────────────────────

    Private Sub ApplyGradient(pnl As Control, startColorHex As String, endColorHex As String)
        Try
            Dim startColor = ColorTranslator.FromHtml(startColorHex)
            Dim endColor = ColorTranslator.FromHtml(endColorHex)
            AddHandler pnl.Paint,
                Sub(s, ev)
                    Using brush As New LinearGradientBrush(
                        New Point(0, 0), New Point(pnl.Width, 0), startColor, endColor)
                        ev.Graphics.FillRectangle(brush, pnl.ClientRectangle)
                    End Using
                End Sub
        Catch ex As Exception
            Debug.WriteLine("ApplyGradient Error: " & ex.Message)
        End Try
    End Sub

    Private Sub RoundButtonCorners(btn As Button, radius As Integer)
        Try
            If btn Is Nothing Then Return
            ApplyButtonRoundedRegion(btn, radius)
            AddHandler btn.Resize,
                Sub(s, args)
                    ApplyButtonRoundedRegion(btn, radius)
                End Sub
        Catch ex As Exception
            Debug.WriteLine("RoundButtonCorners Error: " & ex.Message)
        End Try
    End Sub

    Private Sub ApplyButtonRoundedRegion(btn As Button, radius As Integer)
        Try
            If btn Is Nothing OrElse btn.Width <= 0 OrElse btn.Height <= 0 Then Return
            Dim p As New GraphicsPath()
            p.AddArc(0, 0, radius, radius, 180, 90)
            p.AddArc(btn.Width - radius, 0, radius, radius, 270, 90)
            p.AddArc(btn.Width - radius, btn.Height - radius, radius, radius, 0, 90)
            p.AddArc(0, btn.Height - radius, radius, radius, 90, 90)
            p.CloseFigure()
            btn.Region = New Region(p)
        Catch ex As Exception
            Debug.WriteLine("ApplyButtonRoundedRegion Error: " & ex.Message)
        End Try
    End Sub

    ' ── Cleanup ───────────────────────────────────────────────────────────────────

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        Try
            If responsiveManager IsNot Nothing Then responsiveManager.Cleanup()
            MyBase.OnFormClosing(e)
        Catch ex As Exception
            Debug.WriteLine("OnFormClosing Error: " & ex.Message)
        End Try
    End Sub

    Private Sub ExitBtn_Click(sender As Object, e As EventArgs) Handles ExitBtn.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class