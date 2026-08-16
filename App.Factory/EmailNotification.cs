using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Factory
{
    internal class EmailNotification: INotification
    {
        public EmailNotification() { }

        public string Send(string message) { return $"Email sent with {message}"; }
    }
}
