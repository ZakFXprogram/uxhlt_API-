namespace MediaTekDocuments.model
{
    /// <summary>
    /// Employé authentifié. Mission 4.
    /// Le mot de passe n'est jamais conservé côté client.
    /// </summary>
    public class Utilisateur
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string IdService { get; set; }
        public string LibelleService { get; set; }

        /// <summary>Service d'affectation (objet pratique).</summary>
        public Service Service => new Service { Id = IdService, LibelleService = LibelleService };

        public override string ToString() => Prenom + " " + Nom + " (" + LibelleService + ")";
    }
}
