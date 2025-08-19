Public Class frmDangNhap
    Private Sub btnDangNhap_Click(sender As Object, e As EventArgs) Handles btnDangNhap.Click
        Dim tenDangNhap = txtTenDangNhap.Text.Trim()
        Dim matKhau = txtMatKhau.Text.Trim()
        Dim matKhauHash = ToanCuc.thuVien.hashPassword(matKhau)
        If ToanCuc.thuVien.kiemTraDangNhap(tenDangNhap, matKhauHash) Then
            ToanCuc.thuVien.kiemTraQuyen(tenDangNhap)
            ToanCuc.thuVien.daDangNhap = True
            Me.DialogResult = DialogResult.OK
            MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.Close()
        Else
            MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If

    End Sub
End Class