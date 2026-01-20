using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceIntroduction
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student1 = new Student();
            student1.DateOfBirth = new DateTime(2000, 5, 3);
            student1.FirstName = "Jan";
            student1.LastName = "Kowal";
            Console.WriteLine(student1.Age());

            Student student2 = new Student() 
            {
                DateOfBirth = new DateTime(2002, 3, 2),
                FirstName = "Adriano",
                LastName = "Jokero"
            };
            Console.WriteLine(student2.Age());

            Student student3 = new Student("Piotr", "Kostych", new DateTime(2001, 8, 18));
            Console.WriteLine(student3.Age());

            IPerson person = (IPerson)student1;
            Console.WriteLine("First name of student:" + person.FirstName);
            Console.WriteLine(person.LastName);
            Console.WriteLine(person.DateOfBirth);
            Console.WriteLine(person.Age());

            IAddress address = (IAddress)student1;
            Console.WriteLine(address.Street);
            Console.WriteLine(address.ZipCode);
            Console.WriteLine(address.City());

            person = (IPerson)new Student();

            IAddress adr = (IAddress)new Teacher()
            {
                FirstName = "Wacław",
                LastName = "Brząkała",
                DateOfBirth = new DateTime(1963, 7, 03),
                Street = "Leśna",
                ZipCode = 12345,
                Faculty = "FECE"
            };
        }
    }
}
