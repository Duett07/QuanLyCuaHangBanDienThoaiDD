Public Class frmLapHoaDon
    Private Sub frmLapHoaDon_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Cau hinh ListView
        dgvHoaDon.AutoGenerateColumns = True
        dgvHoaDon.RowHeadersVisible = False

        'Xoa cot cu
        dgvHoaDon.Columns.Clear()

        Dim chucVu As String = "Nhân viên bán hàng"

        ToanCuc.thuVien.ganNguonComboBox(cbNhanVien, "SELECT MaNV, HoTen FROM NhanVien WHERE ChucVu = N'" & chucVu & "'")
        cbNhanVien.DisplayMember = "HoTen"
        cbNhanVien.ValueMember = "MaNV"

        ' Chuyen dinh dang
        dtpNgayLap.Format = DateTimePickerFormat.Custom
        dtpNgayLap.CustomFormat = "dd/MM/yyyy"

    End Sub

    Private Sub lamMoiKhiTao()
        txtTenKH.Clear()
        txtSDT.Clear()
        txtDiaChi.Clear()
        dgvHoaDon.Rows.Clear()
        ToanCuc.thuVien.ganNguonComboBox(cbNhanVien, "SELECT MaNV, HoTen FROM NhanVien")
        cbNhanVien.DisplayMember = "HoTen"
        cbNhanVien.ValueMember = "MaNV"

        ' Chuyen dinh dang
        dtpNgayLap.Format = DateTimePickerFormat.Custom
        dtpNgayLap.CustomFormat = "dd/MM/yyyy"
    End Sub

    Private Sub lamMoiKhiThem()
        txtTenDT.Clear()
        txtSoLuongMua.Clear()
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Dim tenSP As String = txtTenDT.Text.Trim()
        Dim soLuong As Integer

        'Kiểm tra số lượng
        If Not Integer.TryParse(txtSoLuongMua.Text, soLuong) OrElse soLuong <= 0 Then
            MessageBox.Show("Số lượng không hợp lệ.", "Thông báo")
        End If

        Dim cauLenh As String = "SELECT MaSP, TenSP, HangSX, GiaBan FROM SanPham WHERE TenSP = " & " N'" & tenSP & "'"
        Dim dt As DataTable = ToanCuc.thuVien.layDuLieu(cauLenh)

        If dt.Rows.Count > 0 Then
            Dim maDT As String = dt.Rows(0)("MaSP").ToString()
            Dim tenDT As String = dt.Rows(0)("TenSP").ToString()
            Dim thuongHieu As String = dt.Rows(0)("HangSX").ToString()
            Dim giaBan As Decimal = Convert.ToDecimal(dt.Rows(0)("GiaBan"))
            Dim thanhTien As Decimal = giaBan * soLuong

            If dgvHoaDon.Columns.Count = 0 Then
                dgvHoaDon.Columns.Add("MaSP", "Mã ĐT")
                dgvHoaDon.Columns.Add("TenSP", "Tên ĐT")
                dgvHoaDon.Columns.Add("HangSX", "Thương hiệu")
                dgvHoaDon.Columns.Add("GiaBan", "Giá bán")
                dgvHoaDon.Columns.Add("SoLuong", "Số lượng")
                dgvHoaDon.Columns.Add("TongTien", "Thành tiền")

                dgvHoaDon.Columns(0).Width = 100
                dgvHoaDon.Columns(1).Width = 385
                dgvHoaDon.Columns(2).Width = 250
                dgvHoaDon.Columns(3).Width = 250
                dgvHoaDon.Columns(4).Width = 150
                dgvHoaDon.Columns(5).Width = 280
            End If

            ' Thêm dòng vào DataGridView
            dgvHoaDon.Rows.Add(maDT, tenDT, thuongHieu, giaBan.ToString("N0"), soLuong, thanhTien.ToString("N0"))
            lamMoiKhiThem()
        Else
            MessageBox.Show("Không tìm thấy sản phẩm.", "Thông báo")
        End If
    End Sub

    Private Sub btnTaoHoaDon_Click(sender As Object, e As EventArgs) Handles btnTaoHoaDon.Click
        Try
            'Thêm khách hàng và lấy mã KH(dựa vào SĐT nếu đã có thì không thêm mới khách hàng nữa)
            Dim tenKH As String = txtTenKH.Text.Trim()
            Dim sDT As String = txtSDT.Text.Trim()
            Dim diaChi As String = txtDiaChi.Text.Trim()

            If tenKH = "" OrElse sDT = "" OrElse diaChi = "" Then
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin khách hàng!", "Thông báo")
            End If

            Dim cauLenhKT As String = "SELECT MaKH FROM KhachHang WHERE SoDT = " & "'" & sDT & "'"
            Dim checkDTKH As DataTable = ToanCuc.thuVien.layDuLieu(cauLenhKT)
            Dim maKH As String

            If checkDTKH.Rows.Count > 0 Then
                maKH = checkDTKH.Rows(0)("MaKH")
            Else
                Dim maKHTD As String = ToanCuc.thuVien.TaoMaTuDong("KH", "KhachHang", "MaKH", 2)
                Dim khachHang As String = "INSERT INTO KhachHang(MaKH, HoTen, SoDT, DiaChi)" & "VALUES(N'" & maKHTD & "', N'" & tenKH & "', N'" & sDT & "', N'" & diaChi & "')"
                ToanCuc.thuVien.layDuLieu(khachHang)

                maKH = maKHTD
            End If

            'Tính tổng tiền từ datagridview 
            Dim tongTien As Decimal = 0
            For Each row As DataGridViewRow In dgvHoaDon.Rows
                If Not row.IsNewRow Then
                    tongTien += row.Cells("TongTien").Value
                End If
            Next

            'Thêm hóa đơn và lấy MaHD
            Dim maNV As String = cbNhanVien.SelectedValue
            Dim maHDTD As String = ToanCuc.thuVien.TaoMaTuDong("HD", "HoaDon", "MaHD", 2)
            Dim ngayLap As String = dtpNgayLap.Value.ToString("yyyy-MM-dd")
            Dim HD As String = "INSERT INTO HoaDon(MaHD, NgayLap, MaKH, MaNV, TongTien) " &
                           "VALUES(N'" & maHDTD & "', '" & ngayLap & "', N'" & maKH & "', N'" & maNV & "', " & tongTien & ")"
            Dim dtHD As DataTable = ToanCuc.thuVien.layDuLieu(HD)
            Dim maHD As String = maHDTD

            'Thêm từng sản phẩm từ DataGridView vào ChiTietHoaDon
            For Each row As DataGridViewRow In dgvHoaDon.Rows
                If Not row.IsNewRow Then
                    Dim maDT As String = row.Cells("MaSP").Value
                    Dim soLuong As Integer = Convert.ToInt32(row.Cells("SoLuong").Value)
                    Dim donGia As Decimal = Convert.ToDecimal(row.Cells("GiaBan").Value)

                    Dim thanhTien As Decimal = soLuong * donGia

                    Dim CTHD As String = "INSERT INTO ChiTietHoaDon(MaHD, MaSP, SoLuong, DonGia, ThanhTien) " &
                                     "VALUES(N'" & maHD & "', N'" & maDT & "', " & soLuong & ", " & donGia & ", " & thanhTien & ")"
                    ToanCuc.thuVien.layDuLieu(CTHD)
                End If
            Next

            MessageBox.Show("Tạo hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            lamMoiKhiTao()
        Catch ex As Exception
            MessageBox.Show("Lỗi tạo hóa đơn: " & ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnDong_Click(sender As Object, e As EventArgs) Handles btnDong.Click
        Me.Close()
    End Sub

End Class