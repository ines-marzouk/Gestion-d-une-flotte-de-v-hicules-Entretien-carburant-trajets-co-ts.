using System;
using System.Collections.Generic;
using System.Text;

namespace flotte
{
    internal class Data
    {
        public List<Vehicle> Vehicles { get; set; } = new();
        public List<Maintenance> Maintenances { get; set; } = new();
        public List<Carburant> Carburant { get; set; } = new();
        public List<Voyages> Voyages { get; set; } = new();
    }
    
}
