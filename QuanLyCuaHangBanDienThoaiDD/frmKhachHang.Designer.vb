<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmKhachHang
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
        dgvKhachHang = New DataGridView()
        Label2 = New Label()
        txtHoTen = New TextBox()
        txtTimKiem = New TextBox()
        btnTimKiem = New Button()
        Label3 = New Label()
        Label4 = New Label()
        txtSDT = New TextBox()
        txtDiachi = New TextBox()
        btnDong = New Button()
        CType(dgvKhachHang, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 22.125F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(410, 28)
        Label1.Name = "Label1"
        Label1.Size = New Size(810, 78)
        Label1.TabIndex = 0
        Label1.Text = "DANH SÁCH KHÁCH HÀNG "
        ' 
        ' dgvKhachHang
        ' 
        dgvKhachHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvKhachHang.Location = New Point(155, 153)
        dgvKhachHang.Name = "dgvKhachHang"
        dgvKhachHang.RowHeadersWidth = 82
        dgvKhachHang.Size = New Size(1305, 360)
        dgvKhachHang.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(155, 722)
        Label2.Name = "Label2"
        Label2.Size = New Size(133, 50)
        Label2.TabIndex = 2
        Label2.Text = "Họ tên"
        ' 
        ' txtHoTen
        ' 
        txtHoTen.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtHoTen.Location = New Point(331, 715)
        txtHoTen.Name = "txtHoTen"
        txtHoTen.Size = New Size(384, 57)
        txtHoTen.TabIndex = 3
        ' 
        ' txtTimKiem
        ' 
        txtTimKiem.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtTimKiem.Location = New Point(470, 595)
        txtTimKiem.Name = "txtTimKiem"
        txtTimKiem.Size = New Size(384, 57)
        txtTimKiem.TabIndex = 3
        ' 
        ' btnTimKiem
        ' 
        btnTimKiem.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnTimKiem.Location = New Point(904, 591)
        btnTimKiem.Name = "btnTimKiem"
        btnTimKiem.Size = New Size(196, 65)
        btnTimKiem.TabIndex = 4
        btnTimKiem.Text = "Tìm kiếm"
        btnTimKiem.UseVisualStyleBackColor = True
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(940, 718)
        Label3.Name = "Label3"
        Label3.Size = New Size(87, 50)
        Label3.TabIndex = 2
        Label3.Text = "SĐT"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(155, 850)
        Label4.Name = "Label4"
        Label4.Size = New Size(133, 50)
        Label4.TabIndex = 2
        Label4.Text = "Địa chỉ"
        ' 
        ' txtSDT
        ' 
        txtSDT.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtSDT.Location = New Point(1076, 715)
        txtSDT.Name = "txtSDT"
        txtSDT.Size = New Size(384, 57)
        txtSDT.TabIndex = 3
        ' 
        ' txtDiachi
        ' 
        txtDiachi.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtDiachi.Location = New Point(331, 847)
        txtDiachi.Name = "txtDiachi"
        txtDiachi.Size = New Size(1129, 57)
        txtDiachi.TabIndex = 3
        ' 
        ' btnDong
        ' 
        btnDong.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDong.Location = New Point(707, 975)
        btnDong.Name = "btnDong"
        btnDong.Size = New Size(196, 65)
        btnDong.TabIndex = 4
        btnDong.Text = "Đóng"
        btnDong.UseVisualStyleBackColor = True
        ' 
        ' frmKhachHang
        ' 
        AutoScaleDimensions = New SizeF(13F, 32F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1640, 1078)
        Controls.Add(btnDong)
        Controls.Add(btnTimKiem)
        Controls.Add(txtTimKiem)
        Controls.Add(txtSDT)
        Controls.Add(txtDiachi)
        Controls.Add(txtHoTen)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(dgvKhachHang)
        Controls.Add(Label1)
        Name = "frmKhachHang"
        Text = "frmKhachHang"
        CType(dgvKhachHang, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents dgvKhachHang As DataGridView
    Friend WithEvents Label2 As Label
    Friend WithEvents txtHoTen As TextBox
    Friend WithEvents txtTimKiem As TextBox
    Friend WithEvents btnTimKiem As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtSDT As TextBox
    Friend WithEvents txtDiachi As TextBox
    Friend WithEvents btnDong As Button
End Class
