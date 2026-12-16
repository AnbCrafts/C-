Imports System.Data
Imports System.Data.SqlClient
Imports BD_PROLEAD.DataAccess
Imports Microsoft.VisualBasic

Public Class Common
    Public Function EntityToDataTable(Of T)(ByVal entity As T) As DataTable
        Dim dt As New DataTable(GetType(T).Name)

        ' Get all public properties of the entity
        Dim props = GetType(T).GetProperties()

        ' Add columns
        For Each prop In props
            Dim colType As Type = If(prop.PropertyType.IsGenericType AndAlso
                             prop.PropertyType.GetGenericTypeDefinition() = GetType(Nullable(Of )),
                             Nullable.GetUnderlyingType(prop.PropertyType),
                             prop.PropertyType)

            dt.Columns.Add(prop.Name, colType)
        Next

        ' Add row with values
        Dim row = dt.NewRow()
        For Each prop In props
            row(prop.Name) = If(prop.GetValue(entity, Nothing), DBNull.Value)
        Next
        dt.Rows.Add(row)

        Return dt
    End Function

    Public Function ListToDataTable(Of T)(ByVal entities As IEnumerable(Of T)) As DataTable
        Dim dt As New DataTable(GetType(T).Name)

        ' Get all public properties of T
        Dim props = GetType(T).GetProperties()

        ' Add columns
        For Each prop In props
            Dim colType As Type = If(prop.PropertyType.IsGenericType AndAlso
                         prop.PropertyType.GetGenericTypeDefinition() = GetType(Nullable(Of )),
                         Nullable.GetUnderlyingType(prop.PropertyType),
                         prop.PropertyType)

            dt.Columns.Add(prop.Name, colType)
        Next

        ' Add rows for each entity in the list
        For Each entity In entities
            Dim row = dt.NewRow()
            For Each prop In props
                row(prop.Name) = If(prop.GetValue(entity, Nothing), DBNull.Value)
            Next
            dt.Rows.Add(row)
        Next

        Return dt
    End Function


#Region "Get Lov_Details from Table"

    Function GetLovDetails_BD(ByVal LovType As String, ByVal LovStatus As String) As DataSet

        Dim LovDetails As System.Data.DataSet

        Dim sqlParams(1) As SqlParameter

        sqlParams(0) = New SqlParameter()
        sqlParams(0).ParameterName = "@lov_type"
        sqlParams(0).DbType = DbType.String
        sqlParams(0).Direction = Data.ParameterDirection.Input
        sqlParams(0).Value = LovType

        sqlParams(1) = New SqlParameter()
        sqlParams(1).ParameterName = "@lov_status"
        sqlParams(1).DbType = DbType.String
        sqlParams(1).Direction = Data.ParameterDirection.Input
        sqlParams(1).Value = LovStatus

        LovDetails = DBFactory.GetHelper().ExecuteDataSet("[BD_APP_DB].[dbo].[Lov_Details_Get]", Data.CommandType.StoredProcedure, sqlParams)

        Return LovDetails

    End Function

#End Region


End Class
