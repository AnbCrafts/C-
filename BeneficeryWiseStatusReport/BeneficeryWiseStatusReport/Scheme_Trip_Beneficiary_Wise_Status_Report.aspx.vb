Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.IO
Imports System.Web
Imports System.Web.UI
Imports BD_PROLEAD.Web
Imports Microsoft.VisualBasic
Imports NPOI.HSSF.UserModel
Imports NPOI.SS.UserModel


Partial Class Scheme_Trip_Beneficiary_Wise_Status_Report
    Inherits System.Web.UI.Page

    Dim userInfo As BD_PROLEADUserEntity = New BD_PROLEADUserEntity()

#Region "PageLoad Event"
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        CheckLogin()
        If Not IsPostBack Then
            Dim site As MasterPage = Me.Master
            Dim lbl As Label = site.FindControl("lblPageHeader")
            lbl.Text = "Scheme Trip Beneficiary Wise Status Report"
        End If
    End Sub
#End Region

#Region "Check Login subroutine"
    Private Sub CheckLogin()
        If (Not (Session(Constant.SessionKeys.UserInfo) Is Nothing)) Then
            userInfo = CType(Session(Constant.SessionKeys.UserInfo), BD_PROLEADUserEntity)
        Else
            Response.Redirect("~/Login.aspx")
        End If
    End Sub
#End Region

    Protected Sub btnReport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnReport.Click
        lblValidationMessage.Text = String.Empty
        Dim ds As New DataSet()
        Dim obj As New SchemeTripBeneficiaryReportClass()
        Try
            ds = obj.GetBeneficiaryWiseStatusReport()
            If (Not (ds Is Nothing) AndAlso ds.Tables.Count > 0 AndAlso Not (ds.Tables(0) Is Nothing) AndAlso ds.Tables(0).Rows.Count > 0) Then
                ExportToExcelSheet(ds)
            Else
                lblValidationMessage.Text = "No Data Found."
            End If
        Catch ex As Exception
            lblValidationMessage.Text = "Error: " & ex.Message
        End Try
    End Sub

#Region "Export To Excel"
    Protected Sub ExportToExcelSheet(ByVal dset As DataSet)
        Dim templatePath As String = Server.MapPath("~/Templates/Scheme_Trip_Beneficiary_Wise_Status_Report_Template.xls")
        Dim templateWorkbook As HSSFWorkbook
        Using fs As New FileStream(templatePath, FileMode.Open, FileAccess.Read)
            templateWorkbook = New HSSFWorkbook(fs, True)
        End Using

        Dim sheet As HSSFSheet = templateWorkbook.GetSheet("Sheet1")
        Dim dt As DataTable = dset.Tables(0)
        Dim totalCols As Integer = dt.Columns.Count

        ' Styles
        Dim dataFont As IFont = templateWorkbook.CreateFont()
        dataFont.FontName = "Calibri"
        dataFont.FontHeightInPoints = 11

        Dim styleLeft As ICellStyle = templateWorkbook.CreateCellStyle()
        styleLeft.SetFont(dataFont)
        styleLeft.Alignment = HorizontalAlignment.Left
        styleLeft.VerticalAlignment = VerticalAlignment.Center
        styleLeft.BorderTop = BorderStyle.Thin
        styleLeft.BorderBottom = BorderStyle.Thin
        styleLeft.BorderLeft = BorderStyle.Thin
        styleLeft.BorderRight = BorderStyle.Thin

        Dim styleCenter As ICellStyle = templateWorkbook.CreateCellStyle()
        styleCenter.CloneStyleFrom(styleLeft)
        styleCenter.Alignment = HorizontalAlignment.Center

        Dim styleNum As ICellStyle = templateWorkbook.CreateCellStyle()
        styleNum.CloneStyleFrom(styleLeft)
        styleNum.Alignment = HorizontalAlignment.Right

        ' Row 0: Dynamic date + report title (Row 1 headers already come from the template)
        Dim row0 As HSSFRow = sheet.GetRow(0)
        row0.GetCell(0).SetCellValue("Report As on Date - " & Format(Now, "dd/MM/yyyy"))
        row0.GetCell(2).SetCellValue("Scheme Trip Beneficiary Wise Status Report")

        ' Row 2+: Data Rows
        Dim numericCols As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
            "Per Pax Amount", "No of Beneficiary", "Beneficiary Total Value", "TDS Rate", "TDS Amount"
        }
        Dim centerColIndices As New HashSet(Of Integer) From {0, 3, 4, 5, 7, 8, 10}

        Dim rowsIndex As Integer = 2
        For i As Integer = 0 To dt.Rows.Count - 1
            Dim row As HSSFRow = sheet.CreateRow(rowsIndex)
            row.Height = 300
            For cIdx As Integer = 0 To totalCols - 1
                Dim cell As HSSFCell = row.CreateCell(cIdx)
                Dim colName As String = dt.Columns(cIdx).ColumnName
                Dim rawVal As Object = dt.Rows(i)(cIdx)

                If numericCols.Contains(colName) Then
                    Dim numVal As Double = 0
                    If rawVal IsNot DBNull.Value Then Double.TryParse(rawVal.ToString(), numVal)
                    cell.SetCellValue(numVal)
                    cell.CellStyle = styleNum
                Else
                    cell.SetCellValue(If(rawVal Is DBNull.Value, String.Empty, rawVal.ToString()))
                    cell.CellStyle = If(centerColIndices.Contains(cIdx), styleCenter, styleLeft)
                End If
            Next
            rowsIndex += 1
        Next

        Dim fileName As String = "Scheme_Trip_Beneficiary_Wise_Status_Report_" & UCase(userInfo.userIDEntity) & "_" & DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss") & ".xls"
        Using ms As New MemoryStream()
            templateWorkbook.Write(ms)
            Response.Clear()
            Response.Charset = ""
            Response.ContentType = "application/vnd.ms-excel"
            Response.AppendHeader("content-disposition", "attachment; filename=" & fileName)
            Response.Cache.SetCacheability(HttpCacheability.NoCache)
            Response.BinaryWrite(ms.ToArray())
            HttpContext.Current.Response.Flush()
            HttpContext.Current.Response.SuppressContent = True
            HttpContext.Current.ApplicationInstance.CompleteRequest()
        End Using
    End Sub
#End Region

End Class