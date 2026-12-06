namespace flotte
{
    /// Classe mère abstraite pour les opérations liées à un véhicule (Trajet, Carburant, Entretien).
    internal abstract class OperationVehicule : EntiteBase
    {
        public int VehicleId { get; set; }
        public DateTime Date { get; set; }

        public OperationVehicule()
        {
            Date = DateTime.Today;
        }

        public OperationVehicule(int vehicleId, DateTime date)
        {
            this.VehicleId = vehicleId;
            this.Date = date;
        }
    }
}
