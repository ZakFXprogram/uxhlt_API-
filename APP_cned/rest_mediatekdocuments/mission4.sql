-- =========================================================================
-- Migration MISSION 4 — MediaTek86
-- À exécuter UNE SEULE FOIS, après mission2.sql
-- - Crée la table "service" et la table "utilisateur"
-- - Insère les 4 services et 4 utilisateurs de test (un par service)
-- - Mot de passe stocké en SHA2(256) ; vérifié par MySQL côté serveur
-- =========================================================================

START TRANSACTION;

-- -------------------------------------------------------------------------
-- 1. Table SERVICE (Administratif, Prêts, Culture, Administrateur)
-- -------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS service (
  id varchar(5) NOT NULL,
  libelle varchar(30) NOT NULL,
  PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT IGNORE INTO service (id, libelle) VALUES
  ('1', 'Administratif'),
  ('2', 'Prêts'),
  ('3', 'Culture'),
  ('4', 'Administrateur');

-- -------------------------------------------------------------------------
-- 2. Table UTILISATEUR
--    mdp : empreinte SHA2 sur 64 caractères hexadécimaux (SHA-256)
-- -------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS utilisateur (
  id        int NOT NULL AUTO_INCREMENT,
  login     varchar(50)  NOT NULL UNIQUE,
  mdp       char(64)     NOT NULL,
  nom       varchar(50)  NOT NULL,
  prenom    varchar(50)  NOT NULL,
  idService varchar(5)   NOT NULL,
  PRIMARY KEY (id),
  KEY idx_utilisateur_service (idService),
  CONSTRAINT fk_utilisateur_service
    FOREIGN KEY (idService) REFERENCES service (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- -------------------------------------------------------------------------
-- 3. Jeux de tests : un compte par service.  Mot de passe = login.
--    Hash calculé directement par MySQL via SHA2(login, 256).
-- -------------------------------------------------------------------------
INSERT IGNORE INTO utilisateur (login, mdp, nom, prenom, idService) VALUES
  ('admin',    SHA2('admin',    256), 'Roo',    'Admin',  '4'),
  ('alice',    SHA2('alice',    256), 'Martin', 'Alice',  '1'),
  ('bob',      SHA2('bob',      256), 'Durand', 'Bob',    '2'),
  ('claire',   SHA2('claire',   256), 'Petit',  'Claire', '3');

COMMIT;
