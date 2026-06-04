using System;
using System.Collections.Generic;
using MediaTekDocuments.model;
using MediaTekDocuments.dal;

namespace MediaTekDocuments.controller
{
    /// <summary>
    /// Contrôleur lié à FrmMediatek
    /// </summary>
    class FrmMediatekController
    {
        /// <summary>
        /// Objet d'accès aux données
        /// </summary>
        private readonly Access access;

        /// <summary>
        /// Récupération de l'instance unique d'accès aux données
        /// </summary>
        public FrmMediatekController()
        {
            access = Access.GetInstance();
        }

        /// <summary>
        /// getter sur la liste des genres
        /// </summary>
        /// <returns>Liste d'objets Genre</returns>
        public List<Categorie> GetAllGenres()
        {
            return access.GetAllGenres();
        }

        /// <summary>
        /// getter sur la liste des livres
        /// </summary>
        /// <returns>Liste d'objets Livre</returns>
        public List<Livre> GetAllLivres()
        {
            return access.GetAllLivres();
        }

        /// <summary>
        /// getter sur la liste des Dvd
        /// </summary>
        /// <returns>Liste d'objets dvd</returns>
        public List<Dvd> GetAllDvd()
        {
            return access.GetAllDvd();
        }

        /// <summary>
        /// getter sur la liste des revues
        /// </summary>
        /// <returns>Liste d'objets Revue</returns>
        public List<Revue> GetAllRevues()
        {
            return access.GetAllRevues();
        }

        /// <summary>
        /// getter sur les rayons
        /// </summary>
        /// <returns>Liste d'objets Rayon</returns>
        public List<Categorie> GetAllRayons()
        {
            return access.GetAllRayons();
        }

        /// <summary>
        /// getter sur les publics
        /// </summary>
        /// <returns>Liste d'objets Public</returns>
        public List<Categorie> GetAllPublics()
        {
            return access.GetAllPublics();
        }


        /// <summary>
        /// récupère les exemplaires d'une revue
        /// </summary>
        /// <param name="idDocuement">id de la revue concernée</param>
        /// <returns>Liste d'objets Exemplaire</returns>
        public List<Exemplaire> GetExemplairesRevue(string idDocuement)
        {
            return access.GetExemplairesRevue(idDocuement);
        }

        /// <summary>
        /// Crée un exemplaire d'une revue dans la bdd
        /// </summary>
        /// <param name="exemplaire">L'objet Exemplaire concerné</param>
        /// <returns>True si la création a pu se faire</returns>
        public bool CreerExemplaire(Exemplaire exemplaire)
        {
            return access.CreerExemplaire(exemplaire);
        }

        // ===================================================================
        // Mission 2 — Commandes de livres / DVD
        // ===================================================================

        /// <summary>Liste des étapes de suivi.</summary>
        public List<Suivi> GetAllSuivis() => access.GetAllSuivis();

        /// <summary>Commandes (livre/dvd) d'un document, triées date desc.</summary>
        public List<CommandeDocument> GetCommandesDocument(string idLivreDvd)
            => access.GetCommandesDocument(idLivreDvd);

        /// <summary>Crée une nouvelle commande de livre/dvd (étape « en cours »).</summary>
        public bool CreerCommandeDocument(DateTime dateCommande, double montant,
            int nbExemplaire, string idLivreDvd)
            => access.CreerCommandeDocument(dateCommande, montant, nbExemplaire, idLivreDvd);

        /// <summary>Modifie l'étape de suivi d'une commande.</summary>
        public bool ModifierSuiviCommande(string idCommande, string idSuivi)
            => access.ModifierSuiviCommande(idCommande, idSuivi);

        /// <summary>Supprime une commande de livre/dvd.</summary>
        public bool SupprimerCommandeDocument(string idCommande)
            => access.SupprimerCommandeDocument(idCommande);

        /// <summary>Dernier message d'erreur renvoyé par l'API (refus métier inclus).</summary>
        public string LastEcritureMessage => access.LastEcritureMessage;

        // ===================================================================
        // Mission 2 — Commandes de revues (abonnements)
        // ===================================================================

        /// <summary>Abonnements d'une revue, triés date desc.</summary>
        public List<Abonnement> GetAbonnementsRevue(string idRevue)
            => access.GetAbonnementsRevue(idRevue);

        /// <summary>Crée un nouvel abonnement.</summary>
        public bool CreerAbonnement(DateTime dateCommande, double montant,
            DateTime dateFinAbonnement, string idRevue)
            => access.CreerAbonnement(dateCommande, montant, dateFinAbonnement, idRevue);

        /// <summary>Supprime un abonnement (refus possible côté API).</summary>
        public Access.ResultatSuppressionAbonnement SupprimerAbonnement(string idCommande)
            => access.SupprimerAbonnement(idCommande);

        /// <summary>
        /// Abonnements expirant dans les 30 jours, triés date de fin asc.
        /// </summary>
        public List<AbonnementExpire> GetAbonnementsExpiration()
            => access.GetAbonnementsExpiration();

        /// <summary>
        /// Indique si <paramref name="dateParution"/> tombe dans la période
        /// d'abonnement délimitée par <paramref name="dateCommande"/> (incluse)
        /// et <paramref name="dateFinAbonnement"/> (incluse).
        /// Utilisée pour décider si la suppression d'un abonnement est
        /// autorisée côté client (même règle que côté API).
        /// </summary>
        public static bool ParutionDansAbonnement(DateTime dateCommande,
            DateTime dateFinAbonnement, DateTime dateParution)
        {
            return dateParution.Date >= dateCommande.Date
                && dateParution.Date <= dateFinAbonnement.Date;
        }

        // ===================================================================
        // Mission 4 — Authentification
        // ===================================================================

        /// <summary>
        /// Tente d'authentifier un employé. Retourne l'utilisateur ou null.
        /// </summary>
        public Utilisateur Authentifier(string login, string pwd)
            => access.GetUtilisateur(login, pwd);

        // ===================================================================
        // Bonus — CRUD catalogue (réservé Administrateur)
        // ===================================================================
        public bool CreerLivre(Livre livre) => access.CreerLivre(livre);
        public bool ModifierLivre(Livre livre) => access.ModifierLivre(livre);
        public bool SupprimerLivre(string id) => access.SupprimerLivre(id);
        public bool CreerDvd(Dvd dvd) => access.CreerDvd(dvd);
        public bool ModifierDvd(Dvd dvd) => access.ModifierDvd(dvd);
        public bool SupprimerDvd(string id) => access.SupprimerDvd(id);
        public bool CreerRevue(Revue revue) => access.CreerRevue(revue);
        public bool ModifierRevue(Revue revue) => access.ModifierRevue(revue);
        public bool SupprimerRevue(string id) => access.SupprimerRevue(id);
    }
}
