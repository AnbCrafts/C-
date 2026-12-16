Imports Microsoft.VisualBasic
Imports System.Data
Imports BD_PROLEAD.DataAccess

Public Class SchemeTripBeneficiaryReportClass

    Public Function GetBeneficiaryWiseStatusReport() As DataSet
        Dim ds As DataSet
        ds = DBFactory.GetHelper().ExecuteDataSet("[dbo].[SchemeTrip_BeneficiaryWise_Status_Report_Get]", CommandType.StoredProcedure)
        Return ds
    End Function

End Class
