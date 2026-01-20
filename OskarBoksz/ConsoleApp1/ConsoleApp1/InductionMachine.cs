using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class InductionMachine
    {
        //fields
        private double _un;
        private double _in;
        //properties
        public double Un { get; set; }
        public double In { get; set; }
        //Constructors
        public InductionMachine()
        {
            _un = 230;
            _in = 10;
            Console.WriteLine("Uruchomił się konstruktor domyślny InductionMachine");
        }
    }
}
