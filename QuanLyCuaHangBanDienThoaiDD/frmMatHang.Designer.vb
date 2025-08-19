<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMatHang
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
        dgvMatHang = New DataGridView()
        Label1 = New Label()
        txtTimKiem = New TextBox()
        btnTimKiem = New Button()
        btnDong = New Button()
        rtbMoTaSP = New RichTextBox()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        txtGiaTienMin = New TextBox()
        Label6 = New Label()
        txtGiaTienMax = New TextBox()
        CType(dgvMatHang, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgvMatHang
        ' 
        dgvMatHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvMatHang.Location = New Point(127, 145)
        dgvMatHang.Name = "dgvMatHang"
        dgvMatHang.RowHeadersWidth = 82
        dgvMatHang.Size = New Size(1533, 426)
        dgvMatHang.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 22.125F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(721, 38)
        Label1.Name = "Label1"
        Label1.Size = New Size(356, 78)
        Label1.TabIndex = 1
        Label1.Text = "MẶT HÀNG"
        ' 
        ' txtTimKiem
        ' 
        txtTimKiem.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtTimKiem.Location = New Point(440, 624)
        txtTimKiem.Name = "txtTimKiem"
        txtTimKiem.Size = New Size(731, 57)
        txtTimKiem.TabIndex = 3
        ' 
        ' btnTimKiem
        ' 
        btnTimKiem.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnTimKiem.Location = New Point(1362, 618)
        btnTimKiem.Name = "btnTimKiem"
        btnTimKiem.Size = New Size(201, 68)
        btnTimKiem.TabIndex = 4
        btnTimKiem.Text = "Tìm kiếm"
        btnTimKiem.UseVisualStyleBackColor = True
        ' 
        ' btnDong
        ' 
        btnDong.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDong.Location = New Point(797, 1162)
        btnDong.Name = "btnDong"
        btnDong.Size = New Size(201, 70)
        btnDong.TabIndex = 4
        btnDong.Text = "Đóng"
        btnDong.UseVisualStyleBackColor = True
        ' 
        ' rtbMoTaSP
        ' 
        rtbMoTaSP.Location = New Point(314, 954)
        rtbMoTaSP.Name = "rtbMoTaSP"
        rtbMoTaSP.Size = New Size(1168, 190)
        rtbMoTaSP.TabIndex = 5
        rtbMoTaSP.Text = ""
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(750, 890)
        Label2.Name = "Label2"
        Label2.Size = New Size(289, 50)
        Label2.TabIndex = 6
        Label2.Text = "Mô tả sản phẩm"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(127, 627)
        Label3.Name = "Label3"
        Label3.Size = New Size(252, 50)
        Label3.TabIndex = 6
        Label3.Text = "Tên điện thoại"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(127, 758)
        Label4.Name = "Label4"
        Label4.Size = New Size(165, 50)
        Label4.TabIndex = 6
        Label4.Text = "Giá tiền: "
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(316, 758)
        Label5.Name = "Label5"
        Label5.Size = New Size(63, 50)
        Label5.TabIndex = 6
        Label5.Text = "Từ"
        ' 
        ' txtGiaTienMin
        ' 
        txtGiaTienMin.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtGiaTienMin.Location = New Point(411, 755)
        txtGiaTienMin.Name = "txtGiaTienMin"
        txtGiaTienMin.Size = New Size(350, 57)
        txtGiaTienMin.TabIndex = 3
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(797, 758)
        Label6.Name = "Label6"
        Label6.Size = New Size(88, 50)
        Label6.TabIndex = 6
        Label6.Text = "Đến"
        ' 
        ' txtGiaTienMax
        ' 
        txtGiaTienMax.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtGiaTienMax.Location = New Point(917, 755)
        txtGiaTienMax.Name = "txtGiaTienMax"
        txtGiaTienMax.Size = New Size(350, 57)
        txtGiaTienMax.TabIndex = 3
        ' 
        ' frmMatHang
        ' 
        AutoScaleDimensions = New SizeF(13F, 32F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1800, 1262)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(rtbMoTaSP)
        Controls.Add(btnDong)
        Controls.Add(btnTimKiem)
        Controls.Add(txtGiaTienMax)
        Controls.Add(txtGiaTienMin)
        Controls.Add(txtTimKiem)
        Controls.Add(Label1)
        Controls.Add(dgvMatHang)
        Name = "frmMatHang"
        Text = "Mat Hang"
        CType(dgvMatHang, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvMatHang As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents txtTimKiem As TextBox
    Friend WithEvents btnTimKiem As Button
    Friend WithEvents btnDong As Button
    Friend WithEvents rtbMoTaSP As RichTextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtGiaTienMin As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtGiaTienMax As TextBox
End Class
