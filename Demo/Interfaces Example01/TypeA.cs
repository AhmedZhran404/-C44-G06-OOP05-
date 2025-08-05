using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Interfaces.Example01
{
    internal class TypeA : IType
    {
        private int myProperty;

        public int MyProperty
        {
            get { return myProperty; }
            set { myProperty = value; }
        }

        public void MyMethod()
        {
            Console.WriteLine("From Class TypeA");
        }

    }
}
