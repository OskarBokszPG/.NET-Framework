using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vehicles
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Attempt to protected element");
            Vehicle vehicle = new AirPlane();
            vehicle.StartEngine("Some kind of starting engine");
            vehicle.StopEngine("Some kind of stopping engine");
            //vehicle.Mass = 1000;

            Console.WriteLine("-------------------");
            Console.WriteLine("Airplane flight");
            AirPlane airplane = new AirPlane();
            airplane.Mass = 200;
            airplane.StartEngine("Contact");
            airplane.TakeOff();
            airplane.Drive();
            airplane.Land();
            airplane.StopEngine("Whirr");

            Console.WriteLine("-------------------");
            Console.WriteLine("Car driving");
            Car car = new Car();
            car.Mass = 1500;
            car.StartEngine("Vroom");
            car.Accelerate();
            car.Drive();
            car.Brake();
            car.StopEngine("Phut phut down");
        }
    }
}
