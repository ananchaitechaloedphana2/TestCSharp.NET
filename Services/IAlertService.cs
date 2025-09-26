namespace DisasterPredictionApi.Services
{
    public interface IAlertService
    {
        void SendSms(string phoneNumber, string message);
        void SendEmail(string email, string subject, string body);
    }
}