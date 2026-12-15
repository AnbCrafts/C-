Imports System.Numerics
Imports System

Public Class Practice1
    Public Shared Sub Run()

        Const taxRate As Decimal = 0.18
        Dim quantity As Integer = 3
        Dim unitPrice As Decimal = 250.6
        Dim isMember As Boolean = True

        Dim total As Decimal = (quantity * unitPrice) * (1 + taxRate)
        Dim freeShipping As Boolean = isMember AndAlso total <> 0D
        Console.WriteLine($"Total: {total:F2}")
        Console.WriteLine($"Free Shipping: {freeShipping}")
    End Sub

End Class
