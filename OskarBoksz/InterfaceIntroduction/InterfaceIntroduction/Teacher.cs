using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceIntroduction
{
    internal class Teacher : ITeacher
    {
        public string Faculty {  get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }

        public ushort Age()
        {
            return (ushort)(DateTime.Now.Year - DateOfBirth.Year);
        }
        public string Street { get; set; }
        public uint ZipCode { get; set; }
        public string City()
        {
            return "Pomorskie";
        }
    }
}
