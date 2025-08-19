Public Class frmSuaThongTinSP
    Private Sub frmSuaThongTinSP_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvHienThi.AutoGenerateColumns = True
        dgvHienThi.RowHeadersVisible = False

        'Xoa cot cu
        dgvHienThi.Columns.Clear()

        'Lay du lieu
        ToanCuc.thuVien.ganNguonDataGridView(dgvHienThi, "SELECT * FROM SanPham")

        dgvHienThi.Columns(0).HeaderText = "Mã ĐT"
        dgvHienThi.Columns(1).HeaderText = "Tên ĐT"
        dgvHienThi.Columns(2).HeaderText = "Thương hiệu"
        dgvHienThi.Columns(3).HeaderText = "Giá bán"
        dgvHienThi.Columns(4).HeaderText = "Số lượng tồn"
        dgvHienThi.Columns(5).HeaderText = "Trạng Thái"

        'Chỉnh độ rộng các cột
        dgvHienThi.Columns(0).Width = 100
        dgvHienThi.Columns(1).Width = 320
        dgvHienThi.Columns(2).Width = 180
        dgvHienThi.Columns(3).Width = 180
        dgvHienThi.Columns(4).Width = 130
        dgvHienThi.Columns(5).Width = 390
    End Sub

    Private Sub lamMoi()
        txtTimKiem.Clear()
        txtTenSP.Clear()
        txtHangSX.Clear()
        txtGiaBan.Clear()
        rtbMoTa.Clear()
        ToanCuc.thuVien.ganNguonDataGridView(dgvHienThi, "SELECT * FROM SanPham")
    End Sub

    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        Dim moTa As String = rtbMoTa.Text
        Try
            Dim maDT As String = dgvHienThi.CurrentRow.Cells(0).Value.ToString()
            Dim sua As String = "UPDATE SanPham SET " & "TenSP = N'" & txtTenSP.Text & "', " & "HangSX = N'" & txtHangSX.Text & "', " & "GiaBan = " & txtGiaBan.Text & ", " & "MoTa = N'" & moTa & "' " & "WHERE MaSP = N'" & maDT & "'"
            ToanCuc.thuVien.layDuLieu(sua)
            MessageBox.Show("Đã cập nhật thông tin sản phẩm!", "Thông báo")

        Catch ex As Exception
            MessageBox.Show("Lỗi khi cập nhật: " & ex.Message, "Lỗi")
        End Try
    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        Try
            Dim maDT As String = dgvHienThi.CurrentRow.Cells(0).Value.ToString()
            Dim trangThai = "Ngừng kinh doanh"

            Dim xoaSQL = "UPDATE SanPham SET " & "TrangThai = N'" & trangThai & "'" & "WHERE MaSP = N'" & maDT & "'"
            ToanCuc.thuVien.layDuLieu(xoaSQL)
            ToanCuc.thuVien.ganNguonDataGridView(dgvHienThi, "SELECT * FROM SanPham")
            MessageBox.Show("Đã xóa mặt hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Lỗi khi xóa: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvHienThi_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvHienThi.CellClick
        If e.RowIndex >= 0 Then
            Dim row = dgvHienThi.Rows(e.RowIndex)
            txtTenSP.Text = row.Cells("TenSP").Value.ToString
            txtHangSX.Text = row.Cells("HangSX").Value.ToString
            txtGiaBan.Text = row.Cells("GiaBan").Value.ToString
            rtbMoTa.Text = row.Cells("MoTa").Value.ToString
        End If
    End Sub

    Private Sub btnTimKiem_Click(sender As Object, e As EventArgs) Handles btnTimKiem.Click
        If IsNumeric(txtTimKiem.Text) Then
            MessageBox.Show("Vui lòng chỉ nhập tên sản phẩm để kiểm tra", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Else
            Dim sql As String = "SELECT * FROM SanPham WHERE TenSP LIKE N'%" & txtTimKiem.Text & "%'"
            Dim dt As DataTable = ToanCuc.thuVien.layDuLieu(sql)

            ' Kiểm tra kết quả
            If dt.Rows.Count = 0 Then
                MessageBox.Show("Không tìm thấy mặt hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

            ' Hiển thị kết quả lên bảng
            dgvHienThi.DataSource = dt
        End If
    End Sub

    Private Sub btnDong_Click(sender As Object, e As EventArgs) Handles btnDong.Click
        Me.Close()
    End Sub


End Class