using Assiment8_8.InterFace01;
using Assiment8_8.InterfaceEx02;
using Assiment8_8.InterfaceEx03;

namespace Assiment8_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Example01
            //ICircle circle = new Circle(5);
            //circle.DisplayShapeInfo();

            //IRectangle rectangle = new Rectangle(4, 6);
            //rectangle.DisplayShapeInfo();
            #endregion

            #region Example02
            //IAuthenticationService authenticationServiceObj=new BasicAuthenticationService();

            //bool isAuthenticated = authenticationServiceObj.AuthenticateUser("user", "password");
            //Console.WriteLine($"Authenticated: {isAuthenticated}");

            //bool isAuthorized = authenticationServiceObj.AuthorizeUser("user", "admin");
            //Console.WriteLine($"Authorized: {isAuthorized}");

            //bool WrongAuthenticated = authenticationServiceObj.AuthenticateUser("wrongUser", "wrongPassword");
            //Console.WriteLine($"Authenticated: {WrongAuthenticated}");



            #endregion


            #region Example03

            //INotificationService EmailService = new EmailNotificationService();
            //EmailService.SendNotification("Hello Yehia","Yehia@gmail.com");
            //INotificationService SMSService = new SmsNotificationService();
            //SMSService.SendNotification("Plase Call Me Later time", "01067926468");
            //INotificationService PushService = new PushNotificationService();
            //PushService.SendNotification("Your Order is Ready for Pickup", "Yehia's Mobile App");




            #endregion
        }
    }
}
