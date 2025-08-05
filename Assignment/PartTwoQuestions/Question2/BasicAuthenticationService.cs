using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.PartTwoQuestions.Question2
{
    internal class BasicAuthenticationService : IAuthenticationService
    {
        private UserData[] users = 
        {
            new UserData() {UserName = "Ahmed" , Password = "pass@word" , RoleEnum = RoleEnum.Admin} ,
            new UserData() {UserName = "Mohamed" , Password = "pass123" , RoleEnum = RoleEnum.Viewer} ,
            new UserData() {UserName = "Hamza" , Password = "pass###" , RoleEnum = RoleEnum.Editor} ,
            new UserData() {UserName = "Osama" , Password = "pass$$$" , RoleEnum = RoleEnum.Moderator} ,
        }; 

        public bool AuthenticateUser(string name, string password)
        {
            for (int i = 0; i < users.Length; i++)
            {
                if (name == users[i].UserName && password == users[i].Password)
                {
                    return true;
                }
            }

            return false;   

        }

        public bool AuthorizeUser(string name, RoleEnum Role) 
        {

                 
            for (int i = 0; i < users.Length; i++)
            {
                if (name == users[i].UserName && Role == users[i].RoleEnum)
                {
                    return true;
                }
            }

            return false;

        }
    }
}
