Option Strict On
Imports System
Imports System.Collections.Generic
Imports System.Data
Imports Microsoft.Data.SqlClient

Public Class Practice4
    ' Default points to local SQL Server (MSSQLSERVER).
    ' For LocalDB instead, use: "Server=(localdb)\MSSQLLocalDB;Database=VBPracticeDb;Trusted_Connection=True;TrustServerCertificate=True;"
    Private Const ConnectionString As String =
        "Server=localhost;Database=VBPracticeDb;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=3;"

    ' 1. ExecuteReader: read rows into a List(Of Product)
    Public Shared Function GetProducts(minPrice As Decimal) As List(Of Product)
        Dim result As New List(Of Product)()
        Dim sql As String = "SELECT Id, Name, Price FROM Products WHERE Price >= @MinPrice ORDER BY Id"

        Using conn As New SqlConnection(ConnectionString),
              cmd As New SqlCommand(sql, conn)

            cmd.Parameters.Add("@MinPrice", SqlDbType.Decimal).Value = minPrice
            conn.Open()

            Using reader As SqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    Dim p As New Product() With {
                        .Id = reader.GetInt32(0),
                        .Name = If(reader.IsDBNull(1), String.Empty, reader.GetString(1)),
                        .Price = reader.GetDecimal(2)
                    }
                    result.Add(p)
                End While
            End Using
        End Using

        Return result
    End Function

    ' 2. ExecuteNonQuery: INSERT / UPDATE / DELETE + safe DBNull.Value handling
    Public Shared Function InsertProduct(name As String, price As Decimal, notes As String) As Integer
        Dim sql As String = "INSERT INTO Products (Name, Price, Notes) VALUES (@Name, @Price, @Notes)"

        Using conn As New SqlConnection(ConnectionString),
              cmd As New SqlCommand(sql, conn)

            cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = name
            cmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = price
            ' Under Option Strict On, cast DBNull.Value with CObj(...) so both If() branches share Object
            cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, 200).Value = If(notes Is Nothing, CObj(DBNull.Value), notes)

            conn.Open()
            Return cmd.ExecuteNonQuery()
        End Using
    End Function

    ' 3. ExecuteScalar: return a single value (COUNT, MAX, SCOPE_IDENTITY, etc.)
    Public Shared Function GetProductCount() As Integer
        Using conn As New SqlConnection(ConnectionString),
              cmd As New SqlCommand("SELECT COUNT(*) FROM Products", conn)
            conn.Open()
            Return Convert.ToInt32(cmd.ExecuteScalar())
        End Using
    End Function

    ' 4. SqlDataAdapter + DataTable via Stored Procedure
    Public Shared Function GetProductsTable() As DataTable
        Dim dt As New DataTable()

        Using conn As New SqlConnection(ConnectionString),
              cmd As New SqlCommand("usp_GetProducts", conn),
              adapter As New SqlDataAdapter(cmd)

            cmd.CommandType = CommandType.StoredProcedure
            adapter.Fill(dt) ' Adapter opens and closes conn automatically
        End Using

        Return dt
    End Function

    ' 5. Stored Procedure with an OUTPUT parameter
    Public Shared Function CreateProductViaStoredProc(name As String, price As Decimal) As Integer
        Using conn As New SqlConnection(ConnectionString),
              cmd As New SqlCommand("usp_CreateProduct", conn)

            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = name
            cmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = price

            Dim outParam As New SqlParameter("@NewId", SqlDbType.Int) With {
                .Direction = ParameterDirection.Output
            }
            cmd.Parameters.Add(outParam)

            conn.Open()
            cmd.ExecuteNonQuery()
            Return Convert.ToInt32(outParam.Value)
        End Using
    End Function

    Public Shared Sub Run()
        Console.WriteLine("--- Lesson 4: ADO.NET (SQL Server) ---")

        Try
            Dim countBefore As Integer = GetProductCount()
            Console.WriteLine($"Initial product count: {countBefore}")

            Dim inserted As Integer = InsertProduct("Webcam", 2499D, Nothing)
            Console.WriteLine($"Inserted rows (ExecuteNonQuery): {inserted}")

            Dim newId As Integer = CreateProductViaStoredProc("Headset", 1899D)
            Console.WriteLine($"Created via Stored Proc with OUTPUT @NewId = {newId}")

            Dim products As List(Of Product) = GetProducts(1000D)
            Console.WriteLine("Products >= Rs. 1000 (SqlDataReader):")
            For Each p As Product In products
                Console.WriteLine($"  {p}")
            Next

            Dim dt As DataTable = GetProductsTable()
            Console.WriteLine($"Products in DataTable ({dt.Rows.Count} rows):")
            For Each row As DataRow In dt.Rows
                Dim id As Integer = Convert.ToInt32(row("Id"))
                Dim name As String = If(row.IsNull("Name"), String.Empty, row("Name").ToString())
                Dim notes As String = If(row.IsNull("Notes"), "(none)", row("Notes").ToString())
                Console.WriteLine($"  Row {id}: {name} | Notes: {notes}")
            Next
        Catch ex As SqlException
            Console.WriteLine($"[ADO.NET skipped] SQL Server message: {ex.Message}")
            Console.WriteLine("Run Practice4_Setup.sql in SSMS to create VBPracticeDb, then run again.")
        End Try
    End Sub
End Class
