Imports System.Drawing.Drawing2D

''' <summary>
''' Reusable UI Utilities - Extracted from forms to avoid duplication
''' </summary>
Public Class UIUtilities

    ''' <summary>
    ''' Apply gradient background to panel
    ''' </summary>
    Public Shared Sub ApplyGradient(pnl As Control, startColorHex As String, endColorHex As String)
        Dim startColor = ColorTranslator.FromHtml(startColorHex)
        Dim endColor = ColorTranslator.FromHtml(endColorHex)

        Dim panelLocal = pnl

        AddHandler panelLocal.Paint, Sub(sender, e)
                                         If panelLocal.ClientRectangle.Width <= 0 OrElse panelLocal.ClientRectangle.Height <= 0 Then Return
                                         Using brush As New LinearGradientBrush(New Point(0, 0), New Point(panelLocal.Width, 0), startColor, endColor)
                                             e.Graphics.FillRectangle(brush, panelLocal.ClientRectangle)
                                         End Using
                                     End Sub
    End Sub

    ''' <summary>
    ''' Apply rounded corners to button
    ''' </summary>
    Public Shared Sub RoundButtonCorners(btn As Button, radius As Integer)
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

    ''' <summary>
    ''' Standardizes typography across forms:
    '''   - Head / Title labels: 20pt Bold
    '''   - Sub / Section labels: 18pt Bold
    '''   - Standard inputs, field labels, and buttons: 16pt (scaled proportionally to viewport)
    ''' Also ensures DataGridView columns fit cleanly inside the table without clipping actions.
    ''' </summary>
    Public Shared Sub ApplyStandardTypographyAndFitTables(root As Control, Optional isCompactModal As Boolean = False)
        If root Is Nothing OrElse root.IsDisposed Then Return

        Dim cw As Integer = Math.Max(320, root.ClientSize.Width)
        Dim ch As Integer = Math.Max(200, root.ClientSize.Height)
        Dim sf As Single = If(isCompactModal,
                              Math.Max(0.72F, Math.Min(1.0F, Math.Min(CSng(cw) / 540.0F, CSng(ch) / 360.0F))),
                              Math.Max(0.72F, Math.Min(1.0F, Math.Min(CSng(cw) / 1700.0F, CSng(ch) / 1004.0F))))

        Dim titleTarget As Single = Math.Max(14.0F, (If(isCompactModal, 18.0F, 20.0F)) * sf)
        Dim subTarget As Single = Math.Max(13.0F, (If(isCompactModal, 15.0F, 18.0F)) * sf)
        Dim stdTarget As Single = Math.Max(10.5F, (If(isCompactModal, 13.0F, 16.0F)) * sf)

        ApplyTypographyRecursive(root, sf, titleTarget, subTarget, stdTarget, isCompactModal)
    End Sub

    Private Shared Sub ApplyTypographyRecursive(container As Control,
                                                sf As Single,
                                                titleTarget As Single,
                                                subTarget As Single,
                                                stdTarget As Single,
                                                isCompactModal As Boolean)
        For Each ctrl As Control In container.Controls
            If ctrl Is Nothing OrElse ctrl.IsDisposed Then Continue For

            If TypeOf ctrl Is DataGridView Then
                Dim dgv = DirectCast(ctrl, DataGridView)
                FitDataGridViewColumns(dgv, sf)
            ElseIf TypeOf ctrl Is Panel AndAlso If(ctrl.Name, "").Equals("pnlPagination", StringComparison.OrdinalIgnoreCase) Then
                Continue For
            ElseIf TypeOf ctrl Is Label Then
                Dim lbl = DirectCast(ctrl, Label)
                Dim n As String = If(lbl.Name, "").ToLowerInvariant()
                Dim curSize As Single = If(lbl.Font IsNot Nothing, lbl.Font.Size, 12.0F)
                Dim isBold As Boolean = (lbl.Font IsNot Nothing AndAlso lbl.Font.Bold)
                Dim isTitle As Boolean = (curSize >= 17.5F AndAlso isBold) OrElse n.Contains("title") OrElse n.Contains("infolbl") OrElse n = "lblnewayuda"
                Dim isSection As Boolean = (Not isTitle) AndAlso isBold AndAlso (curSize >= 13.25F OrElse n.Contains("section") OrElse n.Contains("header") OrElse n.Contains("sub"))

                Dim targetSz As Single = If(isTitle, titleTarget, If(isSection, subTarget, stdTarget))
                If Not isTitle AndAlso Not isSection AndAlso targetSz < curSize Then targetSz = curSize
                Dim fam As String = If(lbl.Font IsNot Nothing, lbl.Font.FontFamily.Name, "Arial")
                Dim sty As FontStyle = If(lbl.Font IsNot Nothing, lbl.Font.Style, FontStyle.Regular)

                ' Keep AutoSize labels from colliding with a right-hand sibling if needed
                If lbl.AutoSize Then
                    Dim maxAllowedW As Integer = container.ClientSize.Width - lbl.Left - 8
                    For Each sib As Control In container.Controls
                        If sib IsNot lbl AndAlso sib.Visible AndAlso sib.Left > lbl.Left AndAlso
                           Math.Abs(sib.Top - lbl.Top) < Math.Max(22, lbl.Height) Then
                            maxAllowedW = Math.Min(maxAllowedW, sib.Left - lbl.Left - 6)
                        End If
                    Next
                    lbl.Font = New Font(fam, targetSz, sty)
                    While lbl.Width > maxAllowedW AndAlso targetSz > 10.5F AndAlso maxAllowedW > 40
                        targetSz -= 1.0F
                        lbl.Font = New Font(fam, targetSz, sty)
                    End While
                Else
                    lbl.Font = New Font(fam, targetSz, sty)
                End If

            ElseIf TypeOf ctrl Is TextBox OrElse TypeOf ctrl Is ComboBox OrElse
                   TypeOf ctrl Is DateTimePicker OrElse TypeOf ctrl Is NumericUpDown Then
                Dim fam As String = If(ctrl.Font IsNot Nothing, ctrl.Font.FontFamily.Name, "Arial")
                Dim sty As FontStyle = If(ctrl.Font IsNot Nothing, ctrl.Font.Style, FontStyle.Regular)
                Dim targetSz As Single = stdTarget
                If TypeOf ctrl Is DateTimePicker AndAlso ctrl.Width < CInt(190 * sf) Then
                    targetSz = Math.Min(targetSz, Math.Max(11.0F, 13.5F * sf))
                End If
                ctrl.Font = New Font(fam, targetSz, sty)
                If Not isCompactModal AndAlso TypeOf ctrl Is TextBox AndAlso Not DirectCast(ctrl, TextBox).Multiline Then
                    Dim minH As Integer = CInt(32 * sf)
                    If ctrl.Height < minH Then ctrl.Height = minH
                End If

            ElseIf TypeOf ctrl Is Button Then
                Dim btn = DirectCast(ctrl, Button)
                If btn.Tag IsNot Nothing AndAlso btn.Tag.ToString() = "KeepFont" Then Continue For
                Dim fam As String = If(btn.Font IsNot Nothing, btn.Font.FontFamily.Name, "Arial")
                Dim sty As FontStyle = If(btn.Font IsNot Nothing, btn.Font.Style, FontStyle.Bold)
                Dim targetSz As Single = Math.Min(stdTarget, Math.Max(10.5F, 14.5F * sf))
                btn.Font = New Font(fam, targetSz, sty)
                btn.AutoEllipsis = True

            ElseIf TypeOf ctrl Is CheckBox OrElse TypeOf ctrl Is RadioButton OrElse TypeOf ctrl Is CheckedListBox Then
                Dim fam As String = If(ctrl.Font IsNot Nothing, ctrl.Font.FontFamily.Name, "Arial")
                Dim sty As FontStyle = If(ctrl.Font IsNot Nothing, ctrl.Font.Style, FontStyle.Regular)
                ctrl.Font = New Font(fam, Math.Min(stdTarget, Math.Max(10.5F, 15.0F * sf)), sty)

            ElseIf TypeOf ctrl Is GroupBox Then
                Dim fam As String = If(ctrl.Font IsNot Nothing, ctrl.Font.FontFamily.Name, "Arial")
                ctrl.Font = New Font(fam, subTarget, FontStyle.Bold)
            End If

            If ctrl.HasChildren AndAlso Not (TypeOf ctrl Is DataGridView) AndAlso Not (TypeOf ctrl Is UserControl) Then
                ApplyTypographyRecursive(ctrl, sf, titleTarget, subTarget, stdTarget, isCompactModal)
            End If
        Next
    End Sub

    Public Shared Sub FitDataGridViewColumns(dgv As DataGridView, Optional sf As Single = 1.0F)
        If dgv Is Nothing OrElse dgv.IsDisposed Then Return
        Try
            If dgv.Columns.Count > 0 AndAlso dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None Then
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            End If
            For Each col As DataGridViewColumn In dgv.Columns
                If Not col.Visible Then Continue For
                If TypeOf col Is DataGridViewButtonColumn Then
                    col.MinimumWidth = Math.Max(95, CInt(105 * sf))
                End If
            Next
            If dgv.DefaultCellStyle IsNot Nothing Then
                Dim curCellSz As Single = If(dgv.DefaultCellStyle.Font IsNot Nothing, dgv.DefaultCellStyle.Font.Size, 10.5F)
                dgv.DefaultCellStyle.Font = New Font("Arial", Math.Max(curCellSz, 11.5F * sf), FontStyle.Regular)
            End If
            If dgv.ColumnHeadersDefaultCellStyle IsNot Nothing Then
                Dim curHdrSz As Single = If(dgv.ColumnHeadersDefaultCellStyle.Font IsNot Nothing, dgv.ColumnHeadersDefaultCellStyle.Font.Size, 11.0F)
                dgv.ColumnHeadersDefaultCellStyle.Font = New Font("Arial", Math.Max(curHdrSz, 12.0F * sf), FontStyle.Bold)
            End If
        Catch
        End Try
    End Sub

End Class
