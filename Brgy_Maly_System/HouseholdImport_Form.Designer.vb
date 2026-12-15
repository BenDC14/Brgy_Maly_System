<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class HouseholdImport_Form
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
        Me.btnBack = New System.Windows.Forms.Button()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.grpFile = New System.Windows.Forms.GroupBox()
        Me.lblFilePrompt = New System.Windows.Forms.Label()
        Me.txtFilePath = New System.Windows.Forms.TextBox()
        Me.btnBrowse = New System.Windows.Forms.Button()
        Me.btnDownloadTemplate = New System.Windows.Forms.Button()
        Me.grpAction = New System.Windows.Forms.GroupBox()
        Me.btnImport = New System.Windows.Forms.Button()
        Me.prgImport = New System.Windows.Forms.ProgressBar()
        Me.lblProgress = New System.Windows.Forms.Label()
        Me.grpResults = New System.Windows.Forms.GroupBox()
        Me.lblSummary = New System.Windows.Forms.Label()
        Me.btnExportFailed = New System.Windows.Forms.Button()
        Me.dgvResults = New System.Windows.Forms.DataGridView()
        Me.fillpanel.SuspendLayout()
        Me.grpFile.SuspendLayout()
        Me.grpAction.SuspendLayout()
        Me.grpResults.SuspendLayout()
        CType(Me.dgvResults, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'fillpanel
        '
        Me.fillpanel.BackColor = System.Drawing.Color.Transparent
        Me.fillpanel.Controls.Add(Me.btnBack)
        Me.fillpanel.Controls.Add(Me.lblTitle)
        Me.fillpanel.Controls.Add(Me.grpFile)
        Me.fillpanel.Controls.Add(Me.grpAction)
        Me.fillpanel.Controls.Add(Me.grpResults)
        Me.fillpanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.fillpanel.Location = New System.Drawing.Point(0, 0)
        Me.fillpanel.Name = "fillpanel"
        Me.fillpanel.Size = New System.Drawing.Size(1700, 1004)
        Me.fillpanel.TabIndex = 0
        '
        'btnBack
        '
        Me.btnBack.BackColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnBack.FlatAppearance.BorderSize = 0
        Me.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBack.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBack.Location = New System.Drawing.Point(30, 25)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Size = New System.Drawing.Size(120, 38)
        Me.btnBack.TabIndex = 0
        Me.btnBack.Text = "< Back"
        Me.btnBack.UseVisualStyleBackColor = False
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Arial", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.Location = New System.Drawing.Point(170, 26)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(350, 32)
        Me.lblTitle.TabIndex = 1
        Me.lblTitle.Text = "Import Household Records"
        '
        'grpFile
        '
        Me.grpFile.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.grpFile.Controls.Add(Me.lblFilePrompt)
        Me.grpFile.Controls.Add(Me.txtFilePath)
        Me.grpFile.Controls.Add(Me.btnBrowse)
        Me.grpFile.Controls.Add(Me.btnDownloadTemplate)
        Me.grpFile.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpFile.Location = New System.Drawing.Point(30, 80)
        Me.grpFile.Name = "grpFile"
        Me.grpFile.Size = New System.Drawing.Size(1640, 105)
        Me.grpFile.TabIndex = 2
        Me.grpFile.TabStop = False
        Me.grpFile.Text = "1. Select File"
        '
        'lblFilePrompt
        '
        Me.lblFilePrompt.AutoSize = True
        Me.lblFilePrompt.Font = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFilePrompt.Location = New System.Drawing.Point(20, 30)
        Me.lblFilePrompt.Name = "lblFilePrompt"
        Me.lblFilePrompt.Size = New System.Drawing.Size(262, 16)
        Me.lblFilePrompt.TabIndex = 0
        Me.lblFilePrompt.Text = "Choose an Excel (.xlsx) or CSV (.csv) file:"
        '
        'txtFilePath
        '
        Me.txtFilePath.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtFilePath.BackColor = System.Drawing.Color.White
        Me.txtFilePath.Font = New System.Drawing.Font("Arial", 10.5!)
        Me.txtFilePath.Location = New System.Drawing.Point(23, 56)
        Me.txtFilePath.Name = "txtFilePath"
        Me.txtFilePath.ReadOnly = True
        Me.txtFilePath.Size = New System.Drawing.Size(1170, 24)
        Me.txtFilePath.TabIndex = 1
        '
        'btnBrowse
        '
        Me.btnBrowse.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnBrowse.BackColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnBrowse.FlatAppearance.BorderSize = 0
        Me.btnBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBrowse.Font = New System.Drawing.Font("Arial Narrow", 11.25!, System.Drawing.FontStyle.Bold)
        Me.btnBrowse.Location = New System.Drawing.Point(1210, 50)
        Me.btnBrowse.Name = "btnBrowse"
        Me.btnBrowse.Size = New System.Drawing.Size(160, 35)
        Me.btnBrowse.TabIndex = 2
        Me.btnBrowse.Text = "Browse File..."
        Me.btnBrowse.UseVisualStyleBackColor = False
        '
        'btnDownloadTemplate
        '
        Me.btnDownloadTemplate.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnDownloadTemplate.BackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.btnDownloadTemplate.FlatAppearance.BorderSize = 0
        Me.btnDownloadTemplate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDownloadTemplate.Font = New System.Drawing.Font("Arial Narrow", 11.25!, System.Drawing.FontStyle.Bold)
        Me.btnDownloadTemplate.Location = New System.Drawing.Point(1385, 50)
        Me.btnDownloadTemplate.Name = "btnDownloadTemplate"
        Me.btnDownloadTemplate.Size = New System.Drawing.Size(235, 35)
        Me.btnDownloadTemplate.TabIndex = 3
        Me.btnDownloadTemplate.Text = "Download Template (.xlsx)"
        Me.btnDownloadTemplate.UseVisualStyleBackColor = False
        '
        'grpAction
        '
        Me.grpAction.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.grpAction.Controls.Add(Me.btnImport)
        Me.grpAction.Controls.Add(Me.prgImport)
        Me.grpAction.Controls.Add(Me.lblProgress)
        Me.grpAction.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpAction.Location = New System.Drawing.Point(30, 200)
        Me.grpAction.Name = "grpAction"
        Me.grpAction.Size = New System.Drawing.Size(1640, 100)
        Me.grpAction.TabIndex = 3
        Me.grpAction.TabStop = False
        Me.grpAction.Text = "2. Import Execution"
        '
        'btnImport
        '
        Me.btnImport.BackColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.btnImport.Enabled = False
        Me.btnImport.FlatAppearance.BorderSize = 0
        Me.btnImport.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnImport.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnImport.ForeColor = System.Drawing.Color.White
        Me.btnImport.Location = New System.Drawing.Point(23, 35)
        Me.btnImport.Name = "btnImport"
        Me.btnImport.Size = New System.Drawing.Size(180, 42)
        Me.btnImport.TabIndex = 0
        Me.btnImport.Text = "Start Import"
        Me.btnImport.UseVisualStyleBackColor = False
        '
        'prgImport
        '
        Me.prgImport.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.prgImport.Location = New System.Drawing.Point(220, 42)
        Me.prgImport.Name = "prgImport"
        Me.prgImport.Size = New System.Drawing.Size(1400, 28)
        Me.prgImport.TabIndex = 1
        '
        'lblProgress
        '
        Me.lblProgress.AutoSize = True
        Me.lblProgress.Font = New System.Drawing.Font("Arial", 9.5!, System.Drawing.FontStyle.Regular)
        Me.lblProgress.Location = New System.Drawing.Point(220, 75)
        Me.lblProgress.Name = "lblProgress"
        Me.lblProgress.Size = New System.Drawing.Size(193, 16)
        Me.lblProgress.TabIndex = 2
        Me.lblProgress.Text = "Status: Please select a file to import."
        '
        'grpResults
        '
        Me.grpResults.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.grpResults.Controls.Add(Me.lblSummary)
        Me.grpResults.Controls.Add(Me.btnExportFailed)
        Me.grpResults.Controls.Add(Me.dgvResults)
        Me.grpResults.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpResults.Location = New System.Drawing.Point(30, 315)
        Me.grpResults.Name = "grpResults"
        Me.grpResults.Size = New System.Drawing.Size(1640, 660)
        Me.grpResults.TabIndex = 4
        Me.grpResults.TabStop = False
        Me.grpResults.Text = "3. Import Results"
        '
        'lblSummary
        '
        Me.lblSummary.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblSummary.AutoSize = True
        Me.lblSummary.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblSummary.Location = New System.Drawing.Point(20, 620)
        Me.lblSummary.Name = "lblSummary"
        Me.lblSummary.Size = New System.Drawing.Size(325, 18)
        Me.lblSummary.TabIndex = 1
        Me.lblSummary.Text = "Total: 0  |  Succeeded: 0  |  Skipped: 0  |  Failed: 0"
        '
        'btnExportFailed
        '
        Me.btnExportFailed.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnExportFailed.BackColor = System.Drawing.Color.FromArgb(CType(CType(217, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(79, Byte), Integer))
        Me.btnExportFailed.Enabled = False
        Me.btnExportFailed.FlatAppearance.BorderSize = 0
        Me.btnExportFailed.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnExportFailed.Font = New System.Drawing.Font("Arial Narrow", 11.25!, System.Drawing.FontStyle.Bold)
        Me.btnExportFailed.ForeColor = System.Drawing.Color.White
        Me.btnExportFailed.Location = New System.Drawing.Point(1400, 612)
        Me.btnExportFailed.Name = "btnExportFailed"
        Me.btnExportFailed.Size = New System.Drawing.Size(220, 36)
        Me.btnExportFailed.TabIndex = 2
        Me.btnExportFailed.Text = "Export Failed Rows (.xlsx)"
        Me.btnExportFailed.UseVisualStyleBackColor = False
        '
        'dgvResults
        '
        Me.dgvResults.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvResults.BackgroundColor = System.Drawing.Color.White
        Me.dgvResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvResults.Location = New System.Drawing.Point(20, 30)
        Me.dgvResults.Name = "dgvResults"
        Me.dgvResults.Size = New System.Drawing.Size(1600, 565)
        Me.dgvResults.TabIndex = 0
        '
        'HouseholdImport_Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1700, 1004)
        Me.Controls.Add(Me.fillpanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "HouseholdImport_Form"
        Me.Text = "HouseholdImport_Form"
        Me.fillpanel.ResumeLayout(False)
        Me.fillpanel.PerformLayout()
        Me.grpFile.ResumeLayout(False)
        Me.grpFile.PerformLayout()
        Me.grpAction.ResumeLayout(False)
        Me.grpAction.PerformLayout()
        Me.grpResults.ResumeLayout(False)
        Me.grpResults.PerformLayout()
        CType(Me.dgvResults, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents fillpanel As Panel
    Friend WithEvents btnBack As Button
    Friend WithEvents lblTitle As Label
    Friend WithEvents grpFile As GroupBox
    Friend WithEvents lblFilePrompt As Label
    Friend WithEvents txtFilePath As TextBox
    Friend WithEvents btnBrowse As Button
    Friend WithEvents btnDownloadTemplate As Button
    Friend WithEvents grpAction As GroupBox
    Friend WithEvents btnImport As Button
    Friend WithEvents prgImport As ProgressBar
    Friend WithEvents lblProgress As Label
    Friend WithEvents grpResults As GroupBox
    Friend WithEvents lblSummary As Label
    Friend WithEvents btnExportFailed As Button
    Friend WithEvents dgvResults As DataGridView
End Class

