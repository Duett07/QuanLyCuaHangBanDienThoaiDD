Public Class HeThong
    Private Sub btnDangNhap_Click(sender As Object, e As EventArgs) Handles btnDangNhap.Click
        Dim frm As New frmDangNhap
        frm.Show()
    End Sub

    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        End
    End Sub

    Private Sub ĐăngKýToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ĐăngKýToolStripMenuItem.Click
        Dim frmDangKy As New frmDangKy
        frmDangKy.ShowDialog()
    End Sub

    Private Sub SảnPhẩmToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SảnPhẩmToolStripMenuItem.Click
        If Not ToanCuc.thuVien.daDangNhap Then
            MessageBox.Show("Bạn phải đăng nhập để sử dụng chức năng này!", "Cảnh báo")
            Dim frmDangNhap As New frmDangNhap
            If frmDangNhap.ShowDialog() <> DialogResult.OK Then
                Application.Exit()
            End If
        End If

        Dim frmMatHang As New frmMatHang
        frmMatHang.Show()
    End Sub

    Private Sub KháchHàngToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles KháchHàngToolStripMenuItem.Click
        Dim frmKhachHang As New frmKhachHang
        If Not ToanCuc.thuVien.daDangNhap Then
            MessageBox.Show("Bạn phải đăng nhập để sử dụng chức năng này!", "Cảnh báo")
        ElseIf ToanCuc.thuVien.quyenDaDangNhap <> "Nhân viên" Then
            MessageBox.Show("Chỉ nhân viên mới được truy cập sử dụng chức năng này!", "Cảnh báo")
        Else
            frmKhachHang.ShowDialog()
        End If
    End Sub

    Private Sub NhânViênToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles NhânViênToolStripMenuItem.Click
        Dim frmNhanvien As New frmNhanVien
        If Not ToanCuc.thuVien.daDangNhap Then
            MessageBox.Show("Bạn phải đăng nhập để sử dụng chức năng này!", "Cảnh báo")
        ElseIf ToanCuc.thuVien.quyenDaDangNhap <> "Quản lý" Then
            MessageBox.Show("Bạn không có quyền quản lý để sử dụng chức năng này!", "Cảnh báo")
        Else
            frmNhanvien.ShowDialog()
        End If
    End Sub

    Private Sub LậpHóaĐơnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LậpHóaĐơnToolStripMenuItem.Click
        Dim frmLapHoaDon As New frmLapHoaDon
        If Not ToanCuc.thuVien.daDangNhap Then
            MessageBox.Show("Bạn phải đăng nhập để sử dụng chức năng này!", "Cảnh báo")
        ElseIf ToanCuc.thuVien.quyenDaDangNhap <> "Nhân viên" Then
            MessageBox.Show("Chỉ nhân viên mới được truy cập sử dụng chức năng này!", "Cảnh báo")
        Else
            frmLapHoaDon.ShowDialog()
        End If
    End Sub

    Private Sub InHóaĐơnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles InHóaĐơnToolStripMenuItem.Click
        Dim frmInHoaDon As New frmInHoaDon
        If Not ToanCuc.thuVien.daDangNhap Then
            MessageBox.Show("Bạn phải đăng nhập để sử dụng chức năng này!", "Cảnh báo")
        ElseIf ToanCuc.thuVien.quyenDaDangNhap <> "Nhân viên" Then
            MessageBox.Show("Chỉ nhân viên mới được truy cập sử dụng chức năng này!", "Cảnh báo")
        Else
            frmInHoaDon.ShowDialog()
        End If
    End Sub

    Private Sub NhậpHàngToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles NhậpHàngToolStripMenuItem.Click
        Dim frmNhapHang As New frmNhapHang
        If Not ToanCuc.thuVien.daDangNhap Then
            MessageBox.Show("Bạn phải đăng nhập để sử dụng chức năng này!", "Cảnh báo")
        ElseIf ToanCuc.thuVien.quyenDaDangNhap <> "Kế toán - Kho" Then
            MessageBox.Show("Chỉ kế toán - kho mới được truy cập sử dụng chức năng này!", "Cảnh báo")
        Else
            frmNhapHang.ShowDialog()
        End If
    End Sub

    Private Sub DoanhThuToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DoanhThuToolStripMenuItem.Click
        Dim frmDoanhThu As New frmDoanhThu
        If Not ToanCuc.thuVien.daDangNhap Then
            MessageBox.Show("Bạn phải đăng nhập để sử dụng chức năng này!", "Cảnh báo")
        ElseIf ToanCuc.thuVien.quyenDaDangNhap <> "Kế toán - Kho" Then
            MessageBox.Show("Chỉ kế toán - kho mới được truy cập sử dụng chức năng này!", "Cảnh báo")
        Else
            frmDoanhThu.ShowDialog()
        End If
    End Sub

    Private Sub LịchSửMuaHàngToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LịchSửMuaHàngToolStripMenuItem.Click
        Dim frmLichSuMuaHang As New frmLichSuMuaHang
        If Not ToanCuc.thuVien.daDangNhap Then
            MessageBox.Show("Bạn phải đăng nhập để sử dụng chức năng này!", "Cảnh báo")
        ElseIf ToanCuc.thuVien.quyenDaDangNhap <> "Nhân viên" Then
            MessageBox.Show("Chỉ nhân viên mới được truy cập sử dụng chức năng này!", "Cảnh báo")
        Else
            frmLichSuMuaHang.ShowDialog()
        End If
    End Sub

    Private Sub SửaĐổiThôngTinSảnPhẩmToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SửaĐổiThôngTinSảnPhẩmToolStripMenuItem.Click
        Dim frmSuaTT As New frmSuaThongTinSP
        If Not ToanCuc.thuVien.daDangNhap Then
            MessageBox.Show("Bạn phải đăng nhập để sử dụng chức năng này!", "Cảnh báo")
        ElseIf ToanCuc.thuVien.quyenDaDangNhap <> "Kế toán - Kho" Then
            MessageBox.Show("Chỉ kế toán - kho mới được truy cập sử dụng chức năng này!", "Cảnh báo")
        Else
            frmSuaThongTinSP.ShowDialog()
        End If
    End Sub

    Private Sub SốLượngTồnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SốLượngTồnToolStripMenuItem.Click
        Dim frmThongKeSL As New frmThongKeSL
        If Not ToanCuc.thuVien.daDangNhap Then
            MessageBox.Show("Bạn phải đăng nhập để sử dụng chức năng này!", "Cảnh báo")
        ElseIf ToanCuc.thuVien.quyenDaDangNhap <> "Kế toán - Kho" Then
            MessageBox.Show("Chỉ kế toán - kho mới được truy cập sử dụng chức năng này!", "Cảnh báo")
        Else
            frmThongKeSL.ShowDialog()
        End If
    End Sub

    Private Sub PhiếuNhậpToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PhiếuNhậpToolStripMenuItem.Click
        Dim frmThongKePN As New frmThongKePhieuNhap
        If Not ToanCuc.thuVien.daDangNhap Then
            MessageBox.Show("Bạn phải đăng nhập để sử dụng chức năng này!", "Cảnh báo")
        ElseIf ToanCuc.thuVien.quyenDaDangNhap <> "Kế toán - Kho" Then
            MessageBox.Show("Chỉ kế toán - kho mới được truy cập sử dụng chức năng này!", "Cảnh báo")
        Else
            frmThongKePhieuNhap.ShowDialog()
        End If
    End Sub
End Class
