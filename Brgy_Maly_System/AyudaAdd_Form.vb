Imports System.Data
Imports System.Drawing.Drawing2D
Imports System.Collections.Generic

''' <summary>
''' Form for adding and editing barangay ayuda programs.
'''
''' Changes from original:
'''   1. "[ All ]" sentinel at the top of CLBTargetPeople — click to select/deselect all
'''   2. txtTargetSlots is now editable; leaving it (or pressing Enter) triggers the
'''      fairness-based random selection algorithm
'''   3. DGV shows an "Edit" button column instead of a standalone btnEdit;
'''      is_active column is removed from view but kept hidden for logic
'''   4. LIFO ordering in DGV (newest ayuda first)
'''   5. Ongoing ayudas are locked for editing; only the Barangay Captain can bypass
'''   6. btnEdit (standalone) is hidden — editing is done via the in-row button
'''   7. DTP values default to today; max = today + 2 years; end > start enforced
'''   8. AutoDeactivate runs on load (expired date OR slots filled → is_active = 0)
''' </summary>
Public Class AyudaAdd_Form

    Private ayudaLogic As New AyudaAddLogic()
    Private responsiveManager As AyudaAddResponsiveUIManager
    Private currentEditingAidId As Integer = -1

    ' Master DataTable of residents loaded for the selected category (or All)
    Private _beneficiariesDt As New DataTable()
    Private masterResidentList As New List(Of AyudaAddLogic.ResidentBeneficiaryItem)()

    ' Tracks which ResidentIDs have been checked, even when search filters hide them
    Private checkedResidentIds As New HashSet(Of Integer)()
    Private _isBeneficiaryGridLocked As Boolean = False
    Private _isOngoingFoodCaptainEdit As Boolean = False
    Private _lockedClaimedResidentIds As New HashSet(Of Integer)()

    ' Flag to prevent recursive event firing
    Private _isSuppressingCheck As Boolean = False
    Private _isInitializingCategories As Boolean = False

    ' Index of the Edit button column in dgvAyudas
    Private _editColIndex As Integer = -1

    ' ── Form Load ─────────────────────────────────────────────────────────────────

    Private Sub AyudaAdd_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ApplyGradient(FillPanel, "#EDFFE9", "#FFFFFF")

            RoundButtonCorners(btnSave, 20)
            RoundButtonCorners(btnClearForm, 16)
            RoundButtonCorners(btnSelectAll, 16)
            RoundButtonCorners(btnPrintExport, 20)

            ' Hide the standalone Edit button and old CLB — replaced by dgvBeneficiaries
            btnEdit.Visible = False
            CLBTargetPeople.Visible = False

            responsiveManager = New AyudaAddResponsiveUIManager(Me)
            responsiveManager.Initialize()

            ' Auto-deactivate any expired or slot-filled ayudas before loading the DGV
            ayudaLogic.AutoDeactivateExpiredAndFullAyudas()

            ConfigureAyudasDGV()
            ConfigureBeneficiariesDGV()
            SetupAssistanceTypeComboBox()

            ' Wire up events BEFORE LoadCategories so selecting index 0 loads all residents automatically
            AddHandler cbcategories.SelectedIndexChanged, AddressOf cbcategories_SelectedIndexChanged
            AddHandler txtsearchresi.TextChanged, AddressOf txtsearchresi_TextChanged
            AddHandler txtTargetSlots.Leave, AddressOf txtTargetSlots_Leave
            AddHandler txtTargetSlots.KeyDown, AddressOf txtTargetSlots_KeyDown
            AddHandler txtOthers.TextChanged, AddressOf txtOthers_TextChanged

            LoadCategories()
            LoadAllAyudas()

            ' DTP: default to today; cap at 2 years from now
            Dim today As Date = Now.Date
            AyudaStartDTP.MinDate = today
            AyudaStartDTP.MaxDate = today.AddYears(2)
            AyudaStartDTP.Value = today

            AyudaEndDTP.MinDate = today
            AyudaEndDTP.MaxDate = today.AddYears(2)
            AyudaEndDTP.Value = today.AddMonths(1)

            rbIsActiveYes.Checked = True
            txtOthers.Enabled = False

            ' Load all active residents immediately even without category selection
            RefreshBeneficiariesGrid()

        Catch ex As Exception
            MsgBox("Error initializing form: " & ex.Message, MsgBoxStyle.Critical, "Initialization Error")
            Debug.WriteLine("AyudaAdd_Form_Load Error: " & ex.Message)
        End Try
    End Sub

    Private Sub ConfigureBeneficiariesDGV()
        Try
            dgvBeneficiaries.AutoGenerateColumns = False
            dgvBeneficiaries.Columns.Clear()
            dgvBeneficiaries.ReadOnly = False
            dgvBeneficiaries.AllowUserToAddRows = False
            dgvBeneficiaries.AllowUserToDeleteRows = False
            dgvBeneficiaries.AllowUserToResizeRows = False
            dgvBeneficiaries.RowHeadersVisible = False
            dgvBeneficiaries.EnableHeadersVisualStyles = False
            dgvBeneficiaries.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvBeneficiaries.MultiSelect = False
            dgvBeneficiaries.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

            dgvBeneficiaries.BackgroundColor = Color.White
            dgvBeneficiaries.GridColor = Color.FromArgb(209, 213, 219)
            dgvBeneficiaries.ColumnHeadersHeight = 40
            dgvBeneficiaries.RowTemplate.Height = 36
            dgvBeneficiaries.RowTemplate.MinimumHeight = 36
            dgvBeneficiaries.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells

            dgvBeneficiaries.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(60, 137, 66)
            dgvBeneficiaries.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            dgvBeneficiaries.ColumnHeadersDefaultCellStyle.Font = New Font("Arial", 11.5F, FontStyle.Bold)
            dgvBeneficiaries.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            dgvBeneficiaries.DefaultCellStyle.Font = New Font("Arial", 11.5F, FontStyle.Regular)
            dgvBeneficiaries.DefaultCellStyle.ForeColor = Color.Black
            dgvBeneficiaries.DefaultCellStyle.BackColor = Color.White
            dgvBeneficiaries.DefaultCellStyle.Padding = New Padding(6, 4, 6, 4)
            dgvBeneficiaries.DefaultCellStyle.WrapMode = DataGridViewTriState.True
            dgvBeneficiaries.DefaultCellStyle.SelectionBackColor = Color.FromArgb(200, 230, 201)
            dgvBeneficiaries.DefaultCellStyle.SelectionForeColor = Color.Black
            dgvBeneficiaries.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 250, 245)

            Dim chkCol As New DataGridViewCheckBoxColumn With {
                .Name = "colSelect",
                .HeaderText = "Select",
                .DataPropertyName = "Selected",
                .FillWeight = 7,
                .MinimumWidth = 65,
                .ReadOnly = False
            }
            chkCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvBeneficiaries.Columns.Add(chkCol)

            dgvBeneficiaries.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "ResidentId", .DataPropertyName = "ResidentId", .Visible = False
            })
            dgvBeneficiaries.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "PriorCount", .DataPropertyName = "PriorCount", .Visible = False
            })
            dgvBeneficiaries.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "LastFoodAidDate", .DataPropertyName = "LastFoodAidDate", .Visible = False
            })

            dgvBeneficiaries.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "FullName", .DataPropertyName = "FullName",
                .HeaderText = "Full Name (LN, FN MN)", .FillWeight = 22, .ReadOnly = True
            })
            dgvBeneficiaries.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "Address", .DataPropertyName = "Address",
                .HeaderText = "Address", .FillWeight = 30, .ReadOnly = True
            })
            dgvBeneficiaries.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "ContactNumber", .DataPropertyName = "ContactNumber",
                .HeaderText = "Contact #", .FillWeight = 13, .ReadOnly = True
            })
            dgvBeneficiaries.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "LastAyuda1", .DataPropertyName = "LastAyuda1",
                .HeaderText = "Last Ayuda 1", .FillWeight = 14, .ReadOnly = True
            })
            dgvBeneficiaries.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "LastAyuda2", .DataPropertyName = "LastAyuda2",
                .HeaderText = "Last Ayuda 2", .FillWeight = 14, .ReadOnly = True
            })

            AddHandler dgvBeneficiaries.CurrentCellDirtyStateChanged, AddressOf dgvBeneficiaries_CurrentCellDirtyStateChanged
            AddHandler dgvBeneficiaries.CellValueChanged, AddressOf dgvBeneficiaries_CellValueChanged
            AddHandler dgvBeneficiaries.CellFormatting, AddressOf dgvBeneficiaries_CellFormatting
        Catch ex As Exception
            Debug.WriteLine("ConfigureBeneficiariesDGV Error: " & ex.Message)
        End Try
    End Sub

    ' ── Category Change ───────────────────────────────────────────────────────────

    Friend Function IsFoodAssistanceSelected() As Boolean
        Return IsFoodTypeName(GetAssistanceType())
    End Function

    Public Shared Function IsFoodTypeName(assistanceType As String) As Boolean
        Return If(assistanceType, "").IndexOf("food", StringComparison.OrdinalIgnoreCase) >= 0
    End Function

    Private Sub txtOthers_TextChanged(sender As Object, e As EventArgs)
        SyncFoodSixMonthFlags()
    End Sub

    Private Sub SyncFoodSixMonthFlags()
        Dim isFood As Boolean = IsFoodAssistanceSelected()
        For Each item In masterResidentList
            item.ShowFoodSixMonthFlag = isFood
        Next
    End Sub

    ''' <summary>
    ''' When the resident category changes, reload residents into CLBTargetPeople.
    ''' </summary>
    Private Sub cbcategories_SelectedIndexChanged(sender As Object, e As EventArgs)
        If _isInitializingCategories Then Return
        Try
            Dim categoryId As Integer = GetSelectedCategoryId()
            checkedResidentIds.Clear()
            masterResidentList = ayudaLogic.GetResidentsByCategoryForEnlistment(categoryId)
            SyncFoodSixMonthFlags()
            txtTargetSlots.Clear()
            txtTargetSlots.ReadOnly = False
            txtTargetSlots.BackColor = Color.FromArgb(237, 237, 237)
            RefreshBeneficiariesGrid()
        Catch ex As Exception
            Debug.WriteLine("cbcategories_SelectedIndexChanged Error: " & ex.Message)
        End Try
    End Sub

    ' ── Target Slots: Auto Random Selection ──────────────────────────────────────

    ''' <summary>
    ''' Triggers random selection when the user moves away from txtTargetSlots.
    ''' </summary>
    Private Sub txtTargetSlots_Leave(sender As Object, e As EventArgs)
        ApplyRandomSelection()
    End Sub

    ''' <summary>
    ''' Triggers random selection when the user presses Enter inside txtTargetSlots.
    ''' </summary>
    Private Sub txtTargetSlots_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            ApplyRandomSelection()
            e.SuppressKeyPress = True
        End If
    End Sub

    ''' <summary>
    ''' Runs the fairness-based random selection algorithm.
    ''' Prioritises residents who never received this category's ayuda,
    ''' then those whose last receipt was longest ago.
    ''' </summary>
    Private Sub ApplyRandomSelection()
        Try
            Dim targetText As String = txtTargetSlots.Text.Trim()
            Dim targetCount As Integer

            ' Nothing typed yet — do nothing
            If Not Integer.TryParse(targetText, targetCount) OrElse targetCount <= 0 Then Return

            Dim categoryId As Integer = GetSelectedCategoryId()
            If categoryId < 0 Then categoryId = 0

            ' Ensure masterResidentList matches the active category / All
            If masterResidentList Is Nothing OrElse masterResidentList.Count = 0 Then
                masterResidentList = ayudaLogic.GetResidentsByCategoryForEnlistment(categoryId)
            End If

            ' Warn and cap if target exceeds available residents
            If masterResidentList.Count > 0 AndAlso targetCount > masterResidentList.Count Then
                MsgBox("Target slots (" & targetCount & ") exceeds the available residents in this category (" &
                       masterResidentList.Count & "). All residents will be selected.",
                       MsgBoxStyle.Information, "Auto-adjusted")
                targetCount = masterResidentList.Count
                txtTargetSlots.Text = targetCount.ToString()
            End If

            ' Run algorithm (prioritizing residents without recent Food Assistance when applicable)
            Dim recentFoodCount As Integer = 0
            Dim assistanceType As String = If(cbAssistanceType.SelectedItem?.ToString(), "")
            Dim selectedIds As List(Of Integer) =
                ayudaLogic.GetResidentsPrioritizedByAyudaHistory(categoryId, targetCount, assistanceType, recentFoodCount)

            checkedResidentIds.Clear()
            For Each id As Integer In selectedIds
                checkedResidentIds.Add(id)
            Next

            ' Update txtTargetSlots to reflect actual count (may differ if DB had fewer)
            txtTargetSlots.Text = checkedResidentIds.Count.ToString()

            ' Once residents are generated, lock Target Slots so it cannot be manually tampered with
            If checkedResidentIds.Count > 0 Then
                txtTargetSlots.ReadOnly = True
                txtTargetSlots.BackColor = Color.FromArgb(235, 235, 235)
            End If

            SyncFoodSixMonthFlags()
            SyncCheckboxesInGrid()

            If IsFoodAssistanceSelected() AndAlso recentFoodCount > 0 Then
                MsgBox($"{recentFoodCount} selected resident(s) claimed Food Assistance within the last 6 months " &
                       "(included because fewer residents without recent Food Assistance were available).",
                       MsgBoxStyle.Information, "Food Assistance Notice")
            End If

        Catch ex As Exception
            Debug.WriteLine("ApplyRandomSelection Error: " & ex.Message)
        End Try
    End Sub

    ' ── Beneficiaries DataGridView: Load, Filter, Check ──────────────────────────

    Private Sub txtsearchresi_TextChanged(sender As Object, e As EventArgs)
        RefreshBeneficiariesGrid()
    End Sub

    Private Sub RefreshBeneficiariesGrid()
        Try
            Dim catId As Integer = Math.Max(0, GetSelectedCategoryId())
            _beneficiariesDt = ayudaLogic.GetBeneficiariesWithHistory(catId, currentEditingAidId, txtsearchresi.Text.Trim())
            dgvBeneficiaries.DataSource = _beneficiariesDt
            SyncCheckboxesInGrid()
            UpdateTargetSlotCount()
        Catch ex As Exception
            Debug.WriteLine("RefreshBeneficiariesGrid Error: " & ex.Message)
        End Try
    End Sub

    Private Sub SyncCheckboxesInGrid()
        _isSuppressingCheck = True
        Try
            For Each row As DataGridViewRow In dgvBeneficiaries.Rows
                Dim rawId = row.Cells("ResidentId").Value
                If rawId Is Nothing OrElse IsDBNull(rawId) Then Continue For
                Dim resId As Integer = Convert.ToInt32(rawId)
                row.Cells("colSelect").Value = checkedResidentIds.Contains(resId)
            Next
            If _beneficiariesDt IsNot Nothing Then _beneficiariesDt.AcceptChanges()
            UpdateSelectAllButtonText()
        Finally
            _isSuppressingCheck = False
        End Try
    End Sub

    Private Sub dgvBeneficiaries_CurrentCellDirtyStateChanged(sender As Object, e As EventArgs)
        If _isSuppressingCheck Then Return
        If dgvBeneficiaries.IsCurrentCellDirty AndAlso dgvBeneficiaries.CurrentCell IsNot Nothing AndAlso
           dgvBeneficiaries.CurrentCell.OwningColumn.Name = "colSelect" Then
            dgvBeneficiaries.CommitEdit(DataGridViewDataErrorContexts.Commit)
        End If
    End Sub

    Private Sub dgvBeneficiaries_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs)
        If _isSuppressingCheck OrElse e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        If dgvBeneficiaries.Columns(e.ColumnIndex).Name <> "colSelect" Then Return

        If _isBeneficiaryGridLocked Then
            MsgBox("Only the Barangay Captain can modify beneficiaries of a saved Ayuda program.", MsgBoxStyle.Information, "Locked")
            SyncCheckboxesInGrid()
            Return
        End If

        Try
            Dim row = dgvBeneficiaries.Rows(e.RowIndex)
            Dim resId As Integer = Convert.ToInt32(row.Cells("ResidentId").Value)
            Dim fullName As String = If(row.Cells("FullName").Value?.ToString(), "")
            Dim rawVal = row.Cells("colSelect").Value
            Dim newChecked As Boolean = (rawVal IsNot Nothing AndAlso Not IsDBNull(rawVal) AndAlso Convert.ToBoolean(rawVal))

            If Not newChecked AndAlso _lockedClaimedResidentIds.Contains(resId) Then
                MsgBox("Cannot remove this resident because they have already claimed this Ayuda.", MsgBoxStyle.Information, "Already Claimed")
                SyncCheckboxesInGrid()
                Return
            End If

            If newChecked AndAlso IsFoodAssistanceSelected() Then
                Dim rawFood = row.Cells("LastFoodAidDate").Value
                If rawFood IsNot Nothing AndAlso Not IsDBNull(rawFood) Then
                    Dim foodDt As DateTime = Convert.ToDateTime(rawFood)
                    If foodDt.Date >= DateTime.Today.AddMonths(-6) Then
                        Dim ans = MsgBox(
                            $"Notice: {fullName} already claimed Food Assistance on {foodDt:MMM dd, yyyy} (within the last 6 months)." & vbCrLf & vbCrLf &
                            "Do you still want to enlist this resident?",
                            MsgBoxStyle.Exclamation Or MsgBoxStyle.YesNo, "Food Assistance Within 6 Months")
                        If ans <> MsgBoxResult.Yes Then
                            SyncCheckboxesInGrid()
                            Return
                        End If
                    End If
                End If
            End If

            If newChecked Then
                checkedResidentIds.Add(resId)
            Else
                checkedResidentIds.Remove(resId)
            End If
            UpdateTargetSlotCount()
            UpdateSelectAllButtonText()
        Catch ex As Exception
            Debug.WriteLine("dgvBeneficiaries_CellValueChanged Error: " & ex.Message)
        End Try
    End Sub

    Private Sub UpdateSelectAllButtonText()
        If btnSelectAll Is Nothing OrElse dgvBeneficiaries Is Nothing Then Return
        If dgvBeneficiaries.Rows.Count = 0 Then
            btnSelectAll.Text = "Select All"
            Return
        End If
        Dim allVisibleChecked As Boolean = True
        For Each row As DataGridViewRow In dgvBeneficiaries.Rows
            Dim rawId = row.Cells("ResidentId").Value
            If rawId Is Nothing OrElse IsDBNull(rawId) Then Continue For
            If Not checkedResidentIds.Contains(Convert.ToInt32(rawId)) Then
                allVisibleChecked = False
                Exit For
            End If
        Next
        btnSelectAll.Text = If(allVisibleChecked, "Deselect All", "Select All")
    End Sub

    Private Sub btnSelectAll_Click(sender As Object, e As EventArgs) Handles btnSelectAll.Click
        If _isBeneficiaryGridLocked Then
            MsgBox("Only the Barangay Captain can modify beneficiaries of a saved Ayuda program.", MsgBoxStyle.Information, "Locked")
            Return
        End If
        If dgvBeneficiaries.Rows.Count = 0 Then Return

        Dim shouldSelectAll As Boolean = Not btnSelectAll.Text.Equals("Deselect All", StringComparison.OrdinalIgnoreCase)

        If shouldSelectAll Then
            Dim includeRecentFood As Boolean = True
            If IsFoodAssistanceSelected() Then
                Dim recentCnt As Integer = 0
                Dim cutoff As DateTime = DateTime.Today.AddMonths(-6)
                For Each row As DataGridViewRow In dgvBeneficiaries.Rows
                    Dim rawFood = row.Cells("LastFoodAidDate").Value
                    If rawFood IsNot Nothing AndAlso Not IsDBNull(rawFood) AndAlso Convert.ToDateTime(rawFood).Date >= cutoff Then
                        recentCnt += 1
                    End If
                Next
                If recentCnt > 0 Then
                    Dim ans = MsgBox(
                        $"{recentCnt} resident(s) in this list already claimed Food Assistance within the last 6 months." & vbCrLf & vbCrLf &
                        "Yes = Select ALL residents (including < 6 months)" & vbCrLf &
                        "No  = Select ONLY eligible residents (never / > 6 months)",
                        MsgBoxStyle.Question Or MsgBoxStyle.YesNoCancel, "Select All — Food Assistance")
                    If ans = MsgBoxResult.Cancel Then Return
                    includeRecentFood = (ans = MsgBoxResult.Yes)
                End If
            End If

            Dim cutoffDate As DateTime = DateTime.Today.AddMonths(-6)
            For Each row As DataGridViewRow In dgvBeneficiaries.Rows
                Dim rawId = row.Cells("ResidentId").Value
                If rawId Is Nothing OrElse IsDBNull(rawId) Then Continue For
                Dim resId As Integer = Convert.ToInt32(rawId)
                If Not includeRecentFood Then
                    Dim rawFood = row.Cells("LastFoodAidDate").Value
                    If rawFood IsNot Nothing AndAlso Not IsDBNull(rawFood) AndAlso Convert.ToDateTime(rawFood).Date >= cutoffDate Then
                        Continue For
                    End If
                End If
                checkedResidentIds.Add(resId)
            Next
        Else
            For Each row As DataGridViewRow In dgvBeneficiaries.Rows
                Dim rawId = row.Cells("ResidentId").Value
                If rawId Is Nothing OrElse IsDBNull(rawId) Then Continue For
                Dim resId As Integer = Convert.ToInt32(rawId)
                If _lockedClaimedResidentIds.Contains(resId) Then Continue For
                checkedResidentIds.Remove(resId)
            Next
        End If

        SyncCheckboxesInGrid()
        UpdateTargetSlotCount()
    End Sub

    Private Sub dgvBeneficiaries_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
        Try
            If e.RowIndex < 0 Then Return
            Dim row = dgvBeneficiaries.Rows(e.RowIndex)
            Dim rawPrior = row.Cells("PriorCount").Value
            Dim priorCount As Integer = If(rawPrior IsNot Nothing AndAlso Not IsDBNull(rawPrior), Convert.ToInt32(rawPrior), 0)
            If priorCount = 0 AndAlso dgvBeneficiaries.Columns(e.ColumnIndex).Name = "LastAyuda1" Then
                e.CellStyle.ForeColor = Color.FromArgb(22, 101, 52)
                e.CellStyle.Font = New Font(dgvBeneficiaries.DefaultCellStyle.Font, FontStyle.Bold)
            End If
        Catch
        End Try
    End Sub

    Private Sub FilterAndRenderCheckedListBox()
        RefreshBeneficiariesGrid()
    End Sub

    Private Sub UpdateTargetSlotCount()
        txtTargetSlots.Text = checkedResidentIds.Count.ToString()
    End Sub

    ' ── Categories & Assistance Type ─────────────────────────────────────────────

    Private Sub LoadCategories()
        Try
            _isInitializingCategories = True
            Dim dataTable As DataTable = ayudaLogic.GetAllCategories()
            Dim withAll As DataTable = dataTable.Clone()
            Dim allRow As DataRow = withAll.NewRow()
            allRow("CategoryId") = 0
            allRow("Category") = "All"
            withAll.Rows.Add(allRow)
            For Each r As DataRow In dataTable.Rows
                withAll.ImportRow(r)
            Next

            cbcategories.DataSource = Nothing
            cbcategories.Items.Clear()
            cbcategories.DropDownStyle = ComboBoxStyle.DropDownList
            cbcategories.DisplayMember = "Category"
            cbcategories.ValueMember = "CategoryId"
            cbcategories.DataSource = withAll
            cbcategories.SelectedValue = 0
        Catch ex As Exception
            MsgBox("Error loading categories: " & ex.Message, MsgBoxStyle.Critical, "Error")
            Debug.WriteLine("LoadCategories Error: " & ex.Message)
        Finally
            _isInitializingCategories = False
        End Try
    End Sub

    Private Sub SetupAssistanceTypeComboBox()
        Try
            cbAssistanceType.Items.Clear()
            cbAssistanceType.Items.Add("Cash Assistance")
            cbAssistanceType.Items.Add("Food Assistance")
            cbAssistanceType.Items.Add("Medical Assistance")
            cbAssistanceType.Items.Add("Educational Assistance")
            cbAssistanceType.Items.Add("Livelihood Assistance")
            cbAssistanceType.Items.Add("Shelter Assistance")
            cbAssistanceType.Items.Add("Others")
            cbAssistanceType.DropDownStyle = ComboBoxStyle.DropDownList
        Catch ex As Exception
            Debug.WriteLine("SetupAssistanceTypeComboBox Error: " & ex.Message)
        End Try
    End Sub

    ''' <summary>Enables txtOthers only when Assistance Type = "Others".</summary>
    Private Sub cbAssistanceType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbAssistanceType.SelectedIndexChanged
        Try
            If cbAssistanceType.SelectedItem Is Nothing Then Return
            Dim selectedValue As String = cbAssistanceType.SelectedItem.ToString()
            If selectedValue.Equals("Others", StringComparison.OrdinalIgnoreCase) Then
                txtOthers.Enabled = True
                txtOthers.Clear()
                txtOthers.Focus()
            Else
                txtOthers.Enabled = False
                txtOthers.Clear()
            End If

            SyncFoodSixMonthFlags()
            FilterAndRenderCheckedListBox()
        Catch ex As Exception
            Debug.WriteLine("cbAssistanceType_SelectedIndexChanged Error: " & ex.Message)
        End Try
    End Sub

    ' ── DGV Configuration ─────────────────────────────────────────────────────────

    ''' <summary>
    ''' Builds the DataGridView columns manually.
    ''' Changes vs original:
    '''   - is_active column is HIDDEN (kept for internal use)
    '''   - "Edit" button column added as the last visible column
    '''   - LIFO ordering handled by the SQL query (AidId DESC)
    ''' </summary>
    Private Sub ConfigureAyudasDGV()
        Try
            dgvAyudas.AutoGenerateColumns = False
            dgvAyudas.Columns.Clear()
            dgvAyudas.ReadOnly = False          ' needed for button column clicks
            dgvAyudas.AllowUserToAddRows = False
            dgvAyudas.AllowUserToDeleteRows = False
            dgvAyudas.RowHeadersVisible = False
            dgvAyudas.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvAyudas.MultiSelect = False

            dgvAyudas.BackgroundColor = Color.FromArgb(220, 220, 220)
            dgvAyudas.GridColor = Color.FromArgb(180, 180, 180)
            dgvAyudas.ColumnHeadersHeight = 35
            dgvAyudas.RowTemplate.Height = 30

            dgvAyudas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(60, 137, 66)
            dgvAyudas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            dgvAyudas.ColumnHeadersDefaultCellStyle.Font = New Font("Arial", 11, FontStyle.Bold)
            dgvAyudas.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            dgvAyudas.DefaultCellStyle.Font = New Font("Arial", 10)
            dgvAyudas.DefaultCellStyle.ForeColor = Color.Black
            dgvAyudas.DefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240)
            dgvAyudas.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
            dgvAyudas.DefaultCellStyle.Padding = New Padding(5)
            dgvAyudas.DefaultCellStyle.SelectionBackColor = Color.FromArgb(100, 200, 120)
            dgvAyudas.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(225, 225, 225)

            ' Hidden ID columns
            dgvAyudas.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "AidId", .DataPropertyName = "AidId",
                .HeaderText = "AidId", .Width = 0, .Visible = False})

            dgvAyudas.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "CategoryId", .DataPropertyName = "CategoryId",
                .HeaderText = "CategoryId", .Width = 0, .Visible = False})

            ' is_active kept HIDDEN for internal logic (edit lock, etc.)
            dgvAyudas.Columns.Add(New DataGridViewCheckBoxColumn With {
                .Name = "is_active", .DataPropertyName = "is_active",
                .Visible = False, .ReadOnly = True})

            ' Hidden date columns for ongoing-check comparison
            dgvAyudas.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "start_date", .DataPropertyName = "start_date",
                .Visible = False})

            dgvAyudas.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "end_date", .DataPropertyName = "end_date",
                .Visible = False})

            ' Visible data columns
            dgvAyudas.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "Category", .DataPropertyName = "Category",
                .HeaderText = "Resident Category", .Width = 150,
                .AutoSizeMode = DataGridViewAutoSizeColumnMode.None})

            dgvAyudas.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "source_agency", .DataPropertyName = "source_agency",
                .HeaderText = "Giver", .Width = 140,
                .AutoSizeMode = DataGridViewAutoSizeColumnMode.None})

            dgvAyudas.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "program_title", .DataPropertyName = "program_title",
                .HeaderText = "Program Name", .Width = 190,
                .AutoSizeMode = DataGridViewAutoSizeColumnMode.None})

            dgvAyudas.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "assistance_type", .DataPropertyName = "assistance_type",
                .HeaderText = "Assistance Type", .Width = 140,
                .AutoSizeMode = DataGridViewAutoSizeColumnMode.None})

            dgvAyudas.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "provision_details", .DataPropertyName = "provision_details",
                .HeaderText = "Assistance Provision", .Width = 170,
                .AutoSizeMode = DataGridViewAutoSizeColumnMode.None})

            dgvAyudas.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "max_slots", .DataPropertyName = "max_slots",
                .HeaderText = "Target Slots", .Width = 95,
                .AutoSizeMode = DataGridViewAutoSizeColumnMode.None})

            ' Edit button column (last column — fills remaining space)
            Dim editCol As New DataGridViewButtonColumn()
            editCol.Name = "btnEditRow"
            editCol.HeaderText = "Action"
            editCol.Text = "Edit"
            editCol.UseColumnTextForButtonValue = True
            editCol.Width = 75
            editCol.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            editCol.DefaultCellStyle.BackColor = Color.FromArgb(60, 137, 66)
            editCol.DefaultCellStyle.ForeColor = Color.White
            editCol.DefaultCellStyle.Font = New Font("Arial", 9, FontStyle.Bold)
            editCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvAyudas.Columns.Add(editCol)

            _editColIndex = dgvAyudas.Columns("btnEditRow").Index

            AddHandler dgvAyudas.CellContentClick, AddressOf dgvAyudas_CellContentClick

        Catch ex As Exception
            MsgBox("Error configuring DataGridView: " & ex.Message, MsgBoxStyle.Critical, "Configuration Error")
            Debug.WriteLine("ConfigureAyudasDGV Error: " & ex.Message)
        End Try
    End Sub

    ' ── DGV Data ──────────────────────────────────────────────────────────────────

    Private Sub LoadAllAyudas()
        Try
            dgvAyudas.DataSource = ayudaLogic.GetAllAyudas()
        Catch ex As Exception
            MsgBox("Error loading ayudas: " & ex.Message, MsgBoxStyle.Critical, "Error")
            Debug.WriteLine("LoadAllAyudas Error: " & ex.Message)
        End Try
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        Try
            If String.IsNullOrWhiteSpace(txtSearch.Text) Then
                LoadAllAyudas()
            Else
                dgvAyudas.DataSource = ayudaLogic.SearchAyudas(txtSearch.Text.Trim())
            End If
        Catch ex As Exception
            MsgBox("Error searching ayudas: " & ex.Message, MsgBoxStyle.Critical, "Error")
            Debug.WriteLine("txtSearch_TextChanged Error: " & ex.Message)
        End Try
    End Sub

    ' ── DGV Edit Button ───────────────────────────────────────────────────────────

    ''' <summary>
    ''' Handles the "Edit" button click inside a DGV row.
    '''
    ''' Lock rules:
    '''   - Fully Distributed (100% slots claimed) → completely locked, cannot be edited.
    '''   - Ongoing / Active disbursements:
    '''       - Non-Captain users → blocked completely.
    '''       - Barangay Captain → allowed to update dates and details, but Target Slots,
    '''         Category, and Beneficiary Enlistment are locked to maintain claim integrity.
    '''   - Upcoming (not started, 0 claims) → editable, but Target Slots is locked to prevent tampering.
    ''' </summary>
    Private Sub dgvAyudas_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)
        Try
            If e.RowIndex < 0 OrElse e.ColumnIndex <> _editColIndex Then Return

            Dim selectedRow As DataGridViewRow = dgvAyudas.Rows(e.RowIndex)
            Dim aidId As Integer = Convert.ToInt32(selectedRow.Cells("AidId").Value)

            ' ── Distribution Status Checks ──────────────────────────────────
            Dim distInfo As AyudaAddLogic.AyudaDistributionInfo = ayudaLogic.GetAyudaDistributionInfo(aidId)

            ' 1. Check if already fully distributed (all slots claimed)
            If distInfo IsNot Nothing AndAlso distInfo.IsFullyDistributed Then
                MsgBox("This ayuda program has already been fully distributed (" & distInfo.ClaimedCount & " of " & distInfo.MaxSlots & " slots claimed)." & vbCrLf &
                       "Completed programs cannot be edited.",
                       MsgBoxStyle.Information, "Distribution Completed")
                Return
            End If

            ' 2. Only the Barangay Captain can edit saved Ayuda programs and their beneficiaries
            Dim isReallyActive As Boolean = (distInfo IsNot Nothing AndAlso distInfo.IsReallyActive)

            If Not LogInForm.IsBarangayCaptain Then
                MsgBox("Only the Barangay Captain can edit an existing Ayuda program and its beneficiaries.",
                       MsgBoxStyle.Exclamation, "Captain Authorization Required")
                Return
            End If

            ' ── Load data into form fields ────────────────────────────────────
            currentEditingAidId = aidId

            ' Detach category event while setting to avoid clearing selections
            RemoveHandler cbcategories.SelectedIndexChanged, AddressOf cbcategories_SelectedIndexChanged
            If selectedRow.Cells("CategoryId").Value IsNot Nothing AndAlso
               Not IsDBNull(selectedRow.Cells("CategoryId").Value) Then
                cbcategories.SelectedValue = Convert.ToInt32(selectedRow.Cells("CategoryId").Value)
            Else
                cbcategories.SelectedValue = 0
            End If
            AddHandler cbcategories.SelectedIndexChanged, AddressOf cbcategories_SelectedIndexChanged

            Dim categoryId As Integer = Math.Max(0, GetSelectedCategoryId())
            masterResidentList = ayudaLogic.GetResidentsByCategoryForEnlistment(categoryId)

            ' Load the enrolled beneficiaries from the database
            Dim enrolledList As List(Of Integer) = ayudaLogic.GetEnlistedResidentIds(aidId)
            checkedResidentIds.Clear()
            For Each resId As Integer In enrolledList
                checkedResidentIds.Add(resId)
            Next

            Dim assistanceType As String = If(selectedRow.Cells("assistance_type").Value?.ToString(), "")
            Dim isFoodProgram As Boolean = IsFoodTypeName(assistanceType)
            _isOngoingFoodCaptainEdit = (LogInForm.IsBarangayCaptain AndAlso isFoodProgram)
            _isBeneficiaryGridLocked = (Not LogInForm.IsBarangayCaptain)
            _lockedClaimedResidentIds = ayudaLogic.GetClaimedResidentIds(aidId)
            RefreshBeneficiariesGrid()

            txtResidentType.Text = selectedRow.Cells("source_agency").Value?.ToString()
            txtQuantity.Text = selectedRow.Cells("program_title").Value?.ToString()
            txtAssistanceProvision.Text = selectedRow.Cells("provision_details").Value?.ToString()
            txtTargetSlots.Text = selectedRow.Cells("max_slots").Value?.ToString()

            ' Target Slots is NEVER editable when editing an existing program
            txtTargetSlots.ReadOnly = True
            txtTargetSlots.BackColor = Color.FromArgb(235, 235, 235)

            cbcategories.Enabled = LogInForm.IsBarangayCaptain
            btnSelectAll.Enabled = Not _isBeneficiaryGridLocked

            ' Safely parse and set DTP dates
            Dim rawStart As Object = selectedRow.Cells("start_date").Value
            Dim rawEnd As Object = selectedRow.Cells("end_date").Value

            If rawStart IsNot Nothing AndAlso Not IsDBNull(rawStart) Then
                Dim startDate As Date = CDate(rawStart)
                ' Allow historical start date by adjusting MinDate downwards
                If startDate < AyudaStartDTP.MinDate Then
                    AyudaStartDTP.MinDate = startDate
                End If
                AyudaStartDTP.Value = startDate

                ' If program is actively ongoing or already started, lock the start date to its historical launch day
                If isReallyActive OrElse startDate <= DateTime.Today Then
                    AyudaStartDTP.Enabled = False
                Else
                    AyudaStartDTP.Enabled = True
                End If
            End If

            If rawEnd IsNot Nothing AndAlso Not IsDBNull(rawEnd) Then
                Dim endDate As Date = CDate(rawEnd)
                ' Allow historical end date by adjusting MinDate downwards
                If endDate < AyudaEndDTP.MinDate Then
                    AyudaEndDTP.MinDate = endDate
                End If
                AyudaEndDTP.Value = endDate
                AyudaEndDTP.Enabled = True
            End If

            ' Assistance type
            If cbAssistanceType.Items.Contains(assistanceType) Then
                cbAssistanceType.SelectedItem = assistanceType
                txtOthers.Clear()
                txtOthers.Enabled = False
            Else
                cbAssistanceType.SelectedItem = "Others"
                txtOthers.Text = assistanceType
                txtOthers.Enabled = True
            End If

            ' Active status
            Dim isActive As Boolean = Convert.ToBoolean(selectedRow.Cells("is_active").Value)
            rbIsActiveYes.Checked = isActive
            rbIsActiveNo.Checked = Not isActive

            ' Change Save button label to indicate we are editing an existing record and enable it
            btnSave.Text = "Update"
            btnSave.Enabled = True

        Catch ex As Exception
            MsgBox("Error loading ayuda data: " & ex.Message, MsgBoxStyle.Critical, "Error")
            Debug.WriteLine("dgvAyudas_CellContentClick Error: " & ex.Message)
        End Try
    End Sub

    ' ── Save / Update ─────────────────────────────────────────────────────────────

    ''' <summary>
    ''' Saves a new ayuda program OR updates an existing one (if currentEditingAidId is set).
    ''' max_slots = count of residents currently checked in CLBTargetPeople.
    ''' </summary>
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            Dim assistanceType As String = GetAssistanceType()
            If String.IsNullOrWhiteSpace(assistanceType) Then
                MsgBox("Please select or enter an Assistance Type.", MsgBoxStyle.Exclamation, "Validation Error")
                cbAssistanceType.Focus()
                Return
            End If

            Dim categoryId As Integer = GetSelectedCategoryId()
            If categoryId < 0 Then categoryId = 0

            Dim maxSlots As Integer = checkedResidentIds.Count
            If maxSlots <= 0 Then
                MsgBox("Please select at least one resident from the list as beneficiary." & vbCrLf &
                       "You can type a number in Target Slots to auto-select residents.",
                       MsgBoxStyle.Exclamation, "Validation Error")
                Return
            End If

            Dim selectedResidentIds As List(Of Integer) = checkedResidentIds.ToList()
            Dim savedTitle As String = txtQuantity.Text.Trim()
            Dim savedGiver As String = txtResidentType.Text.Trim()
            Dim savedProvision As String = txtAssistanceProvision.Text.Trim()
            Dim savedStart As Date = AyudaStartDTP.Value
            Dim savedEnd As Date = AyudaEndDTP.Value

            Dim ayudaData As New AyudaAddLogic.AyudaData With {
                .AidId = currentEditingAidId,
                .CategoryId = categoryId,
                .source_agency = savedGiver,
                .program_title = savedTitle,
                .assistance_type = assistanceType,
                .provision_details = savedProvision,
                .max_slots = maxSlots,
                .start_date = savedStart,
                .end_date = savedEnd,
                .is_active = rbIsActiveYes.Checked
            }

            If currentEditingAidId > 0 Then
                ' ── UPDATE existing ───────────────────────────────────────────
                Dim shouldUpdateBeneficiaries As Boolean = Not _isBeneficiaryGridLocked
                Dim result As AyudaAddLogic.AyudaResult = ayudaLogic.UpdateAyuda(ayudaData, selectedResidentIds, updateBeneficiaries:=shouldUpdateBeneficiaries)
                If result.IsSuccess Then
                    If MsgBox(result.Message & vbCrLf & vbCrLf &
                              "Would you like to Print or Export the Beneficiary List now?",
                              MsgBoxStyle.Question Or MsgBoxStyle.YesNo, "Success") = MsgBoxResult.Yes Then
                        Dim exportDt = ayudaLogic.GetSelectedBeneficiariesForExport(selectedResidentIds, result.AidId)
                        AyudaBeneficiaryExportHelper.ShowExportDialog(Me, savedTitle, savedGiver, assistanceType, savedProvision, savedStart, savedEnd, exportDt)
                    End If
                    ClearAllFields()
                    LoadAllAyudas()
                Else
                    MsgBox(result.Message, MsgBoxStyle.Exclamation, "Error")
                End If
            Else
                ' ── ADD new ───────────────────────────────────────────────────
                Dim result As AyudaAddLogic.AyudaResult = ayudaLogic.AddAyuda(ayudaData, selectedResidentIds)
                If result.IsSuccess Then
                    If MsgBox(result.Message & vbCrLf &
                              "Ayuda ID: " & result.AidId & vbCrLf &
                              "Enrolled Beneficiaries: " & maxSlots & vbCrLf & vbCrLf &
                              "Would you like to Print or Export the Beneficiary List now?",
                              MsgBoxStyle.Question Or MsgBoxStyle.YesNo, "Success") = MsgBoxResult.Yes Then
                        Dim exportDt = ayudaLogic.GetSelectedBeneficiariesForExport(selectedResidentIds, result.AidId)
                        AyudaBeneficiaryExportHelper.ShowExportDialog(Me, savedTitle, savedGiver, assistanceType, savedProvision, savedStart, savedEnd, exportDt)
                    End If
                    ClearAllFields()
                    LoadAllAyudas()
                Else
                    MsgBox(result.Message, MsgBoxStyle.Exclamation, "Error")
                End If
            End If

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Error")
            Debug.WriteLine("btnSave_Click Error: " & ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' Standalone btnEdit is hidden; this handler is kept as a safety no-op
    ''' in case the Designer still wires it up.
    ''' </summary>
    Private Sub btnClearForm_Click(sender As Object, e As EventArgs) Handles btnClearForm.Click
        ClearAllFields()
    End Sub

    Private Sub btnPrintExport_Click(sender As Object, e As EventArgs) Handles btnPrintExport.Click
        Try
            Dim idList As List(Of Integer) = checkedResidentIds.ToList()
            Dim dt As DataTable = ayudaLogic.GetSelectedBeneficiariesForExport(idList, currentEditingAidId)
            If dt Is Nothing OrElse dt.Rows.Count = 0 Then
                MsgBox("Please select at least one resident (or click Edit on a saved Ayuda program) before printing or exporting the Beneficiary List.",
                       MsgBoxStyle.Information, "No Beneficiaries Selected")
                Return
            End If

            AyudaBeneficiaryExportHelper.ShowExportDialog(
                Me,
                txtQuantity.Text.Trim(),
                txtResidentType.Text.Trim(),
                GetAssistanceType(),
                txtAssistanceProvision.Text.Trim(),
                AyudaStartDTP.Value,
                AyudaEndDTP.Value,
                dt)
        Catch ex As Exception
            MsgBox("Error opening Print / Export dialog: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        ' Intentionally empty — editing is done via the DGV row Edit button.
    End Sub

    ' ── Helpers ───────────────────────────────────────────────────────────────────

    Private Function GetAssistanceType() As String
        Try
            If cbAssistanceType.SelectedItem Is Nothing Then Return ""
            Dim selectedValue As String = cbAssistanceType.SelectedItem.ToString()
            If selectedValue.Equals("Others", StringComparison.OrdinalIgnoreCase) Then
                Return txtOthers.Text.Trim()
            End If
            Return selectedValue
        Catch ex As Exception
            Debug.WriteLine("GetAssistanceType Error: " & ex.Message)
            Return ""
        End Try
    End Function

    Private Function GetSelectedCategoryId() As Integer
        Try
            If cbcategories.SelectedValue Is Nothing Then Return -1
            If TypeOf cbcategories.SelectedValue Is DataRowView Then
                Dim rowView As DataRowView = DirectCast(cbcategories.SelectedValue, DataRowView)
                Return Convert.ToInt32(rowView("CategoryId"))
            End If
            Dim categoryId As Integer
            If Integer.TryParse(cbcategories.SelectedValue.ToString(), categoryId) Then
                Return categoryId
            End If
            Return -1
        Catch ex As Exception
            Debug.WriteLine("GetSelectedCategoryId Error: " & ex.Message)
            Return -1
        End Try
    End Function

    ''' <summary>
    ''' Clears all form fields and resets resident enlistment state.
    ''' Resets DTP to today with 2-year caps.
    ''' </summary>
    Private Sub ClearAllFields()
        Try
            txtResidentType.Clear()
            txtQuantity.Clear()
            _isInitializingCategories = True
            If cbcategories.DataSource IsNot Nothing Then
                cbcategories.SelectedValue = 0
            Else
                cbcategories.SelectedIndex = -1
            End If
            _isInitializingCategories = False
            cbAssistanceType.SelectedIndex = -1
            txtOthers.Clear()
            txtOthers.Enabled = False
            txtAssistanceProvision.Clear()
            txtTargetSlots.Clear()
            txtTargetSlots.ReadOnly = False
            txtTargetSlots.BackColor = Color.FromArgb(237, 237, 237)
            txtsearchresi.Clear()

            cbcategories.Enabled = True
            btnSelectAll.Enabled = True
            btnSelectAll.Text = "Select All"
            _isBeneficiaryGridLocked = False
            _isOngoingFoodCaptainEdit = False
            _lockedClaimedResidentIds.Clear()

            ' Reset DTP to today with 2-year cap
            Dim today As Date = Now.Date
            AyudaStartDTP.MinDate = today
            AyudaStartDTP.MaxDate = today.AddYears(2)
            AyudaStartDTP.Value = today
            AyudaStartDTP.Enabled = True

            AyudaEndDTP.MinDate = today
            AyudaEndDTP.MaxDate = today.AddYears(2)
            AyudaEndDTP.Value = today.AddMonths(1)
            AyudaEndDTP.Enabled = True

            rbIsActiveYes.Checked = True
            rbIsActiveNo.Checked = False
            currentEditingAidId = -1
            btnSave.Text = "Save"
            btnSave.Enabled = True

            ' Reset resident enlistment and reload All active residents
            checkedResidentIds.Clear()
            masterResidentList = ayudaLogic.GetResidentsByCategoryForEnlistment(0)
            RefreshBeneficiariesGrid()

        Catch ex As Exception
            Debug.WriteLine("ClearAllFields Error: " & ex.Message)
        End Try
    End Sub

    ' ── Visual Helpers ────────────────────────────────────────────────────────────

    Private Sub ApplyGradient(pnl As Control, ByVal startColorHex As String, ByVal endColorHex As String)
        Try
            Dim startColor = ColorTranslator.FromHtml(startColorHex)
            Dim endColor = ColorTranslator.FromHtml(endColorHex)
            AddHandler pnl.Paint,
                Sub(sender, e)
                    Using brush As New LinearGradientBrush(
                        New Point(0, 0), New Point(pnl.Width, 0), startColor, endColor)
                        e.Graphics.FillRectangle(brush, pnl.ClientRectangle)
                    End Using
                End Sub
        Catch ex As Exception
            Debug.WriteLine("ApplyGradient Error: " & ex.Message)
        End Try
    End Sub

    Private Sub RoundButtonCorners(ByRef btn As Button, ByVal radius As Integer)
        Try
            If btn Is Nothing Then Return
            Dim btnLocal As Button = btn
            ApplyButtonRoundedRegion(btnLocal, radius)
            AddHandler btnLocal.Resize,
                Sub(s, args)
                    ApplyButtonRoundedRegion(btnLocal, radius)
                End Sub
        Catch ex As Exception
            Debug.WriteLine("RoundButtonCorners Error: " & ex.Message)
        End Try
    End Sub

    Private Sub ApplyButtonRoundedRegion(btn As Button, radius As Integer)
        Try
            If btn Is Nothing Then Return
            If btn.Width <= 0 OrElse btn.Height <= 0 Then Return
            Dim p As New GraphicsPath()
            p.AddArc(0, 0, radius, radius, 180, 90)
            p.AddArc(btn.Width - radius, 0, radius, radius, 270, 90)
            p.AddArc(btn.Width - radius, btn.Height - radius, radius, radius, 0, 90)
            p.AddArc(0, btn.Height - radius, radius, radius, 90, 90)
            p.CloseFigure()
            btn.Region = New Region(p)
        Catch ex As Exception
            Debug.WriteLine("ApplyButtonRoundedRegion Error: " & ex.Message)
        End Try
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        Try
            If responsiveManager IsNot Nothing Then responsiveManager.Cleanup()
            MyBase.OnFormClosing(e)
        Catch ex As Exception
            Debug.WriteLine("OnFormClosing Error: " & ex.Message)
        End Try
    End Sub

End Class
