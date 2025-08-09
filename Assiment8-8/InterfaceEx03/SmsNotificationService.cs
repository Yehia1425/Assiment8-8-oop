using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assiment8_8.InterfaceEx03
{
    internal class SmsNotificationService: INotificationService
    {
        public void SendNotification(string message, string recipient)
        {

            Console.WriteLine($"SMS sent to {recipient}: {message}");
        }
    }
}
