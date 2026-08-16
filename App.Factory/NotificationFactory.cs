using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Factory
{
    public class NotificationFactory
    {
        public INotification CreateNotification(NotificationType notificationType)
        {
            //switch (notificationType)
            //{
            //    case NotificationType.SMS:
            //        return new SmsNotification();
            //    case NotificationType.Email:
            //        return new EmailNotification();
            //    default:
            //        throw new ArgumentException("Invalid notification type");
            //}

            return notificationType switch
            {
                NotificationType.SMS => new SmsNotification(),
                NotificationType.Email => new EmailNotification(),

                _ => throw new ArgumentOutOfRangeException(
                    nameof(notificationType),
                    notificationType,
                    "Invalid notification type.")
            };
        }
    }
}
