using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assiment8_8.InterfaceEx03
{
    internal class PushNotificationService: INotificationService
    {
        public void SendNotification(string message, string recipient)
        {

            Console.WriteLine($"Push Notification sent to {recipient}: {message}");
        }
    }
}
