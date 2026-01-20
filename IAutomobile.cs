using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refernces_Hill_Adam
{
    internal interface IAutomobile
    {
        /// <summary>
        /// Gets the current speed of the vehicle. 
        /// This property is read-only and must be set via the constructor.
        /// </summary>
        public double Speed  { get; }

        /// <summary>
        /// Gets the number of wheels on the vehicle. 
        /// This property is read-only and must be set via the constructor.
        /// </summary>
        public int Wheels { get; }

        /// <summary>
        /// Gets the unique license plate identifier. 
        /// This property is read-only and must be set via the constructor.
        /// </summary>
        public string LicensePlate { get; }

        /// <summary>
        /// When implemented in a derived class, displays or returns a 
        /// string representation of the vehicle's properties.
        /// </summary>
        public void Stringify();
    }
}
