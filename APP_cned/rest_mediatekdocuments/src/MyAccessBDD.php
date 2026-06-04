<?php
include_once("AccessBDD.php");

/**
 * Classe de construction des requêtes SQL
 * hérite de AccessBDD qui contient les requêtes de base
 * Pour ajouter une requête :
 * - créer la fonction qui crée une requête (prendre modèle sur les fonctions 
 *   existantes qui ne commencent pas par 'traitement')
 * - ajouter un 'case' dans un des switch des fonctions redéfinies 
 * - appeler la nouvelle fonction dans ce 'case'
 */
class MyAccessBDD extends AccessBDD {
	    
    /**
     * constructeur qui appelle celui de la classe mère
     */
    public function __construct(){
        try{
            parent::__construct();
        }catch(\Exception $e){
            throw $e;
        }
    }

    /**
     * demande de recherche
     * @param string $table
     * @param array|null $champs nom et valeur de chaque champ
     * @return array|null tuples du résultat de la requête ou null si erreur
     * @override
     */	
    protected function traitementSelect(string $table, ?array $champs) : ?array{
        switch($table){  
            case "livre" :
                return $this->selectAllLivres();
            case "dvd" :
                return $this->selectAllDvd();
            case "revue" :
                return $this->selectAllRevues();
            case "exemplaire" :
                return $this->selectExemplairesRevue($champs);
            case "genre" :
            case "public" :
            case "rayon" :
            case "etat" :
                // select portant sur une table contenant juste id et libelle
                return $this->selectTableSimple($table);
            case "suivi" :
                return $this->selectTableSimple($table);
            case "commandedocument" :
                return $this->selectCommandesDocument($champs);
            case "abonnement" :
                return $this->selectAbonnementsRevue($champs);
            case "abonnementexpire" :
                return $this->selectAbonnementsExpiration();
            case "utilisateur" :
                return $this->selectUtilisateur($champs);
            case "" :
                // return $this->uneFonction(parametres);
            default:
                // cas général
                return $this->selectTuplesOneTable($table, $champs);
        }	
    }

    /**
     * demande d'ajout (insert)
     * @param string $table
     * @param array|null $champs nom et valeur de chaque champ
     * @return int|null nombre de tuples ajoutés ou null si erreur
     * @override
     */	
    protected function traitementInsert(string $table, ?array $champs) : ?int{
        switch($table){
            case "commandedocument" :
                return $this->insertCommandeDocument($champs);
            case "abonnement" :
                return $this->insertAbonnement($champs);
            case "" :
                // return $this->uneFonction(parametres);
            default:
                // cas général
                return $this->insertOneTupleOneTable($table, $champs);
        }
    }
    
    /**
     * demande de modification (update)
     * @param string $table
     * @param string|null $id
     * @param array|null $champs nom et valeur de chaque champ
     * @return int|null nombre de tuples modifiés ou null si erreur
     * @override
     */	
    protected function traitementUpdate(string $table, ?string $id, ?array $champs) : ?int{
        switch($table){
            case "commandedocument" :
                // modification de l'étape de suivi : règles métier déléguées au trigger
                return $this->updateOneTupleOneTable('commandedocument', $id, $champs);
            case "" :
                // return $this->uneFonction(parametres);
            default:                    
                // cas général
                return $this->updateOneTupleOneTable($table, $id, $champs);
        }	
    }  
    
    /**
     * demande de suppression (delete)
     * @param string $table
     * @param array|null $champs nom et valeur de chaque champ
     * @return int|null nombre de tuples supprimés ou null si erreur
     * @override
     */	
    protected function traitementDelete(string $table, ?array $champs) : ?int{
        switch($table){
            case "commande" :
            case "commandedocument" :
                // suppression d'une commande de livre/dvd : le trigger SQL
                // bloque la suppression si l'étape est livrée ou réglée
                return $this->deleteCommande($champs);
            case "abonnement" :
                // suppression d'un abonnement : interdit si un exemplaire
                // existe entre la date de commande et la date de fin d'abonnement
                return $this->deleteAbonnement($champs);
            case "" :
                // return $this->uneFonction(parametres);
            default:                    
                // cas général
                return $this->deleteTuplesOneTable($table, $champs);	
        }
    }	    
        
    /**
     * récupère les tuples d'une seule table
     * @param string $table
     * @param array|null $champs
     * @return array|null 
     */
    private function selectTuplesOneTable(string $table, ?array $champs) : ?array{
        if(empty($champs)){
            // tous les tuples d'une table
            $requete = "select * from $table;";
            return $this->conn->queryBDD($requete);  
        }else{
            // tuples spécifiques d'une table
            $requete = "select * from $table where ";
            foreach ($champs as $key => $value){
                $requete .= "$key=:$key and ";
            }
            // (enlève le dernier and)
            $requete = substr($requete, 0, strlen($requete)-5);	          
            return $this->conn->queryBDD($requete, $champs);
        }
    }	

    /**
     * demande d'ajout (insert) d'un tuple dans une table
     * @param string $table
     * @param array|null $champs
     * @return int|null nombre de tuples ajoutés (0 ou 1) ou null si erreur
     */	
    private function insertOneTupleOneTable(string $table, ?array $champs) : ?int{
        if(empty($champs)){
            return null;
        }
        // construction de la requête
        $requete = "insert into $table (";
        foreach ($champs as $key => $value){
            $requete .= "$key,";
        }
        // (enlève la dernière virgule)
        $requete = substr($requete, 0, strlen($requete)-1);
        $requete .= ") values (";
        foreach ($champs as $key => $value){
            $requete .= ":$key,";
        }
        // (enlève la dernière virgule)
        $requete = substr($requete, 0, strlen($requete)-1);
        $requete .= ");";
        return $this->conn->updateBDD($requete, $champs);
    }

    /**
     * demande de modification (update) d'un tuple dans une table
     * @param string $table
     * @param string\null $id
     * @param array|null $champs 
     * @return int|null nombre de tuples modifiés (0 ou 1) ou null si erreur
     */	
    private function updateOneTupleOneTable(string $table, ?string $id, ?array $champs) : ?int {
        if(empty($champs)){
            return null;
        }
        if(is_null($id)){
            return null;
        }
        // construction de la requête
        $requete = "update $table set ";
        foreach ($champs as $key => $value){
            $requete .= "$key=:$key,";
        }
        // (enlève la dernière virgule)
        $requete = substr($requete, 0, strlen($requete)-1);				
        $champs["id"] = $id;
        $requete .= " where id=:id;";		
        return $this->conn->updateBDD($requete, $champs);	        
    }
    
    /**
     * demande de suppression (delete) d'un ou plusieurs tuples dans une table
     * @param string $table
     * @param array|null $champs
     * @return int|null nombre de tuples supprimés ou null si erreur
     */
    private function deleteTuplesOneTable(string $table, ?array $champs) : ?int{
        if(empty($champs)){
            return null;
        }
        // construction de la requête
        $requete = "delete from $table where ";
        foreach ($champs as $key => $value){
            $requete .= "$key=:$key and ";
        }
        // (enlève le dernier and)
        $requete = substr($requete, 0, strlen($requete)-5);   
        return $this->conn->updateBDD($requete, $champs);	        
    }
 
    /**
     * récupère toutes les lignes d'une table simple (qui contient juste id et libelle)
     * @param string $table
     * @return array|null
     */
    private function selectTableSimple(string $table) : ?array{
        $requete = "select * from $table order by libelle;";		
        return $this->conn->queryBDD($requete);	    
    }
    
    /**
     * récupère toutes les lignes de la table Livre et les tables associées
     * @return array|null
     */
    private function selectAllLivres() : ?array{
        $requete = "Select l.id, l.ISBN, l.auteur, d.titre, d.image, l.collection, ";
        $requete .= "d.idrayon, d.idpublic, d.idgenre, g.libelle as genre, p.libelle as lePublic, r.libelle as rayon ";
        $requete .= "from livre l join document d on l.id=d.id ";
        $requete .= "join genre g on g.id=d.idGenre ";
        $requete .= "join public p on p.id=d.idPublic ";
        $requete .= "join rayon r on r.id=d.idRayon ";
        $requete .= "order by titre ";		
        return $this->conn->queryBDD($requete);
    }	

    /**
     * récupère toutes les lignes de la table DVD et les tables associées
     * @return array|null
     */
    private function selectAllDvd() : ?array{
        $requete = "Select l.id, l.duree, l.realisateur, d.titre, d.image, l.synopsis, ";
        $requete .= "d.idrayon, d.idpublic, d.idgenre, g.libelle as genre, p.libelle as lePublic, r.libelle as rayon ";
        $requete .= "from dvd l join document d on l.id=d.id ";
        $requete .= "join genre g on g.id=d.idGenre ";
        $requete .= "join public p on p.id=d.idPublic ";
        $requete .= "join rayon r on r.id=d.idRayon ";
        $requete .= "order by titre ";	
        return $this->conn->queryBDD($requete);
    }	

    /**
     * récupère toutes les lignes de la table Revue et les tables associées
     * @return array|null
     */
    private function selectAllRevues() : ?array{
        $requete = "Select l.id, l.periodicite, d.titre, d.image, l.delaiMiseADispo, ";
        $requete .= "d.idrayon, d.idpublic, d.idgenre, g.libelle as genre, p.libelle as lePublic, r.libelle as rayon ";
        $requete .= "from revue l join document d on l.id=d.id ";
        $requete .= "join genre g on g.id=d.idGenre ";
        $requete .= "join public p on p.id=d.idPublic ";
        $requete .= "join rayon r on r.id=d.idRayon ";
        $requete .= "order by titre ";
        return $this->conn->queryBDD($requete);
    }	

    /**
     * récupère tous les exemplaires d'une revue
     * @param array|null $champs 
     * @return array|null
     */
    private function selectExemplairesRevue(?array $champs) : ?array{
        if(empty($champs)){
            return null;
        }
        if(!array_key_exists('id', $champs)){
            return null;
        }
        $champNecessaire['id'] = $champs['id'];
        $requete = "Select e.id, e.numero, e.dateAchat, e.photo, e.idEtat ";
        $requete .= "from exemplaire e join document d on e.id=d.id ";
        $requete .= "where e.id = :id ";
        $requete .= "order by e.dateAchat DESC";
        return $this->conn->queryBDD($requete, $champNecessaire);
    }

    /**
     * Authentification : sélectionne l'utilisateur correspondant au couple
     * login / mot de passe transmis. Le mot de passe arrive en clair sur le
     * serveur (HTTPS recommandé) et est comparé via SHA2(:pwd, 256) à
     * l'empreinte stockée en base. Renvoie 0 ou 1 ligne.
     * @param array|null $champs attendu : ['login' => ..., 'pwd' => ...]
     */
    private function selectUtilisateur(?array $champs) : ?array {
        if (empty($champs) || !array_key_exists('login', $champs) || !array_key_exists('pwd', $champs)) {
            return null;
        }
        $requete  = "SELECT u.id, u.login, u.nom, u.prenom, u.idService, s.libelle AS libelleService ";
        $requete .= "FROM utilisateur u JOIN service s ON u.idService = s.id ";
        $requete .= "WHERE u.login = :login AND u.mdp = SHA2(:pwd, 256)";
        return $this->conn->queryBDD($requete, $champs);
    }

    private function selectAbonnementsRevue(?array $champs) : ?array {
        if (empty($champs) || !array_key_exists('idRevue', $champs)) {
            return null;
        }
        $requete  = "SELECT c.id, c.dateCommande, c.montant, a.dateFinAbonnement, a.idRevue ";
        $requete .= "FROM commande c JOIN abonnement a ON c.id = a.id ";
        $requete .= "WHERE a.idRevue = :idRevue ORDER BY c.dateCommande DESC";
        return $this->conn->queryBDD($requete, $champs);
    }

    private function selectAbonnementsExpiration() : ?array {
        $requete  = "SELECT c.id, c.dateCommande, c.montant, a.dateFinAbonnement, a.idRevue, d.titre ";
        $requete .= "FROM commande c JOIN abonnement a ON c.id = a.id ";
        $requete .= "JOIN document d ON a.idRevue = d.id ";
        $requete .= "WHERE a.dateFinAbonnement BETWEEN CURDATE() AND DATE_ADD(CURDATE(), INTERVAL 30 DAY) ";
        $requete .= "ORDER BY a.dateFinAbonnement ASC";
        return $this->conn->queryBDD($requete);
    }

    private function insertAbonnement(?array $champs) : ?int {
        if (empty($champs)) {
            return null;
        }
        $res = $this->conn->queryBDD("SELECT LPAD(COALESCE(MAX(CAST(id AS UNSIGNED)), 0) + 1, 5, '0') as id FROM commande");
        if ($res === null) {
            return null;
        }
        $newId = $res[0]['id'];
        $champsCommande = ['id' => $newId, 'dateCommande' => $champs['DateCommande'], 'montant' => $champs['Montant']];
        if ($this->insertOneTupleOneTable('commande', $champsCommande) === null) {
            return null;
        }
        $champsAbo = ['id' => $newId, 'dateFinAbonnement' => $champs['DateFinAbonnement'], 'idRevue' => $champs['IdRevue']];
        return $this->insertOneTupleOneTable('abonnement', $champsAbo);
    }

    private function selectCommandesDocument(?array $champs) : ?array {
        if (empty($champs) || !array_key_exists('idLivreDvd', $champs)) {
            return null;
        }
        $requete  = "SELECT c.id, c.dateCommande, c.montant, cd.nbExemplaire, ";
        $requete .= "cd.idLivreDvd, cd.idSuivi, s.libelle as libelleSuivi ";
        $requete .= "FROM commande c JOIN commandedocument cd ON c.id = cd.id ";
        $requete .= "JOIN suivi s ON s.id = cd.idSuivi ";
        $requete .= "WHERE cd.idLivreDvd = :idLivreDvd ORDER BY c.dateCommande DESC";
        return $this->conn->queryBDD($requete, $champs);
    }

    private function insertCommandeDocument(?array $champs) : ?int {
        if (empty($champs)) {
            return null;
        }
        $res = $this->conn->queryBDD("SELECT LPAD(COALESCE(MAX(CAST(id AS UNSIGNED)), 0) + 1, 5, '0') as id FROM commande");
        if ($res === null) {
            return null;
        }
        $newId = $res[0]['id'];
        $champsCommande = ['id' => $newId, 'dateCommande' => $champs['DateCommande'], 'montant' => $champs['Montant']];
        if ($this->insertOneTupleOneTable('commande', $champsCommande) === null) {
            return null;
        }
        // étape de suivi initiale forcée à 1 ("en cours")
        $champsDoc = ['id' => $newId, 'nbExemplaire' => $champs['NbExemplaire'], 'idLivreDvd' => $champs['IdLivreDvd'], 'idSuivi' => '1'];
        return $this->insertOneTupleOneTable('commandedocument', $champsDoc);
    }

    /**
     * Suppression d'une commande (livre/dvd) par son id.
     * Le trigger BEFORE DELETE sur commandedocument bloque la suppression
     * si l'étape est livrée ou réglée. La FK ON DELETE CASCADE supprime
     * automatiquement la ligne fille.
     * @param array|null $champs doit contenir la clé 'id'
     * @return int|null nombre de tuples supprimés ou null si erreur / refus
     */
    private function deleteCommande(?array $champs) : ?int {
        if (empty($champs) || !array_key_exists('id', $champs)) {
            return null;
        }
        return $this->conn->updateBDD(
            "DELETE FROM commande WHERE id = :id",
            ['id' => $champs['id']]
        );
    }

    /**
     * Suppression d'un abonnement (commande de revue).
     * Refusée si au moins un exemplaire de la revue a une dateAchat
     * comprise entre la dateCommande et la dateFinAbonnement.
     * @param array|null $champs doit contenir la clé 'id'
     * @return int|null nombre de tuples supprimés, 0 si refus, null si erreur
     */
    private function deleteAbonnement(?array $champs) : ?int {
        if (empty($champs) || !array_key_exists('id', $champs)) {
            return null;
        }
        // récupère la commande/abonnement ciblé
        $info = $this->conn->queryBDD(
            "SELECT c.dateCommande, a.dateFinAbonnement, a.idRevue " .
            "FROM commande c JOIN abonnement a ON c.id = a.id WHERE c.id = :id",
            ['id' => $champs['id']]
        );
        if ($info === null || count($info) === 0) {
            return null;
        }
        // vérifie qu'aucun exemplaire de la revue n'est dans la fenêtre
        $exemplaires = $this->conn->queryBDD(
            "SELECT COUNT(*) AS nb FROM exemplaire " .
            "WHERE id = :idRevue AND dateAchat BETWEEN :dateCommande AND :dateFin",
            [
                'idRevue'     => $info[0]['idRevue'],
                'dateCommande'=> $info[0]['dateCommande'],
                'dateFin'     => $info[0]['dateFinAbonnement'],
            ]
        );
        if ($exemplaires === null) {
            return null;
        }
        if ((int)$exemplaires[0]['nb'] > 0) {
            // refus de suppression : on retourne 0 (aucune ligne supprimée)
            return 0;
        }
        return $this->conn->updateBDD(
            "DELETE FROM commande WHERE id = :id",
            ['id' => $champs['id']]
        );
    }

}
