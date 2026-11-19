using System;
using System.Collections.Generic;
using System.Text;

namespace flotte
{
    internal class User
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }
        public string Telephone { get; set; }
        public string NumPermis { get; set; }

        public User()
        {
        }

        public User(int id, string nom, string prenom, string email, string telephone, string numPermis)
        {
            Id = id;
            Nom = nom;
            Prenom = prenom;
            Email = email;
            Telephone = telephone;
            NumPermis = numPermis;
        }
        public override string ToString()
        {
            return $"({Id} {Nom} {Prenom} - {Email} - {Telephone} (permis : {NumPermis})";
        }

    }
}
