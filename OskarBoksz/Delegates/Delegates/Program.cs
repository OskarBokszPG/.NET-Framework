using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegates
{
    class Program
    {
        static private void ResultCallBack(string message)
        {
            Console.WriteLine(message);
        }
        private delegate void AnyDelegateType01();
        private delegate string AnyDelegateType02(int x);
        private delegate double MyDelegateType(double num1, double num2);
        private delegate void CallbackDelegate(string message);
        static void Main(string[] args)
        {
            double u = 5;
            double v = 4;
            Console.WriteLine(ClassAdd.Add(u, v));
            Console.WriteLine(ClassSubtract.Substract(u,v));
            Console.WriteLine(ClassProduct.Product(u,v));
            Console.WriteLine("--------------------");
            MyDelegateType deleg01 = new MyDelegateType(ClassAdd.Add);
            Console.WriteLine(deleg01(u, v));
            deleg01 = ClassSubtract.Substract;
            Console.WriteLine(deleg01(u, v));
            deleg01 = ClassProduct.Product;
            Console.WriteLine(deleg01(u, v));
            Console.WriteLine("--------------------");

            MyDelegateType deleg02 = ClassAdd.Add;
            deleg02 += ClassSubtract.Substract;
            deleg02 += ClassProduct.Product;
            Console.WriteLine(deleg02(u,v));
            deleg02 -= ClassProduct.Product;
            Console.WriteLine(deleg02(u, v));
            Console.WriteLine("--------------------");
            CallbackDelegate result = ResultCallBack;
            PerformDivision(u,v,result);
            Console.WriteLine("--------------------");
            result = AnyMethod;
            result("Delegate is called");

        }
        private static void PerformDivision(double x, double y, CallbackDelegate callback)
        {
            double result = x / y;
            callback("Division result =" + result);
        }
        private static void AnyMethod(string message)
        {
            Console.WriteLine(message);
        }
    }
}
