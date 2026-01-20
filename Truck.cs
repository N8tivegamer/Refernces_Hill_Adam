using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refernces_Hill_Adam
{
    class Truck : IAutomobile
    {
        /// <summary>
        /// Gets or sets the current speed of the vehicle in appropriate units (e.g., mph, km/h).
        /// </summary>
        public double Speed {get; private set; }

        /// <summary>
        /// Gets or sets the number of wheels the vehicle has.
        /// </summary>
        public int Wheels {get; private set; }

        /// <summary>
        /// Gets or sets the vehicle's license plate identifier.
        /// </summary>
        public string LicensePlate {get; private set; }

        /// <summary>
        /// Gets the vehicle's weight. This property is read-only from outside the class.
        /// </summary>
        // The set accessor is private or omitted, making this property immutable once set within the class constructor or methods.
        public double Weight { get; }

        public Truck(double speedParam, double weightParam, string licenseNum)
        {
            Speed = speedParam;
             Weight = weightParam;
            LicensePlate = licenseNum;


            // Determine the number of wheels based on the truck's weight threshold
            if (Weight < 400)
            {
                Wheels = 8;
            }
            else
            {
                Wheels = 12;
            }
        }

     
        public void Stringify()
        {
            Console.WriteLine($"The Truck is traveling at a speed of {Speed} on {Wheels} Wheels, with a License Plate # of {LicensePlate}!");
        }

        /// <summary>
        /// Increases the current speed of the truck by 5 units.
        /// </summary>
        public void IncreaseSpeed()
        {
            Speed += 5;
        }

        /// <summary>
        /// Decreases the current speed of the truck by 5 units.
        /// </summary>
        public void DecreaseSpeed()
        {
            Speed -= 5;
        }
    }
}
