using System;

namespace DisasterPredictionApi.Services
{
    public class AlertService : IAlertService
    {
        public void SendSms(string phoneNumber, string message)
        {
            Console.WriteLine($"[MOCK SMS] To: {phoneNumber}, Message: {message}");
        }

        public void SendEmail(string email, string subject, string body)
        {
            Console.WriteLine($"[MOCK EMAIL] To: {email}, Subject: {subject}, Body: {body}");
        }
    }
    
}
