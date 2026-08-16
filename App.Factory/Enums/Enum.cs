using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Factory.Enums
{
    public enum NotificationType
    {
        SMS,
        Email
    }   
    
    public enum NotificationProvider
    {
        Twilio,
        Aws
    }
}
