using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.PartTwoQuestions
{
    internal class Rectangle : IRectangle
    {
        public double area {  get; set; }


        public Rectangle(double width , double height) 
        {
            this.area = width * height;
        }

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"I Am Rectangle And My Area Is: {area}");
        }
    }
}
