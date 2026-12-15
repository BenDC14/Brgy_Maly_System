Imports System.Drawing.Drawing2D

Public Class ResidentMain_Form
    Private Const RESIDENT_FORM_CLASS As String = "ResidentMain_Form"

    Private residentLogic As New ResidentMainLogic()
    Private responsiveManager As ResidentMainResponsiveManager
    Private selectedResidentId As Integer = -1
    Private _isViewingArchived As Boolean = False
    Private _currentTabFilter As String = "Active"
    Private _currentPage As Integer = 1
    Private _pageSize As Integer = 20
    Private _totalRecords As Integer = 0
    Private _totalPages As Integer = 1
    Private _isInitializingPageSize As Boolean = False

    Private Sub ResidentMain_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UIUtilities.ApplyGradient(fillpanel, "#EDFFE9", "#FFFFFF")
        UIUtilities.RoundButtonCorners(btnSearch, 20)
        UIUtilities.RoundButtonCorners(btnAddNewResident, 20)
        UIUtilities.RoundButtonCorners(BtnImportResidents, 20)
        UIUtilities.RoundButtonCorners(btnActiveTab, 24)
        UIUtilities.RoundButtonCorners(btnInactiveTab, 24)
        UIUtilities.RoundButtonCorners(btnDeceasedTab, 24)
        UIUtilities.RoundButtonCorners(btnArchivedTab, 24)
        UIUtilities.RoundButtonCorners(btnFirstPage, 12)
        UIUtilities.RoundButtonCorners(btnPrevPage, 12)
        UIUtilities.RoundButtonCorners(btnNextPage, 12)
        UIUtilities.RoundButtonCorners(btnLastPage, 12)

        _isInitializingPageSize = True
        DataGridViewHelper.InitPageSizeComboBox(cbPageSize, _pageSize)
        _isInitializingPageSize = False

        responsiveManager = New ResidentMainResponsiveManager(Me)
        responsiveManager.Initialize()

        ConfigureDataGridView()
        UpdateTabStyling()
        LoadAllResidents()
        ApplyPermissions()
    End Sub

    Private Sub ApplyPermissions()
        btnAddNewResident.Visible = LogInForm.CanAdd(RESIDENT_FORM_CLASS)
        BtnImportResidents.Visible = LogInForm.CanView("ResidentImport_Form")
    End Sub

    Private Sub ConfigureDataGridView()
        DataGridViewHelper.ApplyStandardStyling(dgvResidents)

        dgvResidents.AllowUserToResizeRows = False
        dgvResidents.EnableHeadersVisualStyles = False
        dgvResidents.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvResidents.MultiSelect = False

        With dgvResidents
            .BackgroundColor = Color.White
            .BorderStyle = BorderStyle.None
            .GridColor = Color.FromArgb(220, 220, 220)
            .ColumnHeadersHeight = 40
            .RowTemplate.Height = 40
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        End With

        With dgvResidents.ColumnHeadersDefaultCellStyle
            .BackColor = Color.FromArgb(60, 137, 66)
            .ForeColor = Color.White
            .Font = New Font("Arial", 11, FontStyle.Bold)
            .Alignment = DataGridViewContentAlignment.MiddleCenter
            .Padding = New Padding(5)
            .SelectionBackColor = Color.FromArgb(60, 137, 66)
        End With

        With dgvResidents.DefaultCellStyle
            .Font = New Font("Arial", 10, FontStyle.Regular)
            .ForeColor = Color.FromArgb(64, 64, 64)
            .BackColor = Color.White
            .Alignment = DataGridViewContentAlignment.MiddleLeft
            .Padding = New Padding(5, 0, 5, 0)
            .SelectionBackColor = Color.FromArgb(200, 230, 201)
            .SelectionForeColor = Color.FromArgb(64, 64, 64)
        End With

        With dgvResidents.AlternatingRowsDefaultCellStyle
            .BackColor = Color.FromArgb(248, 248, 248)
            .SelectionBackColor = Color.FromArgb(200, 230, 201)
        End With

        DataGridViewHelper.AddTextColumn(dgvResidents, "ResidentId", "", "ResidentId", 0, True)
        dgvResidents.Columns("ResidentId").Visible = False

        dgvResidents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvResidents.DefaultCellStyle.WrapMode = DataGridViewTriState.False

        Dim colFullName As New DataGridViewTextBoxColumn With {
            .Name = "FullName", .HeaderText = "Full Name (LN, FN MN)", .DataPropertyName = "FullName",
            .ReadOnly = True, .FillWeight = 22, .MinimumWidth = 165
        }
        dgvResidents.Columns.Add(colFullName)

        Dim colBday As New DataGridViewTextBoxColumn With {
            .Name = "DateOfBirth", .HeaderText = "Birthday", .DataPropertyName = "DateOfBirth",
            .ReadOnly = True, .FillWeight = 10, .MinimumWidth = 90
        }
        colBday.DefaultCellStyle.Format = "MMM dd, yyyy"
        colBday.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvResidents.Columns.Add(colBday)

        Dim colResidency As New DataGridViewTextBoxColumn With {
            .Name = "ResidencyDuration", .HeaderText = "Residency", .DataPropertyName = "ResidencyDuration",
            .ReadOnly = True, .FillWeight = 10, .MinimumWidth = 85
        }
        colResidency.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvResidents.Columns.Add(colResidency)

        dgvResidents.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "Sex", .HeaderText = "Gender", .DataPropertyName = "Sex",
            .ReadOnly = True, .FillWeight = 6, .MinimumWidth = 60
        })
        dgvResidents.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "CivilStatus", .HeaderText = "Civil Status", .DataPropertyName = "CivilStatus",
            .ReadOnly = True, .FillWeight = 9, .MinimumWidth = 80
        })
        dgvResidents.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "ContactNumber", .HeaderText = "Contact #", .DataPropertyName = "ContactNumber",
            .ReadOnly = True, .FillWeight = 10, .MinimumWidth = 90
        })
        dgvResidents.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "ResidentStatus", .HeaderText = "Status", .DataPropertyName = "ResidentStatus",
            .ReadOnly = True, .FillWeight = 7, .MinimumWidth = 70
        })
        dgvResidents.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "HouseholdAddress", .HeaderText = "Household Address", .DataPropertyName = "HouseholdAddress",
            .ReadOnly = True, .FillWeight = 16, .MinimumWidth = 135
        })

        Dim actionColumn As New DataGridViewButtonColumn With {
            .Name = "Actions",
            .HeaderText = "Actions",
            .FillWeight = 10,
            .MinimumWidth = 110,
            .FlatStyle = FlatStyle.Flat,
            .Text = "Select Action",
            .UseColumnTextForButtonValue = True
        }

        actionColumn.DefaultCellStyle.BackColor = Color.FromArgb(100, 181, 246)
        actionColumn.DefaultCellStyle.ForeColor = Color.White
        actionColumn.DefaultCellStyle.Font = New Font("Arial", 9, FontStyle.Bold)
        actionColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvResidents.Columns.Add(actionColumn)

        AddHandler dgvResidents.CellClick, AddressOf dgvResidents_CellClick
        AddHandler dgvResidents.CellFormatting, AddressOf dgvResidents_CellFormatting
        AddHandler dgvResidents.DataBindingComplete, AddressOf dgvResidents_DataBindingComplete
        AddHandler dgvResidents.CellMouseEnter, AddressOf dgvResidents_CellMouseEnter
        AddHandler dgvResidents.CellMouseLeave, AddressOf dgvResidents_CellMouseLeave
    End Sub

    Private Sub dgvResidents_DataBindingComplete(sender As Object, e As DataGridViewBindingCompleteEventArgs)
        If Not dgvResidents.Columns.Contains("Actions") Then Return
        Dim colIdx As Integer = dgvResidents.Columns("Actions").Index
        For Each row As DataGridViewRow In dgvResidents.Rows
            Dim cell = row.Cells(colIdx)
            cell.Style.BackColor = Color.FromArgb(74, 144, 226)
            cell.Style.ForeColor = Color.White
            cell.Style.SelectionBackColor = Color.FromArgb(52, 122, 204)
            cell.Style.SelectionForeColor = Color.White
        Next
    End Sub

    Private Sub dgvResidents_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        If dgvResidents.Columns(e.ColumnIndex).Name = "Actions" Then
            e.CellStyle.BackColor = Color.FromArgb(74, 144, 226)
            e.CellStyle.ForeColor = Color.White
            e.CellStyle.SelectionBackColor = Color.FromArgb(52, 122, 204)
            e.CellStyle.SelectionForeColor = Color.White
        End If
    End Sub

    Private Sub RefreshTabCounts()
        Dim counts = residentLogic.GetResidentTabCounts()
        btnActiveTab.Text = $"Active Residents ({counts.Item1})"
        btnInactiveTab.Text = $"Inactive ({counts.Item2})"
        btnDeceasedTab.Text = $"Deceased ({counts.Item3})"
        btnArchivedTab.Text = $"Archived ({counts.Item4})"
        responsiveManager?.ReflowPillTabs()
    End Sub

    Private Sub UpdateTabStyling()
        Dim tabs As Button() = {btnActiveTab, btnInactiveTab, btnDeceasedTab, btnArchivedTab}
        Dim keys As String() = {"Active", "Inactive", "Deceased", "Archived"}

        For i As Integer = 0 To tabs.Length - 1
            Dim isSelected As Boolean = String.Equals(_currentTabFilter, keys(i), StringComparison.OrdinalIgnoreCase)
            If isSelected Then
                tabs(i).BackColor = Color.FromArgb(0, 137, 123)
                tabs(i).ForeColor = Color.White
                tabs(i).FlatAppearance.BorderSize = 0
            Else
                tabs(i).BackColor = Color.White
                tabs(i).ForeColor = Color.FromArgb(55, 65, 81)
                tabs(i).FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219)
                tabs(i).FlatAppearance.BorderSize = 1
            End If
        Next
    End Sub

    Private Sub btnActiveTab_Click(sender As Object, e As EventArgs) Handles btnActiveTab.Click
        _currentTabFilter = "Active"
        _isViewingArchived = False
        _currentPage = 1
        UpdateTabStyling()
        LoadAllResidents()
    End Sub

    Private Sub btnInactiveTab_Click(sender As Object, e As EventArgs) Handles btnInactiveTab.Click
        _currentTabFilter = "Inactive"
        _isViewingArchived = False
        _currentPage = 1
        UpdateTabStyling()
        LoadAllResidents()
    End Sub

    Private Sub btnDeceasedTab_Click(sender As Object, e As EventArgs) Handles btnDeceasedTab.Click
        _currentTabFilter = "Deceased"
        _isViewingArchived = False
        _currentPage = 1
        UpdateTabStyling()
        LoadAllResidents()
    End Sub

    Private Sub btnArchivedTab_Click(sender As Object, e As EventArgs) Handles btnArchivedTab.Click
        _currentTabFilter = "Archived"
        _isViewingArchived = True
        _currentPage = 1
        UpdateTabStyling()
        LoadAllResidents()
    End Sub

    Private Sub LoadAllResidents()
        Try
            RefreshTabCounts()
            Dim searchTerm As String = txtSearch.Text.Trim()
            Dim dataTable As DataTable = residentLogic.GetResidentsPaged(_isViewingArchived, searchTerm, _currentPage, _pageSize, _totalRecords, _currentTabFilter)

            Dim computedPages As Integer = Math.Max(1, CInt(Math.Ceiling(_totalRecords / CDbl(Math.Max(1, _pageSize)))))
            If _currentPage > computedPages Then _currentPage = computedPages

            dgvResidents.DataSource = dataTable
            AutoAdjustColumnWidths()
            DataGridViewHelper.UpdatePaginationUI(
                lblShowingInfo, lblPageInfo, btnFirstPage, btnPrevPage, btnNextPage, btnLastPage,
                _currentPage, _pageSize, _totalRecords, _totalPages)
        Catch ex As Exception
            MsgBox("Error loading residents: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub cbPageSize_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbPageSize.SelectedIndexChanged
        If _isInitializingPageSize Then Return
        Dim parsed As Integer
        If Integer.TryParse(cbPageSize.SelectedItem?.ToString(), parsed) AndAlso parsed > 0 Then
            _pageSize = parsed
            _currentPage = 1
            LoadAllResidents()
        End If
    End Sub

    Private Sub btnFirstPage_Click(sender As Object, e As EventArgs) Handles btnFirstPage.Click
        If _currentPage <> 1 Then
            _currentPage = 1
            LoadAllResidents()
        End If
    End Sub

    Private Sub btnPrevPage_Click(sender As Object, e As EventArgs) Handles btnPrevPage.Click
        If _currentPage > 1 Then
            _currentPage -= 1
            LoadAllResidents()
        End If
    End Sub

    Private Sub btnNextPage_Click(sender As Object, e As EventArgs) Handles btnNextPage.Click
        If _currentPage < _totalPages Then
            _currentPage += 1
            LoadAllResidents()
        End If
    End Sub

    Private Sub btnLastPage_Click(sender As Object, e As EventArgs) Handles btnLastPage.Click
        If _currentPage <> _totalPages Then
            _currentPage = _totalPages
            LoadAllResidents()
        End If
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            _currentPage = 1
            LoadAllResidents()
            e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub AutoAdjustColumnWidths()
        ' AutoSizeColumnsMode.Fill handles proportional column sizing cleanly so Actions never clips or overlaps.
    End Sub

    Private Sub btnAddNewResident_Click(sender As Object, e As EventArgs) Handles btnAddNewResident.Click
        Try
            If Not LogInForm.CanAdd(RESIDENT_FORM_CLASS) Then
                MsgBox("You do not have permission to add residents.", MsgBoxStyle.Exclamation, "Access Denied")
                Return
            End If

            If Dashboard_Layout.CurrentInstance IsNot Nothing Then
                Dim residentAddingForm As New ResidentAdding_Form()
                Dashboard_Layout.CurrentInstance.LoadContentPanel(residentAddingForm)
            End If

        Catch ex As Exception
            MsgBox("Error loading form: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub BtnImportResidents_Click(sender As Object, e As EventArgs) Handles BtnImportResidents.Click
        Try
            If Not LogInForm.CanView("ResidentImport_Form") Then
                MsgBox("You do not have permission to access Resident Import.", MsgBoxStyle.Exclamation, "Access Denied")
                Return
            End If

            If Dashboard_Layout.CurrentInstance IsNot Nothing Then
                Dim residentImportForm As New ResidentImport_Form()
                Dashboard_Layout.CurrentInstance.LoadContentPanel(residentImportForm)
            End If

        Catch ex As Exception
            MsgBox("Error loading Resident Import: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            _currentPage = 1
            LoadAllResidents()
        Catch ex As Exception
            MsgBox("Error searching residents: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub dgvResidents_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvResidents.CellClick
        Try
            If e.RowIndex < 0 Then Return

            selectedResidentId = CInt(dgvResidents.Rows(e.RowIndex).Cells("ResidentId").Value)

            If e.ColumnIndex = dgvResidents.Columns("Actions").Index Then
                ShowActionMenu(e)
            End If

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub ShowActionMenu(e As DataGridViewCellEventArgs)
        Try
            Dim contextMenu As New ContextMenuStrip()
            contextMenu.Font = New Font("Arial", 10, FontStyle.Regular)
            contextMenu.BackColor = Color.White
            contextMenu.ForeColor = Color.Black

            Dim viewItem As New ToolStripMenuItem("View Details")
            viewItem.BackColor = Color.FromArgb(240, 240, 240)
            AddHandler viewItem.Click, Sub() HandleViewClick()
            contextMenu.Items.Add(viewItem)

            If _isViewingArchived Then
                If LogInForm.CanDelete(RESIDENT_FORM_CLASS) OrElse LogInForm.CanEdit(RESIDENT_FORM_CLASS) Then
                    contextMenu.Items.Add(New ToolStripSeparator())
                    Dim retrieveItem As New ToolStripMenuItem("Retrieve / Restore")
                    retrieveItem.BackColor = Color.FromArgb(212, 237, 218)
                    retrieveItem.ForeColor = Color.FromArgb(21, 87, 36)
                    AddHandler retrieveItem.Click, Sub() HandleRestoreClick()
                    contextMenu.Items.Add(retrieveItem)
                End If
            Else
                If LogInForm.CanEdit(RESIDENT_FORM_CLASS) Then
                    Dim updateItem As New ToolStripMenuItem("Update Resident")
                    updateItem.BackColor = Color.FromArgb(240, 240, 240)
                    AddHandler updateItem.Click, Sub() HandleUpdateClick()
                    contextMenu.Items.Add(updateItem)

                    If Not String.Equals(_currentTabFilter, "Active", StringComparison.OrdinalIgnoreCase) Then
                        Dim markActiveItem As New ToolStripMenuItem("Set Status: Active")
                        markActiveItem.BackColor = Color.FromArgb(212, 237, 218)
                        markActiveItem.ForeColor = Color.FromArgb(21, 87, 36)
                        AddHandler markActiveItem.Click, Sub() HandleSetStatusClick("Active")
                        contextMenu.Items.Add(markActiveItem)
                    End If
                End If

                If LogInForm.CanDelete(RESIDENT_FORM_CLASS) Then
                    contextMenu.Items.Add(New ToolStripSeparator())

                    Dim archiveItem As New ToolStripMenuItem("Archive")
                    archiveItem.BackColor = Color.FromArgb(255, 200, 200)
                    archiveItem.ForeColor = Color.FromArgb(244, 67, 54)
                    AddHandler archiveItem.Click, Sub() HandleArchiveClick()
                    contextMenu.Items.Add(archiveItem)
                End If
            End If

            contextMenu.Show(dgvResidents, dgvResidents.PointToClient(MousePosition))

        Catch ex As Exception
            MsgBox("Error showing menu: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub dgvResidents_CellMouseEnter(sender As Object, e As DataGridViewCellEventArgs) Handles dgvResidents.CellMouseEnter
        Try
            If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
                If e.ColumnIndex = dgvResidents.Columns("Actions").Index Then
                    dgvResidents.Rows(e.RowIndex).Cells(e.ColumnIndex).Style.BackColor = Color.FromArgb(66, 165, 245)
                    dgvResidents.Cursor = Cursors.Hand
                End If
            End If
        Catch
        End Try
    End Sub

    Private Sub dgvResidents_CellMouseLeave(sender As Object, e As DataGridViewCellEventArgs) Handles dgvResidents.CellMouseLeave
        Try
            If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
                If e.ColumnIndex = dgvResidents.Columns("Actions").Index Then
                    dgvResidents.Rows(e.RowIndex).Cells(e.ColumnIndex).Style.BackColor = Color.FromArgb(100, 181, 246)
                    dgvResidents.Cursor = Cursors.Default
                End If
            End If
        Catch
        End Try
    End Sub

    Private Sub HandleViewClick()
        Try
            If Dashboard_Layout.CurrentInstance IsNot Nothing Then
                Dim residentAddingForm As New ResidentAdding_Form(selectedResidentId, True)
                Dashboard_Layout.CurrentInstance.LoadContentPanel(residentAddingForm)
            End If

        Catch ex As Exception
            MsgBox("Error loading view form: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub HandleUpdateClick()
        Try
            If Not LogInForm.CanEdit(RESIDENT_FORM_CLASS) Then
                MsgBox("You do not have permission to edit residents.", MsgBoxStyle.Exclamation, "Access Denied")
                Return
            End If

            If Dashboard_Layout.CurrentInstance IsNot Nothing Then
                Dim residentAddingForm As New ResidentAdding_Form(selectedResidentId, False)
                Dashboard_Layout.CurrentInstance.LoadContentPanel(residentAddingForm)
            End If

        Catch ex As Exception
            MsgBox("Error loading update form: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub HandleArchiveClick()
        Try
            If Not LogInForm.CanDelete(RESIDENT_FORM_CLASS) Then
                MsgBox("You do not have permission to archive residents.", MsgBoxStyle.Exclamation, "Access Denied")
                Return
            End If

            Dim residentName As String = If(dgvResidents.SelectedRows(0).Cells("FullName").Value?.ToString(), "this resident")

            If MsgBox("Archive " & residentName & "? You can retrieve it later from the Archived tab.", MsgBoxStyle.Question Or MsgBoxStyle.YesNo, "Confirm Archive") = MsgBoxResult.No Then
                Return
            End If

            Dim result As ResidentMainLogic.ResidentResult = residentLogic.ArchiveResident(selectedResidentId)

            If result.IsSuccess Then
                MsgBox(result.Message, MsgBoxStyle.Information, "Success")
                LoadAllResidents()
                selectedResidentId = -1
            Else
                MsgBox(result.Message, MsgBoxStyle.Exclamation, "Error")
            End If

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub HandleRestoreClick()
        Try
            If Not (LogInForm.CanDelete(RESIDENT_FORM_CLASS) OrElse LogInForm.CanEdit(RESIDENT_FORM_CLASS)) Then
                MsgBox("You do not have permission to retrieve archived residents.", MsgBoxStyle.Exclamation, "Access Denied")
                Return
            End If

            Dim residentName As String = If(dgvResidents.SelectedRows(0).Cells("FullName").Value?.ToString(), "this resident")

            If MsgBox("Retrieve " & residentName & " back to Residents list?", MsgBoxStyle.Question Or MsgBoxStyle.YesNo, "Confirm Retrieve") = MsgBoxResult.No Then
                Return
            End If

            Dim result As ResidentMainLogic.ResidentResult = residentLogic.RestoreResident(selectedResidentId)

            If result.IsSuccess Then
                MsgBox(result.Message, MsgBoxStyle.Information, "Success")
                LoadAllResidents()
                selectedResidentId = -1
            Else
                MsgBox(result.Message, MsgBoxStyle.Exclamation, "Error")
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub HandleSetStatusClick(newStatus As String)
        Try
            If Not LogInForm.CanEdit(RESIDENT_FORM_CLASS) Then
                MsgBox("You do not have permission to edit residents.", MsgBoxStyle.Exclamation, "Access Denied")
                Return
            End If

            Dim residentName As String = If(dgvResidents.SelectedRows(0).Cells("FullName").Value?.ToString(), "this resident")

            If MsgBox("Change status of " & residentName & " to " & newStatus & "?", MsgBoxStyle.Question Or MsgBoxStyle.YesNo, "Confirm Status Change") = MsgBoxResult.No Then
                Return
            End If

            Dim result As ResidentMainLogic.ResidentResult = residentLogic.UpdateResidentStatus(selectedResidentId, newStatus)
            If result.IsSuccess Then
                MsgBox(result.Message, MsgBoxStyle.Information, "Success")
                LoadAllResidents()
                selectedResidentId = -1
            Else
                MsgBox(result.Message, MsgBoxStyle.Exclamation, "Error")
            End If
        Catch ex As Exception
            MsgBox("Error updating status: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        If responsiveManager IsNot Nothing Then
            responsiveManager.Cleanup()
        End If

        MyBase.OnFormClosing(e)
    End Sub

End Class
