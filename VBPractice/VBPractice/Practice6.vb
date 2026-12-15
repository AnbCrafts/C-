Option Strict On
Imports System
Imports System.Collections.Generic

Public Interface IBonusEligible
    Function GetBonus() As Decimal
End Interface

Public MustInherit Class Employee
    Private _basePay As Decimal

    Public ReadOnly Property Name As String

    Public Property BasePay As Decimal
        Get
            Return _basePay
        End Get
        Set(value As Decimal)
            If value < 0D Then
                Throw New ArgumentException("BasePay cannot be negative.")
            End If
            _basePay = value
        End Set
    End Property

    Protected Sub New(name As String, basePay As Decimal)
        Me.Name = name
        Me.BasePay = basePay
    End Sub

    ' Abstract method (must be implemented by derived classes)
    Public MustOverride Function CalculatePay() As Decimal

    ' Virtual method (can optionally be overridden)
    Public Overridable Function GetRoleType() As String
        Return "Employee"
    End Function
End Class

Public NotInheritable Class FullTimeEmployee
    Inherits Employee
    Implements IBonusEligible

    Private ReadOnly _bonus As Decimal

    Public Sub New(name As String, monthlySalary As Decimal, bonus As Decimal)
        MyBase.New(name, monthlySalary)
        _bonus = bonus
    End Sub

    Public Function GetBonus() As Decimal Implements IBonusEligible.GetBonus
        Return _bonus
    End Function

    Public Overrides Function CalculatePay() As Decimal
        Return BasePay + GetBonus()
    End Function

    Public Overrides Function GetRoleType() As String
        Return "Full-Time"
    End Function
End Class

Public Class ContractEmployee
    Inherits Employee

    Public Property HoursWorked As Integer

    Public Sub New(name As String, hourlyRate As Decimal, hoursWorked As Integer)
        MyBase.New(name, hourlyRate)
        Me.HoursWorked = hoursWorked
    End Sub

    Public Overrides Function CalculatePay() As Decimal
        Return BasePay * HoursWorked
    End Function

    Public Overrides Function GetRoleType() As String
        Return "Contractor"
    End Function
End Class

Public Class Practice6
    Public Shared Sub Run()
        Console.WriteLine("--- Lesson 6: OOP (Inheritance, Interfaces & Type Casting) ---")

        Dim staff As New List(Of Employee) From {
            New FullTimeEmployee("Asha", 60000D, 8000D),
            New ContractEmployee("Ravi", 900D, 40)
        }

        For Each emp As Employee In staff
            Console.WriteLine($"{emp.Name} [{emp.GetRoleType()}] -> Pay: Rs. {emp.CalculatePay():F2}")

            ' Safe cast (C#: emp as IBonusEligible)
            Dim eligible As IBonusEligible = TryCast(emp, IBonusEligible)
            If eligible IsNot Nothing Then
                Console.WriteLine($"  Bonus eligible: Rs. {eligible.GetBonus():F2}")
            End If

            ' Type check + DirectCast (C#: if (emp is ContractEmployee) (ContractEmployee)emp)
            If TypeOf emp Is ContractEmployee Then
                Dim contractor As ContractEmployee = DirectCast(emp, ContractEmployee)
                Console.WriteLine($"  Logged hours: {contractor.HoursWorked} hrs")
            End If
        Next
    End Sub
End Class
