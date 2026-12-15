Imports System.Data
Imports System.Drawing.Drawing2D

Public Class HouseholdEdit_Form

    Private ReadOnly householdEditLogic As New HouseholdEdit_Logic()
    Private ReadOnly streetLogic As New StreetNameLogic()
    Private responsiveManager As HouseholdEditResponsiveManager
    Private editingHouseholdId As Integer = -1
    Private householdData As HouseholdEdit_Logic.HouseholdAddressData = Nothing
    Private Const OTHERS_SENTINEL As String = "Others"

    Public Sub New(Optional householdId As Integer = -1)
        InitializeComponent()
        editingHouseholdId = householdId
    End Sub

    Private Sub HouseholdEdit_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ApplyGradient(FillPanel, "#EDFFE9", "#FFFFFF")

            RoundButtonCorners(BtnEditHousehold, 20)
            RoundButtonCorners(btnBack, 20)
            RoundButtonCorners(btnSearchHeads, 16)
            RoundButtonCorners(BtnSearchResident, 16)

            responsiveManager = New HouseholdEditResponsiveManager(Me)
            responsiveManager.Initialize()

            ConfigureResidentGrid(FamilyHeadsDGV)
            ConfigureResidentGrid(ResidentInHouseholdDGV)

            LoadStreetNamesComboBox()
            LoadHouseholdData()
            LoadFamilyHeads()
            LoadNonHeadResidents()

            BtnEditHousehold.Visible = LogInForm.CanEdit("HouseholdMain_Form")

        Catch ex As Exception
            MsgBox("Error loading household edit form: " & ex.Message, MsgBoxStyle.Critical, "Error")
            Debug.WriteLine("HouseholdEdit_Form_Load Error: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadStreetNamesComboBox()
        cbStreetName.Items.Clear()
        For Each street As String In streetLogic.GetActiveStreetNames()
            cbStreetName.Items.Add(street)
        Next
        cbStreetName.Items.Add(OTHERS_SENTINEL)
        cbStreetName.SelectedIndex = -1
        txtOtherStreetName.Clear()
        txtOtherStreetName.Enabled = False
        txtOtherStreetName.BackColor = Color.FromArgb(220, 220, 220)
    End Sub

    Private Sub cbStreetName_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbStreetName.SelectedIndexChanged
        Dim selected As String = If(cbStreetName.SelectedItem IsNot Nothing, cbStreetName.SelectedItem.ToString(), "")
        If selected.Equals(OTHERS_SENTINEL, StringComparison.OrdinalIgnoreCase) Then
            txtOtherStreetName.Enabled = True
            txtOtherStreetName.BackColor = Color.FromArgb(237, 237, 237)
            txtOtherStreetName.Focus()
        Else
            txtOtherStreetName.Enabled = False
            txtOtherStreetName.BackColor = Color.FromArgb(220, 220, 220)
            txtOtherStreetName.Clear()
        End If
    End Sub

    Private Sub LoadHouseholdData()
        Try
            If editingHouseholdId <= 0 Then
                MsgBox("Invalid household selected.", MsgBoxStyle.Critical, "Error")
                Return
            End If

            householdData = householdEditLogic.GetHouseholdById(editingHouseholdId)

            If householdData Is Nothing OrElse householdData.HouseholdID <= 0 Then
                MsgBox("Household not found.", MsgBoxStyle.Critical, "Error")
                Return
            End If

            Dim currentStreet As String = If(householdData.StreetName, "").Trim()
            Dim idx As Integer = -1
            For i As Integer = 0 To cbStreetName.Items.Count - 1
                If cbStreetName.Items(i).ToString().Equals(currentStreet, StringComparison.OrdinalIgnoreCase) Then
                    idx = i
                    Exit For
                End If
            Next

            If idx >= 0 Then
                cbStreetName.SelectedIndex = idx
            ElseIf Not String.IsNullOrEmpty(currentStreet) Then
                cbStreetName.SelectedItem = OTHERS_SENTINEL
                txtOtherStreetName.Enabled = True
                txtOtherStreetName.BackColor = Color.FromArgb(237, 237, 237)
                txtOtherStreetName.Text = currentStreet
            Else
                cbStreetName.SelectedIndex = -1
            End If

            txtHouseNumber.Text = householdData.HouseNumber
            txtBlockNumber.Text = householdData.BlockNumber
            txtLotNumber.Text = householdData.LotNumber
            txtPhaseNumber.Text = householdData.PhaseNumber
            txtAreaNumber.Text = householdData.AreaNumber

        Catch ex As Exception
            MsgBox("Error loading household data: " & ex.Message, MsgBoxStyle.Critical, "Error")
            Debug.WriteLine("LoadHouseholdData Error: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadFamilyHeads()
        Try
            If editingHouseholdId <= 0 Then Return
            FamilyHeadsDGV.DataSource = householdEditLogic.GetFamilyHeadsByHousehold(
                editingHouseholdId,
                txtSearchFamilyHeads.Text.Trim())
            FormatResidentGridColumns(FamilyHeadsDGV)
        Catch ex As Exception
            MsgBox("Error loading family heads: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub LoadNonHeadResidents()
        Try
            If editingHouseholdId <= 0 Then Return
            ResidentInHouseholdDGV.DataSource = householdEditLogic.GetNonHeadResidentsByHousehold(
                editingHouseholdId,
                TxtSearchResidents.Text.Trim())
            FormatResidentGridColumns(ResidentInHouseholdDGV)
        Catch ex As Exception
            MsgBox("Error loading residents: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub ConfigureResidentGrid(dgv As DataGridView)
        dgv.AutoGenerateColumns = True
        dgv.AllowUserToAddRows = False
        dgv.AllowUserToDeleteRows = False
        dgv.AllowUserToResizeRows = False
        dgv.RowHeadersVisible = False
        dgv.ReadOnly = True
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgv.MultiSelect = False
        dgv.EnableHeadersVisualStyles = False
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        dgv.BackgroundColor = Color.FromArgb(220, 220, 220)
        dgv.GridColor = Color.FromArgb(180, 180, 180)
        dgv.ColumnHeadersHeight = 35
        dgv.RowTemplate.Height = 30

        dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(60, 137, 66)
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgv.ColumnHeadersDefaultCellStyle.Font = New Font("Arial", 10, FontStyle.Bold)
        dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        dgv.DefaultCellStyle.Font = New Font("Arial", 10, FontStyle.Regular)
        dgv.DefaultCellStyle.ForeColor = Color.Black
        dgv.DefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240)
        dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(100, 200, 120)
        dgv.DefaultCellStyle.SelectionForeColor = Color.Black
        dgv.DefaultCellStyle.Padding = New Padding(4)

        dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(225, 225, 225)
        dgv.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black
    End Sub

    Private Sub FormatResidentGridColumns(dgv As DataGridView)
        If dgv.Columns.Contains("ResidentId") Then
            dgv.Columns("ResidentId").Visible = False
        End If
        SetColumnHeader(dgv, "FullName", "Full Name", 180)
        SetColumnHeader(dgv, "FirstName", "First Name", 120)
        SetColumnHeader(dgv, "MiddleName", "Middle Name", 120)
        SetColumnHeader(dgv, "LastName", "Last Name", 120)
        SetColumnHeader(dgv, "Sex", "Sex", 70)
        SetColumnHeader(dgv, "CivilStatus", "Civil Status", 100)
        SetColumnHeader(dgv, "ContactNumber", "Contact Number", 130)
    End Sub

    Private Sub SetColumnHeader(dgv As DataGridView, columnName As String, headerText As String, width As Integer)
        If dgv.Columns.Contains(columnName) Then
            dgv.Columns(columnName).HeaderText = headerText
            dgv.Columns(columnName).Width = width
        End If
    End Sub

    Private Sub btnSearchHeads_Click(sender As Object, e As EventArgs) Handles btnSearchHeads.Click
        LoadFamilyHeads()
    End Sub

    Private Sub BtnSearchResident_Click(sender As Object, e As EventArgs) Handles BtnSearchResident.Click
        LoadNonHeadResidents()
    End Sub

    Private Sub txtSearchFamilyHeads_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearchFamilyHeads.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            LoadFamilyHeads()
        End If
    End Sub

    Private Sub TxtSearchResidents_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtSearchResidents.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            LoadNonHeadResidents()
        End If
    End Sub

    Private Function GetSelectedStreetName() As String
        If cbStreetName.SelectedItem Is Nothing Then Return ""
        Dim selected As String = cbStreetName.SelectedItem.ToString().Trim()
        If selected.Equals(OTHERS_SENTINEL, StringComparison.OrdinalIgnoreCase) Then
            Return txtOtherStreetName.Text.Trim()
        End If
        Return selected
    End Function

    Private Sub BtnEditHousehold_Click(sender As Object, e As EventArgs) Handles BtnEditHousehold.Click
        Try
            If Not LogInForm.CanEdit("HouseholdMain_Form") Then
                MsgBox("You do not have permission to edit households.", MsgBoxStyle.Exclamation, "Access Denied")
                Return
            End If

            If householdData Is Nothing OrElse householdData.AddressID <= 0 Then
                MsgBox("No valid household address was loaded.", MsgBoxStyle.Exclamation, "Error")
                Return
            End If

            Dim selectedCombo As String = If(cbStreetName.SelectedItem IsNot Nothing, cbStreetName.SelectedItem.ToString(), "")
            If String.IsNullOrWhiteSpace(selectedCombo) Then
                MsgBox("Please select a Street Name.", MsgBoxStyle.Exclamation, "Validation")
                cbStreetName.Focus()
                Return
            End If
            If selectedCombo.Equals(OTHERS_SENTINEL, StringComparison.OrdinalIgnoreCase) AndAlso String.IsNullOrWhiteSpace(txtOtherStreetName.Text) Then
                MsgBox("Please specify the Street Name in the 'Others' text box.", MsgBoxStyle.Exclamation, "Validation")
                txtOtherStreetName.Focus()
                Return
            End If

            FamilyHeadsDGV.EndEdit()
            ResidentInHouseholdDGV.EndEdit()

            Dim updatedData As New HouseholdEdit_Logic.HouseholdAddressData With {
                .HouseholdID = editingHouseholdId,
                .AddressID = householdData.AddressID,
                .StreetName = GetSelectedStreetName(),
                .HouseNumber = txtHouseNumber.Text.Trim(),
                .BlockNumber = txtBlockNumber.Text.Trim(),
                .LotNumber = txtLotNumber.Text.Trim(),
                .PhaseNumber = txtPhaseNumber.Text.Trim(),
                .AreaNumber = txtAreaNumber.Text.Trim()
            }

            Dim result As HouseholdEdit_Logic.HouseholdEditResult = householdEditLogic.UpdateAddress(updatedData)

            If result.IsSuccess Then
                MsgBox(result.Message, MsgBoxStyle.Information, "Success")
                NavigateBackToHouseholdMain()
            Else
                MsgBox(result.Message, MsgBoxStyle.Exclamation, "Error")
            End If

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Error")
            Debug.WriteLine("BtnEditHousehold_Click Error: " & ex.Message)
        End Try
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        NavigateBackToHouseholdMain()
    End Sub

    Private Sub NavigateBackToHouseholdMain()
        Try
            If Dashboard_Layout.CurrentInstance IsNot Nothing Then
                Dim householdMainForm As New HouseholdMain_Form()
                Dashboard_Layout.CurrentInstance.LoadContentPanel(householdMainForm)
            End If
        Catch ex As Exception
            MsgBox("Error loading household main form: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub ApplyGradient(pnl As Control, startColorHex As String, endColorHex As String)
        Try
            Dim startColor = ColorTranslator.FromHtml(startColorHex)
            Dim endColor = ColorTranslator.FromHtml(endColorHex)
            AddHandler pnl.Paint,
                Sub(s, ev)
                    Using brush As New LinearGradientBrush(
                        New Point(0, 0), New Point(Math.Max(1, pnl.Width), 0), startColor, endColor)
                        ev.Graphics.FillRectangle(brush, pnl.ClientRectangle)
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
            AddHandler btn.Resize, Sub(s, ev) ApplyButtonRoundedRegion(btn, radius)
        Catch ex As Exception
            Debug.WriteLine("RoundButtonCorners Error: " & ex.Message)
        End Try
    End Sub

    Private Sub ApplyButtonRoundedRegion(btn As Button, radius As Integer)
        Try
            If btn Is Nothing OrElse btn.Width <= 0 OrElse btn.Height <= 0 Then Return
            Dim safeRadius As Integer = Math.Min(radius, Math.Min(btn.Width, btn.Height))
            Using p As New GraphicsPath()
                p.AddArc(0, 0, safeRadius, safeRadius, 180, 90)
                p.AddArc(btn.Width - safeRadius, 0, safeRadius, safeRadius, 270, 90)
                p.AddArc(btn.Width - safeRadius, btn.Height - safeRadius, safeRadius, safeRadius, 0, 90)
                p.AddArc(0, btn.Height - safeRadius, safeRadius, safeRadius, 90, 90)
                p.CloseFigure()
                btn.Region = New Region(p)
            End Using
        Catch ex As Exception
            Debug.WriteLine("ApplyButtonRoundedRegion Error: " & ex.Message)
        End Try
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        Try
            If responsiveManager IsNot Nothing Then responsiveManager.Cleanup()
        Catch ex As Exception
            Debug.WriteLine("OnFormClosing Cleanup Error: " & ex.Message)
        End Try
        MyBase.OnFormClosing(e)
    End Sub

End Class
