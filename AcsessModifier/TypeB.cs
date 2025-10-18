using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AcsessModifier
{
    internal class TypeB:TypeA
    {
        
       public TypeB()
        {
            //var1 = 5;//Invalid - private
            var2 = 5;//inhereted internal
            var3 = 10;//inhereted public
            var4 = 15;//inhereted private protected=> will be private
            var5 = 20;//inhereted protected =>will be private
            var6 = 25;//inhereted protected internal => will be intenal
        }
        public virtual void Test()
        {
            TypeA A = new TypeA();
           // A.var1 = 10;//Invalid - private
            A.var2 = 10;//Valid - internal(in same namespace)
            A.var3 = 10;//Valid - public
           // A.var4 = 10;//Invalid - private protected=>private
            //A.var5 = 10;//Invalid - protected => Private
            A.var6 = 10;//Valid - protected internal => internal
        }
    }
}
