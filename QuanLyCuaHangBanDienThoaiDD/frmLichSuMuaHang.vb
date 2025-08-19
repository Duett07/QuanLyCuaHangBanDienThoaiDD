Public Class frmLichSuMuaHang
    Private Sub frmLichSuMuaHang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvLichSu.AutoGenerateColumns = True
        dgvLichSu.RowHeadersVisible = False

        dgvLichSu.Columns.Clear()

        ToanCuc.thuVien.ganNguonDataGridView(dgvLichSu, "SELECT HD.MaHD, HD.NgayLap, KH.MaKH, KH.HoTen, HD.MaNV, NV.HoTen, SP.TenSP, CT.SoLuong, HD.TongTien FROM HoaDon HD 
                                            JOIN KhachHang KH ON HD.MaKH = KH.MaKH
                                            JOIN NhanVien NV ON HD.MaNV = NV.MaNV
                                            JOIN ChiTietHoaDon CT ON HD.MaHD = CT.MaHD
                                            JOIN SanPham SP ON CT.MaSP = SP.MaSP")

        dgvLichSu.Columns(0).HeaderText = "Mã HD"
        dgvLichSu.Columns(1).HeaderText = "Ngày lập"
        dgvLichSu.Columns(2).HeaderText = "Mã khách hàng"
        dgvLichSu.Columns(3).HeaderText = "Tên khách hàng"
        dgvLichSu.Columns(4).HeaderText = "Mã NV"
        dgvLichSu.Columns(5).HeaderText = "Tên nhân viên"
        dgvLichSu.Columns(6).HeaderText = "Tên điện thoại"
        dgvLichSu.Columns(7).HeaderText = "Số lượng"
        dgvLichSu.Columns(8).HeaderText = "Tổng tiền"

        dgvLichSu.Columns(0).Width = 100
        dgvLichSu.Columns(1).Width = 250
        dgvLichSu.Columns(2).Width = 100
        dgvLichSu.Columns(3).Width = 300
        dgvLichSu.Columns(4).Width = 100
        dgvLichSu.Columns(5).Width = 300
        dgvLichSu.Columns(6).Width = 300
        dgvLichSu.Columns(7).Width = 100
        dgvLichSu.Columns(8).Width = 200

        dtpNgayThang.Format = DateTimePickerFormat.Custom
        dtpNgayThang.CustomFormat = "dd/MM/yyyy"

    End Sub

    Private Sub btnTimKiem_Click(sender As Object, e As EventArgs) Handles btnTimKiem.Click
        Try
            If IsNumeric(txtHoTen.Text) Then
                MessageBox.Show("Vui lòng nhập tên khách hàng để tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtHoTen.Focus()
                Return
            End If

            Dim ngay As String = dtpNgayThang.Value.ToString("yyyy-MM-dd")
            Dim tenKH As String = txtHoTen.Text.Trim()

            Dim sql As String = "SELECT HD.MaHD, HD.NgayLap, KH.MaKH, KH.HoTen, " &
                            "NV.MaNV, NV.HoTen, SP.TenSP, CT.SoLuong, HD.TongTien " &
                            "FROM HoaDon HD " &
                            "JOIN KhachHang KH ON HD.MaKH = KH.MaKH " &
                            "JOIN NhanVien NV ON HD.MaNV = NV.MaNV " &
                            "JOIN ChiTietHoaDon CT ON HD.MaHD = CT.MaHD " &
                            "JOIN SanPham SP ON CT.MaSP = SP.MaSP " &
                            "WHERE CONVERT(DATE, HD.NgayLap) = '" & ngay & "' " &
                            "AND KH.HoTen LIKE N'%" & tenKH & "%'"

            ToanCuc.thuVien.ganNguonDataGridView(dgvLichSu, sql)
        Catch ex As Exception
            MessageBox.Show("Lỗi tìm kiếm: " & ex.Message)
        End Try
    End Sub

    Private Sub btnDong_Click(sender As Object, e As EventArgs) Handles btnDong.Click
        Me.Close()
    End Sub

End Class