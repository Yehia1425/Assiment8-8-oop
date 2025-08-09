using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assiment8_8.InterfaceEx02
{
    internal class BasicAuthenticationService:IAuthenticationService
    {
        public string RealUsername = "Admin";
        public string RealPassword = "1234";
        public string RealRole = "Administrator";

        public bool AuthenticateUser(string username, string password)
        {
            if (username == RealUsername && password == RealPassword)
            {
                Console.WriteLine("User authenticated successfully.");
                return true;
            }
            else
            {
                Console.WriteLine("Authentication failed. Invalid username or password.");
                return false;
            }
        }

        public bool AuthorizeUser(string username, string role)
        {
            if (username == RealUsername && role == RealRole)
            {
                Console.WriteLine("User is authorized.");
                return true;
            }
            else
            {
                Console.WriteLine("Authorization failed. User does not have the required role.");
                return false;
            }
        }

    }
}
