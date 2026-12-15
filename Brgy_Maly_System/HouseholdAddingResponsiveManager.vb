Imports System.Drawing.Drawing2D
Imports Microsoft.Win32

''' <summary>
''' Responsive UI Manager specifically for HouseholdAdding_Form
''' Clean 6-field layout with Street Name dropdown + side Others textbox (TabIndex 0/1)
''' </summary>
Public Class HouseholdAddingResponsiveManager
    Private Const ORIGINAL_WIDTH As Integer = 1700
    Private Const ORIGINAL_HEIGHT As Integer = 1004

    Private ReadOnly _form As HouseholdAdding_Form
    Private resizeTimer As New System.Windows.Forms.Timer()
    Private isLayoutCalculated As Boolean = False

    Public Sub New(form As HouseholdAdding_Form)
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
        If panelWidth < 100 OrElse panelHeight < 100 Then Exit Sub

        Dim widthScale As Single = CSng(panelWidth) / ORIGINAL_WIDTH
        Dim heightScale As Single = CSng(panelHeight) / ORIGINAL_HEIGHT
        Dim scaleFactor As Single = Math.Min(widthScale, heightScale)

        _form.FillPanel.Size = New Size(panelWidth, panelHeight)
        _form.FillPanel.Location = New Point(0, 0)

        PositionTitleSection(scaleFactor)
        PositionFormFields(scaleFactor)
        PositionActionButtons(panelWidth, scaleFactor)
    End Sub

    Private Sub PositionTitleSection(scaleFactor As Single)
        _form.AddHouseholdlbl.Location = New Point(CInt(20 * scaleFactor), CInt(40 * scaleFactor))
        _form.AddHouseholdlbl.Font = New Font("Arial", Math.Max(14.0F, 20.25F * scaleFactor), FontStyle.Bold)
        _form.AddHouseholdlbl.Anchor = AnchorStyles.Top Or AnchorStyles.Left
    End Sub

    Private Sub PositionFormFields(scaleFactor As Single)
        Dim leftX As Integer = CInt(53 * scaleFactor)
        Dim rightX As Integer = CInt(960 * scaleFactor)
        Dim leftFieldWidth As Integer = CInt(702 * scaleFactor)
        Dim rightFieldWidth As Integer = CInt(560 * scaleFactor)

        Dim labelFontSize As Single = Math.Max(9.0F, 12.0F * scaleFactor)
        Dim fieldFontSize As Single = Math.Max(11.0F, 16.0F * scaleFactor)
        Dim fieldHeight As Integer = Math.Max(28, CInt(35 * scaleFactor))

        ' Row 1 Left: Street Name Dropdown + Side Others TextBox
        _form.StreetNamelbl.Location = New Point(leftX, CInt(133 * scaleFactor))
        _form.StreetNamelbl.Font = New Font("Arial", labelFontSize, FontStyle.Bold)

        Dim comboWidth As Integer = CInt(360 * scaleFactor)
        Dim otherWidth As Integer = CInt(330 * scaleFactor)
        Dim otherX As Integer = leftX + comboWidth + CInt(12 * scaleFactor)

        _form.cbStreetName.Location = New Point(leftX, CInt(155 * scaleFactor))
        _form.cbStreetName.Size = New Size(comboWidth, fieldHeight)
        _form.cbStreetName.Font = New Font("Arial", fieldFontSize, FontStyle.Regular)

        _form.txtOtherStreetName.Location = New Point(otherX, CInt(155 * scaleFactor))
        _form.txtOtherStreetName.Size = New Size(otherWidth, fieldHeight)
        _form.txtOtherStreetName.Font = New Font("Arial", fieldFontSize, FontStyle.Regular)

        ' Row 1 Right: House Number
        _form.HouseNumberlbl.Location = New Point(rightX, CInt(133 * scaleFactor))
        _form.HouseNumberlbl.Font = New Font("Arial", labelFontSize, FontStyle.Bold)
        _form.txtHouseNumber.Location = New Point(rightX, CInt(155 * scaleFactor))
        _form.txtHouseNumber.Size = New Size(rightFieldWidth, fieldHeight)
        _form.txtHouseNumber.Font = New Font("Arial", fieldFontSize, FontStyle.Regular)

        ' Row 2 Left: Block Number
        _form.BlockNumlbl.Location = New Point(leftX, CInt(275 * scaleFactor))
        _form.BlockNumlbl.Font = New Font("Arial", labelFontSize, FontStyle.Bold)
        _form.txtBlockNumber.Location = New Point(leftX, CInt(297 * scaleFactor))
        _form.txtBlockNumber.Size = New Size(leftFieldWidth, fieldHeight)
        _form.txtBlockNumber.Font = New Font("Arial", fieldFontSize, FontStyle.Regular)

        ' Row 2 Right: Lot Number
        _form.LotNumberlbl.Location = New Point(rightX, CInt(275 * scaleFactor))
        _form.LotNumberlbl.Font = New Font("Arial", labelFontSize, FontStyle.Bold)
        _form.txtLotNumber.Location = New Point(rightX, CInt(297 * scaleFactor))
        _form.txtLotNumber.Size = New Size(rightFieldWidth, fieldHeight)
        _form.txtLotNumber.Font = New Font("Arial", fieldFontSize, FontStyle.Regular)

        ' Row 3 Left: Phase Number
        _form.PhaseNumberlbl.Location = New Point(leftX, CInt(417 * scaleFactor))
        _form.PhaseNumberlbl.Font = New Font("Arial", labelFontSize, FontStyle.Bold)
        _form.txtPhaseNumber.Location = New Point(leftX, CInt(439 * scaleFactor))
        _form.txtPhaseNumber.Size = New Size(leftFieldWidth, fieldHeight)
        _form.txtPhaseNumber.Font = New Font("Arial", fieldFontSize, FontStyle.Regular)

        ' Row 3 Right: Area Number
        _form.AreaNumberlbl.Location = New Point(rightX, CInt(417 * scaleFactor))
        _form.AreaNumberlbl.Font = New Font("Arial", labelFontSize, FontStyle.Bold)
        _form.txtAreaNumber.Location = New Point(rightX, CInt(439 * scaleFactor))
        _form.txtAreaNumber.Size = New Size(rightFieldWidth, fieldHeight)
        _form.txtAreaNumber.Font = New Font("Arial", fieldFontSize, FontStyle.Regular)
    End Sub

    Private Sub PositionActionButtons(panelWidth As Integer, scaleFactor As Single)
        Dim btnWidth As Integer = CInt(210 * scaleFactor)
        Dim btnHeight As Integer = Math.Max(36, CInt(46 * scaleFactor))
        Dim btnX As Integer = (panelWidth - btnWidth) \ 2
        Dim btnY As Integer = CInt(600 * scaleFactor)

        _form.BtnAddNewHousehold.Location = New Point(btnX, btnY)
        _form.BtnAddNewHousehold.Size = New Size(btnWidth, btnHeight)
        _form.BtnAddNewHousehold.Font = New Font("Arial Narrow", Math.Max(9.5F, 12.0F * scaleFactor), FontStyle.Bold)
    End Sub

    Public Sub Cleanup()
        resizeTimer.Stop()
        RemoveHandler SystemEvents.DisplaySettingsChanged, AddressOf SystemDisplayChanged
    End Sub
End Class
