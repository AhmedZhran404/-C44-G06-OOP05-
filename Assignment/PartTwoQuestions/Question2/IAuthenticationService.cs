using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.PartTwoQuestions.Question2
{
    internal interface IAuthenticationService
    {

        bool AuthenticateUser(string name , string password);

        bool AuthorizeUser(string name, RoleEnum Role);

    }
}
