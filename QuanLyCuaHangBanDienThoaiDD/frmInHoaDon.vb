Imports Microsoft.Data.SqlClient

Public Class frmInHoaDon
    Public maHD As String

    Private Sub HienThiHoaDon()
        ' Lấy thông tin hóa đơn, khách hàng và chi tiết hóa đơn
        Dim ngayLap As String = dtpNgayThang.Value.ToString("yyyy-MM-dd")
        Dim sql As String = "SELECT HD.MaHD, HD.NgayLap, KH.HoTen, KH.DiaChi, KH.SoDT, " &
                            "SP.TenSP, CT.SoLuong, CT.DonGia, CT.ThanhTien " &
                            "FROM HoaDon HD " &
                            "JOIN KhachHang KH ON HD.MaKH = KH.MaKH " &
                            "JOIN ChiTietHoaDon CT ON HD.MaHD = CT.MaHD " &
                            "JOIN SanPham SP ON CT.MaSP = SP.MaSP " &
                            "WHERE KH.HoTen LIKE @HoTen " &
                            "AND KH.SoDT = @SoDT " &
                            "AND CAST(HD.NgayLap AS DATETIME) = '" & ngayLap & "'"
        Dim dtHD As DataTable = ToanCuc.thuVien.layDuLieuThamSo(sql, New SqlParameter("@HoTen", "%" & txtHoTen.Text & "%"), New SqlParameter("@SoDT", txtSDT.Text))

        If dtHD.Rows.Count = 0 Then
            MessageBox.Show("Không tìm thấy hóa đơn.")
            Return
        End If




        ' Tính tổng
        Dim tongTien As Decimal = 0
        For Each row As DataRow In dtHD.Rows
            tongTien += Convert.ToDecimal(row("ThanhTien"))
        Next

        ' Hiển thị
        Dim rtb As New System.Text.StringBuilder()
        rtb.AppendLine("============================== HÓA ĐƠN BÁN HÀNG ==============================")
        rtb.AppendLine("Mã HĐ: " & dtHD.Rows(0)("MaHD"))
        rtb.AppendLine("Ngày lập: " & dtHD.Rows(0)("NgayLap"))
        rtb.AppendLine("Khách hàng: " & dtHD.Rows(0)("HoTen"))
        rtb.AppendLine("Địa chỉ: " & dtHD.Rows(0)("DiaChi"))
        rtb.AppendLine("SĐT: " & dtHD.Rows(0)("SoDT"))
        rtb.AppendLine("-----------------------------------------------------------------------------")
        rtb.AppendLine(String.Format("{0,-25}{1,11}{2,15}{3,20}", "Tên hàng", "SL", "Đơn giá", "Thành tiền"))
        rtb.AppendLine("-----------------------------------------------------------------------------")

        For Each row As DataRow In dtHD.Rows
            rtb.AppendLine(String.Format("{0,-25}{1,10}{2,19:N0}{3,17:N0}",
                                         row("TenSP"), row("SoLuong"), row("DonGia"), row("ThanhTien")))
        Next

        rtb.AppendLine("-----------------------------------------------------------------------------")
        rtb.AppendLine("TỔNG TIỀN: " & tongTien.ToString("N0") & " VNĐ")
        rtb.AppendLine("=============================================================================")

        rtbHoaDon.Text = rtb.ToString()
    End Sub

    Private Sub frmInHoaDon_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpNgayThang.Format = DateTimePickerFormat.Custom
        dtpNgayThang.CustomFormat = "dd/MM/yyyy"
    End Sub

    Private Sub btnTimKiem_Click(sender As Object, e As EventArgs) Handles btnTimKiem.Click
        HienThiHoaDon()
    End Sub

    Private Sub btnInHoaDon_Click(sender As Object, e As EventArgs) Handles btnInHoaDon.Click
        MessageBox.Show("In hóa đơn thành công!", "Thông báo")
    End Sub
End Class