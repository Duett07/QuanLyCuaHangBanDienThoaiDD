<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDoanhThu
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
        dtpTu = New DateTimePicker()
        dtpDen = New DateTimePicker()
        btnThongKe = New Button()
        dgvDoanhThu = New DataGridView()
        btnXuatExcel = New Button()
        btnDong = New Button()
        Label4 = New Label()
        txtTongDoanhThu = New TextBox()
        CType(dgvDoanhThu, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 22.125F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(512, 33)
        Label1.Name = "Label1"
        Label1.Size = New Size(708, 78)
        Label1.TabIndex = 0
        Label1.Text = "THỐNG KÊ DOANH THU"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(189, 174)
        Label2.Name = "Label2"
        Label2.Size = New Size(161, 50)
        Label2.TabIndex = 1
        Label2.Text = "Từ ngày:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(775, 174)
        Label3.Name = "Label3"
        Label3.Size = New Size(88, 50)
        Label3.TabIndex = 1
        Label3.Text = "Đến"
        ' 
        ' dtpTu
        ' 
        dtpTu.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dtpTu.Location = New Point(352, 169)
        dtpTu.Name = "dtpTu"
        dtpTu.Size = New Size(400, 57)
        dtpTu.TabIndex = 2
        ' 
        ' dtpDen
        ' 
        dtpDen.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dtpDen.Location = New Point(882, 169)
        dtpDen.Name = "dtpDen"
        dtpDen.Size = New Size(400, 57)
        dtpDen.TabIndex = 2
        ' 
        ' btnThongKe
        ' 
        btnThongKe.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnThongKe.Location = New Point(1355, 161)
        btnThongKe.Name = "btnThongKe"
        btnThongKe.Size = New Size(213, 72)
        btnThongKe.TabIndex = 3
        btnThongKe.Text = "Thống kê"
        btnThongKe.UseVisualStyleBackColor = True
        ' 
        ' dgvDoanhThu
        ' 
        dgvDoanhThu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvDoanhThu.Location = New Point(158, 268)
        dgvDoanhThu.Name = "dgvDoanhThu"
        dgvDoanhThu.RowHeadersWidth = 82
        dgvDoanhThu.Size = New Size(1440, 390)
        dgvDoanhThu.TabIndex = 4
        ' 
        ' btnXuatExcel
        ' 
        btnXuatExcel.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnXuatExcel.Location = New Point(624, 838)
        btnXuatExcel.Name = "btnXuatExcel"
        btnXuatExcel.Size = New Size(213, 71)
        btnXuatExcel.TabIndex = 3
        btnXuatExcel.Text = "Xuất Excel"
        btnXuatExcel.UseVisualStyleBackColor = True
        ' 
        ' btnDong
        ' 
        btnDong.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDong.Location = New Point(903, 838)
        btnDong.Name = "btnDong"
        btnDong.Size = New Size(213, 71)
        btnDong.TabIndex = 3
        btnDong.Text = "Đóng"
        btnDong.UseVisualStyleBackColor = True
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(451, 736)
        Label4.Name = "Label4"
        Label4.Size = New Size(294, 50)
        Label4.TabIndex = 1
        Label4.Text = "Tổng doanh thu:"
        ' 
        ' txtTongDoanhThu
        ' 
        txtTongDoanhThu.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtTongDoanhThu.Location = New Point(743, 733)
        txtTongDoanhThu.Name = "txtTongDoanhThu"
        txtTongDoanhThu.Size = New Size(511, 57)
        txtTongDoanhThu.TabIndex = 5
        ' 
        ' frmDoanhThu
        ' 
        AutoScaleDimensions = New SizeF(13F, 32F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1760, 950)
        Controls.Add(txtTongDoanhThu)
        Controls.Add(dgvDoanhThu)
        Controls.Add(btnDong)
        Controls.Add(btnXuatExcel)
        Controls.Add(btnThongKe)
        Controls.Add(dtpDen)
        Controls.Add(dtpTu)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "frmDoanhThu"
        Text = "DoanhThu"
        CType(dgvDoanhThu, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents dtpTu As DateTimePicker
    Friend WithEvents dtpDen As DateTimePicker
    Friend WithEvents btnThongKe As Button
    Friend WithEvents dgvDoanhThu As DataGridView
    Friend WithEvents btnXuatExcel As Button
    Friend WithEvents btnDong As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents txtTongDoanhThu As TextBox
End Class
