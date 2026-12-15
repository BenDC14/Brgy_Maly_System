<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class HouseholdAdding_Form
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
        Me.BtnAddNewHousehold = New System.Windows.Forms.Button()
        Me.txtAreaNumber = New System.Windows.Forms.TextBox()
        Me.AreaNumberlbl = New System.Windows.Forms.Label()
        Me.txtPhaseNumber = New System.Windows.Forms.TextBox()
        Me.PhaseNumberlbl = New System.Windows.Forms.Label()
        Me.txtLotNumber = New System.Windows.Forms.TextBox()
        Me.LotNumberlbl = New System.Windows.Forms.Label()
        Me.txtBlockNumber = New System.Windows.Forms.TextBox()
        Me.BlockNumlbl = New System.Windows.Forms.Label()
        Me.txtHouseNumber = New System.Windows.Forms.TextBox()
        Me.HouseNumberlbl = New System.Windows.Forms.Label()
        Me.txtOtherStreetName = New System.Windows.Forms.TextBox()
        Me.cbStreetName = New System.Windows.Forms.ComboBox()
        Me.StreetNamelbl = New System.Windows.Forms.Label()
        Me.AddHouseholdlbl = New System.Windows.Forms.Label()
        Me.FillPanel.SuspendLayout()
        Me.SuspendLayout()
        '
        'FillPanel
        '
        Me.FillPanel.BackColor = System.Drawing.Color.Transparent
        Me.FillPanel.Controls.Add(Me.BtnAddNewHousehold)
        Me.FillPanel.Controls.Add(Me.txtAreaNumber)
        Me.FillPanel.Controls.Add(Me.AreaNumberlbl)
        Me.FillPanel.Controls.Add(Me.txtPhaseNumber)
        Me.FillPanel.Controls.Add(Me.PhaseNumberlbl)
        Me.FillPanel.Controls.Add(Me.txtLotNumber)
        Me.FillPanel.Controls.Add(Me.LotNumberlbl)
        Me.FillPanel.Controls.Add(Me.txtBlockNumber)
        Me.FillPanel.Controls.Add(Me.BlockNumlbl)
        Me.FillPanel.Controls.Add(Me.txtHouseNumber)
        Me.FillPanel.Controls.Add(Me.HouseNumberlbl)
        Me.FillPanel.Controls.Add(Me.txtOtherStreetName)
        Me.FillPanel.Controls.Add(Me.cbStreetName)
        Me.FillPanel.Controls.Add(Me.StreetNamelbl)
        Me.FillPanel.Controls.Add(Me.AddHouseholdlbl)
        Me.FillPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FillPanel.Location = New System.Drawing.Point(0, 0)
        Me.FillPanel.Name = "FillPanel"
        Me.FillPanel.Size = New System.Drawing.Size(1700, 1004)
        Me.FillPanel.TabIndex = 0
        '
        'AddHouseholdlbl
        '
        Me.AddHouseholdlbl.AutoSize = True
        Me.AddHouseholdlbl.Font = New System.Drawing.Font("Arial", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AddHouseholdlbl.Location = New System.Drawing.Point(20, 40)
        Me.AddHouseholdlbl.Name = "AddHouseholdlbl"
        Me.AddHouseholdlbl.Size = New System.Drawing.Size(218, 32)
        Me.AddHouseholdlbl.TabIndex = 0
        Me.AddHouseholdlbl.Text = "Add Household"
        '
        'StreetNamelbl
        '
        Me.StreetNamelbl.AutoSize = True
        Me.StreetNamelbl.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.StreetNamelbl.Location = New System.Drawing.Point(53, 133)
        Me.StreetNamelbl.Name = "StreetNamelbl"
        Me.StreetNamelbl.Size = New System.Drawing.Size(112, 19)
        Me.StreetNamelbl.TabIndex = 0
        Me.StreetNamelbl.Text = "Street Name *"
        '
        'cbStreetName
        '
        Me.cbStreetName.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.cbStreetName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbStreetName.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbStreetName.FormattingEnabled = True
        Me.cbStreetName.Location = New System.Drawing.Point(53, 155)
        Me.cbStreetName.Name = "cbStreetName"
        Me.cbStreetName.Size = New System.Drawing.Size(360, 32)
        Me.cbStreetName.TabIndex = 0
        '
        'txtOtherStreetName
        '
        Me.txtOtherStreetName.BackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.txtOtherStreetName.Enabled = False
        Me.txtOtherStreetName.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOtherStreetName.Location = New System.Drawing.Point(425, 155)
        Me.txtOtherStreetName.Name = "txtOtherStreetName"
        Me.txtOtherStreetName.Size = New System.Drawing.Size(330, 32)
        Me.txtOtherStreetName.TabIndex = 1
        '
        'HouseNumberlbl
        '
        Me.HouseNumberlbl.AutoSize = True
        Me.HouseNumberlbl.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HouseNumberlbl.Location = New System.Drawing.Point(960, 133)
        Me.HouseNumberlbl.Name = "HouseNumberlbl"
        Me.HouseNumberlbl.Size = New System.Drawing.Size(124, 19)
        Me.HouseNumberlbl.TabIndex = 0
        Me.HouseNumberlbl.Text = "House Number"
        '
        'txtHouseNumber
        '
        Me.txtHouseNumber.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.txtHouseNumber.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtHouseNumber.Location = New System.Drawing.Point(960, 155)
        Me.txtHouseNumber.Name = "txtHouseNumber"
        Me.txtHouseNumber.Size = New System.Drawing.Size(560, 35)
        Me.txtHouseNumber.TabIndex = 2
        '
        'BlockNumlbl
        '
        Me.BlockNumlbl.AutoSize = True
        Me.BlockNumlbl.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BlockNumlbl.Location = New System.Drawing.Point(53, 275)
        Me.BlockNumlbl.Name = "BlockNumlbl"
        Me.BlockNumlbl.Size = New System.Drawing.Size(118, 19)
        Me.BlockNumlbl.TabIndex = 0
        Me.BlockNumlbl.Text = "Block Number"
        '
        'txtBlockNumber
        '
        Me.txtBlockNumber.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.txtBlockNumber.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBlockNumber.Location = New System.Drawing.Point(53, 297)
        Me.txtBlockNumber.Name = "txtBlockNumber"
        Me.txtBlockNumber.Size = New System.Drawing.Size(702, 35)
        Me.txtBlockNumber.TabIndex = 3
        '
        'LotNumberlbl
        '
        Me.LotNumberlbl.AutoSize = True
        Me.LotNumberlbl.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LotNumberlbl.Location = New System.Drawing.Point(960, 275)
        Me.LotNumberlbl.Name = "LotNumberlbl"
        Me.LotNumberlbl.Size = New System.Drawing.Size(99, 19)
        Me.LotNumberlbl.TabIndex = 0
        Me.LotNumberlbl.Text = "Lot Number"
        '
        'txtLotNumber
        '
        Me.txtLotNumber.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.txtLotNumber.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLotNumber.Location = New System.Drawing.Point(960, 297)
        Me.txtLotNumber.Name = "txtLotNumber"
        Me.txtLotNumber.Size = New System.Drawing.Size(560, 35)
        Me.txtLotNumber.TabIndex = 4
        '
        'PhaseNumberlbl
        '
        Me.PhaseNumberlbl.AutoSize = True
        Me.PhaseNumberlbl.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PhaseNumberlbl.Location = New System.Drawing.Point(53, 417)
        Me.PhaseNumberlbl.Name = "PhaseNumberlbl"
        Me.PhaseNumberlbl.Size = New System.Drawing.Size(121, 19)
        Me.PhaseNumberlbl.TabIndex = 0
        Me.PhaseNumberlbl.Text = "Phase Number"
        '
        'txtPhaseNumber
        '
        Me.txtPhaseNumber.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.txtPhaseNumber.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPhaseNumber.Location = New System.Drawing.Point(53, 439)
        Me.txtPhaseNumber.Name = "txtPhaseNumber"
        Me.txtPhaseNumber.Size = New System.Drawing.Size(702, 35)
        Me.txtPhaseNumber.TabIndex = 5
        '
        'AreaNumberlbl
        '
        Me.AreaNumberlbl.AutoSize = True
        Me.AreaNumberlbl.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AreaNumberlbl.Location = New System.Drawing.Point(960, 417)
        Me.AreaNumberlbl.Name = "AreaNumberlbl"
        Me.AreaNumberlbl.Size = New System.Drawing.Size(109, 19)
        Me.AreaNumberlbl.TabIndex = 0
        Me.AreaNumberlbl.Text = "Area Number"
        '
        'txtAreaNumber
        '
        Me.txtAreaNumber.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.txtAreaNumber.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAreaNumber.Location = New System.Drawing.Point(960, 439)
        Me.txtAreaNumber.Name = "txtAreaNumber"
        Me.txtAreaNumber.Size = New System.Drawing.Size(560, 35)
        Me.txtAreaNumber.TabIndex = 6
        '
        'BtnAddNewHousehold
        '
        Me.BtnAddNewHousehold.BackColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.BtnAddNewHousehold.FlatAppearance.BorderSize = 0
        Me.BtnAddNewHousehold.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnAddNewHousehold.Font = New System.Drawing.Font("Arial Narrow", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnAddNewHousehold.Location = New System.Drawing.Point(750, 620)
        Me.BtnAddNewHousehold.Name = "BtnAddNewHousehold"
        Me.BtnAddNewHousehold.Size = New System.Drawing.Size(210, 46)
        Me.BtnAddNewHousehold.TabIndex = 7
        Me.BtnAddNewHousehold.Text = "Add New Household"
        Me.BtnAddNewHousehold.UseVisualStyleBackColor = False
        '
        'HouseholdAdding_Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 14.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1700, 1004)
        Me.Controls.Add(Me.FillPanel)
        Me.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "HouseholdAdding_Form"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "HouseholdAdding_Form"
        Me.FillPanel.ResumeLayout(False)
        Me.FillPanel.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents FillPanel As Panel
    Friend WithEvents AddHouseholdlbl As Label
    Friend WithEvents StreetNamelbl As Label
    Friend WithEvents cbStreetName As ComboBox
    Friend WithEvents txtOtherStreetName As TextBox
    Friend WithEvents HouseNumberlbl As Label
    Friend WithEvents txtHouseNumber As TextBox
    Friend WithEvents BlockNumlbl As Label
    Friend WithEvents txtBlockNumber As TextBox
    Friend WithEvents LotNumberlbl As Label
    Friend WithEvents txtLotNumber As TextBox
    Friend WithEvents PhaseNumberlbl As Label
    Friend WithEvents txtPhaseNumber As TextBox
    Friend WithEvents AreaNumberlbl As Label
    Friend WithEvents txtAreaNumber As TextBox
    Friend WithEvents BtnAddNewHousehold As Button
End Class
