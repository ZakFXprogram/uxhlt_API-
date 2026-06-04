# Mission 4 — Authentification et gestion des droits

> Documentation technique et utilisateur livrée avec le rendu BTS SIO.

## 1. Objectif fonctionnel

Mettre en place une **authentification au démarrage** de l'application
`MediaTekDocuments` et restreindre l'accès aux fonctionnalités selon le
**service** d'appartenance de l'employé :

| Service | Accès |
|---|---|
| **Administratif** | Toutes les fonctionnalités (catalogue + commandes Mission 2) |
| **Administrateur** | Toutes les fonctionnalités |
| **Prêts** | Catalogue en consultation seule (Livres / DVD / Revues). Pas de réception d'exemplaires, pas de commandes. |
| **Culture** | Aucun accès — message d'information puis fermeture. |

## 2. Vue d'ensemble du flux d'authentification

```
+----------------+      login/pwd        +---------------+      SQL + SHA2(pwd,256)        +-------------+
|  FrmConnexion  | --------------------> | Access (DAL)  | ------------------------------> |   API PHP   |
|     (UI)       |                       |   GetUtili-   |                                 | MyAccessBDD |
|                | <-------------------- |   sateur()    | <------------------------------ |    MySQL    |
+----------------+   Utilisateur ou null +---------------+    [{id, login, idService...}]  +-------------+
        |
        v si OK
+----------------+    user.LibelleService    +-----------------------+
| Program.Main() | -----------------------> | Culture  → message+exit |
|                |                          | Prêts    → FrmMediatek(user) avec onglets restreints |
|                |                          | Administratif/Administrateur → FrmMediatek(user) complet |
+----------------+                          +-----------------------+
```

## 3. Schéma de base de données

Script d'installation : [mission4.sql](mission4.sql) (à exécuter **une seule fois** après `mission2.sql`).

### Table `service`

| Colonne | Type | Notes |
|---|---|---|
| `id` (PK) | `varchar(5)` | `'1'`…`'4'` |
| `libelle` | `varchar(30)` | `Administratif`, `Prêts`, `Culture`, `Administrateur` |

### Table `utilisateur`

| Colonne | Type | Notes |
|---|---|---|
| `id` (PK) | `int AUTO_INCREMENT` | |
| `login` | `varchar(50)` UNIQUE | identifiant de connexion |
| `mdp` | `char(64)` | empreinte SHA-256 hexadécimale (64 caractères) |
| `nom` | `varchar(50)` | |
| `prenom` | `varchar(50)` | |
| `idService` (FK → `service.id`) | `varchar(5)` | |

### Hashage du mot de passe

Le mot de passe **n'est jamais stocké en clair**. À la création d'un compte
on utilise la fonction MySQL native :

```sql
INSERT INTO utilisateur (login, mdp, nom, prenom, idService)
VALUES ('alice', SHA2('motDePasseEnClair', 256), 'Martin', 'Alice', '1');
```

Lors de l'authentification, le contrôle est fait directement dans la
requête, **sans jamais comparer côté PHP** :

```sql
SELECT u.id, u.login, u.nom, u.prenom, u.idService, s.libelle AS libelleService
FROM   utilisateur u JOIN service s ON u.idService = s.id
WHERE  u.login = :login
  AND  u.mdp   = SHA2(:pwd, 256);
```

→ La requête renvoie **0 ou 1 ligne** ; on n'expose ainsi jamais l'empreinte
au client.

### Jeux de tests livrés (mot de passe identique au login)

| Login | Mot de passe | Service | Comportement attendu |
|---|---|---|---|
| `admin`  | `admin`  | Administrateur | Accès complet |
| `alice`  | `alice`  | Administratif  | Accès complet |
| `bob`    | `bob`    | Prêts          | Catalogue seul (onglets commandes + réception cachés) |
| `claire` | `claire` | Culture        | Message d'accès refusé puis fermeture |

## 4. Côté API REST (PHP)

L'authentification réutilise l'endpoint `GET /utilisateur/<json>` déjà
exposé par le routeur. La modification se trouve uniquement dans
[src/MyAccessBDD.php](src/MyAccessBDD.php), méthode `selectUtilisateur` :

```php
private function selectUtilisateur(?array $champs) : ?array {
    if (empty($champs)
        || !array_key_exists('login', $champs)
        || !array_key_exists('pwd',   $champs)) {
        return null;
    }
    $requete  = "SELECT u.id, u.login, u.nom, u.prenom, u.idService, ";
    $requete .= "       s.libelle AS libelleService ";
    $requete .= "FROM utilisateur u JOIN service s ON u.idService = s.id ";
    $requete .= "WHERE u.login = :login AND u.mdp = SHA2(:pwd, 256)";
    return $this->conn->queryBDD($requete, $champs);
}
```

### Format d'appel

```
GET https://<api>/utilisateur/{"login":"alice","pwd":"alice"}
```

Réponse en cas de succès :

```json
{
  "code": 200,
  "message": "OK",
  "result": [
    {
      "id": "2",
      "login": "alice",
      "nom": "Martin",
      "prenom": "Alice",
      "idService": "1",
      "libelleService": "Administratif"
    }
  ]
}
```

En cas d'échec (login ou mot de passe inconnu) : `result` est un
tableau vide. Aucune information sur la cause (login inexistant vs mot
de passe faux) n'est divulguée.

> L'API est par ailleurs protégée par l'authentification basique HTTP
> déjà existante (`.htaccess` + `Url::basicAuthentification`). Cette
> couche est **orthogonale** à Mission 4 et reste en place.

## 5. Côté client C#

### 5.1. Modèles

- [`model/Service.cs`](MediaTekDocuments/model/Service.cs) — `Id`, `LibelleService`.
- [`model/Utilisateur.cs`](MediaTekDocuments/model/Utilisateur.cs) — `Id`, `Login`, `Nom`, `Prenom`, `IdService`, `LibelleService`. Les noms de propriétés correspondent **exactement** aux champs renvoyés par l'API pour permettre la désérialisation Newtonsoft.
- [`model/ServiceLibelles.cs`](MediaTekDocuments/model/ServiceLibelles.cs) — constantes (`Administratif`, `Prets`, `Culture`, `Administrateur`) utilisées pour les comparaisons et éviter les "magic strings".

### 5.2. DAL — `Access.GetUtilisateur(login, pwd)`

Fichier : [`dal/Access.cs`](MediaTekDocuments/dal/Access.cs)

```csharp
public Utilisateur GetUtilisateur(string login, string pwd)
{
    var champs = new Dictionary<string, object>
    {
        { "login", login },
        { "pwd",   pwd }
    };
    string jsonChamps = JsonConvert.SerializeObject(champs);
    List<Utilisateur> liste = TraitementRecup<Utilisateur>(
        GET, "utilisateur/" + jsonChamps, null);
    return (liste != null && liste.Count == 1) ? liste[0] : null;
}
```

Le couple `(login, pwd)` est envoyé tel quel à l'API ; **c'est MySQL qui
applique le hash** via `SHA2(:pwd, 256)`. Le mot de passe en clair ne
traverse donc que :
1. la mémoire de la zone de saisie WinForms ;
2. la requête HTTP entre client et serveur (HTTPS recommandé en prod) ;
3. la requête préparée PDO côté PHP, sans concaténation de chaîne.

### 5.3. Contrôleur — `Authentifier`

Fichier : [`controller/FrmMediatekController.cs`](MediaTekDocuments/controller/FrmMediatekController.cs)

```csharp
public Utilisateur Authentifier(string login, string pwd)
    => access.GetUtilisateur(login, pwd);
```

### 5.4. Vue — `FrmConnexion`

Fichier : [`view/FrmConnexion.cs`](MediaTekDocuments/view/FrmConnexion.cs)

Formulaire entièrement codé (pas de `.Designer.cs`) :
- TextBox identifiant
- TextBox mot de passe (`UseSystemPasswordChar = true`)
- Boutons `Connexion` (default) / `Annuler` (cancel)
- Label d'erreur en rouge
- Curseur d'attente pendant l'appel API
- Effacement du mot de passe et refocus en cas d'erreur

### 5.5. Démarrage — `Program.Main`

Fichier : [`Program.cs`](MediaTekDocuments/Program.cs)

```csharp
1. FrmConnexion.ShowDialog()                  // boucle jusqu'à OK / Annuler
2. si Culture            → MessageBox + return  (fin du process)
3. si Administratif/Administrateur → alerte abonnements (Mission 2)
4. Application.Run(new FrmMediatek(user))
```

### 5.6. Application des droits — `FrmMediatek`

Fichier : [`view/FrmMediatek.cs`](MediaTekDocuments/view/FrmMediatek.cs)

Le formulaire principal possède maintenant deux constructeurs :

```csharp
internal FrmMediatek() : this(null) { }     // compatibilité
internal FrmMediatek(Utilisateur utilisateur) { ... AppliquerDroits(); }
```

La méthode `AppliquerDroits` est purement **visuelle** :

- **aucun fichier source n'est supprimé** ;
- **aucun bouton n'est désactivé en dur** dans le Designer ;
- on retire les TabPage non autorisées de la collection via
  `tabOngletsApplication.TabPages.Remove(...)`.

Pour le service **Prêts**, les onglets suivants sont retirés :

| Onglet retiré | Origine |
|---|---|
| `tabReceptionRevue` | Designer original (création d'exemplaires) |
| `tabCommandesLivres` | Mission 2, ajouté dynamiquement |
| `tabCommandesDvd` | Mission 2 |
| `tabCommandesRevues` | Mission 2 |

Les onglets **Livres / Dvd / Revues** restent visibles : ils n'exposent
nativement que des fonctions de **consultation** (recherche, filtres,
affichage), donc rien à masquer en plus.

Le titre de la fenêtre est complété par le nom et le service de
l'utilisateur connecté.

## 6. Comment ajouter un nouvel employé

```sql
INSERT INTO utilisateur (login, mdp, nom, prenom, idService)
VALUES ('jdupont', SHA2('UnMotDePasseSolide!', 256), 'Dupont', 'Jean', '1');
-- '1' = Administratif, '2' = Prêts, '3' = Culture, '4' = Administrateur
```

## 7. Comment changer un mot de passe

```sql
UPDATE utilisateur SET mdp = SHA2('NouveauMdp', 256) WHERE login = 'jdupont';
```

## 8. Récapitulatif des fichiers livrés ou modifiés

### Nouveaux fichiers

| Fichier | Rôle |
|---|---|
| [`mission4.sql`](mission4.sql) | Migration BDD : tables `service` + `utilisateur`, jeux de tests |
| [`MediaTekDocuments/model/Service.cs`](MediaTekDocuments/model/Service.cs) | Modèle service |
| [`MediaTekDocuments/model/Utilisateur.cs`](MediaTekDocuments/model/Utilisateur.cs) | Modèle employé connecté |
| [`MediaTekDocuments/model/ServiceLibelles.cs`](MediaTekDocuments/model/ServiceLibelles.cs) | Constantes des libellés de service |
| [`MediaTekDocuments/view/FrmConnexion.cs`](MediaTekDocuments/view/FrmConnexion.cs) | Fenêtre d'authentification |

### Fichiers modifiés

| Fichier | Modification |
|---|---|
| [`rest_mediatekdocuments-master/src/MyAccessBDD.php`](src/MyAccessBDD.php) | `selectUtilisateur` : contrôle SHA-256 côté MySQL, jointure service, plus de fuite du `mdp` |
| [`MediaTekDocuments/dal/Access.cs`](MediaTekDocuments/dal/Access.cs) | Méthode `GetUtilisateur` |
| [`MediaTekDocuments/controller/FrmMediatekController.cs`](MediaTekDocuments/controller/FrmMediatekController.cs) | Méthode `Authentifier` |
| [`MediaTekDocuments/Program.cs`](MediaTekDocuments/Program.cs) | Flux : connexion → contrôle Culture → alerte → `FrmMediatek(user)` |
| [`MediaTekDocuments/view/FrmMediatek.cs`](MediaTekDocuments/view/FrmMediatek.cs) | Surcharge constructeur, `AppliquerDroits`, titre enrichi |
| [`MediaTekDocuments/MediaTekDocuments.csproj`](MediaTekDocuments/MediaTekDocuments.csproj) | Inclusion des nouveaux fichiers |

## 9. Procédure de mise à jour sur un poste existant

1. **BDD** : exécuter [`mission4.sql`](mission4.sql) dans phpMyAdmin (une seule fois).
2. **API** : déployer la nouvelle version de
   [`src/MyAccessBDD.php`](src/MyAccessBDD.php) sur le serveur web.
3. **Client** : compiler et déployer le nouvel `MediaTekDocuments.exe`.
4. **Test** : se connecter successivement avec les 4 comptes de test pour
   vérifier les comportements attendus de chaque service.

## 10. Pistes d'amélioration possibles (V2)

- Politique de mot de passe (longueur, complexité, expiration)
- Verrouillage temporaire après 5 échecs consécutifs
- Passage de SHA-256 à `bcrypt` / `Argon2` (PHP `password_hash`)
- Journalisation des connexions
- Écran d'administration des comptes intégré à l'application
- HTTPS obligatoire en production
