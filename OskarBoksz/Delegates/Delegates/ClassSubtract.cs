using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegates
{
    internal class ClassSubtract
    {
        public static double Substract(double x, double y)
        {
            Console.WriteLine("Substract {0} - {1} =", x, y);
            return x - y;
        }
    }
}
