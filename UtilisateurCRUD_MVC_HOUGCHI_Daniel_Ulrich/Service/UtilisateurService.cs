using System;
using System.Collections.Generic;
using System.Text;
using UtilisateurCRUD.Model;
using UtilisateurCRUD.Repository;

namespace UtilisateurCRUD.Service
{
    public class UtilisateurService : IUtilisateurService
    {
        private readonly UtilisateurRepositoryImpl _repository;


        public UtilisateurService(UtilisateurRepositoryImpl repository)
        {
            _repository = repository;
        }

        public void create (Utilisateur u)
        {
            try
            {
                _repository.Save(u);
                Console.WriteLine("Utilisateur Ajouté avecc succcès");

            }
            catch (Exception ex) { 
                Console.WriteLine("Erreur lors de la création d'utilisateur : " + ex.Message);
            }
        }

        public Utilisateur? GetUtilisateurById(long id)
        {
            try
            {

                Utilisateur a =   _repository.GetUserById(id);
                return a;
            }
            catch (Exception ex) {
                Console.WriteLine("Erreur lors du la recherche de l'utilisateur " + ex.Message);
                return null;
            }
        }

        public IEnumerable<Utilisateur> GetAllUtilisateur() {
            try
            {
                return _repository.GetUtilisateurs();

            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors du la recupération des utilisateurs " + ex.Message);
                return Enumerable.Empty<Utilisateur>();
            }

        }

        public void UpdateUtilisateur(Utilisateur u)
        {
            try
            {
                _repository.UpdateUtilisateur(u);

            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors du l'update' de l'utilisateur " + ex.Message);
            }
        }

        public void DeleteUtilisateur(long id)
        {
            try
            {
                _repository.DeleteUtilisateur(id);

            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors du la suppresion de l'utilisateur " + ex.Message);
            }
        }
    }
}
