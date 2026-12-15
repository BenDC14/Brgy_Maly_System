Imports System.Data
Imports System.Drawing.Drawing2D

Public Class ManageAllAccounts_Form
    Private responsiveManager As ManageAllAccountsResponsiveManager
    Private accountLogic As New ManageAllAccountsLogic()

    Private selectedUserId As Integer = -1
    Private isEditMode As Boolean = False
    Private _isSelectedAccountReadOnly As Boolean = False
    Private _suppressGridEvents As Boolean = False
    Private allFormsData As DataTable = Nothing

    Private Sub ManageAllAccounts_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            txtPass.PasswordChar = "*"c

            ' Security Code input is plain text (unmasked)
            txtSecCode.PasswordChar = ChrW(0)
            txtSecCode.UseSystemPasswordChar = False

            ApplyGradient(FillPanel, "#EDFFE9", "#FFFFFF")

            RoundButtonCorners(BtnSearch, 20)
            RoundButtonCorners(btnAdd, 20)
            RoundButtonCorners(btnEdit, 20)
            RoundButtonCorners(btnArchieve, 20)

            responsiveManager = New ManageAllAccountsResponsiveManager(Me)
            responsiveManager.Initialize()

            ConfigureDataGridView()
            ConfigureFormsToAccessDataGridView()

            allFormsData = accountLogic.GetAllAvailableForms()
            LoadFormsToAccessGrid()

            cbRole.SelectedIndex = 1

            ' Captain section only visible for Super Admin
            UpdateCaptainSectionVisibility()
            AddHandler cbRole.SelectedIndexChanged, AddressOf cbRole_SelectedIndexChanged

            LoadAllAdminAccounts()

            AddHandler dgvAccounts.CellDoubleClick, AddressOf dgvAccounts_CellDoubleClick

            ClearForm()

        Catch ex As Exception
            MsgBox("Error initializing account management form: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub ConfigureDataGridView()
        dgvAccounts.AutoGenerateColumns = False
        dgvAccounts.Columns.Clear()
        dgvAccounts.ReadOnly = False
        dgvAccounts.EditMode = DataGridViewEditMode.EditOnEnter
        dgvAccounts.AllowUserToAddRows = False
        dgvAccounts.AllowUserToDeleteRows = False
        dgvAccounts.AllowUserToResizeRows = False
        dgvAccounts.RowHeadersVisible = False
        dgvAccounts.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvAccounts.MultiSelect = False
        dgvAccounts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        dgvAccounts.BackgroundColor = Color.FromArgb(220, 220, 220)
        dgvAccounts.GridColor = Color.FromArgb(180, 180, 180)
        dgvAccounts.ColumnHeadersHeight = 35
        dgvAccounts.RowTemplate.Height = 30

        dgvAccounts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(60, 137, 66)
        dgvAccounts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvAccounts.ColumnHeadersDefaultCellStyle.Font = New Font("Arial", 11, FontStyle.Bold)
        dgvAccounts.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        dgvAccounts.DefaultCellStyle.Font = New Font("Arial", 10)
        dgvAccounts.DefaultCellStyle.ForeColor = Color.Black
        dgvAccounts.DefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240)
        dgvAccounts.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        dgvAccounts.DefaultCellStyle.Padding = New Padding(5)
        dgvAccounts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(100, 200, 120)
        dgvAccounts.DefaultCellStyle.SelectionForeColor = Color.Black

        dgvAccounts.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(225, 225, 225)
        dgvAccounts.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black

        dgvAccounts.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "UserId",
            .DataPropertyName = "UserId",
            .Visible = False
        })

        dgvAccounts.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "FirstName",
            .HeaderText = "First Name",
            .DataPropertyName = "FirstName",
            .ReadOnly = True,
            .FillWeight = 18.0F,
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        })

        dgvAccounts.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "LastName",
            .HeaderText = "Last Name",
            .DataPropertyName = "LastName",
            .ReadOnly = True,
            .FillWeight = 18.0F,
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        })

        dgvAccounts.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "Username",
            .HeaderText = "Username",
            .DataPropertyName = "Username",
            .ReadOnly = True,
            .FillWeight = 18.0F,
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        })

        dgvAccounts.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "Role",
            .HeaderText = "Role",
            .DataPropertyName = "Role",
            .ReadOnly = True,
            .FillWeight = 12.0F,
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        })

        dgvAccounts.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "SecurityKey",
            .HeaderText = "Security Key",
            .DataPropertyName = "SecurityKey",
            .ReadOnly = True,
            .FillWeight = 16.0F,
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        })

        dgvAccounts.Columns.Add(New DataGridViewCheckBoxColumn With {
            .Name = "IsActive",
            .HeaderText = "Active",
            .DataPropertyName = "IsActive",
            .FillWeight = 8.0F,
            .ReadOnly = False,
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        })

        dgvAccounts.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "IsBarangayCaptain",
            .DataPropertyName = "IsBarangayCaptain",
            .Visible = False
        })

        dgvAccounts.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "CreatedAt",
            .HeaderText = "Created Date",
            .DataPropertyName = "CreatedAt",
            .ReadOnly = True,
            .FillWeight = 16.0F,
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        })

        AddHandler dgvAccounts.CurrentCellDirtyStateChanged, AddressOf dgvAccounts_CurrentCellDirtyStateChanged
        AddHandler dgvAccounts.CellValueChanged, AddressOf dgvAccounts_CellValueChanged
        AddHandler dgvAccounts.CellBeginEdit, AddressOf dgvAccounts_CellBeginEdit
        AddHandler dgvAccounts.DataBindingComplete, AddressOf dgvAccounts_DataBindingComplete
    End Sub

    Private Sub dgvAccounts_DataBindingComplete(sender As Object, e As DataGridViewBindingCompleteEventArgs)
        For Each row As DataGridViewRow In dgvAccounts.Rows
            If row.IsNewRow Then Continue For

            Dim uid As Integer = If(row.Cells("UserId").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("UserId").Value), CInt(row.Cells("UserId").Value), -1)
            Dim role As String = If(row.Cells("Role").Value IsNot Nothing, row.Cells("Role").Value.ToString(), "")
            Dim uname As String = If(row.Cells("Username").Value IsNot Nothing, row.Cells("Username").Value.ToString(), "")
            Dim isCap As Boolean = GetBooleanCellValue(row, "IsBarangayCaptain")

            Dim canModify As Boolean = accountLogic.CanCurrentUserModifyTarget(uid, role, isCap, uname)
            Dim canArchive As Boolean = accountLogic.CanCurrentUserArchiveTarget(uid, role, isCap, uname)

            row.Cells("IsActive").ReadOnly = Not canArchive
            If Not canModify Then
                row.DefaultCellStyle.ForeColor = Color.FromArgb(90, 90, 90)
            End If
        Next
    End Sub

    Private Sub dgvAccounts_CellBeginEdit(sender As Object, e As DataGridViewCellCancelEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        If dgvAccounts.Columns(e.ColumnIndex).Name = "IsActive" Then
            Dim row As DataGridViewRow = dgvAccounts.Rows(e.RowIndex)
            Dim uid As Integer = If(row.Cells("UserId").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("UserId").Value), CInt(row.Cells("UserId").Value), -1)
            Dim role As String = If(row.Cells("Role").Value IsNot Nothing, row.Cells("Role").Value.ToString(), "")
            Dim uname As String = If(row.Cells("Username").Value IsNot Nothing, row.Cells("Username").Value.ToString(), "")
            Dim isCap As Boolean = GetBooleanCellValue(row, "IsBarangayCaptain")

            If Not accountLogic.CanCurrentUserArchiveTarget(uid, role, isCap, uname) Then
                e.Cancel = True
            End If
        End If
    End Sub

    Private Sub dgvAccounts_CurrentCellDirtyStateChanged(sender As Object, e As EventArgs)
        If dgvAccounts.IsCurrentCellDirty Then
            dgvAccounts.CommitEdit(DataGridViewDataErrorContexts.Commit)
        End If
    End Sub

    Private Sub dgvAccounts_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return
        If dgvAccounts.Columns(e.ColumnIndex).Name = "IsActive" Then
            If dgvAccounts.SelectedRows.Count > 0 AndAlso dgvAccounts.SelectedRows(0).Index = e.RowIndex Then
                Dim isChecked As Boolean = GetBooleanCellValue(dgvAccounts.Rows(e.RowIndex), "IsActive")
                btnArchieve.Text = If(isChecked, "Archive", "Unarchive")
            End If
        End If
    End Sub

    Private Sub ConfigureFormsToAccessDataGridView()
        dgvFormsToAccess.AutoGenerateColumns = False
        dgvFormsToAccess.Columns.Clear()
        dgvFormsToAccess.AllowUserToAddRows = False
        dgvFormsToAccess.AllowUserToDeleteRows = False
        dgvFormsToAccess.AllowUserToResizeRows = False
        dgvFormsToAccess.RowHeadersVisible = False
        dgvFormsToAccess.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvFormsToAccess.MultiSelect = False
        dgvFormsToAccess.EditMode = DataGridViewEditMode.EditOnEnter
        dgvFormsToAccess.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        dgvFormsToAccess.BackgroundColor = Color.FromArgb(220, 220, 220)
        dgvFormsToAccess.GridColor = Color.FromArgb(180, 180, 180)
        dgvFormsToAccess.ColumnHeadersHeight = 35
        dgvFormsToAccess.RowTemplate.Height = 30

        dgvFormsToAccess.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(60, 137, 66)
        dgvFormsToAccess.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvFormsToAccess.ColumnHeadersDefaultCellStyle.Font = New Font("Arial", 11, FontStyle.Bold)
        dgvFormsToAccess.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        dgvFormsToAccess.DefaultCellStyle.Font = New Font("Arial", 10)
        dgvFormsToAccess.DefaultCellStyle.ForeColor = Color.Black
        dgvFormsToAccess.DefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240)

        dgvFormsToAccess.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "FormID",
            .DataPropertyName = "FormID",
            .Visible = False
        })

        dgvFormsToAccess.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "FormName",
            .HeaderText = "Form Module Name",
            .DataPropertyName = "FormName",
            .ReadOnly = True,
            .FillWeight = 40.0F,
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        })

        dgvFormsToAccess.Columns.Add(New DataGridViewCheckBoxColumn With {
            .Name = "CanView",
            .HeaderText = "Can View",
            .FillWeight = 15.0F,
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        })

        dgvFormsToAccess.Columns.Add(New DataGridViewCheckBoxColumn With {
            .Name = "CanAdd",
            .HeaderText = "Can Add",
            .FillWeight = 15.0F,
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        })

        dgvFormsToAccess.Columns.Add(New DataGridViewCheckBoxColumn With {
            .Name = "CanEdit",
            .HeaderText = "Can Edit",
            .FillWeight = 15.0F,
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        })

        dgvFormsToAccess.Columns.Add(New DataGridViewCheckBoxColumn With {
            .Name = "CanDelete",
            .HeaderText = "Can Delete / Audit",
            .FillWeight = 15.0F,
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        })

        dgvFormsToAccess.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "FormClass", .Visible = False})
        dgvFormsToAccess.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "AllowView", .Visible = False})
        dgvFormsToAccess.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "AllowAdd", .Visible = False})
        dgvFormsToAccess.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "AllowEdit", .Visible = False})
        dgvFormsToAccess.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "AllowDelete", .Visible = False})

        AddHandler dgvFormsToAccess.CellValueChanged, AddressOf dgvFormsToAccess_CellValueChanged
        AddHandler dgvFormsToAccess.CurrentCellDirtyStateChanged, AddressOf dgvFormsToAccess_CurrentCellDirtyStateChanged
    End Sub

    Private Sub LoadAllAdminAccounts()
        Try
            Dim dt As DataTable = accountLogic.GetAllAdminAccounts()
            dgvAccounts.DataSource = dt
        Catch ex As Exception
            MsgBox("Error loading admin accounts: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub LoadFormsToAccessGrid()
        Try
            If allFormsData IsNot Nothing Then
                _suppressGridEvents = True
                Try
                    dgvFormsToAccess.Rows.Clear()
                    For Each row As DataRow In allFormsData.Rows
                        dgvFormsToAccess.Rows.Add(
                            row("FormID"),
                            row("FormName"),
                            False, False, False, False,
                            row("FormClass"),
                            CBool(row("AllowView")),
                            CBool(row("AllowAdd")),
                            CBool(row("AllowEdit")),
                            CBool(row("AllowDelete"))
                        )
                    Next
                Finally
                    _suppressGridEvents = False
                End Try
                ApplyRolePermissionRestrictions()
            End If
        Catch ex As Exception
            MsgBox("Error loading form permissions grid: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub BtnSearch_Click(sender As Object, e As EventArgs) Handles BtnSearch.Click
        Try
            Dim searchTerm As String = txtSearch.Text.Trim()
            If String.IsNullOrWhiteSpace(searchTerm) Then
                LoadAllAdminAccounts()
            Else
                Dim dt As DataTable = accountLogic.SearchAdminAccounts(searchTerm)
                dgvAccounts.DataSource = dt
            End If
        Catch ex As Exception
            MsgBox("Error searching accounts: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    ''' <summary>
    ''' Generate PictureBox Click Handler
    ''' </summary>
    Private Sub Generate_Click(sender As Object, e As EventArgs) Handles Generate.Click
        txtSecCode.Text = ManageAllAccountsLogic.GenerateSecurityKey()
    End Sub

    ' ── Captain section helpers ───────────────────────────────────────────────────

    ''' <summary>Shows or hides Captain (Yes/No) section based on current user authority and selected role.</summary>
    Private Sub UpdateCaptainSectionVisibility()
        Dim isTargetSuperAdmin As Boolean = (cbRole.SelectedItem IsNot Nothing AndAlso
                                             cbRole.SelectedItem.ToString() = "Super Admin")
        Dim showCaptain As Boolean = (LogInForm.IsBarangayCaptain AndAlso isTargetSuperAdmin)
        lblCaptain.Visible = showCaptain
        cbYes.Visible = showCaptain
        cbNo.Visible = showCaptain
        If Not isTargetSuperAdmin Then
            cbYes.Checked = False
            cbNo.Checked = False
        End If
    End Sub

    ''' <summary>Enforces module action capabilities, Super Admin lock, and Read-Only protection on dgvFormsToAccess.</summary>
    Private Sub ApplyRolePermissionRestrictions()
        _suppressGridEvents = True
        Try
            Dim isRoleSuperAdmin As Boolean = (cbRole.SelectedItem IsNot Nothing AndAlso cbRole.SelectedItem.ToString() = "Super Admin")

            For Each row As DataGridViewRow In dgvFormsToAccess.Rows
                If row.IsNewRow Then Continue For

                Dim allowView As Boolean = GetBooleanCellValue(row, "AllowView")
                Dim allowAdd As Boolean = GetBooleanCellValue(row, "AllowAdd")
                Dim allowEdit As Boolean = GetBooleanCellValue(row, "AllowEdit")
                Dim allowDelete As Boolean = GetBooleanCellValue(row, "AllowDelete")

                Dim checks As (ColName As String, Allowed As Boolean)() = {
                    ("CanView", allowView),
                    ("CanAdd", allowAdd),
                    ("CanEdit", allowEdit),
                    ("CanDelete", allowDelete)
                }

                For Each item In checks
                    Dim cell = row.Cells(item.ColName)
                    If Not item.Allowed Then
                        cell.Value = False
                        cell.ReadOnly = True
                        cell.Style.BackColor = Color.FromArgb(200, 200, 200)
                        cell.Style.SelectionBackColor = Color.FromArgb(180, 180, 180)
                    ElseIf isRoleSuperAdmin Then
                        cell.Value = True
                        cell.ReadOnly = True
                        cell.Style.BackColor = Color.FromArgb(220, 235, 220)
                        cell.Style.SelectionBackColor = Color.FromArgb(190, 215, 190)
                    ElseIf _isSelectedAccountReadOnly Then
                        cell.ReadOnly = True
                        cell.Style.BackColor = Color.FromArgb(225, 225, 225)
                        cell.Style.SelectionBackColor = Color.FromArgb(200, 200, 200)
                    Else
                        cell.ReadOnly = False
                        cell.Style.BackColor = Color.FromArgb(240, 240, 240)
                        cell.Style.SelectionBackColor = dgvFormsToAccess.DefaultCellStyle.SelectionBackColor
                    End If
                Next
            Next
        Finally
            _suppressGridEvents = False
        End Try
    End Sub

    ''' <summary>When role changes, toggle Captain section visibility and enforce role restrictions.</summary>
    Private Sub cbRole_SelectedIndexChanged(sender As Object, e As EventArgs)
        UpdateCaptainSectionVisibility()
        ApplyRolePermissionRestrictions()
    End Sub

    ''' <summary>cbYes and cbNo are mutually exclusive — acts like a RadioButton pair.</summary>
    Private Sub cbYes_CheckedChanged(sender As Object, e As EventArgs) Handles cbYes.CheckedChanged
        If cbYes.Checked Then cbNo.Checked = False
    End Sub

    Private Sub cbNo_CheckedChanged(sender As Object, e As EventArgs) Handles cbNo.CheckedChanged
        If cbNo.Checked Then cbYes.Checked = False
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim selectedRole As String = If(cbRole.SelectedItem Is Nothing, "", cbRole.SelectedItem.ToString())

        If Not LogInForm.IsBarangayCaptain AndAlso selectedRole.Equals("Super Admin", StringComparison.OrdinalIgnoreCase) Then
            MsgBox("Only the Barangay Captain can create Super Admin accounts.", MsgBoxStyle.Exclamation, "Access Denied")
            Return
        End If

        Dim validationError As String = accountLogic.ValidateAccountData(
            txtFname.Text,
            txtLname.Text,
            txtUname.Text,
            txtPass.Text,
            selectedRole,
            True
        )

        If Not String.IsNullOrEmpty(validationError) Then
            MsgBox(validationError, MsgBoxStyle.Information, "Validation")
            Return
        End If

        Dim secCode As String = If(String.IsNullOrWhiteSpace(txtSecCode.Text), ManageAllAccountsLogic.GenerateSecurityKey(), txtSecCode.Text.Trim())

        Dim selectedPermissions As List(Of ManageAllAccountsLogic.FormPermissionData) = GetSelectedPermissionsFromGrid()
        Dim isCaptain As Boolean = (cbRole.SelectedItem?.ToString() = "Super Admin" AndAlso cbYes.Checked)

        Try
            Dim newUserId As Integer = accountLogic.AddAdminAccount(
                txtFname.Text.Trim(),
                txtLname.Text.Trim(),
                txtUname.Text.Trim(),
                txtPass.Text,
                selectedRole,
                secCode,
                isCaptain
            )

            If newUserId > 0 Then
                accountLogic.AssignFormPermissionsToUser(newUserId, selectedPermissions, LogInForm.CurrentUserID)

                MsgBox("Account created successfully!" & vbCrLf & "Generated Security Key: " & secCode, MsgBoxStyle.Information, "Success")
                ClearForm()
                LoadAllAdminAccounts()
            Else
                MsgBox("Failed to create account. Username may already exist.", MsgBoxStyle.Exclamation, "Error")
            End If

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If selectedUserId = -1 Then
            MsgBox("Please select an account to edit.", MsgBoxStyle.Information, "Selection Required")
            Return
        End If

        If _isSelectedAccountReadOnly Then
            MsgBox("You do not have permission to edit this account.", MsgBoxStyle.Exclamation, "Access Denied")
            Return
        End If

        Dim selectedRole As String = If(cbRole.SelectedItem Is Nothing, "", cbRole.SelectedItem.ToString())

        Dim validationError As String = accountLogic.ValidateAccountData(
            txtFname.Text,
            txtLname.Text,
            txtUname.Text,
            txtPass.Text,
            selectedRole,
            False
        )

        If Not String.IsNullOrEmpty(validationError) Then
            MsgBox(validationError, MsgBoxStyle.Information, "Validation")
            Return
        End If

        ' Read IsActive state from DGV row checkbox cell
        Dim isActive As Boolean = True
        If dgvAccounts.SelectedRows.Count > 0 AndAlso dgvAccounts.SelectedRows(0).Cells("IsActive").Value IsNot Nothing AndAlso Not IsDBNull(dgvAccounts.SelectedRows(0).Cells("IsActive").Value) Then
            isActive = CBool(dgvAccounts.SelectedRows(0).Cells("IsActive").Value)
        End If

        Dim secCode As String = If(String.IsNullOrWhiteSpace(txtSecCode.Text), ManageAllAccountsLogic.GenerateSecurityKey(), txtSecCode.Text.Trim())
        Dim selectedPermissions As List(Of ManageAllAccountsLogic.FormPermissionData) = GetSelectedPermissionsFromGrid()
        Dim isCaptain As Boolean = (cbRole.SelectedItem?.ToString() = "Super Admin" AndAlso cbYes.Checked)

        Try
            If accountLogic.UpdateAdminAccount(
                selectedUserId,
                txtFname.Text.Trim(),
                txtLname.Text.Trim(),
                txtUname.Text.Trim(),
                txtPass.Text,
                selectedRole,
                secCode,
                isCaptain,
                isActive
            ) Then
                accountLogic.AssignFormPermissionsToUser(selectedUserId, selectedPermissions, LogInForm.CurrentUserID)

                MsgBox("Account updated successfully!", MsgBoxStyle.Information, "Success")
                ClearForm()
                LoadAllAdminAccounts()
            Else
                MsgBox("Failed to update account. Username may already exist.", MsgBoxStyle.Exclamation, "Error")
            End If

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub btnArchieve_Click(sender As Object, e As EventArgs) Handles btnArchieve.Click
        If selectedUserId = -1 OrElse dgvAccounts.SelectedRows.Count = 0 Then
            MsgBox("Please select an account first.", MsgBoxStyle.Information, "Selection Required")
            Return
        End If

        Dim selRow = dgvAccounts.SelectedRows(0)
        Dim selRole As String = If(selRow.Cells("Role").Value IsNot Nothing, selRow.Cells("Role").Value.ToString(), "")
        Dim selUname As String = If(selRow.Cells("Username").Value IsNot Nothing, selRow.Cells("Username").Value.ToString(), "")
        Dim selCap As Boolean = GetBooleanCellValue(selRow, "IsBarangayCaptain")

        If Not accountLogic.CanCurrentUserArchiveTarget(selectedUserId, selRole, selCap, selUname) Then
            MsgBox("You do not have permission to archive this account.", MsgBoxStyle.Exclamation, "Access Denied")
            Return
        End If

        Dim currentlyActive As Boolean = True
        If dgvAccounts.SelectedRows(0).Cells("IsActive").Value IsNot Nothing AndAlso Not IsDBNull(dgvAccounts.SelectedRows(0).Cells("IsActive").Value) Then
            currentlyActive = CBool(dgvAccounts.SelectedRows(0).Cells("IsActive").Value)
        End If

        If currentlyActive Then
            If MsgBox("Archive this account? The user will not be able to login.", MsgBoxStyle.Question Or MsgBoxStyle.YesNo, "Confirm Archive") = MsgBoxResult.Yes Then
                Try
                    If accountLogic.ArchiveAccount(selectedUserId) Then
                        MsgBox("Account archived successfully!", MsgBoxStyle.Information, "Success")
                        ClearForm()
                        LoadAllAdminAccounts()
                    Else
                        MsgBox("Failed to archive account.", MsgBoxStyle.Exclamation, "Error")
                    End If
                Catch ex As Exception
                    MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Error")
                End Try
            End If
        Else
            If MsgBox("Unarchive and reactivate this account?", MsgBoxStyle.Question Or MsgBoxStyle.YesNo, "Confirm Unarchive") = MsgBoxResult.Yes Then
                Try
                    Dim selectedRole As String = cbRole.SelectedItem?.ToString()
                    Dim secCode As String = If(String.IsNullOrWhiteSpace(txtSecCode.Text), ManageAllAccountsLogic.GenerateSecurityKey(), txtSecCode.Text.Trim())
                    Dim isCaptain As Boolean = (selectedRole = "Super Admin" AndAlso cbYes.Checked)

                    If accountLogic.UpdateAdminAccount(selectedUserId, txtFname.Text.Trim(), txtLname.Text.Trim(), txtUname.Text.Trim(), txtPass.Text, selectedRole, secCode, isCaptain, True) Then
                        MsgBox("Account unarchived and activated successfully!", MsgBoxStyle.Information, "Success")
                        ClearForm()
                        LoadAllAdminAccounts()
                    Else
                        MsgBox("Failed to unarchive account.", MsgBoxStyle.Exclamation, "Error")
                    End If
                Catch ex As Exception
                    MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Error")
                End Try
            End If
        End If
    End Sub

    Private Sub dgvAccounts_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Exit Sub

        dgvAccounts.ClearSelection()
        dgvAccounts.Rows(e.RowIndex).Selected = True
        LoadSelectedAccountData(dgvAccounts.Rows(e.RowIndex))
    End Sub

    Private Sub LoadSelectedAccountData(selectedRow As DataGridViewRow)
        selectedUserId = CInt(selectedRow.Cells("UserId").Value)

        Dim targetRole As String = If(selectedRow.Cells("Role").Value IsNot Nothing, selectedRow.Cells("Role").Value.ToString(), "")
        Dim targetUsername As String = If(selectedRow.Cells("Username").Value IsNot Nothing, selectedRow.Cells("Username").Value.ToString(), "")
        Dim isCaptain As Boolean = GetBooleanCellValue(selectedRow, "IsBarangayCaptain")

        Dim canModify As Boolean = accountLogic.CanCurrentUserModifyTarget(selectedUserId, targetRole, isCaptain, targetUsername)
        Dim canArchive As Boolean = accountLogic.CanCurrentUserArchiveTarget(selectedUserId, targetRole, isCaptain, targetUsername)
        _isSelectedAccountReadOnly = Not canModify

        txtFname.Text = selectedRow.Cells("FirstName").Value.ToString()
        txtLname.Text = selectedRow.Cells("LastName").Value.ToString()
        txtUname.Text = targetUsername
        cbRole.SelectedItem = targetRole

        If selectedRow.DataGridView.Columns.Contains("SecurityKey") AndAlso selectedRow.Cells("SecurityKey").Value IsNot Nothing Then
            txtSecCode.Text = selectedRow.Cells("SecurityKey").Value.ToString()
        Else
            txtSecCode.Clear()
        End If

        UpdateCaptainSectionVisibility()
        cbYes.Checked = isCaptain
        cbNo.Checked = Not isCaptain AndAlso cbRole.SelectedItem?.ToString() = "Super Admin"

        txtPass.Clear()

        ' Apply input/button read-only locks
        txtFname.ReadOnly = Not canModify
        txtLname.ReadOnly = Not canModify
        txtUname.ReadOnly = Not canModify
        txtPass.ReadOnly = Not canModify
        txtSecCode.ReadOnly = Not canModify
        Generate.Enabled = canModify
        cbRole.Enabled = canModify AndAlso LogInForm.IsBarangayCaptain
        cbYes.Enabled = canModify AndAlso LogInForm.IsBarangayCaptain
        cbNo.Enabled = canModify AndAlso LogInForm.IsBarangayCaptain

        LoadUserPermissionsToGrid(selectedUserId)

        isEditMode = True

        ' Disable btnAdd when an existing record is selected from DGV to prevent errors
        btnAdd.Enabled = False
        btnEdit.Enabled = canModify
        btnArchieve.Enabled = canArchive

        ' Update Archieve button text dynamically
        Dim accountIsActive As Boolean = True
        If selectedRow.Cells("IsActive").Value IsNot Nothing AndAlso Not IsDBNull(selectedRow.Cells("IsActive").Value) Then
            accountIsActive = CBool(selectedRow.Cells("IsActive").Value)
        End If
        btnArchieve.Text = If(accountIsActive, "Archive", "Unarchive")
    End Sub

    Private Function GetSelectedPermissionsFromGrid() As List(Of ManageAllAccountsLogic.FormPermissionData)
        Dim permissions As New List(Of ManageAllAccountsLogic.FormPermissionData)
        Dim isRoleSuperAdmin As Boolean = (cbRole.SelectedItem IsNot Nothing AndAlso cbRole.SelectedItem.ToString() = "Super Admin")

        dgvFormsToAccess.EndEdit()

        ' Super Admins automatically bypass UserPermissions; store clean empty list
        If isRoleSuperAdmin Then
            Return permissions
        End If

        For Each row As DataGridViewRow In dgvFormsToAccess.Rows
            If row.IsNewRow Then Continue For

            Dim allowView As Boolean = GetBooleanCellValue(row, "AllowView")
            Dim allowAdd As Boolean = GetBooleanCellValue(row, "AllowAdd")
            Dim allowEdit As Boolean = GetBooleanCellValue(row, "AllowEdit")
            Dim allowDelete As Boolean = GetBooleanCellValue(row, "AllowDelete")

            Dim canView As Boolean = allowView AndAlso GetBooleanCellValue(row, "CanView")
            Dim canAdd As Boolean = allowAdd AndAlso GetBooleanCellValue(row, "CanAdd")
            Dim canEdit As Boolean = allowEdit AndAlso GetBooleanCellValue(row, "CanEdit")
            Dim canDelete As Boolean = allowDelete AndAlso GetBooleanCellValue(row, "CanDelete")

            If canAdd OrElse canEdit OrElse canDelete Then
                canView = True
            End If

            If canView OrElse canAdd OrElse canEdit OrElse canDelete Then
                permissions.Add(New ManageAllAccountsLogic.FormPermissionData With {
                    .FormID = CInt(row.Cells("FormID").Value),
                    .CanView = canView,
                    .CanAdd = canAdd,
                    .CanEdit = canEdit,
                    .CanDelete = canDelete
                })
            End If
        Next

        Return permissions
    End Function

    Private Sub LoadUserPermissionsToGrid(userId As Integer)
        Try
            Dim savedPermissions As Dictionary(Of Integer, ManageAllAccountsLogic.FormPermissionData) =
                accountLogic.GetUserPermissionRows(userId)

            _suppressGridEvents = True
            Try
                For Each row As DataGridViewRow In dgvFormsToAccess.Rows
                    If row.IsNewRow Then Continue For

                    Dim formId As Integer = CInt(row.Cells("FormID").Value)

                    row.Cells("CanView").Value = False
                    row.Cells("CanAdd").Value = False
                    row.Cells("CanEdit").Value = False
                    row.Cells("CanDelete").Value = False

                    If savedPermissions.ContainsKey(formId) Then
                        Dim permission = savedPermissions(formId)

                        row.Cells("CanView").Value = permission.CanView AndAlso GetBooleanCellValue(row, "AllowView")
                        row.Cells("CanAdd").Value = permission.CanAdd AndAlso GetBooleanCellValue(row, "AllowAdd")
                        row.Cells("CanEdit").Value = permission.CanEdit AndAlso GetBooleanCellValue(row, "AllowEdit")
                        row.Cells("CanDelete").Value = permission.CanDelete AndAlso GetBooleanCellValue(row, "AllowDelete")
                    End If
                Next
            Finally
                _suppressGridEvents = False
            End Try

            ApplyRolePermissionRestrictions()

        Catch ex As Exception
            MsgBox("Error loading user permissions: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub ClearPermissionGrid()
        _suppressGridEvents = True
        Try
            For Each row As DataGridViewRow In dgvFormsToAccess.Rows
                If row.IsNewRow Then Continue For

                row.Cells("CanView").Value = False
                row.Cells("CanAdd").Value = False
                row.Cells("CanEdit").Value = False
                row.Cells("CanDelete").Value = False
            Next
        Finally
            _suppressGridEvents = False
        End Try
    End Sub

    Private Sub dgvFormsToAccess_CurrentCellDirtyStateChanged(sender As Object, e As EventArgs)
        If dgvFormsToAccess.IsCurrentCellDirty Then
            dgvFormsToAccess.CommitEdit(DataGridViewDataErrorContexts.Commit)
        End If
    End Sub

    Private Sub dgvFormsToAccess_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs)
        If _suppressGridEvents OrElse e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return

        Dim columnName As String = dgvFormsToAccess.Columns(e.ColumnIndex).Name
        Dim row As DataGridViewRow = dgvFormsToAccess.Rows(e.RowIndex)

        _suppressGridEvents = True
        Try
            If columnName = "CanAdd" OrElse columnName = "CanEdit" OrElse columnName = "CanDelete" Then
                If GetBooleanCellValue(row, columnName) AndAlso Not row.Cells("CanView").ReadOnly Then
                    row.Cells("CanView").Value = True
                End If
            End If

            If columnName = "CanView" AndAlso Not GetBooleanCellValue(row, "CanView") Then
                row.Cells("CanAdd").Value = False
                row.Cells("CanEdit").Value = False
                row.Cells("CanDelete").Value = False
            End If
        Finally
            _suppressGridEvents = False
        End Try
    End Sub

    Private Function GetBooleanCellValue(row As DataGridViewRow, columnName As String) As Boolean
        If row.Cells(columnName).Value Is Nothing OrElse IsDBNull(row.Cells(columnName).Value) Then
            Return False
        End If

        Return CBool(row.Cells(columnName).Value)
    End Function

    Private Sub ClearForm()
        txtFname.Clear()
        txtLname.Clear()
        txtUname.Clear()
        txtPass.Clear()
        txtSecCode.Clear()

        _isSelectedAccountReadOnly = False

        txtFname.ReadOnly = False
        txtLname.ReadOnly = False
        txtUname.ReadOnly = False
        txtPass.ReadOnly = False
        txtSecCode.ReadOnly = False
        Generate.Enabled = True

        If LogInForm.IsBarangayCaptain Then
            cbRole.Enabled = True
            cbYes.Enabled = True
            cbNo.Enabled = True
            If cbRole.Items.Count > 1 Then cbRole.SelectedIndex = 1
        Else
            If cbRole.Items.Count > 1 Then cbRole.SelectedIndex = 1
            cbRole.Enabled = False
        End If

        cbYes.Checked = False
        cbNo.Checked = False
        UpdateCaptainSectionVisibility()

        ClearPermissionGrid()
        ApplyRolePermissionRestrictions()

        selectedUserId = -1
        isEditMode = False

        btnAdd.Enabled = True
        btnEdit.Enabled = False
        btnArchieve.Enabled = False
        btnArchieve.Text = "Archive"
    End Sub

    Private Sub ApplyGradient(pnl As Control, startColorHex As String, endColorHex As String)
        Try
            Dim startColor = ColorTranslator.FromHtml(startColorHex)
            Dim endColor = ColorTranslator.FromHtml(endColorHex)

            AddHandler pnl.Paint,
                Sub(sender, e)
                    Using brush As New LinearGradientBrush(New Point(0, 0), New Point(pnl.Width, 0), startColor, endColor)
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

            ApplyButtonRoundedRegion(btn, radius)

            AddHandler btn.Resize,
                Sub(s, args)
                    ApplyButtonRoundedRegion(btn, radius)
                End Sub

        Catch ex As Exception
            Debug.WriteLine("RoundButtonCorners Error: " & ex.Message)
        End Try
    End Sub

    Private Sub ApplyButtonRoundedRegion(btn As Button, radius As Integer)
        Try
            If btn Is Nothing Then Return
            If btn.Width <= 0 OrElse btn.Height <= 0 Then Return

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

End Class
