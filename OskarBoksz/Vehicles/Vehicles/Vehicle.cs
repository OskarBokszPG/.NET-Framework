using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vehicles
{
    internal class Vehicle
    {
        protected double Mass { get; set; }

        public void StartEngine(string noiseAtStarting)
        {
            Console.WriteLine("Starting engine: {0}", noiseAtStarting);
        }
        public void StopEngine(string noiseAtStopping)
        {
            Console.WriteLine("Stopping engine: {0}", noiseAtStopping);
        }
        public virtual void Drive()
        {
            Console.WriteLine("Default implementation of the Drive method");
        }
    }
}
