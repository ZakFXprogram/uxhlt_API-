namespace MediaTekDocuments.model
{
    /// <summary>
    /// Étape de suivi d'une commande de document (en cours, relancée, livrée, réglée).
    /// </summary>
    public class Suivi
    {
        public string Id { get; }
        public string Libelle { get; }

        public Suivi(string id, string libelle)
        {
            this.Id = id;
            this.Libelle = libelle;
        }

        public override string ToString() => this.Libelle;
    }
}
