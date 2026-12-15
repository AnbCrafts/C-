Option Strict On
Imports System
Imports System.Collections.Generic
Imports System.IO

Public Class Practice3
    ' Sub (void method) with an Optional parameter
    Public Shared Sub LogMessage(message As String, Optional level As String = "INFO")
        Console.WriteLine($"[{level}] {message}")
    End Sub

    ' Function returning a value (Decimal)
    Public Shared Function CalculateTotalValue(items As List(Of Product)) As Decimal
        Dim sum As Decimal = 0D
        For Each item As Product In items
            sum += item.Price
        Next
        Return sum
    End Function

    ' Function returning an object + ByRef output status (like C# out)
    Public Shared Function FindProduct(items As List(Of Product), targetId As Integer, ByRef status As String) As Product
        For Each p As Product In items
            If p.Id = targetId Then
                status = "Found"
                Return p
            End If
        Next

        status = "Not found"
        Return Nothing
    End Function

    ' Function returning Boolean + ByRef parsed Product (TryParse pattern)
    Public Shared Function TryParseProductLine(line As String, ByRef product As Product) As Boolean
        product = Nothing
        If String.IsNullOrWhiteSpace(line) Then
            Return False
        End If

        Dim parts As String() = line.Split(","c) ' Char literal in VB uses trailing c
        Dim id As Integer
        Dim price As Decimal

        If parts.Length = 3 AndAlso Integer.TryParse(parts(0), id) AndAlso Decimal.TryParse(parts(2), price) Then
            product = New Product(id, parts(1).Trim(), price)
            Return True
        End If

        Return False
    End Function

    Public Shared Sub Run()
        LogMessage("Starting Lesson 3: Sub, Function, ByRef, List(Of T), Using & Try...Catch")

        ' 1. Build a List(Of Product) using both Sub New(...) and With { ... }
        Dim catalog As New List(Of Product)()
        catalog.Add(New Product(101, "Laptop", 55000D))
        catalog.Add(New Product() With {.Id = 102, .Name = "Mouse", .Price = 799D})
        catalog.Add(New Product() With {.Id = 103, .Name = "Keyboard", .Price = 1499D})

        ' 2. Call Function returning Decimal
        Dim total As Decimal = CalculateTotalValue(catalog)
        Console.WriteLine($"Catalog Total: Rs. {total:F2}")

        ' 3. Call Function with ByRef + IsNot Nothing check
        Dim status As String = String.Empty
        Dim found As Product = FindProduct(catalog, 102, status)
        If found IsNot Nothing Then
            Console.WriteLine($"Search (102) -> {status}: {found}")
        Else
            Console.WriteLine($"Search (102) -> {status}")
        End If

        Dim missing As Product = FindProduct(catalog, 999, status)
        If missing Is Nothing Then
            Console.WriteLine($"Search (999) -> {status}")
        End If

        ' 4. Using + Try...Catch...Finally + TryParse Function
        Dim csvData As String = "104,Monitor,12500" & Environment.NewLine &
                                "bad_id,BrokenItem,100" & Environment.NewLine &
                                "105,USB Hub,650"

        Try
            Using reader As New StringReader(csvData)
                Dim line As String = reader.ReadLine()
                While line IsNot Nothing
                    Dim parsed As Product = Nothing
                    If TryParseProductLine(line, parsed) Then
                        catalog.Add(parsed)
                        LogMessage($"Loaded {parsed}", "OK")
                    Else
                        LogMessage($"Skipped invalid row: '{line}'", "WARN")
                    End If
                    line = reader.ReadLine()
                End While
            End Using

            ' Trigger an intentional FormatException to demo Catch
            Dim forceError As Integer = Integer.Parse("not_a_number")
        Catch ex As FormatException
            LogMessage($"Caught FormatException: {ex.Message}", "ERROR")
        Catch ex As Exception
            LogMessage($"Caught Exception: {ex.Message}", "ERROR")
        Finally
            LogMessage($"Finally block ran. Final catalog count = {catalog.Count}")
        End Try
    End Sub
End Class
