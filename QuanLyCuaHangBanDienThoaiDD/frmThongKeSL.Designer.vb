<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmThongKeSL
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
        CType(dgvHienThi, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 19.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(315, 54)
        Label1.Name = "Label1"
        Label1.Size = New Size(717, 71)
        Label1.TabIndex = 0
        Label1.Text = "THỐNG KÊ SỐ LƯỢNG TỒN"
        ' 
        ' dgvHienThi
        ' 
        dgvHienThi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvHienThi.Location = New Point(168, 162)
        dgvHienThi.Name = "dgvHienThi"
        dgvHienThi.RowHeadersWidth = 82
        dgvHienThi.Size = New Size(1025, 376)
        dgvHienThi.TabIndex = 1
        ' 
        ' btnThongKe
        ' 
        btnThongKe.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnThongKe.Location = New Point(228, 641)
        btnThongKe.Name = "btnThongKe"
        btnThongKe.Size = New Size(228, 69)
        btnThongKe.TabIndex = 4
        btnThongKe.Text = "Thống kê"
        btnThongKe.UseVisualStyleBackColor = True
        ' 
        ' btnXuat
        ' 
        btnXuat.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnXuat.Location = New Point(539, 641)
        btnXuat.Name = "btnXuat"
        btnXuat.Size = New Size(228, 69)
        btnXuat.TabIndex = 4
        btnXuat.Text = "Xuất Excel"
        btnXuat.UseVisualStyleBackColor = True
        ' 
        ' btnDong
        ' 
        btnDong.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDong.Location = New Point(858, 641)
        btnDong.Name = "btnDong"
        btnDong.Size = New Size(228, 69)
        btnDong.TabIndex = 4
        btnDong.Text = "Đóng"
        btnDong.UseVisualStyleBackColor = True
        ' 
        ' frmThongKeSL
        ' 
        AutoScaleDimensions = New SizeF(13F, 32F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1407, 772)
        Controls.Add(btnDong)
        Controls.Add(btnXuat)
        Controls.Add(btnThongKe)
        Controls.Add(dgvHienThi)
        Controls.Add(Label1)
        Name = "frmThongKeSL"
        Text = "frmThongKeSL"
        CType(dgvHienThi, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents dgvHienThi As DataGridView
    Friend WithEvents btnThongKe As Button
    Friend WithEvents btnXuat As Button
    Friend WithEvents btnDong As Button
End Class
