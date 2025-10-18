using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3_class.inhertance
{
    internal class Parent
    {
        #region Properties
        public int X { get; set; }
        public int Y { get; set; }
        #endregion
        #region Constructor
        
        public Parent(int x, int y)
        {
            X = x;
            Y = y;
            Console.WriteLine("Parent user define Ctor");
        }
        #endregion
        #region methods
        public  override string ToString()
        {
            return $"X = {X} , Y = {Y}";
        }
        #endregion
    }
}
