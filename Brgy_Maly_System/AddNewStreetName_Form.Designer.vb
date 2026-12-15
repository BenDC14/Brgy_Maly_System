<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AddNewStreetName_Form
    Inherits System.Windows.Forms.Form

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.FillPanel = New System.Windows.Forms.Panel()
        Me.btnEditStreet = New System.Windows.Forms.Button()
        Me.cbStreet = New System.Windows.Forms.ComboBox()
        Me.btnAddStreet = New System.Windows.Forms.Button()
        Me.txtStreetName = New System.Windows.Forms.TextBox()
        Me.lblStreet = New System.Windows.Forms.Label()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.ExitBtn = New System.Windows.Forms.PictureBox()
        Me.FillPanel.SuspendLayout()
        CType(Me.ExitBtn, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'FillPanel
        '
        Me.FillPanel.BackColor = System.Drawing.Color.Transparent
        Me.FillPanel.Controls.Add(Me.btnEditStreet)
        Me.FillPanel.Controls.Add(Me.cbStreet)
        Me.FillPanel.Controls.Add(Me.btnAddStreet)
        Me.FillPanel.Controls.Add(Me.txtStreetName)
        Me.FillPanel.Controls.Add(Me.lblStreet)
        Me.FillPanel.Controls.Add(Me.lblTitle)
        Me.FillPanel.Controls.Add(Me.ExitBtn)
        Me.FillPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FillPanel.Location = New System.Drawing.Point(0, 0)
        Me.FillPanel.Name = "FillPanel"
        Me.FillPanel.Size = New System.Drawing.Size(520, 250)
        Me.FillPanel.TabIndex = 0
        '
        'cbStreet
        '
        Me.cbStreet.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.cbStreet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbStreet.Font = New System.Drawing.Font("Arial", 13.0!, System.Drawing.FontStyle.Regular)
        Me.cbStreet.FormattingEnabled = True
        Me.cbStreet.Location = New System.Drawing.Point(24, 106)
        Me.cbStreet.Name = "cbStreet"
        Me.cbStreet.Size = New System.Drawing.Size(238, 28)
        Me.cbStreet.TabIndex = 1
        '
        'txtStreetName
        '
        Me.txtStreetName.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.txtStreetName.Font = New System.Drawing.Font("Arial", 13.0!, System.Drawing.FontStyle.Regular)
        Me.txtStreetName.Location = New System.Drawing.Point(272, 106)
        Me.txtStreetName.Name = "txtStreetName"
        Me.txtStreetName.Size = New System.Drawing.Size(222, 27)
        Me.txtStreetName.TabIndex = 2
        '
        'btnAddStreet
        '
        Me.btnAddStreet.BackColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnAddStreet.FlatAppearance.BorderSize = 0
        Me.btnAddStreet.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAddStreet.Font = New System.Drawing.Font("Arial Narrow", 13.5!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle))
        Me.btnAddStreet.Location = New System.Drawing.Point(24, 170)
        Me.btnAddStreet.Name = "btnAddStreet"
        Me.btnAddStreet.Size = New System.Drawing.Size(215, 46)
        Me.btnAddStreet.TabIndex = 3
        Me.btnAddStreet.Text = "Add Street Name"
        Me.btnAddStreet.UseVisualStyleBackColor = False
        '
        'btnEditStreet
        '
        Me.btnEditStreet.BackColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnEditStreet.FlatAppearance.BorderSize = 0
        Me.btnEditStreet.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEditStreet.Font = New System.Drawing.Font("Arial Narrow", 13.5!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle))
        Me.btnEditStreet.Location = New System.Drawing.Point(279, 170)
        Me.btnEditStreet.Name = "btnEditStreet"
        Me.btnEditStreet.Size = New System.Drawing.Size(215, 46)
        Me.btnEditStreet.TabIndex = 4
        Me.btnEditStreet.Text = "Update Street Name"
        Me.btnEditStreet.UseVisualStyleBackColor = False
        '
        'lblStreet
        '
        Me.lblStreet.AutoSize = True
        Me.lblStreet.Font = New System.Drawing.Font("Arial", 13.5!, System.Drawing.FontStyle.Bold)
        Me.lblStreet.Location = New System.Drawing.Point(21, 78)
        Me.lblStreet.Name = "lblStreet"
        Me.lblStreet.Size = New System.Drawing.Size(124, 22)
        Me.lblStreet.TabIndex = 0
        Me.lblStreet.Text = "Street Name:"
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Arial", 19.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.Location = New System.Drawing.Point(108, 22)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(280, 30)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Manage Street Names"
        '
        'ExitBtn
        '
        Me.ExitBtn.Image = Global.Brgy_Maly_System.My.Resources.Resources.ExitButton
        Me.ExitBtn.Location = New System.Drawing.Point(488, 0)
        Me.ExitBtn.Name = "ExitBtn"
        Me.ExitBtn.Size = New System.Drawing.Size(32, 30)
        Me.ExitBtn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.ExitBtn.TabIndex = 12
        Me.ExitBtn.TabStop = False
        '
        'AddNewStreetName_Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 14.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(520, 250)
        Me.Controls.Add(Me.FillPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "AddNewStreetName_Form"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Manage Street Names"
        Me.FillPanel.ResumeLayout(False)
        Me.FillPanel.PerformLayout()
        CType(Me.ExitBtn, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents FillPanel As Panel
    Friend WithEvents cbStreet As ComboBox
    Friend WithEvents btnAddStreet As Button
    Friend WithEvents txtStreetName As TextBox
    Friend WithEvents lblStreet As Label
    Friend WithEvents lblTitle As Label
    Friend WithEvents ExitBtn As PictureBox
    Friend WithEvents btnEditStreet As Button
End Class
