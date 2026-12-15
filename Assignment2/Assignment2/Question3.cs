namespace Assignment2;

public class Employee
{
    public int EmployeeId { get; set; }
    public string Name { get; set; }
    public decimal BaseSalary { get; set; }

    public Employee(int employeeId, string name, decimal baseSalary)
    {
        EmployeeId = employeeId;
        Name = name;
        BaseSalary = baseSalary;
    }

    public virtual decimal CalculateNetSalary()
    {
        return BaseSalary;
    }

    public virtual void DisplayPayroll()
    {
        Console.WriteLine($"[Employee #{EmployeeId}] {Name} | Base: ${BaseSalary:F2} | Net: ${CalculateNetSalary():F2}");
    }
}

public class FullTimeEmployee : Employee
{
    public decimal AnnualBonus { get; set; }
    public decimal Deductions { get; set; }

    public FullTimeEmployee(int employeeId, string name, decimal baseSalary, decimal annualBonus, decimal deductions)
        : base(employeeId, name, baseSalary)
    {
        AnnualBonus = annualBonus;
        Deductions = deductions;
    }

    public override decimal CalculateNetSalary()
    {
        return BaseSalary + AnnualBonus - Deductions;
    }

    public override void DisplayPayroll()
    {
        Console.WriteLine($"[Full-Time #{EmployeeId}] {Name} | Base: ${BaseSalary:F2} | Bonus: ${AnnualBonus:F2} | Deductions: ${Deductions:F2} | Net: ${CalculateNetSalary():F2}");
    }
}

public class ContractEmployee : Employee
{
    public int OvertimeHours { get; set; }
    public decimal HourlyOvertimeRate { get; set; }

    public ContractEmployee(int employeeId, string name, decimal baseSalary, int overtimeHours, decimal hourlyOvertimeRate)
        : base(employeeId, name, baseSalary)
    {
        OvertimeHours = overtimeHours;
        HourlyOvertimeRate = hourlyOvertimeRate;
    }

    public override decimal CalculateNetSalary()
    {
        return BaseSalary + (OvertimeHours * HourlyOvertimeRate);
    }

    public override void DisplayPayroll()
    {
        Console.WriteLine($"[Contract #{EmployeeId}] {Name} | Base: ${BaseSalary:F2} | OT: {OvertimeHours}h @ ${HourlyOvertimeRate:F2}/h | Net: ${CalculateNetSalary():F2}");
    }
}

public class Freelancer : Employee
{
    public int CompletedProjects { get; set; }
    public decimal RatePerProject { get; set; }

    public Freelancer(int employeeId, string name, decimal ratePerProject, int completedProjects)
        : base(employeeId, name, 0m)
    {
        RatePerProject = ratePerProject;
        CompletedProjects = completedProjects;
    }

    public override decimal CalculateNetSalary()
    {
        return CompletedProjects * RatePerProject;
    }

    public override void DisplayPayroll()
    {
        Console.WriteLine($"[Freelancer #{EmployeeId}] {Name} | Projects: {CompletedProjects} @ ${RatePerProject:F2}/proj | Net: ${CalculateNetSalary():F2}");
    }
}

public static class Question3
{
    public static void Run()
    {
        Console.WriteLine("=== Question 3: Inheritance - Employee Payroll System ===");

        var employees = new List<Employee>
        {
            new FullTimeEmployee(201, "Alice Smith", 5000.00m, 1200.00m, 400.00m),
            new ContractEmployee(202, "Bob Jones", 3500.00m, 25, 45.00m),
            new Freelancer(203, "Charlie Brown", 850.00m, 4)
        };

        foreach (var emp in employees)
        {
            emp.DisplayPayroll();
        }

        Console.WriteLine();
    }
}
