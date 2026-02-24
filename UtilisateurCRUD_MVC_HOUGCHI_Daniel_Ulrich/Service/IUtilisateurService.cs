using System;
using System.Collections.Generic;
using System.Text;
using UtilisateurCRUD.Model;

namespace UtilisateurCRUD.Service
{
    public interface IUtilisateurService
    {
        public void create(Utilisateur u);
        public Utilisateur? GetUtilisateurById(long id);
        public IEnumerable<Utilisateur> GetAllUtilisateur();
        public void UpdateUtilisateur(Utilisateur u);
        public void DeleteUtilisateur(long id);
    }
}
