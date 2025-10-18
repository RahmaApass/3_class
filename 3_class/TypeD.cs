using AcsessModifier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace _3_class
{
    internal class TypeD:TypeA
    {
        public TypeD() 
        {
            //var1 = 5;//Invalid - private
            //var2 = 5;//not inhereted internal=>it is not same namespace
            var3 = 10;//inhereted public
            //var4 = 15;//inhereted private protected=> will be private
            var5 = 20;//inhereted protected =>will be private
            var6 = 25;//inhereted protected internal => will be intenal


        }
    }
}
