namespace ProjetFacturationConsole.App
{
/* Classe représentant un client.
 * Hérite de la classe Personne. */
public class Client : Personne
{
    private DateTime dateInscription;

    /* Retourne la date d'inscription du client.
     * Sortie : DateTime */
    public DateTime GetDateInscription() => dateInscription;

    /* Constructeur qui initialise un client.
     * Entrée : id, nom, email, telephone, adresse, ville, codePostal, dateInscription */
    public Client(int id, string nom, string email, string telephone, string adresse, string ville, string codePostal, DateTime dateInscription) 
        : base(id, nom, email, telephone, adresse, ville, codePostal)
    {
        this.dateInscription = dateInscription;
    }

    /* Affiche les infos du client.
     * Sortie : affiche id - nom - email - telephone - adresse - ville - codePostal - dateInscription */
    public override void AfficherInfos()
    {
        Console.WriteLine($"{id} - {nom} - {email} - {telephone} - {adresse} - {ville} - {codePostal} - {dateInscription:dd/MM/yyyy}");
    }
}
}