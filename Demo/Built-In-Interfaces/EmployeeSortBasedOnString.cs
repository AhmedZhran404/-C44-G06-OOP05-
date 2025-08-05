using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Built_In_Interfaces
{
    internal class EmployeeSortBasedOnString : IComparer
    {
        public int Compare(object? x, object? y)
        {
            Employee? employeex = (Employee?) x;
            Employee? employeey = (Employee?) y;

            return employeex?.Name?.CompareTo(employeey?.Name) ?? (employeey is null ? 0 : -1);
        }
    }
}
