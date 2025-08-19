<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDangKy
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Label1 = New Label()
        txtTenDangNhap = New TextBox()
        Label2 = New Label()
        txtMatKhau = New TextBox()
        Label3 = New Label()
        btnDangKy = New Button()
        Label5 = New Label()
        cboQuyen = New ComboBox()
        btnThoat = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 22.125F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(391, 33)
        Label1.Name = "Label1"
        Label1.Size = New Size(297, 78)
        Label1.TabIndex = 0
        Label1.Text = "ĐĂNG KÝ"
        ' 
        ' txtTenDangNhap
        ' 
        txtTenDangNhap.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtTenDangNhap.Location = New Point(424, 173)
        txtTenDangNhap.Name = "txtTenDangNhap"
        txtTenDangNhap.Size = New Size(419, 57)
        txtTenDangNhap.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(135, 176)
        Label2.Name = "Label2"
        Label2.Size = New Size(264, 50)
        Label2.TabIndex = 2
        Label2.Text = "Tên đăng nhập"
        ' 
        ' txtMatKhau
        ' 
        txtMatKhau.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtMatKhau.Location = New Point(424, 304)
        txtMatKhau.Name = "txtMatKhau"
        txtMatKhau.Size = New Size(419, 57)
        txtMatKhau.TabIndex = 1
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(135, 307)
        Label3.Name = "Label3"
        Label3.Size = New Size(176, 50)
        Label3.TabIndex = 2
        Label3.Text = "Mật khẩu"
        ' 
        ' btnDangKy
        ' 
        btnDangKy.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDangKy.Location = New Point(292, 580)
        btnDangKy.Name = "btnDangKy"
        btnDangKy.Size = New Size(208, 72)
        btnDangKy.TabIndex = 3
        btnDangKy.Text = "Đăng ký"
        btnDangKy.UseVisualStyleBackColor = True
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(135, 431)
        Label5.Name = "Label5"
        Label5.Size = New Size(139, 50)
        Label5.TabIndex = 2
        Label5.Text = "Quyền "
        ' 
        ' cboQuyen
        ' 
        cboQuyen.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cboQuyen.FormattingEnabled = True
        cboQuyen.Location = New Point(424, 431)
        cboQuyen.Name = "cboQuyen"
        cboQuyen.Size = New Size(419, 58)
        cboQuyen.TabIndex = 5
        ' 
        ' btnThoat
        ' 
        btnThoat.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnThoat.Location = New Point(561, 580)
        btnThoat.Name = "btnThoat"
        btnThoat.Size = New Size(208, 72)
        btnThoat.TabIndex = 3
        btnThoat.Text = "Thoát"
        btnThoat.UseVisualStyleBackColor = True
        ' 
        ' frmDangKy
        ' 
        AutoScaleDimensions = New SizeF(13F, 32F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1076, 708)
        Controls.Add(cboQuyen)
        Controls.Add(btnThoat)
        Controls.Add(btnDangKy)
        Controls.Add(Label5)
        Controls.Add(Label3)
        Controls.Add(txtMatKhau)
        Controls.Add(Label2)
        Controls.Add(txtTenDangNhap)
        Controls.Add(Label1)
        Name = "frmDangKy"
        Text = "DangKy"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txtTenDangNhap As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtMatKhau As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents btnDangKy As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents cboQuyen As ComboBox
    Friend WithEvents btnThoat As Button
End Class
