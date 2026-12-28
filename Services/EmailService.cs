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
        public string SendEmail(string Remail, string Subject, string Message)
        {
            var apiKey = Environment.GetEnvironmentVariable("SendGrid__ApiKey") ?? config["SendGrid:ApiKey"] ?? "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";
            var fromEmail = "samankhan2093@gmail.com";

            var client = new SendGridClient(apiKey);
            var from = new EmailAddress(fromEmail, "CryptoCoin");
            var to = new EmailAddress(Remail);
            var msg = MailHelper.CreateSingleEmail(from, to, Subject, Message, Message);
            var response = client.SendEmailAsync(msg).GetAwaiter().GetResult();
            return $"Status:{response.StatusCode} Body:{response.Body.ReadAsStringAsync().GetAwaiter().GetResult()}";
        }
    }
}
