using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Built_In_Interfaces
{
    internal class Employee : ICloneable , IComparable
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        public decimal Salary { get; set; }

        public Department? Department { get; set; }

        public Employee() { }


        // Copy Constructor: is a special constructor used to make a deep copy for the reference type object.
        public Employee(Employee employeeClone)
        {
            this.Id = employeeClone.Id;
            this.Name = employeeClone.Name;
            this.Salary = employeeClone.Salary;
            this.Department = (Department?)employeeClone.Department?.Clone();
        }
            

        public object Clone()
        {
            return new Employee(this);
        }

        public override string ToString()
        {
            return $"Id: {Id} , Name: {Name} , Salary: {Salary}";
        }

        public int CompareTo(object? obj)
        {

            Employee? other = (Employee?)obj; //Explicit Casting , Unsafe Casting
                                                    
            
            // if(other is null)
            // {
            //   return 1;
            // }
            // 
            // else if (this.Salary > other.Salary)
            // {
            //    return 1;
            // }
            // 
            // else if (this.Salary < other.Salary)
            // {
            //    return -1;
            // }
            // return 0;

            return this.Salary.CompareTo(other?.Salary);


        }
    }
}
