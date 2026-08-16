using App.Factory.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Factory.Abs
{
    public interface INotificationFactory
    {
        ISmsNotification CreateSms();
        IEmailNotification CreateEmail();

    }
}
