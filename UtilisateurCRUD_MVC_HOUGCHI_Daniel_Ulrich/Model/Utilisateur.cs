using System;
using System.Collections.Generic;
using System.Text;

namespace UtilisateurCRUD.Model
{
    public class Utilisateur
    {
        private long _id;
        private string _firstname;
        private string _lastname;
        private string _email;

        public long Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string FirstName
        {
            get { return _firstname; }
            set { _firstname = value; }
        }

        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }
        public string LastName
        {
            get { return _lastname; }
            set { _lastname = value; }
        }

        public void ToString()
        {
            Console.WriteLine("ID : " + Id + " Nom Utilisateur : " + _firstname + " Prenom d'utilisateur : " +  _lastname + " Email : "  + _email);
        }

        public override bool Equals(object obj) => obj is Utilisateur u && u.Id == Id;
        public override int GetHashCode() => Id.GetHashCode();
        

    }
}
