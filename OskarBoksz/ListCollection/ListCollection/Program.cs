using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListCollection
{
        class Student
        {
            public string Name { get; set; }
            public int Id { get; set; }
            public Student()
            {
                this.Name = "Franek";
                this.Id = Id;
            }
            public Student (string imie, int id)
            {
                this.Name = imie;
                this.Id = id;
            }
        class Program
        {
            static void Main(string[] args)
            {
                List<Student> list1 = new List<Student>();
                Student[] students = new Student[10];

                Student student01 = new Student("Antoni", 101);
                list1.Add(student01);
                list1.Add(new Student("Ryszard", 102));
                list1.Add(new Student("Marian", 103));
                list1.Add(new Student("Ferdynand", 104));
                list1.Add(new Student("Arnold", 105));

                List<int> list2 = new List<int>();
                foreach (int numer in new int[] {10,9,8,7,6,5,4,3,2,1,0})
                {
                    list2.Add(numer);
                }

                Console.WriteLine("Original List collection");
                foreach (int number in list2)
                {
                    Console.WriteLine(number);
                }

                Console.WriteLine("Zastosowanie indeksacji do pobierania elementu");
                for (int i=0; i<list2.Count; i++)
                {
                    Console.WriteLine(list2[i]);
                }

                Console.WriteLine("----------------------------------");
                list2.Insert(2, -1);
                Console.WriteLine("List collection after inserting item -1 at index 2");

                foreach(int number in list2)
                {
                    Console.WriteLine(number);
                }
                list2.Remove(7);
                list2.RemoveAt(0);
                Console.WriteLine("List collection after removing item with the value 7 at index 0");
                foreach(int number in list2)
                {
                    Console.WriteLine(number);
                }
                Console.WriteLine("----------------------------------");
                bool ifExists = list2.Exists(aaa => (aaa == 5));
                Console.WriteLine(ifExists);
                list2.Sort();
                Console.WriteLine("Sorted List Collection");
                foreach (int number in list2)
                {
                    Console.WriteLine(number);
                }
            }
        }
    }
}
