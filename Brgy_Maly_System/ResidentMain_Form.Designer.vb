<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ResidentMain_Form
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.fillpanel = New System.Windows.Forms.Panel()
        Me.pnlPagination = New System.Windows.Forms.Panel()
        Me.lblShowingInfo = New System.Windows.Forms.Label()
        Me.lblPageSize = New System.Windows.Forms.Label()
        Me.cbPageSize = New System.Windows.Forms.ComboBox()
        Me.btnFirstPage = New System.Windows.Forms.Button()
        Me.btnPrevPage = New System.Windows.Forms.Button()
        Me.lblPageInfo = New System.Windows.Forms.Label()
        Me.btnNextPage = New System.Windows.Forms.Button()
        Me.btnLastPage = New System.Windows.Forms.Button()
        Me.btnArchivedTab = New System.Windows.Forms.Button()
        Me.btnDeceasedTab = New System.Windows.Forms.Button()
        Me.btnInactiveTab = New System.Windows.Forms.Button()
        Me.btnActiveTab = New System.Windows.Forms.Button()
        Me.dgvResidents = New System.Windows.Forms.DataGridView()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.lblSearch = New System.Windows.Forms.Label()
        Me.btnAddNewResident = New System.Windows.Forms.Button()
        Me.ResidentInfolbl = New System.Windows.Forms.Label()
        Me.BtnImportResidents = New System.Windows.Forms.Button()
        Me.fillpanel.SuspendLayout()
        Me.pnlPagination.SuspendLayout()
        CType(Me.dgvResidents, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'fillpanel
        '
        Me.fillpanel.BackColor = System.Drawing.Color.Transparent
        Me.fillpanel.Controls.Add(Me.pnlPagination)
        Me.fillpanel.Controls.Add(Me.btnArchivedTab)
        Me.fillpanel.Controls.Add(Me.btnDeceasedTab)
        Me.fillpanel.Controls.Add(Me.btnInactiveTab)
        Me.fillpanel.Controls.Add(Me.btnActiveTab)
        Me.fillpanel.Controls.Add(Me.BtnImportResidents)
        Me.fillpanel.Controls.Add(Me.dgvResidents)
        Me.fillpanel.Controls.Add(Me.btnSearch)
        Me.fillpanel.Controls.Add(Me.txtSearch)
        Me.fillpanel.Controls.Add(Me.lblSearch)
        Me.fillpanel.Controls.Add(Me.btnAddNewResident)
        Me.fillpanel.Controls.Add(Me.ResidentInfolbl)
        Me.fillpanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.fillpanel.Location = New System.Drawing.Point(0, 0)
        Me.fillpanel.Name = "fillpanel"
        Me.fillpanel.Size = New System.Drawing.Size(1700, 1004)
        Me.fillpanel.TabIndex = 0
        '
        'dgvResidents
        '
        Me.dgvResidents.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(181, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(124, Byte), Integer))
        Me.dgvResidents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvResidents.Location = New System.Drawing.Point(12, 212)
        Me.dgvResidents.Name = "dgvResidents"
        Me.dgvResidents.Size = New System.Drawing.Size(1676, 716)
        Me.dgvResidents.TabIndex = 4
        '
        'btnSearch
        '
        Me.btnSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnSearch.FlatAppearance.BorderSize = 0
        Me.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSearch.Font = New System.Drawing.Font("Arial Narrow", 14.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.Location = New System.Drawing.Point(1537, 119)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(151, 29)
        Me.btnSearch.TabIndex = 3
        Me.btnSearch.Text = "Search"
        Me.btnSearch.UseVisualStyleBackColor = False
        '
        'txtSearch
        '
        Me.txtSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.txtSearch.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearch.Location = New System.Drawing.Point(1241, 119)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(290, 29)
        Me.txtSearch.TabIndex = 2
        '
        'lblSearch
        '
        Me.lblSearch.AutoSize = True
        Me.lblSearch.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSearch.Location = New System.Drawing.Point(1152, 123)
        Me.lblSearch.Name = "lblSearch"
        Me.lblSearch.Size = New System.Drawing.Size(83, 22)
        Me.lblSearch.TabIndex = 0
        Me.lblSearch.Text = "Search:"
        '
        'btnAddNewResident
        '
        Me.btnAddNewResident.BackColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnAddNewResident.FlatAppearance.BorderSize = 0
        Me.btnAddNewResident.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAddNewResident.Font = New System.Drawing.Font("Arial Narrow", 14.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddNewResident.Location = New System.Drawing.Point(40, 103)
        Me.btnAddNewResident.Name = "btnAddNewResident"
        Me.btnAddNewResident.Size = New System.Drawing.Size(204, 45)
        Me.btnAddNewResident.TabIndex = 1
        Me.btnAddNewResident.Text = "Add New Resident"
        Me.btnAddNewResident.UseVisualStyleBackColor = False
        '
        'ResidentInfolbl
        '
        Me.ResidentInfolbl.AutoSize = True
        Me.ResidentInfolbl.Font = New System.Drawing.Font("Arial", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ResidentInfolbl.Location = New System.Drawing.Point(20, 40)
        Me.ResidentInfolbl.Name = "ResidentInfolbl"
        Me.ResidentInfolbl.Size = New System.Drawing.Size(292, 32)
        Me.ResidentInfolbl.TabIndex = 0
        Me.ResidentInfolbl.Text = "Resident Information"
        '
        'BtnImportResidents
        '
        Me.BtnImportResidents.BackColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.BtnImportResidents.FlatAppearance.BorderSize = 0
        Me.BtnImportResidents.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnImportResidents.Font = New System.Drawing.Font("Arial Narrow", 14.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnImportResidents.Location = New System.Drawing.Point(260, 103)
        Me.BtnImportResidents.Name = "BtnImportResidents"
        Me.BtnImportResidents.Size = New System.Drawing.Size(204, 45)
        Me.BtnImportResidents.TabIndex = 5
        Me.BtnImportResidents.Text = "Import Residents"
        Me.BtnImportResidents.UseVisualStyleBackColor = False
        '
        'btnActiveTab
        '
        Me.btnActiveTab.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(123, Byte), Integer))
        Me.btnActiveTab.FlatAppearance.BorderSize = 0
        Me.btnActiveTab.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnActiveTab.Font = New System.Drawing.Font("Arial", 10.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnActiveTab.ForeColor = System.Drawing.Color.White
        Me.btnActiveTab.Location = New System.Drawing.Point(40, 160)
        Me.btnActiveTab.Name = "btnActiveTab"
        Me.btnActiveTab.Size = New System.Drawing.Size(210, 40)
        Me.btnActiveTab.TabIndex = 6
        Me.btnActiveTab.Text = "Active Residents (0)"
        Me.btnActiveTab.UseVisualStyleBackColor = False
        '
        'btnInactiveTab
        '
        Me.btnInactiveTab.BackColor = System.Drawing.Color.White
        Me.btnInactiveTab.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(209, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(219, Byte), Integer))
        Me.btnInactiveTab.FlatAppearance.BorderSize = 1
        Me.btnInactiveTab.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnInactiveTab.Font = New System.Drawing.Font("Arial", 10.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnInactiveTab.ForeColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(81, Byte), Integer))
        Me.btnInactiveTab.Location = New System.Drawing.Point(262, 160)
        Me.btnInactiveTab.Name = "btnInactiveTab"
        Me.btnInactiveTab.Size = New System.Drawing.Size(185, 40)
        Me.btnInactiveTab.TabIndex = 7
        Me.btnInactiveTab.Text = "Inactive (0)"
        Me.btnInactiveTab.UseVisualStyleBackColor = False
        '
        'btnDeceasedTab
        '
        Me.btnDeceasedTab.BackColor = System.Drawing.Color.White
        Me.btnDeceasedTab.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(209, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(219, Byte), Integer))
        Me.btnDeceasedTab.FlatAppearance.BorderSize = 1
        Me.btnDeceasedTab.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDeceasedTab.Font = New System.Drawing.Font("Arial", 10.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDeceasedTab.ForeColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(81, Byte), Integer))
        Me.btnDeceasedTab.Location = New System.Drawing.Point(459, 160)
        Me.btnDeceasedTab.Name = "btnDeceasedTab"
        Me.btnDeceasedTab.Size = New System.Drawing.Size(185, 40)
        Me.btnDeceasedTab.TabIndex = 8
        Me.btnDeceasedTab.Text = "Deceased (0)"
        Me.btnDeceasedTab.UseVisualStyleBackColor = False
        '
        'btnArchivedTab
        '
        Me.btnArchivedTab.BackColor = System.Drawing.Color.White
        Me.btnArchivedTab.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(209, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(219, Byte), Integer))
        Me.btnArchivedTab.FlatAppearance.BorderSize = 1
        Me.btnArchivedTab.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnArchivedTab.Font = New System.Drawing.Font("Arial", 10.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnArchivedTab.ForeColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(81, Byte), Integer))
        Me.btnArchivedTab.Location = New System.Drawing.Point(656, 160)
        Me.btnArchivedTab.Name = "btnArchivedTab"
        Me.btnArchivedTab.Size = New System.Drawing.Size(185, 40)
        Me.btnArchivedTab.TabIndex = 9
        Me.btnArchivedTab.Text = "Archived (0)"
        Me.btnArchivedTab.UseVisualStyleBackColor = False
        '
        'pnlPagination
        '
        Me.pnlPagination.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.pnlPagination.Controls.Add(Me.lblShowingInfo)
        Me.pnlPagination.Controls.Add(Me.lblPageSize)
        Me.pnlPagination.Controls.Add(Me.cbPageSize)
        Me.pnlPagination.Controls.Add(Me.btnFirstPage)
        Me.pnlPagination.Controls.Add(Me.btnPrevPage)
        Me.pnlPagination.Controls.Add(Me.lblPageInfo)
        Me.pnlPagination.Controls.Add(Me.btnNextPage)
        Me.pnlPagination.Controls.Add(Me.btnLastPage)
        Me.pnlPagination.Location = New System.Drawing.Point(12, 936)
        Me.pnlPagination.Name = "pnlPagination"
        Me.pnlPagination.Size = New System.Drawing.Size(1676, 46)
        Me.pnlPagination.TabIndex = 8
        '
        'lblShowingInfo
        '
        Me.lblShowingInfo.AutoSize = True
        Me.lblShowingInfo.Font = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblShowingInfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.lblShowingInfo.Location = New System.Drawing.Point(8, 14)
        Me.lblShowingInfo.Name = "lblShowingInfo"
        Me.lblShowingInfo.Size = New System.Drawing.Size(156, 16)
        Me.lblShowingInfo.TabIndex = 0
        Me.lblShowingInfo.Text = "Showing 0 of 0 records"
        '
        'lblPageSize
        '
        Me.lblPageSize.AutoSize = True
        Me.lblPageSize.Font = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPageSize.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.lblPageSize.Location = New System.Drawing.Point(1040, 14)
        Me.lblPageSize.Name = "lblPageSize"
        Me.lblPageSize.Size = New System.Drawing.Size(48, 16)
        Me.lblPageSize.TabIndex = 1
        Me.lblPageSize.Text = "Rows:"
        '
        'cbPageSize
        '
        Me.cbPageSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbPageSize.Font = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbPageSize.FormattingEnabled = True
        Me.cbPageSize.Location = New System.Drawing.Point(1094, 11)
        Me.cbPageSize.Name = "cbPageSize"
        Me.cbPageSize.Size = New System.Drawing.Size(68, 24)
        Me.cbPageSize.TabIndex = 2
        '
        'btnFirstPage
        '
        Me.btnFirstPage.BackColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnFirstPage.FlatAppearance.BorderSize = 0
        Me.btnFirstPage.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFirstPage.Font = New System.Drawing.Font("Arial", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFirstPage.Location = New System.Drawing.Point(1178, 7)
        Me.btnFirstPage.Name = "btnFirstPage"
        Me.btnFirstPage.Size = New System.Drawing.Size(78, 32)
        Me.btnFirstPage.TabIndex = 3
        Me.btnFirstPage.Text = "« First"
        Me.btnFirstPage.UseVisualStyleBackColor = False
        '
        'btnPrevPage
        '
        Me.btnPrevPage.BackColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnPrevPage.FlatAppearance.BorderSize = 0
        Me.btnPrevPage.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPrevPage.Font = New System.Drawing.Font("Arial", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrevPage.Location = New System.Drawing.Point(1262, 7)
        Me.btnPrevPage.Name = "btnPrevPage"
        Me.btnPrevPage.Size = New System.Drawing.Size(78, 32)
        Me.btnPrevPage.TabIndex = 4
        Me.btnPrevPage.Text = "‹ Prev"
        Me.btnPrevPage.UseVisualStyleBackColor = False
        '
        'lblPageInfo
        '
        Me.lblPageInfo.Font = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPageInfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.lblPageInfo.Location = New System.Drawing.Point(1346, 7)
        Me.lblPageInfo.Name = "lblPageInfo"
        Me.lblPageInfo.Size = New System.Drawing.Size(115, 32)
        Me.lblPageInfo.TabIndex = 5
        Me.lblPageInfo.Text = "Page 1 of 1"
        Me.lblPageInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnNextPage
        '
        Me.btnNextPage.BackColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnNextPage.FlatAppearance.BorderSize = 0
        Me.btnNextPage.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNextPage.Font = New System.Drawing.Font("Arial", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNextPage.Location = New System.Drawing.Point(1467, 7)
        Me.btnNextPage.Name = "btnNextPage"
        Me.btnNextPage.Size = New System.Drawing.Size(78, 32)
        Me.btnNextPage.TabIndex = 6
        Me.btnNextPage.Text = "Next ›"
        Me.btnNextPage.UseVisualStyleBackColor = False
        '
        'btnLastPage
        '
        Me.btnLastPage.BackColor = System.Drawing.Color.FromArgb(CType(CType(159, Byte), Integer), CType(CType(190, Byte), Integer), CType(CType(168, Byte), Integer))
        Me.btnLastPage.FlatAppearance.BorderSize = 0
        Me.btnLastPage.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLastPage.Font = New System.Drawing.Font("Arial", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLastPage.Location = New System.Drawing.Point(1551, 7)
        Me.btnLastPage.Name = "btnLastPage"
        Me.btnLastPage.Size = New System.Drawing.Size(78, 32)
        Me.btnLastPage.TabIndex = 7
        Me.btnLastPage.Text = "Last »"
        Me.btnLastPage.UseVisualStyleBackColor = False
        '
        'ResidentMain_Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 14.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1700, 1004)
        Me.Controls.Add(Me.fillpanel)
        Me.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "ResidentMain_Form"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ResidentMain_Form"
        Me.fillpanel.ResumeLayout(False)
        Me.fillpanel.PerformLayout()
        Me.pnlPagination.ResumeLayout(False)
        Me.pnlPagination.PerformLayout()
        CType(Me.dgvResidents, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents fillpanel As Panel
    Friend WithEvents pnlPagination As Panel
    Friend WithEvents lblShowingInfo As Label
    Friend WithEvents lblPageSize As Label
    Friend WithEvents cbPageSize As ComboBox
    Friend WithEvents btnFirstPage As Button
    Friend WithEvents btnPrevPage As Button
    Friend WithEvents lblPageInfo As Label
    Friend WithEvents btnNextPage As Button
    Friend WithEvents btnLastPage As Button
    Friend WithEvents dgvResidents As DataGridView
    Friend WithEvents btnSearch As Button
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents lblSearch As Label
    Friend WithEvents btnAddNewResident As Button
    Friend WithEvents ResidentInfolbl As Label
    Friend WithEvents BtnImportResidents As Button
    Friend WithEvents btnActiveTab As Button
    Friend WithEvents btnInactiveTab As Button
    Friend WithEvents btnDeceasedTab As Button
    Friend WithEvents btnArchivedTab As Button
End Class
