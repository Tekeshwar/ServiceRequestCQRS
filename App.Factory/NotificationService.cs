using App.Factory.Abs;
using App.Factory.Enums;
using App.Factory.Factory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Factory
{
    public class NotificationService
    {
        //private NotificationFactory NotificationFactory;
        private INotificationFactory _awsNotificationFactory { get; set; }
        private INotificationFactory _twilioNotificationFactory { get; set; }
        public NotificationService() 
        {
            _awsNotificationFactory = new AwsNotificationFactory();
            _twilioNotificationFactory = new TwilioNotificationFacotry();
        }        

        public string SendSmsNotification(string message, NotificationProvider provider)
        {            

            if (provider == NotificationProvider.Aws)
            {
                return _awsNotificationFactory.CreateSms().Send(message);
            }
            else if (provider == NotificationProvider.Twilio)
            {
                return _twilioNotificationFactory.CreateSms().Send(message);
            }
            else
            {
                throw new ArgumentException("Invalid provider specified.");
            }
        }        

        public string SendEmailNotification(string message, NotificationProvider provider)
        {
            if (provider == NotificationProvider.Aws)
            {
                return _awsNotificationFactory.CreateEmail().Send(message);
            }
            else if (provider == NotificationProvider.Twilio)
            {
                return _twilioNotificationFactory.CreateEmail().Send(message);
            }
            else
            {
                throw new ArgumentException("Invalid provider specified.");
            }
        }
    }
}
