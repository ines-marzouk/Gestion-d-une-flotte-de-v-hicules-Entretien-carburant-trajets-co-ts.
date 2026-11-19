using System;
using System.Collections.Generic;
using System.Text;

namespace flotte
{
    internal class Direction
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Manager { get; set; }
        public string Email { get; set; }
        public string Telephone { get; set; }
        public string Address { get; set; }

        public Direction()
        {
        }

        public Direction(int id, string nom, string manager, string email, string telephone, string address)
        {
            Id = id;
            Nom = nom;
            Manager = manager;
            Email = email;
            Telephone = telephone;
            Address = address;
        }

        public override string ToString()
        {
            return $"{Id} {Nom} - responsable : {Manager} - {Email} - {Telephone} - {Address}";
        }
    }
}
