<?php
/*
 * Index.php : point d'entrée de l'API
 * - contrôle l'authentification
 * - Récupère les variables envoyées (dans l'URL ou le body)
 * - récupère la méthode d'envoi HTTP (GET, POST, PUT, DELETE)
 * - demande au contrôleur de gérer la demande
 */
include_once ("Url.php");
include_once("Controle.php");

// crée l'objet d'accès aux informations de l'URL qui sollicite l'API
$url = Url::getInstance();
// crée l'objet d'accès au contrôleur
$controle = new Controle();

// vérifie d'abord si le paramètre table est fourni (accès sans paramètre = erreur 400)
$table = $url->recupVariable("table");
if (empty($table)) {
    $controle->badRequest();
    exit();
}

// vérifie l'authentification
if (!$url->authentification()){
    // l'authentification a échoué
    $controle->unauthorized();
}else{
    // récupère la méthode HTTP utilisée pour accéder à l'API
    $methodeHTTP = $url->recupMethodeHTTP();
    // si aucune table n'est fournie (accès à la racine sans paramètre), retourner une erreur JSON
    if (empty($table)) {
        $controle->badRequest();
        exit();
    }
    $id = $url->recupVariable("id");
    $champs = $url->recupVariable("champs", "json");
    // demande au controleur de traiter la demande
    $controle->demande($methodeHTTP, $table, $id, $champs);
}
