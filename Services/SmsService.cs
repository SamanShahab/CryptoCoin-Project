using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;


namespace WebApplication1.Services
{
    public class SmsService
    {
        private IConfiguration config;

        public SmsService(IConfiguration myconfig)
        {
            config = myconfig;
        }

        public void SendSms(string toPhoneNumber, string message)
        {
            // Get Twilio credentials from configuration
            var data = config.GetSection("TwilioCredentials");
            var accountSid = data["AccountSid"];
            var authToken = data["AuthToken"];
            var fromPhoneNumber = data["FromPhoneNumber"];

            // Initialize the Twilio client with Account SID and Auth Token
            TwilioClient.Init(accountSid, authToken);

            // Send the SMS
            var messageResponse = MessageResource.Create(
                body: message,
                from: new PhoneNumber(fromPhoneNumber),
                to: new PhoneNumber(toPhoneNumber)
            );
        }
    }
}
