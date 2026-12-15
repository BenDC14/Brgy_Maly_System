Imports System.Windows.Forms

''' <summary>
''' Helper class for DataGridView configuration
''' Reduces code duplication across forms
''' </summary>
Public Class DataGridViewHelper

    ''' <summary>
    ''' Apply standard styling to DataGridView with null and disposal safety guards
    ''' </summary>
    Public Shared Sub ApplyStandardStyling(dgv As DataGridView)
        If dgv Is Nothing OrElse dgv.IsDisposed OrElse dgv.Disposing Then Return

        Try
            dgv.AutoGenerateColumns = False
            dgv.Columns.Clear()
            dgv.ReadOnly = False
            dgv.AllowUserToAddRows = False
            dgv.AllowUserToDeleteRows = False
            dgv.RowHeadersVisible = False

            ' === STYLING ===
            dgv.BackgroundColor = Color.FromArgb(181, 255, 124)
            dgv.GridColor = Color.FromArgb(180, 180, 180)
            dgv.ColumnHeadersHeight = 36
            dgv.RowTemplate.Height = 34

            ' === COLUMN HEADERS STYLING ===
            If dgv.ColumnHeadersDefaultCellStyle IsNot Nothing Then
                dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(60, 137, 66)
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
                dgv.ColumnHeadersDefaultCellStyle.Font = New Font("Arial", 11.5F, FontStyle.Bold)
                dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            End If

            ' === ROW STYLING ===
            If dgv.DefaultCellStyle IsNot Nothing Then
                dgv.DefaultCellStyle.Font = New Font("Arial", 11.0F)
                dgv.DefaultCellStyle.ForeColor = Color.Black
                dgv.DefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240)
                dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
                dgv.DefaultCellStyle.Padding = New Padding(5, 2, 5, 2)
                dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(100, 200, 120)
                dgv.DefaultCellStyle.SelectionForeColor = Color.Black
            End If

            ' === ALTERNATE ROW COLOR ===
            If dgv.AlternatingRowsDefaultCellStyle IsNot Nothing Then
                dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(225, 225, 225)
            End If

        Catch ex As Exception
            Debug.WriteLine("ApplyStandardStyling error: " & ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' Add a text column to DataGridView
    ''' </summary>
    Public Shared Sub AddTextColumn(dgv As DataGridView, name As String, headerText As String,
                                    dataPropertyName As String, width As Integer, Optional isReadOnly As Boolean = True)
        If dgv Is Nothing OrElse dgv.IsDisposed OrElse dgv.Disposing Then Return

        Try
            dgv.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = name,
                .HeaderText = headerText,
                .DataPropertyName = dataPropertyName,
                .Width = width,
                .ReadOnly = isReadOnly
            })
        Catch ex As Exception
            Debug.WriteLine("AddTextColumn error: " & ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' Add a button column to DataGridView
    ''' </summary>
    Public Shared Sub AddButtonColumn(dgv As DataGridView, name As String, headerText As String,
                                      buttonText As String, width As Integer)
        If dgv Is Nothing OrElse dgv.IsDisposed OrElse dgv.Disposing Then Return

        Try
            Dim btnColumn As New DataGridViewButtonColumn With {
                .Name = name,
                .HeaderText = headerText,
                .Text = buttonText,
                .UseColumnTextForButtonValue = True,
                .Width = width
            }
            dgv.Columns.Add(btnColumn)
        Catch ex As Exception
            Debug.WriteLine("AddButtonColumn error: " & ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' Populates standard page-size choices (10, 20, 50, 100) into a ComboBox.
    ''' </summary>
    Public Shared Sub InitPageSizeComboBox(cbPageSize As ComboBox, Optional defaultSize As Integer = 20)
        If cbPageSize Is Nothing Then Return
        cbPageSize.Items.Clear()
        cbPageSize.Items.AddRange(New Object() {"10", "20", "50", "100"})
        cbPageSize.DropDownStyle = ComboBoxStyle.DropDownList
        Dim targetText As String = defaultSize.ToString()
        Dim idx As Integer = cbPageSize.FindStringExact(targetText)
        cbPageSize.SelectedIndex = If(idx >= 0, idx, 1)
    End Sub

    ''' <summary>
    ''' Responsively positions controls inside a pagination bar below a DataGridView.
    ''' </summary>
    Public Shared Sub LayoutPaginationBar(
            pnlPagination As Panel,
            lblShowingInfo As Label,
            lblPageSize As Label,
            cbPageSize As ComboBox,
            btnFirstPage As Button,
            btnPrevPage As Button,
            lblPageInfo As Label,
            btnNextPage As Button,
            btnLastPage As Button,
            dgv As DataGridView,
            panelHeight As Integer,
            scaleFactor As Single)

        If pnlPagination Is Nothing OrElse dgv Is Nothing Then Return

        Dim pagH As Integer = Math.Max(40, CInt(panelHeight * 0.044))
        pnlPagination.Location = New Point(dgv.Left, dgv.Bottom + 6)
        pnlPagination.Size = New Size(dgv.Width, pagH)

        Dim w As Integer = pnlPagination.Width
        Dim h As Integer = pnlPagination.Height
        Dim fSize As Single = Math.Max(8.5F, Math.Min(10.5F, 10.0F * scaleFactor))
        Dim infoFont As New Font("Arial", fSize, FontStyle.Bold)
        Dim btnFont As New Font("Arial", Math.Max(8.5F, fSize - 0.5F), FontStyle.Bold)

        Dim btnW As Integer = Math.Max(68, CInt(76 * scaleFactor))
        Dim btnH As Integer = Math.Max(28, Math.Min(34, h - 8))
        Dim btnY As Integer = CInt((h - btnH) / 2)
        Dim pageLblW As Integer = Math.Max(95, CInt(115 * scaleFactor))
        Dim cbW As Integer = Math.Max(58, CInt(66 * scaleFactor))

        Dim rightX As Integer = w - 8

        btnLastPage.Size = New Size(btnW, btnH)
        btnLastPage.Location = New Point(rightX - btnW, btnY)
        btnLastPage.Font = btnFont
        rightX = btnLastPage.Left - 6

        btnNextPage.Size = New Size(btnW, btnH)
        btnNextPage.Location = New Point(rightX - btnW, btnY)
        btnNextPage.Font = btnFont
        rightX = btnNextPage.Left - 8

        lblPageInfo.AutoSize = False
        lblPageInfo.TextAlign = ContentAlignment.MiddleCenter
        lblPageInfo.Size = New Size(pageLblW, btnH)
        lblPageInfo.Location = New Point(rightX - pageLblW, btnY)
        lblPageInfo.Font = infoFont
        rightX = lblPageInfo.Left - 8

        btnPrevPage.Size = New Size(btnW, btnH)
        btnPrevPage.Location = New Point(rightX - btnW, btnY)
        btnPrevPage.Font = btnFont
        rightX = btnPrevPage.Left - 6

        btnFirstPage.Size = New Size(btnW, btnH)
        btnFirstPage.Location = New Point(rightX - btnW, btnY)
        btnFirstPage.Font = btnFont
        rightX = btnFirstPage.Left - 14

        cbPageSize.Width = cbW
        cbPageSize.Font = New Font("Arial", fSize, FontStyle.Regular)
        cbPageSize.Location = New Point(rightX - cbW, CInt((h - cbPageSize.Height) / 2))
        rightX = cbPageSize.Left - 6

        lblPageSize.Font = infoFont
        lblPageSize.Location = New Point(rightX - lblPageSize.PreferredWidth, CInt((h - lblPageSize.PreferredHeight) / 2))

        lblShowingInfo.Font = infoFont
        lblShowingInfo.Location = New Point(8, CInt((h - lblShowingInfo.PreferredHeight) / 2))
    End Sub

    ''' <summary>
    ''' Updates labels and enabled/disabled button states on a pagination bar.
    ''' </summary>
    Public Shared Sub UpdatePaginationUI(
            lblShowingInfo As Label,
            lblPageInfo As Label,
            btnFirstPage As Button,
            btnPrevPage As Button,
            btnNextPage As Button,
            btnLastPage As Button,
            currentPage As Integer,
            pageSize As Integer,
            totalRecords As Integer,
            ByRef outTotalPages As Integer)

        outTotalPages = Math.Max(1, CInt(Math.Ceiling(totalRecords / CDbl(Math.Max(1, pageSize)))))
        Dim clampedPage As Integer = Math.Max(1, Math.Min(currentPage, outTotalPages))

        If totalRecords <= 0 Then
            lblShowingInfo.Text = "Showing 0 of 0 records"
        Else
            Dim startRow As Integer = ((clampedPage - 1) * pageSize) + 1
            Dim endRow As Integer = Math.Min(clampedPage * pageSize, totalRecords)
            lblShowingInfo.Text = $"Showing {startRow}–{endRow} of {totalRecords} record(s)"
        End If

        lblPageInfo.Text = $"Page {clampedPage} of {outTotalPages}"

        Dim canGoBack As Boolean = (clampedPage > 1)
        Dim canGoNext As Boolean = (clampedPage < outTotalPages)

        StylePageButton(btnFirstPage, canGoBack)
        StylePageButton(btnPrevPage, canGoBack)
        StylePageButton(btnNextPage, canGoNext)
        StylePageButton(btnLastPage, canGoNext)
    End Sub

    Private Shared Sub StylePageButton(btn As Button, isEnabled As Boolean)
        If btn Is Nothing Then Return
        btn.Enabled = isEnabled
        If isEnabled Then
            btn.BackColor = Color.FromArgb(60, 137, 66)
            btn.ForeColor = Color.White
        Else
            btn.BackColor = Color.FromArgb(212, 224, 215)
            btn.ForeColor = Color.FromArgb(120, 130, 125)
        End If
    End Sub

End Class
