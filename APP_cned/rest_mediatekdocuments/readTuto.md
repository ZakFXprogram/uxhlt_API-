# readTuto — API REST MediaTek86 (Mission 2)

Documentation utilisateur **et** technique de l'API PHP qui sert le client
WinForms `MediaTekDocuments`. Ce document couvre **uniquement le périmètre
livré pour la Mission 2** (gestion des commandes de livres / DVD et des
abonnements de revues) en plus du périmètre existant (consultation des
documents).

---

## 1. Pré-requis et installation

| Composant | Version testée |
|-----------|----------------|
| PHP | 8.0+ |
| MySQL / MariaDB | 5.7+ |
| Composer | 2.x |
| Serveur HTTP | Apache (XAMPP / WAMP) ou `php -S` |

### 1.1 Installation

```powershell
# 1. Cloner le dépôt dans le dossier servi par Apache
#    (ex: C:\xampp\htdocs\rest_mediatekdocuments)

# 2. Installer les dépendances PHP
cd rest_mediatekdocuments-master
composer install

# 3. Créer le fichier .env à côté de src/AccessBDD.php
#    (voir le modèle ci-dessous)

# 4. Importer la base
#    a. base initiale
mysql -u root -p mediatek86 < mediatek86.sql
#    b. migration Mission 2 (table suivi + triggers + cascades)
mysql -u root -p mediatek86 < mission2.sql
```

### 1.2 Fichier `src/.env`

```ini
BDD_LOGIN=root
BDD_PWD=
BDD_BD=mediatek86
BDD_SERVER=localhost
BDD_PORT=3306

AUTHENTIFICATION=basic
AUTH_USER=admin
AUTH_PW=adminpwd
```

L'API est ensuite accessible sur `http://localhost/rest_mediatekdocuments/`.

---

## 2. Schéma de données — apports de la Mission 2

```text
                   ┌────────────┐
                   │  commande  │  id, dateCommande, montant
                   └─────┬──────┘
            ON DELETE CASCADE
        ┌──────────┴──────────────┐
        ▼                          ▼
┌────────────────┐         ┌──────────────┐
│ commandedocument│        │  abonnement  │
│  id, nbExemp.,  │        │  id, dateFin,│
│  idLivreDvd,    │        │  idRevue     │
│  idSuivi  ───┐  │        └──────────────┘
└──────────────┼──┘
               ▼
         ┌──────────┐
         │  suivi   │  id, libelle
         └──────────┘
   ('en cours','relancée','livrée','réglée')
```

Migration appliquée par `mission2.sql` :

- Création de la table **`suivi`** (4 lignes : `en cours`, `relancée`,
  `livrée`, `réglée`).
- Ajout de la colonne **`commandedocument.idSuivi`** (FK → `suivi.id`,
  défaut `'1'` = en cours).
- Passage des FK `commandedocument.id` et `abonnement.id` vers `commande.id`
  en **ON DELETE CASCADE** (la suppression d'un parent retire ses enfants).
- 4 **triggers** (voir §4).

---

## 3. Documentation utilisateur — points clés

Les règles métier ci-dessous sont garanties par la base + l'API.
Le client (C# ou autre) n'a pas à les redupliquer pour la sécurité, mais
peut les afficher en avance pour l'ergonomie.

### 3.1 Commandes de livres / DVD (Tâche 1)

- À la création d'une commande, l'étape de suivi vaut **toujours « en cours »**.
- Modification d'étape :
  - **Retour en arrière interdit** : une commande `livrée` ou `réglée`
    ne peut pas redevenir `en cours` / `relancée`.
  - **Réglée seulement si livrée** : une commande ne peut pas passer
    directement à `réglée` sans avoir été `livrée` auparavant.
- Suppression d'une commande **interdite** si elle est `livrée` ou `réglée`.
- Lorsqu'une commande passe à `livrée`, **N exemplaires sont créés
  automatiquement** dans la table `exemplaire` :
  - N = `nbExemplaire`
  - `dateAchat = dateCommande`
  - `idEtat = 'neuf'`
  - `numero` séquentiel par document (`MAX(numero)+1`).

### 3.2 Abonnements (Tâche 2)

- Pas de distinction nouvel abonnement / renouvellement : on crée
  toujours une nouvelle ligne `commande` + `abonnement`.
- Suppression **interdite** si au moins un exemplaire de la revue a une
  `dateAchat` comprise entre la `dateCommande` et la `dateFinAbonnement`
  (vérifié côté API).
- Endpoint dédié pour les abonnements qui se terminent dans les 30 jours,
  utilisé par la fenêtre d'alerte au démarrage du client.

---

## 4. Triggers SQL livrés

| Trigger | Évènement | Rôle |
|---|---|---|
| `trg_commandedocument_before_update` | BEFORE UPDATE | Applique les règles de transition d'étape (retour arrière interdit, réglée nécessite livrée). |
| `trg_commandedocument_after_update` | AFTER UPDATE | Si passage à `livrée`, insère N tuples dans `exemplaire` (numéro séquentiel, état neuf, date = dateCommande). |
| `trg_commandedocument_before_delete` | BEFORE DELETE | Bloque la suppression si l'étape courante est `livrée` ou `réglée`. |
| `trg_commande_before_delete` | BEFORE DELETE | Supprime explicitement le tuple `commandedocument` associé (« suppression dans la classe fille »), en plus du `ON DELETE CASCADE`. |

Les violations remontent en `SIGNAL SQLSTATE '45000'` ; côté PHP elles
sont silencieusement converties en `null` par `Connexion::updateBDD()`,
ce qui donne une réponse HTTP **400 « requete invalide »** côté API.

---

## 5. Référence des endpoints REST

### 5.1 Format général

Toutes les routes suivent le schéma :

```
{METHODE_HTTP}  http://<host>/rest_mediatekdocuments/{table}[/{id_json}]
Authorization: Basic base64(admin:adminpwd)
Content-Type:  application/x-www-form-urlencoded
```

- **GET** : `{id_json}` est un **objet JSON** dont les clés sont les
  filtres (ex. `{"id":"00001"}`). Il est passé en segment d'URL.
- **POST / PUT** : payload `champs=<json>` dans le body.
- **DELETE** : payload `champs={"id":"..."}` dans le body.

Réponse :

```json
{ "code": 200, "message": "OK", "result": <tableau ou int> }
```

Codes : `200` OK, `400` requête invalide / refusée, `401` auth incorrecte,
`500` erreur serveur.

### 5.2 Endpoints existants (rappel)

| Méthode | URL | Description |
|---|---|---|
| GET | `/genre` `/public` `/rayon` `/etat` `/suivi` | Tables de référence (id + libelle). |
| GET | `/livre` `/dvd` `/revue` | Liste complète. |
| GET | `/exemplaire/{"id":"<idRevue>"}` | Exemplaires d'une revue. |
| POST | `/exemplaire` (champs JSON) | Création d'un exemplaire. |

### 5.3 Nouveaux endpoints — Commandes livres / DVD

#### Lister les commandes d'un livre ou DVD

```
GET /commandedocument/{"idLivreDvd":"00001"}
```

Résultat :

```json
[
  {
    "id": "00042",
    "dateCommande": "2026-04-15",
    "montant": 79.9,
    "nbExemplaire": 3,
    "idLivreDvd": "00001",
    "idSuivi": "1",
    "libelleSuivi": "en cours"
  }
]
```

#### Créer une commande de livre / DVD

```
POST /commandedocument
champs={
  "DateCommande": "2026-06-03",
  "Montant": 49.5,
  "NbExemplaire": 2,
  "IdLivreDvd": "00001"
}
```

L'API génère l'`id` (`MAX(id)+1` zéro-paddé), crée le tuple `commande`
puis le tuple `commandedocument` avec `idSuivi = '1'`.

#### Modifier l'étape de suivi

```
PUT /commandedocument/00042
champs={ "idSuivi": "3" }   // 3 = livrée
```

- Si la règle métier est violée → `400 requete invalide`.
- En cas de passage à `livrée`, **les exemplaires sont créés automatiquement**
  par le trigger (transparent pour le client).

#### Supprimer une commande de livre / DVD

```
DELETE /commande
champs={ "id": "00042" }
```

ou de manière équivalente : `DELETE /commandedocument champs={"id":"..."}`.
Refusée par trigger si l'étape est `livrée` ou `réglée`.

### 5.4 Nouveaux endpoints — Abonnements (revues)

#### Lister les abonnements d'une revue

```
GET /abonnement/{"idRevue":"10001"}
```

Résultat trié par `dateCommande DESC`.

#### Créer un abonnement

```
POST /abonnement
champs={
  "DateCommande": "2026-06-03",
  "Montant": 95.0,
  "DateFinAbonnement": "2027-06-03",
  "IdRevue": "10001"
}
```

#### Supprimer un abonnement

```
DELETE /abonnement
champs={ "id": "00042" }
```

- **0 ligne supprimée (HTTP 200, `result=0`)** si un exemplaire de la revue
  est rattaché à la période d'abonnement → le client doit informer
  l'utilisateur du refus.
- `1` si la suppression a eu lieu (le `commande` parent est supprimé,
  le `abonnement` fils part en cascade).

#### Abonnements expirant dans moins de 30 jours

```
GET /abonnementexpire
```

Résultat trié par `dateFinAbonnement ASC` :

```json
[
  { "id": "00010", "dateCommande": "2025-06-20", "montant": 95,
    "dateFinAbonnement": "2026-06-20", "idRevue": "10001",
    "titre": "Arts Magazine" }
]
```

Utilisé par la fenêtre d'alerte affichée au démarrage du client.

---

## 6. Exemples cURL

```bash
# Lister les étapes de suivi
curl -u admin:adminpwd http://localhost/rest_mediatekdocuments/suivi

# Lister les commandes du livre 00001
curl -u admin:adminpwd \
  'http://localhost/rest_mediatekdocuments/commandedocument/{"idLivreDvd":"00001"}'

# Créer une commande
curl -u admin:adminpwd -X POST \
  -d 'champs={"DateCommande":"2026-06-03","Montant":49.5,"NbExemplaire":2,"IdLivreDvd":"00001"}' \
  http://localhost/rest_mediatekdocuments/commandedocument

# Passer la commande 00042 à livrée
curl -u admin:adminpwd -X PUT \
  -d 'champs={"idSuivi":"3"}' \
  http://localhost/rest_mediatekdocuments/commandedocument/00042

# Tenter de supprimer une commande livrée (sera refusée par le trigger)
curl -u admin:adminpwd -X DELETE \
  -d 'champs={"id":"00042"}' \
  http://localhost/rest_mediatekdocuments/commande
```

---

## 7. Bilan Mission 2 — couverture côté API

| Exigence | Statut |
|---|---|
| Table `suivi` + lien à `commandedocument` | OK (`mission2.sql`) |
| Endpoint liste commandes d'un livre/DVD | OK (`GET /commandedocument`) |
| Endpoint création commande (étape forcée à « en cours ») | OK (`POST /commandedocument`) |
| Modification d'étape avec règles métier | OK (`PUT /commandedocument` + trigger) |
| Suppression interdite si livrée/réglée | OK (trigger BEFORE DELETE) |
| Trigger de suppression cascadée vers la classe fille | OK (`trg_commande_before_delete` + ON DELETE CASCADE) |
| Trigger de création d'exemplaires à la livraison | OK (`trg_commandedocument_after_update`) |
| Endpoint liste abonnements d'une revue | OK (`GET /abonnement`) |
| Endpoint création abonnement | OK (`POST /abonnement`) |
| Suppression abonnement interdite si exemplaire dans la période | OK (`DELETE /abonnement`, contrôle PHP) |
| Endpoint abonnements expirant à 30 jours | OK (`GET /abonnementexpire`) |

À implémenter **côté client C#** (hors périmètre de ce document) :

- Onglets « Commandes de livres », « Commandes de DVD »,
  « Commandes de revues ».
- Méthode utilitaire `ParutionDansAbonnement(...)` + test unitaire.
- Fenêtre d'alerte au démarrage consommant `/abonnementexpire`.
- Tri sur toutes les colonnes des DataGridView.

---

## 8. Dépannage

| Symptôme | Cause probable | Solution |
|---|---|---|
| `400 requete invalide` sur un PUT d'étape | Règle métier violée (retour arrière, réglée sans livrée) | Vérifier l'enchaînement des étapes. |
| `400` sur un DELETE de commande | Commande déjà livrée ou réglée | Suppression interdite par conception. |
| `result = 0` sur DELETE abonnement | Au moins un exemplaire reçu pendant la période | Suppression refusée, normal. |
| Trigger non créé | MySQL trop ancien (< 5.7) ou `DELIMITER` non géré par le client | Exécuter `mission2.sql` via `mysql` CLI ou phpMyAdmin (qui gèrent le délimiteur). |
| FK déjà existante au re-import | `mission2.sql` est conçu **one-shot** | Vider/recréer la base puis ré-importer `mediatek86.sql` + `mission2.sql`. |
