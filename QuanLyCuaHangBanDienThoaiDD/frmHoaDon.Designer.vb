<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmHoaDon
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
        dgvHoaDon = New DataGridView()
        btnXuatHoaDon = New Button()
        txtTimKiem = New TextBox()
        btnTimKiem = New Button()
        Label2 = New Label()
        Label3 = New Label()
        dtpNgayThang = New DateTimePicker()
        CType(dgvHoaDon, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 22.125F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(496, 56)
        Label1.Name = "Label1"
        Label1.Size = New Size(662, 78)
        Label1.TabIndex = 0
        Label1.Text = "HÓA ĐƠN MUA HÀNG"
        ' 
        ' dgvHoaDon
        ' 
        dgvHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvHoaDon.Location = New Point(132, 178)
        dgvHoaDon.Name = "dgvHoaDon"
        dgvHoaDon.RowHeadersWidth = 82
        dgvHoaDon.Size = New Size(1433, 393)
        dgvHoaDon.TabIndex = 1
        ' 
        ' btnXuatHoaDon
        ' 
        btnXuatHoaDon.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnXuatHoaDon.Location = New Point(861, 819)
        btnXuatHoaDon.Name = "btnXuatHoaDon"
        btnXuatHoaDon.Size = New Size(272, 65)
        btnXuatHoaDon.TabIndex = 2
        btnXuatHoaDon.Text = "Xuất hóa đơn"
        btnXuatHoaDon.UseVisualStyleBackColor = True
        ' 
        ' txtTimKiem
        ' 
        txtTimKiem.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtTimKiem.Location = New Point(1144, 667)
        txtTimKiem.Name = "txtTimKiem"
        txtTimKiem.Size = New Size(361, 57)
        txtTimKiem.TabIndex = 3
        ' 
        ' btnTimKiem
        ' 
        btnTimKiem.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnTimKiem.Location = New Point(534, 819)
        btnTimKiem.Name = "btnTimKiem"
        btnTimKiem.Size = New Size(286, 65)
        btnTimKiem.TabIndex = 2
        btnTimKiem.Text = "Tìm kiếm"
        btnTimKiem.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(981, 670)
        Label2.Name = "Label2"
        Label2.Size = New Size(133, 50)
        Label2.TabIndex = 4
        Label2.Text = "Họ tên"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(170, 670)
        Label3.Name = "Label3"
        Label3.Size = New Size(215, 50)
        Label3.TabIndex = 4
        Label3.Text = "Ngày tháng"
        ' 
        ' dtpNgayThang
        ' 
        dtpNgayThang.CalendarFont = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dtpNgayThang.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dtpNgayThang.Location = New Point(405, 670)
        dtpNgayThang.Name = "dtpNgayThang"
        dtpNgayThang.Size = New Size(353, 57)
        dtpNgayThang.TabIndex = 5
        ' 
        ' frmHoaDon
        ' 
        AutoScaleDimensions = New SizeF(13F, 32F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1701, 922)
        Controls.Add(dtpNgayThang)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(txtTimKiem)
        Controls.Add(btnTimKiem)
        Controls.Add(btnXuatHoaDon)
        Controls.Add(dgvHoaDon)
        Controls.Add(Label1)
        Name = "frmHoaDon"
        Text = "HoaDon"
        CType(dgvHoaDon, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents dgvHoaDon As DataGridView
    Friend WithEvents btnXuatHoaDon As Button
    Friend WithEvents txtTimKiem As TextBox
    Friend WithEvents btnTimKiem As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents dtpNgayThang As DateTimePicker
End Class
