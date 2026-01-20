using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinkedListCollection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LinkedList<int> list = new LinkedList<int>();
            foreach (int numer in new int[] { 10, 8, 6, 4, 2, 0 })
            {
                list.AddFirst(numer);
            }
            foreach (int elem in list)
            {
                Console.WriteLine(elem);
            }
            int x = 5;
            var y = 6;

            var qqq = list.First;
            var qqq1 = qqq.Next;
            var qqq2 = qqq.Previous;
            int aaa = qqq.Next.Value;
        }
    }
}
