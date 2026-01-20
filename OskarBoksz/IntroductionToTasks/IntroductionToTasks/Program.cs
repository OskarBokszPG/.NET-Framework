using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace IntroductionToTasks
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string test;
            /*Task t1 = new Task(LongTimeOperation01);
            t1.Start();
            Console.WriteLine("In Main Method, Finshed work on thread : {0}",
                System.Threading.Thread.CurrentThread.ManagedThreadId);
            t1.Wait();
            Console.WriteLine("Enter any key");
            Console.ReadLine();
            LongTimeOperation01();
            LongTimeOperation02();
            Console.WriteLine("In Main Method, Finished work thread:{0}", Thread.CurrentThread.ManagedThreadId);*/

            /*Task[] taskArray = new Task[2];
            taskArray[0] = Task.Factory.StartNew(LongTimeOperation01);
            taskArray[1] = Task.Factory.StartNew(LongTimeOperation02);
            //Task.WaitAll(taskArray);
            */
            /*Action<object> action;
            action = LongTimeOperation03;
            object size = 20;
            Task T1 = new Task(action, size);
            T1.Start();
            T1.Wait();*/

            /*Task T1 = new Task(delegate { LongTimeOperation01(); });

            Task T2 = Task.Run(delegate { LongTimeOperation02(); });
            T1.Start();
            T1.Wait();
            T2.Wait();*/

            /*Task t1 =new Task (()=>LongTimeOperation01 ());
            Task t2 = Task.Run(()=>LongTimeOperation02 ());
            Console.WriteLine("Enter any key");
            Console.ReadKey();*/
            Task<int> task1 = Task<int>.Factory.StartNew(() => 1);
            Task<Test> task2 = Task<Test>.Factory.StartNew(() => 
            {
                string s = ".NET";
                double d = 4.0;
                return new Test { Name = s, Number = d };
            });
            Console.WriteLine("task1.result = {0}", task1.Result);
            Console.WriteLine("task2.result = {0}", task2.Result);
            Console.WriteLine("Enter any key");
            Console.ReadKey();
        }
        public static void LongTimeOperation01()
        {
            Console.WriteLine("Even numbers");
            for (int i = 0; i < 10; i++)
            {
                if(i%2==0)
                {
                    Console.WriteLine("Number i = {0}", i);
                }
                Thread.Sleep(1000);
            }
            Console.WriteLine("In Child Method01, Finished work on thread: {0}",
               System.Threading.Thread.CurrentThread.ManagedThreadId);
        }
        public static void LongTimeOperation02()
        {
            Console.WriteLine("Odd numbers");
            for (int i = 0; i < 10; i++)
            {
                if (i % 2 != 0)
                {
                    Console.WriteLine("Number i = {0}", i);
                }
                Thread.Sleep(500);
            }
            Console.WriteLine("In Child Method02, Finished work on thread: {0}",
               System.Threading.Thread.CurrentThread.ManagedThreadId);
        }
        public static void LongTimeOperation03(object size)
        {
            Console.WriteLine("Even numbers at size {0}", size);
            for (int i = 0; i < (int)size; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine("Number i = {0} at size {1}", i, size);
                }
                Thread.Sleep(500);
            }
            Console.WriteLine("In Child Method03, Finished work on thread: {0}",
               System.Threading.Thread.CurrentThread.ManagedThreadId);
        }
        public static void DoLongWork(CancellationToken token)
        {
            for(int i = 0; i < 10; i++)
            {
                Thread.Sleep(500);
                if (token.IsCancellationRequested)
                {
                    Console.WriteLine("Cancellation requeseted at i={0}", i);
                    return;
                }
                else
                {
                    Console.WriteLine("Thread iteration = {0}", i);
                }
            }
            Console.WriteLine("DoLongWork, Finished work on thread : {0}", System.Threading.Thread.CurrentThread.ManagedThreadId);
        }
    }
}
