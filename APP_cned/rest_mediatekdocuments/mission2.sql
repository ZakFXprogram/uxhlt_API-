-- =========================================================================
-- Migration MISSION 2 — MediaTek86
-- A exécuter UNE SEULE FOIS, après l'import initial de mediatek86.sql
-- - Crée la table "suivi" et la lie à "commandedocument"
-- - Ajoute les contraintes ON DELETE CASCADE manquantes
-- - Ajoute les triggers exigés par la mission
-- =========================================================================

START TRANSACTION;

-- -------------------------------------------------------------------------
-- 1. Table SUIVI (étapes de suivi d'une commande de document)
-- -------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS suivi (
  id varchar(5) NOT NULL,
  libelle varchar(20) DEFAULT NULL,
  PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT IGNORE INTO suivi (id, libelle) VALUES
  ('1', 'en cours'),
  ('2', 'relancée'),
  ('3', 'livrée'),
  ('4', 'réglée');

-- -------------------------------------------------------------------------
-- 2. Ajout de la colonne idSuivi sur COMMANDEDOCUMENT
--    (script one-shot : à exécuter une seule fois)
-- -------------------------------------------------------------------------
ALTER TABLE commandedocument
  ADD COLUMN idSuivi varchar(5) NOT NULL DEFAULT '1' AFTER idLivreDvd,
  ADD KEY idSuivi (idSuivi),
  ADD CONSTRAINT commandedocument_ibfk_3
    FOREIGN KEY (idSuivi) REFERENCES suivi (id);

-- -------------------------------------------------------------------------
-- 3. Mise à jour des FK existantes en ON DELETE CASCADE
--    (suppression d'une commande -> suppression auto de la classe fille)
-- -------------------------------------------------------------------------
ALTER TABLE commandedocument
  DROP FOREIGN KEY commandedocument_ibfk_1;
ALTER TABLE commandedocument
  ADD CONSTRAINT commandedocument_ibfk_1
  FOREIGN KEY (id) REFERENCES commande (id) ON DELETE CASCADE;

ALTER TABLE abonnement
  DROP FOREIGN KEY abonnement_ibfk_1;
ALTER TABLE abonnement
  ADD CONSTRAINT abonnement_ibfk_1
  FOREIGN KEY (id) REFERENCES commande (id) ON DELETE CASCADE;

COMMIT;

-- =========================================================================
-- 4. TRIGGERS
-- =========================================================================

DROP TRIGGER IF EXISTS trg_commandedocument_before_update;
DROP TRIGGER IF EXISTS trg_commandedocument_after_update;
DROP TRIGGER IF EXISTS trg_commande_before_delete;
DROP TRIGGER IF EXISTS trg_commandedocument_before_delete;

DELIMITER $$

-- -------------------------------------------------------------------------
-- 4.1  Règles métier sur le changement d'étape de suivi
--      - livrée / réglée  -> interdit de revenir à en cours / relancée
--      - réglée seulement si déjà livrée (ou déjà réglée)
-- -------------------------------------------------------------------------
CREATE TRIGGER trg_commandedocument_before_update
BEFORE UPDATE ON commandedocument
FOR EACH ROW
BEGIN
    DECLARE oldLib VARCHAR(20);
    DECLARE newLib VARCHAR(20);

    IF NEW.idSuivi <> OLD.idSuivi THEN
        SELECT libelle INTO oldLib FROM suivi WHERE id = OLD.idSuivi;
        SELECT libelle INTO newLib FROM suivi WHERE id = NEW.idSuivi;

        -- Une commande livrée ou réglée ne peut pas revenir en arrière
        IF oldLib IN ('livrée', 'réglée')
           AND newLib IN ('en cours', 'relancée') THEN
            SIGNAL SQLSTATE '45000'
              SET MESSAGE_TEXT = 'Retour en arrière interdit depuis livrée/réglée';
        END IF;

        -- Réglée uniquement si livrée auparavant
        IF newLib = 'réglée' AND oldLib <> 'livrée' THEN
            SIGNAL SQLSTATE '45000'
              SET MESSAGE_TEXT = 'La commande doit être livrée avant d''être réglée';
        END IF;
    END IF;
END$$

-- -------------------------------------------------------------------------
-- 4.2  Passage à "livrée" -> création automatique des exemplaires
--      - autant de tuples que nbExemplaire
--      - dateAchat = dateCommande, idEtat = 'neuf' (00001)
--      - numero séquentiel par document
-- -------------------------------------------------------------------------
CREATE TRIGGER trg_commandedocument_after_update
AFTER UPDATE ON commandedocument
FOR EACH ROW
BEGIN
    DECLARE i           INT DEFAULT 0;
    DECLARE nextNumero  INT DEFAULT 1;
    DECLARE dCommande   DATE;
    DECLARE idEtatNeuf  CHAR(5);
    DECLARE oldLib      VARCHAR(20);
    DECLARE newLib      VARCHAR(20);

    SELECT libelle INTO oldLib FROM suivi WHERE id = OLD.idSuivi;
    SELECT libelle INTO newLib FROM suivi WHERE id = NEW.idSuivi;

    IF newLib = 'livrée' AND oldLib <> 'livrée' THEN
        SELECT dateCommande INTO dCommande FROM commande WHERE id = NEW.id;
        SELECT id INTO idEtatNeuf FROM etat WHERE libelle = 'neuf' LIMIT 1;
        SELECT IFNULL(MAX(numero), 0) + 1 INTO nextNumero
          FROM exemplaire WHERE id = NEW.idLivreDvd;

        WHILE i < NEW.nbExemplaire DO
            INSERT INTO exemplaire (id, numero, dateAchat, photo, idEtat)
              VALUES (NEW.idLivreDvd, nextNumero, dCommande, '', idEtatNeuf);
            SET nextNumero = nextNumero + 1;
            SET i = i + 1;
        END WHILE;
    END IF;
END$$

-- -------------------------------------------------------------------------
-- 4.3  Suppression d'une commande de document
--      Bloque la suppression si l'étape est livrée ou réglée
--      (la suppression du tuple "commande" cascade ensuite vers
--       "commandedocument" grâce à ON DELETE CASCADE)
-- -------------------------------------------------------------------------
CREATE TRIGGER trg_commandedocument_before_delete
BEFORE DELETE ON commandedocument
FOR EACH ROW
BEGIN
    DECLARE lib VARCHAR(20);
    SELECT libelle INTO lib FROM suivi WHERE id = OLD.idSuivi;
    IF lib IN ('livrée', 'réglée') THEN
        SIGNAL SQLSTATE '45000'
          SET MESSAGE_TEXT = 'Suppression interdite : commande livrée ou réglée';
    END IF;
END$$

-- -------------------------------------------------------------------------
-- 4.4  Trigger demandé par la spec : la suppression d'une "commande" parent
--      retire explicitement le tuple fille (commandedocument), en complément
--      du ON DELETE CASCADE (idempotent : si la ligne fille n'existe plus,
--      le DELETE ne fait rien).
-- -------------------------------------------------------------------------
CREATE TRIGGER trg_commande_before_delete
BEFORE DELETE ON commande
FOR EACH ROW
BEGIN
    DELETE FROM commandedocument WHERE id = OLD.id;
END$$

DELIMITER ;
