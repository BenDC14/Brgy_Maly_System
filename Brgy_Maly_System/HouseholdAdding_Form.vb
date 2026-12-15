Imports System.Drawing.Drawing2D

Public Class HouseholdAdding_Form
    ' === Service Layer (Business Logic) ===
    Private ReadOnly householdLogic As New HouseholdAddingLogic()
    Private ReadOnly streetLogic As New StreetNameLogic()

    ' === Responsive Manager Instance ===
    Private responsiveManager As HouseholdAddingResponsiveManager

    Private Const OTHERS_SENTINEL As String = "Others"

    Private Sub HouseholdAdding_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyGradient(FillPanel, "#EDFFE9", "#FFFFFF")
        RoundButtonCorners(BtnAddNewHousehold, 20)

        responsiveManager = New HouseholdAddingResponsiveManager(Me)
        responsiveManager.Initialize()

        LoadStreetNamesComboBox()
        BtnAddNewHousehold.Visible = LogInForm.CanAdd("HouseholdMain_Form")
        cbStreetName.Focus()
    End Sub

    Private Sub LoadStreetNamesComboBox()
        Try
            cbStreetName.Items.Clear()
            For Each street As String In streetLogic.GetActiveStreetNames()
                cbStreetName.Items.Add(street)
            Next
            cbStreetName.Items.Add(OTHERS_SENTINEL)
            cbStreetName.SelectedIndex = -1

            txtOtherStreetName.Clear()
            txtOtherStreetName.Enabled = False
            txtOtherStreetName.BackColor = Color.FromArgb(220, 220, 220)
        Catch ex As Exception
            MsgBox("Error loading street names: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub cbStreetName_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbStreetName.SelectedIndexChanged
        Dim selected As String = If(cbStreetName.SelectedItem IsNot Nothing, cbStreetName.SelectedItem.ToString(), "")
        If selected.Equals(OTHERS_SENTINEL, StringComparison.OrdinalIgnoreCase) Then
            txtOtherStreetName.Enabled = True
            txtOtherStreetName.BackColor = Color.FromArgb(237, 237, 237)
            txtOtherStreetName.Clear()
            txtOtherStreetName.Focus()
        Else
            txtOtherStreetName.Enabled = False
            txtOtherStreetName.BackColor = Color.FromArgb(220, 220, 220)
            txtOtherStreetName.Clear()
        End If
    End Sub

    Private Sub ApplyGradient(pnl As Control, ByVal startColorHex As String, ByVal endColorHex As String)
        Dim startColor = ColorTranslator.FromHtml(startColorHex)
        Dim endColor = ColorTranslator.FromHtml(endColorHex)

        Dim brush As New LinearGradientBrush(
            New Point(0, 0),
            New Point(Math.Max(1, pnl.Width), 0),
            startColor,
            endColor
        )

        Dim panelLocal = pnl
        AddHandler panelLocal.Paint, Sub(sender, e)
                                         e.Graphics.FillRectangle(brush, panelLocal.ClientRectangle)
                                     End Sub
    End Sub

    Private Sub RoundButtonCorners(ByRef btn As Button, ByVal radius As Integer)
        Dim p As New GraphicsPath()
        p.AddArc(0, 0, radius, radius, 180, 90)
        p.AddArc(btn.Width - radius, 0, radius, radius, 270, 90)
        p.AddArc(btn.Width - radius, btn.Height - radius, radius, radius, 0, 90)
        p.AddArc(0, btn.Height - radius, radius, radius, 90, 90)
        p.CloseFigure()
        btn.Region = New Region(p)

        Dim btnLocal = btn
        AddHandler btn.Resize, Sub(s, args)
                                   Dim newPath As New GraphicsPath()
                                   newPath.AddArc(0, 0, radius, radius, 180, 90)
                                   newPath.AddArc(btnLocal.Width - radius, 0, radius, radius, 270, 90)
                                   newPath.AddArc(btnLocal.Width - radius, btnLocal.Height - radius, radius, radius, 0, 90)
                                   newPath.AddArc(0, btnLocal.Height - radius, radius, radius, 90, 90)
                                   newPath.CloseFigure()
                                   btnLocal.Region = New Region(newPath)
                               End Sub
    End Sub

    Private Function GetSelectedStreetName() As String
        If cbStreetName.SelectedItem Is Nothing Then Return ""
        Dim selected As String = cbStreetName.SelectedItem.ToString().Trim()
        If selected.Equals(OTHERS_SENTINEL, StringComparison.OrdinalIgnoreCase) Then
            Return txtOtherStreetName.Text.Trim()
        End If
        Return selected
    End Function

    Private Function GetFormData() As HouseholdAddingLogic.HouseholdAddressData
        Return New HouseholdAddingLogic.HouseholdAddressData With {
            .StreetName = GetSelectedStreetName(),
            .HouseNumber = txtHouseNumber.Text.Trim(),
            .BlockNumber = txtBlockNumber.Text.Trim(),
            .LotNumber = txtLotNumber.Text.Trim(),
            .PhaseNumber = txtPhaseNumber.Text.Trim(),
            .AreaNumber = txtAreaNumber.Text.Trim()
        }
    End Function

    Private Sub ClearAllFields()
        cbStreetName.SelectedIndex = -1
        txtOtherStreetName.Clear()
        txtOtherStreetName.Enabled = False
        txtOtherStreetName.BackColor = Color.FromArgb(220, 220, 220)
        txtHouseNumber.Clear()
        txtBlockNumber.Clear()
        txtLotNumber.Clear()
        txtPhaseNumber.Clear()
        txtAreaNumber.Clear()
    End Sub

    Private Sub BtnAddNewHousehold_Click(sender As Object, e As EventArgs) Handles BtnAddNewHousehold.Click
        Try
            If Not LogInForm.CanAdd("HouseholdMain_Form") Then
                MsgBox("You do not have permission to add households.", MsgBoxStyle.Exclamation, "Access Denied")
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

            Dim formData As HouseholdAddingLogic.HouseholdAddressData = GetFormData()
            Dim result As HouseholdAddingLogic.HouseholdResult = householdLogic.AddHouseholdWithAddress(formData)

            If result.IsSuccess Then
                MsgBox(result.Message & vbCrLf & "Household ID: " & result.HouseholdId, MsgBoxStyle.Information, "Success")
                ClearAllFields()

                If Dashboard_Layout.CurrentInstance IsNot Nothing Then
                    Dim householdMainForm As New HouseholdMain_Form()
                    Dashboard_Layout.CurrentInstance.LoadContentPanel(householdMainForm)
                End If
            Else
                MsgBox(result.Message, MsgBoxStyle.Exclamation, "Error")
                cbStreetName.Focus()
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Error")
            Debug.WriteLine("BtnAddNewHousehold_Click Error: " & ex.Message)
        End Try
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        If responsiveManager IsNot Nothing Then
            responsiveManager.Cleanup()
        End If
        MyBase.OnFormClosing(e)
    End Sub
End Class
