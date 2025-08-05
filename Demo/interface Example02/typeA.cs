using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.interface_Example02
{
    internal class typeA : ISeries
    {

        public int Current {get; set;}

        public int GetNext()
        {
            return Current += 2;
        }

        public void Reset()
        {
            Current = 0;
        }
    }
}
