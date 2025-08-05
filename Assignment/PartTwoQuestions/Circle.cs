using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.PartTwoQuestions
{
    internal class Circle : ICircle
    {
       
        public double area { get;}

        public Circle(double radis)
        {
            this.area = 3.14 * radis * radis;
        }

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"I Am Circle And My Area Is: {area}");
        }
    }
}
