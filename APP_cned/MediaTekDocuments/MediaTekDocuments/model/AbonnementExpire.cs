using System;

namespace MediaTekDocuments.model
{
    /// <summary>
    /// Vue applicative d'un abonnement qui se termine prochainement,
    /// utilisée par la fenêtre d'alerte au démarrage.
    /// </summary>
    public class AbonnementExpire
    {
        public string Id { get; set; }
        public DateTime DateCommande { get; set; }
        public double Montant { get; set; }
        public DateTime DateFinAbonnement { get; set; }
        public string IdRevue { get; set; }
        public string Titre { get; set; }
    }
}
