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
        lblMessage.Text = String.Empty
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
        Dim templatePath As String = Server.MapPath("~/Templates/SheetTemplate.xls")
        If Not File.Exists(templatePath) Then
            Throw New FileNotFoundException("Excel template not found.", templatePath)
        End If

        Dim wb As HSSFWorkbook
        Using fs As New FileStream(templatePath, FileMode.Open, FileAccess.Read)
            wb = New HSSFWorkbook(fs, True)
        End Using

        Dim sheet As ISheet = wb.GetSheet("Sheet1")
        Dim totalCols As Integer = dt.Columns.Count

        ' Data Row Styles (Calibri 11pt with thin borders, matching template)
        Dim dataFont As IFont = wb.CreateFont()
        dataFont.FontName = "Calibri"
        dataFont.FontHeightInPoints = 11

        Dim textStyle As ICellStyle = wb.CreateCellStyle()
        textStyle.SetFont(dataFont)
        textStyle.Alignment = HorizontalAlignment.Left
        textStyle.VerticalAlignment = VerticalAlignment.Center
        textStyle.BorderTop = BorderStyle.Thin
        textStyle.BorderBottom = BorderStyle.Thin
        textStyle.BorderLeft = BorderStyle.Thin
        textStyle.BorderRight = BorderStyle.Thin

        Dim centerTextStyle As ICellStyle = wb.CreateCellStyle()
        centerTextStyle.CloneStyleFrom(textStyle)
        centerTextStyle.Alignment = HorizontalAlignment.Center

        Dim numStyle As ICellStyle = wb.CreateCellStyle()
        numStyle.CloneStyleFrom(textStyle)
        numStyle.Alignment = HorizontalAlignment.Right

        ' Row 0: Title Banner (preserves template Grey40Percent & PaleBlue styles)
        Dim row0 As IRow = If(sheet.GetRow(0), sheet.CreateRow(0))
        Dim dateCell As ICell = If(row0.GetCell(0), row0.CreateCell(0))
        dateCell.SetCellValue("Report as on " & DateTime.Now.ToString("dd-MM-yyyy"))

        Dim titleCell As ICell = If(row0.GetCell(2), row0.CreateCell(2))
        titleCell.SetCellValue("Scheme Trip Beneficiary Wise Status Report")

        If totalCols > 2 AndAlso totalCols <> 17 Then
            For i As Integer = sheet.NumMergedRegions - 1 To 0 Step -1
                Dim mr As CellRangeAddress = sheet.GetMergedRegion(i)
                If mr.FirstRow = 0 AndAlso mr.FirstColumn >= 2 Then
                    sheet.RemoveMergedRegion(i)
                End If
            Next
            Dim titleRestStyle As ICellStyle = If(row0.GetCell(3) IsNot Nothing, row0.GetCell(3).CellStyle, titleCell.CellStyle)
            For colIdx As Integer = 17 To totalCols - 1
                Dim extraTitleCell As ICell = If(row0.GetCell(colIdx), row0.CreateCell(colIdx))
                extraTitleCell.CellStyle = titleRestStyle
            Next
            sheet.AddMergedRegion(New CellRangeAddress(0, 0, 2, totalCols - 1))
        End If

        ' Row 1: Column Headers from sp_FetchAllSheetDetails (preserves template Yellow styles)
        Dim row1 As IRow = If(sheet.GetRow(1), sheet.CreateRow(1))
        Dim fallbackHeaderStyle As ICellStyle = If(row1.GetCell(0) IsNot Nothing, row1.GetCell(0).CellStyle, Nothing)
        For colIdx As Integer = 0 To totalCols - 1
            Dim hCell As ICell = row1.GetCell(colIdx)
            If hCell Is Nothing Then
                hCell = row1.CreateCell(colIdx)
                If fallbackHeaderStyle IsNot Nothing Then
                    hCell.CellStyle = fallbackHeaderStyle
                End If
            End If
            hCell.SetCellValue(dt.Columns(colIdx).ColumnName)
        Next

        ' Row 2+: Data Rows
        Dim numericCols As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
            "Per Pax Amount", "No of Beneficiary", "Beneficiary Total Value", "TDS Rate", "TDS Amount"
        }
        Dim centerColIndices As New HashSet(Of Integer) From {0, 3, 4, 5, 7, 8, 10}

        For rIdx As Integer = 0 To dt.Rows.Count - 1
            Dim dataRow As IRow = sheet.CreateRow(rIdx + 2)
            dataRow.Height = 300
            For cIdx As Integer = 0 To totalCols - 1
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
                    cell.CellStyle = If(centerColIndices.Contains(cIdx), centerTextStyle, textStyle)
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