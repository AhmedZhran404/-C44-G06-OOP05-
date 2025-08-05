using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.PartTwoQuestions.Question2
{
    internal class UserData
    {
        public required string UserName { get; set; }

        public required string  Password { get; set; }

        public RoleEnum RoleEnum { get; set; }

    }
}
