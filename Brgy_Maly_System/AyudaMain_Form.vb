Imports System.Drawing.Drawing2D

''' <summary>
''' Form used for viewing and managing main Ayuda records.
''' Follows the standard Barangay Maly layout with a DataGridView and search functionality.
''' Matches the ResidentMain_Form pattern for action buttons and context menus.
''' </summary>
Public Class AyudaMain_Form
    ' === Service Layer (Business Logic) ===
    Private ayudaLogic As New AyudaMainLogic()

    ' === Responsive Manager Instance ===
    Private responsiveManager As AyudaMainResponsiveManager

    ' === UI State ===
    Private selectedResidentAidId As Integer = -1
    Private _isViewingArchived As Boolean = False
    Private _currentPage As Integer = 1
    Private _pageSize As Integer = 20
    Private _totalRecords As Integer = 0
    Private _totalPages As Integer = 1
    Private _isInitializingPageSize As Boolean = False

    Private Sub AyudaMain_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' === Apply Gradient ===
            ApplyGradient(FillPanel, "#EDFFE9", "#FFFFFF")

            ' === Apply Button Styling (Once - never reapply) ===
            RoundButtonCorners(btnRecordNewAyuda, 20)
            RoundButtonCorners(btnSearch, 20)
            RoundButtonCorners(btnAudit, 20)
            RoundButtonCorners(btnActiveTab, 24)
            RoundButtonCorners(btnArchivedTab, 24)
            RoundButtonCorners(btnFirstPage, 12)
            RoundButtonCorners(btnPrevPage, 12)
            RoundButtonCorners(btnNextPage, 12)
            RoundButtonCorners(btnLastPage, 12)

            _isInitializingPageSize = True
            DataGridViewHelper.InitPageSizeComboBox(cbPageSize, _pageSize)
            _isInitializingPageSize = False

            ' === Initialize Responsive Manager ===
            responsiveManager = New AyudaMainResponsiveManager(Me)
            responsiveManager.Initialize()

            ' === Configure DataGridView ===
            ConfigureDataGridView()

            UpdateTabStyling()

            ' === Load Initial Data ===
            LoadAllResidentAids()

            ApplyPermissions()

        Catch ex As Exception
            MsgBox("Error initializing form: " & ex.Message, MsgBoxStyle.Critical, "Initialization Error")
            Debug.WriteLine("AyudaMain_Form_Load Error: " & ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' Configures the columns and styling for the Resident Ayuda DataGridView.
    ''' Matches ResidentMain pattern with a single Action Button column and full-width layout.
    ''' </summary>
    Private Sub ConfigureDataGridView()
        Try
            ' === Apply standard styling using DataGridViewHelper ===
            DataGridViewHelper.ApplyStandardStyling(dgvResidentAyudas)

            dgvResidentAyudas.AllowUserToResizeRows = False
            dgvResidentAyudas.EnableHeadersVisualStyles = False
            dgvResidentAyudas.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvResidentAyudas.MultiSelect = False

            With dgvResidentAyudas
                .BackgroundColor = Color.White
                .BorderStyle = BorderStyle.None
                .GridColor = Color.FromArgb(220, 220, 220)
                .ColumnHeadersHeight = 45
                .RowTemplate.Height = 40
                .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
                .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            End With

            ' Clear existing columns to prevent duplicates
            dgvResidentAyudas.Columns.Clear()

            ' 1. ID Column (Hidden)
            DataGridViewHelper.AddTextColumn(dgvResidentAyudas, "ResidentAidId", "", "ResidentAidId", 0, True)
            dgvResidentAyudas.Columns("ResidentAidId").Visible = False

            ' 2. Resident Name
            DataGridViewHelper.AddTextColumn(dgvResidentAyudas, "ResidentName", "Resident Full Name", "ResidentName", 200, True)

            ' 3. Program Title
            DataGridViewHelper.AddTextColumn(dgvResidentAyudas, "ProgramTitle", "Ayuda Program Title", "ProgramTitle", 200, True)

            ' 4. Assistance Type
            DataGridViewHelper.AddTextColumn(dgvResidentAyudas, "AssistanceType", "Assistance Type", "AssistanceType", 110, True)

            ' 5. Quantity Distributed
            DataGridViewHelper.AddTextColumn(dgvResidentAyudas, "Quantity", "Quantity Distributed", "Quantity", 130, True)

            ' 6. Date Received - Includes Timestamp
            DataGridViewHelper.AddTextColumn(dgvResidentAyudas, "AidDate", "Date and Time Distributed", "AidDate", 180, True)
            dgvResidentAyudas.Columns("AidDate").DefaultCellStyle.Format = "MMM dd, yyyy hh:mm tt"

            ' 7. Remarks
            DataGridViewHelper.AddTextColumn(dgvResidentAyudas, "Description", "Remarks/Notes", "Description", 150, True)

            ' === SINGLE ACTION COLUMN (Matches ResidentMain) ===
            Dim actionColumn As New DataGridViewButtonColumn With {
                .Name = "Actions",
                .HeaderText = "Actions",
                .Width = 150,
                .FlatStyle = FlatStyle.Flat,
                .Text = "Select Action",
                .UseColumnTextForButtonValue = True
            }

            actionColumn.DefaultCellStyle.BackColor = Color.FromArgb(100, 181, 246)
            actionColumn.DefaultCellStyle.ForeColor = Color.White
            actionColumn.DefaultCellStyle.Font = New Font("Arial", 9, FontStyle.Bold)
            actionColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvResidentAyudas.Columns.Add(actionColumn)

            ' Attach standard event handlers
            AddHandler dgvResidentAyudas.CellClick, AddressOf dgvResidentAyudas_CellClick
            AddHandler dgvResidentAyudas.CellMouseEnter, AddressOf dgvResidentAyudas_CellMouseEnter
            AddHandler dgvResidentAyudas.CellMouseLeave, AddressOf dgvResidentAyudas_CellMouseLeave

        Catch ex As Exception
            Debug.WriteLine("ConfigureDataGridView Error: " & ex.Message)
        End Try
    End Sub

    Private Sub ApplyPermissions()
        ' Record New Ayuda button — CanAdd on AyudaMain_Form
        btnRecordNewAyuda.Visible = LogInForm.CanAdd("AyudaMain_Form")
        ' Audit button — CanView on AyudaAudit_Form
        btnAudit.Visible = LogInForm.CanView("AyudaAudit_Form")
    End Sub

    Private Sub RefreshTabCounts()
        Dim counts = ayudaLogic.GetResidentAidCounts()
        btnActiveTab.Text = $"Active Ayuda ({counts.Item1})"
        btnArchivedTab.Text = $"Archived ({counts.Item2})"
    End Sub

    Private Sub UpdateTabStyling()
        If Not _isViewingArchived Then
            btnActiveTab.BackColor = Color.FromArgb(0, 137, 123)
            btnActiveTab.ForeColor = Color.White
            btnActiveTab.FlatAppearance.BorderSize = 0

            btnArchivedTab.BackColor = Color.White
            btnArchivedTab.ForeColor = Color.FromArgb(55, 65, 81)
            btnArchivedTab.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219)
            btnArchivedTab.FlatAppearance.BorderSize = 1
        Else
            btnActiveTab.BackColor = Color.White
            btnActiveTab.ForeColor = Color.FromArgb(55, 65, 81)
            btnActiveTab.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219)
            btnActiveTab.FlatAppearance.BorderSize = 1

            btnArchivedTab.BackColor = Color.FromArgb(0, 137, 123)
            btnArchivedTab.ForeColor = Color.White
            btnArchivedTab.FlatAppearance.BorderSize = 0
        End If
    End Sub

    Private Sub btnActiveTab_Click(sender As Object, e As EventArgs) Handles btnActiveTab.Click
        _isViewingArchived = False
        _currentPage = 1
        UpdateTabStyling()
        LoadAllResidentAids()
    End Sub

    Private Sub btnArchivedTab_Click(sender As Object, e As EventArgs) Handles btnArchivedTab.Click
        _isViewingArchived = True
        _currentPage = 1
        UpdateTabStyling()
        LoadAllResidentAids()
    End Sub

    ''' <summary>
    ''' Loads active or archived resident aid records with pagination.
    ''' </summary>
    Private Sub LoadAllResidentAids()
        Try
            RefreshTabCounts()
            Dim searchTerm As String = txtSearch.Text.Trim()
            Dim dataTable As DataTable = ayudaLogic.GetResidentAidsPaged(_isViewingArchived, searchTerm, _currentPage, _pageSize, _totalRecords)

            Dim computedPages As Integer = Math.Max(1, CInt(Math.Ceiling(_totalRecords / CDbl(Math.Max(1, _pageSize)))))
            If _currentPage > computedPages Then _currentPage = computedPages

            dgvResidentAyudas.DataSource = dataTable
            DataGridViewHelper.UpdatePaginationUI(
                lblShowingInfo, lblPageInfo, btnFirstPage, btnPrevPage, btnNextPage, btnLastPage,
                _currentPage, _pageSize, _totalRecords, _totalPages)
        Catch ex As Exception
            MsgBox("Error loading records: " & ex.Message, MsgBoxStyle.Critical, "Error")
            Debug.WriteLine("LoadAllResidentAids Error: " & ex.Message)
        End Try
    End Sub

    Private Sub cbPageSize_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbPageSize.SelectedIndexChanged
        If _isInitializingPageSize Then Return
        Dim parsed As Integer
        If Integer.TryParse(cbPageSize.SelectedItem?.ToString(), parsed) AndAlso parsed > 0 Then
            _pageSize = parsed
            _currentPage = 1
            LoadAllResidentAids()
        End If
    End Sub

    Private Sub btnFirstPage_Click(sender As Object, e As EventArgs) Handles btnFirstPage.Click
        If _currentPage <> 1 Then
            _currentPage = 1
            LoadAllResidentAids()
        End If
    End Sub

    Private Sub btnPrevPage_Click(sender As Object, e As EventArgs) Handles btnPrevPage.Click
        If _currentPage > 1 Then
            _currentPage -= 1
            LoadAllResidentAids()
        End If
    End Sub

    Private Sub btnNextPage_Click(sender As Object, e As EventArgs) Handles btnNextPage.Click
        If _currentPage < _totalPages Then
            _currentPage += 1
            LoadAllResidentAids()
        End If
    End Sub

    Private Sub btnLastPage_Click(sender As Object, e As EventArgs) Handles btnLastPage.Click
        If _currentPage <> _totalPages Then
            _currentPage = _totalPages
            LoadAllResidentAids()
        End If
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            _currentPage = 1
            LoadAllResidentAids()
            e.SuppressKeyPress = True
        End If
    End Sub

    ''' <summary>
    ''' Handle DataGridView CellClick to trigger Action Menu
    ''' </summary>
    Private Sub dgvResidentAyudas_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvResidentAyudas.CellClick
        Try
            ' Ignore header clicks
            If e.RowIndex < 0 Then Return

            ' Store selected ID from the row
            selectedResidentAidId = CInt(dgvResidentAyudas.Rows(e.RowIndex).Cells("ResidentAidId").Value)

            ' If the Action button was clicked, show the context menu
            If e.ColumnIndex = dgvResidentAyudas.Columns("Actions").Index Then
                ShowActionMenu(e)
            End If

        Catch ex As Exception
            MsgBox("Error handling cell click: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    ''' <summary>
    ''' Shows the Action Menu (View Details, Archive) at the mouse position.
    ''' Update Record has been removed to prevent data integrity errors.
    ''' </summary>
    Private Sub ShowActionMenu(e As DataGridViewCellEventArgs)
        Try
            Dim contextMenu As New ContextMenuStrip()
            contextMenu.Font = New Font("Arial", 10, FontStyle.Regular)
            contextMenu.BackColor = Color.White
            contextMenu.ForeColor = Color.Black

            ' View Details — always available
            Dim viewItem As New ToolStripMenuItem("View Details")
            AddHandler viewItem.Click, Sub() HandleViewClick()
            contextMenu.Items.Add(viewItem)

            If _isViewingArchived Then
                If LogInForm.CanDelete("AyudaMain_Form") OrElse LogInForm.CanEdit("AyudaMain_Form") Then
                    contextMenu.Items.Add(New ToolStripSeparator())
                    Dim retrieveItem As New ToolStripMenuItem("Retrieve / Restore")
                    retrieveItem.BackColor = Color.FromArgb(212, 237, 218)
                    retrieveItem.ForeColor = Color.FromArgb(21, 87, 36)
                    AddHandler retrieveItem.Click, Sub() HandleRestoreClick()
                    contextMenu.Items.Add(retrieveItem)
                End If
            Else
                ' Archive — CanDelete on AyudaMain_Form
                If LogInForm.CanDelete("AyudaMain_Form") Then
                    contextMenu.Items.Add(New ToolStripSeparator())
                    Dim archiveItem As New ToolStripMenuItem("Archive")
                    archiveItem.BackColor = Color.FromArgb(255, 200, 200)
                    archiveItem.ForeColor = Color.FromArgb(244, 67, 54)
                    AddHandler archiveItem.Click, Sub() HandleArchiveClick()
                    contextMenu.Items.Add(archiveItem)
                End If
            End If

            contextMenu.Show(dgvResidentAyudas, dgvResidentAyudas.PointToClient(MousePosition))

        Catch ex As Exception
            Debug.WriteLine("ShowActionMenu Error: " & ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' Handle View logic - Opens AyudaEditRecording_Form in read-only mode so the
    ''' user can inspect the full record without being able to modify anything.
    ''' </summary>
    Private Sub HandleViewClick()
        Try
            If selectedResidentAidId <= 0 Then
                MsgBox("Please select a record first.", MsgBoxStyle.Exclamation, "No Selection")
                Return
            End If

            If Dashboard_Layout.CurrentInstance IsNot Nothing Then
                Dim viewForm As New AyudaEditRecording_Form()
                viewForm.TargetResidentAidId = selectedResidentAidId
                viewForm.IsReadOnly = True          ' ← enforce view-only
                Dashboard_Layout.CurrentInstance.LoadContentPanel(viewForm)
            End If
        Catch ex As Exception
            MsgBox("Error loading view form: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub




    ''' <summary>
    ''' Handle Archive logic - Confirmation and DB update
    ''' </summary>
    Private Sub HandleArchiveClick()
        Try
            Dim resName As String = dgvResidentAyudas.CurrentRow.Cells("ResidentName").Value.ToString()

            If MsgBox("Archive record for " & resName & "? You can retrieve it later from the Archived tab.", MsgBoxStyle.Question Or MsgBoxStyle.YesNo, "Confirm Archive") = MsgBoxResult.Yes Then
                Dim result = ayudaLogic.ArchiveResidentAid(selectedResidentAidId)
                If result.IsSuccess Then
                    MsgBox(result.Message, MsgBoxStyle.Information, "Success")
                    LoadAllResidentAids()
                Else
                    MsgBox(result.Message, MsgBoxStyle.Exclamation, "Error")
                End If
            End If
        Catch ex As Exception
            MsgBox("Error during archive process: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub HandleRestoreClick()
        Try
            If Not (LogInForm.CanDelete("AyudaMain_Form") OrElse LogInForm.CanEdit("AyudaMain_Form")) Then
                MsgBox("You do not have permission to retrieve archived Ayuda records.", MsgBoxStyle.Exclamation, "Access Denied")
                Return
            End If

            Dim resName As String = dgvResidentAyudas.CurrentRow.Cells("ResidentName").Value.ToString()

            If MsgBox("Retrieve Ayuda record for " & resName & " back to Active Ayuda?", MsgBoxStyle.Question Or MsgBoxStyle.YesNo, "Confirm Retrieve") = MsgBoxResult.Yes Then
                Dim result = ayudaLogic.RestoreResidentAid(selectedResidentAidId)
                If result.IsSuccess Then
                    MsgBox(result.Message, MsgBoxStyle.Information, "Success")
                    LoadAllResidentAids()
                Else
                    MsgBox(result.Message, MsgBoxStyle.Exclamation, "Error")
                End If
            End If
        Catch ex As Exception
            MsgBox("Error during retrieve process: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    ''' <summary>
    ''' Search button click handler.
    ''' </summary>
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            _currentPage = 1
            LoadAllResidentAids()
        Catch ex As Exception
            MsgBox("Search error: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    ' === MOUSE HOVER EFFECTS (Matches ResidentMain) ===

    Private Sub dgvResidentAyudas_CellMouseEnter(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex >= 0 AndAlso e.ColumnIndex = dgvResidentAyudas.Columns("Actions").Index Then
            dgvResidentAyudas.Rows(e.RowIndex).Cells(e.ColumnIndex).Style.BackColor = Color.FromArgb(66, 165, 245)
            dgvResidentAyudas.Cursor = Cursors.Hand
        End If
    End Sub

    Private Sub dgvResidentAyudas_CellMouseLeave(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex >= 0 AndAlso e.ColumnIndex = dgvResidentAyudas.Columns("Actions").Index Then
            dgvResidentAyudas.Rows(e.RowIndex).Cells(e.ColumnIndex).Style.BackColor = Color.FromArgb(100, 181, 246)
            dgvResidentAyudas.Cursor = Cursors.Default
        End If
    End Sub

    ' === GRADIENT AND ROUNDING HELPERS ===

    ''' <summary>
    ''' Apply gradient background to panel
    ''' </summary>
    Private Sub ApplyGradient(pnl As Control, ByVal startColorHex As String, ByVal endColorHex As String)
        Try
            Dim startColor = ColorTranslator.FromHtml(startColorHex)
            Dim endColor = ColorTranslator.FromHtml(endColorHex)
            Dim brush As New LinearGradientBrush(New Point(0, 0), New Point(pnl.Width, 0), startColor, endColor)
            Dim panelLocal = pnl
            AddHandler panelLocal.Paint, Sub(sender, e)
                                             e.Graphics.FillRectangle(brush, panelLocal.ClientRectangle)
                                         End Sub
        Catch ex As Exception
            Debug.WriteLine("ApplyGradient Error: " & ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' Apply rounded corners to button (with resize handler)
    ''' </summary>
    Private Sub RoundButtonCorners(ByVal btn As Button, ByVal radius As Integer)
        Try
            If btn Is Nothing Then Return

            ' Create local reference to fix the 'ByRef' Lambda error
            Dim btnLocal = btn
            ApplyButtonRoundedRegion(btnLocal, radius)

            AddHandler btnLocal.Resize, Sub(s, args)
                                            ApplyButtonRoundedRegion(btnLocal, radius)
                                        End Sub

        Catch ex As Exception
            Debug.WriteLine("RoundButtonCorners Error: " & ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' Applies the actual rounded region to the control.
    ''' </summary>
    Private Sub ApplyButtonRoundedRegion(btn As Button, radius As Integer)
        Try
            If btn Is Nothing OrElse btn.Width <= 0 OrElse btn.Height <= 0 Then Return

            Using p As New GraphicsPath()
                p.AddArc(0, 0, radius, radius, 180, 90)
                p.AddArc(btn.Width - radius, 0, radius, radius, 270, 90)
                p.AddArc(btn.Width - radius, btn.Height - radius, radius, radius, 0, 90)
                p.AddArc(0, btn.Height - radius, radius, radius, 90, 90)
                p.CloseFigure()
                btn.Region = New Region(p)
            End Using
        Catch ex As Exception
            Debug.WriteLine("ApplyButtonRoundedRegion Error: " & ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' Cleanup when form closes
    ''' </summary>
    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        Try
            If responsiveManager IsNot Nothing Then
                responsiveManager.Cleanup()
            End If
            MyBase.OnFormClosing(e)
        Catch ex As Exception
            Debug.WriteLine("OnFormClosing Error: " & ex.Message)
        End Try
    End Sub

    ' === BUTTON NAVIGATION ===

    Private Sub btnRecordNewAyuda_Click(sender As Object, e As EventArgs) Handles btnRecordNewAyuda.Click
        Try
            If Not LogInForm.CanAdd("AyudaMain_Form") Then
                MsgBox("You do not have permission to record new Ayuda claims.", MsgBoxStyle.Exclamation, "Access Denied")
                Return
            End If

            If Dashboard_Layout.CurrentInstance IsNot Nothing Then
                Dim recordAyudaProgramForm As New AyudaRecording_Form()
                Dashboard_Layout.CurrentInstance.LoadContentPanel(recordAyudaProgramForm)
            End If
        Catch ex As Exception
            Debug.WriteLine("btnRecordNewAyuda_Click Error: " & ex.Message)
        End Try
    End Sub

    Private Sub btnAudit_Click(sender As Object, e As EventArgs) Handles btnAudit.Click
        Try
            If Not LogInForm.CanView("AyudaAudit_Form") Then
                MsgBox("You do not have permission to view Ayuda Audit.", MsgBoxStyle.Exclamation, "Access Denied")
                Return
            End If

            If Dashboard_Layout.CurrentInstance IsNot Nothing Then
                Dim auditForm As New AyudaAudit_Form()
                Dashboard_Layout.CurrentInstance.LoadContentPanel(auditForm)
            End If
        Catch ex As Exception
            Debug.WriteLine("btnAudit_Click Error: " & ex.Message)
        End Try
    End Sub

End Class