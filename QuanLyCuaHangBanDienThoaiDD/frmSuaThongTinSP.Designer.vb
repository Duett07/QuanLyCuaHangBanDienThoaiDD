<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSuaThongTinSP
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
        dgvHienThi = New DataGridView()
        Label1 = New Label()
        txtTimKiem = New TextBox()
        btnTimKiem = New Button()
        Label2 = New Label()
        Label3 = New Label()
        txtTenSP = New TextBox()
        Label4 = New Label()
        txtHangSX = New TextBox()
        Label5 = New Label()
        txtGiaBan = New TextBox()
        Label6 = New Label()
        rtbMoTa = New RichTextBox()
        btnSua = New Button()
        btnXoa = New Button()
        btnDong = New Button()
        CType(dgvHienThi, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgvHienThi
        ' 
        dgvHienThi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvHienThi.Location = New Point(86, 168)
        dgvHienThi.Name = "dgvHienThi"
        dgvHienThi.RowHeadersWidth = 82
        dgvHienThi.Size = New Size(1676, 391)
        dgvHienThi.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(563, 57)
        Label1.Name = "Label1"
        Label1.Size = New Size(591, 65)
        Label1.TabIndex = 1
        Label1.Text = "Sửa Thông Tin Sản Phẩm"
        ' 
        ' txtTimKiem
        ' 
        txtTimKiem.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtTimKiem.Location = New Point(532, 623)
        txtTimKiem.Name = "txtTimKiem"
        txtTimKiem.Size = New Size(571, 57)
        txtTimKiem.TabIndex = 2
        ' 
        ' btnTimKiem
        ' 
        btnTimKiem.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnTimKiem.Location = New Point(1164, 617)
        btnTimKiem.Name = "btnTimKiem"
        btnTimKiem.Size = New Size(218, 69)
        btnTimKiem.TabIndex = 3
        btnTimKiem.Text = "Tìm kiếm"
        btnTimKiem.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(712, 724)
        Label2.Name = "Label2"
        Label2.Size = New Size(368, 50)
        Label2.TabIndex = 4
        Label2.Text = "Thông tin sản phẩm"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(86, 814)
        Label3.Name = "Label3"
        Label3.Size = New Size(247, 50)
        Label3.TabIndex = 4
        Label3.Text = "Tên sản phẩm"
        ' 
        ' txtTenSP
        ' 
        txtTenSP.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtTenSP.Location = New Point(375, 811)
        txtTenSP.Name = "txtTenSP"
        txtTenSP.Size = New Size(470, 57)
        txtTenSP.TabIndex = 5
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(86, 952)
        Label4.Name = "Label4"
        Label4.Size = New Size(229, 50)
        Label4.TabIndex = 4
        Label4.Text = "Thương hiệu"
        ' 
        ' txtHangSX
        ' 
        txtHangSX.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtHangSX.Location = New Point(375, 949)
        txtHangSX.Name = "txtHangSX"
        txtHangSX.Size = New Size(470, 57)
        txtHangSX.TabIndex = 5
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(86, 1091)
        Label5.Name = "Label5"
        Label5.Size = New Size(147, 50)
        Label5.TabIndex = 4
        Label5.Text = "Giá bán"
        ' 
        ' txtGiaBan
        ' 
        txtGiaBan.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtGiaBan.Location = New Point(375, 1088)
        txtGiaBan.Name = "txtGiaBan"
        txtGiaBan.Size = New Size(470, 57)
        txtGiaBan.TabIndex = 5
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(1233, 791)
        Label6.Name = "Label6"
        Label6.Size = New Size(289, 50)
        Label6.TabIndex = 4
        Label6.Text = "Mô tả sản phẩm"
        ' 
        ' rtbMoTa
        ' 
        rtbMoTa.Location = New Point(954, 868)
        rtbMoTa.Name = "rtbMoTa"
        rtbMoTa.Size = New Size(808, 277)
        rtbMoTa.TabIndex = 6
        rtbMoTa.Text = ""
        ' 
        ' btnSua
        ' 
        btnSua.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSua.Location = New Point(532, 1220)
        btnSua.Name = "btnSua"
        btnSua.Size = New Size(211, 67)
        btnSua.TabIndex = 7
        btnSua.Text = "Sửa "
        btnSua.UseVisualStyleBackColor = True
        ' 
        ' btnXoa
        ' 
        btnXoa.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnXoa.Location = New Point(784, 1220)
        btnXoa.Name = "btnXoa"
        btnXoa.Size = New Size(208, 67)
        btnXoa.TabIndex = 7
        btnXoa.Text = "Xóa"
        btnXoa.UseVisualStyleBackColor = True
        ' 
        ' btnDong
        ' 
        btnDong.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDong.Location = New Point(1033, 1220)
        btnDong.Name = "btnDong"
        btnDong.Size = New Size(201, 67)
        btnDong.TabIndex = 7
        btnDong.Text = "Đóng"
        btnDong.UseVisualStyleBackColor = True
        ' 
        ' frmSuaThongTinSP
        ' 
        AutoScaleDimensions = New SizeF(13F, 32F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1859, 1312)
        Controls.Add(btnDong)
        Controls.Add(btnXoa)
        Controls.Add(btnSua)
        Controls.Add(rtbMoTa)
        Controls.Add(txtGiaBan)
        Controls.Add(Label5)
        Controls.Add(txtHangSX)
        Controls.Add(Label4)
        Controls.Add(txtTenSP)
        Controls.Add(Label6)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(btnTimKiem)
        Controls.Add(txtTimKiem)
        Controls.Add(Label1)
        Controls.Add(dgvHienThi)
        Name = "frmSuaThongTinSP"
        Text = "frmSuaThongTinSP"
        CType(dgvHienThi, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvHienThi As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents txtTimKiem As TextBox
    Friend WithEvents btnTimKiem As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtTenSP As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtHangSX As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtGiaBan As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents rtbMoTa As RichTextBox
    Friend WithEvents btnSua As Button
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnDong As Button
End Class
