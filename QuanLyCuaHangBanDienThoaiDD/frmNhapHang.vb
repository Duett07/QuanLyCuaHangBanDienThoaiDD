Public Class frmNhapHang
    Private Sub frmNhapHang_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim chucVu As String = "Nhân viên kho"

        ToanCuc.thuVien.ganNguonComboBox(cbTenNhanVien, "SELECT MaNV, HoTen FROM NhanVien WHERE ChucVu = N'" & chucVu & "'")
        cbTenNhanVien.DisplayMember = "HoTen"
        cbTenNhanVien.ValueMember = "MaNV"

        ' Chuyen dinh dang
        dtpNgayNhap.Format = DateTimePickerFormat.Custom
        dtpNgayNhap.CustomFormat = "dd/MM/yyyy"
    End Sub

    Private Sub lamMoi()
        txtTenSP.Clear()
        txtHangSX.Clear()
        txtGiaBan.Clear()
        txtSoluongTon.Clear()
        rtbMoTa.Clear()
        txtTenNhaCC.Clear()
        txtSoDT.Clear()
        txtDiaChi.Clear()

    End Sub

    Private Sub btnThemMoi_Click(sender As Object, e As EventArgs) Handles btnThemMoi.Click
        Dim moTa As String = rtbMoTa.Text
        Dim maSP As String = ToanCuc.thuVien.TaoMaTuDong("SP", "SanPham", "MaSP", 2)
        Dim trangThai As String = "Đang kinh doanh"
        Try
            'Thêm sản phẩm
            Dim them As String = "INSERT INTO SanPham(MaSP, TenSP, HangSX, GiaBan, SoLuongTon, MoTa, TrangThai)" &
            "VALUES (" & "N'" & maSP & "', " & "N'" & txtTenSP.Text & "', " & "N'" & txtHangSX.Text & "', " & txtGiaBan.Text & ", " & txtSoluongTon.Text & ", " & "N'" & moTa & "', " & "N'" & trangThai & "')"
            ToanCuc.thuVien.layDuLieu(them)

            'Thêm nhà cung cấp
            Dim maNCCTD As String = ToanCuc.thuVien.TaoMaTuDong("NCC", "NhaCungCap", "MaNCC", 2)
            Dim cauLenhKT As String = "SELECT MaNCC, TenNCC FROM NhaCungCap WHERE TenNCC = N'" & txtTenNhaCC.Text & "'"
            Dim check As DataTable = ToanCuc.thuVien.layDuLieu(cauLenhKT)
            Dim maNCC As String
            Dim TenNCC As String

            If check.Rows.Count > 0 Then
                maNCC = check.Rows(0)("MaNCC")
                TenNCC = check.Rows(0)("TenNCC")
            Else
                Dim sqlNCC As String = "INSERT INTO NhaCungCap(MaNCC, TenNCC, SoDT, DiaChi)" &
                                    "VALUES (" & "N'" & maNCCTD & "', " & "N'" & txtTenNhaCC.Text & "', " & "N'" & txtSoDT.Text & "', " & "N'" & txtDiaChi.Text & "')"
                ToanCuc.thuVien.layDuLieu(sqlNCC)

                maNCC = maNCCTD
            End If

            'Thêm phiếu nhập
            Dim maPN As String = ToanCuc.thuVien.TaoMaTuDong("PN", "PhieuNhap", "MaPN", 2)
            Dim ngayNhap As String = dtpNgayNhap.Value.ToString("yyyy-MM-dd")
            Dim maNV As String = cbTenNhanVien.SelectedValue
            Dim sqlPN As String = "INSERT INTO PhieuNhap(MaPN, NgayNhap, MaNCC, MaNV)" &
                                  "VALUES (" & "N'" & maPN & "', " & "'" & ngayNhap & "', " & "N'" & maNCC & "', " & "N'" & maNV & "')"
            ToanCuc.thuVien.layDuLieu(sqlPN)

            'Thêm chi tiết phiếu nhập
            Dim soLuong As Integer = Convert.ToInt32(txtSoluongTon.Text)
            Dim donGia As Decimal = Convert.ToDecimal(txtGiaBan.Text)
            Dim sqlCTPN As String = "INSERT INTO ChiTietPhieuNhap(MaPN, MaSP, SoLuong, DonGia)" &
                                    "VALUES (" & "N'" & maPN & "', " & "N'" & maSP & "', " & soLuong & ", " & donGia & ")"
            ToanCuc.thuVien.layDuLieu(sqlCTPN)

            MessageBox.Show("Đã thêm mặt hàng!", "Thông báo")
            lamMoi()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi thêm: " & ex.Message, "Lỗi")
        End Try
    End Sub

    Private Sub btnThemSL_Click(sender As Object, e As EventArgs) Handles btnThemSL.Click
        Try
            Dim soLuong As Integer = Convert.ToInt32(txtSoluongTon.Text)
            Dim capNhat As String = "UPDATE SanPham SET SoLuongTon = " & soLuong & "WHERE TenSP = N'" & txtTenSP.Text & "'"
            ToanCuc.thuVien.layDuLieu(capNhat)
            MessageBox.Show("Đã thêm số lượng", "Thông báo")
        Catch ex As Exception
            MessageBox.Show("Lỗi khi thêm: " & ex.Message, "Lỗi")
        End Try
    End Sub

    Private Sub btnDong_Click(sender As Object, e As EventArgs) Handles btnDong.Click
        Me.Close()
    End Sub

End Class