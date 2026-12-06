namespace flotte
{
    internal class Carburant : OperationVehicule, ICout
    {
        public float Liters { get; set; }
        public float PrixParLiter { get; set; }
        public float Kilometrage { get; set; }

        // Propriété calculée en lecture seule
        public float TotalCost
        {
            get { return Liters * PrixParLiter; }
        }

        public Carburant() : base()
        {
        }

        public Carburant(int vehicleId, DateTime date, float liters, float prixParLiter, float kilometrage)
            : base(vehicleId, date)
        {
            this.Liters = liters;
            this.PrixParLiter = prixParLiter;
            this.Kilometrage = kilometrage;
        }

        // Implémentation de l'interface ICout
        public float CalculerCout()
        {
            return TotalCost;
        }

        public override string ToString()
        {
            return "#" + Id + " Véhicule:" + VehicleId + ", Date: " + Date.ToShortDateString() + ", Litres: " + Liters + ", Prix/L: " + PrixParLiter + ", Km: " + Kilometrage + ", Coût: " + TotalCost;
        }
    }
}
