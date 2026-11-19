using System;
using System.Collections.Generic;
using System.Text;

namespace flotte
{
    internal class Vehicle
    {
        public int Id { get; set; }
        public string Matricule { get; set; }
        public string Marque { get; set; }
        public string Modele { get; set; }
        public double Kilométrage { get; set; }
        public double NextServiceKm { get; set; }

        public Vehicle()
        {
        }

        public Vehicle(string matricule, string marque, string modele, double kilometrage, double nextServiceKm)
        {
            Matricule = matricule;
            Marque = marque;
            Modele = modele;
            Kilométrage = kilometrage;
            NextServiceKm = nextServiceKm;
        }

        public override string ToString() =>
            $"#{Id} {Matricule} - {Marque} {Modele} - {Kilométrage} km";
    }
}
