using System.Collections.Generic;
using System.Linq;

public class UtilisateurRepository {
    private List<Utilisateur> utilisateurs = new List<Utilisateur>();

    // CREATE
    public void Ajouter(Utilisateur u) {
        utilisateurs.Add(u);
    }

    // READ
    public List<Utilisateur> Lister() {
        return utilisateurs;
    }

    // UPDATE
    public void Modifier(int id, string nouveauNom, string nouvelEmail) {
        var u = utilisateurs.FirstOrDefault(x => x.Id == id);
        if (u != null) {
            u.Nom = nouveauNom;
            u.Email = nouvelEmail;
        }
    }

    // DELETE
    public void Supprimer(int id) {
        utilisateurs.RemoveAll(x => x.Id == id);
    }
}
