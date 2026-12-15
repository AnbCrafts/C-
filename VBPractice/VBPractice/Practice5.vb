Option Strict On
Imports System
Imports System.Collections.Generic
Imports System.Linq

Public Class Practice5
    Public Shared Sub Run()
        Console.WriteLine("--- Lesson 5: LINQ, Lambdas & Null Operators ---")

        Dim products As New List(Of Product) From {
            New Product(1, "Laptop", 55000D, "16GB RAM"),
            New Product(2, "Mouse", 799D, Nothing),
            New Product(3, "Monitor", 12500D, "27 inch"),
            New Product(4, "USB Hub", 650D, Nothing),
            New Product(5, "Mechanical Keyboard", 3499D, "Brown switches")
        }

        ' 1. Method syntax with Function(...) lambda and Sub(...) action lambda
        Console.WriteLine("Expensive products (>= Rs. 1000, sorted desc):")
        Dim expensive = products.
            Where(Function(p) p.Price >= 1000D).
            OrderByDescending(Function(p) p.Price).
            ToList()

        expensive.ForEach(Sub(p) Console.WriteLine($"  {p}"))

        ' 2. Aggregations
        Dim totalValue As Decimal = products.Sum(Function(p) p.Price)
        Dim avgValue As Decimal = products.Average(Function(p) p.Price)
        Dim hasPremium As Boolean = products.Any(Function(p) p.Price > 50000D)
        Console.WriteLine($"Total: Rs. {totalValue:F2} | Avg: Rs. {avgValue:F2} | Has >50k: {hasPremium}")

        ' 3. Null-conditional (?.) and Null-coalescing 2-arg If(value, fallback)
        Dim mouse As Product = products.FirstOrDefault(Function(p) p.Id = 2)
        Dim missing As Product = products.FirstOrDefault(Function(p) p.Id = 999)

        Dim mouseNotes As String = If(mouse?.Notes, "(no notes)")
        Dim missingName As String = If(missing?.Name, "(not found)")
        Console.WriteLine($"Mouse notes: {mouseNotes} | Missing lookup: {missingName}")

        ' 4. Query syntax (SQL-like)
        Dim budgetNames As List(Of String) = (From p In products
                                              Where p.Price < 2000D
                                              Order By p.Price Ascending
                                              Select p.Name).ToList()

        Console.WriteLine($"Budget items (< 2000): {String.Join(", ", budgetNames)}")
    End Sub
End Class
