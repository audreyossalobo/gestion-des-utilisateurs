using System;

class Program {
    static void Main(string[] args) {
        var controller = new UtilisateurController();

        while (true) {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("1. Ajouter utilisateur");
            Console.WriteLine("2. Lister utilisateurs");
            Console.WriteLine("3. Modifier utilisateur");
            Console.WriteLine("4. Supprimer utilisateur");
            Console.WriteLine("5. Quitter");
            Console.Write("Choix : ");
            var choix = Console.ReadLine();

            switch (choix) {
                case "1":
                    Console.Write("ID : ");
                    int id = int.Parse(Console.ReadLine());
                    Console.Write("Nom : ");
                    string nom = Console.ReadLine();
                    Console.Write("Email : ");
                    string email = Console.ReadLine();
                    controller.CreerUtilisateur(id, nom, email);
                    break;

                case "2":
                    controller.AfficherUtilisateurs();
                    break;

                case "3":
                    Console.Write("ID à modifier : ");
                    int idMod = int.Parse(Console.ReadLine());
                    Console.Write("Nouveau nom : ");
                    string newNom = Console.ReadLine();
                    Console.Write("Nouvel email : ");
                    string newEmail = Console.ReadLine();
                    controller.MettreAJourUtilisateur(idMod, newNom, newEmail);
                    break;

                case "4":
                    Console.Write("ID à supprimer : ");
                    int idSup = int.Parse(Console.ReadLine());
                    controller.SupprimerUtilisateur(idSup);
                    break;

                case "5":
                    Console.WriteLine("Au revoir !");
                    return;

                default:
                    Console.WriteLine("Choix invalide !");
                    break;
            }
        }
    }
}
