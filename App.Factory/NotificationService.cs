using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Factory
{
    public class NotificationService
    {
        private NotificationFactory NotificationFactory;
        public NotificationService() 
        {
            NotificationFactory = new NotificationFactory();
        }        

        public string SendSmsNotification( string message)
        {
             return NotificationFactory.CreateNotification(NotificationType.SMS).Send(message);
        }
        public string SendEmailNotification(string message)
        {
            return NotificationFactory.CreateNotification(NotificationType.Email).Send(message);
        }
    }
}
