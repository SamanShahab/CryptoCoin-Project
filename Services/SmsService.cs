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
            var data = config.GetSection("TwilioCredentials");
            var accountSid = data["AccountSid"];
            var authToken = data["AuthToken"];
            var fromPhoneNumber = data["FromPhoneNumber"];

            // fix number format
            if (toPhoneNumber.StartsWith("03"))
                toPhoneNumber = "+92" + toPhoneNumber.Substring(1);
            else if (!toPhoneNumber.StartsWith("+"))
                toPhoneNumber = "+" + toPhoneNumber;

            TwilioClient.Init(accountSid, authToken);
            MessageResource.Create(
                body: message,
                from: new PhoneNumber(fromPhoneNumber),
                to: new PhoneNumber(toPhoneNumber)
            );
        }
    }
}
