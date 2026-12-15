Imports System.Drawing.Drawing2D
Imports Microsoft.Win32

Public Class Dashboard_Layout
    Private activeButton As Button
    Private _typographyTimer As System.Windows.Forms.Timer
    Private _activeChildForTypography As Form

        ' === STATIC REFERENCE TO CURRENT DASHBOARD INSTANCE ===
    Public Shared CurrentInstance As Dashboard_Layout = Nothing
    Private isFormLoading As Boolean = False

    ' ─── Designer baseline constants ───────────────────────────────────────────
    ' The designer was authored against a 1920x1061 maximised window.
    ' LeftPanel width = 255, MenuPanel height = 985.
    ' We use these as the reference to derive proportional Y-positions.
    Private Const GROUP_HEADER_HEIGHT As Integer = 44
    Private Const CHILD_BUTTON_HEIGHT As Integer = 42
    Private Const MENU_BUTTON_HEIGHT As Integer = 46

    ' ─── Collapsible Accordion State ───────────────────────────────────────────
    Private _allowedButtons As New Dictionary(Of Button, Boolean)()
    Private _permissionsCaptured As Boolean = False
    Private _groupExpanded As New Dictionary(Of String, Boolean) From {
        {"Residents", True},
        {"Households", False},
        {"Ayuda", False},
        {"Administration", False}
    }
    Private _groupTitles As New Dictionary(Of String, String) From {
        {"Residents", "Residents"},
        {"Households", "Households"},
        {"Ayuda", "Ayuda"},
        {"Administration", "Administration"}
    }

    ' ─── Form Load ─────────────────────────────────────────────────────────────

    Private Sub Dashboard_Layout_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CurrentInstance = Me

        ' === WINDOW SETUP ===
        Me.WindowState = FormWindowState.Maximized

        ' === STYLING ===
        RoundPanel(LeftPanel, 20)
        ApplyGradient(TopPanel, "#EDFFE9", "#FFFFFF")
        ApplyTopPanelShadow(TopPanel)

        If Not _permissionsCaptured Then
            For Each btn In GetAllChildNavButtons()
                _allowedButtons(btn) = True
            Next
            _permissionsCaptured = True
        End If

        ' === SETUP ALL MENU BUTTONS (style + events) ===
        SetupMenuButtons()

        ' === APPLY COLLAPSIBLE ACCORDION LAYOUT FOR THE FIRST TIME ===
        ApplySidebarLayout()

        ' === HOOK RESIZE & DISPLAY RESOLUTION CHANGES ===
        AddHandler Me.Resize, AddressOf Dashboard_Resize
        AddHandler SystemEvents.DisplaySettingsChanged, AddressOf OnDisplaySettingsChanged

        ' === DISPLAY CURRENT USER NAME IN USERACCOUNT BUTTON ===
        DisplayCurrentUser()

        ' === SELECT INITIAL BUTTON ===
        SelectMenuButton(DashboardBtn)

        ' === LOAD INITIAL FORM ===
        Dim dashboardForm As New Dashboard1_Form()
        LoadContentPanel(dashboardForm)
    End Sub

    Private Function GetAllChildNavButtons() As Button()
        Return New Button() {
            DashboardBtn, ResidentBtn, btnNewCategoryAdding, btnNewRelationshipType,
            BtnHousehold, btnHouseholdAdding, btnNewStreetName,
            BtnAyudaProgram, btnAyudaAdding, btnAyudaAuthPin,
            BtnReports, BtnEditBarangayInfo, BtnAudit, BtnDatabaseBackup, BtnAccounts
        }
    End Function

    Private Function GetGroupHeaderButtons() As Button()
        Return New Button() {grpResidentsBtn, grpHouseholdsBtn, grpAyudaBtn, grpAdminBtn}
    End Function

    ''' <summary>
    ''' Explicitly stores a sidebar nav button's allowed state so RBAC works reliably
    ''' even before Dashboard_Layout.Show() (where Control.Visible getter returns False).
    ''' </summary>
    Public Sub SetNavButtonAllowed(btn As Button, allowed As Boolean)
        If btn Is Nothing Then Return
        _allowedButtons(btn) = allowed
        _permissionsCaptured = True
        btn.Visible = allowed
    End Sub

    ''' <summary>
    ''' Called by LogInForm after applying RBAC flags to lay out the collapsible accordion.
    ''' </summary>
    Public Sub SyncPermissionsAndAccordion()
        If Not _permissionsCaptured Then
            For Each btn In GetAllChildNavButtons()
                _allowedButtons(btn) = True
            Next
            _permissionsCaptured = True
        End If
        ApplySidebarLayout()
    End Sub

    Private Function IsAllowed(btn As Button) As Boolean
        If Not _permissionsCaptured Then Return True
        If _allowedButtons.ContainsKey(btn) Then Return _allowedButtons(btn)
        Return False
    End Function

    Private Sub ToggleAccordionGroup(groupKey As String)
        If Not _groupExpanded.ContainsKey(groupKey) Then Return
        _groupExpanded(groupKey) = Not _groupExpanded(groupKey)
        ApplySidebarLayout()
    End Sub

    ' ─── Resize handler ────────────────────────────────────────────────────────

    Private Sub Dashboard_Resize(sender As Object, e As EventArgs)
        ApplySidebarLayout()
    End Sub

    Private Sub OnDisplaySettingsChanged(sender As Object, e As EventArgs)
        If Me.IsDisposed OrElse Not Me.IsHandleCreated Then Return
        If Me.InvokeRequired Then
            Me.BeginInvoke(New MethodInvoker(AddressOf RefreshShellForDisplayChange))
        Else
            RefreshShellForDisplayChange()
        End If
    End Sub

    Private Sub RefreshShellForDisplayChange()
        If Me.IsDisposed Then Return
        Dim scr As Screen = Screen.FromControl(Me)
        If Me.WindowState = FormWindowState.Maximized Then
            Me.MaximizedBounds = scr.WorkingArea
            Me.Bounds = scr.WorkingArea
        End If
        ApplySidebarLayout()
        For Each ctrl As Control In CenterPanel.Controls
            Dim childFrm As Form = TryCast(ctrl, Form)
            If childFrm IsNot Nothing AndAlso Not childFrm.IsDisposed Then
                childFrm.Size = CenterPanel.ClientSize
                childFrm.PerformLayout()
                ScheduleChildTypographyPass(childFrm)
            End If
        Next
    End Sub

    Private Sub ScheduleChildTypographyPass(childForm As Form)
        If childForm Is Nothing OrElse childForm.IsDisposed Then Return
        _activeChildForTypography = childForm
        If _typographyTimer Is Nothing Then
            _typographyTimer = New System.Windows.Forms.Timer() With {.Interval = 360}
            AddHandler _typographyTimer.Tick,
                Sub()
                    _typographyTimer.Stop()
                    If _activeChildForTypography IsNot Nothing AndAlso Not _activeChildForTypography.IsDisposed Then
                        UIUtilities.ApplyStandardTypographyAndFitTables(_activeChildForTypography, False)
                    End If
                End Sub
        End If
        AddHandler childForm.Resize, AddressOf ChildForm_ResizeForTypography
        UIUtilities.ApplyStandardTypographyAndFitTables(childForm, False)
        _typographyTimer.Stop()
        _typographyTimer.Start()
    End Sub

    Private Sub ChildForm_ResizeForTypography(sender As Object, e As EventArgs)
        Dim frm = TryCast(sender, Form)
        If frm Is Nothing OrElse frm.IsDisposed Then Return
        _activeChildForTypography = frm
        If _typographyTimer IsNot Nothing Then
            _typographyTimer.Stop()
            _typographyTimer.Start()
        End If
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        If _typographyTimer IsNot Nothing Then
            _typographyTimer.Stop()
            _typographyTimer.Dispose()
            _typographyTimer = Nothing
        End If
        RemoveHandler Me.Resize, AddressOf Dashboard_Resize
        RemoveHandler SystemEvents.DisplaySettingsChanged, AddressOf OnDisplaySettingsChanged
        MyBase.OnFormClosing(e)
    End Sub

    ' ─── Core collapsible accordion sidebar layout engine ──────────────────────

    Private Sub ApplySidebarLayout()
        If MenuPanel Is Nothing Then Exit Sub
        Dim clientW As Integer = Me.ClientSize.Width
        If clientW >= 400 Then
            Dim targetSidebarW As Integer = Math.Max(200, Math.Min(255, CInt(255.0 * (CDbl(clientW) / 1920.0))))
            If LeftPanel.Width <> targetSidebarW Then
                LeftPanel.Width = targetSidebarW
            End If
        End If
        Dim panelW As Integer = MenuPanel.ClientSize.Width
        If panelW < 20 Then panelW = LeftPanel.Width
        If panelW < 20 Then Exit Sub

        MenuPanel.SuspendLayout()
        Try
            Dim topWidth As Integer = panelW - 16
            Dim childX As Integer = 18
            Dim childWidth As Integer = panelW - 26
            Dim currentY As Integer = 14

            ' 1. Dashboard (top direct link)
            If IsAllowed(DashboardBtn) Then
                DashboardBtn.Visible = True
                DashboardBtn.Location = New Point(8, currentY)
                DashboardBtn.Size = New Size(topWidth, MENU_BUTTON_HEIGHT)
                currentY += MENU_BUTTON_HEIGHT + 6
            Else
                DashboardBtn.Visible = False
            End If

            ' 2. Residents Group
            currentY = LayoutAccordionGroup("Residents", grpResidentsBtn,
                New Button() {ResidentBtn, btnNewCategoryAdding, btnNewRelationshipType},
                currentY, topWidth, childX, childWidth)

            ' 3. Households Group
            currentY = LayoutAccordionGroup("Households", grpHouseholdsBtn,
                New Button() {BtnHousehold, btnHouseholdAdding, btnNewStreetName},
                currentY, topWidth, childX, childWidth)

            ' 4. Ayuda Group
            currentY = LayoutAccordionGroup("Ayuda", grpAyudaBtn,
                New Button() {BtnAyudaProgram, btnAyudaAdding, btnAyudaAuthPin},
                currentY, topWidth, childX, childWidth)

            ' 5. Reports (direct link)
            If IsAllowed(BtnReports) Then
                BtnReports.Visible = True
                BtnReports.Location = New Point(8, currentY)
                BtnReports.Size = New Size(topWidth, MENU_BUTTON_HEIGHT)
                currentY += MENU_BUTTON_HEIGHT + 6
            Else
                BtnReports.Visible = False
            End If

            ' 6. Administration Group
            currentY = LayoutAccordionGroup("Administration", grpAdminBtn,
                New Button() {BtnEditBarangayInfo, BtnAudit, BtnDatabaseBackup, BtnAccounts},
                currentY, topWidth, childX, childWidth)

            ' 7. Ensure BtnLogOut remains pinned at the bottom of LeftPanel
            BtnLogOut.Dock = DockStyle.Bottom
            BtnLogOut.Height = 51

            If activeButton IsNot Nothing AndAlso activeButton IsNot UserAccountBtn AndAlso activeButton.Visible Then
                RoundButtonCorners(activeButton, 10)
            End If
        Finally
            MenuPanel.ResumeLayout(True)
        End Try
    End Sub

    Private Function LayoutAccordionGroup(
            groupKey As String,
            headerBtn As Button,
            children As Button(),
            currentY As Integer,
            topWidth As Integer,
            childX As Integer,
            childWidth As Integer) As Integer

        Dim hasAnyAllowed As Boolean = children.Any(Function(b) IsAllowed(b))
        If Not hasAnyAllowed Then
            headerBtn.Visible = False
            For Each child In children
                child.Visible = False
            Next
            Return currentY
        End If

        Dim expanded As Boolean = _groupExpanded.ContainsKey(groupKey) AndAlso _groupExpanded(groupKey)
        Dim title As String = _groupTitles(groupKey)

        headerBtn.Visible = True
        headerBtn.Text = If(expanded, $"▾  {title}", $"▸  {title}")
        headerBtn.Location = New Point(8, currentY)
        headerBtn.Size = New Size(topWidth, GROUP_HEADER_HEIGHT)
        RoundButtonCorners(headerBtn, 8)
        currentY += GROUP_HEADER_HEIGHT + 4

        For Each child In children
            If expanded AndAlso IsAllowed(child) Then
                child.Visible = True
                child.Location = New Point(childX, currentY)
                child.Size = New Size(childWidth, CHILD_BUTTON_HEIGHT)
                currentY += CHILD_BUTTON_HEIGHT + 3
            Else
                child.Visible = False
            End If
        Next

        Return currentY + 4
    End Function

    ' ─── Current user display ──────────────────────────────────────────────────

    ''' <summary>
    ''' Display current logged-in user's username in UserAccountBtn.
    ''' </summary>
    Private Sub DisplayCurrentUser()
        Try
            Dim fullName As String = (If(LogInForm.CurrentFirstName, "") & " " & If(LogInForm.CurrentLastName, "")).Trim()
            If Not String.IsNullOrEmpty(fullName) Then
                UserAccountBtn.Text = fullName
            ElseIf Not String.IsNullOrEmpty(LogInForm.CurrentUsername) Then
                UserAccountBtn.Text = LogInForm.CurrentUsername
            Else
                UserAccountBtn.Text = "User Account"
            End If
        Catch ex As Exception
            UserAccountBtn.Text = "User Account"
            Debug.WriteLine("Error displaying current user: " & ex.Message)
        End Try
    End Sub

    ' ─── Button setup ──────────────────────────────────────────────────────────

    ''' <summary>
    ''' Applies uniform styling to every sidebar + top button, then wires events.
    ''' </summary>
    Private Sub SetupMenuButtons()
        Dim allButtons As New List(Of Button)(GetAllChildNavButtons())
        allButtons.AddRange(GetGroupHeaderButtons())
        allButtons.Add(BtnLogOut)
        allButtons.Add(UserAccountBtn)

        For Each btn In allButtons
            btn.FlatStyle = FlatStyle.Flat
            btn.UseVisualStyleBackColor = False
            btn.FlatAppearance.BorderSize = 0
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 186, 15)
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 186, 15)
            btn.Cursor = Cursors.Hand

            If btn Is UserAccountBtn Then
                btn.Font = New Font("Arial", 15.75F, FontStyle.Regular)
                btn.ForeColor = Color.Black
            ElseIf GetGroupHeaderButtons().Contains(btn) Then
                btn.Font = New Font("Arial", 11.5F, FontStyle.Bold)
                btn.ForeColor = Color.White
                btn.BackColor = Color.FromArgb(48, 120, 54)
                btn.TextAlign = ContentAlignment.MiddleLeft
                btn.Padding = New Padding(12, 0, 8, 0)
                btn.AutoEllipsis = True
            ElseIf btn Is DashboardBtn OrElse btn Is BtnReports OrElse btn Is BtnLogOut Then
                btn.Font = New Font("Arial", 11.5F, FontStyle.Bold)
                btn.ForeColor = Color.White
                btn.TextAlign = ContentAlignment.MiddleLeft
                btn.ImageAlign = ContentAlignment.MiddleLeft
                btn.TextImageRelation = TextImageRelation.ImageBeforeText
                btn.Padding = New Padding(10, 0, 6, 0)
                btn.AutoEllipsis = True
            Else
                ' Sub-items inside accordion groups
                btn.Font = New Font("Arial", 10.0F, FontStyle.Regular)
                btn.ForeColor = Color.White
                btn.TextAlign = ContentAlignment.MiddleLeft
                btn.ImageAlign = ContentAlignment.MiddleLeft
                btn.TextImageRelation = TextImageRelation.ImageBeforeText
                btn.Padding = New Padding(10, 0, 6, 0)
                btn.AutoEllipsis = True
            End If
        Next

        SetupMenuButtonEvents()
    End Sub

    ''' <summary>
    ''' Wires click handlers for all menu buttons and accordion headers.
    ''' </summary>
    Private Sub SetupMenuButtonEvents()
        ' Accordion Group Header Clicks
        AddHandler grpResidentsBtn.Click, Sub() ToggleAccordionGroup("Residents")
        AddHandler grpHouseholdsBtn.Click, Sub() ToggleAccordionGroup("Households")
        AddHandler grpAyudaBtn.Click, Sub() ToggleAccordionGroup("Ayuda")
        AddHandler grpAdminBtn.Click, Sub() ToggleAccordionGroup("Administration")

        AddHandler DashboardBtn.Click, Sub() HandleMenuButtonClick(DashboardBtn, New Dashboard1_Form())
        AddHandler ResidentBtn.Click, Sub() HandleMenuButtonClick(ResidentBtn, New ResidentMain_Form())
        AddHandler BtnHousehold.Click, Sub() HandleMenuButtonClick(BtnHousehold, New HouseholdMain_Form())
        AddHandler BtnAyudaProgram.Click, Sub() HandleMenuButtonClick(BtnAyudaProgram, New AyudaMain_Form())
        AddHandler BtnReports.Click, Sub() HandleMenuButtonClick(BtnReports, New ReportsMain_Form())
        AddHandler BtnEditBarangayInfo.Click, Sub() HandleMenuButtonClick(BtnEditBarangayInfo, New BrgyInfoAdding_Form())
        AddHandler BtnAudit.Click, Sub() HandleMenuButtonClick(BtnAudit, New Audit_Form())
        AddHandler BtnDatabaseBackup.Click, Sub() HandleMenuButtonClick(BtnDatabaseBackup, New DatabaseBackupMain_Form())
        AddHandler BtnAccounts.Click, Sub() HandleMenuButtonClick(BtnAccounts, New ManageAllAccounts_Form())

        ' User Account button — loads current user's management form
        AddHandler UserAccountBtn.Click,
            Sub(sender, e)
                Try
                    SelectMenuButton(UserAccountBtn)
                    LoadContentPanel(New ManageUserAccount_Form())
                Catch ex As Exception
                    MsgBox("Error loading account form: " & ex.Message, MsgBoxStyle.Critical, "Error")
                End Try
            End Sub

        ' Street Name Adding — opens as popup dialog
        AddHandler btnNewStreetName.Click,
            Sub(sender, e)
                Try
                    SelectMenuButton(btnNewStreetName)
                    Using frm As New AddNewStreetName_Form()
                        frm.ShowDialog(Me)
                    End Using
                Catch ex As Exception
                    MsgBox("Error opening Street Names form: " & ex.Message, MsgBoxStyle.Critical, "Error")
                End Try
            End Sub

        ' NOTE: BtnLogOut uses a direct Handles event (BtnLogOut_Click below)
        '       to avoid double-firing from both AddHandler and Handles.
    End Sub

    ' ─── Content panel loading ─────────────────────────────────────────────────

    ''' <summary>
    ''' Load any form into CenterPanel as a hosted child form with re-entrancy / rapid click guard.
    ''' </summary>
    Public Sub LoadContentPanel(ByVal whichForm As Form)
        If whichForm Is Nothing Then Return

        ' Prevent collision / disposal race conditions from rapid button clicking
        If isFormLoading Then
            whichForm.Dispose()
            Return
        End If

        isFormLoading = True
        Try
            CenterPanel.SuspendLayout()

            If CenterPanel.Controls.Count > 0 Then
                Dim oldControls = CenterPanel.Controls.Cast(Of Control)().ToList()
                For Each ctrl In oldControls
                    Dim existingForm As Form = TryCast(ctrl, Form)
                    If existingForm IsNot Nothing Then
                        CenterPanel.Controls.Remove(existingForm)
                        RemoveHandler existingForm.Resize, AddressOf ChildForm_ResizeForTypography
                        Try : existingForm.Close() : Catch : End Try
                        Try : existingForm.Dispose() : Catch : End Try
                    End If
                Next
                CenterPanel.Controls.Clear()
            End If

            whichForm.TopLevel = False
            whichForm.FormBorderStyle = FormBorderStyle.None
            whichForm.Dock = DockStyle.Fill

            CenterPanel.Controls.Add(whichForm)
            CenterPanel.ResumeLayout(True)

            whichForm.Show()
            ScheduleChildTypographyPass(whichForm)

        Catch ex As Exception
            MsgBox("Error loading form: " & ex.Message, MsgBoxStyle.Critical, "Error")
            Debug.WriteLine("LoadContentPanel Error: " & ex.Message)
        Finally
            isFormLoading = False
        End Try
    End Sub

    ' ─── Menu button selection / highlight ────────────────────────────────────

    Private Sub HandleMenuButtonClick(btn As Button, form As Form)
        Try
            SelectMenuButton(btn)
            LoadContentPanel(form)
        Catch ex As Exception
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    ''' <summary>
    ''' Highlights the active sidebar button and resets all others.
    ''' </summary>
    Private Sub SelectMenuButton(btn As Button)
        Dim allButtons As New List(Of Button)(GetAllChildNavButtons())
        allButtons.Add(BtnLogOut)
        allButtons.Add(UserAccountBtn)

        ' Reset every nav button (preserve accordion group header styling)
        For Each b In allButtons
            b.BackColor = Color.Transparent
            If b Is UserAccountBtn Then
                b.ForeColor = Color.Black
                b.Font = New Font("Arial", 15.75F, FontStyle.Regular)
            ElseIf b Is DashboardBtn OrElse b Is BtnReports OrElse b Is BtnLogOut Then
                b.ForeColor = Color.White
                b.Font = New Font("Arial", 11.5F, FontStyle.Bold)
                b.TextImageRelation = TextImageRelation.ImageBeforeText
            Else
                b.ForeColor = Color.White
                b.Font = New Font("Arial", 10.0F, FontStyle.Regular)
                b.TextImageRelation = TextImageRelation.ImageBeforeText
            End If
            b.Region = Nothing
            b.Invalidate()
        Next

        ' Highlight the clicked button
        If btn IsNot UserAccountBtn Then
            btn.BackColor = Color.FromArgb(0, 186, 15)
            btn.ForeColor = Color.White
            Dim activeSize As Single = If(btn Is DashboardBtn OrElse btn Is BtnReports OrElse btn Is BtnLogOut, 11.5F, 10.0F)
            btn.Font = New Font("Arial", activeSize, FontStyle.Bold)
            RoundButtonCorners(btn, 10)
        Else
            btn.BackColor = Color.Transparent
            btn.ForeColor = Color.Black
            btn.Font = New Font("Arial", 15.75F, FontStyle.Bold)
        End If

        activeButton = btn
        btn.Invalidate()
    End Sub

    ' ─── Paint handler for active-button shadow ───────────────────────────────

    Private Sub MenuButton_Paint(sender As Object, e As PaintEventArgs) _
        Handles DashboardBtn.Paint, ResidentBtn.Paint, BtnHousehold.Paint,
                BtnAyudaProgram.Paint, BtnReports.Paint, BtnEditBarangayInfo.Paint,
                BtnAudit.Paint, BtnDatabaseBackup.Paint, BtnAccounts.Paint,
                BtnLogOut.Paint, UserAccountBtn.Paint,
                btnAyudaAdding.Paint, btnHouseholdAdding.Paint,
                btnNewRelationshipType.Paint, btnNewCategoryAdding.Paint,
                btnAyudaAuthPin.Paint, btnNewStreetName.Paint


        Dim btn = DirectCast(sender, Button)

        If btn Is activeButton AndAlso btn IsNot UserAccountBtn Then
            Using shadowPen As New Pen(Color.FromArgb(80, 0, 0, 0), 2)
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
                e.Graphics.DrawLine(shadowPen, btn.Width - 3, 5, btn.Width - 3, btn.Height - 5)
                e.Graphics.DrawLine(shadowPen, 5, btn.Height - 3, btn.Width - 5, btn.Height - 3)
            End Using
        End If
    End Sub

    ' ─── Drawing / styling helpers ────────────────────────────────────────────

    Private Sub RoundButtonCorners(ByRef btn As Button, ByVal radius As Integer)
        Dim p As New GraphicsPath()
        p.AddArc(0, 0, radius, radius, 180, 90)
        p.AddArc(btn.Width - radius, 0, radius, radius, 270, 90)
        p.AddArc(btn.Width - radius, btn.Height - radius, radius, radius, 0, 90)
        p.AddArc(0, btn.Height - radius, radius, radius, 90, 90)
        p.CloseFigure()
        btn.Region = New Region(p)
    End Sub

    Private Sub RoundPanel(ByRef pnl As Control, ByVal radius As Integer)
        Dim p As New GraphicsPath()
        p.AddArc(0, 0, radius, radius, 180, 90)
        p.AddArc(pnl.Width - radius, 0, radius, radius, 270, 90)
        p.AddArc(pnl.Width - radius, pnl.Height - radius, radius, radius, 0, 90)
        p.AddArc(0, pnl.Height - radius, radius, radius, 90, 90)
        p.CloseFigure()
        pnl.Region = New Region(p)

        Dim panelLocal = pnl
        AddHandler pnl.Resize,
            Sub(sender, e)
                Dim q As New GraphicsPath()
                q.AddArc(0, 0, radius, radius, 180, 90)
                q.AddArc(panelLocal.Width - radius, 0, radius, radius, 270, 90)
                q.AddArc(panelLocal.Width - radius, panelLocal.Height - radius, radius, radius, 0, 90)
                q.AddArc(0, panelLocal.Height - radius, radius, radius, 90, 90)
                q.CloseFigure()
                panelLocal.Region = New Region(q)
            End Sub
    End Sub

    Private Sub ApplyGradient(pnl As Control, ByVal startColorHex As String, ByVal endColorHex As String)
        Dim startColor = ColorTranslator.FromHtml(startColorHex)
        Dim endColor = ColorTranslator.FromHtml(endColorHex)

        Dim panelLocal = pnl
        AddHandler panelLocal.Paint,
            Sub(sender, e)
                If panelLocal.ClientRectangle.Width <= 0 OrElse panelLocal.ClientRectangle.Height <= 0 Then Return
                Using brush As New LinearGradientBrush(New Point(0, 0), New Point(panelLocal.Width, 0), startColor, endColor)
                    e.Graphics.FillRectangle(brush, panelLocal.ClientRectangle)
                End Using
            End Sub
    End Sub

    Private Sub ApplyTopPanelShadow(card As Panel)
        card.BackColor = Color.White
        card.Padding = New Padding(0, 0, 3, 3)

        Dim cardLocal = card
        AddHandler cardLocal.Paint,
            Sub(sender, e)
                Using shadowPen As New Pen(Color.FromArgb(100, 150, 150, 150), 3)
                    e.Graphics.DrawLine(shadowPen, cardLocal.Width - 3, 5, cardLocal.Width - 3, cardLocal.Height - 5)
                    e.Graphics.DrawLine(shadowPen, 5, cardLocal.Height - 3, cardLocal.Width - 5, cardLocal.Height - 3)
                End Using
            End Sub
    End Sub

    ' ─── Individual button click handlers ─────────────────────────────────────
    ' (Only buttons that need direct Handles wiring remain here.
    '  All others are AddHandler-wired in SetupMenuButtonEvents.)

    ''' <summary>
    ''' Logout button — uses direct Handles to avoid double-firing.
    ''' </summary>
    Private Sub BtnLogOut_Click(sender As Object, e As EventArgs) Handles BtnLogOut.Click
        If MsgBox("Are you sure you want to logout?",
                  MsgBoxStyle.Question Or MsgBoxStyle.YesNo,
                  "Confirm Logout") = MsgBoxResult.Yes Then

            LogInForm.CurrentUserID = -1
            LogInForm.CurrentUsername = ""
            LogInForm.CurrentFirstName = ""
            LogInForm.CurrentLastName = ""
            LogInForm.CurrentUserRole = ""
            LogInForm.AccessibleForms.Clear()

            Me.Close()
            LogInForm.Show()
        End If
    End Sub

    ''' <summary>
    ''' Ayuda Adding — Captain opens directly.
    ''' IT Staff Super Admin must verify the Captain PIN first (shown as a dialog).
    ''' </summary>
    Private Sub btnAyudaAdding_Click(sender As Object, e As EventArgs) Handles btnAyudaAdding.Click
        If LogInForm.CurrentUserRole.ToLower() <> "super admin" Then
            MsgBox("Access Denied: Admin accounts do not have access to Ayuda Add Form.", MsgBoxStyle.Critical, "Access Denied")
            Return
        End If

        SelectMenuButton(btnAyudaAdding)

        ' Barangay Captain always has direct access
        If LogInForm.CurrentUserRole.ToLower() = "super admin" AndAlso Not LogInForm.IsBarangayCaptain Then
            ' IT Staff Super Admin — require PIN verification if not already authorized this session
            If Not LogInForm.AyudaAuthorized Then
                Using pinForm As New AyudaAuthPin_Form()
                    pinForm.ShowDialog(Me)
                End Using
            End If

            ' Check again after dialog closes — user may have cancelled or failed
            If Not LogInForm.AyudaAuthorized Then
                ' Do not navigate — stay on current panel
                Return
            End If
        End If

        LoadContentPanel(New AyudaAdd_Form())
    End Sub

    ''' <summary>
    ''' Household Adding — uses direct Handles for LoadContentPanel navigation.
    ''' </summary>
    Private Sub btnHouseholdAdding_Click(sender As Object, e As EventArgs) Handles btnHouseholdAdding.Click
        SelectMenuButton(btnHouseholdAdding)
        LoadContentPanel(New HouseholdAdding_Form())
    End Sub

    ''' <summary>
    ''' Relationship Type Adding — direct Handles; opens as a modal dialog only.
    ''' (AddHandler in SetupMenuButtonEvents also handles this button —
    '''  remove one of the two wiring points if double-firing occurs.)
    ''' </summary>
    Private Sub btnNewRelationshipType_Click(sender As Object, e As EventArgs) Handles btnNewRelationshipType.Click
        SelectMenuButton(btnNewRelationshipType)
        Using frm As New AddNewRelationshipType_Form()
            frm.ShowDialog(Me)
        End Using
    End Sub

    ''' <summary>
    ''' Category Adding — direct Handles; opens as a modal dialog only.
    ''' </summary>
    Private Sub btnNewCategoryAdding_Click(sender As Object, e As EventArgs) Handles btnNewCategoryAdding.Click
        SelectMenuButton(btnNewCategoryAdding)
        Using frm As New AddNewCategory_form()
            frm.ShowDialog(Me)
        End Using
    End Sub

    ''' <summary>
    ''' Ayuda Authorization PIN — opens AyudaAuthPin_Form inside the content panel.
    ''' Visible to all Super Admins:
    '''   Barangay Captain  → sees the Set PIN / manage PIN interface
    '''   IT Staff Super Admin → sees the Enter PIN verification interface
    ''' </summary>
    Private Sub btnAyudaAuthPin_Click(sender As Object, e As EventArgs) Handles btnAyudaAuthPin.Click
        SelectMenuButton(btnAyudaAuthPin)
        Using frm As New AyudaAuthPin_Form()
            frm.ShowDialog(Me)
        End Using
    End Sub


End Class
