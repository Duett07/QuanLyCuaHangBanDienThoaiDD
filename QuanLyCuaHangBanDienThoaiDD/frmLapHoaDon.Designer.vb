<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLapHoaDon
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
        txtTenKH = New TextBox()
        Label2 = New Label()
        dtpNgayLap = New DateTimePicker()
        dgvHoaDon = New DataGridView()
        cbNhanVien = New ComboBox()
        Label3 = New Label()
        Panel1 = New Panel()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        txtSDT = New TextBox()
        Label7 = New Label()
        txtDiaChi = New TextBox()
        btnTaoHoaDon = New Button()
        btnDong = New Button()
        Label8 = New Label()
        txtTenDT = New TextBox()
        Label9 = New Label()
        txtSoLuongMua = New TextBox()
        btnThem = New Button()
        CType(dgvHoaDon, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 22.125F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(460, 30)
        Label1.Name = "Label1"
        Label1.Size = New Size(799, 78)
        Label1.TabIndex = 0
        Label1.Text = "TẠO HÓA ĐƠN MUA HÀNG"
        ' 
        ' txtTenKH
        ' 
        txtTenKH.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtTenKH.Location = New Point(354, 922)
        txtTenKH.Name = "txtTenKH"
        txtTenKH.Size = New Size(400, 57)
        txtTenKH.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(176, 530)
        Label2.Name = "Label2"
        Label2.Size = New Size(169, 50)
        Label2.TabIndex = 2
        Label2.Text = "Ngày lập"
        ' 
        ' dtpNgayLap
        ' 
        dtpNgayLap.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dtpNgayLap.Location = New Point(354, 525)
        dtpNgayLap.MinDate = New Date(2024, 12, 31, 0, 0, 0, 0)
        dtpNgayLap.Name = "dtpNgayLap"
        dtpNgayLap.Size = New Size(573, 57)
        dtpNgayLap.TabIndex = 3
        dtpNgayLap.Value = New Date(2025, 8, 17, 0, 0, 0, 0)
        ' 
        ' dgvHoaDon
        ' 
        dgvHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvHoaDon.Location = New Point(176, 145)
        dgvHoaDon.Name = "dgvHoaDon"
        dgvHoaDon.RowHeadersWidth = 82
        dgvHoaDon.Size = New Size(1405, 291)
        dgvHoaDon.TabIndex = 4
        ' 
        ' cbNhanVien
        ' 
        cbNhanVien.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cbNhanVien.FormattingEnabled = True
        cbNhanVien.Location = New Point(1181, 522)
        cbNhanVien.Name = "cbNhanVien"
        cbNhanVien.Size = New Size(400, 58)
        cbNhanVien.TabIndex = 5
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(974, 530)
        Label3.Name = "Label3"
        Label3.Size = New Size(188, 50)
        Label3.TabIndex = 2
        Label3.Text = "Nhân viên"
        ' 
        ' Panel1
        ' 
        Panel1.Location = New Point(986, 701)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1, 200)
        Panel1.TabIndex = 6
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(674, 804)
        Label4.Name = "Label4"
        Label4.Size = New Size(401, 50)
        Label4.TabIndex = 2
        Label4.Text = "Thông tin khách hàng"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(176, 925)
        Label5.Name = "Label5"
        Label5.Size = New Size(134, 50)
        Label5.TabIndex = 2
        Label5.Text = "Tên KH"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(989, 925)
        Label6.Name = "Label6"
        Label6.Size = New Size(97, 50)
        Label6.TabIndex = 2
        Label6.Text = "SĐT "
        ' 
        ' txtSDT
        ' 
        txtSDT.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtSDT.Location = New Point(1181, 918)
        txtSDT.Name = "txtSDT"
        txtSDT.Size = New Size(400, 57)
        txtSDT.TabIndex = 1
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(176, 1066)
        Label7.Name = "Label7"
        Label7.Size = New Size(133, 50)
        Label7.TabIndex = 2
        Label7.Text = "Địa chỉ"
        ' 
        ' txtDiaChi
        ' 
        txtDiaChi.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtDiaChi.Location = New Point(354, 1063)
        txtDiaChi.Name = "txtDiaChi"
        txtDiaChi.Size = New Size(400, 57)
        txtDiaChi.TabIndex = 1
        ' 
        ' btnTaoHoaDon
        ' 
        btnTaoHoaDon.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnTaoHoaDon.Location = New Point(763, 1193)
        btnTaoHoaDon.Name = "btnTaoHoaDon"
        btnTaoHoaDon.Size = New Size(309, 73)
        btnTaoHoaDon.TabIndex = 7
        btnTaoHoaDon.Text = "Tạo hóa đơn"
        btnTaoHoaDon.UseVisualStyleBackColor = True
        ' 
        ' btnDong
        ' 
        btnDong.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDong.Location = New Point(1121, 1193)
        btnDong.Name = "btnDong"
        btnDong.Size = New Size(309, 73)
        btnDong.TabIndex = 7
        btnDong.Text = "Đóng"
        btnDong.UseVisualStyleBackColor = True
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(184, 680)
        Label8.Name = "Label8"
        Label8.Size = New Size(132, 50)
        Label8.TabIndex = 2
        Label8.Text = "Tên ĐT"
        ' 
        ' txtTenDT
        ' 
        txtTenDT.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtTenDT.Location = New Point(354, 677)
        txtTenDT.Name = "txtTenDT"
        txtTenDT.Size = New Size(400, 57)
        txtTenDT.TabIndex = 1
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(974, 680)
        Label9.Name = "Label9"
        Label9.Size = New Size(252, 50)
        Label9.TabIndex = 2
        Label9.Text = "Số lượng mua"
        ' 
        ' txtSoLuongMua
        ' 
        txtSoLuongMua.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtSoLuongMua.Location = New Point(1266, 677)
        txtSoLuongMua.Name = "txtSoLuongMua"
        txtSoLuongMua.Size = New Size(315, 57)
        txtSoLuongMua.TabIndex = 1
        ' 
        ' btnThem
        ' 
        btnThem.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnThem.Location = New Point(398, 1193)
        btnThem.Name = "btnThem"
        btnThem.Size = New Size(309, 73)
        btnThem.TabIndex = 7
        btnThem.Text = "Thêm"
        btnThem.UseVisualStyleBackColor = True
        ' 
        ' frmLapHoaDon
        ' 
        AutoScaleDimensions = New SizeF(13F, 32F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1770, 1294)
        Controls.Add(btnDong)
        Controls.Add(btnThem)
        Controls.Add(btnTaoHoaDon)
        Controls.Add(Panel1)
        Controls.Add(cbNhanVien)
        Controls.Add(dgvHoaDon)
        Controls.Add(dtpNgayLap)
        Controls.Add(Label3)
        Controls.Add(Label4)
        Controls.Add(Label6)
        Controls.Add(Label7)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(Label5)
        Controls.Add(Label2)
        Controls.Add(txtSDT)
        Controls.Add(txtDiaChi)
        Controls.Add(txtSoLuongMua)
        Controls.Add(txtTenDT)
        Controls.Add(txtTenKH)
        Controls.Add(Label1)
        Name = "frmLapHoaDon"
        Text = "LapHoaDon"
        CType(dgvHoaDon, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txtTenKH As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents dtpNgayLap As DateTimePicker
    Friend WithEvents dgvHoaDon As DataGridView
    Friend WithEvents cbNhanVien As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtSDT As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtDiaChi As TextBox
    Friend WithEvents btnTaoHoaDon As Button
    Friend WithEvents btnDong As Button
    Friend WithEvents Label8 As Label
    Friend WithEvents txtTenDT As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtSoLuongMua As TextBox
    Friend WithEvents btnThem As Button
End Class
