namespace ProjetFacturationConsole.App
{
    /* Classe abstraite pour les documents commerciaux (facture, devis).
     * Contient les éléments communs à tous les documents. */
    public abstract class DocumentCommercial
    {
        protected string numero;
        protected DateTime dateEmission;
        protected Client client;
        protected Entreprise entreprise;
        protected List<LigneFacture> lignes = new List<LigneFacture>();

        public string Numero => numero;

        /* Ajoute une ligne à la liste des lignes.
         * Entrée : ligne (LigneFacture) */
        public void AjouterLigne(LigneFacture ligne)
        {
            lignes.Add(ligne);
        }

        /* Calcule le total HT de toutes les lignes.
         * Sortie : decimal */
        public decimal CalculerTotalHT()
        {
            decimal total = 0;
            foreach (var ligne in lignes) total += ligne.CalculerTotalHT();
            return total;
        }

        /* Calcule le total TVA de toutes les lignes.
         * Sortie : decimal */
        public decimal CalculerTotalTVA()
        {
            decimal total = 0;
            foreach (var ligne in lignes) total += ligne.CalculerMontantTVA();
            return total;
        }

        /* Calcule le total TTC de toutes les lignes.
         * Sortie : decimal */
        public decimal CalculerTotalTTC()
        {
            decimal total = 0;
            foreach (var ligne in lignes) total += ligne.CalculerTotalTTC();
            return total;
        }

        /* Méthode abstraite à redéfinir dans les classes filles.
         * Sortie : affiche le document */
        public abstract void AfficherFacture();
    }
}