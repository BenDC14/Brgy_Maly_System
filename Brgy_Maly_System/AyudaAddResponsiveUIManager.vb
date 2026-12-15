Imports Microsoft.Win32

''' <summary>
''' Responsive UI Manager for AyudaAdd_Form.
''' All positions derived 100% from AyudaAdd_Form.Designer.vb ground truth.
''' </summary>
Public Class AyudaAddResponsiveUIManager

    Private Const ORIGINAL_WIDTH As Integer = 1700
    Private Const ORIGINAL_HEIGHT As Integer = 1004

    Private ReadOnly _form As AyudaAdd_Form
    Private resizeTimer As New System.Windows.Forms.Timer()
    Private isLayoutCalculated As Boolean = False

    Public Sub New(form As AyudaAdd_Form)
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
        Dim pw As Integer = _form.ClientSize.Width
        Dim ph As Integer = _form.ClientSize.Height
        If pw < 100 OrElse ph < 100 Then Exit Sub

        Dim widthScale As Single = CSng(pw) / ORIGINAL_WIDTH
        Dim heightScale As Single = CSng(ph) / ORIGINAL_HEIGHT
        Dim sf As Single = Math.Max(0.75F, Math.Min(widthScale, heightScale))

        _form.FillPanel.Size = New Size(pw, ph)
        _form.FillPanel.Location = New Point(0, 0)

        Dim mX As Integer = Math.Max(20, CInt(pw * 0.024))
        Dim contentW As Integer = pw - (mX * 2)

        ' ─── ZONE 1: Header & Search + TOP Ayudas DataGridView (compact height + clean margins) ──
        _form.lblNewAyuda.Location = New Point(mX, CInt(ph * 0.014))
        _form.lblNewAyuda.Font = New Font("Arial", Math.Max(14.0F, 20.0F * sf), FontStyle.Bold)

        Dim topSearchW As Integer = Math.Max(200, CInt(pw * 0.19))
        _form.txtSearch.Location = New Point(pw - mX - topSearchW, CInt(ph * 0.013))
        _form.txtSearch.Size = New Size(topSearchW, Math.Max(30, CInt(ph * 0.036)))
        _form.txtSearch.Font = New Font("Arial", Math.Max(11.0F, 16.0F * sf), FontStyle.Regular)

        _form.lblSearch.Font = New Font("Arial", Math.Max(11.0F, 16.0F * sf), FontStyle.Bold)
        _form.lblSearch.Location = New Point(_form.txtSearch.Left - _form.lblSearch.Width - 8, CInt(ph * 0.017))

        Dim topDgvY As Integer = Math.Max(_form.lblNewAyuda.Bottom + 8, CInt(ph * 0.056))
        Dim topDgvH As Integer = Math.Max(130, CInt(ph * 0.185))
        _form.dgvAyudas.Location = New Point(mX, topDgvY)
        _form.dgvAyudas.Size = New Size(contentW, topDgvH)
        _form.dgvAyudas.ColumnHeadersHeight = Math.Max(28, CInt(36 * sf))
        _form.dgvAyudas.RowTemplate.Height = Math.Max(26, CInt(32 * sf))
        _form.dgvAyudas.DefaultCellStyle.Font = New Font("Arial", Math.Max(10.0F, 12.0F * sf), FontStyle.Regular)
        _form.dgvAyudas.ColumnHeadersDefaultCellStyle.Font = New Font("Arial", Math.Max(10.5F, 12.5F * sf), FontStyle.Bold)

        Dim line1Y As Integer = topDgvY + topDgvH + CInt(ph * 0.012)
        _form.LinePnl1.Location = New Point(mX, line1Y)
        _form.LinePnl1.Size = New Size(contentW, 2)

        ' ─── ZONE 2: MIDDLE Compact 3-Row Form Strip (20/18/16 standard typography) ───────
        Dim gapX As Integer = Math.Max(18, CInt(pw * 0.016))
        Dim colW As Integer = CInt((contentW - (gapX * 2)) / 3)
        Dim col1X As Integer = mX
        Dim col2X As Integer = col1X + colW + gapX
        Dim col3X As Integer = col2X + colW + gapX

        Dim lblFont As New Font("Arial", Math.Max(11.0F, 16.0F * sf), FontStyle.Bold)
        Dim inputFont As New Font("Arial", Math.Max(11.0F, 16.0F * sf), FontStyle.Regular)
        Dim dtpFont As New Font("Arial", Math.Max(10.5F, 14.5F * sf), FontStyle.Regular)
        Dim inH As Integer = Math.Max(32, CInt(ph * 0.038))
        Dim lblGap As Integer = Math.Max(22, CInt(ph * 0.026))

        Dim r1LblY As Integer = line1Y + CInt(ph * 0.012)
        Dim r1InY As Integer = r1LblY + lblGap

        ' Row 1: Giver | Program Name | Resident Category
        _form.lblAyudaGiver.Location = New Point(col1X, r1LblY)
        _form.lblAyudaGiver.Font = lblFont
        _form.txtResidentType.Location = New Point(col1X, r1InY)
        _form.txtResidentType.Size = New Size(colW, inH)
        _form.txtResidentType.Font = inputFont

        _form.lblProgramName.Location = New Point(col2X, r1LblY)
        _form.lblProgramName.Font = lblFont
        _form.txtQuantity.Location = New Point(col2X, r1InY)
        _form.txtQuantity.Size = New Size(colW, inH)
        _form.txtQuantity.Font = inputFont

        _form.lblCategories.Location = New Point(col3X, r1LblY)
        _form.lblCategories.Font = lblFont
        _form.cbcategories.Location = New Point(col3X, r1InY)
        _form.cbcategories.Size = New Size(colW, inH)
        _form.cbcategories.Font = inputFont

        ' Row 2: Assistance Type (+ Others) | Assistance Provision | Target Slots + Start + End
        Dim r2LblY As Integer = r1InY + inH + CInt(ph * 0.01)
        Dim r2InY As Integer = r2LblY + lblGap

        _form.lblAssistanceType.Location = New Point(col1X, r2LblY)
        _form.lblAssistanceType.Font = lblFont
        Dim cbAssistW As Integer = CInt(colW * 0.65)
        _form.cbAssistanceType.Location = New Point(col1X, r2InY)
        _form.cbAssistanceType.Size = New Size(cbAssistW, inH)
        _form.cbAssistanceType.Font = inputFont
        _form.txtOthers.Location = New Point(col1X + cbAssistW + 8, r2InY)
        _form.txtOthers.Size = New Size(colW - cbAssistW - 8, inH)
        _form.txtOthers.Font = inputFont

        _form.lblAssistanceProvision.Location = New Point(col2X, r2LblY)
        _form.lblAssistanceProvision.Font = lblFont
        _form.txtAssistanceProvision.Location = New Point(col2X, r2InY)
        _form.txtAssistanceProvision.Size = New Size(colW, inH)
        _form.txtAssistanceProvision.Font = inputFont

        Dim slotW As Integer = Math.Max(95, CInt(colW * 0.22))
        Dim dtpGap As Integer = 10
        Dim dtpW As Integer = CInt((colW - slotW - (dtpGap * 2)) / 2)
        Dim startX As Integer = col3X + slotW + dtpGap
        Dim endX As Integer = startX + dtpW + dtpGap

        _form.lblTargetSlots.Location = New Point(col3X, r2LblY)
        _form.lblTargetSlots.Font = lblFont
        _form.txtTargetSlots.Location = New Point(col3X, r2InY)
        _form.txtTargetSlots.Size = New Size(slotW, inH)
        _form.txtTargetSlots.Font = inputFont

        _form.AyudaStartLbl.Location = New Point(startX, r2LblY)
        _form.AyudaStartLbl.Font = lblFont
        _form.AyudaStartDTP.Location = New Point(startX, r2InY)
        _form.AyudaStartDTP.Size = New Size(dtpW, inH)
        _form.AyudaStartDTP.Font = dtpFont

        _form.AyudaEndLbl.Location = New Point(endX, r2LblY)
        _form.AyudaEndLbl.Font = lblFont
        _form.AyudaEndDTP.Location = New Point(endX, r2InY)
        _form.AyudaEndDTP.Size = New Size(col3X + colW - endX, inH)
        _form.AyudaEndDTP.Font = dtpFont

        ' Row 3: Active radios + Beneficiary Search + Select All / Clear / Save / Print-Export
        Dim r3Y As Integer = r2InY + inH + CInt(ph * 0.014)
        Dim btnH As Integer = Math.Max(36, CInt(ph * 0.044))
        Dim btnFont As New Font("Arial", Math.Max(10.5F, 14.5F * sf), FontStyle.Bold)

        _form.lblAvailOrActive.Font = lblFont
        _form.lblAvailOrActive.Location = New Point(col1X, r3Y + CInt((btnH - _form.lblAvailOrActive.Height) / 2))
        _form.rbIsActiveYes.Font = New Font("Arial", Math.Max(11.0F, 15.0F * sf), FontStyle.Regular)
        _form.rbIsActiveYes.Location = New Point(_form.lblAvailOrActive.Right + 10, r3Y + CInt((btnH - _form.rbIsActiveYes.Height) / 2))
        _form.rbIsActiveNo.Font = New Font("Arial", Math.Max(11.0F, 15.0F * sf), FontStyle.Regular)
        _form.rbIsActiveNo.Location = New Point(_form.rbIsActiveYes.Right + 10, r3Y + CInt((btnH - _form.rbIsActiveNo.Height) / 2))

        _form.lblsearchresi.Font = lblFont
        Dim searchResX As Integer = Math.Max(_form.rbIsActiveNo.Right + 14, CInt(pw * 0.23))
        _form.lblsearchresi.Location = New Point(searchResX, r3Y + CInt((btnH - _form.lblsearchresi.Height) / 2))

        Dim printBtnW As Integer = Math.Max(160, CInt(pw * 0.145))
        Dim saveBtnW As Integer = Math.Max(120, CInt(pw * 0.105))
        Dim clrBtnW As Integer = Math.Max(110, CInt(pw * 0.09))
        Dim selAllBtnW As Integer = Math.Max(115, CInt(pw * 0.095))

        _form.btnPrintExport.Size = New Size(printBtnW, btnH)
        _form.btnPrintExport.Location = New Point(pw - mX - printBtnW, r3Y)
        _form.btnPrintExport.Font = btnFont
        _form.btnPrintExport.Cursor = Cursors.Hand

        _form.btnSave.Size = New Size(saveBtnW, btnH)
        _form.btnSave.Location = New Point(_form.btnPrintExport.Left - saveBtnW - 8, r3Y)
        _form.btnSave.Font = btnFont
        _form.btnSave.Cursor = Cursors.Hand

        _form.btnClearForm.Size = New Size(clrBtnW, btnH)
        _form.btnClearForm.Location = New Point(_form.btnSave.Left - clrBtnW - 8, r3Y)
        _form.btnClearForm.Font = btnFont
        _form.btnClearForm.Cursor = Cursors.Hand

        _form.btnSelectAll.Size = New Size(selAllBtnW, btnH)
        _form.btnSelectAll.Location = New Point(_form.btnClearForm.Left - selAllBtnW - 8, r3Y)
        _form.btnSelectAll.Font = btnFont
        _form.btnSelectAll.Cursor = Cursors.Hand

        Dim searchInputX As Integer = _form.lblsearchresi.Right + 8
        Dim searchInputW As Integer = Math.Max(130, _form.btnSelectAll.Left - searchInputX - 12)
        _form.txtsearchresi.Location = New Point(searchInputX, r3Y + CInt((btnH - inH) / 2))
        _form.txtsearchresi.Size = New Size(searchInputW, inH)
        _form.txtsearchresi.Font = inputFont

        _form.btnEdit.Visible = False
        _form.CLBTargetPeople.Visible = False

        Dim line2Y As Integer = r3Y + btnH + CInt(ph * 0.012)
        _form.LinePnl2.Location = New Point(mX, line2Y)
        _form.LinePnl2.Size = New Size(contentW, 2)

        ' ─── ZONE 3: BOTTOM Full-Width Beneficiaries Table (clean margins & fitted size) ──
        Dim botDgvY As Integer = line2Y + CInt(ph * 0.012)
        Dim botDgvH As Integer = Math.Max(180, ph - botDgvY - CInt(ph * 0.02))

        _form.dgvBeneficiaries.Location = New Point(mX, botDgvY)
        _form.dgvBeneficiaries.Size = New Size(contentW, botDgvH)
        _form.dgvBeneficiaries.ColumnHeadersHeight = Math.Max(32, CInt(40 * sf))
        _form.dgvBeneficiaries.RowTemplate.Height = Math.Max(30, CInt(36 * sf))
        _form.dgvBeneficiaries.DefaultCellStyle.Font = New Font("Arial", Math.Max(10.5F, 12.0F * sf), FontStyle.Regular)
        _form.dgvBeneficiaries.ColumnHeadersDefaultCellStyle.Font = New Font("Arial", Math.Max(10.5F, 12.5F * sf), FontStyle.Bold)

    End Sub

    Public Sub Cleanup()
        resizeTimer.Stop()
        RemoveHandler SystemEvents.DisplaySettingsChanged, AddressOf SystemDisplayChanged
        RemoveHandler _form.Resize, AddressOf Form_Resize
        RemoveHandler resizeTimer.Tick, AddressOf ResizeTimer_Tick
        resizeTimer.Dispose()
    End Sub

End Class
