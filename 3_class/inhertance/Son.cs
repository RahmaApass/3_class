using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3_class.inhertance
{
    internal class Son : Parent
    {
        #region Properties
        public int Z { get; set; }
        #endregion
        #region Constructor
        public Son(int x, int y, int z) : base(x, y)
        { 
            Z = z;
        }
        #endregion
        #region methods
        public override string ToString()
        {
            return $"X = {X} , Y = {Y} , Z = {Z}";
        }
        #endregion
    }
}
