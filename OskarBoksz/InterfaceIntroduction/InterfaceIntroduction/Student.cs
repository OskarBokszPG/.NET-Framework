using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceIntroduction
{
    internal class Student: IPerson, IAddress
    {
        public Student() {
            Console.WriteLine("Konstruktor domyślny Student");
        }
        public Student (string firstname, string lastname, DateTime dateOfBirth)
        {
            this.FirstName = firstname;
            this.LastName = lastname;
            this.DateOfBirth = dateOfBirth;
            Console.WriteLine("Konstruktor parametryczyny Student");
        }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }

        public ushort Age()
        {
            ushort age = (ushort)(DateTime.Now.Year - this.DateOfBirth.Year);
            return age;
        }
        public string Street {  get; set; }
        public uint ZipCode { get; set; }
        public string City()
        {
            if (ZipCode == 123456)
            {
                return "Gdansk";
            }
            else
            {
                return "Others";
            }
        }

    }
}
