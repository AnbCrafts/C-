Option Strict On
Imports System

Public Class Product
    Public Property Id As Integer
    Public Property Name As String = String.Empty
    Public Property Price As Decimal
    Public Property Notes As String

    ' Parameterless constructor (needed for With { ... } initializers)
    Public Sub New()
    End Sub

    ' Parameterized constructor: always named New in VB.NET; Me = C# "this"
    Public Sub New(id As Integer, name As String, price As Decimal, Optional notes As String = Nothing)
        Me.Id = id
        Me.Name = name
        Me.Price = price
        Me.Notes = notes
    End Sub

    ' Function overriding Object.ToString()
    Public Overrides Function ToString() As String
        Return $"#{Id} {Name} (Rs. {Price:F2})"
    End Function
End Class
