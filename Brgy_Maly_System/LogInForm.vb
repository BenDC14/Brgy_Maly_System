Imports System.Drawing.Drawing2D

Public Class LogInForm
    Private responsiveManager As LogInResponsiveManager
    Private passwordVisible As Boolean = False

    Private loginLogic As New LoginFormLogic()

    Public Shared CurrentUserRole As String = ""
    Public Shared CurrentUsername As String = ""
    Public Shared CurrentUserID As Integer = -1
    Public Shared CurrentFirstName As String = ""
    Public Shared CurrentLastName As String = ""
    Public Shared AccessibleForms As New List(Of String)

    ' Stores full permissions per form:
    ' CanView, CanAdd, CanEdit, CanDelete
    Public Shared CurrentPermissions As New Dictionary(Of String, LoginFormLogic.UserPermissionData)(StringComparer.OrdinalIgnoreCase)

    ''' <summary>True when the logged-in Super Admin account is the Barangay Captain.</summary>
    Public Shared IsBarangayCaptain As Boolean = False

    ''' <summary>
    ''' Session-level flag: True once a non-captain Super Admin has successfully
    ''' verified the Captain PIN and is allowed into AyudaAdd_Form.
    ''' Resets to False on every fresh login.
    ''' </summary>
    Public Shared AyudaAuthorized As Boolean = False

    Private Sub LogInForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.KeyPreview = True
        RoundButtonCorners(LogInBtn, 15)

        responsiveManager = New LogInResponsiveManager(Me)
        responsiveManager.Initialize()

        UnameTxtBox.TabIndex = 0
        PassTxtbox.TabIndex = 1
        LogInBtn.TabIndex = 2

        UnameTxtBox.Clear()
        PassTxtbox.Clear()
        UnameTxtBox.Focus()
    End Sub

    Private Sub RoundButtonCorners(ByRef btn As Button, ByVal radius As Integer)
        Dim p As New GraphicsPath()
        p.AddArc(0, 0, radius, radius, 180, 90)
        p.AddArc(btn.Width - radius, 0, radius, radius, 270, 90)
        p.AddArc(btn.Width - radius, btn.Height - radius, radius, radius, 0, 90)
        p.AddArc(0, btn.Height - radius, radius, radius, 90, 90)
        p.CloseFigure()
        btn.Region = New Region(p)
    End Sub

    Private Sub LogInBtn_Click(sender As Object, e As EventArgs) Handles LogInBtn.Click
        Dim username As String = UnameTxtBox.Text.Trim()
        Dim password As String = PassTxtbox.Text

        Dim authResult As LoginFormLogic.AuthenticationResult = loginLogic.AuthenticateUser(username, password)

        If authResult.IsSuccess Then
            CurrentUserID = authResult.UserId
            CurrentUsername = authResult.Username
            CurrentFirstName = authResult.FirstName
            CurrentLastName = authResult.LastName
            CurrentUserRole = authResult.Role
            AccessibleForms = authResult.AccessibleForms
            CurrentPermissions = authResult.Permissions

            ' Load Barangay Captain flag and reset Ayuda session authorization
            IsBarangayCaptain = AyudaAuthPinLogic.LoadIsCaptainFlag(authResult.UserId)
            AyudaAuthorized = False

            LoginSuccess(authResult.Role)

            UnameTxtBox.Clear()
            PassTxtbox.Clear()
        Else
            MsgBox(authResult.ErrorMessage, MsgBoxStyle.Critical, "Login Failed")
            PassTxtbox.Clear()
            PassTxtbox.Focus()
        End If
    End Sub

    Private Sub LoginSuccess(userRole As String)
        Me.Hide()

        Dim dashboard As New Dashboard_Layout()

        ApplyRoleBasedAccess(dashboard, userRole)

        dashboard.Show()
    End Sub

    ''' <summary>
    ''' Applies Role-Based Access Control to Dashboard sidebar buttons.
    ''' btnNewRelationshipType and btnNewCategoryAdding are strictly visible ONLY to Super Admins.
    ''' </summary>
    Private Sub ApplyRoleBasedAccess(dashboard As Dashboard_Layout, userRole As String)
        Select Case userRole.ToLower()
            Case "super admin"
                dashboard.SetNavButtonAllowed(dashboard.DashboardBtn, True)
                dashboard.SetNavButtonAllowed(dashboard.ResidentBtn, True)
                dashboard.SetNavButtonAllowed(dashboard.BtnHousehold, True)
                dashboard.SetNavButtonAllowed(dashboard.BtnAyudaProgram, True)
                dashboard.SetNavButtonAllowed(dashboard.BtnReports, True)
                dashboard.SetNavButtonAllowed(dashboard.BtnEditBarangayInfo, True)
                dashboard.SetNavButtonAllowed(dashboard.BtnAudit, True)
                dashboard.SetNavButtonAllowed(dashboard.BtnDatabaseBackup, True)
                dashboard.SetNavButtonAllowed(dashboard.BtnAccounts, True)
                dashboard.SetNavButtonAllowed(dashboard.btnAyudaAdding, True)
                dashboard.SetNavButtonAllowed(dashboard.btnHouseholdAdding, True)
                dashboard.SetNavButtonAllowed(dashboard.btnNewRelationshipType, True)
                dashboard.SetNavButtonAllowed(dashboard.btnNewCategoryAdding, True)
                dashboard.SetNavButtonAllowed(dashboard.btnNewStreetName, True)
                ' AyudaAuthPin button: ONLY visible to the Barangay Captain
                '   Captain uses it to set/manage the PIN
                '   IT Staff Super Admin gets the PIN prompt automatically when clicking Ayuda Adding
                dashboard.SetNavButtonAllowed(dashboard.btnAyudaAuthPin, LogInForm.IsBarangayCaptain)

            Case "admin"
                dashboard.SetNavButtonAllowed(dashboard.DashboardBtn, True)

                ' Main section buttons — controlled by CanView on the main form
                dashboard.SetNavButtonAllowed(dashboard.ResidentBtn, CanView("ResidentMain_Form"))
                dashboard.SetNavButtonAllowed(dashboard.BtnHousehold, CanView("HouseholdMain_Form"))
                dashboard.SetNavButtonAllowed(dashboard.BtnAyudaProgram, CanView("AyudaMain_Form"))
                dashboard.SetNavButtonAllowed(dashboard.BtnReports, CanView("ReportsMain_Form"))

                ' Shortcut add buttons — only show if CanAdd on the correct target form
                dashboard.SetNavButtonAllowed(dashboard.btnAyudaAdding, False)
                dashboard.SetNavButtonAllowed(dashboard.btnHouseholdAdding, CanAdd("HouseholdMain_Form"))

                ' Strictly Super Admin only
                dashboard.SetNavButtonAllowed(dashboard.BtnEditBarangayInfo, False)
                dashboard.SetNavButtonAllowed(dashboard.BtnAudit, False)
                dashboard.SetNavButtonAllowed(dashboard.BtnDatabaseBackup, False)
                dashboard.SetNavButtonAllowed(dashboard.BtnAccounts, False)
                dashboard.SetNavButtonAllowed(dashboard.btnNewRelationshipType, False)
                dashboard.SetNavButtonAllowed(dashboard.btnNewCategoryAdding, False)
                dashboard.SetNavButtonAllowed(dashboard.btnNewStreetName, False)
                dashboard.SetNavButtonAllowed(dashboard.btnAyudaAuthPin, False)

            Case Else
                dashboard.SetNavButtonAllowed(dashboard.DashboardBtn, True)
                dashboard.SetNavButtonAllowed(dashboard.ResidentBtn, False)
                dashboard.SetNavButtonAllowed(dashboard.BtnHousehold, False)
                dashboard.SetNavButtonAllowed(dashboard.BtnAyudaProgram, False)
                dashboard.SetNavButtonAllowed(dashboard.BtnReports, False)
                dashboard.SetNavButtonAllowed(dashboard.BtnEditBarangayInfo, False)
                dashboard.SetNavButtonAllowed(dashboard.BtnAudit, False)
                dashboard.SetNavButtonAllowed(dashboard.BtnDatabaseBackup, False)
                dashboard.SetNavButtonAllowed(dashboard.BtnAccounts, False)
                dashboard.SetNavButtonAllowed(dashboard.btnAyudaAdding, False)
                dashboard.SetNavButtonAllowed(dashboard.btnHouseholdAdding, False)
                dashboard.SetNavButtonAllowed(dashboard.btnNewRelationshipType, False)
                dashboard.SetNavButtonAllowed(dashboard.btnNewCategoryAdding, False)
                dashboard.SetNavButtonAllowed(dashboard.btnNewStreetName, False)
                dashboard.SetNavButtonAllowed(dashboard.btnAyudaAuthPin, False)
        End Select

        dashboard.SyncPermissionsAndAccordion()
    End Sub

    Public Shared Function CanView(formClass As String) As Boolean
        If formClass.Equals("AyudaAdd_Form", StringComparison.OrdinalIgnoreCase) OrElse formClass.Equals("AyudaAdd", StringComparison.OrdinalIgnoreCase) Then
            If CurrentUserRole.ToLower() <> "super admin" Then Return False
        End If

        If CurrentUserRole.ToLower() = "super admin" Then Return True

        Return CurrentPermissions.ContainsKey(formClass) AndAlso
               CurrentPermissions(formClass).CanView
    End Function

    Public Shared Function CanAdd(formClass As String) As Boolean
        If formClass.Equals("AyudaAdd_Form", StringComparison.OrdinalIgnoreCase) OrElse formClass.Equals("AyudaAdd", StringComparison.OrdinalIgnoreCase) Then
            If CurrentUserRole.ToLower() <> "super admin" Then Return False
        End If

        If CurrentUserRole.ToLower() = "super admin" Then Return True

        Return CurrentPermissions.ContainsKey(formClass) AndAlso
               CurrentPermissions(formClass).CanAdd
    End Function

    Public Shared Function CanEdit(formClass As String) As Boolean
        If formClass.Equals("AyudaAdd_Form", StringComparison.OrdinalIgnoreCase) OrElse formClass.Equals("AyudaAdd", StringComparison.OrdinalIgnoreCase) Then
            If CurrentUserRole.ToLower() <> "super admin" Then Return False
        End If

        If CurrentUserRole.ToLower() = "super admin" Then Return True

        Return CurrentPermissions.ContainsKey(formClass) AndAlso
               CurrentPermissions(formClass).CanEdit
    End Function

    Public Shared Function CanDelete(formClass As String) As Boolean
        If formClass.Equals("AyudaAdd_Form", StringComparison.OrdinalIgnoreCase) OrElse formClass.Equals("AyudaAdd", StringComparison.OrdinalIgnoreCase) Then
            If CurrentUserRole.ToLower() <> "super admin" Then Return False
        End If

        If CurrentUserRole.ToLower() = "super admin" Then Return True

        Return CurrentPermissions.ContainsKey(formClass) AndAlso
               CurrentPermissions(formClass).CanDelete
    End Function

    ''' <summary>
    ''' Handles SeePassBtn (Eye PictureBox declared in LogInForm.Designer.vb)
    ''' </summary>
    Private Sub SeePassBtn_Click(sender As Object, e As EventArgs) Handles SeePassBtn.Click
        passwordVisible = Not passwordVisible

        If passwordVisible Then
            PassTxtbox.PasswordChar = ChrW(0)
            SeePassBtn.Image = My.Resources.eyesopen
        Else
            PassTxtbox.PasswordChar = ChrW(42)
            SeePassBtn.Image = My.Resources.closeeye
        End If
    End Sub

    ''' <summary>
    ''' Handles ExitBtn (Exit PictureBox declared in LogInForm.Designer.vb)
    ''' </summary>
    Private Sub ExitBtn_Click(sender As Object, e As EventArgs) Handles ExitBtn.Click
        Dim result As MsgBoxResult = MsgBox("Are you sure you want to exit the application?", MsgBoxStyle.Question Or MsgBoxStyle.YesNo, "Exit Application")

        If result = MsgBoxResult.Yes Then
            Application.Exit()
        End If
    End Sub

    ''' <summary>
    ''' Handles ForgetPassLbl (Forgot Password Label declared in LogInForm.Designer.vb)
    ''' </summary>
    Private Sub ForgetPassLbl_Click(sender As Object, e As EventArgs) Handles ForgetPassLbl.Click
        ForgetPass.Show()
        Me.Hide()
    End Sub

    Private Sub LogInForm_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.Control AndAlso e.Shift AndAlso e.KeyCode = Keys.D Then
            e.SuppressKeyPress = True
            e.Handled = True
            Using dlg As New ServerConfig_Form()
                dlg.ShowDialog(Me)
            End Using
        End If
    End Sub

End Class
