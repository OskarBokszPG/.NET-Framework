using klasy01;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = 5;
            double y = 3.13;
            string name = "Jan Kowalski";

            RotatingMachine machine01; //deklaracja zmiennej typu rotating machine
            // zmienna typu klasy jest nazywana jest obiektem
            // Inicjalizacja obiektu machine01 z uzyciem konstruktora domyslnego
            machine01 = new RotatingMachine(); //Utworzenie obiektu klasy RotatingMachine
            RotatingMachine machine02 = new RotatingMachine(2000, 3000);
            RotatingMachine machine03 = new RotatingMachine(3000, 1500, 250);

            machine01.Pn = 1500;
            double nn = machine01.Pn;
            double torque = machine01.GetTorqe();
            Console.WriteLine("Torque of machine01 =" + torque.ToString("#.##"));
            //
            double rad = RotatingMachine.DegToRad(90);
            Console.WriteLine("90 stopni to " + rad.ToString("#.##") + "radianów");

        }
    }
}
