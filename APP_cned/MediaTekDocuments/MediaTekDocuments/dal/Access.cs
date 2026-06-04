using System;
using System.Collections.Generic;
using MediaTekDocuments.model;
using MediaTekDocuments.manager;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using System.Configuration;
using System.Linq;

namespace MediaTekDocuments.dal
{
    /// <summary>
    /// Classe d'accès aux données
    /// </summary>
    public class Access
    {
        /// <summary>
        /// adresse de l'API
        /// </summary>
        private static readonly string uriApi = "http://localhost/rest_mediatekdocuments/";
        /// <summary>
        /// instance unique de la classe
        /// </summary>
        private static Access instance = null;
        /// <summary>
        /// instance de ApiRest pour envoyer des demandes vers l'api et recevoir la réponse
        /// </summary>
        private readonly ApiRest api = null;
        /// <summary>
        /// méthode HTTP pour select
        /// </summary>
        private const string GET = "GET";
        /// <summary>
        /// méthode HTTP pour insert
        /// </summary>
        private const string POST = "POST";
        /// <summary>
        /// méthode HTTP pour update
        /// </summary>
        private const string PUT = "PUT";
        /// <summary>
        /// méthode HTTP pour delete
        /// </summary>
        private const string DELETE = "DELETE";

        /// <summary>
        /// Méthode privée pour créer un singleton
        /// initialise l'accès à l'API
        /// </summary>
        private Access()
        {
            String authenticationString;
            try
            {
                authenticationString = "admin:adminpwd";
                api = ApiRest.GetInstance(uriApi, authenticationString);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Environment.Exit(0);
            }
        }

        /// <summary>
        /// Création et retour de l'instance unique de la classe
        /// </summary>
        /// <returns>instance unique de la classe</returns>
        public static Access GetInstance()
        {
            if(instance == null)
            {
                instance = new Access();
            }
            return instance;
        }

        /// <summary>
        /// Retourne tous les genres à partir de la BDD
        /// </summary>
        /// <returns>Liste d'objets Genre</returns>
        public List<Categorie> GetAllGenres()
        {
            IEnumerable<Genre> lesGenres = TraitementRecup<Genre>(GET, "genre", null);
            return new List<Categorie>(lesGenres);
        }

        /// <summary>
        /// Retourne tous les rayons à partir de la BDD
        /// </summary>
        /// <returns>Liste d'objets Rayon</returns>
        public List<Categorie> GetAllRayons()
        {
            IEnumerable<Rayon> lesRayons = TraitementRecup<Rayon>(GET, "rayon", null);
            return new List<Categorie>(lesRayons);
        }

        /// <summary>
        /// Retourne toutes les catégories de public à partir de la BDD
        /// </summary>
        /// <returns>Liste d'objets Public</returns>
        public List<Categorie> GetAllPublics()
        {
            IEnumerable<Public> lesPublics = TraitementRecup<Public>(GET, "public", null);
            return new List<Categorie>(lesPublics);
        }

        /// <summary>
        /// Retourne toutes les livres à partir de la BDD
        /// </summary>
        /// <returns>Liste d'objets Livre</returns>
        public List<Livre> GetAllLivres()
        {
            List<Livre> lesLivres = TraitementRecup<Livre>(GET, "livre", null);
            return lesLivres;
        }

        /// <summary>
        /// Retourne toutes les dvd à partir de la BDD
        /// </summary>
        /// <returns>Liste d'objets Dvd</returns>
        public List<Dvd> GetAllDvd()
        {
            List<Dvd> lesDvd = TraitementRecup<Dvd>(GET, "dvd", null);
            return lesDvd;
        }

        /// <summary>
        /// Retourne toutes les revues à partir de la BDD
        /// </summary>
        /// <returns>Liste d'objets Revue</returns>
        public List<Revue> GetAllRevues()
        {
            List<Revue> lesRevues = TraitementRecup<Revue>(GET, "revue", null);
            return lesRevues;
        }


        /// <summary>
        /// Retourne les exemplaires d'une revue
        /// </summary>
        /// <param name="idDocument">id de la revue concernée</param>
        /// <returns>Liste d'objets Exemplaire</returns>
        public List<Exemplaire> GetExemplairesRevue(string idDocument)
        {
            String jsonIdDocument = convertToJson("id", idDocument);
            List<Exemplaire> lesExemplaires = TraitementRecup<Exemplaire>(GET, "exemplaire/" + jsonIdDocument, null);
            return lesExemplaires;
        }

        /// <summary>
        /// ecriture d'un exemplaire en base de données
        /// </summary>
        /// <param name="exemplaire">exemplaire à insérer</param>
        /// <returns>true si l'insertion a pu se faire (retour != null)</returns>
        public bool CreerExemplaire(Exemplaire exemplaire)
        {
            String jsonExemplaire = JsonConvert.SerializeObject(exemplaire, new CustomDateTimeConverter());
            try
            {
                List<Exemplaire> liste = TraitementRecup<Exemplaire>(POST, "exemplaire", "champs=" + jsonExemplaire);
                return (liste != null);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return false;
        }

        // ===================================================================
        // Mission 4 — Authentification
        // ===================================================================

        /// <summary>
        /// Authentifie un employé via l'API REST. Le mot de passe est
        /// transmis dans le body et comparé côté serveur par
        /// SHA2(:pwd, 256) à l'empreinte stockée. Renvoie l'utilisateur
        /// trouvé ou null si le couple login/mdp est inconnu.
        /// </summary>
        public Utilisateur GetUtilisateur(string login, string pwd)
        {
            var champs = new Dictionary<string, object>
            {
                { "login", login },
                { "pwd", pwd }
            };
            string jsonChamps = JsonConvert.SerializeObject(champs);
            List<Utilisateur> liste = TraitementRecup<Utilisateur>(GET, "utilisateur/" + jsonChamps, null);
            return (liste != null && liste.Count == 1) ? liste[0] : null;
        }

        // ===================================================================
        // Mission 2 — Commandes de livres / DVD
        // ===================================================================
        /// <summary>
        /// Liste des étapes de suivi (en cours, relancée, livrée, réglée).
        /// </summary>
        public List<Suivi> GetAllSuivis()
        {
            return TraitementRecup<Suivi>(GET, "suivi", null);
        }

        /// <summary>
        /// Liste des commandes (livre/dvd) pour un document donné,
        /// déjà triée date décroissante côté API.
        /// </summary>
        public List<CommandeDocument> GetCommandesDocument(string idLivreDvd)
        {
            String jsonId = convertToJson("idLivreDvd", idLivreDvd);
            return TraitementRecup<CommandeDocument>(GET, "commandedocument/" + jsonId, null);
        }

        /// <summary>
        /// Crée une commande de livre/dvd (l'étape de suivi est forcée à
        /// "en cours" côté API).
        /// </summary>
        public bool CreerCommandeDocument(DateTime dateCommande, double montant,
            int nbExemplaire, string idLivreDvd)
        {
            var champs = new Dictionary<string, object>
            {
                { "DateCommande", dateCommande.ToString("yyyy-MM-dd") },
                { "Montant", montant },
                { "NbExemplaire", nbExemplaire },
                { "IdLivreDvd", idLivreDvd }
            };
            return EnvoyerEcriture(POST, "commandedocument", champs) > 0;
        }

        /// <summary>
        /// Modifie l'étape de suivi d'une commande. Les règles métier
        /// (retour arrière interdit, réglée nécessite livrée) sont
        /// appliquées par les triggers SQL : un refus se traduit par un
        /// code HTTP != 200 et la méthode renvoie false.
        /// </summary>
        public bool ModifierSuiviCommande(string idCommande, string idSuivi)
        {
            var champs = new Dictionary<string, object> { { "idSuivi", idSuivi } };
            return EnvoyerEcriture(PUT, "commandedocument/" + idCommande, champs) > 0;
        }

        /// <summary>
        /// Supprime une commande de livre/dvd. Le trigger SQL refuse la
        /// suppression si l'étape est livrée ou réglée (retour false).
        /// </summary>
        public bool SupprimerCommandeDocument(string idCommande)
        {
            var champs = new Dictionary<string, object> { { "id", idCommande } };
            return EnvoyerEcriture(DELETE, "commande", champs) > 0;
        }

        // ===================================================================
        // Mission 2 — Commandes de revues (abonnements)
        // ===================================================================

        /// <summary>
        /// Liste des abonnements d'une revue, triés date décroissante.
        /// </summary>
        public List<Abonnement> GetAbonnementsRevue(string idRevue)
        {
            String jsonId = convertToJson("idRevue", idRevue);
            return TraitementRecup<Abonnement>(GET, "abonnement/" + jsonId, null);
        }

        /// <summary>
        /// Crée un abonnement (nouvel abonnement ou renouvellement).
        /// </summary>
        public bool CreerAbonnement(DateTime dateCommande, double montant,
            DateTime dateFinAbonnement, string idRevue)
        {
            var champs = new Dictionary<string, object>
            {
                { "DateCommande", dateCommande.ToString("yyyy-MM-dd") },
                { "Montant", montant },
                { "DateFinAbonnement", dateFinAbonnement.ToString("yyyy-MM-dd") },
                { "IdRevue", idRevue }
            };
            return EnvoyerEcriture(POST, "abonnement", champs) > 0;
        }

        /// <summary>
        /// Résultat d'une suppression d'abonnement.
        /// </summary>
        public enum ResultatSuppressionAbonnement
        {
            Supprime,
            RefuseExemplairePresent,
            Erreur
        }

        /// <summary>
        /// Supprime un abonnement. L'API renvoie 200 avec result=0 lorsque
        /// la suppression est refusée (au moins un exemplaire de la revue
        /// est daté dans la période d'abonnement) : on distingue ce cas
        /// d'une vraie erreur réseau.
        /// </summary>
        public ResultatSuppressionAbonnement SupprimerAbonnement(string idCommande)
        {
            var champs = new Dictionary<string, object> { { "id", idCommande } };
            int nb = EnvoyerEcriture(DELETE, "abonnement", champs);
            if (nb < 0) return ResultatSuppressionAbonnement.Erreur;
            if (nb == 0) return ResultatSuppressionAbonnement.RefuseExemplairePresent;
            return ResultatSuppressionAbonnement.Supprime;
        }

        /// <summary>
        /// Liste des abonnements dont la date de fin tombe dans les 30
        /// jours à venir, triée par date de fin croissante.
        /// </summary>
        public List<AbonnementExpire> GetAbonnementsExpiration()
        {
            return TraitementRecup<AbonnementExpire>(GET, "abonnementexpire", null);
        }

        // ===================================================================
        // Bonus — CRUD catalogue (Livre / Dvd / Revue) réservé Administrateur
        // ===================================================================

        /// <summary>Crée un livre : document + livres_dvd + livre.</summary>
        public bool CreerLivre(Livre livre)
        {
            var doc = new Dictionary<string, object>
            {
                { "id", livre.Id }, { "titre", livre.Titre }, { "image", livre.Image ?? "" },
                { "idRayon", livre.IdRayon }, { "idPublic", livre.IdPublic }, { "idGenre", livre.IdGenre }
            };
            if (EnvoyerEcriture(POST, "document", doc) <= 0) return false;
            if (EnvoyerEcriture(POST, "livres_dvd", new Dictionary<string, object> { { "id", livre.Id } }) <= 0) return false;
            var l = new Dictionary<string, object>
            {
                { "id", livre.Id }, { "ISBN", livre.Isbn ?? "" },
                { "auteur", livre.Auteur ?? "" }, { "collection", livre.Collection ?? "" }
            };
            return EnvoyerEcriture(POST, "livre", l) > 0;
        }

        /// <summary>Modifie un livre (table document + table livre).</summary>
        public bool ModifierLivre(Livre livre)
        {
            var doc = new Dictionary<string, object>
            {
                { "titre", livre.Titre }, { "image", livre.Image ?? "" },
                { "idRayon", livre.IdRayon }, { "idPublic", livre.IdPublic }, { "idGenre", livre.IdGenre }
            };
            if (EnvoyerEcriture(PUT, "document/" + livre.Id, doc) < 0) return false;
            var l = new Dictionary<string, object>
            {
                { "ISBN", livre.Isbn ?? "" }, { "auteur", livre.Auteur ?? "" },
                { "collection", livre.Collection ?? "" }
            };
            return EnvoyerEcriture(PUT, "livre/" + livre.Id, l) >= 0;
        }

        /// <summary>Supprime un livre (livre + livres_dvd + document).</summary>
        public bool SupprimerLivre(string id)
        {
            var champs = new Dictionary<string, object> { { "id", id } };
            if (EnvoyerEcriture(DELETE, "livre", champs) < 0) return false;
            if (EnvoyerEcriture(DELETE, "livres_dvd", champs) < 0) return false;
            return EnvoyerEcriture(DELETE, "document", champs) >= 0;
        }

        /// <summary>Crée un DVD : document + livres_dvd + dvd.</summary>
        public bool CreerDvd(Dvd dvd)
        {
            var doc = new Dictionary<string, object>
            {
                { "id", dvd.Id }, { "titre", dvd.Titre }, { "image", dvd.Image ?? "" },
                { "idRayon", dvd.IdRayon }, { "idPublic", dvd.IdPublic }, { "idGenre", dvd.IdGenre }
            };
            if (EnvoyerEcriture(POST, "document", doc) <= 0) return false;
            if (EnvoyerEcriture(POST, "livres_dvd", new Dictionary<string, object> { { "id", dvd.Id } }) <= 0) return false;
            var d = new Dictionary<string, object>
            {
                { "id", dvd.Id }, { "synopsis", dvd.Synopsis ?? "" },
                { "realisateur", dvd.Realisateur ?? "" }, { "duree", dvd.Duree }
            };
            return EnvoyerEcriture(POST, "dvd", d) > 0;
        }

        /// <summary>Modifie un DVD (document + dvd).</summary>
        public bool ModifierDvd(Dvd dvd)
        {
            var doc = new Dictionary<string, object>
            {
                { "titre", dvd.Titre }, { "image", dvd.Image ?? "" },
                { "idRayon", dvd.IdRayon }, { "idPublic", dvd.IdPublic }, { "idGenre", dvd.IdGenre }
            };
            if (EnvoyerEcriture(PUT, "document/" + dvd.Id, doc) < 0) return false;
            var d = new Dictionary<string, object>
            {
                { "synopsis", dvd.Synopsis ?? "" }, { "realisateur", dvd.Realisateur ?? "" },
                { "duree", dvd.Duree }
            };
            return EnvoyerEcriture(PUT, "dvd/" + dvd.Id, d) >= 0;
        }

        /// <summary>Supprime un DVD (dvd + livres_dvd + document).</summary>
        public bool SupprimerDvd(string id)
        {
            var champs = new Dictionary<string, object> { { "id", id } };
            if (EnvoyerEcriture(DELETE, "dvd", champs) < 0) return false;
            if (EnvoyerEcriture(DELETE, "livres_dvd", champs) < 0) return false;
            return EnvoyerEcriture(DELETE, "document", champs) >= 0;
        }

        /// <summary>Crée une revue : document + revue.</summary>
        public bool CreerRevue(Revue revue)
        {
            var doc = new Dictionary<string, object>
            {
                { "id", revue.Id }, { "titre", revue.Titre }, { "image", revue.Image ?? "" },
                { "idRayon", revue.IdRayon }, { "idPublic", revue.IdPublic }, { "idGenre", revue.IdGenre }
            };
            if (EnvoyerEcriture(POST, "document", doc) <= 0) return false;
            var r = new Dictionary<string, object>
            {
                { "id", revue.Id }, { "periodicite", revue.Periodicite ?? "" },
                { "delaiMiseADispo", revue.DelaiMiseADispo }
            };
            return EnvoyerEcriture(POST, "revue", r) > 0;
        }

        /// <summary>Modifie une revue (document + revue).</summary>
        public bool ModifierRevue(Revue revue)
        {
            var doc = new Dictionary<string, object>
            {
                { "titre", revue.Titre }, { "image", revue.Image ?? "" },
                { "idRayon", revue.IdRayon }, { "idPublic", revue.IdPublic }, { "idGenre", revue.IdGenre }
            };
            if (EnvoyerEcriture(PUT, "document/" + revue.Id, doc) < 0) return false;
            var r = new Dictionary<string, object>
            {
                { "periodicite", revue.Periodicite ?? "" },
                { "delaiMiseADispo", revue.DelaiMiseADispo }
            };
            return EnvoyerEcriture(PUT, "revue/" + revue.Id, r) >= 0;
        }

        /// <summary>Supprime une revue (revue + document). Refus si exemplaires ou abonnements existent (contraintes FK).</summary>
        public bool SupprimerRevue(string id)
        {
            var champs = new Dictionary<string, object> { { "id", id } };
            if (EnvoyerEcriture(DELETE, "revue", champs) < 0) return false;
            return EnvoyerEcriture(DELETE, "document", champs) >= 0;
        }

        /// <summary>
        /// Dernier message renvoyé par l'API lors d'une opération d'écriture
        /// (utile pour afficher la cause d'un refus à l'utilisateur).
        /// </summary>
        public string LastEcritureMessage { get; private set; } = "";

        /// <summary>
        /// Envoi d'une requête d'écriture (POST / PUT / DELETE) et
        /// extraction du nombre de lignes affectées. Retourne -1 en cas
        /// d'erreur (code != 200 ou exception réseau).
        /// </summary>
        private int EnvoyerEcriture(string methode, string message, Dictionary<string, object> champs)
        {
            string body = "champs=" + JsonConvert.SerializeObject(champs);
            LastEcritureMessage = "";
            try
            {
                JObject retour = api.RecupDistant(methode, message, body);
                if (retour == null) { LastEcritureMessage = "Aucune réponse de l'API"; return -1; }
                string code = (string)retour["code"];
                LastEcritureMessage = (string)retour["message"] ?? "";
                if (!"200".Equals(code)) return -1;
                JToken result = retour["result"];
                if (result == null) return 0;
                // result peut être un int (rowCount) ou un tableau
                if (result.Type == JTokenType.Integer) return (int)result;
                return 1;
            }
            catch (Exception e)
            {
                Console.WriteLine("Erreur \"" + methode + " " + message + "\" : " + e.Message);
                LastEcritureMessage = e.Message;
                return -1;
            }
        }

        /// <summary>
        /// Traitement de la récupération du retour de l'api, avec conversion du json en liste pour les select (GET)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="methode">verbe HTTP (GET, POST, PUT, DELETE)</param>
        /// <param name="message">information envoyée dans l'url</param>
        /// <param name="parametres">paramètres à envoyer dans le body, au format "chp1=val1&chp2=val2&..."</param>
        /// <returns>liste d'objets récupérés (ou liste vide)</returns>
        private List<T> TraitementRecup<T> (String methode, String message, String parametres)
        {
            // trans
            List<T> liste = new List<T>();
            try
            {
                JObject retour = api.RecupDistant(methode, message, parametres);
                // extraction du code retourné
                String code = (String)retour["code"];
                if (code.Equals("200"))
                {
                    // dans le cas du GET (select), récupération de la liste d'objets
                    if (methode.Equals(GET))
                    {
                        String resultString = JsonConvert.SerializeObject(retour["result"]);
                        // construction de la liste d'objets à partir du retour de l'api
                        liste = JsonConvert.DeserializeObject<List<T>>(resultString, new CustomBooleanJsonConverter());
                    }
                }
                else
                {
                    Console.WriteLine("code erreur = " + code + " message = " + (String)retour["message"]);
                }
            }catch(Exception e)
            {
                Console.WriteLine("Erreur lors de l'accès à l'API : "+e.Message);
                // les accès en lecture sont considérés critiques : on quitte
                if (methode.Equals(GET))
                {
                    Environment.Exit(0);
                }
            }
            return liste;
        }

        /// <summary>
        /// Convertit en json un couple nom/valeur
        /// </summary>
        /// <param name="nom"></param>
        /// <param name="valeur"></param>
        /// <returns>couple au format json</returns>
        private String convertToJson(Object nom, Object valeur)
        {
            Dictionary<Object, Object> dictionary = new Dictionary<Object, Object>();
            dictionary.Add(nom, valeur);
            return JsonConvert.SerializeObject(dictionary);
        }

        /// <summary>
        /// Modification du convertisseur Json pour gérer le format de date
        /// </summary>
        private sealed class CustomDateTimeConverter : IsoDateTimeConverter
        {
            public CustomDateTimeConverter()
            {
                base.DateTimeFormat = "yyyy-MM-dd";
            }
        }

        /// <summary>
        /// Modification du convertisseur Json pour prendre en compte les booléens
        /// classe trouvée sur le site :
        /// https://www.thecodebuzz.com/newtonsoft-jsonreaderexception-could-not-convert-string-to-boolean/
        /// </summary>
        private sealed class CustomBooleanJsonConverter : JsonConverter<bool>
        {
            public override bool ReadJson(JsonReader reader, Type objectType, bool existingValue, bool hasExistingValue, JsonSerializer serializer)
            {
                return Convert.ToBoolean(reader.ValueType == typeof(string) ? Convert.ToByte(reader.Value) : reader.Value);
            }

            public override void WriteJson(JsonWriter writer, bool value, JsonSerializer serializer)
            {
                serializer.Serialize(writer, value);
            }
        }

    }
}
