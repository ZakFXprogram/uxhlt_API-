using System;

namespace MediaTekDocuments.model
{
    /// <summary>
    /// Classe métier Abonnement : commande de revue (nouvel abonnement ou
    /// renouvellement). Hérite de Commande.
    /// </summary>
    public class Abonnement : Commande
    {
        public DateTime DateFinAbonnement { get; set; }
        public string IdRevue { get; set; }

        public Abonnement(string id, DateTime dateCommande, double montant,
            DateTime dateFinAbonnement, string idRevue)
            : base(id, dateCommande, montant)
        {
            this.DateFinAbonnement = dateFinAbonnement;
            this.IdRevue = idRevue;
        }
    }
}
