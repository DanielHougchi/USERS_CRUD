
using UtilisateurCRUD.Controller;
using UtilisateurCRUD.Repository;
using UtilisateurCRUD.Service;

UtilisateurRepositoryImpl repo = new UtilisateurRepositoryImpl();
UtilisateurService service = new UtilisateurService(repo);
UtilisateurController controller = new UtilisateurController(service);
long id; string nom; string prenom; string email;


bool continuer = true;
while (continuer){
    PointEntree();
    Console.WriteLine("\n Voulez Vous Arrêter ? Entrez 'Non' Pour arrêter");
    string choix = Console.ReadLine();  
    if(choix == "Non")
    {
        continuer = false;
    }
}

void PointEntree()
{
    Console.WriteLine("\n\nQuelle Opération souhaiter vous faire ? : \n 1 : Ajout d'utilisateur  \n 2 : Suppression d'utilisateur  \n 3 : Modification d'utilisateur  \n 4 : Affichage des utilisateurs \n 5 : Affichage d'un utilisateur \n\n");
    string choix = Console.ReadLine();
    switch (choix)
    {
        case "1":
            Console.WriteLine("Processus de Création de l'utilisateur : \n\n");

            Console.WriteLine("Entrez l'ID de l'utilisateur : ");
            id = long.Parse(Console.ReadLine());
            Console.WriteLine("Entrez le nom de l'utilisateur : ");
            nom = Console.ReadLine();
            Console.WriteLine("Entrez le prénom de l'utilisateur : ");
            prenom = Console.ReadLine();
            Console.WriteLine("Entrez l'email de l'utilisateur : ");
            email = Console.ReadLine();
            controller.CreerUtilisateur(email, id, nom , prenom);
            Console.WriteLine("\nCréation éffectué avec succès");
            break;
        case "2":
            Console.WriteLine("Processus de Suppression de L'utilisateur : \n\n");

            Console.WriteLine("Entrez L'Identifiant de l'utilisateur");
             id = long.Parse(Console.ReadLine());
            controller.SupprimerUtilisateur(id);
            Console.WriteLine("\nSuppression éffectué avec succès");
            break;
        case "3":
            Console.WriteLine("Processus de Modification de l'utilisateur : \n\n");

            Console.WriteLine("Entrez l'ID de l'utilisateur : ");
            id = long.Parse(Console.ReadLine());
            Console.WriteLine("Entrez le nouveau nom de l'utilisateur : ");
            nom = Console.ReadLine();
            Console.WriteLine("Entrez le nouveau prénom de l'utilisateur : ");
            prenom = Console.ReadLine();
            Console.WriteLine("Entrez le nouvel email de l'utilisateur : ");
            email = Console.ReadLine();
            controller.ModifierUtilisateur(id, email, nom, prenom);
            Console.WriteLine("\nModification éffectué avec succès");
            break;
        case "4":
            Console.WriteLine("Processus d'Affichage des Utilisateurs");

            controller.AfficherUtilisateurs();
            break;
        case "5":
            Console.WriteLine("Processus D'affichage de L'utilisateur : \n\n");

            Console.WriteLine("Entrez L'Identifiant de l'utilisateur");
            id = long.Parse(Console.ReadLine());
            controller.AfficherUtilisateur(id);
            break;
        default:
            Console.WriteLine("Choix invalide");
            break;
    }
}