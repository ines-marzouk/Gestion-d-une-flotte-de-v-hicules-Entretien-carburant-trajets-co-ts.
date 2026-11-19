using System;
using System.Collections.Generic;
using System.Text;

namespace flotte
{
    internal class Carburant
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public DateTime Date { get; set; }
        public float Liters { get; set; }
        public float PrixParLiter { get; set; }
        public float Kilometrage { get; set; }
        public float TotalCost => Liters * PrixParLiter;

        public Carburant()
        {
        }

        public Carburant(int vehicleId, DateTime date, float liters, float prixParLiter, float kilometrage)
        {
            VehicleId = vehicleId;
            Date = date;
            Liters = liters;
            PrixParLiter = prixParLiter;
            Kilometrage = kilometrage;
        }
        public override string ToString()
        {
            return $"#{Id} VehicleId: {VehicleId}, Date: {Date}, Liters: {Liters}, PrixParLiter: {PrixParLiter}, Kilometrage: {Kilometrage}, TotalCost: {TotalCost}";

        }

    }
}
