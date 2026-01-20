using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DictioneryCollection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, string> students = new Dictionary<int, string>();

            students.Add(101, "Ferdek");
            students.Add(102, "Zenek");
            students.Add(103, "Marcelina");

            students[104] = "Filip";
            students[105] = "Karolina";

            foreach(KeyValuePair<int, string> student in students)
            {
                int key = student.Key;
                string name = student.Value;
                Console.WriteLine("ID {0} to {1}", key, name);
            }
            Console.WriteLine("--------------");
            Console.WriteLine(students[103]);
            Console.WriteLine("--------------");
            students.Remove(101);
            foreach (KeyValuePair<int, string> student in students)
            {
                int key = student.Key;
                string name = student.Value;
                Console.WriteLine("ID {0} to {1}", key, name);
            }
        }
    }
}
