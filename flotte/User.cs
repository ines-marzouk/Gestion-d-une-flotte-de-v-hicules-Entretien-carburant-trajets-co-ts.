namespace flotte
{
    internal class User : ContactBase
    {
        public string Prenom { get; set; }
        public string NumPermis { get; set; }

        public User() : base()
        {
            Prenom = "";
            NumPermis = "";
        }

        public User(string nom, string prenom, string email, string telephone, string numPermis)
            : base(nom, email, telephone)
        {
            this.Prenom = prenom;
            this.NumPermis = numPermis;
        }

        public override string ToString()
        {
            return "(" + Id + ") " + Nom + " " + Prenom + " - " + Email + " - " + Telephone + " (permis : " + NumPermis + ")";
        }
    }
}
