using System;
using Newtonsoft.Json.Linq;
using Twilio;
using Twilio.Rest.Api.V2010.Account;

namespace EnterprisePOS
{
    public static class WhatsAppSender
    {
        public static void SendInvoice(string phone, string billNo)
        {
            try
            {
                var config = JObject.Parse(System.IO.File.ReadAllText("appsettings.json"));
                var sid = config["Twilio"]?["AccountSID"]?.ToString();
                var token = config["Twilio"]?["AuthToken"]?.ToString();
                var from = config["Twilio"]?["FromNumber"]?.ToString();

                if (string.IsNullOrWhiteSpace(sid) || string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(from))
                {
                    Console.WriteLine("Twilio credentials not configured. Skipping WhatsApp send (demo mode).");
                    return;
                }

                TwilioClient.Init(sid, token);

                var message = MessageResource.Create(
                    from: new Twilio.Types.PhoneNumber(from),
                    to: new Twilio.Types.PhoneNumber($"whatsapp:+91{phone}"),
                    body: $"Your invoice {billNo} from Enterprise POS. Thank you for shopping!"
                );
            }
            catch { }
        }
    }
}