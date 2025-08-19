Imports System.Security.Cryptography
Imports System.Text
Imports ClosedXML.Excel
Imports Microsoft.Data.SqlClient
Public Class ThuVien
    Public conn As New SqlConnection
    Public daDangNhap As Boolean = False
    Public tenDangNhap As String = ""
    Public quyenDaDangNhap As String = ""

    ' 1. Hàm Kết Nối - Trả về một SqlConnection đang mở
    Public Function KetNoi() As SqlConnection
        Dim duongDan As String = "Data Source=DESKTOP-H7IEJBB\SQLEXPRESS;Initial Catalog=QuanLyCuaHangBanDienThoaiDiDong;Integrated Security=True;Trust Server Certificate=True"
        Dim conn As New SqlConnection(duongDan)
        Try
            conn.Open()
        Catch ex As Exception
            MessageBox.Show("Lỗi kết nối: " & ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return conn
    End Function

    ' 2. Ham lay du lieu - tra ve Datatable tu cau truy van
    Public Function layDuLieu(cauTruyVan As String) As DataTable
        Dim dt As New DataTable()
        Using conn As SqlConnection = KetNoi()
            Try
                Dim cmd As New SqlCommand(cauTruyVan, conn)
                Dim da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            Catch ex As Exception
                MessageBox.Show("Lỗi kết nối: " & ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
        Return dt
    End Function

    '3. Ham gan nguon cho DataGridView
    Public Sub ganNguonDataGridView(dgv As DataGridView, cauTruyVan As String)
        Dim dt As DataTable = layDuLieu(cauTruyVan)
        dgv.DataSource = dt
    End Sub

    '4. Ham gan nguon cho ComboBox
    Public Sub ganNguonComboBox(cb As ComboBox, cauTruyVan As String)
        Dim dt As DataTable = layDuLieu(cauTruyVan)
        cb.DataSource = dt
    End Sub

    '5. Ham lay gia tri Scalar
    Public Function layGiaTriScalar(sql As String) As Object
        Dim conn As SqlConnection = KetNoi()
        If conn.State = ConnectionState.Closed Then
            conn.Open()
        End If
        Dim cmd As New SqlCommand(sql, conn)
        Dim result = cmd.ExecuteScalar()
        conn.Close()
        Return result
    End Function

    '6. Hàm xuất dữ liệu ra file excel
    Public Sub ExportDataGridViewToXLSX(dgv As DataGridView, filePath As String)
        Try
            Using workbook = New XLWorkbook()
                Dim worksheet = workbook.Worksheets.Add("Sheet1")

                ' Ghi header
                For col = 0 To dgv.Columns.Count - 1
                    worksheet.Cell(1, col + 1).Value = dgv.Columns(col).HeaderText
                Next

                ' Ghi dữ liệu, xử lý kiểu DateTime
                For row = 0 To dgv.Rows.Count - 1
                    If Not dgv.Rows(row).IsNewRow Then
                        For col = 0 To dgv.Columns.Count - 1
                            Dim cellValue = dgv.Rows(row).Cells(col).Value
                            If cellValue IsNot Nothing Then
                                If TypeOf cellValue Is DateTime Then
                                    ' Nếu giá trị là DateTime, convert thành DateTime để Excel nhận đúng kiểu
                                    worksheet.Cell(row + 2, col + 1).Value = CType(cellValue, DateTime)
                                    ' Có thể định dạng thêm cho cell đó
                                    worksheet.Cell(row + 2, col + 1).Style.DateFormat.Format = "dd/MM/yyyy"
                                Else
                                    ' Các kiểu dữ liệu khác gán bình thường
                                    worksheet.Cell(row + 2, col + 1).Value = cellValue.ToString()
                                End If
                            Else
                                worksheet.Cell(row + 2, col + 1).Value = ""
                            End If
                        Next
                    End If
                Next

                workbook.SaveAs(filePath)
            End Using

            MessageBox.Show("Xuất file XLSX thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Lỗi khi xuất file: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    '7. Hàm lấy dữ liệu hỗ trợ tham số
    Public Function layDuLieuThamSo(cauTruyVan As String, ParamArray thamSo() As SqlParameter) As DataTable
        Dim dt As New DataTable()
        Using conn As SqlConnection = KetNoi()
            Try
                If conn.State = ConnectionState.Closed Then
                    conn.Open()
                End If
                Dim cmd As New SqlCommand(cauTruyVan, conn)

                If thamSo IsNot Nothing AndAlso thamSo.Length > 0 Then
                    cmd.Parameters.AddRange(thamSo)
                End If

                Dim da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            Catch ex As Exception
                MessageBox.Show("Lỗi SQL: " & ex.Message)
            End Try
        End Using
        Return dt
    End Function

    '8. Hàm băm mật khẩu
    Public Function hashPassword(password As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(password.Trim())
            Dim hash As Byte() = sha256.ComputeHash(bytes)
            Return Convert.ToBase64String(hash)
        End Using
    End Function

    Public Function kiemTraDangNhap(ByVal ten As String, ByVal matKhau As String) As Boolean

        Dim cauLenh As String = "SELECT * FROM TaiKhoan WHERE TenDN = @TenDN AND MatKhau = @MatKhau"
        Dim dt As DataTable = layDuLieuThamSo(cauLenh, New SqlParameter("@TenDN", ten.Trim()), New SqlParameter("@MatKhau", matKhau))

        Return dt.Rows.Count > 0
    End Function

    '9. Hàm thêm dữ liệu hash
    Public Function themDuLieuHash(cauLenhTruyVan As String, ParamArray thamSo() As SqlParameter) As Integer
        Using conn As SqlConnection = KetNoi()
            Try
                If conn.State = ConnectionState.Closed Then
                    conn.Open()
                End If
                Dim cmd As New SqlCommand(cauLenhTruyVan, conn)
                If thamSo IsNot Nothing AndAlso thamSo.Length > 0 Then
                    cmd.Parameters.AddRange(thamSo)
                End If
                Return cmd.ExecuteNonQuery()
            Catch ex As Exception
                MessageBox.Show("Lỗi SQL: " & ex.Message)
                Return 0
            End Try
        End Using
    End Function
    '10. Hàm kiểm tra quyền
    Public Function kiemTraQuyen(tenDangNhap As String) As String
        Dim cauLenh As String = "SELECT Quyen FROM TaiKhoan WHERE TenDN = N'" & tenDangNhap & "'"
        Dim dt As DataTable = layDuLieu(cauLenh)
        If dt.Rows.Count > 0 Then
            quyenDaDangNhap = dt.Rows(0)("Quyen").ToString()
            Return quyenDaDangNhap
        End If
        Return String.Empty
    End Function

    '11. Hàm tạo mã
    Public Function TaoMaTuDong(kyTu As String, tenBang As String, tenCot As String, Optional doDaiSo As Integer = 2) As String
        Dim cauLenh As String = $"SELECT MAX({tenCot}) FROM {tenBang}"
        Dim dt As DataTable = layDuLieu(cauLenh)

        Dim maMoi As String = kyTu & "01" ' mặc định nếu bảng rỗng

        If dt.Rows.Count > 0 AndAlso Not IsDBNull(dt.Rows(0)(0)) Then
            Dim maCu As String = dt.Rows(0)(0).ToString() ' ví dụ: SP12
            Dim soCu As Integer = 0

            ' Kiểm tra phần số có hợp lệ không
            If maCu.Length > kyTu.Length Then
                Integer.TryParse(maCu.Substring(kyTu.Length), soCu)
            End If

            Dim soMoi As Integer = soCu + 1
            maMoi = kyTu & soMoi.ToString("D" & doDaiSo.ToString()) ' format: D2 => 01, D3 => 001
        End If

        Return maMoi
    End Function
End Class
