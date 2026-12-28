using SendGrid;
using SendGrid.Helpers.Mail;

namespace WebApplication1.Services
{
    public class EmailService
    {
        private IConfiguration config;
        public EmailService(IConfiguration myconfig)
        {
            config = myconfig;
        }
        public void SendEmail(string Remail, string Subject, string Message)
        {
            var apiKey = Environment.GetEnvironmentVariable("SendGrid__ApiKey") ?? config["SendGrid:ApiKey"] ?? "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";
            var fromEmail = config["SendGrid:FromEmail"] ?? "noreply@cryptocoin.com";

            var client = new SendGridClient(apiKey);
            var from = new EmailAddress(fromEmail, "CryptoCoin");
            var to = new EmailAddress(Remail);
            var msg = MailHelper.CreateSingleEmail(from, to, Subject, Message, Message);
            client.SendEmailAsync(msg).GetAwaiter().GetResult();
        }
    }
}
