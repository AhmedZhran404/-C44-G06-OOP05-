using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Built_In_Interfaces
{
    internal class intComparer : IComparer
    {
        public int Compare(object? x, object? y)
        {
            int? num1 = (int?)x;
            int? num2 = (int?)y;
            if (num1 != null && num2 != null) 
            {
              return - num1.Value.CompareTo(num2.Value);
                
            }
            else if( num1 is null && num2 is not null)
            {
                return 1;
            }
            else if (num1 is not null &&  num2 is null)
            {
                return -1;
            }
            return 0;

        }
    }
}
