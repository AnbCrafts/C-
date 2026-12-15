Option Strict On
Imports System

Public Class Practice2
    Public Shared Sub ConditionalExecutions()
        Dim age As Integer = 60

        If age = 60 Then
            Console.WriteLine("Senior")
        ElseIf age >= 18 Then
            Console.WriteLine("Adult")
        Else
            Console.WriteLine("Minor")
        End If

        Dim status As String = If(age >= 18, "Allowed for adults", "Minor, hence blocked")
        Console.WriteLine($"Status: {status}")

        Dim score As Integer = 98
        Dim grade As String

        Select Case score
            Case 90 To 100
                grade = "A"
            Case 70 To 89
                grade = "B"
            Case 50 To 69
                grade = "C"
            Case 45 To 49
                grade = "D"
            Case 0 To 44
                grade = "F"
            Case Else
                grade = "Invalid"
        End Select

        Console.WriteLine($"Score: {score} -> Grade: {grade}")
    End Sub

    Public Shared Sub LoopExecutions()
        Console.WriteLine("--- For Loop (FizzBuzz 1 to 15, skip multiples of 4) ---")
        For i As Integer = 1 To 15
            If i Mod 4 = 0 Then
                Continue For
            End If

            If i Mod 3 = 0 AndAlso i Mod 5 = 0 Then
                Console.WriteLine($"{i}: FizzBuzz")
            ElseIf i Mod 3 = 0 Then
                Console.WriteLine($"{i}: Fizz")
            ElseIf i Mod 5 = 0 Then
                Console.WriteLine($"{i}: Buzz")
            Else
                Console.WriteLine(i)
            End If
        Next

        Console.WriteLine("--- For Loop with Step -1 ---")
        For n As Integer = 5 To 1 Step -1
            Console.Write($"{n} ")
        Next
        Console.WriteLine()

        Console.WriteLine("--- For Each Loop ---")
        Dim languages As String() = {"VB.NET", "C#", "SQL"}
        For Each lang As String In languages
            Console.WriteLine($"Learning: {lang}")
        Next

        Console.WriteLine("--- While & Exit While ---")
        Dim count As Integer = 1
        While count <= 10
            If count = 4 Then
                Exit While
            End If
            Console.WriteLine($"While count = {count}")
            count += 1
        End While

        Console.WriteLine("--- Do ... Loop While ---")
        Dim attempt As Integer = 1
        Do
            Console.WriteLine($"Attempt #{attempt}")
            attempt += 1
        Loop While attempt <= 3
    End Sub
End Class
