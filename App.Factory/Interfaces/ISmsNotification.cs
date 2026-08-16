using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Factory.Abstraction
{
    public interface ISmsNotification
    {
        string Send(string message);
    }
}
