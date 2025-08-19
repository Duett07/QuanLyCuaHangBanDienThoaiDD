Public Class frmThongKePhieuNhap
    Private Sub frmThongKePhieuNhap_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpTuNgay.Format = DateTimePickerFormat.Custom
        dtpTuNgay.CustomFormat = "dd/MM/yyyy"

        dtpDenNgay.Format = DateTimePickerFormat.Custom
        dtpDenNgay.CustomFormat = "dd/MM/yyyy"
    End Sub
    Private Sub btnThongKe_Click(sender As Object, e As EventArgs) Handles btnThongKe.Click
        Dim tuNgay As String = dtpTuNgay.Value.ToString("yyyy-MM-dd")
        Dim denNgay As String = dtpDenNgay.Value.ToString("yyyy-MM-dd")

        Dim sql As String = "SELECT PN.MaPN, PN.NgayNhap, PN.MaNCC, NCC.TenNCC, PN.MaNV, SP.TenSP, CTPN.SoLuong 
                            FROM ChiTietPhieuNhap CTPN
                            JOIN PhieuNhap PN ON CTPN.MaPN = PN.MaPN
                            JOIN SanPham SP ON CTPN.MaSP = SP.MaSP
                            JOIN NhaCungCap NCC ON PN.MaNCC = NCC.MaNCC
                            WHERE PN.NgayNhap BETWEEN '" & tuNgay & "' AND '" & denNgay & "'"

        ToanCuc.thuVien.ganNguonDataGridView(dgvHienThi, sql)

        dgvHienThi.AutoGenerateColumns = True
        dgvHienThi.RowHeadersVisible = False

        dgvHienThi.Columns(0).HeaderText = "Mã phiếu nhập"
        dgvHienThi.Columns(1).HeaderText = "Ngày nhập"
        dgvHienThi.Columns(2).HeaderText = "Mã nhà cùng cấp"
        dgvHienThi.Columns(3).HeaderText = "Tên nhà cung cấp"
        dgvHienThi.Columns(4).HeaderText = "Mã nhân viên"
        dgvHienThi.Columns(5).HeaderText = "Tên sản phẩm"
        dgvHienThi.Columns(6).HeaderText = "Số lượng"

        dgvHienThi.Columns(0).Width = 120
        dgvHienThi.Columns(1).Width = 150
        dgvHienThi.Columns(2).Width = 120
        dgvHienThi.Columns(3).Width = 250
        dgvHienThi.Columns(4).Width = 120
        dgvHienThi.Columns(5).Width = 350
        dgvHienThi.Columns(6).Width = 150

    End Sub

    Private Sub btnXuat_Click(sender As Object, e As EventArgs) Handles btnXuat.Click
        Dim tuNgay As String = dtpTuNgay.Value.ToString("dd-MM-yyyy")
        Dim denNgay As String = dtpDenNgay.Value.ToString("dd-MM-yyyy")
        Dim saveFile As New SaveFileDialog()
        saveFile.Filter = "Excel File (*.xlsx)|*.xlsx"
        saveFile.FileName = "ThongKePhieuNhapTuNgay" & tuNgay & "Den" & denNgay & ".xlsx"

        If saveFile.ShowDialog() = DialogResult.OK Then
            Dim filePath = saveFile.FileName
            ToanCuc.thuVien.ExportDataGridViewToXLSX(dgvHienThi, filePath)
        End If
    End Sub

    Private Sub btnDong_Click(sender As Object, e As EventArgs) Handles btnDong.Click
        Me.Close()
    End Sub
End Class