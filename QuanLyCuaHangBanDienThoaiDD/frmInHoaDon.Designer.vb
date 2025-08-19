<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmInHoaDon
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
        rtbHoaDon = New RichTextBox()
        btnInHoaDon = New Button()
        Label2 = New Label()
        Label3 = New Label()
        txtHoTen = New TextBox()
        txtSDT = New TextBox()
        Label4 = New Label()
        dtpNgayThang = New DateTimePicker()
        btnTimKiem = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 22.125F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(518, 39)
        Label1.Name = "Label1"
        Label1.Size = New Size(662, 78)
        Label1.TabIndex = 0
        Label1.Text = "HÓA ĐƠN MUA HÀNG"
        ' 
        ' rtbHoaDon
        ' 
        rtbHoaDon.Font = New Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        rtbHoaDon.Location = New Point(99, 153)
        rtbHoaDon.Name = "rtbHoaDon"
        rtbHoaDon.Size = New Size(1503, 613)
        rtbHoaDon.TabIndex = 1
        rtbHoaDon.Text = ""
        ' 
        ' btnInHoaDon
        ' 
        btnInHoaDon.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnInHoaDon.Location = New Point(695, 1115)
        btnInHoaDon.Name = "btnInHoaDon"
        btnInHoaDon.Size = New Size(342, 94)
        btnInHoaDon.TabIndex = 2
        btnInHoaDon.Text = "In hóa đơn"
        btnInHoaDon.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(99, 863)
        Label2.Name = "Label2"
        Label2.Size = New Size(276, 50)
        Label2.TabIndex = 3
        Label2.Text = "Tên khách hàng"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(99, 992)
        Label3.Name = "Label3"
        Label3.Size = New Size(215, 50)
        Label3.TabIndex = 3
        Label3.Text = "Ngày tháng"
        ' 
        ' txtHoTen
        ' 
        txtHoTen.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtHoTen.Location = New Point(406, 863)
        txtHoTen.Name = "txtHoTen"
        txtHoTen.Size = New Size(518, 57)
        txtHoTen.TabIndex = 4
        ' 
        ' txtSDT
        ' 
        txtSDT.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtSDT.Location = New Point(1134, 860)
        txtSDT.Name = "txtSDT"
        txtSDT.Size = New Size(468, 57)
        txtSDT.TabIndex = 4
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(1024, 863)
        Label4.Name = "Label4"
        Label4.Size = New Size(87, 50)
        Label4.TabIndex = 3
        Label4.Text = "SĐT"
        ' 
        ' dtpNgayThang
        ' 
        dtpNgayThang.Font = New Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dtpNgayThang.Location = New Point(406, 987)
        dtpNgayThang.Name = "dtpNgayThang"
        dtpNgayThang.Size = New Size(518, 57)
        dtpNgayThang.TabIndex = 5
        ' 
        ' btnTimKiem
        ' 
        btnTimKiem.Font = New Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnTimKiem.Location = New Point(1193, 979)
        btnTimKiem.Name = "btnTimKiem"
        btnTimKiem.Size = New Size(251, 77)
        btnTimKiem.TabIndex = 2
        btnTimKiem.Text = "Tìm kiếm"
        btnTimKiem.UseVisualStyleBackColor = True
        ' 
        ' frmInHoaDon
        ' 
        AutoScaleDimensions = New SizeF(13F, 32F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1704, 1237)
        Controls.Add(dtpNgayThang)
        Controls.Add(txtSDT)
        Controls.Add(txtHoTen)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(btnTimKiem)
        Controls.Add(btnInHoaDon)
        Controls.Add(rtbHoaDon)
        Controls.Add(Label1)
        Name = "frmInHoaDon"
        Text = "frmInHoaDon"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents rtbHoaDon As RichTextBox
    Friend WithEvents btnInHoaDon As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtHoTen As TextBox
    Friend WithEvents txtSDT As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents dtpNgayThang As DateTimePicker
    Friend WithEvents btnTimKiem As Button
End Class
