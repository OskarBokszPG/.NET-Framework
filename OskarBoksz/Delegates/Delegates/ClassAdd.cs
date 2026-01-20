using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegates
{
    internal class ClassAdd
    {
        public static double Add(double x, double y) 
        { 
            Console.WriteLine("Add {0} + {1} =",x,y);
            return x + y; 
        }
    }
}
