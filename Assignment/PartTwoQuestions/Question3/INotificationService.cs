using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.PartTwoQuestions.Question3
{
    internal interface INotificationService
    {

        // Default Implementation 
        public void SendNotification(string recipient, string message)
        {
            Console.WriteLine($"recipient: {recipient} , message: {message}");
        }
    }
}
