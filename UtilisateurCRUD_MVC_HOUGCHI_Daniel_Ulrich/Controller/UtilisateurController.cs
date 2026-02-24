using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UtilisateurCRUD.Model;
using UtilisateurCRUD.Service;

namespace UtilisateurCRUD.Controller
{
    public class UtilisateurController
    {
        private readonly UtilisateurService _utilisateurService;

        public UtilisateurController(UtilisateurService utilisateurService)
        {
            _utilisateurService = utilisateurService;
        }

        public void AfficherUtilisateurs()
        {   
            
            var utilisateurs = _utilisateurService.GetAllUtilisateur();
            if (!utilisateurs.Any())
            {
                Console.WriteLine("Aucun utilisateur trouvé");
            }
            else
            {
                foreach(Utilisateur u  in utilisateurs)
                {
                    u.ToString();
                }
                Console.WriteLine("\nAffichage éffectué avec succès");
            }
        }

        public void CreerUtilisateur(string email, long id, string nom, string prenom)
        {
          
            Utilisateur nouvelUtilisateur = new Utilisateur { Email = email, Id = id, FirstName = nom, LastName = prenom };

            _utilisateurService.create(nouvelUtilisateur);
           
        }

        public void SupprimerUtilisateur(long id)
        {
            
            _utilisateurService.DeleteUtilisateur(id);
            
        }

        public void AfficherUtilisateur(long id)
        {
            
          Utilisateur u =  _utilisateurService.GetUtilisateurById(id);
            u.ToString();
            Console.WriteLine("\nAffichage éffectué avec succès");
        }

        public void ModifierUtilisateur(long id, string email, string nom, string prenom)
        {   
            

            Utilisateur nouvelUtilisateur = new Utilisateur { Email = email, Id = id, FirstName = nom, LastName = prenom };

            _utilisateurService.UpdateUtilisateur(nouvelUtilisateur);

            
        }


    }
}

