Option Strict On
Imports System
Imports System.Collections.Generic
Imports System.Linq

Public Interface IEntity
    Property Id As Integer
End Interface

' Covariant generic interface (Out T)
Public Interface IReadOnlyStore(Of Out T)
    Function GetAll() As IEnumerable(Of T)
End Interface

Public Class OrderItem
    Implements IEntity

    Public Property Id As Integer Implements IEntity.Id
    Public Property Title As String = String.Empty
    Public Property Qty As Integer

    Public Sub New()
    End Sub

    Public Sub New(id As Integer, title As String, qty As Integer)
        Me.Id = id
        Me.Title = title
        Me.Qty = qty
    End Sub

    Public Overrides Function ToString() As String
        Return $"OrderItem #{Id}: {Title} x{Qty}"
    End Function
End Class

' Generic Repository with multiple constraints: Class, IEntity, New()
Public Class Repository(Of T As {Class, IEntity, New})
    Implements IReadOnlyStore(Of T)

    Private ReadOnly _items As New List(Of T)()

    Public Sub Add(item As T)
        _items.Add(item)
    End Sub

    Public Function GetById(id As Integer) As T
        Return _items.FirstOrDefault(Function(x) x.Id = id)
    End Function

    Public Function GetAll() As IEnumerable(Of T) Implements IReadOnlyStore(Of T).GetAll
        Return _items
    End Function
End Class

Public Class Practice7
    ' Generic method (Function)
    Public Shared Function FirstOrFallback(Of T)(items As IEnumerable(Of T), fallback As T) As T
        If items Is Nothing Then Return fallback
        Dim firstItem As T = items.FirstOrDefault()
        If firstItem Is Nothing Then Return fallback
        Return firstItem
    End Function

    ' Generic Swap using ByRef
    Public Shared Sub Swap(Of T)(ByRef a As T, ByRef b As T)
        Dim temp As T = a
        a = b
        b = temp
    End Sub

    Public Shared Sub Run()
        Console.WriteLine("--- Lesson 7: Generics (Of T), Constraints, Variance & Dictionary ---")

        Dim repo As New Repository(Of OrderItem)()
        repo.Add(New OrderItem(1, "Wireless Mouse", 2))
        repo.Add(New OrderItem(2, "HDMI Cable", 5))

        ' Covariance: Repository(Of OrderItem) -> IReadOnlyStore(Of IEntity)
        Dim entityStore As IReadOnlyStore(Of IEntity) = repo
        Console.WriteLine($"Total entities in covariant store: {entityStore.GetAll().Count()}")

        Dim found As OrderItem = repo.GetById(2)
        Console.WriteLine($"Found via Repository(Of OrderItem): {found}")

        ' Generic method with type inference + explicit type arg
        Dim firstOrder As OrderItem = FirstOrFallback(repo.GetAll(), New OrderItem(0, "Empty", 0))
        Console.WriteLine($"FirstOrFallback: {firstOrder}")

        Dim left As String = "VB.NET"
        Dim right As String = "C#"
        Swap(left, right)
        Console.WriteLine($"After Swap: left={left}, right={right}")

        ' Dictionary(Of TKey, TValue)
        Dim stock As New Dictionary(Of String, Integer) From {
            {"Laptop", 12},
            {"Mouse", 45}
        }
        Dim qty As Integer = 0
        If stock.TryGetValue("Mouse", qty) Then
            Console.WriteLine($"Stock lookup for Mouse: {qty} units")
        End If
    End Sub
End Class
