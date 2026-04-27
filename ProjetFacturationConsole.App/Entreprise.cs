namespace ProjetFacturationConsole.App
{
/* Classe représentant une entreprise.
 * Hérite de la classe Personne. */
public class Entreprise : Personne
{
    private string siret;

    /* Retourne le numéro SIRET de l'entreprise.
     * Sortie : string */
    public string GetSiret() => siret;

    /* Constructeur qui initialise une entreprise.
     * Entrée : id, nom, email, telephone, adresse, ville, codePostal, siret */
    public Entreprise(int id, string nom, string email, string telephone, string adresse, string ville, string codePostal, string siret) 
        : base(id, nom, email, telephone, adresse, ville, codePostal)
    {
        this.siret = siret;
    }

    /* Affiche les infos de l'entreprise.
     * Sortie : affiche id - nom - email - telephone - adresse - ville - codePostal - siret */
    public override void AfficherInfos()
    {
    
        Console.WriteLine($"{id} - {nom} - {email} - {telephone} - {adresse} - {ville} - {codePostal} - {siret}");
    }
}
}