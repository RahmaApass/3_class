using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace AcsessModifier
{
    internal class TypeC:TypeB
    {
        
            public override void Test()
            {
             TypeB b= new TypeB();
             // c.var1 = 10;//Invalid - private
                b.var2 = 12;//Valid - internal(in same namespace)
                b.var3 = 14;//Valid - public
                //b.var4 = 16;//InValid - private 
                //b.var5 = 18;//InValid - Private
                b.var6 = 20;//Valid - protected internal => internal
        }

    }
}
