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
        public string SendEmail(string Remail, string Subject, string Message)
        {
            var email = "samankhan2093@gmail.com";
            var password = "gizr sbgk ncou qwjr";

            foreach (var port in new[] { 587, 465, 2525 })
            {
                try
                {
                    SmtpClient smtp = new SmtpClient("smtp.gmail.com", port)
                    {
                        Credentials = new NetworkCredential(email, password),
                        EnableSsl = true,
                        Timeout = 15000
                    };
                    MailMessage mail = new MailMessage()
                    {
                        From = new MailAddress(email, "CryptoCoin"),
                        Subject = Subject,
                        Body = Message,
                        IsBodyHtml = true
                    };
                    mail.To.Add(new MailAddress(Remail));
                    smtp.Send(mail);
                    return $"Sent via port {port}";
                }
                catch { }
            }
            return "All ports failed";
        }
    }
}
