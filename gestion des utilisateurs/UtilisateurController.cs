using System;

public class UtilisateurController {
    private UtilisateurRepository repo = new UtilisateurRepository();

    public void CreerUtilisateur(int id, string nom, string email) {
        var u = new Utilisateur(id, nom, email);
        repo.Ajouter(u);
        Console.WriteLine("Utilisateur ajouté avec succès !");
    }

    public void AfficherUtilisateurs() {
        foreach (var u in repo.Lister()) {
            Console.WriteLine(u);
        }
    }

    public void MettreAJourUtilisateur(int id, string nom, string email) {
        repo.Modifier(id, nom, email);
        Console.WriteLine("Utilisateur modifié !");
    }

    public void SupprimerUtilisateur(int id) {
        repo.Supprimer(id);
        Console.WriteLine("Utilisateur supprimé !");
    }
}
