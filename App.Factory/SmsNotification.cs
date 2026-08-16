namespace App.Factory
{
    public class SmsNotification : INotification
    {
        public SmsNotification() { }
        public string Send(string message) { return $"SMS sent with {message}"; }

    }
}
