using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Interfaces
{
    internal interface IType
    {
        #region What Can Write Inside Interface
        // 1) signature For Properies
        // 2) signature For Methods
        // Default Implementation Methods [new Feature(.net 3.1) c# 8.0]
        // static Member 
        // 1.static Field | static methods | static Events | static Properties 
        #endregion


        /// "public" Access Modifier Inside The Interface.
        /// "Private" Access Modifier Is Not Allowed For The Signature Only (Property , Method)
        /// Default Implemented Method ----> Can be Private Access Modofier


        
        public int MyProperty { get; set; } // signature for property
        // No Backing Field

        public void MyMethod();


        public void Print()
        {
            Console.WriteLine("I am Default Implementation Methods");
        }

    }
}
