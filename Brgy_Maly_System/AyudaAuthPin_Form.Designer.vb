<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AyudaAuthPin_Form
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
        Me.fillpanel = New System.Windows.Forms.Panel()
        Me.btnSavePin = New System.Windows.Forms.Button()
        Me.SeePinBtn2 = New System.Windows.Forms.PictureBox()
        Me.SeePinBtn = New System.Windows.Forms.PictureBox()
        Me.confirmpintxtbox = New System.Windows.Forms.TextBox()
        Me.confirmpinlbl = New System.Windows.Forms.Label()
        Me.pintxtbox = New System.Windows.Forms.TextBox()
        Me.pwdlbl = New System.Windows.Forms.Label()
        Me.AuthPinLbl = New System.Windows.Forms.Label()
        Me.ExitBtn = New System.Windows.Forms.PictureBox()
        Me.fillpanel.SuspendLayout()
        CType(Me.SeePinBtn2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SeePinBtn, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ExitBtn, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'fillpanel
        '
        Me.fillpanel.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.fillpanel.Controls.Add(Me.ExitBtn)
        Me.fillpanel.Controls.Add(Me.btnSavePin)
        Me.fillpanel.Controls.Add(Me.SeePinBtn2)
        Me.fillpanel.Controls.Add(Me.SeePinBtn)
        Me.fillpanel.Controls.Add(Me.confirmpintxtbox)
        Me.fillpanel.Controls.Add(Me.confirmpinlbl)
        Me.fillpanel.Controls.Add(Me.pintxtbox)
        Me.fillpanel.Controls.Add(Me.pwdlbl)
        Me.fillpanel.Controls.Add(Me.AuthPinLbl)
        Me.fillpanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.fillpanel.Location = New System.Drawing.Point(0, 0)
        Me.fillpanel.Name = "fillpanel"
        Me.fillpanel.Size = New System.Drawing.Size(517, 301)
        Me.fillpanel.TabIndex = 0
        '
        'btnSavePin
        '
        Me.btnSavePin.BackColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnSavePin.FlatAppearance.BorderSize = 0
        Me.btnSavePin.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSavePin.Font = New System.Drawing.Font("Arial", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSavePin.Location = New System.Drawing.Point(174, 234)
        Me.btnSavePin.Name = "btnSavePin"
        Me.btnSavePin.Size = New System.Drawing.Size(166, 46)
        Me.btnSavePin.TabIndex = 4
        Me.btnSavePin.Text = "Save Pin"
        Me.btnSavePin.UseVisualStyleBackColor = False
        '
        'SeePinBtn2
        '
        Me.SeePinBtn2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.SeePinBtn2.BackColor = System.Drawing.Color.Transparent
        Me.SeePinBtn2.Image = Global.Brgy_Maly_System.My.Resources.Resources.closeeye
        Me.SeePinBtn2.Location = New System.Drawing.Point(444, 178)
        Me.SeePinBtn2.Name = "SeePinBtn2"
        Me.SeePinBtn2.Size = New System.Drawing.Size(39, 35)
        Me.SeePinBtn2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.SeePinBtn2.TabIndex = 44
        Me.SeePinBtn2.TabStop = False
        '
        'SeePinBtn
        '
        Me.SeePinBtn.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.SeePinBtn.BackColor = System.Drawing.Color.Transparent
        Me.SeePinBtn.Image = Global.Brgy_Maly_System.My.Resources.Resources.closeeye1
        Me.SeePinBtn.Location = New System.Drawing.Point(444, 94)
        Me.SeePinBtn.Name = "SeePinBtn"
        Me.SeePinBtn.Size = New System.Drawing.Size(39, 35)
        Me.SeePinBtn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.SeePinBtn.TabIndex = 43
        Me.SeePinBtn.TabStop = False
        '
        'confirmpintxtbox
        '
        Me.confirmpintxtbox.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.confirmpintxtbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.confirmpintxtbox.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.confirmpintxtbox.ForeColor = System.Drawing.Color.Black
        Me.confirmpintxtbox.Location = New System.Drawing.Point(27, 178)
        Me.confirmpintxtbox.Name = "confirmpintxtbox"
        Me.confirmpintxtbox.Size = New System.Drawing.Size(411, 35)
        Me.confirmpintxtbox.TabIndex = 3
        '
        'confirmpinlbl
        '
        Me.confirmpinlbl.AutoSize = True
        Me.confirmpinlbl.BackColor = System.Drawing.Color.Transparent
        Me.confirmpinlbl.Font = New System.Drawing.Font("Arial Narrow", 15.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.confirmpinlbl.Location = New System.Drawing.Point(22, 150)
        Me.confirmpinlbl.Name = "confirmpinlbl"
        Me.confirmpinlbl.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.confirmpinlbl.Size = New System.Drawing.Size(111, 25)
        Me.confirmpinlbl.TabIndex = 39
        Me.confirmpinlbl.Text = "Confirm Pin"
        '
        'pintxtbox
        '
        Me.pintxtbox.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.pintxtbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pintxtbox.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pintxtbox.ForeColor = System.Drawing.Color.Black
        Me.pintxtbox.Location = New System.Drawing.Point(27, 94)
        Me.pintxtbox.Name = "pintxtbox"
        Me.pintxtbox.Size = New System.Drawing.Size(411, 35)
        Me.pintxtbox.TabIndex = 1
        '
        'pwdlbl
        '
        Me.pwdlbl.AutoSize = True
        Me.pwdlbl.BackColor = System.Drawing.Color.Transparent
        Me.pwdlbl.Font = New System.Drawing.Font("Arial Narrow", 15.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pwdlbl.Location = New System.Drawing.Point(22, 66)
        Me.pwdlbl.Name = "pwdlbl"
        Me.pwdlbl.Size = New System.Drawing.Size(39, 25)
        Me.pwdlbl.TabIndex = 0
        Me.pwdlbl.Text = "Pin"
        '
        'AuthPinLbl
        '
        Me.AuthPinLbl.AutoSize = False
        Me.AuthPinLbl.BackColor = System.Drawing.Color.Transparent
        Me.AuthPinLbl.Font = New System.Drawing.Font("Arial", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AuthPinLbl.Location = New System.Drawing.Point(16, 8)
        Me.AuthPinLbl.Name = "AuthPinLbl"
        Me.AuthPinLbl.Size = New System.Drawing.Size(460, 38)
        Me.AuthPinLbl.TabIndex = 0
        Me.AuthPinLbl.Text = "Ayuda Authorization — PIN"
        Me.AuthPinLbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'ExitBtn
        '
        Me.ExitBtn.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.ExitBtn.BackColor = System.Drawing.Color.Transparent
        Me.ExitBtn.Image = Global.Brgy_Maly_System.My.Resources.Resources.ExitButton
        Me.ExitBtn.Location = New System.Drawing.Point(486, 0)
        Me.ExitBtn.Name = "ExitBtn"
        Me.ExitBtn.Size = New System.Drawing.Size(31, 30)
        Me.ExitBtn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.ExitBtn.TabIndex = 45
        Me.ExitBtn.TabStop = False
        '
        'AyudaAuthPin_Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(517, 301)
        Me.Controls.Add(Me.fillpanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "AyudaAuthPin_Form"
        Me.Text = "AyudaAuthPin_Form"
        Me.fillpanel.ResumeLayout(False)
        Me.fillpanel.PerformLayout()
        CType(Me.SeePinBtn2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SeePinBtn, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ExitBtn, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents fillpanel As Panel
    Friend WithEvents AuthPinLbl As Label
    Friend WithEvents confirmpintxtbox As TextBox
    Friend WithEvents confirmpinlbl As Label
    Friend WithEvents pintxtbox As TextBox
    Friend WithEvents pwdlbl As Label
    Friend WithEvents SeePinBtn2 As PictureBox
    Friend WithEvents SeePinBtn As PictureBox
    Friend WithEvents btnSavePin As Button
    Friend WithEvents ExitBtn As PictureBox
End Class
