using System;

namespace MediaTekDocuments.model
{
    /// <summary>
    /// Classe métier Commande : tête de commande (livre/dvd ou abonnement).
    /// </summary>
    public class Commande
    {
        public string Id { get; set; }
        public DateTime DateCommande { get; set; }
        public double Montant { get; set; }

        public Commande(string id, DateTime dateCommande, double montant)
        {
            this.Id = id;
            this.DateCommande = dateCommande;
            this.Montant = montant;
        }
    }
}
