Option Strict On
Imports System
Imports System.Threading.Tasks

Public Class OrderNotifier
    ' Event declaration
    Public Event OrderProcessed As EventHandler(Of String)

    Public Sub CompleteOrder(orderCode As String)
        ' RaiseEvent safely checks for subscribers automatically
        RaiseEvent OrderProcessed(Me, $"Order {orderCode} completed!")
    End Sub
End Class

Public Class Practice8
    Public Shared Async Function FetchQuoteAsync(itemName As String, delayMs As Integer) As Task(Of Decimal)
        Await Task.Delay(delayMs)
        If String.IsNullOrWhiteSpace(itemName) Then
            Throw New ArgumentException("Item name is required.")
        End If

        Return itemName.Length * 250D
    End Function

    Public Shared Async Function RunAsync() As Task
        Console.WriteLine("--- Lesson 8: Async / Await, Delegates & Events ---")

        ' 1. Event subscription with AddHandler + AddressOf
        Dim notifier As New OrderNotifier()
        Dim handler As EventHandler(Of String) = AddressOf OnOrderProcessed
        AddHandler notifier.OrderProcessed, handler
        notifier.CompleteOrder("ORD-2026")
        RemoveHandler notifier.OrderProcessed, handler

        Try
            ' 2. Sequential Await
            Dim quote As Decimal = Await FetchQuoteAsync("Monitor", 100)
            Console.WriteLine($"Sequential Async quote: Rs. {quote:F2}")

            ' 3. Parallel Tasks with Task.WhenAll
            Dim t1 As Task(Of Decimal) = FetchQuoteAsync("Laptop", 120)
            Dim t2 As Task(Of Decimal) = FetchQuoteAsync("Keyboard", 80)
            Dim quotes As Decimal() = Await Task.WhenAll(t1, t2)
            Console.WriteLine($"Parallel Task.WhenAll quotes: {String.Join(", ", quotes)}")

            ' 4. Async lambda with Task.Run
            Dim bgResult As Integer = Await Task.Run(Async Function() As Task(Of Integer)
                                                         Await Task.Delay(50)
                                                         Return 42
                                                     End Function)
            Console.WriteLine($"Background Async Function lambda returned: {bgResult}")
        Catch ex As Exception
            Console.WriteLine($"Caught async error: {ex.Message}")
        End Try
    End Function

    Private Shared Sub OnOrderProcessed(sender As Object, message As String)
        Console.WriteLine($"[Event] {message}")
    End Sub

    ' Synchronous wrapper so Sub Main can run the async demo cleanly
    Public Shared Sub Run()
        RunAsync().GetAwaiter().GetResult()
    End Sub
End Class
