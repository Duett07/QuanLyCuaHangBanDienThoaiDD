Public Class frmHoaDon
    Private Sub frmHoaDon_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvHoaDon.AutoGenerateColumns = True
        dgvHoaDon.RowHeadersVisible = False

        dgvHoaDon.Columns.Clear()

        ToanCuc.thuVien.ganNguonDataGridView(dgvHoaDon, "SELECT HD.MaHD, HD.NgayLap, KH.TenKH, DT.TenDT, CT.SoLuong, HD.TongTien FROM HoaDon HD 
                                            JOIN KhachHang KH ON HD.MaKH = KH.MaKH
                                            JOIN ChiTietHoaDon CT ON HD.MaHD = CT.MaHD
                                            JOIN DienThoai DT ON CT.MaDT = DT.MaDT")

        dgvHoaDon.Columns(0).HeaderText = "Mã HD"
        dgvHoaDon.Columns(1).HeaderText = "Ngày lập"
        dgvHoaDon.Columns(2).HeaderText = "Tên khách hàng"
        dgvHoaDon.Columns(3).HeaderText = "Tên điện thoại"
        dgvHoaDon.Columns(4).HeaderText = "Số lượng"
        dgvHoaDon.Columns(5).HeaderText = "Tổng tiền"

        dgvHoaDon.Columns(0).Width = 100
        dgvHoaDon.Columns(1).Width = 250
        dgvHoaDon.Columns(2).Width = 320
        dgvHoaDon.Columns(3).Width = 330
        dgvHoaDon.Columns(4).Width = 100
        dgvHoaDon.Columns(5).Width = 300

        dtpNgayThang.Format = DateTimePickerFormat.Custom
        dtpNgayThang.CustomFormat = "dd/MM/yyyy"
    End Sub

    Private Sub btnTimKiem_Click(sender As Object, e As EventArgs) Handles btnTimKiem.Click
        Try
            If IsNumeric(txtTimKiem.Text) Then
                MessageBox.Show("Vui lòng nhập tên khách hàng để tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtTimKiem.Focus()
                Return
            End If

            Dim ngay As String = dtpNgayThang.Value.ToString("yyyy-MM-dd")
            Dim tenKH As String = txtTimKiem.Text.Trim()

            Dim sql As String = "SELECT HD.MaHD, HD.NgayLap, KH.TenKH, " &
                            "DT.TenDT, CT.SoLuong, HD.TongTien " &
                            "FROM HoaDon HD " &
                            "JOIN KhachHang KH ON HD.MaKH = KH.MaKH " &
                            "JOIN ChiTietHoaDon CT ON HD.MaHD = CT.MaHD " &
                            "JOIN DienThoai DT ON CT.MaDT = DT.MaDT " &
                            "WHERE CONVERT(DATE, HD.NgayLap) = '" & ngay & "' " &
                            "AND KH.TenKH LIKE N'%" & tenKH & "%'"

            ToanCuc.thuVien.ganNguonDataGridView(dgvHoaDon, sql)
        Catch ex As Exception
            MessageBox.Show("Lỗi tìm kiếm: " & ex.Message)
        End Try
    End Sub

    Private Sub btnXuatHoaDon_Click(sender As Object, e As EventArgs) Handles btnXuatHoaDon.Click
        If dgvHoaDon.CurrentRow Is Nothing Then
            MessageBox.Show("Vui lòng chọn một hóa đơn.")
            Return
        End If

        Dim maHD As String = dgvHoaDon.CurrentRow.Cells(0).Value.ToString()

        ' Mở form xem hóa đơn
        Dim frm As New frmInHoaDon
        frm.MaHD = maHD
        frm.ShowDialog()
    End Sub
End Class