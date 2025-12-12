using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class Vehicle
    {
        public string FuelType { get; set; }
        public string DriveType { get; set; }
        public bool AirConditioned { get; set; }
        public string TransmissionType { get; set; }
        public string VehicleCategory { get; set; }
        public int MaxPax { get; set; }
        public int Doors { get; set; }
        public string Image { get; set; }
        public string Model { get; set; }
        public double NormalLuggage { get; set; }
    }
}
