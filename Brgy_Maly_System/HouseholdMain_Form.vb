Imports System.Drawing.Drawing2D

Public Class HouseholdMain_Form
    ' === Service Layer (Business Logic) ===
    Private householdLogic As New HouseholdMainLogic()

    ' === Responsive Manager Instance ===
    Private responsiveManager As HouseholdMainResponsiveManager

    ' === UI State ===
    Private selectedHouseholdId As Integer = -1
    Private selectedActionType As String = "" ' Track which action is clicked
    Private _isViewingArchived As Boolean = False
    Private _currentPage As Integer = 1
    Private _pageSize As Integer = 20
    Private _totalRecords As Integer = 0
    Private _totalPages As Integer = 1
    Private _isInitializingPageSize As Boolean = False

    Private Sub HouseholdMain_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' === Apply Gradient ===
        UIUtilities.ApplyGradient(FillPanel, "#EDFFE9", "#FFFFFF")

        ' === Apply Button Styling - Using UIUtilities ===
        UIUtilities.RoundButtonCorners(btnSearch, 20)
        UIUtilities.RoundButtonCorners(BtnImportHousehold, 20)
        UIUtilities.RoundButtonCorners(btnActiveTab, 24)
        UIUtilities.RoundButtonCorners(btnArchivedTab, 24)
        UIUtilities.RoundButtonCorners(btnFirstPage, 12)
        UIUtilities.RoundButtonCorners(btnPrevPage, 12)
        UIUtilities.RoundButtonCorners(btnNextPage, 12)
        UIUtilities.RoundButtonCorners(btnLastPage, 12)

        _isInitializingPageSize = True
        DataGridViewHelper.InitPageSizeComboBox(cbPageSize, _pageSize)
        _isInitializingPageSize = False

        ' === Initialize Responsive Manager ===
        responsiveManager = New HouseholdMainResponsiveManager(Me)
        responsiveManager.Initialize()

        ' === Configure DataGridView ===
        ConfigureDataGridView()

        UpdateTabStyling()

        ' === Load All Households ===
        LoadAllHouseholds()

        ApplyPermissions()
    End Sub

    Private Sub ApplyPermissions()
        BtnImportHousehold.Visible = LogInForm.CanView("HouseholdImport_Form")
    End Sub

    ''' <summary>
    ''' Import Household button click - Opens HouseholdImport_Form
    ''' </summary>
    Private Sub BtnImportHousehold_Click(sender As Object, e As EventArgs) Handles BtnImportHousehold.Click
        Try
            If Not LogInForm.CanView("HouseholdImport_Form") Then
                MsgBox("You do not have permission to access Household Import.", MsgBoxStyle.Exclamation, "Access Denied")
                Return
            End If

            If Dashboard_Layout.CurrentInstance IsNot Nothing Then
                Dashboard_Layout.CurrentInstance.LoadContentPanel(New HouseholdImport_Form())
            End If
        Catch ex As Exception
            MsgBox("Error opening Household Import: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    ''' <summary>
    ''' Configure DataGridView with modern styling and single Action column
    ''' </summary>
    Private Sub ConfigureDataGridView()
        ' === Apply standard styling using DataGridViewHelper ===
        DataGridViewHelper.ApplyStandardStyling(dgvHouseholdInfo)

        ' === Configure advanced properties ===
        dgvHouseholdInfo.AllowUserToResizeRows = False
        dgvHouseholdInfo.EnableHeadersVisualStyles = False
        dgvHouseholdInfo.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvHouseholdInfo.MultiSelect = False

        ' === Modern styling overrides ===
        With dgvHouseholdInfo
            .BackgroundColor = Color.White
            .BorderStyle = BorderStyle.None
            .GridColor = Color.FromArgb(220, 220, 220)
            .ColumnHeadersHeight = 40
            .RowTemplate.Height = 45
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        End With

        ' === Column Headers Styling ===
        With dgvHouseholdInfo.ColumnHeadersDefaultCellStyle
            .BackColor = Color.FromArgb(60, 137, 66)
            .ForeColor = Color.White
            .Font = New Font("Arial", 11, FontStyle.Bold)
            .Alignment = DataGridViewContentAlignment.MiddleCenter
            .Padding = New Padding(5)
            .SelectionBackColor = Color.FromArgb(60, 137, 66)
        End With

        ' === Row Styling ===
        With dgvHouseholdInfo.DefaultCellStyle
            .Font = New Font("Arial", 10, FontStyle.Regular)
            .ForeColor = Color.FromArgb(64, 64, 64)
            .BackColor = Color.White
            .Alignment = DataGridViewContentAlignment.MiddleLeft
            .Padding = New Padding(5, 0, 5, 0)
            .SelectionBackColor = Color.FromArgb(200, 230, 201)
            .SelectionForeColor = Color.FromArgb(64, 64, 64)
        End With

        ' === Alternate Row Color ===
        With dgvHouseholdInfo.AlternatingRowsDefaultCellStyle
            .BackColor = Color.FromArgb(248, 248, 248)
            .SelectionBackColor = Color.FromArgb(200, 230, 201)
        End With

        ' === ADD DATA COLUMNS USING DataGridViewHelper ===
        ' Hidden ID Column
        DataGridViewHelper.AddTextColumn(dgvHouseholdInfo, "HouseholdID", "", "HouseholdID", 0, True)
        dgvHouseholdInfo.Columns("HouseholdID").Visible = False

        ' Street Name
        DataGridViewHelper.AddTextColumn(dgvHouseholdInfo, "StreetName", "Street / Subdivision", "StreetName", 220, True)

        ' House Number
        DataGridViewHelper.AddTextColumn(dgvHouseholdInfo, "HouseNumber", "House #", "HouseNumber", 100, True)

        ' Block Number
        DataGridViewHelper.AddTextColumn(dgvHouseholdInfo, "BlockNumber", "Block #", "BlockNumber", 90, True)

        ' Lot Number
        DataGridViewHelper.AddTextColumn(dgvHouseholdInfo, "LotNumber", "Lot #", "LotNumber", 90, True)

        ' Phase Number
        DataGridViewHelper.AddTextColumn(dgvHouseholdInfo, "PhaseNumber", "Phase #", "PhaseNumber", 90, True)

        ' Area Number
        DataGridViewHelper.AddTextColumn(dgvHouseholdInfo, "AreaNumber", "Area #", "AreaNumber", 90, True)

        ' === SINGLE ACTION COLUMN with all actions ===
        Dim actionColumn As New DataGridViewButtonColumn With {
            .Name = "Actions",
            .HeaderText = "Actions",
            .Width = 220,
            .FlatStyle = FlatStyle.Flat,
            .Text = "▼ Select Action"
        }
        actionColumn.DefaultCellStyle.BackColor = Color.FromArgb(100, 181, 246)
        actionColumn.DefaultCellStyle.ForeColor = Color.White
        actionColumn.DefaultCellStyle.Font = New Font("Arial", 9, FontStyle.Bold)
        actionColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvHouseholdInfo.Columns.Add(actionColumn)

        ' === ADD CELLCLICK EVENT ===
        AddHandler dgvHouseholdInfo.CellClick, AddressOf dgvHouseholdInfo_CellClick
        AddHandler dgvHouseholdInfo.CellFormatting, AddressOf dgvHouseholdInfo_CellFormatting
        AddHandler dgvHouseholdInfo.DataBindingComplete, AddressOf dgvHouseholdInfo_DataBindingComplete
        AddHandler dgvHouseholdInfo.CellMouseEnter, AddressOf dgvHouseholdInfo_CellMouseEnter
        AddHandler dgvHouseholdInfo.CellMouseLeave, AddressOf dgvHouseholdInfo_CellMouseLeave
    End Sub

    Private Sub dgvHouseholdInfo_DataBindingComplete(sender As Object, e As DataGridViewBindingCompleteEventArgs)
        If Not dgvHouseholdInfo.Columns.Contains("Actions") Then Return
        Dim colIdx As Integer = dgvHouseholdInfo.Columns("Actions").Index
        For Each row As DataGridViewRow In dgvHouseholdInfo.Rows
            Dim cell = row.Cells(colIdx)
            cell.Style.BackColor = Color.FromArgb(74, 144, 226)
            cell.Style.ForeColor = Color.White
            cell.Style.SelectionBackColor = Color.FromArgb(52, 122, 204)
            cell.Style.SelectionForeColor = Color.White
        Next
    End Sub

    Private Sub dgvHouseholdInfo_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        If dgvHouseholdInfo.Columns(e.ColumnIndex).Name = "Actions" Then
            e.CellStyle.BackColor = Color.FromArgb(74, 144, 226)
            e.CellStyle.ForeColor = Color.White
            e.CellStyle.SelectionBackColor = Color.FromArgb(52, 122, 204)
            e.CellStyle.SelectionForeColor = Color.White
        End If
    End Sub

    Private Sub RefreshTabCounts()
        Dim counts = householdLogic.GetHouseholdCounts()
        btnActiveTab.Text = $"Active Households ({counts.Item1})"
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
        LoadAllHouseholds()
    End Sub

    Private Sub btnArchivedTab_Click(sender As Object, e As EventArgs) Handles btnArchivedTab.Click
        _isViewingArchived = True
        _currentPage = 1
        UpdateTabStyling()
        LoadAllHouseholds()
    End Sub

    ''' <summary>
    ''' Load active or archived households with pagination
    ''' </summary>
    Private Sub LoadAllHouseholds()
        Try
            RefreshTabCounts()
            Dim searchTerm As String = txtSearch.Text.Trim()
            Dim dataTable As DataTable = householdLogic.GetHouseholdsPaged(_isViewingArchived, searchTerm, _currentPage, _pageSize, _totalRecords)

            Dim computedPages As Integer = Math.Max(1, CInt(Math.Ceiling(_totalRecords / CDbl(Math.Max(1, _pageSize)))))
            If _currentPage > computedPages Then _currentPage = computedPages

            dgvHouseholdInfo.DataSource = dataTable
            AutoAdjustColumnWidths()
            DataGridViewHelper.UpdatePaginationUI(
                lblShowingInfo, lblPageInfo, btnFirstPage, btnPrevPage, btnNextPage, btnLastPage,
                _currentPage, _pageSize, _totalRecords, _totalPages)
        Catch ex As Exception
            MsgBox("Error loading households: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub cbPageSize_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbPageSize.SelectedIndexChanged
        If _isInitializingPageSize Then Return
        Dim parsed As Integer
        If Integer.TryParse(cbPageSize.SelectedItem?.ToString(), parsed) AndAlso parsed > 0 Then
            _pageSize = parsed
            _currentPage = 1
            LoadAllHouseholds()
        End If
    End Sub

    Private Sub btnFirstPage_Click(sender As Object, e As EventArgs) Handles btnFirstPage.Click
        If _currentPage <> 1 Then
            _currentPage = 1
            LoadAllHouseholds()
        End If
    End Sub

    Private Sub btnPrevPage_Click(sender As Object, e As EventArgs) Handles btnPrevPage.Click
        If _currentPage > 1 Then
            _currentPage -= 1
            LoadAllHouseholds()
        End If
    End Sub

    Private Sub btnNextPage_Click(sender As Object, e As EventArgs) Handles btnNextPage.Click
        If _currentPage < _totalPages Then
            _currentPage += 1
            LoadAllHouseholds()
        End If
    End Sub

    Private Sub btnLastPage_Click(sender As Object, e As EventArgs) Handles btnLastPage.Click
        If _currentPage <> _totalPages Then
            _currentPage = _totalPages
            LoadAllHouseholds()
        End If
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            _currentPage = 1
            LoadAllHouseholds()
            e.SuppressKeyPress = True
        End If
    End Sub

    ''' <summary>
    ''' Auto-adjust column widths to fit properly
    ''' </summary>
    Private Sub AutoAdjustColumnWidths()
        Try
            Dim totalWidth As Integer = 0
            For Each col In dgvHouseholdInfo.Columns
                If col.Visible Then
                    totalWidth += col.Width
                End If
            Next

            ' Distribute remaining space to StreetName column
            If totalWidth < dgvHouseholdInfo.Width Then
                Dim remainingWidth As Integer = dgvHouseholdInfo.Width - totalWidth - 25
                If remainingWidth > 0 AndAlso dgvHouseholdInfo.Columns.Contains(dgvHouseholdInfo.Columns("StreetName")) Then
                    dgvHouseholdInfo.Columns("StreetName").Width += remainingWidth
                End If
            End If
        Catch ex As Exception
            Debug.WriteLine("Error adjusting column widths: " & ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' Search button click
    ''' </summary>
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            _currentPage = 1
            LoadAllHouseholds()
        Catch ex As Exception
            MsgBox("Error searching households: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    ''' <summary>
    ''' DataGridView cell click event - Show action menu
    ''' </summary>
    Private Sub dgvHouseholdInfo_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvHouseholdInfo.CellClick
        Try
            If e.RowIndex < 0 Then Return

            ' === Get Household ID ===
            selectedHouseholdId = CInt(dgvHouseholdInfo.Rows(e.RowIndex).Cells("HouseholdID").Value)

            ' === If Actions column clicked, show context menu ===
            If e.ColumnIndex = dgvHouseholdInfo.Columns("Actions").Index Then
                ShowActionMenu(e)
            End If

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    ''' <summary>
    ''' Show context menu with action options
    ''' </summary>
    Private Sub ShowActionMenu(e As DataGridViewCellEventArgs)
        Try
            Dim contextMenu As New ContextMenuStrip()
            contextMenu.Font = New Font("Arial", 10, FontStyle.Regular)
            contextMenu.BackColor = Color.White
            contextMenu.ForeColor = Color.Black

            If _isViewingArchived Then
                If LogInForm.CanDelete("HouseholdMain_Form") OrElse LogInForm.CanEdit("HouseholdMain_Form") Then
                    Dim retrieveItem As New ToolStripMenuItem("Retrieve / Restore")
                    retrieveItem.BackColor = Color.FromArgb(212, 237, 218)
                    retrieveItem.ForeColor = Color.FromArgb(21, 87, 36)
                    AddHandler retrieveItem.Click, Sub() HandleRestoreClick()
                    contextMenu.Items.Add(retrieveItem)
                End If
            Else
                ' View Family — requires CanView on HouseholdViewFamily_Form
                If LogInForm.CanView("HouseholdViewFamily_Form") Then
                    Dim viewItem As New ToolStripMenuItem("View Family")
                    viewItem.BackColor = Color.FromArgb(240, 240, 240)
                    AddHandler viewItem.Click, Sub() HandleViewFamilyClick()
                    contextMenu.Items.Add(viewItem)
                End If

                ' Edit Household — requires CanEdit on HouseholdMain_Form
                If LogInForm.CanEdit("HouseholdMain_Form") Then
                    Dim editItem As New ToolStripMenuItem("Edit Household")
                    editItem.BackColor = Color.FromArgb(240, 240, 240)
                    AddHandler editItem.Click, Sub() HandleEditClick()
                    contextMenu.Items.Add(editItem)
                End If

                ' Add Family — requires CanAdd on HouseholdViewFamily_Form
                If LogInForm.CanAdd("HouseholdViewFamily_Form") Then
                    Dim addItem As New ToolStripMenuItem("Add Family")
                    addItem.BackColor = Color.FromArgb(240, 240, 240)
                    AddHandler addItem.Click, Sub() HandleAddFamilyClick()
                    contextMenu.Items.Add(addItem)
                End If

                ' Archive — requires CanDelete on HouseholdMain_Form
                If LogInForm.CanDelete("HouseholdMain_Form") Then
                    contextMenu.Items.Add(New ToolStripSeparator())
                    Dim archiveItem As New ToolStripMenuItem("Archive")
                    archiveItem.BackColor = Color.FromArgb(255, 200, 200)
                    archiveItem.ForeColor = Color.FromArgb(244, 67, 54)
                    AddHandler archiveItem.Click, Sub() HandleArchiveClick()
                    contextMenu.Items.Add(archiveItem)
                End If
            End If

            If contextMenu.Items.Count > 0 Then
                contextMenu.Show(dgvHouseholdInfo, dgvHouseholdInfo.PointToClient(MousePosition))
            End If

        Catch ex As Exception
            MsgBox("Error showing menu: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    ''' <summary>
    ''' Highlight button on mouse enter
    ''' </summary>
    Private Sub dgvHouseholdInfo_CellMouseEnter(sender As Object, e As DataGridViewCellEventArgs) Handles dgvHouseholdInfo.CellMouseEnter
        Try
            If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
                Dim cell = dgvHouseholdInfo.Rows(e.RowIndex).Cells(e.ColumnIndex)
                If e.ColumnIndex = dgvHouseholdInfo.Columns("Actions").Index Then
                    ' Highlight action button
                    cell.Style.BackColor = Color.FromArgb(66, 165, 245)
                    dgvHouseholdInfo.Cursor = Cursors.Hand
                End If
            End If
        Catch
        End Try
    End Sub

    ''' <summary>
    ''' Reset button color on mouse leave
    ''' </summary>
    Private Sub dgvHouseholdInfo_CellMouseLeave(sender As Object, e As DataGridViewCellEventArgs) Handles dgvHouseholdInfo.CellMouseLeave
        Try
            If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
                If e.ColumnIndex = dgvHouseholdInfo.Columns("Actions").Index Then
                    dgvHouseholdInfo.Rows(e.RowIndex).Cells(e.ColumnIndex).Style.BackColor = Color.FromArgb(100, 181, 246)
                    dgvHouseholdInfo.Cursor = Cursors.Default
                End If
            End If
        Catch
        End Try
    End Sub

    ''' <summary>
    ''' Handle Edit button click
    ''' </summary>
    Private Sub HandleEditClick()
        Try
            If Dashboard_Layout.CurrentInstance IsNot Nothing Then
                Dim householdEditForm As New HouseholdEdit_Form(selectedHouseholdId)
                Dashboard_Layout.CurrentInstance.LoadContentPanel(householdEditForm)
            End If
        Catch ex As Exception
            MsgBox("Error loading edit form: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    ''' <summary>
    ''' Handle View Family button click
    ''' </summary>
    Private Sub HandleViewFamilyClick()
        Try
            If Dashboard_Layout.CurrentInstance IsNot Nothing Then
                Dim householdViewFamilyForm As New HouseholdViewFamily_Form(selectedHouseholdId)
                Dashboard_Layout.CurrentInstance.LoadContentPanel(householdViewFamilyForm)
            End If
        Catch ex As Exception
            MsgBox("Error loading view family form: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    ''' <summary>
    ''' Handle Add Family button click
    ''' </summary>
    Private Sub HandleAddFamilyClick()
        Try
            If Dashboard_Layout.CurrentInstance IsNot Nothing Then
                Dim householdAddFamilyForm As New HouseholdAddNewFamily_Form(selectedHouseholdId)
                Dashboard_Layout.CurrentInstance.LoadContentPanel(householdAddFamilyForm)
            End If
        Catch ex As Exception
            MsgBox("Error loading add family form: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    ''' <summary>
    ''' Handle Archive button click
    ''' </summary>
    Private Sub HandleArchiveClick()
        Try
            Dim streetName As String = dgvHouseholdInfo.Rows.Cast(Of DataGridViewRow)().FirstOrDefault(Function(r) CInt(r.Cells("HouseholdID").Value) = selectedHouseholdId)?.Cells("StreetName").Value?.ToString()

            If MsgBox("Archive Household (" & streetName & ")? You can retrieve it later from the Archived tab.", MsgBoxStyle.Question Or MsgBoxStyle.YesNo, "Confirm Archive") = MsgBoxResult.No Then
                Return
            End If

            Dim result As HouseholdMainLogic.HouseholdResult = householdLogic.ArchiveHousehold(selectedHouseholdId)

            If result.IsSuccess Then
                MsgBox(result.Message, MsgBoxStyle.Information, "Success")
                LoadAllHouseholds()
                selectedHouseholdId = -1
            Else
                MsgBox(result.Message, MsgBoxStyle.Exclamation, "Error")
            End If

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub HandleRestoreClick()
        Try
            If Not (LogInForm.CanDelete("HouseholdMain_Form") OrElse LogInForm.CanEdit("HouseholdMain_Form")) Then
                MsgBox("You do not have permission to retrieve archived households.", MsgBoxStyle.Exclamation, "Access Denied")
                Return
            End If

            Dim streetName As String = dgvHouseholdInfo.Rows.Cast(Of DataGridViewRow)().FirstOrDefault(Function(r) CInt(r.Cells("HouseholdID").Value) = selectedHouseholdId)?.Cells("StreetName").Value?.ToString()

            If MsgBox("Retrieve Household (" & streetName & ") back to Active Households?", MsgBoxStyle.Question Or MsgBoxStyle.YesNo, "Confirm Retrieve") = MsgBoxResult.No Then
                Return
            End If

            Dim result As HouseholdMainLogic.HouseholdResult = householdLogic.RestoreHousehold(selectedHouseholdId)

            If result.IsSuccess Then
                MsgBox(result.Message, MsgBoxStyle.Information, "Success")
                LoadAllHouseholds()
                selectedHouseholdId = -1
            Else
                MsgBox(result.Message, MsgBoxStyle.Exclamation, "Error")
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    ''' <summary>
    ''' Cleanup when form closes
    ''' </summary>
    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        If responsiveManager IsNot Nothing Then
            responsiveManager.Cleanup()
        End If
        MyBase.OnFormClosing(e)
    End Sub


End Class