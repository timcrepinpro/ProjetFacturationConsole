using Microsoft.VisualStudio.TestTools.UnitTesting;
using ProjetFacturationConsole.App;

namespace ProjetFacturationConsole.Tests;

/* Tests unitaires pour vérifier les calculs de facturation. */
[TestClass]
public class FacturationTests
{
    /* Test : calculs d'une ligne de facture.
     * Entrée : ligne avec qté=2, prix=100, tva=20%
     * Sortie : HT=200, TVA=40, TTC=240 */
    [TestMethod]
    public void TestCalculLigneFacture()
    {
        var ligne = new LigneFacture("Test", 2, 100m, 20m);

        Assert.AreEqual(200m, ligne.CalculerTotalHT());
        Assert.AreEqual(40m, ligne.CalculerMontantTVA());
        Assert.AreEqual(240m, ligne.CalculerTotalTTC());
    }

    /* Test : total TTC d'une facture avec plusieurs lignes.
     * Entrée : 2 lignes (300€ HT + 80€ HT)
     * Sortie : HT=380, TVA=68, TTC=448 */
    [TestMethod]
    public void TestTotalTTC_FacturePlusieursLignes()
    {
        var client = new Client(1, "Test Client", "test@mail.fr", "0600000000", "1 rue Test", "Ville", "80000", DateTime.Now.AddDays(-30));
        var entreprise = new Entreprise(1, "Test Entreprise", "entreprise@test.fr", "0100000000", "1 avenue Entreprise", "Ville", "80000", "12345678900011");
        
        var facture = new Facture("F2026-001", DateTime.Now, client, entreprise);
        
        /* Ligne 1: 2 × 150 = 300 HT, TVA 20% = 60, TTC = 360 */
        facture.AjouterLigne(new LigneFacture("Développement module connexion", 2, 150m, 20m));
        /* Ligne 2: 1 × 80 = 80 HT, TVA 10% = 8, TTC = 88 */
        facture.AjouterLigne(new LigneFacture("Maintenance corrective", 1, 80m, 10m));
        
        decimal totalHT = facture.CalculerTotalHT();
        decimal totalTVA = facture.CalculerTotalTVA();
        decimal totalTTC = facture.CalculerTotalTTC();
        
        Assert.AreEqual(380m, totalHT, "Le total HT doit être 380");
        Assert.AreEqual(68m, totalTVA, "Le total TVA doit être 68");
        Assert.AreEqual(448m, totalTTC, "Le total TTC doit être 448");
    }
}