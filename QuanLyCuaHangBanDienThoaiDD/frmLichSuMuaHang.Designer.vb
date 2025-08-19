<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLichSuMuaHang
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
        dgvLichSu = New DataGridView()
        Label1 = New Label()
        btnTimKiem = New Button()
        txtHoTen = New TextBox()
        Label2 = New Label()
        dtpNgayThang = New DateTimePicker()
        Label3 = New Label()
        btnDong = New Button()
        CType(dgvLichSu, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgvLichSu
        ' 
        dgvLichSu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvLichSu.Location = New Point(79, 145)
        dgvLichSu.Name = "dgvLichSu"
        dgvLichSu.RowHeadersWidth = 82
        dgvLichSu.Size = New Size(1780, 353)
        dgvLichSu.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 22.125F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(658, 36)
        Label1.Name = "Label1"
        Label1.Size = New Size(605, 78)
        Label1.TabIndex = 1
        Label1.Text = "LỊCH SỬ MUA HÀNG"
        ' 
        ' btnTimKiem
        ' 
        btnTimKiem.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnTimKiem.Location = New Point(733, 762)
        btnTimKiem.Name = "btnTimKiem"
        btnTimKiem.Size = New Size(226, 64)
        btnTimKiem.TabIndex = 2
        btnTimKiem.Text = "Tìm kiếm"
        btnTimKiem.UseVisualStyleBackColor = True
        ' 
        ' txtHoTen
        ' 
        txtHoTen.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtHoTen.Location = New Point(1327, 599)
        txtHoTen.Name = "txtHoTen"
        txtHoTen.Size = New Size(469, 57)
        txtHoTen.TabIndex = 3
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(125, 602)
        Label2.Name = "Label2"
        Label2.Size = New Size(231, 50)
        Label2.TabIndex = 4
        Label2.Text = "Ngày Tháng "
        ' 
        ' dtpNgayThang
        ' 
        dtpNgayThang.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dtpNgayThang.Location = New Point(394, 597)
        dtpNgayThang.Name = "dtpNgayThang"
        dtpNgayThang.Size = New Size(582, 57)
        dtpNgayThang.TabIndex = 5
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(1157, 602)
        Label3.Name = "Label3"
        Label3.Size = New Size(133, 50)
        Label3.TabIndex = 4
        Label3.Text = "Họ tên"
        ' 
        ' btnDong
        ' 
        btnDong.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDong.Location = New Point(1006, 762)
        btnDong.Name = "btnDong"
        btnDong.Size = New Size(226, 64)
        btnDong.TabIndex = 2
        btnDong.Text = "Đóng"
        btnDong.UseVisualStyleBackColor = True
        ' 
        ' frmLichSuMuaHang
        ' 
        AutoScaleDimensions = New SizeF(13F, 32F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1927, 854)
        Controls.Add(dtpNgayThang)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(txtHoTen)
        Controls.Add(btnDong)
        Controls.Add(btnTimKiem)
        Controls.Add(Label1)
        Controls.Add(dgvLichSu)
        Name = "frmLichSuMuaHang"
        Text = "LichSuMuaHang"
        CType(dgvLichSu, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvLichSu As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents btnTimKiem As Button
    Friend WithEvents txtHoTen As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents dtpNgayThang As DateTimePicker
    Friend WithEvents Label3 As Label
    Friend WithEvents btnDong As Button
End Class
