Imports Microsoft.Win32

''' <summary>
''' Responsive UI Manager specifically for ManageAllAccounts_Form.
''' Automatically scales layout while maintaining compact 30x32 original size for Generate PictureBox.
''' </summary>
Public Class ManageAllAccountsResponsiveManager

    Private Const ORIGINAL_WIDTH As Integer = 1700
    Private Const ORIGINAL_HEIGHT As Integer = 1004

    Private ReadOnly _form As ManageAllAccounts_Form
    Private resizeTimer As New System.Windows.Forms.Timer()
    Private isLayoutCalculated As Boolean = False

    Public Sub New(form As ManageAllAccounts_Form)
        _form = form
    End Sub

    Public Sub Initialize()
        _form.FillPanel.Size = New Size(_form.ClientSize.Width, _form.ClientSize.Height)
        _form.FillPanel.Location = New Point(0, 0)
        _form.FillPanel.Dock = DockStyle.Fill
        _form.FillPanel.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right

        resizeTimer.Interval = 300
        AddHandler resizeTimer.Tick, AddressOf ResizeTimer_Tick
        AddHandler _form.Resize, AddressOf Form_Resize
        AddHandler SystemEvents.DisplaySettingsChanged, AddressOf SystemDisplayChanged

        _form.FillPanel.PerformLayout()
        Application.DoEvents()
        CalculateAndApplyLayout()

        isLayoutCalculated = True
    End Sub

    Private Sub SystemDisplayChanged(sender As Object, e As EventArgs)
        CalculateAndApplyLayout()
    End Sub

    Private Sub Form_Resize(sender As Object, e As EventArgs)
        If Not isLayoutCalculated Then Exit Sub
        resizeTimer.Stop()
        resizeTimer.Start()
    End Sub

    Private Sub ResizeTimer_Tick(sender As Object, e As EventArgs)
        resizeTimer.Stop()
        CalculateAndApplyLayout()
    End Sub

    Public Sub CalculateAndApplyLayout()
        Dim panelWidth As Integer = _form.ClientSize.Width
        Dim panelHeight As Integer = _form.ClientSize.Height

        If panelWidth < 100 OrElse panelHeight < 100 Then Exit Sub

        Dim widthScale As Single = CSng(panelWidth) / ORIGINAL_WIDTH
        Dim heightScale As Single = CSng(panelHeight) / ORIGINAL_HEIGHT
        Dim scaleFactor As Single = Math.Min(widthScale, heightScale)

        _form.FillPanel.Size = New Size(panelWidth, panelHeight)
        _form.FillPanel.Location = New Point(0, 0)

        PositionTitleSection(panelWidth, panelHeight, scaleFactor)
        PositionSearchSection(panelWidth, panelHeight, scaleFactor)
        PositionAccountsGrid(panelWidth, panelHeight)
        PositionFormFields(panelWidth, panelHeight, scaleFactor)
        PositionRoleSection(panelWidth, panelHeight, scaleFactor)
        PositionCaptainSection(panelWidth, panelHeight, scaleFactor)
        PositionSecurityCodeSection(panelWidth, panelHeight, scaleFactor)
        PositionActionButtons(panelWidth, panelHeight, scaleFactor)
        PositionPermissionsGrid(panelWidth, panelHeight, scaleFactor)
    End Sub

    Private Sub PositionTitleSection(panelWidth As Integer, panelHeight As Integer, scaleFactor As Single)
        _form.AccountManagementLbl.Location = New Point(CInt(panelWidth * 0.418), CInt(panelHeight * 0.014))
        _form.AccountManagementLbl.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        _form.AccountManagementLbl.Font = New Font("Arial", 26.25F * scaleFactor, FontStyle.Bold)
        _form.AccountManagementLbl.AutoSize = True
    End Sub

    Private Sub PositionSearchSection(panelWidth As Integer, panelHeight As Integer, scaleFactor As Single)
        _form.lblSearch.Location = New Point(CInt(panelWidth * 0.031), CInt(panelHeight * 0.082))
        _form.lblSearch.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        _form.lblSearch.Font = New Font("Arial", 14.25F * scaleFactor, FontStyle.Bold)
        _form.lblSearch.AutoSize = True

        _form.txtSearch.Location = New Point(CInt(panelWidth * 0.034), CInt(panelHeight * 0.107))
        _form.txtSearch.Size = New Size(CInt(panelWidth * 0.853), CInt(panelHeight * 0.032))
        _form.txtSearch.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        _form.txtSearch.Font = New Font("Arial", 15.75F * scaleFactor, FontStyle.Regular)

        _form.BtnSearch.Location = New Point(CInt(panelWidth * 0.89), CInt(panelHeight * 0.107))
        _form.BtnSearch.Size = New Size(CInt(panelWidth * 0.075), CInt(panelHeight * 0.032))
        _form.BtnSearch.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        _form.BtnSearch.Font = New Font("Arial Narrow", 15.75F * scaleFactor, FontStyle.Bold Or FontStyle.Italic)
        _form.BtnSearch.Cursor = Cursors.Hand
    End Sub

    Private Sub PositionAccountsGrid(panelWidth As Integer, panelHeight As Integer)
        _form.dgvAccounts.Location = New Point(CInt(panelWidth * 0.034), CInt(panelHeight * 0.144))
        _form.dgvAccounts.Size = New Size(CInt(panelWidth * 0.931), CInt(panelHeight * 0.269))
        _form.dgvAccounts.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
    End Sub

    Private Sub PositionFormFields(panelWidth As Integer, panelHeight As Integer, scaleFactor As Single)
        Dim leftX As Integer = CInt(panelWidth * 0.034)
        Dim rightX As Integer = CInt(panelWidth * 0.49)
        Dim fieldWidth As Integer = CInt(panelWidth * 0.36)
        Dim fieldHeight As Integer = CInt(panelHeight * 0.032)

        ' First Name
        _form.lblFname.Location = New Point(leftX, CInt(panelHeight * 0.434))
        _form.lblFname.Font = New Font("Arial", 14.25F * scaleFactor, FontStyle.Bold)
        _form.lblFname.AutoSize = True

        _form.txtFname.Location = New Point(leftX, CInt(panelHeight * 0.459))
        _form.txtFname.Size = New Size(fieldWidth, fieldHeight)
        _form.txtFname.Font = New Font("Arial", 15.75F * scaleFactor, FontStyle.Regular)

        ' Last Name
        _form.lblLname.Location = New Point(rightX, CInt(panelHeight * 0.434))
        _form.lblLname.Font = New Font("Arial", 14.25F * scaleFactor, FontStyle.Bold)
        _form.lblLname.AutoSize = True

        _form.txtLname.Location = New Point(rightX, CInt(panelHeight * 0.459))
        _form.txtLname.Size = New Size(fieldWidth, fieldHeight)
        _form.txtLname.Font = New Font("Arial", 15.75F * scaleFactor, FontStyle.Regular)

        ' Username
        _form.lblUname.Location = New Point(leftX, CInt(panelHeight * 0.52))
        _form.lblUname.Font = New Font("Arial", 14.25F * scaleFactor, FontStyle.Bold)
        _form.lblUname.AutoSize = True

        _form.txtUname.Location = New Point(leftX, CInt(panelHeight * 0.545))
        _form.txtUname.Size = New Size(fieldWidth, fieldHeight)
        _form.txtUname.Font = New Font("Arial", 15.75F * scaleFactor, FontStyle.Regular)

        ' Password
        _form.lblPass.Location = New Point(rightX, CInt(panelHeight * 0.52))
        _form.lblPass.Font = New Font("Arial", 14.25F * scaleFactor, FontStyle.Bold)
        _form.lblPass.AutoSize = True

        _form.txtPass.Location = New Point(rightX, CInt(panelHeight * 0.545))
        _form.txtPass.Size = New Size(fieldWidth, fieldHeight)
        _form.txtPass.Font = New Font("Arial", 15.75F * scaleFactor, FontStyle.Regular)
    End Sub

    Private Sub PositionRoleSection(panelWidth As Integer, panelHeight As Integer, scaleFactor As Single)
        Dim leftX As Integer = CInt(panelWidth * 0.034)
        Dim fieldWidth As Integer = CInt(panelWidth * 0.36)

        _form.lblRole.Location = New Point(leftX, CInt(panelHeight * 0.596))
        _form.lblRole.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        _form.lblRole.Font = New Font("Arial", 14.25F * scaleFactor, FontStyle.Bold)
        _form.lblRole.AutoSize = True

        _form.cbRole.Location = New Point(leftX, CInt(panelHeight * 0.622))
        _form.cbRole.Size = New Size(fieldWidth, CInt(panelHeight * 0.035))
        _form.cbRole.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        _form.cbRole.Font = New Font("Arial", 18.0F * scaleFactor, FontStyle.Regular)
    End Sub

    ''' <summary>
    ''' Positions the "Barangay Captain" label and Yes/No checkboxes.
    ''' Designer: lblCaptain at (57,672), cbYes at (164,696), cbNo at (287,696)
    ''' Visible only when cbRole = "Super Admin".
    ''' </summary>
    Private Sub PositionCaptainSection(panelWidth As Integer, panelHeight As Integer, scaleFactor As Single)
        Dim leftX As Integer = CInt(panelWidth * 0.034)

        _form.lblCaptain.Location = New Point(leftX, CInt(panelHeight * 0.669))
        _form.lblCaptain.Font = New Font("Arial", 14.25F * scaleFactor, FontStyle.Bold)
        _form.lblCaptain.AutoSize = True

        _form.cbYes.Location = New Point(CInt(panelWidth * 0.096), CInt(panelHeight * 0.693))
        _form.cbYes.Font = New Font("Arial", 12.0F * scaleFactor, FontStyle.Regular)
        _form.cbYes.AutoSize = True

        _form.cbNo.Location = New Point(CInt(panelWidth * 0.169), CInt(panelHeight * 0.693))
        _form.cbNo.Font = New Font("Arial", 12.0F * scaleFactor, FontStyle.Regular)
        _form.cbNo.AutoSize = True
    End Sub

    ''' <summary>
    ''' Positions Security Code Label, TextBox (Unmasked), and compact 30x32 PictureBox
    ''' </summary>
    Private Sub PositionSecurityCodeSection(panelWidth As Integer, panelHeight As Integer, scaleFactor As Single)
        Dim rightX As Integer = CInt(panelWidth * 0.49)
        Dim fieldHeight As Integer = CInt(panelHeight * 0.032)
        Dim picWidth As Integer = Math.Max(24, CInt(30 * scaleFactor))
        Dim picHeight As Integer = Math.Max(24, CInt(32 * scaleFactor))
        Dim txtWidth As Integer = CInt(panelWidth * 0.36) - picWidth - CInt(panelWidth * 0.008)
        Dim labelY As Integer = CInt(panelHeight * 0.596)
        Dim inputY As Integer = CInt(panelHeight * 0.622)

        If _form.lblSecCode IsNot Nothing Then
            _form.lblSecCode.Location = New Point(rightX, labelY)
            _form.lblSecCode.Font = New Font("Arial", 14.25F * scaleFactor, FontStyle.Bold)
            _form.lblSecCode.AutoSize = True
        End If

        If _form.txtSecCode IsNot Nothing Then
            _form.txtSecCode.Location = New Point(rightX, inputY)
            _form.txtSecCode.Size = New Size(txtWidth, fieldHeight)
            _form.txtSecCode.Font = New Font("Arial", 15.75F * scaleFactor, FontStyle.Regular)
            _form.txtSecCode.PasswordChar = ChrW(0)
            _form.txtSecCode.UseSystemPasswordChar = False
        End If

        If _form.Generate IsNot Nothing Then
            _form.Generate.Location = New Point(rightX + txtWidth + CInt(panelWidth * 0.008), inputY)
            _form.Generate.Size = New Size(picWidth, picHeight)
            _form.Generate.SizeMode = PictureBoxSizeMode.Zoom
            _form.Generate.Cursor = Cursors.Hand
        End If
    End Sub

    Private Sub PositionActionButtons(panelWidth As Integer, panelHeight As Integer, scaleFactor As Single)
        Dim btnWidth As Integer = CInt(panelWidth * 0.102)
        Dim btnHeight As Integer = CInt(panelHeight * 0.032)
        Dim btnX As Integer = CInt(panelWidth * 0.867)

        _form.btnAdd.Location = New Point(btnX, CInt(panelHeight * 0.48))
        _form.btnAdd.Size = New Size(btnWidth, btnHeight)
        _form.btnAdd.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        _form.btnAdd.Font = New Font("Arial Narrow", 15.75F * scaleFactor, FontStyle.Bold Or FontStyle.Italic)
        _form.btnAdd.Cursor = Cursors.Hand

        _form.btnEdit.Location = New Point(btnX, CInt(panelHeight * 0.545))
        _form.btnEdit.Size = New Size(btnWidth, btnHeight)
        _form.btnEdit.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        _form.btnEdit.Font = New Font("Arial Narrow", 15.75F * scaleFactor, FontStyle.Bold Or FontStyle.Italic)
        _form.btnEdit.Cursor = Cursors.Hand

        _form.btnArchieve.Location = New Point(btnX, CInt(panelHeight * 0.61))
        _form.btnArchieve.Size = New Size(btnWidth, btnHeight)
        _form.btnArchieve.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        _form.btnArchieve.Font = New Font("Arial Narrow", 15.75F * scaleFactor, FontStyle.Bold Or FontStyle.Italic)
        _form.btnArchieve.Cursor = Cursors.Hand
    End Sub

    Private Sub PositionPermissionsGrid(panelWidth As Integer, panelHeight As Integer, scaleFactor As Single)
        ' Grid sits below the Captain section (which adds ~7% height)
        _form.dgvFormsToAccess.Location = New Point(CInt(panelWidth * 0.034), CInt(panelHeight * 0.72))
        _form.dgvFormsToAccess.Size = New Size(CInt(panelWidth * 0.931), CInt(panelHeight * 0.255))
        _form.dgvFormsToAccess.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        _form.dgvFormsToAccess.Font = New Font("Arial", 10.0F * scaleFactor, FontStyle.Regular)
    End Sub

    Public Sub Cleanup()
        resizeTimer.Stop()
        RemoveHandler SystemEvents.DisplaySettingsChanged, AddressOf SystemDisplayChanged
        RemoveHandler _form.Resize, AddressOf Form_Resize
        RemoveHandler resizeTimer.Tick, AddressOf ResizeTimer_Tick
        resizeTimer.Dispose()
    End Sub

End Class
