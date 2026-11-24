namespace Assignment2;

public abstract class Loan
{
    public string LoanId { get; }
    public string ApplicantName { get; }
    public decimal PrincipalAmount { get; }
    public int TenureMonths { get; }
    public int CreditScore { get; }
    public decimal AnnualIncome { get; }
    public bool IsApproved { get; protected set; }

    protected Loan(string loanId, string applicantName, decimal principalAmount, int tenureMonths, int creditScore, decimal annualIncome)
    {
        LoanId = loanId;
        ApplicantName = applicantName;
        PrincipalAmount = principalAmount;
        TenureMonths = tenureMonths;
        CreditScore = creditScore;
        AnnualIncome = annualIncome;
        IsApproved = false;
    }

    public void VerifyDocuments()
    {
        Console.WriteLine($"[Shared Workflow] Verifying identity, KYC, and financial statements for {ApplicantName} (Loan: {LoanId}).");
    }

    public void SanctionAmount()
    {
        if (IsApproved)
        {
            decimal monthlyRate = (decimal)(CalculateInterestRate() / 100 / 12);
            decimal emi = (PrincipalAmount * monthlyRate * (decimal)Math.Pow((double)(1 + monthlyRate), TenureMonths))
                          / ((decimal)Math.Pow((double)(1 + monthlyRate), TenureMonths) - 1);

            Console.WriteLine($"[Shared Workflow] Amount ${PrincipalAmount:F2} sanctioned for {ApplicantName}. Rate: {CalculateInterestRate():F2}%, Monthly EMI: ${emi:F2} for {TenureMonths} months.");
        }
        else
        {
            Console.WriteLine($"[Shared Workflow] Application {LoanId} could not be sanctioned due to eligibility failure.");
        }
    }

    public abstract bool CheckEligibility();
    public abstract double CalculateInterestRate();

    public void ProcessApplication()
    {
        Console.WriteLine($"\n--- Processing {GetType().Name} for {ApplicantName} (ID: {LoanId}) ---");
        VerifyDocuments();
        IsApproved = CheckEligibility();
        if (IsApproved)
        {
            Console.WriteLine($"Eligibility Status: APPROVED at {CalculateInterestRate():F2}% interest.");
        }
        else
        {
            Console.WriteLine("Eligibility Status: REJECTED based on risk profile.");
        }
        SanctionAmount();
    }
}

public class HomeLoan : Loan
{
    public decimal PropertyValuation { get; set; }

    public HomeLoan(string loanId, string applicantName, decimal principalAmount, int tenureMonths, int creditScore, decimal annualIncome, decimal propertyValuation)
        : base(loanId, applicantName, principalAmount, tenureMonths, creditScore, annualIncome)
    {
        PropertyValuation = propertyValuation;
    }

    public override bool CheckEligibility()
    {
        bool incomeRatio = (PrincipalAmount <= AnnualIncome * 5);
        bool ltvCheck = (PrincipalAmount <= PropertyValuation * 0.80m);
        bool creditCheck = CreditScore >= 700;
        return incomeRatio && ltvCheck && creditCheck;
    }

    public override double CalculateInterestRate()
    {
        return CreditScore >= 750 ? 8.25 : 8.75;
    }
}

public class CarLoan : Loan
{
    public bool IsElectricVehicle { get; set; }

    public CarLoan(string loanId, string applicantName, decimal principalAmount, int tenureMonths, int creditScore, decimal annualIncome, bool isElectricVehicle)
        : base(loanId, applicantName, principalAmount, tenureMonths, creditScore, annualIncome)
    {
        IsElectricVehicle = isElectricVehicle;
    }

    public override bool CheckEligibility()
    {
        return CreditScore >= 650 && (PrincipalAmount <= AnnualIncome * 1.5m);
    }

    public override double CalculateInterestRate()
    {
        double baseRate = 9.5;
        if (IsElectricVehicle)
        {
            baseRate -= 0.75;
        }
        if (CreditScore >= 720)
        {
            baseRate -= 0.50;
        }
        return baseRate;
    }
}

public class EducationLoan : Loan
{
    public bool HasUniversityAdmissionOffer { get; set; }
    public string CourseCategory { get; set; }

    public EducationLoan(string loanId, string applicantName, decimal principalAmount, int tenureMonths, int creditScore, decimal annualIncome, bool hasAdmission, string courseCategory)
        : base(loanId, applicantName, principalAmount, tenureMonths, creditScore, annualIncome)
    {
        HasUniversityAdmissionOffer = hasAdmission;
        CourseCategory = courseCategory;
    }

    public override bool CheckEligibility()
    {
        return HasUniversityAdmissionOffer && PrincipalAmount <= 150000.00m;
    }

    public override double CalculateInterestRate()
    {
        return CourseCategory.Equals("STEM", StringComparison.OrdinalIgnoreCase) ? 6.85 : 7.50;
    }
}

public static class Question8
{
    public static void Run()
    {
        Console.WriteLine("=== Question 8: Abstract Classes - Banking Loan Workflow ===");

        List<Loan> loanQueue =
        [
            new HomeLoan("HL-1092", "Robert Vance", 350000m, 240, 760, 110000m, 480000m),
            new CarLoan("CL-4401", "Emma Watson", 45000m, 60, 730, 60000m, true),
            new EducationLoan("EL-8812", "David Miller", 60000m, 120, 680, 25000m, true, "STEM")
        ];

        foreach (var loan in loanQueue)
        {
            loan.ProcessApplication();
        }

        Console.WriteLine();
    }
}
