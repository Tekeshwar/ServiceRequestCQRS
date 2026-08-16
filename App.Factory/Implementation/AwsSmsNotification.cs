using App.Factory.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Factory.Implementation
{
    public class AwsSmsNotification : ISmsNotification
    {
        public string Send(string message)
        {
            return $"AWS SMS sent with {message}";
        }
    }
}
