Public Class HouseholdViewFamily_Form
    Private viewingHouseholdId As Integer = -1
    Private selectedFamilyId As Integer = -1
    Private selectedMemberId As Integer = -1
    Private selectedMemberName As String = ""
    Private _showMovedOut As Boolean = False
    Private responsiveManager As HouseholdViewFamilyResponsiveManager
    Private familyLogic As New HouseholdViewFamilyLogic()

    Public Sub New(Optional householdId As Integer = -1)
        InitializeComponent()
        viewingHouseholdId = householdId
    End Sub

    Private Sub HouseholdViewFamily_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            UIUtilities.ApplyGradient(FillPanel, "#EDFFE9", "#FFFFFF")

            UIUtilities.RoundButtonCorners(btnEditFamily, 20)
            UIUtilities.RoundButtonCorners(btnBack, 20)
            UIUtilities.RoundButtonCorners(btnShowMovedOut, 14)

            responsiveManager = New HouseholdViewFamilyResponsiveManager(Me)
            responsiveManager.Initialize()

            ConfigureFamilyHeadsGrid()
            ConfigureFamilyMembersGrid()
            ConfigureMemberAyudasGrid()

            DisplayHouseholdInfo(viewingHouseholdId)
            LoadFamiliesForHousehold()

            ApplyPermissions()

        Catch ex As Exception
            MsgBox("Error loading view family form: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub ApplyPermissions()
        btnEditFamily.Visible = LogInForm.CanEdit("HouseholdViewFamily_Form")
    End Sub

    Private Sub DisplayHouseholdInfo(householdId As Integer)
        Dim info = familyLogic.GetHouseholdInfo(householdId)
        If info Is Nothing Then
            lblStreetValue.Text = "Street / Subdivision: (Select a family to view household details)"
            lblAddressDetailsValue.Text = "House #: -    |    Block #: -    |    Lot #: -    |    Phase #: -    |    Area #: -"
            Return
        End If

        Dim streetDisp As String = If(String.IsNullOrWhiteSpace(info.StreetName), "-", info.StreetName)
        Dim houseDisp As String = If(String.IsNullOrWhiteSpace(info.HouseNumber), "-", info.HouseNumber)
        Dim blockDisp As String = If(String.IsNullOrWhiteSpace(info.BlockNumber), "-", info.BlockNumber)
        Dim lotDisp As String = If(String.IsNullOrWhiteSpace(info.LotNumber), "-", info.LotNumber)
        Dim phaseDisp As String = If(String.IsNullOrWhiteSpace(info.PhaseNumber), "-", info.PhaseNumber)
        Dim areaDisp As String = If(String.IsNullOrWhiteSpace(info.AreaNumber), "-", info.AreaNumber)

        lblStreetValue.Text = $"Street / Subdivision: {streetDisp}"
        lblAddressDetailsValue.Text =
            $"House #: {houseDisp}    |    Block #: {blockDisp}    |    Lot #: {lotDisp}    |    Phase #: {phaseDisp}    |    Area #: {areaDisp}"
    End Sub

    Private Sub ApplyStandardGridStyle(dgv As DataGridView)
        dgv.AutoGenerateColumns = False
        dgv.Columns.Clear()
        dgv.AllowUserToAddRows = False
        dgv.AllowUserToDeleteRows = False
        dgv.AllowUserToResizeRows = False
        dgv.RowHeadersVisible = False
        dgv.ReadOnly = True
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgv.MultiSelect = False
        dgv.EnableHeadersVisualStyles = False
        dgv.BackgroundColor = Color.FromArgb(220, 220, 220)
        dgv.GridColor = Color.FromArgb(180, 180, 180)
        dgv.ColumnHeadersHeight = 35
        dgv.RowTemplate.Height = 32
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(60, 137, 66)
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgv.ColumnHeadersDefaultCellStyle.Font = New Font("Arial", 11, FontStyle.Bold)
        dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        dgv.DefaultCellStyle.Font = New Font("Arial", 10, FontStyle.Regular)
        dgv.DefaultCellStyle.ForeColor = Color.Black
        dgv.DefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240)
        dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(100, 200, 120)
        dgv.DefaultCellStyle.SelectionForeColor = Color.Black
        dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(225, 225, 225)
    End Sub

    Private Sub ConfigureFamilyHeadsGrid()
        ApplyStandardGridStyle(dgvFamilyHeads)

        ' Primary keys kept hidden for internal selection/edit logic
        dgvFamilyHeads.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "FamilyId",
            .HeaderText = "Family ID",
            .DataPropertyName = "FamilyId",
            .Visible = False
        })

        dgvFamilyHeads.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "ResidentId",
            .HeaderText = "Resident ID",
            .DataPropertyName = "ResidentId",
            .Visible = False
        })

        dgvFamilyHeads.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "HouseholdId",
            .HeaderText = "Household ID",
            .DataPropertyName = "HouseholdId",
            .Visible = False
        })

        dgvFamilyHeads.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "FamilyName",
            .HeaderText = "Family Name",
            .DataPropertyName = "FamilyName",
            .FillWeight = 35
        })

        dgvFamilyHeads.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "FamilyHead",
            .HeaderText = "Family Head",
            .DataPropertyName = "FamilyHead",
            .FillWeight = 45
        })

        dgvFamilyHeads.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "TotalFamilyMembers",
            .HeaderText = "Total Members",
            .DataPropertyName = "TotalFamilyMembers",
            .FillWeight = 20
        })

        AddHandler dgvFamilyHeads.SelectionChanged, AddressOf dgvFamilyHeads_SelectionChanged
        AddHandler dgvFamilyHeads.CellDoubleClick, AddressOf dgvFamilyHeads_CellDoubleClick
    End Sub

    Private Sub ConfigureFamilyMembersGrid()
        ApplyStandardGridStyle(dgvFamilyMembers)

        dgvFamilyMembers.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "ResidentId",
            .HeaderText = "Resident ID",
            .DataPropertyName = "ResidentId",
            .Visible = False
        })

        dgvFamilyMembers.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "IsMovedOut",
            .HeaderText = "IsMovedOut",
            .DataPropertyName = "IsMovedOut",
            .Visible = False
        })

        dgvFamilyMembers.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "FullName",
            .HeaderText = "Full Name (LN, FN MN)",
            .DataPropertyName = "FullName",
            .FillWeight = 36
        })

        Dim colMemBday As New DataGridViewTextBoxColumn With {
            .Name = "DateOfBirth",
            .HeaderText = "Birthday",
            .DataPropertyName = "DateOfBirth",
            .FillWeight = 18
        }
        colMemBday.DefaultCellStyle.Format = "MMM dd, yyyy"
        dgvFamilyMembers.Columns.Add(colMemBday)

        dgvFamilyMembers.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "Position",
            .HeaderText = "Position",
            .DataPropertyName = "Position",
            .FillWeight = 24
        })

        dgvFamilyMembers.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "ResidentStatus",
            .HeaderText = "Status",
            .DataPropertyName = "ResidentStatus",
            .FillWeight = 22
        })

        AddHandler dgvFamilyMembers.SelectionChanged, AddressOf dgvFamilyMembers_SelectionChanged
        AddHandler dgvFamilyMembers.CellFormatting, AddressOf dgvFamilyMembers_CellFormatting
    End Sub

    Private Sub ConfigureMemberAyudasGrid()
        ApplyStandardGridStyle(dgvMemberAyudas)

        dgvMemberAyudas.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "ProgramTitle",
            .HeaderText = "Ayuda Claimed",
            .DataPropertyName = "ProgramTitle",
            .FillWeight = 38
        })

        dgvMemberAyudas.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "AssistanceType",
            .HeaderText = "Assistance Type",
            .DataPropertyName = "AssistanceType",
            .FillWeight = 27
        })

        dgvMemberAyudas.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "DateClaimed",
            .HeaderText = "When Claimed",
            .DataPropertyName = "DateClaimed",
            .FillWeight = 22
        })

        dgvMemberAyudas.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "Quantity",
            .HeaderText = "Qty",
            .DataPropertyName = "Quantity",
            .FillWeight = 13
        })
    End Sub

    Private Sub LoadFamiliesForHousehold()
        Try
            Dim dataTable As DataTable = familyLogic.GetFamilyHeads(viewingHouseholdId)
            dgvFamilyHeads.DataSource = dataTable
            selectedFamilyId = -1
            dgvFamilyMembers.DataSource = Nothing
            dgvMemberAyudas.DataSource = Nothing

            If dgvFamilyHeads.Rows.Count > 0 Then
                dgvFamilyHeads.Rows(0).Selected = True
            End If
        Catch ex As Exception
            MsgBox("Error loading family heads: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub dgvFamilyHeads_SelectionChanged(sender As Object, e As EventArgs)
        Try
            If dgvFamilyHeads.SelectedRows.Count = 0 Then
                selectedFamilyId = -1
                lblFamilyMembers.Text = "Family Members (Select a family above)"
                dgvFamilyMembers.DataSource = Nothing
                selectedMemberId = -1
                selectedMemberName = ""
                dgvMemberAyudas.DataSource = Nothing
                lblMemberAyudas.Text = "Ayuda Claimed History (Select a member)"
                Return
            End If

            Dim row = dgvFamilyHeads.SelectedRows(0)
            selectedFamilyId = CInt(row.Cells("FamilyId").Value)
            Dim familyName As String = If(row.Cells("FamilyName").Value?.ToString(), "")
            lblFamilyMembers.Text = $"Family Members — {familyName} Family"

            ' If opened globally without a specific household filter, show this family's household info
            If viewingHouseholdId <= 0 AndAlso row.Cells("HouseholdId").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("HouseholdId").Value) Then
                Dim rowHhId As Integer = Convert.ToInt32(row.Cells("HouseholdId").Value)
                If rowHhId > 0 Then DisplayHouseholdInfo(rowHhId)
            End If

            LoadMembersForSelectedFamily()
        Catch ex As Exception
            selectedFamilyId = -1
            Debug.WriteLine("dgvFamilyHeads_SelectionChanged Error: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadMembersForSelectedFamily()
        selectedMemberId = -1
        selectedMemberName = ""
        txtSearchAyuda.Clear()
        dgvMemberAyudas.DataSource = Nothing
        lblMemberAyudas.Text = "Ayuda Claimed History (Select a member)"

        If selectedFamilyId <= 0 Then
            dgvFamilyMembers.DataSource = Nothing
            btnShowMovedOut.Text = "Show Moved-Out Relatives (0)"
            Return
        End If

        Dim movedCount As Integer = familyLogic.GetMovedOutRelativesCount(selectedFamilyId)
        btnShowMovedOut.Text = If(_showMovedOut, $"Hide Moved-Out Relatives ({movedCount})", $"Show Moved-Out Relatives ({movedCount})")
        If _showMovedOut Then
            btnShowMovedOut.BackColor = Color.FromArgb(0, 137, 123)
            btnShowMovedOut.ForeColor = Color.White
            btnShowMovedOut.FlatAppearance.BorderSize = 0
        Else
            btnShowMovedOut.BackColor = Color.White
            btnShowMovedOut.ForeColor = Color.FromArgb(55, 65, 81)
            btnShowMovedOut.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219)
            btnShowMovedOut.FlatAppearance.BorderSize = 1
        End If

        dgvFamilyMembers.DataSource = familyLogic.GetFamilyMembersByFamilyId(selectedFamilyId, _showMovedOut)
        If dgvFamilyMembers.Rows.Count > 0 Then
            dgvFamilyMembers.Rows(0).Selected = True
        End If
    End Sub

    Private Sub btnShowMovedOut_Click(sender As Object, e As EventArgs) Handles btnShowMovedOut.Click
        _showMovedOut = Not _showMovedOut
        LoadMembersForSelectedFamily()
    End Sub

    Private Sub dgvFamilyMembers_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
        Try
            If e.RowIndex < 0 Then Return
            Dim row = dgvFamilyMembers.Rows(e.RowIndex)
            Dim movedVal = row.Cells("IsMovedOut").Value
            Dim isMoved As Boolean = (movedVal IsNot Nothing AndAlso Not IsDBNull(movedVal) AndAlso Convert.ToInt32(movedVal) = 1)
            Dim st As String = If(row.Cells("ResidentStatus").Value?.ToString(), "")
            If isMoved Then
                row.DefaultCellStyle.BackColor = Color.FromArgb(238, 242, 247)
                row.DefaultCellStyle.ForeColor = Color.FromArgb(90, 100, 115)
            ElseIf st.Equals("Deceased", StringComparison.OrdinalIgnoreCase) Then
                row.DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226)
                row.DefaultCellStyle.ForeColor = Color.FromArgb(153, 27, 27)
            ElseIf st.Equals("Inactive", StringComparison.OrdinalIgnoreCase) Then
                row.DefaultCellStyle.BackColor = Color.FromArgb(254, 243, 199)
                row.DefaultCellStyle.ForeColor = Color.FromArgb(146, 64, 14)
            End If
        Catch
        End Try
    End Sub

    Private Sub dgvFamilyMembers_SelectionChanged(sender As Object, e As EventArgs)
        Try
            If dgvFamilyMembers.SelectedRows.Count = 0 Then
                selectedMemberId = -1
                selectedMemberName = ""
                lblMemberAyudas.Text = "Ayuda Claimed History (Select a member)"
                dgvMemberAyudas.DataSource = Nothing
                Return
            End If

            Dim row = dgvFamilyMembers.SelectedRows(0)
            selectedMemberId = CInt(row.Cells("ResidentId").Value)
            Dim lName As String = If(row.Cells("LastName").Value?.ToString(), "")
            Dim fName As String = If(row.Cells("FirstName").Value?.ToString(), "")
            Dim mName As String = If(row.Cells("MiddleName").Value?.ToString(), "")
            selectedMemberName = StreetNameLogic.FormatResidentName(lName, fName, mName)

            LoadAyudasForSelectedMember()
        Catch ex As Exception
            selectedMemberId = -1
            Debug.WriteLine("dgvFamilyMembers_SelectionChanged Error: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadAyudasForSelectedMember()
        If selectedMemberId <= 0 Then
            dgvMemberAyudas.DataSource = Nothing
            Return
        End If

        lblMemberAyudas.Text = $"Ayuda Claimed — {selectedMemberName}"
        dgvMemberAyudas.DataSource = familyLogic.GetResidentAyudaHistory(selectedMemberId, txtSearchAyuda.Text.Trim())
    End Sub

    Private Sub txtSearchAyuda_TextChanged(sender As Object, e As EventArgs) Handles txtSearchAyuda.TextChanged
        If selectedMemberId > 0 Then
            dgvMemberAyudas.DataSource = familyLogic.GetResidentAyudaHistory(selectedMemberId, txtSearchAyuda.Text.Trim())
        End If
    End Sub

    Private Sub dgvFamilyHeads_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return
        If Not LogInForm.CanEdit("HouseholdViewFamily_Form") Then Return

        dgvFamilyHeads.ClearSelection()
        dgvFamilyHeads.Rows(e.RowIndex).Selected = True
        selectedFamilyId = CInt(dgvFamilyHeads.Rows(e.RowIndex).Cells("FamilyId").Value)

        OpenEditFamilyForm()
    End Sub

    Private Sub btnEditFamily_Click(sender As Object, e As EventArgs) Handles btnEditFamily.Click
        OpenEditFamilyForm()
    End Sub

    Private Sub OpenEditFamilyForm()
        Try
            If selectedFamilyId <= 0 Then
                MsgBox("Please select a family head first.", MsgBoxStyle.Information, "Selection Required")
                Return
            End If

            If Dashboard_Layout.CurrentInstance IsNot Nothing Then
                Dim householdEditFamilyForm As New HouseholdEditFamily_Form(selectedFamilyId)
                Dashboard_Layout.CurrentInstance.LoadContentPanel(householdEditFamilyForm)
            Else
                MsgBox("Error: Dashboard not initialized.", MsgBoxStyle.Critical, "Error")
            End If

        Catch ex As Exception
            MsgBox("Error loading edit family form: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Try
            If Dashboard_Layout.CurrentInstance IsNot Nothing Then
                Dim householdMainForm As New HouseholdMain_Form()
                Dashboard_Layout.CurrentInstance.LoadContentPanel(householdMainForm)
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        If responsiveManager IsNot Nothing Then
            responsiveManager.Cleanup()
        End If

        MyBase.OnFormClosing(e)
    End Sub
End Class
