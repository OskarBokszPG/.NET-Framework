using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegatesAnonymousLambdas
{
    internal class Program
    {
        delegate int MyTypeDelegate(int a, int b);
        static void Main(string[] args)
        {
            int x = 2, y = 3;
            Console.WriteLine(Add(x,y)); 
            Console.WriteLine(Subtract(x,y));
            Console.WriteLine();
            MyTypeDelegate delegate01 = Add;
            Console.WriteLine(delegate01(x,y));
            delegate01 += Subtract;
            Console.WriteLine(delegate01(x, y));
            //Metoda anonimowa
            Console.WriteLine("---------------------------");
            MyTypeDelegate delegate02 = delegate (int a, int b)
            {
                Console.WriteLine("Anonymous method");
                return a + b;
            };
            Console.WriteLine(delegate02(x,y));
            Console.WriteLine("---------------------------");
            MyTypeDelegate method = (int a, int b) =>
            {
                Console.WriteLine("Lambda method"); return a + b;
            };
            Console.WriteLine(method(x,y));
        }
        public static int Add(int x, int y) 
        { 
            Console.WriteLine("Add method");
            return x + y; 
        }
        public static int Subtract(int x, int y)
        {
            Console.WriteLine("Subtract method");
            return x - y;
        }
    }
}
