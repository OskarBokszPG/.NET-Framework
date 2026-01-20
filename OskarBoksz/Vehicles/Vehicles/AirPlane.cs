using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vehicles
{
    class AirPlane: Vehicle
    {
        public void TakeOff()
        {
            Console.WriteLine("Taking off");
        }
        public void Land()
        {
            Console.WriteLine("Landing");
        }
        public double Mass
        {
            get { return base.Mass; }
            set { base.Mass = value; }
        }
        public override void Drive()
        {
            Console.WriteLine("Flying");
        }
    }
}
