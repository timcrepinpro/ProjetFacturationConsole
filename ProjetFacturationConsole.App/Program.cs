namespace ProjetFacturationConsole.App
{
/* Point d'entrée de l'application.
 * Première méthode exécutée au lancement du programme. */
class Program
{
    /* Méthode principale du programme.
     * Entrée : args (arguments ligne de commande) */
    static void Main(string[] args)
    {
        // Créer un objet GestionFacturation
        GestionFacturation gestion = new GestionFacturation();
        
        // Charger les données JSON au démarrage
        gestion.ChargerClientsDepuisJson();
        gestion.ChargerEntreprisesDepuisJson();

        // Lancer le menu
        gestion.AfficherMenu();
    }
}
}