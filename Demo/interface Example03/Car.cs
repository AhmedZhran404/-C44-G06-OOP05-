using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.interface_Example03
{
    internal class Car : Vichale, IMovable
    {
        public void Forward()
        {
            Console.WriteLine("Forward --- >From Car , IMovable");
        }

        public void Backward()
        {
            Console.WriteLine("Backward --- >From Car , IMovable");
        }

        public void Left()
        {
            Console.WriteLine("Left --- >From Car , IMovable");
        }

        public void Right()
        {
            Console.WriteLine("Right --- >From Car , IMovable");
        }
    }
}
