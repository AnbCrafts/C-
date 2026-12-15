namespace Assignment2;

public class PatientRecord
{
    public int PatientId { get; private set; }
    public string PatientName { get; private set; }
    public double BodyTemperature { get; private set; }
    public int HeartRate { get; private set; }
    public decimal OutstandingBalance { get; private set; }
    public bool IsDischarged { get; private set; }
    private readonly List<string> _medicalHistory = [];

    public PatientRecord(int patientId, string patientName)
    {
        PatientId = patientId;
        PatientName = patientName;
        BodyTemperature = 36.6;
        HeartRate = 72;
        OutstandingBalance = 0m;
        IsDischarged = false;
    }

    public void UpdateVitals(double temperature, int heartRate)
    {
        if (IsDischarged)
        {
            Console.WriteLine("Error: Cannot update vitals for a discharged patient.");
            return;
        }

        if (temperature < 34.0 || temperature > 43.0)
        {
            throw new ArgumentOutOfRangeException(nameof(temperature), "Body temperature out of viable physiological range.");
        }

        if (heartRate < 30 || heartRate > 220)
        {
            throw new ArgumentOutOfRangeException(nameof(heartRate), "Heart rate out of viable physiological range.");
        }

        BodyTemperature = temperature;
        HeartRate = heartRate;
        Console.WriteLine($"Vitals updated for {PatientName}: Temp = {BodyTemperature}°C, Heart Rate = {HeartRate} bpm.");
    }

    public void AddMedicalHistory(string entry)
    {
        if (string.IsNullOrWhiteSpace(entry))
        {
            return;
        }

        _medicalHistory.Add($"{DateTime.Now:yyyy-MM-dd}: {entry}");
    }

    public IReadOnlyList<string> GetMedicalHistory() => _medicalHistory.AsReadOnly();

    public void AddTreatmentCharge(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Treatment charge must be greater than zero.");
        }

        OutstandingBalance += amount;
        Console.WriteLine($"Charge added: ${amount:F2}. Total balance: ${OutstandingBalance:F2}");
    }

    public void SettlePayment(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Settlement amount must be greater than zero.");
        }

        if (amount > OutstandingBalance)
        {
            throw new InvalidOperationException("Payment exceeds outstanding balance.");
        }

        OutstandingBalance -= amount;
        Console.WriteLine($"Payment received: ${amount:F2}. Remaining balance: ${OutstandingBalance:F2}");
    }

    public bool AttemptDischarge()
    {
        if (OutstandingBalance > 0)
        {
            Console.WriteLine($"Discharge Denied: Patient {PatientName} has an unpaid balance of ${OutstandingBalance:F2}.");
            return false;
        }

        IsDischarged = true;
        Console.WriteLine($"Discharge Approved: Patient {PatientName} has cleared all dues and is discharged.");
        return true;
    }
}

public static class Question2
{
    public static void Run()
    {
        Console.WriteLine("=== Question 2: Encapsulation & Data Hiding - Patient Records ===");

        var patient = new PatientRecord(101, "Jane Doe");
        patient.AddMedicalHistory("Admitted for observation.");
        patient.UpdateVitals(37.2, 78);

        patient.AddTreatmentCharge(1200.00m);
        patient.AttemptDischarge();

        patient.SettlePayment(1200.00m);
        patient.AttemptDischarge();

        try
        {
            patient.UpdateVitals(45.0, 80);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Data Protection Caught: {ex.Message}");
        }

        Console.WriteLine();
    }
}
