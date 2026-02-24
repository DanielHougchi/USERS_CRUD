using System;
using System.Collections.Generic;
using System.Text;
using UtilisateurCRUD.Model;

namespace UtilisateurCRUD.Repository
{
    public class UtilisateurRepositoryImpl : IUtilisateurRepository
    {
        private HashSet<Utilisateur> _utilisateurs = new HashSet<Utilisateur>();
        public void DeleteUtilisateur(long id)
        {
            var utilisateur = GetUserById(id);
            if (utilisateur != null)
            {
                _utilisateurs.Remove(utilisateur);
            }
            else
            {
                Console.WriteLine("Aucun Utilisateur trouvé");
            }
        }

        public Utilisateur? GetUserById(long id)
        {   
            var u = _utilisateurs.FirstOrDefault(u => u.Id == id);
            if(u != null)
            {
                return u; 
            }
            else
            {
                return null;
            }
        }

        public IEnumerable<Utilisateur> GetUtilisateurs()
        {
            return _utilisateurs;
        }

        public void Save(Utilisateur u)
        {
            _utilisateurs.Add(u);
        }

        public void UpdateUtilisateur(Utilisateur u)
        {
            var utilisateur = GetUserById((long)u.Id);
            if(utilisateur != null)
            {
                _utilisateurs.Remove(utilisateur);
                _utilisateurs.Add(u);
            }
            else
            {
                Console.WriteLine("Aucun Utilisateur Trouvé");
            }
        }
    }
}
