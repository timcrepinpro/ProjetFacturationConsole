using System.Text.Json;
using System.IO;
using System.Linq;

namespace ProjetFacturationConsole.App
{
/* Classe principale qui gère toute l'application de facturation.
 * Coordonne toutes les opérations. */
    public class GestionFacturation
    {
        private List<Client> clients = new List<Client>();
        private List<Entreprise> entreprises = new List<Entreprise>();
        private Dictionary<int, Client> dictionnaireClients = new Dictionary<int, Client>();
        private Dictionary<int, Entreprise> dictionnaireEntreprises = new Dictionary<int, Entreprise>();

        /* Importe les clients depuis clients.csv et génère clients.json.
         * Sortie : message de confirmation */
        public void ImporterClientsDepuisCsv()
        {
            try 
            {
                string[] lignes = File.ReadAllLines("clients.csv");
                using System.Text.Json;
                using System.IO;
                using System.Linq;

                namespace ProjetFacturationConsole.App
                {
                    /* Classe principale qui gère toute l'application de facturation.
                     * Coordonne toutes les opérations. */
                    public class GestionFacturation
                    {
                        private List<Client> clients = new List<Client>();
                        private List<Entreprise> entreprises = new List<Entreprise>();
                        private Dictionary<int, Client> dictionnaireClients = new Dictionary<int, Client>();
                        private Dictionary<int, Entreprise> dictionnaireEntreprises = new Dictionary<int, Entreprise>();

                        /* Importe les clients depuis clients.csv et génère clients.json.
                         * Sortie : message de confirmation */
                        public void ImporterClientsDepuisCsv()
                        {
                            try 
                            {
                                string[] lignes = File.ReadAllLines("clients.csv");
                                foreach (string ligne in lignes.Skip(1))
                                {
                                    string[] colonnes = ligne.Split(';');
                                    int id = int.Parse(colonnes[0]);
                                    DateTime dateInsc = DateTime.Parse(colonnes[7]);

                                    if (dateInsc > DateTime.Now) 
                                        throw new Exception($"Client {id} : La date d'inscription ne peut pas être dans le futur.");

                                    Client c = new Client(id, colonnes[1], colonnes[2], colonnes[3], colonnes[4], colonnes[5], colonnes[6], dateInsc);
                                    clients.Add(c);
                                    dictionnaireClients[id] = c;
                                }
                            
                
                                string json = JsonSerializer.Serialize(clients);
                                File.WriteAllText("clients.json", json);
                                Console.WriteLine("Clients importés et clients.json généré.");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Erreur lors de l'import client : {ex.Message}"); 
                            }
                        
                        }

                        /* Importe les entreprises depuis entreprises.csv et génère entreprises.json.
                         * Sortie : message de confirmation */
                        public void ImporterEntreprisesDepuisCsv()
                        {
                            try 
                            {
                                string[] lignes = File.ReadAllLines("entreprises.csv");
                                foreach (string ligne in lignes.Skip(1))
                                {
                                    string[] colonnes = ligne.Split(';');
                                    int id = int.Parse(colonnes[0]);

                                    Entreprise e = new Entreprise(id, colonnes[1], colonnes[2], colonnes[3], colonnes[4], colonnes[5], colonnes[6], colonnes[7]);
                                    entreprises.Add(e);
                                    dictionnaireEntreprises[id] = e;
                                }

                                string json = JsonSerializer.Serialize(entreprises);
                                File.WriteAllText("entreprises.json", json); 
                                Console.WriteLine("Entreprises importées et entreprises.json généré.");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Erreur lors de l'import entreprise : {ex.Message}");
                            }
                        
                        }

                        /* Charge les clients depuis clients.json.
                         * Sortie : message de confirmation */
                        public void ChargerClientsDepuisJson()
                        {
                            if (File.Exists("clients.json"))
                            {
                                string json = File.ReadAllText("clients.json");
                                clients = JsonSerializer.Deserialize<List<Client>>(json) ?? new List<Client>();
                                dictionnaireClients = clients.ToDictionary(c => GetId(c), c => c);
                                Console.WriteLine("Clients chargés depuis JSON.");
                            }
                        }

                        /* Charge les entreprises depuis entreprises.json.
                     * Sortie : message de confirmation */
                        public void ChargerEntreprisesDepuisJson()
                        {
                            if (File.Exists("entreprises.json"))
                            {
                                string json = File.ReadAllText("entreprises.json");
                                entreprises = JsonSerializer.Deserialize<List<Entreprise>>(json) ?? new List<Entreprise>();
                                dictionnaireEntreprises = entreprises.ToDictionary(e => GetId(e), e => e);
                                Console.WriteLine("Entreprises chargées depuis JSON.");
                            }
                        }
                    }

                    // ...autres méthodes de GestionFacturation...
                }
            }
         * Sortie : affiche id - nom */
        public void AfficherEntreprises()
        {
           if (entreprises.Count == 0) ChargerEntreprisesDepuisJson();

            Console.WriteLine("\n--- LISTE DES ENTREPRISES ---");
            foreach (var ent in entreprises)
            {
                Console.WriteLine($"{GetId(ent)} - {GetNom(ent)}");
            }
        }
    }

        /* Affiche le carnet de contacts (clients + entreprises).
         * Charge automatiquement les données si nécessaire.
         * Sortie : affiche toutes les infos */
        public void AfficherCarnetContacts()
        {
            if (clients.Count == 0) ChargerClientsDepuisJson();
            if (entreprises.Count == 0) ChargerEntreprisesDepuisJson();

            List<Personne> contacts = new List<Personne>();
            foreach (var client in clients) contacts.Add(client);
            foreach (var ent in entreprises) contacts.Add(ent);

            Console.WriteLine("\n--- CARNET DE CONTACTS ---");
            foreach (var personne in contacts)
            {
                personne.AfficherInfos();
            }
        }
    

        /* Crée une nouvelle facture en mode interactif.
         * Demande de sélectionner entreprise, client, et entrer les lignes.
         * Sortie : affiche la facture et génère le fichier texte */
        public void CreerFacture()
        {
            try
            {
                if (clients.Count == 0) ChargerClientsDepuisJson();
                if (entreprises.Count == 0) ChargerEntreprisesDepuisJson();
        
                Console.WriteLine("\n--- CRÉATION D'UNE NOUVELLE FACTURE ---");

                AfficherEntreprises();
                Console.Write("Entrez l'ID de l'entreprise émettrice : ");
                int idEnt = int.Parse(Console.ReadLine());
                if (!dictionnaireEntreprises.ContainsKey(idEnt)) throw new Exception("Entreprise introuvable.");
                Entreprise ent = dictionnaireEntreprises[idEnt];

                AfficherClients();
                Console.Write("Entrez l'ID du client : ");
                int idCli = int.Parse(Console.ReadLine());
                if (!dictionnaireClients.ContainsKey(idCli)) throw new Exception("Client introuvable.");
                Client cli = dictionnaireClients[idCli];

                Console.Write("Numéro de facture (ex: F2026-001) : ");
                string num = Console.ReadLine();

                Console.Write("Date d'émission (jj/mm/aaaa) : ");
                DateTime dateEmis = DateTime.Parse(Console.ReadLine());

                Facture nouvelleFacture = new Facture(num, dateEmis, cli, ent);

                bool continuer = true;
                while (continuer)
                {
                   Console.WriteLine("\nAjout d'une ligne de frais :");
                   Console.Write("Description : ");
                   string desc = Console.ReadLine();

                    Console.Write("Quantité (ex: 2) : ");
                    int qte = int.Parse(Console.ReadLine());
                    if (qte <= 0) throw new Exception("La quantité doit être supérieure à 0.");

                    Console.Write("Prix Unitaire HT (ex: 150,50) : ");
                    decimal pu = decimal.Parse(Console.ReadLine());
                    if (pu <= 0) throw new Exception("Le prix doit être supérieur à 0.");

                    Console.Write("Taux TVA en % (ex: 20) : ");
                    decimal tva = decimal.Parse(Console.ReadLine());

                    nouvelleFacture.AjouterLigne(new LigneFacture(desc, qte, pu, tva));

                    Console.Write("Voulez-vous ajouter une autre ligne ? (oui/non) : ");
                    string reponse = Console.ReadLine();
                    continuer = reponse?.ToLower() == "oui";
                }

                Console.WriteLine();
                nouvelleFacture.AfficherFacture();

                Console.Write("Confirmer la génération du fichier texte ? (oui/non) : ");
                if (Console.ReadLine()?.ToLower() == "oui")
                {
                    GenererFichierTexteFacture(nouvelleFacture);
                }
            
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur : {ex.Message}");
            }
        }

        /* Génère un fichier texte contenant la facture.
         * Entrée : facture (Facture)
         * Sortie : fichier facture_NUMERO.txt */
        public void GenererFichierTexteFacture(Facture f)
        {
            string nomFichier = $"facture_{f.Numero}.txt";
            File.WriteAllText(nomFichier, f.ConstruireTexteFacture());
            Console.WriteLine($"Fichier {nomFichier} généré avec succès !");
        }   

        /* Méthode utilitaire pour récupérer l'ID d'un objet Personne.
         * Entrée : p (Personne)
         * Sortie : int */
        private int GetId(Personne p) => (int)p.GetType().GetField("id", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(p);

        /* Méthode utilitaire pour récupérer le nom d'un objet Personne.
         * Entrée : p (Personne)
         * Sortie : string */
        private string GetNom(Personne p) => (string)p.GetType().GetField("nom", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(p);

        /* Affiche le menu principal et boucle jusqu'à quitter.
         * Sortie : menu interactif */
        public void AfficherMenu()
        {
            bool continuer = true;

            while (continuer)
            {
                Console.WriteLine();
                Console.WriteLine("1 - Importer les clients depuis le CSV");
                Console.WriteLine("2 - Importer les entreprises depuis le CSV");
                Console.WriteLine("3 - Afficher les clients");
                Console.WriteLine("4 - Afficher les entreprises");
                Console.WriteLine("5 - Créer une facture");
                Console.WriteLine("6 - Afficher le carnet de contacts");
                Console.WriteLine("0 - Quitter");
                Console.WriteLine();
                Console.Write("Votre choix : ");

                string choix = Console.ReadLine();

                switch (choix)
                {
                    case "1": ImporterClientsDepuisCsv(); break;
                    case "2": ImporterEntreprisesDepuisCsv(); break;
                    case "3": AfficherClients(); break;
                    case "4": AfficherEntreprises(); break;
                    case "5": CreerFacture(); break;
                    case "6": AfficherCarnetContacts(); break;
                    case "0": continuer = false; Console.WriteLine("Au revoir !"); break;
                    default: Console.WriteLine("Choix invalide."); break;
                }

                    if (continuer) Console.WriteLine();
                }
            }
    
    }



}