Public Class frmThongKeSL

    Private Sub btnThongKe_Click(sender As Object, e As EventArgs) Handles btnThongKe.Click
        Dim trangThai As String = "Đang kinh doanh"
        Dim sql As String = "SELECT TenSP, SoLuongTon FROM SanPham WHERE TrangThai = N'" & trangThai & "'"

        ToanCuc.thuVien.ganNguonDataGridView(dgvHienThi, sql)

        dgvHienThi.AutoGenerateColumns = True
        dgvHienThi.RowHeadersVisible = False

        dgvHienThi.Columns(0).HeaderText = "Tên sản phẩm"
        dgvHienThi.Columns(1).HeaderText = "Số lượng tồn"

        dgvHienThi.Columns(0).Width = 350
        dgvHienThi.Columns(1).Width = 218

    End Sub

    Private Sub btnXuat_Click(sender As Object, e As EventArgs) Handles btnXuat.Click
        Dim saveFile As New SaveFileDialog()
        saveFile.Filter = "Excel File (*.xlsx)|*.xlsx"
        saveFile.FileName = "ThongKeSoLuonTon.xlsx"

        If saveFile.ShowDialog() = DialogResult.OK Then
            Dim filePath = saveFile.FileName
            ToanCuc.thuVien.ExportDataGridViewToXLSX(dgvHienThi, filePath)
        End If
    End Sub

    Private Sub btnDong_Click(sender As Object, e As EventArgs) Handles btnDong.Click
        Me.Close()
    End Sub
End Class