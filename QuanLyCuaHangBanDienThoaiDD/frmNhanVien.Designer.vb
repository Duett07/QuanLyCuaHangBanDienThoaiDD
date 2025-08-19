<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmNhanVien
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
        dgvNhanVien = New DataGridView()
        txtTimKiem = New TextBox()
        btnTimKiem = New Button()
        txtHoTen = New TextBox()
        txtSDT = New TextBox()
        txtChuVu = New TextBox()
        txtDiaChi = New TextBox()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        btnThem = New Button()
        btnSua = New Button()
        btnXoa = New Button()
        btnDong = New Button()
        CType(dgvNhanVien, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 22.125F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(601, 33)
        Label1.Name = "Label1"
        Label1.Size = New Size(365, 78)
        Label1.TabIndex = 0
        Label1.Text = "NHÂN VIÊN"
        ' 
        ' dgvNhanVien
        ' 
        dgvNhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvNhanVien.Location = New Point(91, 128)
        dgvNhanVien.Name = "dgvNhanVien"
        dgvNhanVien.RowHeadersWidth = 82
        dgvNhanVien.Size = New Size(1400, 340)
        dgvNhanVien.TabIndex = 1
        ' 
        ' txtTimKiem
        ' 
        txtTimKiem.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtTimKiem.Location = New Point(371, 549)
        txtTimKiem.Name = "txtTimKiem"
        txtTimKiem.Size = New Size(400, 57)
        txtTimKiem.TabIndex = 2
        ' 
        ' btnTimKiem
        ' 
        btnTimKiem.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnTimKiem.Location = New Point(811, 545)
        btnTimKiem.Name = "btnTimKiem"
        btnTimKiem.Size = New Size(214, 61)
        btnTimKiem.TabIndex = 3
        btnTimKiem.Text = "Tìm kiếm"
        btnTimKiem.UseVisualStyleBackColor = True
        ' 
        ' txtHoTen
        ' 
        txtHoTen.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtHoTen.Location = New Point(286, 694)
        txtHoTen.Name = "txtHoTen"
        txtHoTen.Size = New Size(400, 57)
        txtHoTen.TabIndex = 2
        ' 
        ' txtSDT
        ' 
        txtSDT.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtSDT.Location = New Point(1038, 694)
        txtSDT.Name = "txtSDT"
        txtSDT.Size = New Size(400, 57)
        txtSDT.TabIndex = 2
        ' 
        ' txtChuVu
        ' 
        txtChuVu.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtChuVu.Location = New Point(286, 823)
        txtChuVu.Name = "txtChuVu"
        txtChuVu.Size = New Size(400, 57)
        txtChuVu.TabIndex = 2
        ' 
        ' txtDiaChi
        ' 
        txtDiaChi.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtDiaChi.Location = New Point(1038, 812)
        txtDiaChi.Name = "txtDiaChi"
        txtDiaChi.Size = New Size(400, 57)
        txtDiaChi.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(877, 697)
        Label2.Name = "Label2"
        Label2.Size = New Size(87, 50)
        Label2.TabIndex = 4
        Label2.Text = "SĐT"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(877, 815)
        Label3.Name = "Label3"
        Label3.Size = New Size(133, 50)
        Label3.TabIndex = 4
        Label3.Text = "Địa chỉ"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(122, 697)
        Label4.Name = "Label4"
        Label4.Size = New Size(138, 50)
        Label4.TabIndex = 4
        Label4.Text = "Tên NV"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(122, 826)
        Label5.Name = "Label5"
        Label5.Size = New Size(154, 50)
        Label5.TabIndex = 4
        Label5.Text = "Chức vụ"
        ' 
        ' btnThem
        ' 
        btnThem.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnThem.Location = New Point(262, 964)
        btnThem.Name = "btnThem"
        btnThem.Size = New Size(214, 73)
        btnThem.TabIndex = 3
        btnThem.Text = "Thêm"
        btnThem.UseVisualStyleBackColor = True
        ' 
        ' btnSua
        ' 
        btnSua.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSua.Location = New Point(519, 964)
        btnSua.Name = "btnSua"
        btnSua.Size = New Size(214, 73)
        btnSua.TabIndex = 3
        btnSua.Text = "Sửa"
        btnSua.UseVisualStyleBackColor = True
        ' 
        ' btnXoa
        ' 
        btnXoa.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnXoa.Location = New Point(786, 964)
        btnXoa.Name = "btnXoa"
        btnXoa.Size = New Size(214, 73)
        btnXoa.TabIndex = 3
        btnXoa.Text = "Xóa"
        btnXoa.UseVisualStyleBackColor = True
        ' 
        ' btnDong
        ' 
        btnDong.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDong.Location = New Point(1043, 964)
        btnDong.Name = "btnDong"
        btnDong.Size = New Size(214, 73)
        btnDong.TabIndex = 3
        btnDong.Text = "Đóng"
        btnDong.UseVisualStyleBackColor = True
        ' 
        ' frmNhanVien
        ' 
        AutoScaleDimensions = New SizeF(13F, 32F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1582, 1066)
        Controls.Add(Label3)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label2)
        Controls.Add(btnDong)
        Controls.Add(btnXoa)
        Controls.Add(btnSua)
        Controls.Add(btnThem)
        Controls.Add(btnTimKiem)
        Controls.Add(txtDiaChi)
        Controls.Add(txtChuVu)
        Controls.Add(txtSDT)
        Controls.Add(txtHoTen)
        Controls.Add(txtTimKiem)
        Controls.Add(dgvNhanVien)
        Controls.Add(Label1)
        Name = "frmNhanVien"
        Text = "NhanVien"
        CType(dgvNhanVien, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents dgvNhanVien As DataGridView
    Friend WithEvents txtTimKiem As TextBox
    Friend WithEvents btnTimKiem As Button
    Friend WithEvents txtHoTen As TextBox
    Friend WithEvents txtSDT As TextBox
    Friend WithEvents txtChuVu As TextBox
    Friend WithEvents txtDiaChi As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents btnThem As Button
    Friend WithEvents btnSua As Button
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnDong As Button
End Class
