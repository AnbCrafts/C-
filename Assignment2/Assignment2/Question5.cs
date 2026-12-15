namespace Assignment2;

public class Notification
{
    public string Recipient { get; set; }

    public Notification(string recipient)
    {
        Recipient = recipient;
    }

    public virtual void SendNotification(string message)
    {
        Console.WriteLine($"[Default Notification] To: {Recipient} | Content: {message}");
    }
}

public class EmailNotification : Notification
{
    public string Subject { get; set; }

    public EmailNotification(string recipient, string subject) : base(recipient)
    {
        Subject = subject;
    }

    public override void SendNotification(string message)
    {
        Console.WriteLine($"[Email Dispatch] To: {Recipient} | Subject: '{Subject}' | Body: {message}");
    }
}

public class SmsNotification : Notification
{
    public SmsNotification(string recipient) : base(recipient)
    {
    }

    public override void SendNotification(string message)
    {
        Console.WriteLine($"[SMS Gateway] To: {Recipient} | Text: {message} (Length: {message.Length} chars)");
    }
}

public class WhatsAppNotification : Notification
{
    public WhatsAppNotification(string recipient) : base(recipient)
    {
    }

    public override void SendNotification(string message)
    {
        Console.WriteLine($"[WhatsApp Business API] To: {Recipient} | Chat Payload: \"{message}\" (Delivered via E2EE)");
    }
}

public class PushNotification : Notification
{
    public string DeviceToken { get; set; }

    public PushNotification(string recipient, string deviceToken) : base(recipient)
    {
        DeviceToken = deviceToken;
    }

    public override void SendNotification(string message)
    {
        Console.WriteLine($"[FCM/APNS Push] To User: {Recipient} | Device: {DeviceToken} | Notification Alert: {message}");
    }
}

public static class Question5
{
    public static void DispatchNotifications(List<Notification> notifications, string message)
    {
        foreach (var notification in notifications)
        {
            notification.SendNotification(message);
        }
    }

    public static void Run()
    {
        Console.WriteLine("=== Question 5: Polymorphism - Dynamic Notification Pipeline ===");

        var pipeline = new List<Notification>
        {
            new EmailNotification("dev-oncall@enterprise.com", "P1 Incident Alert"),
            new SmsNotification("+1-555-0199"),
            new WhatsAppNotification("+1-555-0144"),
            new PushNotification("AdminUser_42", "token_a98bc7d12f3")
        };

        DispatchNotifications(pipeline, "Server cluster CPU utilization exceeded 95%. Immediate attention required.");
        Console.WriteLine();
    }
}
