using LibraryManagementSystem.Interfaces;

namespace LibraryManagementSystem.Services
{
    // Demonstrates Interface Segregation Principle
    // Only implements IEmailService, not forced to implement SMS functionality
    public class EmailNotificationService : IEmailService, INotifiable
    {
        public void SendEmail(string to, string subject, string body)
        {
            // Simulate sending email
            Logger.Instance.Log($"Email sent to {to}");
            Console.WriteLine($"\n📧 EMAIL NOTIFICATION");
            Console.WriteLine($"To: {to}");
            Console.WriteLine($"Subject: {subject}");
            Console.WriteLine($"Body: {body}\n");
        }

        public void SendNotification(string message, string recipient)
        {
            SendEmail(recipient, "Library Notification", message);
        }
    }

    // Demonstrates Interface Segregation Principle
    // Only implements ISMSService, not forced to implement email functionality
    public class SMSNotificationService : ISMSService, INotifiable
    {
        public void SendSMS(string phoneNumber, string message)
        {
            // Simulate sending SMS
            Logger.Instance.Log($"SMS sent to {phoneNumber}");
            Console.WriteLine($"\n📱 SMS NOTIFICATION");
            Console.WriteLine($"To: {phoneNumber}");
            Console.WriteLine($"Message: {message}\n");
        }

        public void SendNotification(string message, string recipient)
        {
            SendSMS(recipient, message);
        }
    }

    // Demonstrates Interface Segregation Principle
    // Can choose to implement multiple interfaces when needed
    public class MultiChannelNotificationService : IEmailService, ISMSService, INotifiable
    {
        private readonly EmailNotificationService _emailService;
        private readonly SMSNotificationService _smsService;

        public MultiChannelNotificationService()
        {
            _emailService = new EmailNotificationService();
            _smsService = new SMSNotificationService();
        }

        public void SendEmail(string to, string subject, string body)
        {
            _emailService.SendEmail(to, subject, body);
        }

        public void SendSMS(string phoneNumber, string message)
        {
            _smsService.SendSMS(phoneNumber, message);
        }

        public void SendNotification(string message, string recipient)
        {
            // Send through both channels
            _emailService.SendNotification(message, recipient);
            _smsService.SendNotification(message, recipient);
        }
    }
}
