<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class HouseholdViewFamily_Form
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
        Me.txtSearchAyuda = New System.Windows.Forms.TextBox()
        Me.lblSearchAyuda = New System.Windows.Forms.Label()
        Me.dgvMemberAyudas = New System.Windows.Forms.DataGridView()
        Me.lblMemberAyudas = New System.Windows.Forms.Label()
        Me.btnShowMovedOut = New System.Windows.Forms.Button()
        Me.dgvFamilyMembers = New System.Windows.Forms.DataGridView()
        Me.lblFamilyMembers = New System.Windows.Forms.Label()
        Me.pnlHouseholdInfo = New System.Windows.Forms.Panel()
        Me.lblAddressDetailsValue = New System.Windows.Forms.Label()
        Me.lblStreetValue = New System.Windows.Forms.Label()
        Me.btnBack = New System.Windows.Forms.Button()
        Me.btnEditFamily = New System.Windows.Forms.Button()
        Me.dgvFamilyHeads = New System.Windows.Forms.DataGridView()
        Me.ViewFamilylbl = New System.Windows.Forms.Label()
        Me.FillPanel.SuspendLayout()
        Me.pnlHouseholdInfo.SuspendLayout()
        CType(Me.dgvMemberAyudas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvFamilyMembers, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvFamilyHeads, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'FillPanel
        '
        Me.FillPanel.BackColor = System.Drawing.Color.Transparent
        Me.FillPanel.Controls.Add(Me.txtSearchAyuda)
        Me.FillPanel.Controls.Add(Me.lblSearchAyuda)
        Me.FillPanel.Controls.Add(Me.dgvMemberAyudas)
        Me.FillPanel.Controls.Add(Me.lblMemberAyudas)
        Me.FillPanel.Controls.Add(Me.btnShowMovedOut)
        Me.FillPanel.Controls.Add(Me.dgvFamilyMembers)
        Me.FillPanel.Controls.Add(Me.lblFamilyMembers)
        Me.FillPanel.Controls.Add(Me.pnlHouseholdInfo)
        Me.FillPanel.Controls.Add(Me.btnBack)
        Me.FillPanel.Controls.Add(Me.btnEditFamily)
        Me.FillPanel.Controls.Add(Me.dgvFamilyHeads)
        Me.FillPanel.Controls.Add(Me.ViewFamilylbl)
        Me.FillPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FillPanel.Location = New System.Drawing.Point(0, 0)
        Me.FillPanel.Name = "FillPanel"
        Me.FillPanel.Size = New System.Drawing.Size(1700, 1004)
        Me.FillPanel.TabIndex = 0
        '
        'ViewFamilylbl
        '
        Me.ViewFamilylbl.AutoSize = True
        Me.ViewFamilylbl.Font = New System.Drawing.Font("Arial", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ViewFamilylbl.Location = New System.Drawing.Point(16, 18)
        Me.ViewFamilylbl.Name = "ViewFamilylbl"
        Me.ViewFamilylbl.Size = New System.Drawing.Size(173, 32)
        Me.ViewFamilylbl.TabIndex = 0
        Me.ViewFamilylbl.Text = "View Family"
        '
        'pnlHouseholdInfo
        '
        Me.pnlHouseholdInfo.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.pnlHouseholdInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlHouseholdInfo.Controls.Add(Me.lblAddressDetailsValue)
        Me.pnlHouseholdInfo.Controls.Add(Me.lblStreetValue)
        Me.pnlHouseholdInfo.Location = New System.Drawing.Point(16, 62)
        Me.pnlHouseholdInfo.Name = "pnlHouseholdInfo"
        Me.pnlHouseholdInfo.Size = New System.Drawing.Size(1668, 86)
        Me.pnlHouseholdInfo.TabIndex = 1
        '
        'lblStreetValue
        '
        Me.lblStreetValue.AutoSize = True
        Me.lblStreetValue.Font = New System.Drawing.Font("Arial", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStreetValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(25, Byte), Integer), CType(CType(85, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.lblStreetValue.Location = New System.Drawing.Point(16, 12)
        Me.lblStreetValue.Name = "lblStreetValue"
        Me.lblStreetValue.Size = New System.Drawing.Size(260, 21)
        Me.lblStreetValue.TabIndex = 0
        Me.lblStreetValue.Text = "Street / Subdivision: -"
        '
        'lblAddressDetailsValue
        '
        Me.lblAddressDetailsValue.AutoSize = True
        Me.lblAddressDetailsValue.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAddressDetailsValue.ForeColor = System.Drawing.Color.Black
        Me.lblAddressDetailsValue.Location = New System.Drawing.Point(16, 46)
        Me.lblAddressDetailsValue.Name = "lblAddressDetailsValue"
        Me.lblAddressDetailsValue.Size = New System.Drawing.Size(550, 19)
        Me.lblAddressDetailsValue.TabIndex = 1
        Me.lblAddressDetailsValue.Text = "House #: -    |    Block #: -    |    Lot #: -    |    Phase #: -    |    Area #: -"
        '
        'dgvFamilyHeads
        '
        Me.dgvFamilyHeads.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.dgvFamilyHeads.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvFamilyHeads.Location = New System.Drawing.Point(16, 162)
        Me.dgvFamilyHeads.Name = "dgvFamilyHeads"
        Me.dgvFamilyHeads.Size = New System.Drawing.Size(1668, 280)
        Me.dgvFamilyHeads.TabIndex = 2
        '
        'btnShowMovedOut
        '
        Me.btnShowMovedOut.BackColor = System.Drawing.Color.White
        Me.btnShowMovedOut.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(209, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(219, Byte), Integer))
        Me.btnShowMovedOut.FlatAppearance.BorderSize = 1
        Me.btnShowMovedOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnShowMovedOut.Font = New System.Drawing.Font("Arial", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnShowMovedOut.ForeColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(81, Byte), Integer))
        Me.btnShowMovedOut.Location = New System.Drawing.Point(565, 452)
        Me.btnShowMovedOut.Name = "btnShowMovedOut"
        Me.btnShowMovedOut.Size = New System.Drawing.Size(261, 28)
        Me.btnShowMovedOut.TabIndex = 11
        Me.btnShowMovedOut.Text = "Show Moved-Out Relatives (0)"
        Me.btnShowMovedOut.UseVisualStyleBackColor = False
        '
        'lblFamilyMembers
        '
        Me.lblFamilyMembers.AutoSize = True
        Me.lblFamilyMembers.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFamilyMembers.Location = New System.Drawing.Point(16, 456)
        Me.lblFamilyMembers.Name = "lblFamilyMembers"
        Me.lblFamilyMembers.Size = New System.Drawing.Size(340, 19)
        Me.lblFamilyMembers.TabIndex = 3
        Me.lblFamilyMembers.Text = "Family Members (Select a family above)"
        '
        'dgvFamilyMembers
        '
        Me.dgvFamilyMembers.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.dgvFamilyMembers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvFamilyMembers.Location = New System.Drawing.Point(16, 488)
        Me.dgvFamilyMembers.Name = "dgvFamilyMembers"
        Me.dgvFamilyMembers.Size = New System.Drawing.Size(810, 405)
        Me.dgvFamilyMembers.TabIndex = 4
        '
        'lblMemberAyudas
        '
        Me.lblMemberAyudas.AutoSize = True
        Me.lblMemberAyudas.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMemberAyudas.Location = New System.Drawing.Point(848, 456)
        Me.lblMemberAyudas.Name = "lblMemberAyudas"
        Me.lblMemberAyudas.Size = New System.Drawing.Size(350, 19)
        Me.lblMemberAyudas.TabIndex = 5
        Me.lblMemberAyudas.Text = "Ayuda Claimed History (Select a member)"
        '
        'lblSearchAyuda
        '
        Me.lblSearchAyuda.AutoSize = True
        Me.lblSearchAyuda.Font = New System.Drawing.Font("Arial", 10.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSearchAyuda.Location = New System.Drawing.Point(1355, 457)
        Me.lblSearchAyuda.Name = "lblSearchAyuda"
        Me.lblSearchAyuda.Size = New System.Drawing.Size(60, 16)
        Me.lblSearchAyuda.TabIndex = 6
        Me.lblSearchAyuda.Text = "Search:"
        '
        'txtSearchAyuda
        '
        Me.txtSearchAyuda.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtSearchAyuda.Font = New System.Drawing.Font("Arial", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearchAyuda.Location = New System.Drawing.Point(1420, 454)
        Me.txtSearchAyuda.Name = "txtSearchAyuda"
        Me.txtSearchAyuda.Size = New System.Drawing.Size(264, 24)
        Me.txtSearchAyuda.TabIndex = 7
        '
        'dgvMemberAyudas
        '
        Me.dgvMemberAyudas.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.dgvMemberAyudas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvMemberAyudas.Location = New System.Drawing.Point(848, 488)
        Me.dgvMemberAyudas.Name = "dgvMemberAyudas"
        Me.dgvMemberAyudas.Size = New System.Drawing.Size(836, 405)
        Me.dgvMemberAyudas.TabIndex = 8
        '
        'btnEditFamily
        '
        Me.btnEditFamily.BackColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnEditFamily.FlatAppearance.BorderSize = 0
        Me.btnEditFamily.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEditFamily.Font = New System.Drawing.Font("Arial Narrow", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEditFamily.Location = New System.Drawing.Point(270, 916)
        Me.btnEditFamily.Name = "btnEditFamily"
        Me.btnEditFamily.Size = New System.Drawing.Size(199, 44)
        Me.btnEditFamily.TabIndex = 9
        Me.btnEditFamily.Text = "Edit Family"
        Me.btnEditFamily.UseVisualStyleBackColor = False
        '
        'btnBack
        '
        Me.btnBack.BackColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnBack.FlatAppearance.BorderSize = 0
        Me.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBack.Font = New System.Drawing.Font("Arial Narrow", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBack.Location = New System.Drawing.Point(1208, 916)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Size = New System.Drawing.Size(199, 44)
        Me.btnBack.TabIndex = 10
        Me.btnBack.Text = "Back To Main"
        Me.btnBack.UseVisualStyleBackColor = False
        '
        'HouseholdViewFamily_Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 14.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1700, 1004)
        Me.Controls.Add(Me.FillPanel)
        Me.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "HouseholdViewFamily_Form"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "HouseholdViewFamily_Form"
        Me.FillPanel.ResumeLayout(False)
        Me.FillPanel.PerformLayout()
        Me.pnlHouseholdInfo.ResumeLayout(False)
        Me.pnlHouseholdInfo.PerformLayout()
        CType(Me.dgvMemberAyudas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvFamilyMembers, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvFamilyHeads, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents FillPanel As Panel
    Friend WithEvents ViewFamilylbl As Label
    Friend WithEvents pnlHouseholdInfo As Panel
    Friend WithEvents lblStreetValue As Label
    Friend WithEvents lblAddressDetailsValue As Label
    Friend WithEvents dgvFamilyHeads As DataGridView
    Friend WithEvents lblFamilyMembers As Label
    Friend WithEvents dgvFamilyMembers As DataGridView
    Friend WithEvents lblMemberAyudas As Label
    Friend WithEvents lblSearchAyuda As Label
    Friend WithEvents txtSearchAyuda As TextBox
    Friend WithEvents dgvMemberAyudas As DataGridView
    Friend WithEvents btnBack As Button
    Friend WithEvents btnEditFamily As Button
    Friend WithEvents btnShowMovedOut As Button
End Class
