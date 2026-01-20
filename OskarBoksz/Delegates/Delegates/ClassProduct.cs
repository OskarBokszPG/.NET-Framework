using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegates
{
    internal class ClassProduct
    {
        public static double Product(double x, double y)
        {
            Console.WriteLine("Product {0} * {1} =", x, y);
            return x * y;
        }
    }
}
