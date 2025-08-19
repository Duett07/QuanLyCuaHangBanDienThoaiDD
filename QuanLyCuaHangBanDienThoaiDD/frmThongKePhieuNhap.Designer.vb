<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmThongKePhieuNhap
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
        dgvHienThi = New DataGridView()
        btnThongKe = New Button()
        btnXuat = New Button()
        btnDong = New Button()
        Label2 = New Label()
        dtpTuNgay = New DateTimePicker()
        Label3 = New Label()
        dtpDenNgay = New DateTimePicker()
        CType(dgvHienThi, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 19.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(561, 47)
        Label1.Name = "Label1"
        Label1.Size = New Size(639, 71)
        Label1.TabIndex = 0
        Label1.Text = "THỐNG KÊ PHIẾU NHẬP"
        ' 
        ' dgvHienThi
        ' 
        dgvHienThi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvHienThi.Location = New Point(128, 161)
        dgvHienThi.Name = "dgvHienThi"
        dgvHienThi.RowHeadersWidth = 82
        dgvHienThi.Size = New Size(1532, 442)
        dgvHienThi.TabIndex = 1
        ' 
        ' btnThongKe
        ' 
        btnThongKe.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnThongKe.Location = New Point(425, 844)
        btnThongKe.Name = "btnThongKe"
        btnThongKe.Size = New Size(252, 72)
        btnThongKe.TabIndex = 2
        btnThongKe.Text = "Thống kê"
        btnThongKe.UseVisualStyleBackColor = True
        ' 
        ' btnXuat
        ' 
        btnXuat.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnXuat.Location = New Point(740, 844)
        btnXuat.Name = "btnXuat"
        btnXuat.Size = New Size(252, 72)
        btnXuat.TabIndex = 2
        btnXuat.Text = "Xuất Excel"
        btnXuat.UseVisualStyleBackColor = True
        ' 
        ' btnDong
        ' 
        btnDong.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDong.Location = New Point(1057, 844)
        btnDong.Name = "btnDong"
        btnDong.Size = New Size(252, 72)
        btnDong.TabIndex = 2
        btnDong.Text = "Đóng"
        btnDong.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(226, 700)
        Label2.Name = "Label2"
        Label2.Size = New Size(161, 50)
        Label2.TabIndex = 3
        Label2.Text = "Từ ngày:"
        ' 
        ' dtpTuNgay
        ' 
        dtpTuNgay.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dtpTuNgay.Location = New Point(407, 695)
        dtpTuNgay.Name = "dtpTuNgay"
        dtpTuNgay.Size = New Size(487, 57)
        dtpTuNgay.TabIndex = 4
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(945, 700)
        Label3.Name = "Label3"
        Label3.Size = New Size(88, 50)
        Label3.TabIndex = 3
        Label3.Text = "Đến"
        ' 
        ' dtpDenNgay
        ' 
        dtpDenNgay.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dtpDenNgay.Location = New Point(1076, 695)
        dtpDenNgay.Name = "dtpDenNgay"
        dtpDenNgay.Size = New Size(487, 57)
        dtpDenNgay.TabIndex = 4
        ' 
        ' frmThongKePhieuNhap
        ' 
        AutoScaleDimensions = New SizeF(13F, 32F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1795, 949)
        Controls.Add(dtpDenNgay)
        Controls.Add(Label3)
        Controls.Add(dtpTuNgay)
        Controls.Add(Label2)
        Controls.Add(btnDong)
        Controls.Add(btnXuat)
        Controls.Add(btnThongKe)
        Controls.Add(dgvHienThi)
        Controls.Add(Label1)
        Name = "frmThongKePhieuNhap"
        Text = "frmThongKePhieuNhap"
        CType(dgvHienThi, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents dgvHienThi As DataGridView
    Friend WithEvents btnThongKe As Button
    Friend WithEvents btnXuat As Button
    Friend WithEvents btnDong As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents dtpTuNgay As DateTimePicker
    Friend WithEvents Label3 As Label
    Friend WithEvents dtpDenNgay As DateTimePicker
End Class
