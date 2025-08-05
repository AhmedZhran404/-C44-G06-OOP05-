using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.interface_Example03
{
    internal class Airplane : Vichale, IMovable, IFlyable
    {
      
        void IMovable.Backward()
        {
            Console.WriteLine("Backward --> IMovable , Airplane");
        }

        void IFlyable.Backward()
        {
            Console.WriteLine("Backward --> IFlyable , Airplane");
        }

        void IMovable.Forward()
        {
            Console.WriteLine("Forward --> IMovable , Airplane");
        }

        void IFlyable.Forward()
        {
            Console.WriteLine("Forward --> IFlyable , Airplane");
        }

        void IMovable.Left()
        {
            Console.WriteLine("Forward --> IMovable , Airplane");
        }

        void IFlyable.Left()
        {
            Console.WriteLine("Left --> IFlyable , Airplane");
        }

        void IMovable.Right()
        {
            Console.WriteLine("Right --> IMovable , Airplane");
        }

        void IFlyable.Right()
        {
            Console.WriteLine("Right --> IFlyable , Airplane");
        }
    }
}
