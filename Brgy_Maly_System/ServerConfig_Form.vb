Imports System.Drawing
Imports System.Windows.Forms
Imports Microsoft.Win32

''' <summary>
''' Hidden modal (Ctrl+Shift+D on LogInForm) allowing a Super Admin to view, test,
''' and save encrypted LAN MySQL connection settings into dbconfig.dat.
''' </summary>
Public Class ServerConfig_Form
    Inherits Form

    Private txtServer As TextBox
    Private txtPort As TextBox
    Private txtDatabase As TextBox
    Private txtDbUser As TextBox
    Private txtDbPassword As TextBox
    Private chkShowDbPass As CheckBox
    Private btnTestConnection As Button
    Private lblStatus As Label

    Private txtAdminUser As TextBox
    Private txtAdminPass As TextBox

    Private btnResetLocal As Button
    Private btnSave As Button
    Private btnCancel As Button

    Private Const BASE_W As Integer = 500
    Private Const BASE_H As Integer = 468
    Private _baseStates As New List(Of BaseCtrlState)()

    Private Class BaseCtrlState
        Public Ctrl As Control
        Public Bounds As Rectangle
        Public FontSize As Single
        Public FontFamilyName As String
        Public Style As FontStyle
        Public IsAutoSize As Boolean
        Public IsHeaderPanel As Boolean
    End Class

    Public Sub New()
        InitializeUI()
        CaptureBaseLayout(Me)
        ApplyResponsiveScale()
        AddHandler SystemEvents.DisplaySettingsChanged, AddressOf OnDisplaySettingsChanged
        LoadCurrentSettings()
    End Sub

    Private Sub InitializeUI()
        Me.Text = "Database Server Configuration (Super Admin)"
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.StartPosition = FormStartPosition.CenterParent
        Me.ClientSize = New Size(500, 468)
        Me.BackColor = Color.FromArgb(244, 250, 244)
        Me.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular)
        Me.KeyPreview = True

        Dim pnlHeader As New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 52,
            .BackColor = Color.FromArgb(60, 137, 66)
        }
        Dim lblHeaderTitle As New Label() With {
            .Text = "Database Server Settings",
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 12.5F, FontStyle.Bold),
            .AutoSize = True,
            .Location = New Point(16, 7)
        }
        Dim lblHeaderSub As New Label() With {
            .Text = "Stored encrypted in dbconfig.dat — works offline over Barangay LAN",
            .ForeColor = Color.FromArgb(226, 245, 228),
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Regular),
            .AutoSize = True,
            .Location = New Point(17, 30)
        }
        pnlHeader.Controls.Add(lblHeaderTitle)
        pnlHeader.Controls.Add(lblHeaderSub)
        Me.Controls.Add(pnlHeader)

        Dim grpServer As New GroupBox() With {
            .Text = "1. Target MySQL Server",
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(27, 67, 50),
            .Location = New Point(16, 64),
            .Size = New Size(468, 226)
        }
        Me.Controls.Add(grpServer)

        Dim lblFont As New Font("Segoe UI", 9.0F, FontStyle.Regular)

        grpServer.Controls.Add(New Label() With {.Text = "Server IP / Host:", .Font = lblFont, .ForeColor = Color.Black, .AutoSize = True, .Location = New Point(14, 30)})
        txtServer = New TextBox() With {.Font = lblFont, .Location = New Point(135, 27), .Size = New Size(210, 23)}
        grpServer.Controls.Add(txtServer)

        grpServer.Controls.Add(New Label() With {.Text = "Port:", .Font = lblFont, .ForeColor = Color.Black, .AutoSize = True, .Location = New Point(355, 30)})
        txtPort = New TextBox() With {.Font = lblFont, .Location = New Point(392, 27), .Size = New Size(60, 23), .Text = "3306"}
        grpServer.Controls.Add(txtPort)

        grpServer.Controls.Add(New Label() With {.Text = "Database Name:", .Font = lblFont, .ForeColor = Color.Black, .AutoSize = True, .Location = New Point(14, 62)})
        txtDatabase = New TextBox() With {.Font = lblFont, .Location = New Point(135, 59), .Size = New Size(317, 23)}
        grpServer.Controls.Add(txtDatabase)

        grpServer.Controls.Add(New Label() With {.Text = "MySQL Username:", .Font = lblFont, .ForeColor = Color.Black, .AutoSize = True, .Location = New Point(14, 94)})
        txtDbUser = New TextBox() With {.Font = lblFont, .Location = New Point(135, 91), .Size = New Size(317, 23)}
        grpServer.Controls.Add(txtDbUser)

        grpServer.Controls.Add(New Label() With {.Text = "MySQL Password:", .Font = lblFont, .ForeColor = Color.Black, .AutoSize = True, .Location = New Point(14, 126)})
        txtDbPassword = New TextBox() With {.Font = lblFont, .Location = New Point(135, 123), .Size = New Size(235, 23), .PasswordChar = "*"c}
        grpServer.Controls.Add(txtDbPassword)

        chkShowDbPass = New CheckBox() With {.Text = "Show", .Font = lblFont, .ForeColor = Color.Black, .AutoSize = True, .Location = New Point(380, 125)}
        AddHandler chkShowDbPass.CheckedChanged, AddressOf chkShowDbPass_CheckedChanged
        grpServer.Controls.Add(chkShowDbPass)

        btnTestConnection = New Button() With {
            .Text = "Test Connection",
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .BackColor = Color.FromArgb(224, 238, 226),
            .ForeColor = Color.FromArgb(27, 67, 50),
            .FlatStyle = FlatStyle.Flat,
            .Location = New Point(135, 158),
            .Size = New Size(145, 30)
        }
        btnTestConnection.FlatAppearance.BorderColor = Color.FromArgb(60, 137, 66)
        AddHandler btnTestConnection.Click, AddressOf btnTestConnection_Click
        grpServer.Controls.Add(btnTestConnection)

        lblStatus = New Label() With {
            .Text = "Ready. Use 'localhost' on Server PC or the Server LAN IP on Client PCs.",
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Italic),
            .ForeColor = Color.FromArgb(75, 85, 99),
            .Location = New Point(14, 195),
            .Size = New Size(440, 24)
        }
        grpServer.Controls.Add(lblStatus)

        Dim grpAuth As New GroupBox() With {
            .Text = "2. Super Admin Authorization (Required to Save)",
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(27, 67, 50),
            .Location = New Point(16, 298),
            .Size = New Size(468, 114)
        }
        Me.Controls.Add(grpAuth)

        grpAuth.Controls.Add(New Label() With {
            .Text = "An active Super Admin login on the target server must verify before saving.",
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Regular),
            .ForeColor = Color.FromArgb(75, 85, 99),
            .AutoSize = True,
            .Location = New Point(14, 22)
        })

        grpAuth.Controls.Add(New Label() With {.Text = "Super Admin User:", .Font = lblFont, .ForeColor = Color.Black, .AutoSize = True, .Location = New Point(14, 48)})
        txtAdminUser = New TextBox() With {.Font = lblFont, .Location = New Point(135, 45), .Size = New Size(317, 23)}
        grpAuth.Controls.Add(txtAdminUser)

        grpAuth.Controls.Add(New Label() With {.Text = "Password:", .Font = lblFont, .ForeColor = Color.Black, .AutoSize = True, .Location = New Point(14, 80)})
        txtAdminPass = New TextBox() With {.Font = lblFont, .Location = New Point(135, 77), .Size = New Size(317, 23), .PasswordChar = "*"c}
        grpAuth.Controls.Add(txtAdminPass)

        btnResetLocal = New Button() With {
            .Text = "Reset to localhost",
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Regular),
            .BackColor = Color.White,
            .ForeColor = Color.FromArgb(55, 65, 81),
            .FlatStyle = FlatStyle.Flat,
            .Location = New Point(16, 424),
            .Size = New Size(130, 32)
        }
        AddHandler btnResetLocal.Click, AddressOf btnResetLocal_Click
        Me.Controls.Add(btnResetLocal)

        btnSave = New Button() With {
            .Text = "Verify && Save",
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .BackColor = Color.FromArgb(60, 137, 66),
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Location = New Point(268, 424),
            .Size = New Size(120, 32)
        }
        btnSave.FlatAppearance.BorderSize = 0
        AddHandler btnSave.Click, AddressOf btnSave_Click
        Me.Controls.Add(btnSave)

        btnCancel = New Button() With {
            .Text = "Cancel",
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Regular),
            .BackColor = Color.FromArgb(229, 231, 235),
            .ForeColor = Color.FromArgb(31, 41, 55),
            .FlatStyle = FlatStyle.Flat,
            .Location = New Point(396, 424),
            .Size = New Size(88, 32)
        }
        btnCancel.FlatAppearance.BorderSize = 0
        AddHandler btnCancel.Click, Sub(s, e)
                                       Me.DialogResult = DialogResult.Cancel
                                       Me.Close()
                                   End Sub
        Me.Controls.Add(btnCancel)

        Me.AcceptButton = btnSave
        Me.CancelButton = btnCancel
    End Sub

    Private Sub CaptureBaseLayout(parent As Control)
        For Each c As Control In parent.Controls
            _baseStates.Add(New BaseCtrlState With {
                .Ctrl = c,
                .Bounds = c.Bounds,
                .FontSize = c.Font.Size,
                .FontFamilyName = c.Font.FontFamily.Name,
                .Style = c.Font.Style,
                .IsAutoSize = c.AutoSize,
                .IsHeaderPanel = (c.Dock = DockStyle.Top)
            })
            If c.Controls.Count > 0 Then
                CaptureBaseLayout(c)
            End If
        Next
    End Sub

    Private Sub OnDisplaySettingsChanged(sender As Object, e As EventArgs)
        If Me.IsDisposed OrElse Not Me.IsHandleCreated Then Return
        If Me.InvokeRequired Then
            Me.BeginInvoke(New MethodInvoker(AddressOf ApplyResponsiveScale))
        Else
            ApplyResponsiveScale()
        End If
    End Sub

    Public Sub ApplyResponsiveScale()
        Dim scr As Screen = Screen.FromControl(Me)
        Dim wa As Rectangle = scr.WorkingArea
        Dim rawScale As Single = 1.0F
        If wa.Width < 1920 OrElse wa.Height < 1080 Then
            rawScale = Math.Min(CSng(wa.Width) / 1920.0F, CSng(wa.Height) / 1080.0F)
        End If
        Dim s As Single = Math.Max(0.72F, Math.Min(1.0F, rawScale * 1.15F))
        Dim maxScaleH As Single = CSng(Math.Max(300, wa.Height - 40)) / CSng(BASE_H)
        Dim maxScaleW As Single = CSng(Math.Max(360, wa.Width - 40)) / CSng(BASE_W)
        s = Math.Min(s, Math.Min(maxScaleW, maxScaleH))
        If wa.Width >= 1920 AndAlso wa.Height >= 1080 Then s = 1.0F

        Dim fw As Integer = CInt(BASE_W * s)
        Dim fh As Integer = CInt(BASE_H * s)
        Me.AutoScaleMode = AutoScaleMode.None
        Me.ClientSize = New Size(fw, fh)

        For Each st In _baseStates
            If st.IsHeaderPanel Then
                st.Ctrl.Height = Math.Max(36, CInt(st.Bounds.Height * s))
            Else
                st.Ctrl.Location = New Point(CInt(st.Bounds.X * s), CInt(st.Bounds.Y * s))
                If Not st.IsAutoSize Then
                    st.Ctrl.Size = New Size(Math.Max(20, CInt(st.Bounds.Width * s)), Math.Max(18, CInt(st.Bounds.Height * s)))
                End If
            End If
            st.Ctrl.Font = New Font(st.FontFamilyName, Math.Max(7.25F, st.FontSize * s), st.Style)
        Next

        Me.StartPosition = FormStartPosition.Manual
        Me.Location = New Point(
            wa.Left + (wa.Width - Me.Width) \ 2,
            wa.Top + (wa.Height - Me.Height) \ 2)
    End Sub

    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
        RemoveHandler SystemEvents.DisplaySettingsChanged, AddressOf OnDisplaySettingsChanged
        MyBase.OnFormClosed(e)
    End Sub

    Private Sub LoadCurrentSettings()
        Dim cfg As DbConfigSettings = DbConfigManager.LoadConfig()
        txtServer.Text = cfg.Server
        txtPort.Text = cfg.Port.ToString()
        txtDatabase.Text = cfg.Database
        txtDbUser.Text = cfg.Username
        txtDbPassword.Text = cfg.Password
    End Sub

    Private Sub chkShowDbPass_CheckedChanged(sender As Object, e As EventArgs)
        txtDbPassword.PasswordChar = If(chkShowDbPass.Checked, ChrW(0), "*"c)
    End Sub

    Private Sub btnResetLocal_Click(sender As Object, e As EventArgs)
        txtServer.Text = "localhost"
        txtPort.Text = "3306"
        txtDatabase.Text = "barangay_maly"
        txtDbUser.Text = "root"
        txtDbPassword.Text = ""
        lblStatus.ForeColor = Color.FromArgb(75, 85, 99)
        lblStatus.Text = "Fields reset to localhost defaults. Enter Super Admin credentials to save."
    End Sub

    Private Function TryBuildSettingsFromInputs(ByRef settings As DbConfigSettings, ByRef validationError As String) As Boolean
        validationError = ""
        settings = Nothing

        Dim serverVal As String = txtServer.Text.Trim()
        Dim dbVal As String = txtDatabase.Text.Trim()
        Dim userVal As String = txtDbUser.Text.Trim()
        Dim portNum As Integer = 0

        If String.IsNullOrWhiteSpace(serverVal) Then
            validationError = "Please enter the Server IP or Hostname."
            Return False
        End If
        If Not Integer.TryParse(txtPort.Text.Trim(), portNum) OrElse portNum < 1 OrElse portNum > 65535 Then
            validationError = "Please enter a valid port number (1 - 65535)."
            Return False
        End If
        If String.IsNullOrWhiteSpace(dbVal) Then
            validationError = "Please enter the Database Name."
            Return False
        End If
        If String.IsNullOrWhiteSpace(userVal) Then
            validationError = "Please enter the MySQL Username."
            Return False
        End If

        settings = New DbConfigSettings With {
            .Server = serverVal,
            .Port = portNum,
            .Database = dbVal,
            .Username = userVal,
            .Password = txtDbPassword.Text
        }
        Return True
    End Function

    Private Sub btnTestConnection_Click(sender As Object, e As EventArgs)
        Dim candidate As DbConfigSettings = Nothing
        Dim valErr As String = ""
        If Not TryBuildSettingsFromInputs(candidate, valErr) Then
            lblStatus.ForeColor = Color.Firebrick
            lblStatus.Text = valErr
            MessageBox.Show(valErr, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Me.Cursor = Cursors.WaitCursor
        lblStatus.ForeColor = Color.FromArgb(30, 64, 175)
        lblStatus.Text = "Testing connection to " & candidate.Server & ":" & candidate.Port & "..."
        Application.DoEvents()

        Dim connErr As String = ""
        Dim ok As Boolean = DbConfigManager.TestConnection(candidate, connErr)
        Me.Cursor = Cursors.Default

        If ok Then
            lblStatus.ForeColor = Color.FromArgb(22, 101, 52)
            lblStatus.Text = "Connection successful! Verified UserAccounts table on target server."
            MessageBox.Show("Connection to '" & candidate.Server & ":" & candidate.Port & "' (" & candidate.Database & ") succeeded!",
                            "Test Connection Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            lblStatus.ForeColor = Color.Firebrick
            lblStatus.Text = "Connection failed."
            MessageBox.Show("Connection failed: " & connErr,
                            "Test Connection Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs)
        Dim candidate As DbConfigSettings = Nothing
        Dim valErr As String = ""
        If Not TryBuildSettingsFromInputs(candidate, valErr) Then
            MessageBox.Show(valErr, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim adminUser As String = txtAdminUser.Text.Trim()
        Dim adminPass As String = txtAdminPass.Text

        Me.Cursor = Cursors.WaitCursor
        lblStatus.ForeColor = Color.FromArgb(30, 64, 175)
        lblStatus.Text = "Verifying Super Admin on target server..."
        Application.DoEvents()

        Dim verifiedUserId As Integer = -1
        Dim authErr As String = ""
        Dim authorized As Boolean = DbConfigManager.VerifySuperAdminOnTarget(candidate, adminUser, adminPass, verifiedUserId, authErr)
        Me.Cursor = Cursors.Default

        If Not authorized Then
            lblStatus.ForeColor = Color.Firebrick
            lblStatus.Text = "Verification failed. Existing configuration unchanged."
            MessageBox.Show(authErr, "Authorization Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtAdminPass.Clear()
            txtAdminPass.Focus()
            Return
        End If

        Try
            DbConfigManager.SaveConfig(candidate)
            GlobalAuditLogger.LogLogin(
                "ServerConfig_Form",
                "UPDATE SERVER CONFIG",
                "Super Admin updated database server configuration to " & candidate.Server & ":" & candidate.Port & "/" & candidate.Database & ".",
                verifiedUserId,
                adminUser)

            lblStatus.ForeColor = Color.FromArgb(22, 101, 52)
            lblStatus.Text = "Encrypted configuration saved to dbconfig.dat."
            MessageBox.Show("Server configuration saved securely to dbconfig.dat." & vbCrLf &
                            "Target Server: " & candidate.Server & ":" & candidate.Port & " (" & candidate.Database & ")",
                            "Server Settings Saved", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            lblStatus.ForeColor = Color.Firebrick
            lblStatus.Text = "Failed to save configuration."
            MessageBox.Show("Error saving server configuration: " & ex.Message,
                            "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
