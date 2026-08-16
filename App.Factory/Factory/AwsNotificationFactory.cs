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
    public class AwsNotificationFactory : INotificationFactory
    {
        public  ISmsNotification CreateSms()
        {
            return new AwsSmsNotification();
        }
        public  IEmailNotification CreateEmail()
        {
            return new AwsEmailNotification();
        }
    }
}
