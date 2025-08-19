<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmNhapHang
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
        Label3 = New Label()
        txtTenSP = New TextBox()
        Label4 = New Label()
        txtGiaBan = New TextBox()
        Label5 = New Label()
        txtHangSX = New TextBox()
        Label6 = New Label()
        txtSoluongTon = New TextBox()
        Label7 = New Label()
        rtbMoTa = New RichTextBox()
        btnThemMoi = New Button()
        btnThemSL = New Button()
        btnDong = New Button()
        Label8 = New Label()
        Label9 = New Label()
        txtTenNhaCC = New TextBox()
        Label10 = New Label()
        txtSoDT = New TextBox()
        Label11 = New Label()
        txtDiaChi = New TextBox()
        Label12 = New Label()
        Label13 = New Label()
        cbTenNhanVien = New ComboBox()
        Label14 = New Label()
        dtpNgayNhap = New DateTimePicker()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(785, 47)
        Label1.Name = "Label1"
        Label1.Size = New Size(286, 65)
        Label1.TabIndex = 1
        Label1.Text = "Nhập Hàng"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(119, 261)
        Label2.Name = "Label2"
        Label2.Size = New Size(247, 50)
        Label2.TabIndex = 2
        Label2.Text = "Tên sản phẩm"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(746, 162)
        Label3.Name = "Label3"
        Label3.Size = New Size(350, 50)
        Label3.TabIndex = 2
        Label3.Text = "Thông tin sản phẩm"
        ' 
        ' txtTenSP
        ' 
        txtTenSP.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtTenSP.Location = New Point(390, 261)
        txtTenSP.Name = "txtTenSP"
        txtTenSP.Size = New Size(472, 57)
        txtTenSP.TabIndex = 3
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(119, 393)
        Label4.Name = "Label4"
        Label4.Size = New Size(147, 50)
        Label4.TabIndex = 2
        Label4.Text = "Giá bán"
        ' 
        ' txtGiaBan
        ' 
        txtGiaBan.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtGiaBan.Location = New Point(390, 393)
        txtGiaBan.Name = "txtGiaBan"
        txtGiaBan.Size = New Size(472, 57)
        txtGiaBan.TabIndex = 3
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(969, 261)
        Label5.Name = "Label5"
        Label5.Size = New Size(256, 50)
        Label5.TabIndex = 2
        Label5.Text = "Hãng sản xuất"
        ' 
        ' txtHangSX
        ' 
        txtHangSX.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtHangSX.Location = New Point(1261, 261)
        txtHangSX.Name = "txtHangSX"
        txtHangSX.Size = New Size(480, 57)
        txtHangSX.TabIndex = 3
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(969, 393)
        Label6.Name = "Label6"
        Label6.Size = New Size(236, 50)
        Label6.TabIndex = 2
        Label6.Text = "Số lượng tồn"
        ' 
        ' txtSoluongTon
        ' 
        txtSoluongTon.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtSoluongTon.Location = New Point(1261, 393)
        txtSoluongTon.Name = "txtSoluongTon"
        txtSoluongTon.Size = New Size(480, 57)
        txtSoluongTon.TabIndex = 3
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(782, 493)
        Label7.Name = "Label7"
        Label7.Size = New Size(289, 50)
        Label7.TabIndex = 2
        Label7.Text = "Mô tả sản phẩm"
        ' 
        ' rtbMoTa
        ' 
        rtbMoTa.Location = New Point(390, 556)
        rtbMoTa.Name = "rtbMoTa"
        rtbMoTa.Size = New Size(1114, 196)
        rtbMoTa.TabIndex = 4
        rtbMoTa.Text = ""
        ' 
        ' btnThemMoi
        ' 
        btnThemMoi.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnThemMoi.Location = New Point(441, 1278)
        btnThemMoi.Name = "btnThemMoi"
        btnThemMoi.Size = New Size(302, 69)
        btnThemMoi.TabIndex = 5
        btnThemMoi.Text = "Thêm Mới"
        btnThemMoi.UseVisualStyleBackColor = True
        ' 
        ' btnThemSL
        ' 
        btnThemSL.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnThemSL.Location = New Point(793, 1278)
        btnThemSL.Name = "btnThemSL"
        btnThemSL.Size = New Size(308, 69)
        btnThemSL.TabIndex = 5
        btnThemSL.Text = "Thêm số lượng"
        btnThemSL.UseVisualStyleBackColor = True
        ' 
        ' btnDong
        ' 
        btnDong.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnDong.Location = New Point(1147, 1278)
        btnDong.Name = "btnDong"
        btnDong.Size = New Size(305, 69)
        btnDong.TabIndex = 5
        btnDong.Text = "Đóng"
        btnDong.UseVisualStyleBackColor = True
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(293, 793)
        Label8.Name = "Label8"
        Label8.Size = New Size(410, 50)
        Label8.TabIndex = 2
        Label8.Text = "Thông tin nhà cung cấp"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(119, 895)
        Label9.Name = "Label9"
        Label9.Size = New Size(210, 50)
        Label9.TabIndex = 6
        Label9.Text = "Tên Nhà CC"
        ' 
        ' txtTenNhaCC
        ' 
        txtTenNhaCC.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtTenNhaCC.Location = New Point(390, 892)
        txtTenNhaCC.Name = "txtTenNhaCC"
        txtTenNhaCC.Size = New Size(472, 57)
        txtTenNhaCC.TabIndex = 7
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(119, 1016)
        Label10.Name = "Label10"
        Label10.Size = New Size(239, 50)
        Label10.TabIndex = 6
        Label10.Text = "Số điện thoại"
        ' 
        ' txtSoDT
        ' 
        txtSoDT.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtSoDT.Location = New Point(390, 1013)
        txtSoDT.Name = "txtSoDT"
        txtSoDT.Size = New Size(472, 57)
        txtSoDT.TabIndex = 7
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label11.Location = New Point(119, 1140)
        Label11.Name = "Label11"
        Label11.Size = New Size(133, 50)
        Label11.TabIndex = 6
        Label11.Text = "Địa chỉ"
        ' 
        ' txtDiaChi
        ' 
        txtDiaChi.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtDiaChi.Location = New Point(390, 1137)
        txtDiaChi.Name = "txtDiaChi"
        txtDiaChi.Size = New Size(472, 57)
        txtDiaChi.TabIndex = 7
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label12.Location = New Point(1376, 793)
        Label12.Name = "Label12"
        Label12.Size = New Size(188, 50)
        Label12.TabIndex = 2
        Label12.Text = "Nhân viên"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label13.Location = New Point(990, 895)
        Label13.Name = "Label13"
        Label13.Size = New Size(246, 50)
        Label13.TabIndex = 6
        Label13.Text = "Tên nhân viên"
        ' 
        ' cbTenNhanVien
        ' 
        cbTenNhanVien.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cbTenNhanVien.FormattingEnabled = True
        cbTenNhanVien.Location = New Point(1261, 892)
        cbTenNhanVien.Name = "cbTenNhanVien"
        cbTenNhanVien.Size = New Size(480, 58)
        cbTenNhanVien.TabIndex = 8
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label14.Location = New Point(1376, 1052)
        Label14.Name = "Label14"
        Label14.Size = New Size(202, 50)
        Label14.TabIndex = 6
        Label14.Text = "Ngày nhập"
        ' 
        ' dtpNgayNhap
        ' 
        dtpNgayNhap.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dtpNgayNhap.Location = New Point(1261, 1135)
        dtpNgayNhap.Name = "dtpNgayNhap"
        dtpNgayNhap.Size = New Size(480, 57)
        dtpNgayNhap.TabIndex = 9
        ' 
        ' frmNhapHang
        ' 
        AutoScaleDimensions = New SizeF(13F, 32F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1877, 1373)
        Controls.Add(dtpNgayNhap)
        Controls.Add(cbTenNhanVien)
        Controls.Add(txtDiaChi)
        Controls.Add(txtSoDT)
        Controls.Add(txtTenNhaCC)
        Controls.Add(Label11)
        Controls.Add(Label14)
        Controls.Add(Label13)
        Controls.Add(Label10)
        Controls.Add(Label9)
        Controls.Add(btnDong)
        Controls.Add(btnThemSL)
        Controls.Add(btnThemMoi)
        Controls.Add(rtbMoTa)
        Controls.Add(txtSoluongTon)
        Controls.Add(txtHangSX)
        Controls.Add(Label12)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(txtGiaBan)
        Controls.Add(Label5)
        Controls.Add(txtTenSP)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "frmNhapHang"
        Text = "frmNhapHang"
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtTenSP As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtGiaBan As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtHangSX As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtSoluongTon As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents rtbMoTa As RichTextBox
    Friend WithEvents btnThemMoi As Button
    Friend WithEvents btnThemSL As Button
    Friend WithEvents btnDong As Button
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents txtTenNhaCC As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txtSoDT As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents txtDiaChi As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents cbTenNhanVien As ComboBox
    Friend WithEvents Label14 As Label
    Friend WithEvents dtpNgayNhap As DateTimePicker
End Class
