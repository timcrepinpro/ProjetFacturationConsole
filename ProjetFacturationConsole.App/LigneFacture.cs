namespace ProjetFacturationConsole.App
{
    /* Classe représentant une ligne de facture. */
    public class LigneFacture
    {
        private string description;
        private int quantite;
        private decimal prixUnitaireHT;
        private decimal tauxTVA;

        /* Constructeur qui initialise une ligne de facture.
         * Entrée : description, quantite, prixUnitaireHT, tauxTVA */
        public LigneFacture(string description, int quantite, decimal prixUnitaireHT, decimal tauxTVA)
        {
            this.description = description;
            this.quantite = quantite;
            this.prixUnitaireHT = prixUnitaireHT;
            this.tauxTVA = tauxTVA;
        }

        /* Calcule le total HT (quantité × prix unitaire).
         * Sortie : decimal */
        public decimal CalculerTotalHT()
        {
            return quantite * prixUnitaireHT;
        }

        /* Calcule le montant de la TVA (total HT × taux / 100).
         * Sortie : decimal */
        public decimal CalculerMontantTVA()
        {
            return CalculerTotalHT() * (tauxTVA / 100);
        }

        /* Calcule le total TTC (total HT + TVA).
         * Sortie : decimal */
        public decimal CalculerTotalTTC()
        {
            return CalculerTotalHT() + CalculerMontantTVA();
        }

        /* Retourne une chaîne formatée avec les infos de la ligne.
         * Sortie : string */
        public override string ToString()
        {
            return $"{description} - Qté : {quantite} - PU HT : {prixUnitaireHT} - TVA : {tauxTVA}% - Total HT : {CalculerTotalHT()} - Total TTC : {CalculerTotalTTC()}";
        }
    }
}