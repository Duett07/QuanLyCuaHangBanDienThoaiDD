<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDangNhap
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
        Label2 = New Label()
        txtTenDangNhap = New TextBox()
        Label3 = New Label()
        txtMatKhau = New TextBox()
        btnDangNhap = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 22.125F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(330, 51)
        Label1.Name = "Label1"
        Label1.Size = New Size(392, 78)
        Label1.TabIndex = 0
        Label1.Text = "ĐĂNG NHẬP"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(165, 216)
        Label2.Name = "Label2"
        Label2.Size = New Size(264, 50)
        Label2.TabIndex = 1
        Label2.Text = "Tên đăng nhập"
        ' 
        ' txtTenDangNhap
        ' 
        txtTenDangNhap.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtTenDangNhap.Location = New Point(465, 213)
        txtTenDangNhap.Name = "txtTenDangNhap"
        txtTenDangNhap.Size = New Size(393, 57)
        txtTenDangNhap.TabIndex = 2
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(165, 330)
        Label3.Name = "Label3"
        Label3.Size = New Size(176, 50)
        Label3.TabIndex = 1
        Label3.Text = "Mật khẩu"
        ' 
        ' txtMatKhau
        ' 
        txtMatKhau.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtMatKhau.Location = New Point(465, 330)
        txtMatKhau.Name = "txtMatKhau"
        txtMatKhau.Size = New Size(393, 57)
        txtMatKhau.TabIndex = 2
        ' 
        ' btnDangNhap
        ' 
        btnDangNhap.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDangNhap.Location = New Point(415, 454)
        btnDangNhap.Name = "btnDangNhap"
        btnDangNhap.Size = New Size(235, 68)
        btnDangNhap.TabIndex = 3
        btnDangNhap.Text = "Đăng nhập"
        btnDangNhap.UseVisualStyleBackColor = True
        ' 
        ' frmDangNhap
        ' 
        AutoScaleDimensions = New SizeF(13F, 32F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1096, 578)
        Controls.Add(btnDangNhap)
        Controls.Add(txtMatKhau)
        Controls.Add(txtTenDangNhap)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "frmDangNhap"
        Text = "DangNhap"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtTenDangNhap As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtMatKhau As TextBox
    Friend WithEvents btnDangNhap As Button
End Class
