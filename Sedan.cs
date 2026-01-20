using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refernces_Hill_Adam
{
    class Sedan : IAutomobile
    {
        /// <summary>
        /// Gets the current speed of the vehicle in miles per hour (or your preferred unit).
        /// </summary>
        public double Speed  {get; private set; }

        /// <summary>
        /// Gets the number of wheels the vehicle has.
        /// </summary>
        public int Wheels {get; private set; }

        /// <summary>
        /// Gets the license plate identifier string for the vehicle.
        /// </summary>
        public string LicensePlate {get; private set; }

        public Sedan(double speed)
        {
            Wheels = 4;
            Speed = speed;
            LicensePlate = "GCTC-06";
        }

        public void Stringify()
        {
            Console.WriteLine($"The Sedan is traveling at a speed of {Speed} on {Wheels} wheels, with a License Plate # of {LicensePlate}.");

        }

        // Gets the increase speed up to 5
        public void IncreaseSpeed()
        {
            Speed += 5;
        }

        // Gets an decrease speed of -5
        public void DecreaseSpeed() 
        {
            Speed -= 5;
        }
    }   
}
