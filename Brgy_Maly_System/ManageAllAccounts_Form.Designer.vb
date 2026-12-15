<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ManageAllAccounts_Form
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.FillPanel = New System.Windows.Forms.Panel()
        Me.Generate = New System.Windows.Forms.PictureBox()
        Me.txtSecCode = New System.Windows.Forms.TextBox()
        Me.lblSecCode = New System.Windows.Forms.Label()
        Me.dgvFormsToAccess = New System.Windows.Forms.DataGridView()
        Me.btnArchieve = New System.Windows.Forms.Button()
        Me.btnEdit = New System.Windows.Forms.Button()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.lblRole = New System.Windows.Forms.Label()
        Me.cbRole = New System.Windows.Forms.ComboBox()
        Me.txtPass = New System.Windows.Forms.TextBox()
        Me.lblPass = New System.Windows.Forms.Label()
        Me.txtUname = New System.Windows.Forms.TextBox()
        Me.lblUname = New System.Windows.Forms.Label()
        Me.txtLname = New System.Windows.Forms.TextBox()
        Me.txtFname = New System.Windows.Forms.TextBox()
        Me.lblLname = New System.Windows.Forms.Label()
        Me.lblFname = New System.Windows.Forms.Label()
        Me.dgvAccounts = New System.Windows.Forms.DataGridView()
        Me.lblSearch = New System.Windows.Forms.Label()
        Me.BtnSearch = New System.Windows.Forms.Button()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.AccountManagementLbl = New System.Windows.Forms.Label()
        Me.lblCaptain = New System.Windows.Forms.Label()
        Me.cbYes = New System.Windows.Forms.CheckBox()
        Me.cbNo = New System.Windows.Forms.CheckBox()
        Me.FillPanel.SuspendLayout()
        CType(Me.Generate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvFormsToAccess, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvAccounts, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'FillPanel
        '
        Me.FillPanel.BackColor = System.Drawing.Color.Transparent
        Me.FillPanel.Controls.Add(Me.cbNo)
        Me.FillPanel.Controls.Add(Me.cbYes)
        Me.FillPanel.Controls.Add(Me.lblCaptain)
        Me.FillPanel.Controls.Add(Me.Generate)
        Me.FillPanel.Controls.Add(Me.txtSecCode)
        Me.FillPanel.Controls.Add(Me.lblSecCode)
        Me.FillPanel.Controls.Add(Me.dgvFormsToAccess)
        Me.FillPanel.Controls.Add(Me.btnArchieve)
        Me.FillPanel.Controls.Add(Me.btnEdit)
        Me.FillPanel.Controls.Add(Me.btnAdd)
        Me.FillPanel.Controls.Add(Me.lblRole)
        Me.FillPanel.Controls.Add(Me.cbRole)
        Me.FillPanel.Controls.Add(Me.txtPass)
        Me.FillPanel.Controls.Add(Me.lblPass)
        Me.FillPanel.Controls.Add(Me.txtUname)
        Me.FillPanel.Controls.Add(Me.lblUname)
        Me.FillPanel.Controls.Add(Me.txtLname)
        Me.FillPanel.Controls.Add(Me.txtFname)
        Me.FillPanel.Controls.Add(Me.lblLname)
        Me.FillPanel.Controls.Add(Me.lblFname)
        Me.FillPanel.Controls.Add(Me.dgvAccounts)
        Me.FillPanel.Controls.Add(Me.lblSearch)
        Me.FillPanel.Controls.Add(Me.BtnSearch)
        Me.FillPanel.Controls.Add(Me.txtSearch)
        Me.FillPanel.Controls.Add(Me.AccountManagementLbl)
        Me.FillPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FillPanel.Location = New System.Drawing.Point(0, 0)
        Me.FillPanel.Name = "FillPanel"
        Me.FillPanel.Size = New System.Drawing.Size(1700, 1004)
        Me.FillPanel.TabIndex = 0
        '
        'Generate
        '
        Me.Generate.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Generate.Image = Global.Brgy_Maly_System.My.Resources.Resources.security_generate
        Me.Generate.Location = New System.Drawing.Point(1415, 627)
        Me.Generate.Name = "Generate"
        Me.Generate.Size = New System.Drawing.Size(30, 32)
        Me.Generate.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.Generate.TabIndex = 35
        Me.Generate.TabStop = False
        '
        'txtSecCode
        '
        Me.txtSecCode.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.txtSecCode.Font = New System.Drawing.Font("Arial", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSecCode.Location = New System.Drawing.Point(833, 627)
        Me.txtSecCode.Name = "txtSecCode"
        Me.txtSecCode.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtSecCode.Size = New System.Drawing.Size(612, 32)
        Me.txtSecCode.TabIndex = 15
        '
        'lblSecCode
        '
        Me.lblSecCode.AutoSize = True
        Me.lblSecCode.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSecCode.Location = New System.Drawing.Point(829, 602)
        Me.lblSecCode.Name = "lblSecCode"
        Me.lblSecCode.Size = New System.Drawing.Size(141, 22)
        Me.lblSecCode.TabIndex = 14
        Me.lblSecCode.Text = "Security Code"
        '
        'dgvFormsToAccess
        '
        Me.dgvFormsToAccess.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(181, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(124, Byte), Integer))
        Me.dgvFormsToAccess.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvFormsToAccess.Location = New System.Drawing.Point(57, 724)
        Me.dgvFormsToAccess.Name = "dgvFormsToAccess"
        Me.dgvFormsToAccess.Size = New System.Drawing.Size(1583, 268)
        Me.dgvFormsToAccess.TabIndex = 13
        '
        'btnArchieve
        '
        Me.btnArchieve.BackColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnArchieve.FlatAppearance.BorderSize = 0
        Me.btnArchieve.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnArchieve.Font = New System.Drawing.Font("Arial Narrow", 15.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnArchieve.Location = New System.Drawing.Point(1473, 612)
        Me.btnArchieve.Name = "btnArchieve"
        Me.btnArchieve.Size = New System.Drawing.Size(174, 32)
        Me.btnArchieve.TabIndex = 12
        Me.btnArchieve.Text = "Archieve Account"
        Me.btnArchieve.UseVisualStyleBackColor = False
        '
        'btnEdit
        '
        Me.btnEdit.BackColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnEdit.FlatAppearance.BorderSize = 0
        Me.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEdit.Font = New System.Drawing.Font("Arial Narrow", 15.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEdit.Location = New System.Drawing.Point(1473, 547)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(174, 32)
        Me.btnEdit.TabIndex = 11
        Me.btnEdit.Text = "Edit Account"
        Me.btnEdit.UseVisualStyleBackColor = False
        '
        'btnAdd
        '
        Me.btnAdd.BackColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnAdd.FlatAppearance.BorderSize = 0
        Me.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAdd.Font = New System.Drawing.Font("Arial Narrow", 15.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAdd.Location = New System.Drawing.Point(1473, 482)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(174, 32)
        Me.btnAdd.TabIndex = 10
        Me.btnAdd.Text = "Add Account"
        Me.btnAdd.UseVisualStyleBackColor = False
        '
        'lblRole
        '
        Me.lblRole.AutoSize = True
        Me.lblRole.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRole.Location = New System.Drawing.Point(57, 598)
        Me.lblRole.Name = "lblRole"
        Me.lblRole.Size = New System.Drawing.Size(51, 22)
        Me.lblRole.TabIndex = 0
        Me.lblRole.Text = "Role"
        '
        'cbRole
        '
        Me.cbRole.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.cbRole.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbRole.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbRole.FormattingEnabled = True
        Me.cbRole.Items.AddRange(New Object() {"Super Admin", "Admin"})
        Me.cbRole.Location = New System.Drawing.Point(57, 624)
        Me.cbRole.Name = "cbRole"
        Me.cbRole.Size = New System.Drawing.Size(612, 35)
        Me.cbRole.TabIndex = 9
        '
        'txtPass
        '
        Me.txtPass.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.txtPass.Font = New System.Drawing.Font("Arial", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPass.Location = New System.Drawing.Point(833, 547)
        Me.txtPass.Name = "txtPass"
        Me.txtPass.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPass.Size = New System.Drawing.Size(612, 32)
        Me.txtPass.TabIndex = 8
        '
        'lblPass
        '
        Me.lblPass.AutoSize = True
        Me.lblPass.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPass.Location = New System.Drawing.Point(829, 522)
        Me.lblPass.Name = "lblPass"
        Me.lblPass.Size = New System.Drawing.Size(103, 22)
        Me.lblPass.TabIndex = 0
        Me.lblPass.Text = "Password"
        '
        'txtUname
        '
        Me.txtUname.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.txtUname.Font = New System.Drawing.Font("Arial", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUname.Location = New System.Drawing.Point(57, 547)
        Me.txtUname.Name = "txtUname"
        Me.txtUname.Size = New System.Drawing.Size(612, 32)
        Me.txtUname.TabIndex = 6
        '
        'lblUname
        '
        Me.lblUname.AutoSize = True
        Me.lblUname.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUname.Location = New System.Drawing.Point(57, 522)
        Me.lblUname.Name = "lblUname"
        Me.lblUname.Size = New System.Drawing.Size(104, 22)
        Me.lblUname.TabIndex = 0
        Me.lblUname.Text = "Username"
        '
        'txtLname
        '
        Me.txtLname.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.txtLname.Font = New System.Drawing.Font("Arial", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLname.Location = New System.Drawing.Point(833, 461)
        Me.txtLname.Name = "txtLname"
        Me.txtLname.Size = New System.Drawing.Size(612, 32)
        Me.txtLname.TabIndex = 5
        '
        'txtFname
        '
        Me.txtFname.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.txtFname.Font = New System.Drawing.Font("Arial", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFname.Location = New System.Drawing.Point(57, 461)
        Me.txtFname.Name = "txtFname"
        Me.txtFname.Size = New System.Drawing.Size(612, 32)
        Me.txtFname.TabIndex = 4
        '
        'lblLname
        '
        Me.lblLname.AutoSize = True
        Me.lblLname.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLname.Location = New System.Drawing.Point(829, 436)
        Me.lblLname.Name = "lblLname"
        Me.lblLname.Size = New System.Drawing.Size(107, 22)
        Me.lblLname.TabIndex = 0
        Me.lblLname.Text = "Last Name"
        '
        'lblFname
        '
        Me.lblFname.AutoSize = True
        Me.lblFname.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFname.Location = New System.Drawing.Point(57, 436)
        Me.lblFname.Name = "lblFname"
        Me.lblFname.Size = New System.Drawing.Size(109, 22)
        Me.lblFname.TabIndex = 0
        Me.lblFname.Text = "First Name"
        '
        'dgvAccounts
        '
        Me.dgvAccounts.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(181, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(124, Byte), Integer))
        Me.dgvAccounts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvAccounts.Location = New System.Drawing.Point(57, 145)
        Me.dgvAccounts.Name = "dgvAccounts"
        Me.dgvAccounts.Size = New System.Drawing.Size(1583, 270)
        Me.dgvAccounts.TabIndex = 3
        '
        'lblSearch
        '
        Me.lblSearch.AutoSize = True
        Me.lblSearch.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSearch.Location = New System.Drawing.Point(53, 82)
        Me.lblSearch.Name = "lblSearch"
        Me.lblSearch.Size = New System.Drawing.Size(135, 22)
        Me.lblSearch.TabIndex = 0
        Me.lblSearch.Text = "Search Users"
        '
        'BtnSearch
        '
        Me.BtnSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.BtnSearch.FlatAppearance.BorderSize = 0
        Me.BtnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnSearch.Font = New System.Drawing.Font("Arial Narrow", 15.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnSearch.Location = New System.Drawing.Point(1513, 107)
        Me.BtnSearch.Name = "BtnSearch"
        Me.BtnSearch.Size = New System.Drawing.Size(127, 32)
        Me.BtnSearch.TabIndex = 2
        Me.BtnSearch.Text = "Search"
        Me.BtnSearch.UseVisualStyleBackColor = False
        '
        'txtSearch
        '
        Me.txtSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.txtSearch.Font = New System.Drawing.Font("Arial", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearch.Location = New System.Drawing.Point(57, 107)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(1450, 32)
        Me.txtSearch.TabIndex = 1
        '
        'AccountManagementLbl
        '
        Me.AccountManagementLbl.AutoSize = True
        Me.AccountManagementLbl.Font = New System.Drawing.Font("Arial", 26.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AccountManagementLbl.Location = New System.Drawing.Point(710, 14)
        Me.AccountManagementLbl.Name = "AccountManagementLbl"
        Me.AccountManagementLbl.Size = New System.Drawing.Size(371, 41)
        Me.AccountManagementLbl.TabIndex = 0
        Me.AccountManagementLbl.Text = "Account Management"
        '
        'lblCaptain
        '
        Me.lblCaptain.AutoSize = True
        Me.lblCaptain.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCaptain.Location = New System.Drawing.Point(57, 672)
        Me.lblCaptain.Name = "lblCaptain"
        Me.lblCaptain.Size = New System.Drawing.Size(81, 22)
        Me.lblCaptain.TabIndex = 0
        Me.lblCaptain.Text = "Captain"
        '
        'cbYes
        '
        Me.cbYes.AutoSize = True
        Me.cbYes.BackColor = System.Drawing.Color.Transparent
        Me.cbYes.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbYes.Location = New System.Drawing.Point(164, 696)
        Me.cbYes.Name = "cbYes"
        Me.cbYes.Size = New System.Drawing.Size(52, 22)
        Me.cbYes.TabIndex = 16
        Me.cbYes.Text = "Yes"
        Me.cbYes.UseVisualStyleBackColor = False
        '
        'cbNo
        '
        Me.cbNo.AutoSize = True
        Me.cbNo.BackColor = System.Drawing.Color.Transparent
        Me.cbNo.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbNo.Location = New System.Drawing.Point(287, 696)
        Me.cbNo.Name = "cbNo"
        Me.cbNo.Size = New System.Drawing.Size(47, 22)
        Me.cbNo.TabIndex = 17
        Me.cbNo.Text = "No"
        Me.cbNo.UseVisualStyleBackColor = False
        '
        'ManageAllAccounts_Form
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1700, 1004)
        Me.Controls.Add(Me.FillPanel)
        Me.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "ManageAllAccounts_Form"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = " "
        Me.FillPanel.ResumeLayout(False)
        Me.FillPanel.PerformLayout()
        CType(Me.Generate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvFormsToAccess, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvAccounts, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents FillPanel As Panel
    Friend WithEvents AccountManagementLbl As Label
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents BtnSearch As Button
    Friend WithEvents dgvAccounts As DataGridView
    Friend WithEvents lblSearch As Label
    Friend WithEvents lblUname As Label
    Friend WithEvents txtLname As TextBox
    Friend WithEvents txtFname As TextBox
    Friend WithEvents lblLname As Label
    Friend WithEvents lblFname As Label
    Friend WithEvents txtPass As TextBox
    Friend WithEvents lblPass As Label
    Friend WithEvents txtUname As TextBox
    Friend WithEvents cbRole As ComboBox
    Friend WithEvents lblRole As Label
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnArchieve As Button
    Friend WithEvents dgvFormsToAccess As DataGridView
    Friend WithEvents txtSecCode As TextBox
    Friend WithEvents lblSecCode As Label
    Friend WithEvents Generate As PictureBox
    Friend WithEvents cbNo As CheckBox
    Friend WithEvents cbYes As CheckBox
    Friend WithEvents lblCaptain As Label
End Class
