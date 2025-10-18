using _3_class.inhertance;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;

namespace _3_class
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Class

            #region Example 01 
            // Bike b1;
            /// Declare For Special Variable | Reference From Type "bike"
            /// b1 is a reference Referring To Default value of Reference Type => Null
            /// This Reference Can Refer To an Instance From Type ike Or Any Type Inherit From Bike
            /// CLR Will Allocate 4 bytes At Stack For Reference "b1"


            // b1 = new Bike();
            /// Create Instance from Class :
            /// 1. Allocate Required Bytes At Heap for Object (16 Bytes) [id=> 4 Bytes , Model => 4 Bytes , Price=> 4 bytes ,color=> 4 bytes]
            /// 2. Initialize Allocated Bytes With Default Value [id => 0 , Model => Null , price => 0 ,color=> 0]
            /// 3. Call User Defined Constructor [If Exists] , if not Call Default Parameterless Constructor [Do Nothing]
            /// 4. Assign Address Of Allocated Object To Reference "b1"

            // Console.WriteLine(b1);
            // attributes with default values and it will be null as there all ae nullable(?)

            //b1=new Bike(1,"456");

            //Console.WriteLine(b1);
            #endregion

            #region Constructor Overloading - Constructor Chaining
            //Bike b1;
            //b1 = new Bike(1);
            //Console.WriteLine(b1);
            //b1= new Bike(1000, 1, "456", "red");
            //the most bigger one
            // Console.WriteLine(b1);
            // Ctor == 1
            // Ctor the most bigger one
            //Id = 1
            //Model = 456
            //Color = red
            //Price = 1000
            //Console.WriteLine("===========");
            //b1 = new Bike(2, "789");
            //Console.WriteLine(b1);
            //Ctor == 1
            //Ctor == 2
            //Id = 2
            //Model = 789
            //Color = black
            //Price =
            #endregion

            #endregion

            #region Inheritance 

            //Parent parent = new Parent(1,2);
            //parent.X = 10;
            //parent.Y = 20;
            //Console.WriteLine(parent); //X = 10 , Y = 20

            //Son child = new Son(1, 2, 3);
            //child.X = 100;
            //child.Y = 200;
            //child.Z = 300;
            //Console.WriteLine(child.ToString()); // X = 100 , Y = 200 , Z = 300
            //Console.WriteLine($"Product = {child.Product()}"); // Product = 6000000

            #endregion

            #region Access Mofidiers 

            //TypeA typeA = new TypeA();
            ////typeA.A = 1; // Invalid Private 
            ////typeA.B = 2; // Invalid Internal 
            //typeA.C = 3; // Valid Public 
            //   //typeA.X = 10; // Invalid private protected
            //   //typeA.Y = 20; // Invalid protected
            //   //typeA.Z = 30; // Invalid Internal protected 

            //TypeB typeB = new TypeB();
            ////typeB.B = 2; // Invalid internal
            //typeB.C = 3; // Valid Public  
            ////typeB.X = 10; // Invalid Private 
            ////typeB.Y = 20; // Invalid Private 
            ////typeB.Z = 30; // Invalid internal

            //TypeD typeD = new TypeD();
            //typeD.C = 3; // Valid Public 
            ////typeD.Y = 20; // Invalid Private 
            ////typeD.Z = 30; // Invalid Private 

            #endregion
        }
    }
}
