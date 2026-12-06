namespace flotte
{
    internal class Direction : ContactBase
    {
        public string Manager { get; set; }
        public string Address { get; set; }

        public Direction() : base()
        {
            Manager = "";
            Address = "";
        }

        public Direction(string nom, string manager, string email, string telephone, string address)
            : base(nom, email, telephone)
        {
            this.Manager = manager;
            this.Address = address;
        }

        public override string ToString()
        {
            return Id + " " + Nom + " - responsable : " + Manager + " - " + Email + " - " + Telephone + " - " + Address;
        }
    }
}
