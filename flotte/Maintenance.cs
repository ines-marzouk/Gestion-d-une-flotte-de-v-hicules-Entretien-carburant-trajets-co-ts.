namespace flotte
{
    internal class Maintenance : OperationVehicule, ICout
    {
        public string Type { get; set; }
        public float Prix { get; set; }
        public float Kilométrage { get; set; }
        public string Notes { get; set; }

        public Maintenance() : base()
        {
            Type = "";
            Notes = "";
        }

        public Maintenance(int vehicleId, DateTime date, string type, float prix, float kilometrage, string notes)
            : base(vehicleId, date)
        {
            this.Type = type;
            this.Prix = prix;
            this.Kilométrage = kilometrage;
            this.Notes = notes;
        }

        // Implémentation de l'interface ICout
        public float CalculerCout()
        {
            return Prix;
        }

        public override string ToString()
        {
            return "#" + Id + " Véhicule:" + VehicleId + " - " + Date.ToShortDateString() + " - " + Type + " - " + Prix + " DT - " + Kilométrage + " km";
        }
    }
}
