Imports Microsoft.Data.SqlClient

Public Class frmDangKy
    Private Sub btnDangKy_Click(sender As Object, e As EventArgs) Handles btnDangKy.Click
        Try
            Dim tenDangNhap As String = txtTenDangNhap.Text.Trim()
            Dim matKhau As String = txtMatKhau.Text.Trim()
            Dim quyen As String = cboQuyen.Text.Trim()

            'Băm mật khẩu trước khi lưu
            Dim matKhauDaHash As String = ToanCuc.thuVien.hashPassword(matKhau)

            Dim dangKy As String = "INSERT INTO TaiKhoan (TenDN, MatKhau, Quyen) VALUES (@TenDN, @MatKhau, @Quyen)"
            ToanCuc.thuVien.themDuLieuHash(dangKy, New SqlParameter("@TenDN", tenDangNhap), New SqlParameter("@MatKhau", matKhauDaHash), New SqlParameter("@Quyen", quyen))
            MessageBox.Show("Đã đăng ký thành công!", "Thông báo")
            txtTenDangNhap.Clear()
            txtMatKhau.Clear()
        Catch ex As Exception
            MessageBox.Show("Đăng ký không thành công " & ex.Message, "Lỗi")
        End Try
    End Sub

    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Me.Close()
    End Sub

    Private Sub frmDangKy_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboQuyen.Items.Add("Nhân viên")
        cboQuyen.Items.Add("Kế toán - Kho")
        cboQuyen.Items.Add("Quản lý")

    End Sub
End Class