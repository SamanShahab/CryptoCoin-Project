using System.Net.Mail;
using System.Net;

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
            var data = config.GetSection("Credentails");
            var port = int.Parse(data["port"] ?? "587");
            var host = data["host"] ?? "smtp.gmail.com";
            var email = data["email"];
            var password = data["password"];

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                throw new Exception("Email credentials not configured");
            SmtpClient smtp = new SmtpClient(host, port)
            {
                Credentials = new NetworkCredential(email, password),
                EnableSsl = true,
                Timeout = 10000
            };
            MailMessage mail = new MailMessage()
            {
                From = new MailAddress(email),
                Subject = Subject,
                Body = Message,

            };
            mail.To.Add(new MailAddress(Remail));
            smtp.Send(mail);

        }
    }
}
