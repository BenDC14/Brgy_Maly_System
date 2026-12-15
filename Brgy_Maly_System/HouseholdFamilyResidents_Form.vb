' ================================================================================
' FILE: HouseholdFamilyResidents_Form.vb
' LAYER: Main Form UI Events Layer
'
' MODE ROUTING
' ──────────────────────────────────────────────────────────────────────────────
'  Caller sets mode via:
'    residentsForm.SetMode(FormMode.ADD_MODE,  -1,          householdId, familyId)
'    residentsForm.SetMode(FormMode.EDIT_MODE, residentId,  householdId, familyId)
'
'  On Form_Load:
'    ADD_MODE  → clear fields, pre-fill HouseholdNumber (read-only display)
'    EDIT_MODE → load existing minimal profile from DB into fields
'
'  btnSave_Click branches on currentMode:
'    ADD_MODE  → INSERT new resident, link to family via familymembers table
'    EDIT_MODE → UPDATE existing resident's minimal fields
' ================================================================================
Imports System.Drawing.Drawing2D
Public Class HouseholdFamilyResidents_Form

    ' ============================================================================
    ' MODE ENUM — replaces the old ambiguous Integer flag
    ' ============================================================================
    Public Enum FormMode
        ADD_MODE
        EDIT_MODE
    End Enum

    ' ── Infrastructure ───────────────────────────────────────────────────────────
    Private responsiveManager As HouseholdFamilyResidentsResponsiveManager
    Private ReadOnly residentLogic As New HouseholdFamilyResidentsLogic()

    ' ── Form-level state ─────────────────────────────────────────────────────────
    Private currentMode As FormMode = FormMode.ADD_MODE
    Private currentResidentId As Integer = -1   ' > 0 only in EDIT_MODE
    Private currentHouseholdId As Integer = -1  ' always injected by caller
    Private currentFamilyId As Integer = -1    ' used when linking after INSERT
    Private _allHouseholdsDt As DataTable
    Private _isSyncingDeceased As Boolean = False
    Private Const OTHERS_HOUSEHOLD_ID As Integer = -999
    Private Const OTHERS_HOUSEHOLD_LABEL As String = "Others (Add New Household)"

    ' Runtime-managed Residency Duration controls
    Friend lblResidencyStart As Label
    Friend dtpResidencyStart As DateTimePicker
    Friend lblResidencyDuration As Label

    ' ============================================================================
    ' PUBLIC ENTRY POINT — called by HouseholdEditFamily_Form BEFORE Load
    ' ============================================================================
    ''' <summary>
    ''' Sets the operating mode and all context identifiers for this form.
    ''' Must be called before the form is shown so Form_Load picks up the values.
    ''' </summary>
    Public Sub SetMode(mode As FormMode,
                       residentId As Integer,
                       householdId As Integer,
                       familyId As Integer)
        currentMode = mode
        currentResidentId = residentId
        currentHouseholdId = householdId
        currentFamilyId = familyId
    End Sub

    ' ── LEGACY shim — keeps any older callers that still use SetFormMode working ─
    ''' <summary>Backward-compatible shim. Prefer SetMode().</summary>
    Public Sub SetFormMode(residentIDParam As Integer,
                           residentDataParam As Object)
        If residentIDParam > 0 Then
            currentMode = FormMode.EDIT_MODE
            currentResidentId = residentIDParam
        Else
            currentMode = FormMode.ADD_MODE
            currentResidentId = -1
        End If
    End Sub

    ' ============================================================================
    ' FORM LOAD
    ' ============================================================================
    Private Sub HouseholdFamilyResidents_Form_Load(sender As Object, e As EventArgs) _
            Handles MyBase.Load
        Try
            ApplyGradient(FillPanel, "#EDFFE9", "#FFFFFF")
            RoundButtonCorners(btnSave, 20)
            RoundButtonCorners(btnBack, 20)
            RoundButtonCorners(btnSearchHousehold, 12)

            EnsureResidencyControls()

            responsiveManager = New HouseholdFamilyResidentsResponsiveManager(Me)
            responsiveManager.Initialize()

            ' Populate the categories CheckedListBox and Households ComboBox
            LoadCategoriesIntoCheckedListBox()
            LoadHouseholdComboBox()
            If cbStatus.Items.Count > 0 AndAlso cbStatus.SelectedIndex < 0 Then
                cbStatus.SelectedIndex = 0
            End If

            Select Case currentMode

                Case FormMode.ADD_MODE
                    ConfigureForAddMode()
                    btnSave.Visible = LogInForm.CanAdd("HouseholdViewFamily_Form")

                Case FormMode.EDIT_MODE
                    ConfigureForEditMode()
                    btnSave.Visible = LogInForm.CanEdit("HouseholdViewFamily_Form")

            End Select

        Catch ex As Exception
            MsgBox("Error loading form: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    ' ============================================================================
    ' MODE CONFIGURATION
    ' ============================================================================

    ''' <summary>
    ''' ADD_MODE: clear all inputs; pre-fill household number (read-only) if
    ''' we have a householdId. Update form title to reflect the mode.
    ''' </summary>
    Private Sub LoadHouseholdComboBox(Optional filterText As String = "", Optional selectHouseholdId As Integer = -1)
        _allHouseholdsDt = residentLogic.GetAllHouseholds()
        BindFilteredHouseholds(filterText, selectHouseholdId)
    End Sub

    Private Sub BindFilteredHouseholds(filterText As String, Optional selectHouseholdId As Integer = -1)
        If _allHouseholdsDt Is Nothing Then Return
        Dim dt As DataTable = _allHouseholdsDt.Clone()
        Dim term As String = If(filterText, "").Trim().ToLowerInvariant()
        For Each row As DataRow In _allHouseholdsDt.Rows
            Dim addr As String = If(IsDBNull(row("FullAddress")), "", row("FullAddress").ToString())
            If term = "" OrElse addr.ToLowerInvariant().Contains(term) Then
                dt.ImportRow(row)
            End If
        Next
        Dim othersRow As DataRow = dt.NewRow()
        othersRow("HouseholdID") = OTHERS_HOUSEHOLD_ID
        othersRow("FullAddress") = OTHERS_HOUSEHOLD_LABEL
        dt.Rows.Add(othersRow)

        cbHouseholdNum.DataSource = dt
        cbHouseholdNum.DisplayMember = "FullAddress"
        cbHouseholdNum.ValueMember = "HouseholdID"

        If selectHouseholdId > 0 Then
            cbHouseholdNum.SelectedValue = selectHouseholdId
        ElseIf term <> "" AndAlso dt.Rows.Count > 1 Then
            cbHouseholdNum.SelectedIndex = 0
        Else
            cbHouseholdNum.SelectedIndex = -1
        End If
        UpdateNewHouseholdInputState()
    End Sub

    Private Sub UpdateNewHouseholdInputState()
        Dim isOthers As Boolean = (cbHouseholdNum.SelectedValue IsNot Nothing AndAlso IsNumeric(cbHouseholdNum.SelectedValue) AndAlso CInt(cbHouseholdNum.SelectedValue) = OTHERS_HOUSEHOLD_ID)
        txtNewHousehold.Enabled = isOthers
        txtNewHousehold.BackColor = If(isOthers, Color.FromArgb(237, 237, 237), Color.FromArgb(220, 220, 220))
        If Not isOthers Then txtNewHousehold.Clear()
    End Sub

    Private Sub cbHouseholdNum_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbHouseholdNum.SelectedIndexChanged
        UpdateNewHouseholdInputState()
        If txtNewHousehold.Enabled Then txtNewHousehold.Focus()
    End Sub

    Private Sub btnSearchHousehold_Click(sender As Object, e As EventArgs) Handles btnSearchHousehold.Click
        BindFilteredHouseholds(txtSearchHousehold.Text)
    End Sub

    Private Sub txtSearchHousehold_TextChanged(sender As Object, e As EventArgs) Handles txtSearchHousehold.TextChanged
        BindFilteredHouseholds(txtSearchHousehold.Text)
    End Sub

    Private Sub txtSearchHousehold_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearchHousehold.KeyDown
        If e.KeyCode = Keys.Enter Then
            BindFilteredHouseholds(txtSearchHousehold.Text)
            e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub cbStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbStatus.SelectedIndexChanged
        ApplyDeceasedCategoryLock()
    End Sub

    Private Sub CategoriesCLB_ItemCheck(sender As Object, e As ItemCheckEventArgs) Handles CategoriesCLB.ItemCheck
        If _isSyncingDeceased Then Return
        Dim cat As CategoryComboItem = TryCast(CategoriesCLB.Items(e.Index), CategoryComboItem)
        If cat IsNot Nothing AndAlso cat.ToString().Trim().Equals("Deceased", StringComparison.OrdinalIgnoreCase) AndAlso e.NewValue = CheckState.Checked Then
            BeginInvoke(New MethodInvoker(Sub()
                                              cbStatus.SelectedItem = "Deceased"
                                              ApplyDeceasedCategoryLock()
                                          End Sub))
        End If
    End Sub

    Private Sub ApplyDeceasedCategoryLock()
        If _isSyncingDeceased Then Return
        _isSyncingDeceased = True
        Try
            Dim isDeceased As Boolean = String.Equals(cbStatus.SelectedItem?.ToString(), "Deceased", StringComparison.OrdinalIgnoreCase)
            If isDeceased Then
                For i As Integer = 0 To CategoriesCLB.Items.Count - 1
                    CategoriesCLB.SetItemChecked(i, False)
                Next
                CategoriesCLB.Enabled = False
            Else
                CategoriesCLB.Enabled = True
            End If
        Finally
            _isSyncingDeceased = False
        End Try
    End Sub

    Private Sub EnsureResidencyControls()
        If dtpResidencyStart IsNot Nothing Then Return

        lblResidencyStart = New Label() With {
            .Name = "lblResidencyStart",
            .Text = "Living in Brgy. Maly Since",
            .AutoSize = True,
            .BackColor = Color.Transparent,
            .Font = New Font("Arial", 12.0F, FontStyle.Bold)
        }

        dtpResidencyStart = New DateTimePicker() With {
            .Name = "dtpResidencyStart",
            .Format = DateTimePickerFormat.Custom,
            .CustomFormat = "MMM dd, yyyy",
            .ShowCheckBox = True,
            .Checked = False,
            .MaxDate = DateTime.Today,
            .Value = DateTime.Today,
            .Font = New Font("Arial", 12.0F, FontStyle.Regular)
        }
        AddHandler dtpResidencyStart.ValueChanged, AddressOf dtpResidencyStart_ValueChanged

        lblResidencyDuration = New Label() With {
            .Name = "lblResidencyDuration",
            .Text = "Length of Residency: Not set",
            .AutoSize = False,
            .TextAlign = ContentAlignment.MiddleLeft,
            .BackColor = Color.Transparent,
            .ForeColor = Color.FromArgb(40, 110, 45),
            .Font = New Font("Arial", 11.5F, FontStyle.Bold)
        }

        FillPanel.Controls.Add(lblResidencyStart)
        FillPanel.Controls.Add(dtpResidencyStart)
        FillPanel.Controls.Add(lblResidencyDuration)
    End Sub

    Private Sub dtpResidencyStart_ValueChanged(sender As Object, e As EventArgs)
        UpdateResidencyDurationPreview()
    End Sub

    Private Sub UpdateResidencyDurationPreview()
        If lblResidencyDuration Is Nothing OrElse dtpResidencyStart Is Nothing Then Return
        If dtpResidencyStart.Checked Then
            lblResidencyDuration.Text = "Length of Residency: " & StreetNameLogic.FormatResidencyDuration(dtpResidencyStart.Value.Date)
            lblResidencyDuration.ForeColor = Color.FromArgb(40, 110, 45)
        Else
            lblResidencyDuration.Text = "Length of Residency: Not set"
            lblResidencyDuration.ForeColor = Color.DimGray
        End If
    End Sub

    Private Sub ConfigureForAddMode()
        FamilyResidentlbl.Text = "Add Resident Information"

        ' Clear all fields
        txtLastName.Clear()
        txtFirstName.Clear()
        txtMiddleName.Clear()
        txtSuffix.Clear()
        DTPDateofBirth.Value = DateTime.Today
        If dtpResidencyStart IsNot Nothing Then
            dtpResidencyStart.Value = DateTime.Today
            dtpResidencyStart.Checked = False
            UpdateResidencyDurationPreview()
        End If
        cbSex.SelectedIndex = -1
        cbCivilStatus.SelectedIndex = -1
        cbStatus.SelectedIndex = 0
        txtContactNum.Clear()
        txtEmailAddress.Clear()
        txtAdditionalInfo.Clear()
        txtSearchHousehold.Clear()

        If currentHouseholdId > 0 Then
            BindFilteredHouseholds("", currentHouseholdId)
        Else
            BindFilteredHouseholds("", -1)
        End If

        ' Uncheck all categories
        For i As Integer = 0 To CategoriesCLB.Items.Count - 1
            CategoriesCLB.SetItemChecked(i, False)
        Next
        ApplyDeceasedCategoryLock()
    End Sub

    Private Sub ConfigureForEditMode()
        FamilyResidentlbl.Text = "Edit Information"

        If currentResidentId <= 0 Then
            MsgBox("Invalid resident ID for edit mode.", MsgBoxStyle.Exclamation, "Error")
            Return
        End If

        Try
            Dim data As HouseholdFamilyResidentsLogic.MinimalResidentData =
                residentLogic.GetMinimalResidentById(currentResidentId)

            If data Is Nothing OrElse data.ResidentId <= 0 Then
                MsgBox("Resident record not found.", MsgBoxStyle.Exclamation, "Not Found")
                Return
            End If

            ' Populate fields
            txtLastName.Text = data.LastName
            txtFirstName.Text = data.FirstName
            txtMiddleName.Text = data.MiddleName
            txtSuffix.Text = data.Suffix

            DTPDateofBirth.Value = If(data.DateOfBirth = Date.MinValue,
                                     DateTime.Today, data.DateOfBirth)

            If dtpResidencyStart IsNot Nothing Then
                If data.ResidencyStartDate.HasValue Then
                    Dim safeDate As Date = data.ResidencyStartDate.Value.Date
                    If safeDate > dtpResidencyStart.MaxDate Then safeDate = dtpResidencyStart.MaxDate
                    If safeDate < dtpResidencyStart.MinDate Then safeDate = dtpResidencyStart.MinDate
                    dtpResidencyStart.Value = safeDate
                    dtpResidencyStart.Checked = True
                Else
                    dtpResidencyStart.Value = DateTime.Today
                    dtpResidencyStart.Checked = False
                End If
                UpdateResidencyDurationPreview()
            End If

            ' Sex combobox
            Dim sexIdx As Integer = cbSex.FindStringExact(data.Sex)
            cbSex.SelectedIndex = If(sexIdx >= 0, sexIdx, -1)

            ' Civil Status combobox
            Dim csIdx As Integer = cbCivilStatus.FindStringExact(data.CivilStatus)
            cbCivilStatus.SelectedIndex = If(csIdx >= 0, csIdx, -1)

            Dim stIdx As Integer = cbStatus.FindStringExact(ResidentAddingLogic.NormalizeStatus(data.ResidentStatus))
            cbStatus.SelectedIndex = If(stIdx >= 0, stIdx, 0)

            txtContactNum.Text = data.ContactNumber
            txtEmailAddress.Text = data.EmailAddress
            txtAdditionalInfo.Text = data.AdditionalInfo
            txtSearchHousehold.Clear()

            If data.HouseholdId > 0 Then
                currentHouseholdId = data.HouseholdId
                BindFilteredHouseholds("", data.HouseholdId)
            Else
                BindFilteredHouseholds("", -1)
            End If

            ' Restore checked categories
            For i As Integer = 0 To CategoriesCLB.Items.Count - 1
                Dim item As CategoryComboItem =
                    TryCast(CategoriesCLB.Items(i), CategoryComboItem)
                If item IsNot Nothing Then
                    CategoriesCLB.SetItemChecked(i,
                        data.SelectedCategoryIds.Contains(item.CategoryId))
                End If
            Next
            ApplyDeceasedCategoryLock()

        Catch ex As Exception
            MsgBox("Error loading resident data: " & ex.Message,
                   MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    ' ============================================================================
    ' CATEGORIES CHECKEDLISTBOX
    ' ============================================================================
    Private Sub LoadCategoriesIntoCheckedListBox()
        Try
            CategoriesCLB.Items.Clear()
            Dim dt As DataTable = residentLogic.GetCategories()
            For Each row As DataRow In dt.Rows
                CategoriesCLB.Items.Add(New CategoryComboItem(
                    CInt(row("CategoryId")), row("Category").ToString()))
            Next
        Catch ex As Exception
            Debug.WriteLine("LoadCategoriesIntoCheckedListBox Error: " & ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' Collects checked CategoryIds from CategoriesCLB.
    ''' </summary>
    Private Function GetCheckedCategoryIds() As List(Of Integer)
        Dim ids As New List(Of Integer)()
        For Each item As Object In CategoriesCLB.CheckedItems
            Dim cat As CategoryComboItem = TryCast(item, CategoryComboItem)
            If cat IsNot Nothing Then ids.Add(cat.CategoryId)
        Next
        Return ids
    End Function

    ' ============================================================================
    ' BUTTON: Save
    ' Routes to INSERT (ADD_MODE) or UPDATE (EDIT_MODE) in the Logic layer.
    ' ============================================================================
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            If currentMode = FormMode.ADD_MODE AndAlso Not LogInForm.CanAdd("HouseholdViewFamily_Form") Then
                MsgBox("You do not have permission to add residents to a family.", MsgBoxStyle.Exclamation, "Access Denied")
                Return
            End If
            If currentMode = FormMode.EDIT_MODE AndAlso Not LogInForm.CanEdit("HouseholdViewFamily_Form") Then
                MsgBox("You do not have permission to edit family residents.", MsgBoxStyle.Exclamation, "Access Denied")
                Return
            End If

            ' ── Shared validation ────────────────────────────────────────────────
            If String.IsNullOrWhiteSpace(txtLastName.Text) Then
                MsgBox("Last Name is required.", MsgBoxStyle.Exclamation, "Validation")
                txtLastName.Focus() : Return
            End If
            If String.IsNullOrWhiteSpace(txtFirstName.Text) Then
                MsgBox("First Name is required.", MsgBoxStyle.Exclamation, "Validation")
                txtFirstName.Focus() : Return
            End If
            If cbSex.SelectedIndex < 0 Then
                MsgBox("Sex is required.", MsgBoxStyle.Exclamation, "Validation")
                cbSex.Focus() : Return
            End If
            Dim selectedHhId As Integer = If(cbHouseholdNum.SelectedValue IsNot Nothing AndAlso IsNumeric(cbHouseholdNum.SelectedValue), CInt(cbHouseholdNum.SelectedValue), -1)
            If selectedHhId <= 0 AndAlso selectedHhId <> OTHERS_HOUSEHOLD_ID Then
                MsgBox("Please select a Household.", MsgBoxStyle.Exclamation, "Validation")
                cbHouseholdNum.Focus() : Return
            End If
            If selectedHhId = OTHERS_HOUSEHOLD_ID AndAlso String.IsNullOrWhiteSpace(txtNewHousehold.Text) Then
                MsgBox("Please enter the new Household address.", MsgBoxStyle.Exclamation, "Validation")
                txtNewHousehold.Focus() : Return
            End If

            Dim selectedStatus As String = ResidentAddingLogic.NormalizeStatus(cbStatus.SelectedItem?.ToString())
            Dim catIds As List(Of Integer) = If(selectedStatus.Equals("Deceased", StringComparison.OrdinalIgnoreCase), New List(Of Integer)(), GetCheckedCategoryIds())

            ' ── Build the minimal data object ────────────────────────────────────
            Dim data As New HouseholdFamilyResidentsLogic.MinimalResidentData With {
                .ResidentId = currentResidentId,
                .LastName = txtLastName.Text.Trim(),
                .FirstName = txtFirstName.Text.Trim(),
                .MiddleName = txtMiddleName.Text.Trim(),
                .Suffix = txtSuffix.Text.Trim(),
                .DateOfBirth = DTPDateofBirth.Value.Date,
                .ResidencyStartDate = If(dtpResidencyStart IsNot Nothing AndAlso dtpResidencyStart.Checked, CType(dtpResidencyStart.Value.Date, Date?), Nothing),
                .Sex = cbSex.SelectedItem.ToString(),
                .CivilStatus = If(cbCivilStatus.SelectedIndex >= 0,
                                        cbCivilStatus.SelectedItem.ToString(), ""),
                .ResidentStatus = selectedStatus,
                .ContactNumber = txtContactNum.Text.Trim(),
                .EmailAddress = txtEmailAddress.Text.Trim(),
                .AdditionalInfo = txtAdditionalInfo.Text.Trim(),
                .HouseholdId = selectedHhId,
                .NewHouseholdText = If(selectedHhId = OTHERS_HOUSEHOLD_ID, txtNewHousehold.Text.Trim(), ""),
                .SelectedCategoryIds = catIds
            }

            ' ── Route by mode ────────────────────────────────────────────────────
            Dim result As HouseholdFamilyResidentsLogic.SaveResult

            Select Case currentMode

                Case FormMode.ADD_MODE
                    result = residentLogic.InsertResident(data, currentFamilyId)

                Case FormMode.EDIT_MODE
                    result = residentLogic.UpdateResident(data)

                Case Else
                    MsgBox("Unknown form mode.", MsgBoxStyle.Critical, "Error")
                    Return

            End Select

            ' ── Handle result ────────────────────────────────────────────────────
            If result.IsSuccess Then
                If result.PromotedToNewFamilyId > 0 AndAlso result.OldFamilyIdForSplit > 0 Then
                    PromptToMoveSpouseOrMembers(result.OldFamilyIdForSplit, result.PromotedToNewFamilyId, result.EffectiveHouseholdId)
                End If
                MsgBox(result.Message, MsgBoxStyle.Information, "Success")
                NavigateBackToEditFamily()
            Else
                MsgBox(result.Message, MsgBoxStyle.Exclamation, "Error")
            End If

        Catch ex As Exception
            MsgBox("Unexpected error while saving: " & ex.Message,
                   MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    ' ============================================================================
    ' BUTTON: Back
    ' ============================================================================
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Try
            NavigateBackToEditFamily()
        Catch ex As Exception
            MsgBox("Error navigating back: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    ''' <summary>
    ''' Returns to HouseholdEditFamily_Form, passing the FamilyId so the grid
    ''' re-loads with the current family context.
    ''' </summary>
    Private Sub NavigateBackToEditFamily()
        If Dashboard_Layout.CurrentInstance IsNot Nothing Then
            Dim editForm As New HouseholdEditFamily_Form(currentFamilyId)
            Dashboard_Layout.CurrentInstance.LoadContentPanel(editForm)
        Else
            MsgBox("Error: Dashboard not initialized.", MsgBoxStyle.Critical, "Error")
        End If
    End Sub

    ' ============================================================================
    ' VISUAL HELPERS
    ' ============================================================================

    Private Sub PromptToMoveSpouseOrMembers(oldFamilyId As Integer, newFamilyId As Integer, newHouseholdId As Integer)
        Try
            Dim candidates As DataTable = residentLogic.GetRemainingFamilyMembersForSplit(oldFamilyId, currentResidentId)
            If candidates Is Nothing OrElse candidates.Rows.Count = 0 Then Return

            Using dlg As New Form()
                dlg.Text = "Move Relatives to New Family"
                dlg.Size = New Size(520, 380)
                dlg.StartPosition = FormStartPosition.CenterParent
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog
                dlg.MaximizeBox = False
                dlg.MinimizeBox = False
                dlg.BackColor = Color.White

                Dim lblPrompt As New Label() With {
                    .Text = "This member is now a Family Head and left the previous family table." & Environment.NewLine &
                            "Select any family members (e.g., Wife / Husband / Children) who should also move into this new family:",
                    .Location = New Point(16, 14),
                    .Size = New Size(472, 46),
                    .Font = New Font("Arial", 9.5F, FontStyle.Bold)
                }

                Dim clb As New CheckedListBox() With {
                    .Location = New Point(16, 66),
                    .Size = New Size(472, 210),
                    .Font = New Font("Arial", 10.0F, FontStyle.Regular),
                    .CheckOnClick = True
                }

                For Each row As DataRow In candidates.Rows
                    Dim rel As String = row("RelationshipType").ToString()
                    Dim item As New MoveCandidateItem(CInt(row("ResidentId")), row("FullName").ToString(), rel)
                    Dim idx As Integer = clb.Items.Add(item)
                    If rel.Equals("Wife", StringComparison.OrdinalIgnoreCase) OrElse rel.Equals("Husband", StringComparison.OrdinalIgnoreCase) Then
                        clb.SetItemChecked(idx, True)
                    End If
                Next

                Dim btnMove As New Button() With {
                    .Text = "Move Selected",
                    .DialogResult = DialogResult.OK,
                    .BackColor = Color.FromArgb(60, 137, 66),
                    .ForeColor = Color.White,
                    .FlatStyle = FlatStyle.Flat,
                    .Font = New Font("Arial", 9.5F, FontStyle.Bold),
                    .Location = New Point(256, 290),
                    .Size = New Size(120, 36)
                }
                Dim btnSkip As New Button() With {
                    .Text = "Keep in Old Family",
                    .DialogResult = DialogResult.Cancel,
                    .BackColor = Color.FromArgb(229, 231, 235),
                    .FlatStyle = FlatStyle.Flat,
                    .Font = New Font("Arial", 9.5F, FontStyle.Bold),
                    .Location = New Point(382, 290),
                    .Size = New Size(106, 36)
                }

                dlg.Controls.AddRange({lblPrompt, clb, btnMove, btnSkip})
                dlg.AcceptButton = btnMove
                dlg.CancelButton = btnSkip

                If dlg.ShowDialog(Me) = DialogResult.OK Then
                    Dim toMove As New List(Of KeyValuePair(Of Integer, String))()
                    For Each obj In clb.CheckedItems
                        Dim mc = TryCast(obj, MoveCandidateItem)
                        If mc IsNot Nothing Then
                            toMove.Add(New KeyValuePair(Of Integer, String)(mc.ResidentId, mc.Relationship))
                        End If
                    Next
                    If toMove.Count > 0 Then
                        residentLogic.MoveMembersToNewFamily(toMove, oldFamilyId, newFamilyId, newHouseholdId)
                    End If
                End If
            End Using
        Catch ex As Exception
            Debug.WriteLine("PromptToMoveSpouseOrMembers Error: " & ex.Message)
        End Try
    End Sub

    Private Class MoveCandidateItem
        Public ReadOnly ResidentId As Integer
        Public ReadOnly FullName As String
        Public ReadOnly Relationship As String
        Public Sub New(id As Integer, name As String, rel As String)
            ResidentId = id
            FullName = name
            Relationship = rel
        End Sub
        Public Overrides Function ToString() As String
            Return $"{FullName} ({Relationship})"
        End Function
    End Class

    Private Sub ApplyGradient(pnl As Control, startHex As String, endHex As String)
        Try
            Dim startColor = ColorTranslator.FromHtml(startHex)
            Dim endColor = ColorTranslator.FromHtml(endHex)
            AddHandler pnl.Paint,
                Sub(s, e)
                    Using brush As New LinearGradientBrush(
                            New Point(0, 0), New Point(pnl.Width, 0),
                            startColor, endColor)
                        e.Graphics.FillRectangle(brush, pnl.ClientRectangle)
                    End Using
                End Sub
        Catch ex As Exception
            Debug.WriteLine("ApplyGradient Error: " & ex.Message)
        End Try
    End Sub

    Private Sub RoundButtonCorners(btn As Button, radius As Integer)
        Try
            If btn Is Nothing Then Return
            ApplyRoundedRegion(btn, radius)
            AddHandler btn.Resize, Sub(s, e) ApplyRoundedRegion(btn, radius)
        Catch ex As Exception
            Debug.WriteLine("RoundButtonCorners Error: " & ex.Message)
        End Try
    End Sub

    Private Sub ApplyRoundedRegion(btn As Button, radius As Integer)
        Try
            If btn Is Nothing OrElse btn.Width <= 0 OrElse btn.Height <= 0 Then Return
            Dim r As Integer = Math.Min(radius, Math.Min(btn.Width, btn.Height))
            Using p As New GraphicsPath()
                p.AddArc(0, 0, r, r, 180, 90)
                p.AddArc(btn.Width - r, 0, r, r, 270, 90)
                p.AddArc(btn.Width - r, btn.Height - r, r, r, 0, 90)
                p.AddArc(0, btn.Height - r, r, r, 90, 90)
                p.CloseFigure()
                btn.Region = New Region(p)
            End Using
        Catch ex As Exception
            Debug.WriteLine("ApplyRoundedRegion Error: " & ex.Message)
        End Try
    End Sub

    ' ============================================================================
    ' CLEANUP
    ' ============================================================================
    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        If responsiveManager IsNot Nothing Then responsiveManager.Cleanup()
        MyBase.OnFormClosing(e)
    End Sub

    ' ============================================================================
    ' PRIVATE HELPER TYPE — CLB item wrapper
    ' ============================================================================
    Private Class CategoryComboItem
        Public ReadOnly CategoryId As Integer
        Private ReadOnly _name As String
        Public Sub New(id As Integer, name As String)
            CategoryId = id : _name = name
        End Sub
        Public Overrides Function ToString() As String
            Return _name
        End Function
    End Class

End Class
