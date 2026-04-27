using System.Text;

namespace ProjetFacturationConsole.App
{
    /* Classe représentant une facture.
     * Hérite de DocumentCommercial. */
    public class Facture : DocumentCommercial
    {
        private DateTime dateEcheance;
        private string statut;

        /* Constructeur qui crée une facture.
         * La date d'échéance est automatiquement calculée à 30 jours.
         * Entrée : numero, dateEmission, client, entreprise, statut (optionnel) */
        public Facture(string numero, DateTime dateEmission, Client client, Entreprise entreprise, string statut = "Brouillon")
        {
            this.numero = numero;
            this.dateEmission = dateEmission;
            this.client = client;
            this.entreprise = entreprise;
            this.statut = statut;
            this.dateEcheance = dateEmission.AddDays(30);
        }

        /* Affiche la facture complète.
         * Sortie : affiche le texte de la facture */
        public override void AfficherFacture()
        {
            Console.WriteLine(ConstruireTexteFacture());
        }

        /* Construit le texte complet de la facture.
         * Utilise StringBuilder pour construire la chaîne efficacement.
         * Sortie : string */
        public string ConstruireTexteFacture()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("FACTURE");
            sb.AppendLine();
            sb.AppendLine($"Numéro : {numero}");
            sb.AppendLine();
            sb.AppendLine($"Date d'émission : {dateEmission:dd/MM/yyyy}");
            sb.AppendLine();
            sb.AppendLine($"Date d'échéance : {dateEcheance:dd/MM/yyyy}");
            sb.AppendLine();
            sb.AppendLine($"Statut : {statut}");
            sb.AppendLine();
            sb.AppendLine("Entreprise :");
            sb.AppendLine($"{entreprise.Id} - {entreprise.Nom} - {entreprise.GetEmail()} - {entreprise.GetTelephone()} - {entreprise.GetAdresse()} - {entreprise.GetVille()} - {entreprise.GetCodePostal()} - {entreprise.GetSiret()}");
            sb.AppendLine();
            sb.AppendLine("Client :");
            sb.AppendLine($"{client.Id} - {client.Nom} - {client.GetEmail()} - {client.GetTelephone()} - {client.GetAdresse()} - {client.GetVille()} - {client.GetCodePostal()} - {client.GetDateInscription():dd/MM/yyyy}");
            sb.AppendLine();
            sb.AppendLine("Lignes :");
            int i = 1;
            foreach (var ligne in lignes)
            {
                sb.AppendLine($"{i}. {ligne.ToString()}");
                i++;
            }

            sb.AppendLine();
            sb.AppendLine($"Total HT : {CalculerTotalHT()}");
            sb.AppendLine();
            sb.AppendLine($"Total TVA : {CalculerTotalTVA()}");
            sb.AppendLine();
            sb.AppendLine($"Total TTC : {CalculerTotalTTC()}");

            return sb.ToString();
        }
    }
}