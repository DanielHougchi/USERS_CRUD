using System;
using System.Collections.Generic;
using System.Text;
using UtilisateurCRUD.Model;

namespace UtilisateurCRUD.Repository
{
    public interface IUtilisateurRepository
    {
        public void Save(Utilisateur u);
        public IEnumerable<Utilisateur> GetUtilisateurs();
        public void DeleteUtilisateur(long id);
        public void UpdateUtilisateur(Utilisateur u);
        public Utilisateur? GetUserById(long id);
    }
}