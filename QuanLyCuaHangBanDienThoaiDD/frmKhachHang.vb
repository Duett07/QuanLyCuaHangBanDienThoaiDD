Public Class frmKhachHang
    Private Sub frmKhachHang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvKhachHang.AutoGenerateColumns = True
        dgvKhachHang.RowHeadersVisible = False

        dgvKhachHang.Columns.Clear()

        ToanCuc.thuVien.ganNguonDataGridView(dgvKhachHang, "SELECT * FROM KhachHang")

        dgvKhachHang.Columns(0).HeaderText = "Mã khách hàng"
        dgvKhachHang.Columns(1).HeaderText = "Tên khách hàng"
        dgvKhachHang.Columns(2).HeaderText = "SĐT"
        dgvKhachHang.Columns(3).HeaderText = "Địa chỉ"

        dgvKhachHang.Columns(0).Width = 100
        dgvKhachHang.Columns(1).Width = 400
        dgvKhachHang.Columns(2).Width = 370
        dgvKhachHang.Columns(3).Width = 400

    End Sub

    Private Sub btnTimKiem_Click(sender As Object, e As EventArgs) Handles btnTimKiem.Click
        If IsNumeric(txtTimKiem.Text) Then
            MessageBox.Show("Vui lòng nhập tên khách hàng để tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtTimKiem.Focus()
            Return
        End If

        If txtHoTen.Text.Trim() <> "" Or txtSDT.Text.Trim() <> "" Or txtDiachi.Text.Trim() <> "" Then
            MessageBox.Show("Vui lòng chỉ nhập tên khách hàng để tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim sql As String = "SELECT * FROM KhachHang WHERE TenKH LIKE N'%" & txtTimKiem.Text & "%'"
        Dim dt As DataTable = ToanCuc.thuVien.layDuLieu(sql)

        If dt.Rows.Count = 0 Then
            MessageBox.Show("Không tìm thấy khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

        dgvKhachHang.DataSource = dt

    End Sub

    Private Sub dgvKhachHang_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvKhachHang.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvKhachHang.Rows(e.RowIndex)
            txtHoTen.Text = row.Cells("HoTen").Value.ToString()
            txtSDT.Text = row.Cells("SoDT").Value.ToString()
            txtDiachi.Text = row.Cells("DiaChi").Value.ToString()
        End If
    End Sub

    Private Sub btnDong_Click(sender As Object, e As EventArgs) Handles btnDong.Click
        Me.Close()
    End Sub
End Class