public class Utilisateur {
    private int id;
    private String nom;
    private String email;

    public int Id { get; internal set; }
    public string Nom { get; internal set; }
    public string Email { get; internal set; }

    public Utilisateur(int id, String nom, String email) {
        this.id = id;
        this.nom = nom;
        this.email = email;
    }

    // Getters et Setters
    public int getId() { return id; }
    public void setId(int id) { this.id = id; }

    public String getNom() { return nom; }
    public void setNom(String nom) { this.nom = nom; }

    public String getEmail() { return email; }
    public void setEmail(String email) { this.email = email; }

    public override string ToString()
    {
        return "Utilisateur [id=" + id + ", nom=" + nom + ", email=" + email + "]";
    }
}

