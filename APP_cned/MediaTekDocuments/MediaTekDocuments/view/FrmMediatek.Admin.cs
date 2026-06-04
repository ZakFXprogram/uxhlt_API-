using System;
using System.Drawing;
using System.Windows.Forms;
using MediaTekDocuments.model;

namespace MediaTekDocuments.view
{
    /// <summary>
    /// Bonus (hors-mission) : ajoute aux onglets Livres / DVD / Revues
    /// un encart Administrateur avec les boutons Ajouter / Modifier /
    /// Supprimer. Réservé au service Administrateur ; ne touche pas au
    /// Designer existant.
    /// </summary>
    public partial class FrmMediatek
    {
        private bool adminInitFait;

        /// <summary>Appelé depuis le constructeur après AppliquerDroits.</summary>
        private void InitAdminCatalogue()
        {
            if (adminInitFait) return;
            adminInitFait = true;
            if (utilisateurConnecte == null) return;
            if (utilisateurConnecte.LibelleService != ServiceLibelles.Administrateur) return;

            AjouterAdminPanel(tabLivres, FrmSaisieDocument.TypeDoc.Livre);
            AjouterAdminPanel(tabDvd, FrmSaisieDocument.TypeDoc.Dvd);
            AjouterAdminPanel(tabRevues, FrmSaisieDocument.TypeDoc.Revue);
        }

        private void AjouterAdminPanel(TabPage page, FrmSaisieDocument.TypeDoc type)
        {
            GroupBox grp = new GroupBox
            {
                Text = "Administration",
                Dock = DockStyle.Bottom,
                Height = 60
            };
            FlowLayoutPanel flp = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(8, 18, 8, 8),
                FlowDirection = FlowDirection.LeftToRight
            };
            Button btnAdd = new Button { Text = "Ajouter", Width = 100 };
            Button btnMod = new Button { Text = "Modifier", Width = 100 };
            Button btnDel = new Button { Text = "Supprimer", Width = 100 };
            btnAdd.Click += (s, e) => OuvrirSaisie(type, null);
            btnMod.Click += (s, e) => OuvrirSaisie(type, RecupererSelection(type));
            btnDel.Click += (s, e) => Supprimer(type, RecupererSelection(type));
            flp.Controls.Add(btnAdd);
            flp.Controls.Add(btnMod);
            flp.Controls.Add(btnDel);
            grp.Controls.Add(flp);
            page.Controls.Add(grp);
        }

        private object RecupererSelection(FrmSaisieDocument.TypeDoc type)
        {
            switch (type)
            {
                case FrmSaisieDocument.TypeDoc.Livre:
                    return (dgvLivresListe.CurrentCell != null)
                        ? bdgLivresListe.List[dgvLivresListe.CurrentCell.RowIndex]
                        : null;
                case FrmSaisieDocument.TypeDoc.Dvd:
                    return (dgvDvdListe.CurrentCell != null)
                        ? bdgDvdListe.List[dgvDvdListe.CurrentCell.RowIndex]
                        : null;
                case FrmSaisieDocument.TypeDoc.Revue:
                    return (dgvRevuesListe.CurrentCell != null)
                        ? bdgRevuesListe.List[dgvRevuesListe.CurrentCell.RowIndex]
                        : null;
            }
            return null;
        }

        private void OuvrirSaisie(FrmSaisieDocument.TypeDoc type, object existant)
        {
            if (type != FrmSaisieDocument.TypeDoc.Livre || true) { /* no-op : appel direct */ }
            using (FrmSaisieDocument frm = new FrmSaisieDocument(controller, type, existant))
            {
                if (frm.ShowDialog(this) != DialogResult.OK) return;
                bool ok = false;
                bool modif = existant != null;
                switch (type)
                {
                    case FrmSaisieDocument.TypeDoc.Livre:
                        ok = modif ? controller.ModifierLivre(frm.LivreSaisi) : controller.CreerLivre(frm.LivreSaisi);
                        break;
                    case FrmSaisieDocument.TypeDoc.Dvd:
                        ok = modif ? controller.ModifierDvd(frm.DvdSaisi) : controller.CreerDvd(frm.DvdSaisi);
                        break;
                    case FrmSaisieDocument.TypeDoc.Revue:
                        ok = modif ? controller.ModifierRevue(frm.RevueSaisie) : controller.CreerRevue(frm.RevueSaisie);
                        break;
                }
                if (ok)
                {
                    MessageBox.Show("Enregistrement effectué.", "Succès",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Rafraichir(type);
                }
                else
                {
                    MessageBox.Show("Échec : " + controller.LastEcritureMessage,
                        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Supprimer(FrmSaisieDocument.TypeDoc type, object existant)
        {
            if (existant == null)
            {
                MessageBox.Show("Aucune ligne sélectionnée.", "Suppression",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string id = ""; string titre = "";
            if (existant is Livre l) { id = l.Id; titre = l.Titre; }
            else if (existant is Dvd d) { id = d.Id; titre = d.Titre; }
            else if (existant is Revue r) { id = r.Id; titre = r.Titre; }

            if (MessageBox.Show("Supprimer définitivement « " + titre + " » (id " + id + ") ?",
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            bool ok = false;
            switch (type)
            {
                case FrmSaisieDocument.TypeDoc.Livre: ok = controller.SupprimerLivre(id); break;
                case FrmSaisieDocument.TypeDoc.Dvd: ok = controller.SupprimerDvd(id); break;
                case FrmSaisieDocument.TypeDoc.Revue: ok = controller.SupprimerRevue(id); break;
            }
            if (ok)
            {
                MessageBox.Show("Suppression effectuée.", "Succès",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Rafraichir(type);
            }
            else
            {
                MessageBox.Show("Échec : " + controller.LastEcritureMessage
                    + "\n(les exemplaires, commandes ou abonnements liés doivent être supprimés au préalable)",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Rafraichir(FrmSaisieDocument.TypeDoc type)
        {
            switch (type)
            {
                case FrmSaisieDocument.TypeDoc.Livre:
                    lesLivres = controller.GetAllLivres();
                    RemplirLivresListeComplete();
                    break;
                case FrmSaisieDocument.TypeDoc.Dvd:
                    lesDvd = controller.GetAllDvd();
                    RemplirDvdListeComplete();
                    break;
                case FrmSaisieDocument.TypeDoc.Revue:
                    lesRevues = controller.GetAllRevues();
                    RemplirRevuesListeComplete();
                    break;
            }
        }
    }
}
