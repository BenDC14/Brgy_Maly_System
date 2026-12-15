Imports System.Drawing.Drawing2D

''' <summary>
''' UI Event Layer for ResidentAdding_Form.
''' Responsibilities: wiring events, reading/writing controls, delegating all
''' business logic and database calls to ResidentAddingLogic.
''' No SQL or direct DB code belongs in this file.
''' </summary>
Public Class ResidentAdding_Form

    Private Const RESIDENT_FORM_CLASS As String = "ResidentMain_Form"

    Private _logic As New ResidentAddingLogic()
    Private _responsiveManager As ResidentAddingResponsiveManager

    Private _editingResidentId As Integer = -1
    Private _isViewOnly As Boolean = False
    Private _currentData As ResidentAddingLogic.ResidentData
    Private _allHouseholdsDt As DataTable
    Private _isSyncingDeceased As Boolean = False
    Private Const OTHERS_HOUSEHOLD_ID As Integer = -999
    Private Const OTHERS_HOUSEHOLD_LABEL As String = "Others (Add New Household)"

    ' Runtime-managed Residency Duration controls (positioned by ResidentAddingResponsiveManager)
    Friend lblResidencyStart As Label
    Friend dtpResidencyStart As DateTimePicker
    Friend lblResidencyDuration As Label

    ' ─── Constructor ──────────────────────────────────────────────────────────────

    Public Sub New(Optional residentId As Integer = -1, Optional viewOnly As Boolean = False)
        InitializeComponent()
        _editingResidentId = residentId
        _isViewOnly = viewOnly
    End Sub

    ' ─── Form Load ────────────────────────────────────────────────────────────────

    Private Sub ResidentAdding_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Visual polish
        UIUtilities.ApplyGradient(fillpanel, "#EDFFE9", "#FFFFFF")
        UIUtilities.RoundButtonCorners(btnBack, 20)
        UIUtilities.RoundButtonCorners(BtnAddResident, 20)
        UIUtilities.RoundButtonCorners(btnSearch, 20)
        UIUtilities.RoundButtonCorners(btnNewHouseholdDetails, 12)

        ' Residency Start Date & live Duration controls
        EnsureResidencyControls()

        ' Responsive layout
        _responsiveManager = New ResidentAddingResponsiveManager(Me)
        _responsiveManager.Initialize()

        ' Data bindings
        LoadHouseholdComboBox()
        LoadCategoriesCheckedListBox()   ' Task 2 requirement: bind CLB from DB
        If cbStatus.Items.Count > 0 AndAlso cbStatus.SelectedIndex < 0 Then
            cbStatus.SelectedIndex = 0
        End If

        ' Mode setup
        If _isViewOnly Then
            SetupViewOnlyMode()
        ElseIf _editingResidentId > 0 Then
            SetupEditMode()
        Else
            SetupAddMode()
        End If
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
            .Text = "Duration: Not set",
            .AutoSize = False,
            .TextAlign = ContentAlignment.MiddleLeft,
            .BackColor = Color.Transparent,
            .ForeColor = Color.FromArgb(40, 110, 45),
            .Font = New Font("Arial", 11.5F, FontStyle.Bold)
        }

        fillpanel.Controls.Add(lblResidencyStart)
        fillpanel.Controls.Add(dtpResidencyStart)
        fillpanel.Controls.Add(lblResidencyDuration)
    End Sub

    Private Sub dtpResidencyStart_ValueChanged(sender As Object, e As EventArgs)
        UpdateResidencyDurationPreview()
    End Sub

    Private Sub UpdateResidencyDurationPreview()
        If lblResidencyDuration Is Nothing OrElse dtpResidencyStart Is Nothing Then Return
        If dtpResidencyStart.Checked Then
            Dim dur As String = StreetNameLogic.FormatResidencyDuration(dtpResidencyStart.Value.Date)
            lblResidencyDuration.Text = "Duration: " & dur
            lblResidencyDuration.ForeColor = Color.FromArgb(40, 110, 45)
        Else
            lblResidencyDuration.Text = "Duration: Not set"
            lblResidencyDuration.ForeColor = Color.DimGray
        End If
    End Sub

    ' ─── Data loading helpers ────────────────────────────────────────────────────

    ''' <summary>
    ''' Populates cbHouseholdNum from the database via the Logic layer.
    ''' </summary>
    Private Sub LoadHouseholdComboBox(Optional selectHouseholdId As Integer = -1, Optional filterText As String = "")
        Try
            _allHouseholdsDt = _logic.GetAllHouseholds()
            BindFilteredHouseholds(filterText, selectHouseholdId)
        Catch ex As Exception
            MsgBox("Error loading households: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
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
        txtNewHousehold.Enabled = (Not _isViewOnly) AndAlso isOthers
        txtNewHousehold.BackColor = If(txtNewHousehold.Enabled, Color.FromArgb(237, 237, 237), Color.FromArgb(220, 220, 220))
        If Not isOthers Then txtNewHousehold.Clear()
    End Sub

    ''' <summary>
    ''' Calls the Logic layer to fetch the categories DataTable and binds it to
    ''' CategoriesCLB using CategoryId as the value member and Category as the
    ''' display member.  This replaces the old hardcoded checkboxes.
    ''' </summary>
    Private Sub LoadCategoriesCheckedListBox()
        Try
            Dim categoriesTable As DataTable = _logic.GetCategoriesTable()

            ' Filter out Senior Citizen category so it is hidden in the UI checklist
            If categoriesTable IsNot Nothing Then
                For i As Integer = categoriesTable.Rows.Count - 1 To 0 Step -1
                    Dim catName As String = categoriesTable.Rows(i)("Category").ToString().ToLower().Trim()
                    If catName = "senior" OrElse catName = "senior citizen" OrElse catName = "senior citizens" OrElse catName = "seniors" Then
                        categoriesTable.Rows.RemoveAt(i)
                    End If
                Next
            End If

            CategoriesCLB.DataSource = categoriesTable
            CategoriesCLB.DisplayMember = "Category"
            CategoriesCLB.ValueMember = "CategoryId"

        Catch ex As Exception
            MsgBox("Error loading categories: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    ' ─── ComboBox events ─────────────────────────────────────────────────────────

    Private Sub cbHouseholdNum_SelectedIndexChanged(sender As Object, e As EventArgs) _
            Handles cbHouseholdNum.SelectedIndexChanged
        UpdateNewHouseholdInputState()
        If txtNewHousehold.Enabled Then
            txtNewHousehold.Focus()
        End If
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        BindFilteredHouseholds(txtSearch.Text)
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        BindFilteredHouseholds(txtSearch.Text)
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            BindFilteredHouseholds(txtSearch.Text)
            e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub btnNewHouseholdDetails_Click(sender As Object, e As EventArgs) Handles btnNewHouseholdDetails.Click
        Try
            If _isViewOnly Then Return
            Dim newHouseholdId As Integer = OpenAddHouseholdModal()
            If newHouseholdId > 0 Then
                LoadHouseholdComboBox(newHouseholdId)
            End If
        Catch ex As Exception
            MsgBox("Error opening Household form: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Friend Function BuildCompactAddHouseholdDialog() As Form
        Dim wa As Rectangle = Screen.FromControl(Me).WorkingArea
        Dim refScale As Single = Math.Min(CSng(wa.Width) / 1920.0F, CSng(wa.Height) / 1080.0F)
        Dim s As Single = Math.Max(0.88F, Math.Min(1.0F, If(wa.Width < 1920 OrElse wa.Height < 1080, Math.Max(0.88F, refScale * 1.15F), 1.0F)))
        Dim dlgW As Integer = Math.Min(CInt(760 * s), wa.Width - 40)
        Dim dlgH As Integer = Math.Min(CInt(430 * s), wa.Height - 40)

        Dim dlg As New Form() With {
            .FormBorderStyle = FormBorderStyle.None,
            .StartPosition = FormStartPosition.CenterParent,
            .Size = New Size(dlgW, dlgH),
            .BackColor = Color.FromArgb(237, 255, 233),
            .KeyPreview = True
        }

        AddHandler dlg.Paint, Sub(ps, pe)
                                  Using pen As New Pen(Color.FromArgb(60, 137, 66), 2)
                                      pe.Graphics.DrawRectangle(pen, 1, 1, dlg.Width - 3, dlg.Height - 3)
                                  End Using
                              End Sub

        Dim sx As Single = CSng(dlgW) / 760.0F
        Dim sy As Single = CSng(dlgH) / 430.0F
        Dim sf As Single = Math.Min(sx, sy)

        Dim pnlHeader As New Panel() With {
            .Location = New Point(2, 2),
            .Size = New Size(dlgW - 4, CInt(50 * sy)),
            .BackColor = Color.FromArgb(60, 137, 66)
        }
        Dim lblTitle As New Label() With {
            .Text = "Add New Household",
            .ForeColor = Color.White,
            .Font = New Font("Arial", 14.5F * sf, FontStyle.Bold),
            .AutoSize = True,
            .Location = New Point(CInt(22 * sx), CInt(12 * sy))
        }
        pnlHeader.Controls.Add(lblTitle)
        dlg.Controls.Add(pnlHeader)

        Dim lblFont As New Font("Arial", 10.5F * sf, FontStyle.Bold)
        Dim inpFont As New Font("Arial", 11.0F * sf, FontStyle.Regular)
        Dim col1X As Integer = CInt(26 * sx)
        Dim col2X As Integer = CInt(392 * sx)
        Dim colW As Integer = CInt(342 * sx)
        Dim ctrlH As Integer = CInt(30 * sy)

        Dim lblStreet As New Label() With {.Text = "Street Name *", .Font = lblFont, .AutoSize = True, .Location = New Point(col1X, CInt(68 * sy))}
        Dim cbStreet As New ComboBox() With {
            .Name = "cbPopupStreet",
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Font = inpFont,
            .Location = New Point(col1X, CInt(92 * sy)),
            .Size = New Size(colW, ctrlH)
        }
        cbStreet.Items.AddRange(New StreetNameLogic().GetActiveStreetNames().ToArray())
        cbStreet.Items.Add("Other...")

        Dim lblNewStreet As New Label() With {.Text = "Specify Street Name", .Font = lblFont, .AutoSize = True, .Location = New Point(col2X, CInt(68 * sy)), .ForeColor = Color.DimGray}
        Dim txtNewStreet As New TextBox() With {
            .Name = "txtPopupNewStreet",
            .Font = inpFont,
            .Location = New Point(col2X, CInt(92 * sy)),
            .Size = New Size(colW, ctrlH),
            .Enabled = False,
            .BackColor = Color.FromArgb(228, 228, 228)
        }

        AddHandler cbStreet.SelectedIndexChanged,
            Sub()
                Dim isOther As Boolean = String.Equals(If(cbStreet.SelectedItem?.ToString(), ""), "Other...", StringComparison.OrdinalIgnoreCase)
                txtNewStreet.Enabled = isOther
                txtNewStreet.BackColor = If(isOther, Color.White, Color.FromArgb(228, 228, 228))
                lblNewStreet.ForeColor = If(isOther, Color.Black, Color.DimGray)
                If isOther Then txtNewStreet.Focus() Else txtNewStreet.Clear()
            End Sub

        Dim lblHouse As New Label() With {.Text = "House Number", .Font = lblFont, .AutoSize = True, .Location = New Point(col1X, CInt(142 * sy))}
        Dim txtHouse As New TextBox() With {.Name = "txtPopupHouse", .Font = inpFont, .Location = New Point(col1X, CInt(166 * sy)), .Size = New Size(colW, ctrlH)}

        Dim lblBlk As New Label() With {.Text = "Block Number", .Font = lblFont, .AutoSize = True, .Location = New Point(col2X, CInt(142 * sy))}
        Dim txtBlk As New TextBox() With {.Name = "txtPopupBlock", .Font = inpFont, .Location = New Point(col2X, CInt(166 * sy)), .Size = New Size(colW, ctrlH)}

        Dim lblLot As New Label() With {.Text = "Lot Number", .Font = lblFont, .AutoSize = True, .Location = New Point(col1X, CInt(214 * sy))}
        Dim txtLot As New TextBox() With {.Name = "txtPopupLot", .Font = inpFont, .Location = New Point(col1X, CInt(238 * sy)), .Size = New Size(colW, ctrlH)}

        Dim lblPhase As New Label() With {.Text = "Phase Number", .Font = lblFont, .AutoSize = True, .Location = New Point(col2X, CInt(214 * sy))}
        Dim txtPhase As New TextBox() With {.Name = "txtPopupPhase", .Font = inpFont, .Location = New Point(col2X, CInt(238 * sy)), .Size = New Size(colW, ctrlH)}

        Dim lblArea As New Label() With {.Text = "Area Number", .Font = lblFont, .AutoSize = True, .Location = New Point(col1X, CInt(286 * sy))}
        Dim txtArea As New TextBox() With {.Name = "txtPopupArea", .Font = inpFont, .Location = New Point(col1X, CInt(310 * sy)), .Size = New Size(colW, ctrlH)}

        Dim btnAdd As New Button() With {
            .Name = "btnPopupSave",
            .Text = "Add New Household",
            .Font = New Font("Arial", 11.0F * sf, FontStyle.Bold),
            .BackColor = Color.FromArgb(60, 137, 66),
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand,
            .Location = New Point(CInt(408 * sx), CInt(366 * sy)),
            .Size = New Size(CInt(196 * sx), CInt(40 * sy))
        }
        btnAdd.FlatAppearance.BorderSize = 0

        Dim btnClose As New Button() With {
            .Name = "btnPopupClose",
            .Text = "Close",
            .DialogResult = DialogResult.Cancel,
            .Font = New Font("Arial", 11.0F * sf, FontStyle.Bold),
            .BackColor = Color.FromArgb(229, 231, 235),
            .ForeColor = Color.FromArgb(31, 41, 55),
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand,
            .Location = New Point(CInt(616 * sx), CInt(366 * sy)),
            .Size = New Size(CInt(118 * sx), CInt(40 * sy))
        }
        btnClose.FlatAppearance.BorderSize = 0

        AddHandler btnAdd.Click,
            Sub()
                Dim selStreet As String = If(cbStreet.SelectedItem?.ToString(), "").Trim()
                Dim streetFinal As String = If(selStreet.Equals("Other...", StringComparison.OrdinalIgnoreCase), txtNewStreet.Text.Trim(), selStreet)
                If String.IsNullOrWhiteSpace(streetFinal) Then
                    MsgBox("Please select or enter a Street Name.", MsgBoxStyle.Exclamation, "Validation Error")
                    If cbStreet.SelectedItem IsNot Nothing AndAlso cbStreet.SelectedItem.ToString().Equals("Other...", StringComparison.OrdinalIgnoreCase) Then
                        txtNewStreet.Focus()
                    Else
                        cbStreet.Focus()
                    End If
                    Return
                End If

                Dim hhLogic As New HouseholdAddingLogic()
                Dim hhData As New HouseholdAddingLogic.HouseholdAddressData With {
                    .StreetName = streetFinal,
                    .HouseNumber = txtHouse.Text.Trim(),
                    .BlockNumber = txtBlk.Text.Trim(),
                    .LotNumber = txtLot.Text.Trim(),
                    .PhaseNumber = txtPhase.Text.Trim(),
                    .AreaNumber = txtArea.Text.Trim()
                }
                Dim res = hhLogic.AddHouseholdWithAddress(hhData)
                If res IsNot Nothing AndAlso res.IsSuccess Then
                    dlg.Tag = res.HouseholdId
                    MsgBox(res.Message, MsgBoxStyle.Information, "Success")
                    dlg.DialogResult = DialogResult.OK
                    dlg.Close()
                Else
                    MsgBox(If(res IsNot Nothing, res.Message, "Failed to add household."), MsgBoxStyle.Exclamation, "Error")
                End If
            End Sub

        dlg.Controls.AddRange(New Control() {
            lblStreet, cbStreet, lblNewStreet, txtNewStreet,
            lblHouse, txtHouse, lblBlk, txtBlk,
            lblLot, txtLot, lblPhase, txtPhase,
            lblArea, txtArea, btnAdd, btnClose
        })
        dlg.AcceptButton = btnAdd
        dlg.CancelButton = btnClose
        Return dlg
    End Function

    Private Function OpenAddHouseholdModal() As Integer
        Using dlg As Form = BuildCompactAddHouseholdDialog()
            If dlg.ShowDialog(Me) = DialogResult.OK AndAlso dlg.Tag IsNot Nothing AndAlso IsNumeric(dlg.Tag) Then
                Return CInt(dlg.Tag)
            End If
        End Using
        Return -1
    End Function

    Private Sub cbStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbStatus.SelectedIndexChanged
        ApplyDeceasedCategoryLock()
    End Sub

    Private Sub CategoriesCLB_ItemCheck(sender As Object, e As ItemCheckEventArgs) Handles CategoriesCLB.ItemCheck
        If _isSyncingDeceased Then Return
        Dim rowView As DataRowView = TryCast(CategoriesCLB.Items(e.Index), DataRowView)
        If rowView Is Nothing Then Return
        Dim catName As String = rowView("Category").ToString().Trim()
        If catName.Equals("Deceased", StringComparison.OrdinalIgnoreCase) AndAlso e.NewValue = CheckState.Checked Then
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
                CategoriesCLB.Enabled = Not _isViewOnly
            End If
        Finally
            _isSyncingDeceased = False
        End Try
    End Sub

    ' ─── Mode setup ──────────────────────────────────────────────────────────────

    Private Sub SetupViewOnlyMode()
        Try
            _currentData = _logic.GetResidentById(_editingResidentId)
            PopulateFormFields(_currentData)
            DisableAllInputFields()
            BtnAddResident.Visible = False
            btnBack.Visible = True
        Catch ex As Exception
            MsgBox("Error loading resident data: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub SetupEditMode()
        Try
            If Not LogInForm.CanEdit(RESIDENT_FORM_CLASS) Then
                _isViewOnly = True
                SetupViewOnlyMode()
                Return
            End If
            _currentData = _logic.GetResidentById(_editingResidentId)
            PopulateFormFields(_currentData)
            EnableAllInputFields()
            BtnAddResident.Text = "Update Resident"
        Catch ex As Exception
            MsgBox("Error loading resident data: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub SetupAddMode()
        If Not LogInForm.CanAdd(RESIDENT_FORM_CLASS) Then
            MsgBox("You do not have permission to add residents.", MsgBoxStyle.Exclamation, "Access Denied")
            NavigateBackToResidentMain()
            Return
        End If
        EnableAllInputFields()
        DTPDateofBirth.Value = DateTime.Today
        If dtpResidencyStart IsNot Nothing Then
            dtpResidencyStart.Value = DateTime.Today
            dtpResidencyStart.Checked = False
            UpdateResidencyDurationPreview()
        End If
        BtnAddResident.Text = "Add Resident"
    End Sub

    ' ─── Field population / read ─────────────────────────────────────────────────

    ''' <summary>
    ''' Fills all form controls from a ResidentData object retrieved from the DB.
    ''' For the CLB, checks items whose CategoryId is in data.SelectedCategoryIds.
    ''' </summary>
    Private Sub PopulateFormFields(data As ResidentAddingLogic.ResidentData)
        Try
            txtLname.Text = data.LastName
            txtFname.Text = data.FirstName
            txtMname.Text = data.MiddleName
            txtSuffix.Text = data.Suffix
            DTPDateofBirth.Value = data.DateOfBirth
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
            txtPlaceofBirth.Text = data.PlaceOfBirth
            cbSex.Text = data.Sex
            cbCivilStatus.Text = data.CivilStatus
            Dim statusIdx As Integer = cbStatus.FindStringExact(ResidentAddingLogic.NormalizeStatus(data.ResidentStatus))
            cbStatus.SelectedIndex = If(statusIdx >= 0, statusIdx, 0)
            txtReligion.Text = data.Religion
            txtCitezenship.Text = data.Citizenship
            txtOccupation.Text = data.Occupation
            txtContactNum.Text = data.ContactNumber
            txtEmailAddress.Text = data.EmailAddress
            CbYes.Checked = data.Voter
            CbNo.Checked = Not data.Voter
            CbEducationLevel.Text = data.EducationLevel
            CbEducationalStatus.Text = data.EducationalStatus
            txtAdditionalInfo.Text = data.AdditionalInfo

            If data.HouseholdId > 0 Then
                BindFilteredHouseholds("", data.HouseholdId)
            Else
                cbHouseholdNum.SelectedIndex = -1
            End If

            ' Restore checked state for each category item in the CLB
            CheckCategoriesByIds(data.SelectedCategoryIds)
            ApplyDeceasedCategoryLock()

        Catch ex As Exception
            Debug.WriteLine("Error populating fields: " & ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' Iterates the CLB items and checks those whose CategoryId is in the supplied list.
    ''' </summary>
    Private Sub CheckCategoriesByIds(categoryIds As List(Of Integer))
        For i As Integer = 0 To CategoriesCLB.Items.Count - 1
            Dim rowView As DataRowView = TryCast(CategoriesCLB.Items(i), DataRowView)
            If rowView Is Nothing Then Continue For

            Dim itemId As Integer = CInt(rowView("CategoryId"))
            CategoriesCLB.SetItemChecked(i, categoryIds.Contains(itemId))
        Next
    End Sub

    ''' <summary>
    ''' Reads all checked items from CategoriesCLB and returns their CategoryIds.
    ''' No SQL here – just reading the bound DataRowView objects.
    ''' </summary>
    Private Function GetSelectedCategoryIds() As List(Of Integer)
        Dim ids As New List(Of Integer)()

        For Each checkedItem As Object In CategoriesCLB.CheckedItems
            Dim rowView As DataRowView = TryCast(checkedItem, DataRowView)
            If rowView IsNot Nothing Then
                ids.Add(CInt(rowView("CategoryId")))
            End If
        Next

        Return ids
    End Function

    ''' <summary>
    ''' Assembles a ResidentData object from the current form state.
    ''' Passes the list of selected Category IDs (not names) to the Logic layer.
    ''' </summary>
    Private Function GetFormData() As ResidentAddingLogic.ResidentData
        Dim selectedCategoryIds As List(Of Integer) = GetSelectedCategoryIds()
        Dim selectedStatus As String = ResidentAddingLogic.NormalizeStatus(cbStatus.SelectedItem?.ToString())
        Dim isDeceased As Boolean = String.Equals(selectedStatus, "Deceased", StringComparison.OrdinalIgnoreCase)

        ' Calculate age based on DTPDateofBirth vs Today
        Dim birthDate As Date = DTPDateofBirth.Value.Date
        Dim today As Date = DateTime.Today
        Dim age As Integer = today.Year - birthDate.Year
        If birthDate > today.AddYears(-age) Then
            age -= 1
        End If

        ' Automatically add or remove Senior Category based on age >= 60 (only if not Deceased)
        Dim seniorCatId As Integer = _logic.GetSeniorCategoryId()
        If isDeceased Then
            selectedCategoryIds.Clear()
        ElseIf seniorCatId > 0 Then
            If age >= 60 Then
                If Not selectedCategoryIds.Contains(seniorCatId) Then
                    selectedCategoryIds.Add(seniorCatId)
                End If
            Else
                If selectedCategoryIds.Contains(seniorCatId) Then
                    selectedCategoryIds.Remove(seniorCatId)
                End If
            End If
        End If

        Dim chosenHhId As Integer = If(cbHouseholdNum.SelectedValue IsNot Nothing AndAlso IsNumeric(cbHouseholdNum.SelectedValue), CInt(cbHouseholdNum.SelectedValue), -1)

        Return New ResidentAddingLogic.ResidentData With {
            .ResidentId = _editingResidentId,
            .FirstName = txtFname.Text.Trim(),
            .LastName = txtLname.Text.Trim(),
            .MiddleName = txtMname.Text.Trim(),
            .Suffix = txtSuffix.Text.Trim(),
            .DateOfBirth = DTPDateofBirth.Value,
            .ResidencyStartDate = If(dtpResidencyStart IsNot Nothing AndAlso dtpResidencyStart.Checked, CType(dtpResidencyStart.Value.Date, Date?), Nothing),
            .PlaceOfBirth = txtPlaceofBirth.Text.Trim(),
            .Sex = cbSex.Text,
            .CivilStatus = cbCivilStatus.Text,
            .Religion = txtReligion.Text.Trim(),
            .Citizenship = txtCitezenship.Text.Trim(),
            .Occupation = txtOccupation.Text.Trim(),
            .ContactNumber = txtContactNum.Text.Trim(),
            .EmailAddress = txtEmailAddress.Text.Trim(),
            .Voter = CbYes.Checked,
            .ResidentStatus = selectedStatus,
            .HouseholdId = chosenHhId,
            .NewHouseholdText = If(chosenHhId = OTHERS_HOUSEHOLD_ID, txtNewHousehold.Text.Trim(), ""),
            .EducationLevel = CbEducationLevel.Text,
            .EducationalStatus = CbEducationalStatus.Text,
            .AdditionalInfo = txtAdditionalInfo.Text.Trim(),
            .SelectedCategoryIds = selectedCategoryIds
        }
    End Function

    ' ─── Enable / Disable helpers ─────────────────────────────────────────────────

    Private Sub DisableAllInputFields()
        txtFname.ReadOnly = True
        txtLname.ReadOnly = True
        txtMname.ReadOnly = True
        txtSuffix.ReadOnly = True
        DTPDateofBirth.Enabled = False
        If dtpResidencyStart IsNot Nothing Then dtpResidencyStart.Enabled = False
        txtPlaceofBirth.ReadOnly = True
        cbSex.Enabled = False
        cbCivilStatus.Enabled = False
        txtReligion.ReadOnly = True
        txtCitezenship.ReadOnly = True
        txtOccupation.ReadOnly = True
        txtContactNum.ReadOnly = True
        txtEmailAddress.ReadOnly = True
        CbYes.Enabled = False
        CbNo.Enabled = False
        cbStatus.Enabled = False
        txtSearch.ReadOnly = True
        btnSearch.Enabled = False
        cbHouseholdNum.Enabled = False
        txtNewHousehold.Enabled = False
        btnNewHouseholdDetails.Enabled = False
        CbEducationLevel.Enabled = False
        CbEducationalStatus.Enabled = False
        CategoriesCLB.Enabled = False   ' replaces all old individual cb.Enabled = False
        txtAdditionalInfo.ReadOnly = True
    End Sub

    Private Sub EnableAllInputFields()
        txtFname.ReadOnly = False
        txtLname.ReadOnly = False
        txtMname.ReadOnly = False
        txtSuffix.ReadOnly = False
        DTPDateofBirth.Enabled = True
        If dtpResidencyStart IsNot Nothing Then dtpResidencyStart.Enabled = True
        txtPlaceofBirth.ReadOnly = False
        cbSex.Enabled = True
        cbCivilStatus.Enabled = True
        txtReligion.ReadOnly = False
        txtCitezenship.ReadOnly = False
        txtOccupation.ReadOnly = False
        txtContactNum.ReadOnly = False
        txtEmailAddress.ReadOnly = False
        CbYes.Enabled = True
        CbNo.Enabled = True
        cbStatus.Enabled = True
        txtSearch.ReadOnly = False
        btnSearch.Enabled = True
        cbHouseholdNum.Enabled = True
        btnNewHouseholdDetails.Enabled = True
        UpdateNewHouseholdInputState()
        CbEducationLevel.Enabled = True
        CbEducationalStatus.Enabled = True
        ApplyDeceasedCategoryLock()
        txtAdditionalInfo.ReadOnly = False
    End Sub

    ' ─── Button events ───────────────────────────────────────────────────────────

    ''' <summary>
    ''' Save / Update button.  Reads the form via GetFormData() – which includes
    ''' GetSelectedCategoryIds() – then hands everything to the Logic layer.
    ''' No SQL in this file.
    ''' </summary>
    Private Sub BtnAddResident_Click(sender As Object, e As EventArgs) Handles BtnAddResident.Click
        Try
            If _isViewOnly Then Return

            If _editingResidentId > 0 AndAlso Not LogInForm.CanEdit(RESIDENT_FORM_CLASS) Then
                MsgBox("You do not have permission to edit residents.", MsgBoxStyle.Exclamation, "Access Denied")
                Return
            End If

            If _editingResidentId <= 0 AndAlso Not LogInForm.CanAdd(RESIDENT_FORM_CLASS) Then
                MsgBox("You do not have permission to add residents.", MsgBoxStyle.Exclamation, "Access Denied")
                Return
            End If

            Dim formData As ResidentAddingLogic.ResidentData = GetFormData()
            Dim result As ResidentAddingLogic.ResidentOperationResult

            If _editingResidentId > 0 Then
                result = _logic.UpdateResident(formData)
            Else
                result = _logic.AddResident(formData)
            End If

            If result.IsSuccess Then
                MsgBox(result.Message, MsgBoxStyle.Information, "Success")
                NavigateBackToResidentMain()
            Else
                MsgBox(result.Message, MsgBoxStyle.Exclamation, "Error")
            End If

        Catch ex As Exception
            MsgBox("Unexpected error: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        NavigateBackToResidentMain()
    End Sub

    ' ─── Navigation ──────────────────────────────────────────────────────────────

    Private Sub NavigateBackToResidentMain()
        Try
            If Dashboard_Layout.CurrentInstance IsNot Nothing Then
                Dashboard_Layout.CurrentInstance.LoadContentPanel(New ResidentMain_Form())
            End If
        Catch ex As Exception
            MsgBox("Navigation error: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    ' ─── Cleanup ─────────────────────────────────────────────────────────────────

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        If _responsiveManager IsNot Nothing Then
            _responsiveManager.Cleanup()
        End If
        MyBase.OnFormClosing(e)
    End Sub

End Class
