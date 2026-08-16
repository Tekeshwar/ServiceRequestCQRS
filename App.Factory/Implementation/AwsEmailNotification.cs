using App.Factory.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Factory.Implementation
{
    internal class AwsEmailNotification : IEmailNotification
    {
        public string Send(string message)
        {
            return $"AWS Email sent with {message}";
        }
    }
}
