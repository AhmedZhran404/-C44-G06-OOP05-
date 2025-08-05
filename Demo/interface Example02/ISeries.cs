using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.interface_Example02
{
    internal interface ISeries
    {

        public int Current { get; set; }

        public int GetNext();

        public void Reset();

    }
}
