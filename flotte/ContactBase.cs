namespace flotte
{
    /// <summary>
    /// Classe mère abstraite regroupant les informations communes de contact (Conducteur, Direction).
    /// </summary>
    internal abstract class ContactBase : EntiteBase
    {
        public string Nom { get; set; }
        public string Email { get; set; }
        public string Telephone { get; set; }

        public ContactBase()
        {
            Nom = "";
            Email = "";
            Telephone = "";
        }

        public ContactBase(string nom, string email, string telephone)
        {
            this.Nom = nom;
            this.Email = email;
            this.Telephone = telephone;
        }
    }
}
