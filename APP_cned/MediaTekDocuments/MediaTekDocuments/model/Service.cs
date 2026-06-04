namespace MediaTekDocuments.model
{
    /// <summary>
    /// Service d'appartenance d'un employé (Administratif, Prêts,
    /// Culture, Administrateur). Mission 4.
    /// </summary>
    public class Service
    {
        public string Id { get; set; }
        public string LibelleService { get; set; }

        public override string ToString() => LibelleService;
    }
}
