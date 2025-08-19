Imports System.Net.Http.Headers
Imports Microsoft.Data.SqlClient

Public Class frmMatHang
    Private Sub frmMatHang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Cau hinh ListView
        dgvMatHang.AutoGenerateColumns = True
        dgvMatHang.RowHeadersVisible = False

        'Xoa cot cu
        dgvMatHang.Columns.Clear()

        'Lay du lieu
        ToanCuc.thuVien.ganNguonDataGridView(dgvMatHang, "SELECT * FROM SanPham")

        dgvMatHang.Columns(0).HeaderText = "Mã ĐT"
        dgvMatHang.Columns(1).HeaderText = "Tên ĐT"
        dgvMatHang.Columns(2).HeaderText = "Thương hiệu"
        dgvMatHang.Columns(3).HeaderText = "Giá bán"
        dgvMatHang.Columns(4).HeaderText = "Số lượng tồn"
        dgvMatHang.Columns(5).HeaderText = "Thông số kỹ thuật"
        dgvMatHang.Columns(6).HeaderText = "Trạng Thái"

        'Chỉnh độ rộng các cột
        dgvMatHang.Columns(0).Width = 100
        dgvMatHang.Columns(1).Width = 300
        dgvMatHang.Columns(2).Width = 140
        dgvMatHang.Columns(3).Width = 180
        dgvMatHang.Columns(4).Width = 150
        dgvMatHang.Columns(5).Width = 380
        dgvMatHang.Columns(6).Width = 150

    End Sub

    Private Sub dgvMatHang_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvMatHang.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvMatHang.Rows(e.RowIndex)
            rtbMoTaSP.Text = row.Cells("MoTa").Value.ToString()
        End If
    End Sub

    Private Sub btnTimKiem_Click(sender As Object, e As EventArgs) Handles btnTimKiem.Click
        ' Kiểm tra xem Tên điện thoại có được nhập không
        If IsNumeric(txtTimKiem.Text) And IsNumeric(txtGiaTienMin) And IsNumeric(txtGiaTienMax) Then
            MessageBox.Show("Vui lòng nhập tên điện thoại hoặc khoảng giá tiền để tìm kiếm để tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtTimKiem.Focus()
            txtGiaTienMin.Focus()
            txtGiaTienMax.Focus()
            Return
        End If

        ' Gọi hàm lấy dữ liệu
        Dim sql As String = "SELECT * FROM SanPham WHERE 1=1"

        If txtTimKiem.Text.Trim() <> "" Then
            sql &= " AND TenSP LIKE @TenSP"

        ElseIf txtGiaTienMin.Text.Trim() <> "" AndAlso txtGiaTienMax.Text.Trim() <> "" Then
            sql &= " AND GiaBan BETWEEN @GiaMin AND @GiaMax"
        End If
        Dim dt As DataTable = ToanCuc.thuVien.layDuLieuThamSo(sql, New SqlParameter("@TenSP", "%" & txtTimKiem.Text & "%"), New SqlParameter("@GiaMin", txtGiaTienMin.Text), New SqlParameter("@GiaMax", txtGiaTienMax.Text))

        ' Kiểm tra kết quả
        If dt.Rows.Count = 0 Then
            MessageBox.Show("Không tìm thấy mặt hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

        ' Hiển thị kết quả lên bảng
        dgvMatHang.DataSource = dt

    End Sub

    Private Sub btnDong_Click(sender As Object, e As EventArgs) Handles btnDong.Click
        Me.Close()
    End Sub
End Class