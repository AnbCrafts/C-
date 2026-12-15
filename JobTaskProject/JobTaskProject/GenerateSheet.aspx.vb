Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports NPOI.HSSF.UserModel
Imports NPOI.SS.UserModel
Imports NPOI.SS.Util

Public Class GenerateSheet
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub btnGenerate_Click(sender As Object, e As EventArgs)
        Try
            Dim dt As DataTable = GetReportData()
            If dt Is Nothing OrElse dt.Rows.Count = 0 Then
                lblMessage.Text = "No records found."
                Return
            End If

            ExportToExcel(dt)
        Catch ex As Exception
            lblMessage.Text = "Error: " & ex.Message
        End Try
    End Sub

    Private Function GetReportData() As DataTable
        Dim dt As New DataTable()
        Dim connStr As String = ConfigurationManager.ConnectionStrings("JobTestDB").ConnectionString

        Using conn As New SqlConnection(connStr)
            Using cmd As New SqlCommand("sp_FetchAllSheetDetails", conn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.CommandTimeout = 300
                Using da As New SqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using
        End Using

        Return dt
    End Function

    Private Sub ExportToExcel(dt As DataTable)
        Dim wb As New HSSFWorkbook()
        Dim sheet As ISheet = wb.CreateSheet("Sheet1")

        ' Fonts & Styles
        Dim boldFont As IFont = wb.CreateFont()
        boldFont.FontName = "Calibri"
        boldFont.FontHeightInPoints = 11
        boldFont.IsBold = True

        Dim titleStyle As ICellStyle = wb.CreateCellStyle()
        titleStyle.SetFont(boldFont)
        titleStyle.Alignment = HorizontalAlignment.Center
        titleStyle.VerticalAlignment = VerticalAlignment.Center

        Dim headerStyle As ICellStyle = wb.CreateCellStyle()
        headerStyle.SetFont(boldFont)
        headerStyle.Alignment = HorizontalAlignment.Center
        headerStyle.VerticalAlignment = VerticalAlignment.Center
        headerStyle.FillForegroundColor = IndexedColors.Grey25Percent.Index
        headerStyle.FillPattern = FillPattern.SolidForeground
        headerStyle.BorderTop = BorderStyle.Thin
        headerStyle.BorderBottom = BorderStyle.Thin
        headerStyle.BorderLeft = BorderStyle.Thin
        headerStyle.BorderRight = BorderStyle.Thin

        Dim textStyle As ICellStyle = wb.CreateCellStyle()
        textStyle.BorderTop = BorderStyle.Thin
        textStyle.BorderBottom = BorderStyle.Thin
        textStyle.BorderLeft = BorderStyle.Thin
        textStyle.BorderRight = BorderStyle.Thin

        Dim numStyle As ICellStyle = wb.CreateCellStyle()
        numStyle.CloneStyleFrom(textStyle)
        numStyle.Alignment = HorizontalAlignment.Right

        ' Row 0: Title Banner
        Dim row0 As IRow = sheet.CreateRow(0)
        Dim dateCell As ICell = row0.CreateCell(0)
        dateCell.SetCellValue("Report as on " & DateTime.Now.ToString("dd-MM-yyyy"))
        dateCell.CellStyle = titleStyle
        sheet.AddMergedRegion(New CellRangeAddress(0, 0, 0, 1))

        Dim titleCell As ICell = row0.CreateCell(2)
        titleCell.SetCellValue("Scheme Trip Beneficiary Wise Status Report")
        titleCell.CellStyle = titleStyle
        sheet.AddMergedRegion(New CellRangeAddress(0, 0, 2, dt.Columns.Count - 1))

        ' Row 1: Column Headers from sp_FetchAllSheetDetails
        Dim row1 As IRow = sheet.CreateRow(1)
        For colIdx As Integer = 0 To dt.Columns.Count - 1
            Dim hCell As ICell = row1.CreateCell(colIdx)
            hCell.SetCellValue(dt.Columns(colIdx).ColumnName)
            hCell.CellStyle = headerStyle
        Next

        ' Row 2+: Data Rows
        Dim numericCols As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
            "Per Pax Amount", "No of Beneficiary", "Beneficiary Total Value", "TDS Rate", "TDS Amount"
        }

        For rIdx As Integer = 0 To dt.Rows.Count - 1
            Dim dataRow As IRow = sheet.CreateRow(rIdx + 2)
            For cIdx As Integer = 0 To dt.Columns.Count - 1
                Dim cell As ICell = dataRow.CreateCell(cIdx)
                Dim colName As String = dt.Columns(cIdx).ColumnName
                Dim rawVal As Object = dt.Rows(rIdx)(cIdx)

                If numericCols.Contains(colName) Then
                    Dim numVal As Double = 0
                    If rawVal IsNot DBNull.Value Then Double.TryParse(rawVal.ToString(), numVal)
                    cell.SetCellValue(numVal)
                    cell.CellStyle = numStyle
                Else
                    cell.SetCellValue(If(rawVal Is DBNull.Value, String.Empty, rawVal.ToString()))
                    cell.CellStyle = textStyle
                End If
            Next
        Next

        ' Stream .xls to browser
        Dim fileName As String = "Scheme_Trip_Beneficiary_Wise_Status_Report_" & DateTime.Now.ToString("dd_MM_yyyy") & ".xls"
        Using ms As New MemoryStream()
            wb.Write(ms)
            Response.Clear()
            Response.Buffer = True
            Response.ContentType = "application/vnd.ms-excel"
            Response.AddHeader("content-disposition", "attachment; filename=" & fileName)
            Response.BinaryWrite(ms.ToArray())
            Response.Flush()
            HttpContext.Current.ApplicationInstance.CompleteRequest()
        End Using
    End Sub

End Class