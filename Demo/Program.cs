using Demo.Abstraction;
using Demo.Built_In_Interfaces;
using Demo.interface_Example02;
using Demo.interface_Example03;
using Demo.Interfaces.Example01;

namespace Demo
{
    internal class Program  
    {


        #region spagitti Code
        // static void PrintSeries(typeA type)
        // {
        //     if (type is not null) 
        //     {
        //         for (int i = 0; i <= 10; i++) 
        //         {
        // 
        //             Console.Write($"{type.GetNext()}\t");
        // 
        //         }
        //         type.Reset(); Console.WriteLine();
        //     }
        // }
        // 
        // static void PrintSeries(TypeB type)
        // {
        //     if (type is not null)
        //     {
        //         for (int i = 0; i <= 10; i++)
        //         {
        // 
        //             Console.Write($"{type.GetNext()}\t");
        // 
        //         }
        //         type.Reset();
        //     }
        // } 
        #endregion


        #region Example02

        static void PrintSeries(ISeries type)
        {
            if (type is not null)
            {
                for (int i = 0; i <= 10; i++)
                {

                    Console.Write($"{type.GetNext()}\t");

                }
                type.Reset(); Console.WriteLine();
            }
        }


        #endregion

        #region Develop Against Abstraction

        //static void ProcessShapInfo(Shape shape)
        //{
        //    Console.WriteLine(shape.CalcArea());
        //    Console.WriteLine(shape.perimeter);
        //}


        // static void Draw2D(IDraw2D shape)
        // {
        // 
        //     shape.Draw2D();
        // 
        // }

        #endregion

        static void Main(string[] args)
        {


            #region Example01 [interface]


            // IType refernce;

            /// Declare For Reference Of Type "IType" Containing Garbag Value
            /// This Refernce Can Refer To An Object Of Any Type Implementing "IType" Interface
            /// CLR Will Allocate 4 Uninitialize Bytes In Stack For This Reference
            /// CLR Will Allocate 0 Bytes In Heap

            // refernce = new IType(); // Invalid

            // refernce = new TypeA();
            // 
            // refernce.MyProperty = 10;
            // refernce.MyMethod();
            // refernce.Print();
            // Console.WriteLine(refernce.MyProperty);
            // 
            // 
            // TypeA typeA = new TypeA();
            // typeA.MyProperty = 10;
            // typeA.MyMethod();
            // // typeA.Print(); // [Inavlid] Default Implementation Method inInterface "IType"



            #endregion

            #region Example02

            // typeA typeA = new typeA();
            // PrintSeries(typeA);
            // TypeB typeB = new TypeB();
            // PrintSeries(typeB);
            // TypeC typeC = new TypeC();
            // PrintSeries(typeC);


            #endregion

            #region Example03

            // Car car = new Car();
            // car.Backward();
            // car.Forward();
            // 
            // Console.WriteLine("---------- IMovable ------------");
            // IMovable airplane = new Airplane();
            // airplane.Forward();
            // airplane.Backward();
            // airplane.Left();
            // 
            // Console.WriteLine("---------- IFlyable ------------");
            // IFlyable airplane01 = new Airplane();
            // airplane01.Forward();
            // airplane01.Backward();
            // airplane01.Left();


            #endregion

            #region Examble04

            // Interface Segregation Principle
            /*
              The Interface Segregation Principle (ISP) 
              says that no class should be forced to 
              implement methods it does not use.


              Instead, split large interfaces into smaller,
              more specific ones so each class only depends on what it needs.

             */

            #endregion


            #region Shallow Copy Vs Deep Copy


            #region Shallow Copy
            // int[] arr01 = [1, 2, 3];
            // int[] arr02 = [4, 5, 6];
            // 
            // Console.WriteLine($"GetHashCode: {arr01.GetHashCode()}"); //  GetHashCode: 54267293
            // Console.WriteLine($"GetHashCode: {arr02.GetHashCode()}"); //  GetHashCode: 18643596
            // 
            // 
            // arr02 = arr01;
            // // This Object [1,2,3] Has 2 References [arr01 , arr02]
            // // This Object [4,5,6] --> Unrechable object
            // 
            // Console.WriteLine("After Asignment arr02 = arr01");
            // Console.WriteLine($"GetHashCode: {arr01.GetHashCode()}"); //  GetHashCode: 54267293
            // Console.WriteLine($"GetHashCode: {arr02.GetHashCode()}"); // GetHashCode: 54267293
            // 
            // arr02[0] = 100;
            // Console.WriteLine(arr01[0]);

            #endregion


            #region DeepCopy

            // int[] arr03 = { 1, 2, 3 };
            // int[] arr04 = { 4, 5, 6 };
            // 
            // Console.WriteLine($"GetHashCode: {arr03.GetHashCode()}"); // GetHashCode: 54267293
            // Console.WriteLine($"GetHashCode: {arr04.GetHashCode()}"); // GetHashCode: 18643596
            // 
            // arr03 = (int[]) arr04.Clone();
            // 
            // /// Clone Method: Will Generate NEW Object And Different Identity
            /// This Object Will Have The Same State[Data] Of The Caller Object
            // 
            // Console.WriteLine($"GetHashCode: {arr03.GetHashCode()}"); // GetHashCode: 33574638
            // Console.WriteLine($"GetHashCode: {arr04.GetHashCode()}"); // GetHashCode: 18643596
            // 
            // 
            // arr03[0] = 100;
            // Console.WriteLine(arr04[0]); // 4



            #endregion


            #region Clone Mehod Of Object Of Type Array Of String[immutable]

            // string[] Names01 = ["Amr", "Mona"];
            // string[] Names02 = ["Ahmed", "Yasmin"]; // Unreachable Object
            // 
            // Names02 = (string[]) Names01.Clone();
            // Names02[0] = "Khalid";
            // 
            // Console.WriteLine(Names01[0]); // Amr
            // Console.WriteLine(Names01[1]); // Mona
            // Console.WriteLine(Names02[0]); // Khalid
            // Console.WriteLine(Names02[1]); // Mona
            #endregion


            #endregion


            #region Built-In-Interfaces


            #region ICloneable 


            //  Employee employee01 = new Employee()
            //  { 
            //
            //      Id = 111 , Name = "Ahmed" , Salary = 2000 ,
            //      Department = new Department() { Code = 111 , Title = "Sales" }
            //  };
            //  Employee employee02 = new Employee() 
            //  { 
            //      Id = 111 , Name = "Ahmed" , Salary = 2000, 
            //      Department = new Department() { Code = 222, Title = "Hr" }
            //  };
            //
            //
            //  Console.WriteLine($"GetHashCode: {employee01.GetHashCode()}");// GetHashCode: 54267293
            //  Console.WriteLine($"GetHashCode: {employee02.GetHashCode()}");// GetHashCode: 18643596
            //
            //  employee02 = (Employee) employee01.Clone();
            //  // Clone Method: Will Generate NEW Object And Different Identity
            //  // This Object Will Have The Same State[Data] Of The Caller Object
            //
            //  Console.WriteLine("----------- After Deep Code By Clone Method -------------");
            //  Console.WriteLine($"GetHashCode: {employee01.GetHashCode()}");// GetHashCode: 54267293
            //  Console.WriteLine($"GetHashCode: {employee02.GetHashCode()}");// GetHashCode: 33574638
            //
            //  if(employee02.Department is not null)
            //       employee02.Department.Title = "Development";
            //  
            //   /// Before Use Clone Method  [(Department?) this.Department?.Clone()]
            //   /// Console.WriteLine(employee02.Department?.Title); // Development 
            //   /// Console.WriteLine(employee01.Department?.Title); // Development
            //
            //  // After USe Clone Method
            //
            //   Console.WriteLine(employee02.Department?.Title); // Development 
            //   Console.WriteLine(employee01.Department?.Title); //  Sales
            //
            //
            //    /// Another Method In Deep Copy
            //    ///employee02 = new Employee(employee01);
            //    ///if (employee02.Department is not null)
            //    ///      employee02.Department.Title = "Development";
            //    ///Console.WriteLine(employee02.Department?.Title); // Development 
            //    ///Console.WriteLine(employee01.Department?.Title); //  Sales


            #endregion

            #region IComparable

            // int[] numbers = [ 9 , 3 , 1,8,10,2,7,5,4,6 ];
            // 
            // Array.Sort( numbers ); --> int[] -> Implement IComparable
            // 
            // foreach (int number in numbers) 
            // { 
            //     Console.WriteLine(number);
            // }


            // Employee[] employees =
            // {
            // 
            //     new Employee() {Id = 10 , Name = "Ahmed" , Salary = 20_000 } ,
            //     new Employee() {Id = 40 , Name = "Mohamed" , Salary = 30_000 } ,
            //     new Employee() {Id = 30 , Name = "Hamza" , Salary = 10_000 } ,
            //     new Employee() {Id = 20 , Name = "Mona" , Salary = 4_000 } 
            //     
            // };
            // 
            // Array.Sort(employees); // Exaption --> 'Failed to compare two elements in the array.'
            // 
            // // employees[0].CompareTo("Ahmed"); // Exception -->  System.InvalidCastException: 'Unable to cast object of type 'System.String' to type 'Demo.Built_In_Interfaces.Employee'.'
            // 
            // 
            // 
            // foreach (Employee employee in employees)      // Id: 20 , Name: Mona , Salary: 4000
            // {                                            // Id: 30 , Name: Hamza , Salary: 10000
            //     Console.WriteLine(employee.ToString());  // Id: 10 , Name: Ahmed , Salary: 20000
            // }                                            // Id: 40 , Name: Mohamed , Salary: 30000



            #endregion

            #region IComparer

            // Employee[] employees =
            // {
            // 
            //     new Employee() {Id = 10 , Name = "Ahmed" , Salary = 20_000 } ,
            //     new Employee() {Id = 40 , Name = "Mohamed" , Salary = 30_000 } ,
            //     new Employee() {Id = 30 , Name = "Hamza" , Salary = 10_000 } ,
            //     new Employee() {Id = 20 , Name = "Mona" , Salary = 4_000 } 
            //     
            // };
            // Console.WriteLine("-------- Sort Based On ID ----------------");
            // Array.Sort(employees , new EmployeeComparer());
            // 
            // foreach (Employee employee in employees)     
            // {                                            
            //     Console.WriteLine(employee.ToString());  
            // }                                            
            // 
            // Console.WriteLine("-------- Sort Based On Name ----------------");
            // 
            // Array.Sort(employees , new EmployeeSortBasedOnString());
            // 
            // foreach (Employee employee in employees)     // Id: 10 , Name: Ahmed , Salary: 20000
            // {                                            // Id: 30 , Name: Hamza , Salary: 10000
            //     Console.WriteLine(employee.ToString());  // Id: 40 , Name: Mohamed , Salary: 30000
            // }                                            // Id: 20 , Name: Mona , Salary: 4000



            #region Sort Array Of Integer Desc By IComparer
            // int[] NUMS = { 7, 2, 3, 10, 1, 9 , 8 , 1 };
            // 
            // Array.Sort(NUMS , new intComparer());
            // 
            // foreach (int i in NUMS) 
            // {
            //     Console.Write($"{i}\t"); // 10   9    8   7    3     2     1     1
            // } 
            #endregion


            #endregion

            #endregion


            #region Abstraction

            // Rect rect = new Rect() { Dim01 = 10 , Dim02 = 20};
            // decimal rectArea = rect.CalcArea(); // 200
            // decimal rectPeri = rect.perimeter;
            // 
            // Console.WriteLine($"Rect area = {rectArea}"); // Rect area = 200
            // Console.WriteLine($"Rect Peri = {rectPeri}"); // Rect Peri = 60


            // Square square = new Square(20);
            // 
            // decimal squareArea = square.CalcArea();
            // decimal squareperi = square.perimeter;
            // 
            // Console.WriteLine($"squareArea = {squareArea}"); // squareArea = 400
            // Console.WriteLine($"squareperi = {squareperi}"); // squareperi = 80
            // 
            // Circle circle = new Circle(10);
            // 
            // decimal circleArea = circle.CalcArea();
            // decimal circleperi = circle.perimeter;
            // Console.WriteLine($"circleArea: {circleArea}");// circleArea: 314.00
            // Console.WriteLine($"circleperi: {circleperi}");// circleperi: 62.80

            // Shape shape = new Circle(10);
            // 
            // Console.WriteLine(shape.CalcArea());
            #endregion





        }
    }
}
