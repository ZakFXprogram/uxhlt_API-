# Mission 5 – Correction de l'affichage du listing de répertoire

## Problème identifié

En accédant à l'URL racine de l'API sans paramètres :

```
http://localhost//rest_mediatekdocuments/
```

Apache affichait la liste des fichiers contenus dans le dossier de l'API (comportement dit *directory listing*).  
L'objectif était d'obtenir à la place une réponse d'erreur cohérente avec le reste de l'API (format JSON).

---

## Cause

Deux causes combinées :

1. **Apache a le module `autoindex` activé par défaut** : en l'absence d'un fichier `index.html` ou `index.php` à la racine du dossier, Apache liste les fichiers présents.  
2. **Le `.htaccess` existant renvoyait un code 400 natif Apache** (`RewriteRule ^$ - [R=400,L]`) pour la racine vide, ce qui produisait la page d'erreur HTML d'Apache et non une réponse JSON de l'API.

---

## Solution apportée

### 1. Fichier `.htaccess` — désactivation du listing et redirection vers `index.php`

**Avant :**
```apache
RewriteEngine on
RewriteRule ^$ - [R=400,L]
```

**Après :**
```apache
Options -Indexes
RewriteEngine on
RewriteRule ^$ src/index.php [L]
```

- `Options -Indexes` : interdit à Apache d'afficher la liste des fichiers pour n'importe quelle URL de ce dossier.  
- `RewriteRule ^$ src/index.php [L]` : redirige silencieusement la racine vide vers le point d'entrée de l'API, qui se chargera de retourner l'erreur au bon format.

---

### 2. Fichier `src/index.php` — détection de l'absence du paramètre `table`

**Avant :**
```php
$table = $url->recupVariable("table");
$id    = $url->recupVariable("id");
```

**Après :**
```php
$table = $url->recupVariable("table");
// si aucune table n'est fournie (accès à la racine sans paramètre), retourner une erreur JSON
if (empty($table)) {
    $controle->badRequest();
    exit();
}
$id = $url->recupVariable("id");
```

Lorsque la requête arrive sur `index.php` sans le paramètre `table`, la méthode `badRequest()` est appelée et l'exécution s'arrête immédiatement.

---

### 3. Fichier `src/Controle.php` — ajout de la méthode `badRequest()`

Une méthode publique `badRequest()` a été ajoutée, symétrique à `unauthorized()` déjà existante, afin de retourner une réponse JSON standardisée avec le code HTTP 400 :

```php
/**
 * paramètre manquant dans la requête
 * demande d'afficher un message d'erreur
 */
public function badRequest(){
    $this->reponse(400, "paramètre manquant");
}
```

---

## Résultat

Après correction, accéder à `http://localhost//rest_mediatekdocuments/` retourne désormais :

```json
{
    "code": 400,
    "message": "paramètre manquant",
    "result": ""
}
```

Le listing de répertoire est totalement bloqué (grâce à `Options -Indexes`) et la réponse d'erreur est au même format JSON que toutes les autres réponses de l'API.
