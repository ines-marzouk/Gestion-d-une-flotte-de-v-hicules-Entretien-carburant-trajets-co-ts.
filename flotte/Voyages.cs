namespace flotte
{
    internal class Voyages : OperationVehicule
    {
        public string Driver { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public float StartKm { get; set; }
        public float EndKm { get; set; }

        // Propriété calculée en lecture seule (comme dans le cours)
        public float Distance
        {
            get { return EndKm - StartKm; }
        }

        public Voyages() : base()
        {
            Driver = "";
            Origin = "";
            Destination = "";
        }

        public Voyages(int vehicleId, string driver, DateTime date, string origin, string destination, float startKm, float endKm)
            : base(vehicleId, date)
        {
            this.Driver = driver;
            this.Origin = origin;
            this.Destination = destination;
            this.StartKm = startKm;
            this.EndKm = endKm;
        }

        public override string ToString()
        {
            return "#" + Id + " Véhicule:" + VehicleId + " - " + Driver + " - " + Date.ToShortDateString() + " - " + Origin + " -> " + Destination + " (" + Distance + " km)";
        }
    }
}
