namespace flotte
{
    internal class Vehicle : EntiteBase
    {
        public string Matricule { get; set; }
        public string Marque { get; set; }
        public string Modele { get; set; }
        public double Kilométrage { get; set; }
        public double NextServiceKm { get; set; }

        public Vehicle()
        {
            Matricule = "";
            Marque = "";
            Modele = "";
        }

        public Vehicle(string matricule, string marque, string modele, double kilometrage, double nextServiceKm)
        {
            this.Matricule = matricule;
            this.Marque = marque;
            this.Modele = modele;
            this.Kilométrage = kilometrage;
            this.NextServiceKm = nextServiceKm;
        }

        public override string ToString()
        {
            return "#" + Id + " " + Matricule + " - " + Marque + " " + Modele + " - " + Kilométrage + " km";
        }
    }
}
