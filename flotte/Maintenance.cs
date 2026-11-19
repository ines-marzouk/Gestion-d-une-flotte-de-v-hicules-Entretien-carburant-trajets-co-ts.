using System;
using System.Collections.Generic;
using System.Text;

namespace flotte
{
    internal class Maintenance
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public DateTime Date { get; set; }
        public string Type { get; set; }
        public float Prix { get; set; }
        public float Kilométrage { get; set; }
        public string Notes { get; set; }

        public Maintenance()
        {
        }

        public Maintenance(int vehicleId, DateTime date, string type, float prix, float kilometrage, string notes)
        {
            VehicleId = vehicleId;
            Date = date;
            Type = type;
            Prix = prix;
            Kilométrage = kilometrage;
            Notes = notes;
        }

        public override string ToString()
        {
            return $"#{Id} VehicleId: {VehicleId}, Date: {Date}, Type: {Type}, Prix: {Prix}, Kilométrage: {Kilométrage}, Notes: {Notes}";

        }

    }
}
