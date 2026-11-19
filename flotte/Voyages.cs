using System;
using System.Collections.Generic;
using System.Text;

namespace flotte
{
    internal class Voyages
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public string Driver { get; set; }
        public DateTime Date { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public float StartKm { get; set; }
        public float EndKm { get; set; }
        public float Distance => EndKm - StartKm;

        public Voyages()
        {
        }

        public Voyages(int vehicleId, string driver, DateTime date, string origin, string destination, float startKm, float endKm)
        {
            VehicleId = vehicleId;
            Driver = driver;
            Date = date;
            Origin = origin;
            Destination = destination;
            StartKm = startKm;
            EndKm = endKm;
        }
        public override string ToString()
        {
            return $"#{Id} VehicleId: {VehicleId}, Driver: {Driver}, Date: {Date}, Origin: {Origin}, Destination: {Destination}, StartKm: {StartKm}, EndKm: {EndKm}, Distance: {Distance}";

        }
    }
}
