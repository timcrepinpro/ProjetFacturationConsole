namespace ProjetFacturationConsole.App
{
/* Classe abstraite représentant une personne (client ou entreprise).
 * Sert de modèle pour les classes Client et Entreprise.
 * Ne peut pas être instanciée directement. */
public abstract class Personne
{
    public int id ;
    public string nom ;
    protected string email;
    protected string telephone;
    protected string adresse;
    protected string ville;
    protected string codePostal;

    public int Id => id;
    public string Nom => nom;
    public string GetEmail() => email;
    public string GetTelephone() => telephone;
    public string GetAdresse() => adresse;
    public string GetVille() => ville;
    public string GetCodePostal() => codePostal;

    /* Constructeur qui initialise tous les attributs.
     * Entrée : id, nom, email, telephone, adresse, ville, codePostal */
    public Personne(int id, string nom, string email, string telephone, string adresse, string ville, string codePostal)
    {
        this.id = id;
        this.nom = nom;
        this.email = email;
        this.telephone = telephone;
        this.adresse = adresse;
        this.ville = ville;
        this.codePostal = codePostal;
    }

    /* Méthode abstraite à redéfinir dans les classes filles.
     * Sortie : affiche les infos de la personne */
    public abstract void AfficherInfos();
}
}