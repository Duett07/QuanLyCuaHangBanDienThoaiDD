Public Class frmNhanVien
    Private Sub frmNhanVien_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvNhanVien.AutoGenerateColumns = True
        dgvNhanVien.RowHeadersVisible = False

        dgvNhanVien.Columns.Clear()

        ToanCuc.thuVien.ganNguonDataGridView(dgvNhanVien, "SELECT * FROM NhanVien")

        dgvNhanVien.Columns(0).HeaderText = "Mã nhân viên"
        dgvNhanVien.Columns(1).HeaderText = "Tên nhân viên"
        dgvNhanVien.Columns(2).HeaderText = "Chức vụ"
        dgvNhanVien.Columns(3).HeaderText = "SĐT"
        dgvNhanVien.Columns(4).HeaderText = "Địa chỉ"
        dgvNhanVien.Columns(5).HeaderText = "Trạng thái"

        dgvNhanVien.Columns(0).Width = 130
        dgvNhanVien.Columns(1).Width = 330
        dgvNhanVien.Columns(2).Width = 220
        dgvNhanVien.Columns(3).Width = 240
        dgvNhanVien.Columns(4).Width = 280
        dgvNhanVien.Columns(5).Width = 200

    End Sub

    Private Sub lamMoi()
        txtTimKiem.Clear()
        txtHoTen.Clear()
        txtChuVu.Clear()
        txtSDT.Clear()
        txtDiaChi.Clear()
        ToanCuc.thuVien.ganNguonDataGridView(dgvNhanVien, "SELECT * FROM NhanVien")
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Try
            Dim trangThai As String = "Đang làm"
            Dim maNV As String = ToanCuc.thuVien.TaoMaTuDong("NV", "NhanVien", "MaNV", 2)
            Dim them As String = "INSERT INTO NhanVien (MaNV, HoTen, ChucVu, SoDT, DiaChi, TrangThai) " &
                "VALUES (" & "N'" & maNV & "', " & "N'" & txtHoTen.Text & "', " & "N'" & txtChuVu.Text & "', " & txtSDT.Text & ", " & "N'" & txtDiaChi.Text & "', " & "N'" & trangThai & "')"
            ToanCuc.thuVien.layDuLieu(them)
            MessageBox.Show("Đã thêm nhân viên", "Thông báo")
            lamMoi()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi thêm nhân viên: " & ex.Message, "Lỗi")
        End Try
    End Sub

    Private Sub dgvNhanVien_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvNhanVien.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvNhanVien.Rows(e.RowIndex)
            txtHoTen.Text = row.Cells("HoTen").Value.ToString()
            txtChuVu.Text = row.Cells("ChucVu").Value.ToString()
            txtSDT.Text = row.Cells("SoDT").Value.ToString()
            txtDiaChi.Text = row.Cells("DiaChi").Value.ToString()
        End If
    End Sub

    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        Try
            If txtHoTen.Text.Trim() > 0 Then
                MessageBox.Show("Không thể cập nhật thông tin này", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            Dim maNV As String = dgvNhanVien.CurrentRow.Cells(0).Value.ToString()
            Dim sua As String = "UPDATE NhanVien SET" & "ChucVu = N'" & txtChuVu.Text & "', " & "SoDT = " & txtSDT.Text & ", " & "DiaChi = N'" & txtDiaChi.Text & "' " & "WHERE MaNV = N'" & maNV & "'"
            ToanCuc.thuVien.layDuLieu(sua)
            ToanCuc.thuVien.ganNguonDataGridView(dgvNhanVien, "SELECT * FROM NhanVien")
            MessageBox.Show("Đã sửa thông tin nhân viên!", "Thông báo")
            lamMoi()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi sửa: " & ex.Message, "Lỗi")
        End Try
    End Sub

    Private Sub btnTimKiem_Click(sender As Object, e As EventArgs) Handles btnTimKiem.Click
        If IsNumeric(txtTimKiem.Text) Then
            MessageBox.Show("Vui lòng nhập tên nhân viên để tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtTimKiem.Focus()
            Return
        End If

        If txtHoTen.Text.Trim() <> "" Or txtChuVu.Text.Trim() <> "" Or txtSDT.Text.Trim() <> "" Or txtDiaChi.Text.Trim() <> "" Then
            MessageBox.Show("Vui lòng chỉ nhập vào ô tìm kiếm để tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim sql As String = "SELECT * FROM NhanVien WHERE HoTen LIKE N'%" & txtTimKiem.Text & "%'"
        Dim dt As DataTable = ToanCuc.thuVien.layDuLieu(sql)

        ' Kiểm tra kết quả
        If dt.Rows.Count = 0 Then
            MessageBox.Show("Không tìm thấy nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

        lamMoi()

        ' Hiển thị kết quả lên bảng
        dgvNhanVien.DataSource = dt
    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        Dim maNV As String = dgvNhanVien.CurrentRow.Cells(0).Value.ToString()
        Dim trangThaiNghi As String = "Đã nghỉ"

        Dim xoaHDNV As String = "UPDATE NhanVien SET " & "TrangThai = N'" & trangThaiNghi & "' " & "WHERE MaNV = N'" & maNV & "'"
        ToanCuc.thuVien.layDuLieu(xoaHDNV)

        MessageBox.Show("Đã xóa nhân viên với mã: " & maNV, "Thông báo")
        lamMoi()
    End Sub

    Private Sub btnDong_Click(sender As Object, e As EventArgs) Handles btnDong.Click
        Me.Close()
    End Sub
End Class