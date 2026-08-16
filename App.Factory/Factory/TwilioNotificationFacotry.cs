using App.Factory.Abs;
using App.Factory.Abstraction;
using App.Factory.Implementation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Factory.Factory
{
    public class TwilioNotificationFacotry : INotificationFactory
    {
        public IEmailNotification CreateEmail()
        {
            return new TwilioEmailNotification();
        }

        public ISmsNotification CreateSms()
        {
            return new TwilioSmsNotification();
        }
    }
}
