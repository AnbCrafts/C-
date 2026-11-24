namespace Assignment2;

public class PaymentProcessor
{
    private string _cardNumber = string.Empty;
    private decimal _accountBalance;
    private string _apiToken = string.Empty;

    public string CardNumber
    {
        get
        {
            if (string.IsNullOrWhiteSpace(_cardNumber) || _cardNumber.Length < 4)
            {
                return "Invalid Card";
            }
            return new string('*', _cardNumber.Length - 4) + _cardNumber[^4..];
        }
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length != 16 || !value.All(char.IsDigit))
            {
                throw new ArgumentException("Card number must be exactly 16 digits.");
            }
            _cardNumber = value;
        }
    }

    public decimal AccountBalance
    {
        get => _accountBalance;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Account balance cannot be negative.");
            }
            _accountBalance = value;
        }
    }

    public string ApiToken
    {
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("API token cannot be null or empty.");
            }
            _apiToken = value;
        }
    }

    public bool ProcessPayment(decimal amount)
    {
        if (string.IsNullOrEmpty(_apiToken))
        {
            Console.WriteLine("Transaction Rejected: Bank API token is not configured.");
            return false;
        }

        if (amount <= 0)
        {
            Console.WriteLine("Transaction Rejected: Payment amount must be greater than zero.");
            return false;
        }

        if (_accountBalance < amount)
        {
            Console.WriteLine($"Transaction Rejected: Insufficient balance. Available: ${_accountBalance:F2}, Required: ${amount:F2}");
            return false;
        }

        _accountBalance -= amount;
        Console.WriteLine($"Transaction Successful: ${amount:F2} charged to card {CardNumber}. Remaining Balance: ${_accountBalance:F2}");
        return true;
    }
}

public static class Question1
{
    public static void Run()
    {
        Console.WriteLine("=== Question 1: Encapsulation - Payment Gateway Engine ===");

        var processor = new PaymentProcessor();
        processor.CardNumber = "4111222233334567";
        processor.ApiToken = "sk_live_99a8b7c6d5e4f3";
        processor.AccountBalance = 1500.00m;

        Console.WriteLine($"Masked Card: {processor.CardNumber}");
        Console.WriteLine($"Current Balance: ${processor.AccountBalance:F2}");

        try
        {
            processor.AccountBalance = -250.00m;
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Validation Caught: {ex.Message}");
        }

        processor.ProcessPayment(350.00m);
        processor.ProcessPayment(2000.00m);
        Console.WriteLine();
    }
}
