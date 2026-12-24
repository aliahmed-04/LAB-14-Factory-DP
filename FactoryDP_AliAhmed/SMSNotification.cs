using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryDP_AliAhmed
{
    internal class SMSNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine("SMS: " + message);
        }
    }
}
