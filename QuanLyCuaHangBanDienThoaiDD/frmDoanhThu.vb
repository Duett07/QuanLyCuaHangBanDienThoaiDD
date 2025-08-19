Public Class frmDoanhThu
    Private Sub frmDoanhThu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpTu.Value = DateTime.Now.AddMonths(-1)
        dtpDen.Value = DateTime.Now

        dtpTu.Format = DateTimePickerFormat.Custom
        dtpTu.CustomFormat = "dd/MM/yyyy"

        dtpDen.Format = DateTimePickerFormat.Custom
        dtpDen.CustomFormat = "dd/MM/yyyy"
    End Sub

    Private Sub btnThongKe_Click(sender As Object, e As EventArgs) Handles btnThongKe.Click
        Dim tuNgay As Date = dtpTu.Value.Date
        Dim denNgay As Date = dtpDen.Value.Date.AddDays(1).AddSeconds(-1) 'Lấy đến 23:59:59

        Dim sql As String = "SELECT HD.NgayLap, HD.MaHD, NV.HoTen, KH.HoTen, HD.TongTien
                            FROM HoaDon HD
                            JOIN NhanVien NV ON HD.MaNV = NV.MaNV
                            JOIN KhachHang KH ON HD.MaKH = KH.MaKH
                            WHERE HD.NgayLap BETWEEN CONVERT(DATE,'" & tuNgay & "') AND CONVERT(DATE,'" & denNgay & "')
                            ORDER BY hd.NgayLap"

        'Gán nguồn
        ToanCuc.thuVien.ganNguonDataGridView(dgvDoanhThu, sql)


        dgvDoanhThu.AutoGenerateColumns = True
        dgvDoanhThu.RowHeadersVisible = False

        'dgvDoanhThu.Columns.Clear()

        dgvDoanhThu.Columns(0).HeaderText = "Ngày lập"
        dgvDoanhThu.Columns(1).HeaderText = "Mã hóa đơn"
        dgvDoanhThu.Columns(2).HeaderText = "Tên nhân viên"
        dgvDoanhThu.Columns(3).HeaderText = "Tên khách hàng"
        dgvDoanhThu.Columns(4).HeaderText = "Tổng tiền"

        dgvDoanhThu.Columns(0).Width = 250
        dgvDoanhThu.Columns(1).Width = 150
        dgvDoanhThu.Columns(2).Width = 370
        dgvDoanhThu.Columns(3).Width = 370
        dgvDoanhThu.Columns(4).Width = 300

        'Tính tổng doanh thu
        Dim tt As String = $"SELECT SUM(TongTien) FROM HoaDon WHERE NgayLap BETWEEN CONVERT(DATE,'" & tuNgay & "') AND CONVERT(DATE,'" & denNgay & "')"

        Dim tongTienObj = ToanCuc.thuVien.layGiaTriScalar(tt)
        Dim tongTien As Decimal = If(IsDBNull(tongTienObj), 0, Convert.ToDecimal(tongTienObj))

        txtTongDoanhThu.Text = tongTien.ToString("N0")
    End Sub

    Private Sub btnDong_Click(sender As Object, e As EventArgs) Handles btnDong.Click
        Me.Close()
    End Sub

    Private Sub btnXuatExcel_Click(sender As Object, e As EventArgs) Handles btnXuatExcel.Click
        Dim tuNgay As String = dtpTu.Value.ToString("dd-MM-yyyy")
        Dim denNgay As String = dtpDen.Value.ToString("dd-MM-yyyy")
        Dim saveFile As New SaveFileDialog()
        saveFile.Filter = "Excel File (*.xlsx)|*.xlsx"
        saveFile.FileName = "ThongKeDoanhThuTuNgay" & tuNgay & "Den" & denNgay & ".xlsx"

        If saveFile.ShowDialog() = DialogResult.OK Then
            Dim filePath = saveFile.FileName
            ToanCuc.thuVien.ExportDataGridViewToXLSX(dgvDoanhThu, filePath)
        End If
    End Sub
End Class