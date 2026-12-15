Imports System.Drawing.Drawing2D
Imports Microsoft.Win32

''' <summary>
''' Responsive UI Manager for HouseholdViewFamily_Form.
''' Layout: Title + Large Household Info Banner + Family Heads DGV + Bottom Split (Family Members &amp; Member Ayuda History) + Action Buttons.
''' </summary>
Public Class HouseholdViewFamilyResponsiveManager
    Private Const ORIGINAL_WIDTH As Integer = 1700
    Private Const ORIGINAL_HEIGHT As Integer = 1004

    Private ReadOnly _form As HouseholdViewFamily_Form
    Private resizeTimer As New System.Windows.Forms.Timer()
    Private isLayoutCalculated As Boolean = False

    Public Sub New(form As HouseholdViewFamily_Form)
        _form = form
    End Sub

    Public Sub Initialize()
        _form.FillPanel.Size = New Size(_form.ClientSize.Width, _form.ClientSize.Height)
        _form.FillPanel.Location = New Point(0, 0)
        _form.FillPanel.Dock = DockStyle.Fill
        _form.FillPanel.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right

        resizeTimer.Interval = 300
        AddHandler resizeTimer.Tick, AddressOf ResizeTimer_Tick
        AddHandler _form.Resize, AddressOf Form_Resize
        AddHandler SystemEvents.DisplaySettingsChanged, AddressOf SystemDisplayChanged

        _form.FillPanel.PerformLayout()
        Application.DoEvents()
        CalculateAndApplyLayout()
        isLayoutCalculated = True
    End Sub

    Private Sub SystemDisplayChanged(sender As Object, e As EventArgs)
        CalculateAndApplyLayout()
    End Sub

    Private Sub Form_Resize(sender As Object, e As EventArgs)
        If Not isLayoutCalculated Then Exit Sub
        resizeTimer.Stop()
        resizeTimer.Start()
    End Sub

    Private Sub ResizeTimer_Tick(sender As Object, e As EventArgs)
        resizeTimer.Stop()
        CalculateAndApplyLayout()
    End Sub

    Public Sub CalculateAndApplyLayout()
        Dim panelWidth As Integer = _form.ClientSize.Width
        Dim panelHeight As Integer = _form.ClientSize.Height

        If panelWidth < 200 OrElse panelHeight < 200 Then Exit Sub

        Dim widthScale As Single = CSng(panelWidth) / ORIGINAL_WIDTH
        Dim heightScale As Single = CSng(panelHeight) / ORIGINAL_HEIGHT
        Dim scaleFactor As Single = Math.Max(0.75F, Math.Min(widthScale, heightScale))

        _form.FillPanel.Size = New Size(panelWidth, panelHeight)
        _form.FillPanel.Location = New Point(0, 0)

        Dim marginX As Integer = Math.Max(14, CInt(panelWidth * 0.01))
        Dim contentW As Integer = panelWidth - (marginX * 2)

        ' 1. Title
        _form.ViewFamilylbl.Location = New Point(marginX, Math.Max(12, CInt(panelHeight * 0.018)))
        _form.ViewFamilylbl.Font = New Font("Arial", 20.25F * scaleFactor, FontStyle.Bold)

        ' 2. Household Info Banner (large readable labels for all users)
        Dim bannerY As Integer = _form.ViewFamilylbl.Bottom + 8
        Dim bannerH As Integer = Math.Max(72, CInt(panelHeight * 0.085))
        _form.pnlHouseholdInfo.Location = New Point(marginX, bannerY)
        _form.pnlHouseholdInfo.Size = New Size(contentW, bannerH)

        Dim streetFontSize As Single = Math.Max(11.5F, 13.0F * scaleFactor)
        Dim detailFontSize As Single = Math.Max(10.5F, 12.0F * scaleFactor)
        _form.lblStreetValue.Font = New Font("Arial", streetFontSize, FontStyle.Bold)
        _form.lblStreetValue.Location = New Point(16, 10)
        _form.lblAddressDetailsValue.Font = New Font("Arial", detailFontSize, FontStyle.Bold)
        _form.lblAddressDetailsValue.Location = New Point(16, CInt(bannerH * 0.52))

        ' 3. Top DataGridView (Family Heads)
        Dim topGridY As Integer = bannerY + bannerH + 10
        Dim btnHeight As Integer = Math.Max(38, CInt(panelHeight * 0.044))
        Dim btnY As Integer = panelHeight - btnHeight - Math.Max(16, CInt(panelHeight * 0.025))
        Dim remainingH As Integer = btnY - topGridY - 14
        Dim topGridH As Integer = Math.Max(150, CInt(remainingH * 0.38))

        _form.dgvFamilyHeads.Location = New Point(marginX, topGridY)
        _form.dgvFamilyHeads.Size = New Size(contentW, topGridH)

        ' 4. Bottom Split Section (Family Members Left + Ayuda Claimed History Right)
        Dim headerRowY As Integer = topGridY + topGridH + 12
        Dim gapX As Integer = Math.Max(16, CInt(panelWidth * 0.012))
        Dim leftW As Integer = CInt((contentW - gapX) * 0.48)
        Dim rightX As Integer = marginX + leftW + gapX
        Dim rightW As Integer = contentW - leftW - gapX
        Dim bottomGridY As Integer = headerRowY + 32
        Dim bottomGridH As Integer = Math.Max(150, btnY - bottomGridY - 14)

        Dim subHeaderFontSize As Single = Math.Max(10.5F, 12.0F * scaleFactor)
        _form.lblFamilyMembers.Font = New Font("Arial", subHeaderFontSize, FontStyle.Bold)
        _form.lblFamilyMembers.Location = New Point(marginX, headerRowY + 2)

        Dim movedBtnW As Integer = Math.Max(205, CInt(leftW * 0.36))
        _form.btnShowMovedOut.Size = New Size(movedBtnW, 28)
        _form.btnShowMovedOut.Location = New Point(marginX + leftW - movedBtnW, headerRowY - 2)
        _form.btnShowMovedOut.Font = New Font("Arial", Math.Max(8.5F, 9.5F * scaleFactor), FontStyle.Bold)
        _form.btnShowMovedOut.Cursor = Cursors.Hand

        _form.dgvFamilyMembers.Location = New Point(marginX, bottomGridY)
        _form.dgvFamilyMembers.Size = New Size(leftW, bottomGridH)

        _form.lblMemberAyudas.Font = New Font("Arial", subHeaderFontSize, FontStyle.Bold)
        _form.lblMemberAyudas.Location = New Point(rightX, headerRowY + 2)

        Dim searchW As Integer = Math.Max(150, CInt(rightW * 0.32))
        _form.txtSearchAyuda.Size = New Size(searchW, 24)
        _form.txtSearchAyuda.Location = New Point(rightX + rightW - searchW, headerRowY)
        _form.txtSearchAyuda.Font = New Font("Arial", Math.Max(9.5F, 10.5F * scaleFactor), FontStyle.Regular)

        _form.lblSearchAyuda.Font = New Font("Arial", Math.Max(9.5F, 10.5F * scaleFactor), FontStyle.Bold)
        _form.lblSearchAyuda.Location = New Point(_form.txtSearchAyuda.Left - _form.lblSearchAyuda.Width - 6, headerRowY + 3)

        _form.dgvMemberAyudas.Location = New Point(rightX, bottomGridY)
        _form.dgvMemberAyudas.Size = New Size(rightW, bottomGridH)

        ' 5. Bottom Action Buttons
        Dim btnWidth As Integer = Math.Max(150, CInt(panelWidth * 0.117))
        _form.btnEditFamily.Location = New Point(CInt(panelWidth * 0.16), btnY)
        _form.btnEditFamily.Size = New Size(btnWidth, btnHeight)
        _form.btnEditFamily.Font = New Font("Arial Narrow", 11.25F * scaleFactor, FontStyle.Bold)
        _form.btnEditFamily.Cursor = Cursors.Hand

        _form.btnBack.Location = New Point(CInt(panelWidth * 0.71), btnY)
        _form.btnBack.Size = New Size(btnWidth, btnHeight)
        _form.btnBack.Font = New Font("Arial Narrow", 11.25F * scaleFactor, FontStyle.Bold)
        _form.btnBack.Cursor = Cursors.Hand
    End Sub

    Public Sub Cleanup()
        resizeTimer.Stop()
        RemoveHandler SystemEvents.DisplaySettingsChanged, AddressOf SystemDisplayChanged
    End Sub
End Class
