Imports System.Drawing.Drawing2D

Public Class AddNewStreetName_Form

    Private ReadOnly _logic As New StreetNameLogic()
    Private _editingStreetId As Integer = -1
    Private _suppressEvents As Boolean = False
    Private _responsiveManager As AddNewStreetNameResponsiveManager

    Private Const ADD_NEW_SENTINEL As String = "[Add New Street Name]"

    Public Sub New()
        InitializeComponent()
        Me.DoubleBuffered = True
    End Sub

    Private Sub AddNewStreetName_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _responsiveManager = New AddNewStreetNameResponsiveManager(Me)
        _responsiveManager.Initialize()
        ApplyVisualStyling()
        ResetEditorState()
        LoadComboBox()
    End Sub

    Private Sub LoadComboBox()
        _suppressEvents = True
        Try
            cbStreet.Items.Clear()
            cbStreet.Items.Add(ADD_NEW_SENTINEL)
            For Each street As String In _logic.GetActiveStreetNames()
                cbStreet.Items.Add(street)
            Next
            cbStreet.SelectedIndex = -1
        Finally
            _suppressEvents = False
        End Try
    End Sub

    Private Sub cbStreet_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbStreet.SelectedIndexChanged
        If _suppressEvents OrElse cbStreet.SelectedIndex < 0 Then Return

        Dim selected As String = cbStreet.SelectedItem.ToString()
        If selected = ADD_NEW_SENTINEL Then
            _editingStreetId = -1
            txtStreetName.Text = ""
            txtStreetName.Enabled = True
            txtStreetName.BackColor = Color.White
            txtStreetName.Focus()

            btnAddStreet.Enabled = True
            btnEditStreet.Enabled = False
            lblStreet.Text = "New Street Name:"
        Else
            Dim id As Integer = _logic.GetStreetIdByName(selected)
            If id <= 0 Then
                ResetEditorState()
                Return
            End If

            _editingStreetId = id
            txtStreetName.Text = selected
            txtStreetName.Enabled = True
            txtStreetName.BackColor = Color.White
            txtStreetName.Focus()
            txtStreetName.SelectAll()

            btnAddStreet.Enabled = False
            btnEditStreet.Enabled = True
            lblStreet.Text = "Edit Street Name:"
        End If
    End Sub

    Private Sub btnAddStreet_Click(sender As Object, e As EventArgs) Handles btnAddStreet.Click
        Dim newName As String = txtStreetName.Text.Trim()
        If String.IsNullOrWhiteSpace(newName) Then
            MsgBox("Please enter a street name.", MsgBoxStyle.Exclamation, "Validation")
            txtStreetName.Focus()
            Return
        End If

        Dim result As Integer = _logic.AddStreetName(newName)
        If result > 0 Then
            MsgBox("Street name '" & newName & "' added successfully.", MsgBoxStyle.Information, "Success")
            ResetEditorState()
            LoadComboBox()
        ElseIf result = 0 Then
            MsgBox("'" & newName & "' already exists in the street list.", MsgBoxStyle.Information, "Duplicate")
            txtStreetName.Focus()
        Else
            MsgBox("Failed to add street name.", MsgBoxStyle.Critical, "Error")
        End If
    End Sub

    Private Sub btnEditStreet_Click(sender As Object, e As EventArgs) Handles btnEditStreet.Click
        If _editingStreetId <= 0 Then
            ResetEditorState()
            Return
        End If

        Dim newName As String = txtStreetName.Text.Trim()
        If String.IsNullOrWhiteSpace(newName) Then
            MsgBox("Street name cannot be empty.", MsgBoxStyle.Exclamation, "Validation")
            txtStreetName.Focus()
            Return
        End If

        If _logic.UpdateStreetName(_editingStreetId, newName) Then
            MsgBox("Street name updated to '" & newName & "'.", MsgBoxStyle.Information, "Success")
            ResetEditorState()
            LoadComboBox()
        Else
            MsgBox("Failed to update street name.", MsgBoxStyle.Exclamation, "Error")
        End If
    End Sub

    Private Sub ExitBtn_Click(sender As Object, e As EventArgs) Handles ExitBtn.Click
        Me.Close()
    End Sub

    Private Sub ResetEditorState()
        _suppressEvents = True
        Try
            _editingStreetId = -1
            cbStreet.SelectedIndex = -1
        Finally
            _suppressEvents = False
        End Try

        txtStreetName.Text = ""
        txtStreetName.Enabled = False
        txtStreetName.BackColor = Color.FromArgb(237, 237, 237)

        btnAddStreet.Enabled = False
        btnEditStreet.Enabled = False
        lblStreet.Text = "Street Name:"
    End Sub

    Private Sub ApplyVisualStyling()
        AddHandler FillPanel.Paint,
            Sub(s, pe)
                Dim c1 As Color = Color.FromArgb(220, 255, 225)
                Dim c2 As Color = Color.White
                Using br As New LinearGradientBrush(FillPanel.ClientRectangle, c1, c2, LinearGradientMode.ForwardDiagonal)
                    pe.Graphics.FillRectangle(br, FillPanel.ClientRectangle)
                End Using
            End Sub

        UIUtilities.RoundButtonCorners(btnAddStreet, 18)
        UIUtilities.RoundButtonCorners(btnEditStreet, 18)
        cbStreet.Cursor = Cursors.Hand
        btnAddStreet.Cursor = Cursors.Hand
        btnEditStreet.Cursor = Cursors.Hand
        ExitBtn.Cursor = Cursors.Hand
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        _responsiveManager?.Cleanup()
        MyBase.OnFormClosing(e)
    End Sub

End Class
