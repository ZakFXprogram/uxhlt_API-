using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MediaTekDocuments.dal;
using MediaTekDocuments.model;

namespace MediaTekDocuments.view
{
    /// <summary>
    /// Mission 2 — Onglets « Commandes de livres », « Commandes de DVD »,
    /// « Commandes de revues ». Tout est construit programmatiquement pour
    /// ne pas perturber le concepteur du formulaire principal.
    /// </summary>
    public partial class FrmMediatek
    {
        // ------------------------------------------------------------------
        // Champs partagés
        // ------------------------------------------------------------------
        private List<Suivi> lesSuivisCache;

        // Onglet commandes livres
        private TabPage tabCommandesLivres;
        private TextBox txbCmdLivreNum;
        private Button btnCmdLivreRechercher;
        private TextBox txbCmdLivreTitre, txbCmdLivreAuteur;
        private DataGridView dgvCmdLivre;
        private readonly BindingSource bdgCmdLivre = new BindingSource();
        private List<CommandeDocument> lesCmdLivreCourant = new List<CommandeDocument>();
        private DateTimePicker dtpCmdLivreDate;
        private TextBox txbCmdLivreMontant, txbCmdLivreNbEx;
        private Button btnCmdLivreAjouter, btnCmdLivreModifier, btnCmdLivreSupprimer;
        private ComboBox cbxCmdLivreSuivi;

        // Onglet commandes DVD
        private TabPage tabCommandesDvd;
        private TextBox txbCmdDvdNum;
        private Button btnCmdDvdRechercher;
        private TextBox txbCmdDvdTitre, txbCmdDvdRealisateur;
        private DataGridView dgvCmdDvd;
        private readonly BindingSource bdgCmdDvd = new BindingSource();
        private List<CommandeDocument> lesCmdDvdCourant = new List<CommandeDocument>();
        private DateTimePicker dtpCmdDvdDate;
        private TextBox txbCmdDvdMontant, txbCmdDvdNbEx;
        private Button btnCmdDvdAjouter, btnCmdDvdModifier, btnCmdDvdSupprimer;
        private ComboBox cbxCmdDvdSuivi;

        // Onglet commandes revues
        private TabPage tabCommandesRevues;
        private TextBox txbCmdRevueNum;
        private Button btnCmdRevueRechercher;
        private TextBox txbCmdRevueTitre, txbCmdRevuePeriodicite;
        private DataGridView dgvCmdRevue;
        private readonly BindingSource bdgCmdRevue = new BindingSource();
        private List<Abonnement> lesAbonnementsCourant = new List<Abonnement>();
        private DateTimePicker dtpCmdRevueDate, dtpCmdRevueFin;
        private TextBox txbCmdRevueMontant;
        private Button btnCmdRevueAjouter, btnCmdRevueSupprimer;

        // ------------------------------------------------------------------
        // Initialisation appelée depuis le constructeur (après InitializeComponent)
        // ------------------------------------------------------------------
        private void InitMission2Tabs()
        {
            tabCommandesLivres = BuildTabCommandesDocument(
                "Commandes Livres",
                ref txbCmdLivreNum, ref btnCmdLivreRechercher,
                ref txbCmdLivreTitre, ref txbCmdLivreAuteur, "Auteur :",
                ref dgvCmdLivre, ref dtpCmdLivreDate, ref txbCmdLivreMontant,
                ref txbCmdLivreNbEx, ref cbxCmdLivreSuivi,
                ref btnCmdLivreAjouter, ref btnCmdLivreModifier, ref btnCmdLivreSupprimer);
            btnCmdLivreRechercher.Click += BtnCmdLivreRechercher_Click;
            btnCmdLivreAjouter.Click += BtnCmdLivreAjouter_Click;
            btnCmdLivreModifier.Click += BtnCmdLivreModifier_Click;
            btnCmdLivreSupprimer.Click += BtnCmdLivreSupprimer_Click;
            dgvCmdLivre.ColumnHeaderMouseClick += DgvCmdLivre_ColumnHeaderMouseClick;
            tabOngletsApplication.TabPages.Add(tabCommandesLivres);

            tabCommandesDvd = BuildTabCommandesDocument(
                "Commandes DVD",
                ref txbCmdDvdNum, ref btnCmdDvdRechercher,
                ref txbCmdDvdTitre, ref txbCmdDvdRealisateur, "Réalisateur :",
                ref dgvCmdDvd, ref dtpCmdDvdDate, ref txbCmdDvdMontant,
                ref txbCmdDvdNbEx, ref cbxCmdDvdSuivi,
                ref btnCmdDvdAjouter, ref btnCmdDvdModifier, ref btnCmdDvdSupprimer);
            btnCmdDvdRechercher.Click += BtnCmdDvdRechercher_Click;
            btnCmdDvdAjouter.Click += BtnCmdDvdAjouter_Click;
            btnCmdDvdModifier.Click += BtnCmdDvdModifier_Click;
            btnCmdDvdSupprimer.Click += BtnCmdDvdSupprimer_Click;
            dgvCmdDvd.ColumnHeaderMouseClick += DgvCmdDvd_ColumnHeaderMouseClick;
            tabOngletsApplication.TabPages.Add(tabCommandesDvd);

            tabCommandesRevues = BuildTabCommandesRevues();
            tabOngletsApplication.TabPages.Add(tabCommandesRevues);
        }

        // ==================================================================
        // Construction visuelle générique d'un onglet commandes livre/dvd
        // ==================================================================
        private TabPage BuildTabCommandesDocument(string titre,
            ref TextBox txbNum, ref Button btnRech,
            ref TextBox txbTitre, ref TextBox txbAutre, string libelleAutre,
            ref DataGridView dgv, ref DateTimePicker dtp,
            ref TextBox txbMontant, ref TextBox txbNbEx,
            ref ComboBox cbxSuivi,
            ref Button btnAjouter, ref Button btnModifier, ref Button btnSupprimer)
        {
            TabPage tab = new TabPage(titre) { UseVisualStyleBackColor = true };

            // --- Recherche document
            GroupBox grpRech = new GroupBox
            {
                Text = "Recherche document",
                Location = new Point(10, 10),
                Size = new Size(400, 110)
            };
            grpRech.Controls.Add(new Label { Text = "Numéro :", Location = new Point(10, 30), AutoSize = true });
            txbNum = new TextBox { Location = new Point(80, 27), Width = 120 };
            grpRech.Controls.Add(txbNum);
            btnRech = new Button { Text = "Rechercher", Location = new Point(210, 25), Width = 100 };
            grpRech.Controls.Add(btnRech);
            grpRech.Controls.Add(new Label { Text = "Titre :", Location = new Point(10, 65), AutoSize = true });
            txbTitre = new TextBox { Location = new Point(80, 62), Width = 300, ReadOnly = true };
            grpRech.Controls.Add(txbTitre);
            tab.Controls.Add(grpRech);

            // --- Infos additionnelles (auteur ou réalisateur)
            GroupBox grpInfos = new GroupBox
            {
                Text = "Infos",
                Location = new Point(420, 10),
                Size = new Size(430, 110)
            };
            grpInfos.Controls.Add(new Label { Text = libelleAutre, Location = new Point(10, 35), AutoSize = true });
            txbAutre = new TextBox { Location = new Point(110, 32), Width = 300, ReadOnly = true };
            grpInfos.Controls.Add(txbAutre);
            tab.Controls.Add(grpInfos);

            // --- Liste des commandes
            dgv = new DataGridView
            {
                Location = new Point(10, 130),
                Size = new Size(840, 250),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
            };
            tab.Controls.Add(dgv);

            // --- Saisie nouvelle commande
            GroupBox grpAjout = new GroupBox
            {
                Text = "Nouvelle commande",
                Location = new Point(10, 390),
                Size = new Size(560, 130)
            };
            grpAjout.Controls.Add(new Label { Text = "Date :", Location = new Point(10, 30), AutoSize = true });
            dtp = new DateTimePicker { Location = new Point(80, 25), Width = 140, Format = DateTimePickerFormat.Short };
            grpAjout.Controls.Add(dtp);
            grpAjout.Controls.Add(new Label { Text = "Montant :", Location = new Point(240, 30), AutoSize = true });
            txbMontant = new TextBox { Location = new Point(310, 27), Width = 80 };
            grpAjout.Controls.Add(txbMontant);
            grpAjout.Controls.Add(new Label { Text = "Nb ex. :", Location = new Point(410, 30), AutoSize = true });
            txbNbEx = new TextBox { Location = new Point(470, 27), Width = 60 };
            grpAjout.Controls.Add(txbNbEx);
            btnAjouter = new Button { Text = "Ajouter", Location = new Point(80, 70), Width = 120 };
            grpAjout.Controls.Add(btnAjouter);
            tab.Controls.Add(grpAjout);

            // --- Modification / suppression
            GroupBox grpModif = new GroupBox
            {
                Text = "Commande sélectionnée",
                Location = new Point(580, 390),
                Size = new Size(270, 130)
            };
            grpModif.Controls.Add(new Label { Text = "Étape :", Location = new Point(10, 30), AutoSize = true });
            cbxSuivi = new ComboBox
            {
                Location = new Point(70, 27),
                Width = 180,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            grpModif.Controls.Add(cbxSuivi);
            btnModifier = new Button { Text = "Modifier étape", Location = new Point(10, 70), Width = 120 };
            grpModif.Controls.Add(btnModifier);
            btnSupprimer = new Button { Text = "Supprimer", Location = new Point(140, 70), Width = 110 };
            grpModif.Controls.Add(btnSupprimer);
            tab.Controls.Add(grpModif);

            return tab;
        }

        // ==================================================================
        // Construction visuelle de l'onglet commandes revues
        // ==================================================================
        private TabPage BuildTabCommandesRevues()
        {
            TabPage tab = new TabPage("Commandes Revues") { UseVisualStyleBackColor = true };

            GroupBox grpRech = new GroupBox
            {
                Text = "Recherche revue",
                Location = new Point(10, 10),
                Size = new Size(400, 110)
            };
            grpRech.Controls.Add(new Label { Text = "Numéro :", Location = new Point(10, 30), AutoSize = true });
            txbCmdRevueNum = new TextBox { Location = new Point(80, 27), Width = 120 };
            grpRech.Controls.Add(txbCmdRevueNum);
            btnCmdRevueRechercher = new Button { Text = "Rechercher", Location = new Point(210, 25), Width = 100 };
            grpRech.Controls.Add(btnCmdRevueRechercher);
            grpRech.Controls.Add(new Label { Text = "Titre :", Location = new Point(10, 65), AutoSize = true });
            txbCmdRevueTitre = new TextBox { Location = new Point(80, 62), Width = 300, ReadOnly = true };
            grpRech.Controls.Add(txbCmdRevueTitre);
            tab.Controls.Add(grpRech);

            GroupBox grpInfos = new GroupBox
            {
                Text = "Infos",
                Location = new Point(420, 10),
                Size = new Size(430, 110)
            };
            grpInfos.Controls.Add(new Label { Text = "Périodicité :", Location = new Point(10, 35), AutoSize = true });
            txbCmdRevuePeriodicite = new TextBox { Location = new Point(110, 32), Width = 100, ReadOnly = true };
            grpInfos.Controls.Add(txbCmdRevuePeriodicite);
            tab.Controls.Add(grpInfos);

            dgvCmdRevue = new DataGridView
            {
                Location = new Point(10, 130),
                Size = new Size(840, 250),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
            };
            dgvCmdRevue.ColumnHeaderMouseClick += DgvCmdRevue_ColumnHeaderMouseClick;
            tab.Controls.Add(dgvCmdRevue);

            GroupBox grpAjout = new GroupBox
            {
                Text = "Nouvel abonnement / renouvellement",
                Location = new Point(10, 390),
                Size = new Size(560, 130)
            };
            grpAjout.Controls.Add(new Label { Text = "Date :", Location = new Point(10, 30), AutoSize = true });
            dtpCmdRevueDate = new DateTimePicker { Location = new Point(80, 25), Width = 140, Format = DateTimePickerFormat.Short };
            grpAjout.Controls.Add(dtpCmdRevueDate);
            grpAjout.Controls.Add(new Label { Text = "Montant :", Location = new Point(240, 30), AutoSize = true });
            txbCmdRevueMontant = new TextBox { Location = new Point(310, 27), Width = 80 };
            grpAjout.Controls.Add(txbCmdRevueMontant);
            grpAjout.Controls.Add(new Label { Text = "Fin abo. :", Location = new Point(10, 70), AutoSize = true });
            dtpCmdRevueFin = new DateTimePicker { Location = new Point(80, 65), Width = 140, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddYears(1) };
            grpAjout.Controls.Add(dtpCmdRevueFin);
            btnCmdRevueAjouter = new Button { Text = "Ajouter", Location = new Point(240, 65), Width = 120 };
            grpAjout.Controls.Add(btnCmdRevueAjouter);
            tab.Controls.Add(grpAjout);

            GroupBox grpSuppr = new GroupBox
            {
                Text = "Abonnement sélectionné",
                Location = new Point(580, 390),
                Size = new Size(270, 130)
            };
            btnCmdRevueSupprimer = new Button { Text = "Supprimer", Location = new Point(10, 30), Width = 240 };
            grpSuppr.Controls.Add(btnCmdRevueSupprimer);
            tab.Controls.Add(grpSuppr);

            btnCmdRevueRechercher.Click += BtnCmdRevueRechercher_Click;
            btnCmdRevueAjouter.Click += BtnCmdRevueAjouter_Click;
            btnCmdRevueSupprimer.Click += BtnCmdRevueSupprimer_Click;

            return tab;
        }

        // ==================================================================
        // Helpers
        // ==================================================================
        private List<Suivi> ChargerSuivis()
        {
            if (lesSuivisCache == null)
            {
                lesSuivisCache = controller.GetAllSuivis() ?? new List<Suivi>();
            }
            return lesSuivisCache;
        }

        private void RemplirCbxSuivi(ComboBox cbx)
        {
            cbx.Items.Clear();
            foreach (Suivi s in ChargerSuivis())
            {
                cbx.Items.Add(s);
            }
        }

        private static bool TryParseMontant(string txt, out double valeur)
        {
            return double.TryParse(txt.Replace(',', '.'),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out valeur)
                || double.TryParse(txt, out valeur);
        }

        private void AfficheCmdLivre(List<CommandeDocument> data, DataGridView dgv, BindingSource bs)
        {
            bs.DataSource = data
                .Select(c => new
                {
                    c.Id,
                    Date = c.DateCommande.ToShortDateString(),
                    c.Montant,
                    NbExemplaire = c.NbExemplaire,
                    Suivi = c.LibelleSuivi
                })
                .ToList();
            dgv.DataSource = bs;
            if (dgv.Columns.Contains("Id"))
            {
                dgv.Columns["Id"].Visible = false;
            }
        }

        private CommandeDocument SelCmd(DataGridView dgv, List<CommandeDocument> source)
        {
            if (dgv.CurrentRow == null) return null;
            string id = (string)dgv.CurrentRow.Cells["Id"].Value;
            return source.FirstOrDefault(x => x.Id == id);
        }

        // ==================================================================
        // Onglet COMMANDES LIVRES — handlers
        // ==================================================================
        private void BtnCmdLivreRechercher_Click(object sender, EventArgs e)
        {
            string id = txbCmdLivreNum.Text.Trim();
            if (id == "") { MessageBox.Show("Saisir un numéro de livre."); return; }
            if (lesLivres == null || lesLivres.Count == 0)
            {
                lesLivres = controller.GetAllLivres();
            }
            Livre livre = lesLivres.Find(x => x.Id == id);
            if (livre == null)
            {
                MessageBox.Show("Numéro de livre introuvable.", "Information");
                txbCmdLivreTitre.Text = ""; txbCmdLivreAuteur.Text = "";
                lesCmdLivreCourant = new List<CommandeDocument>();
                AfficheCmdLivre(lesCmdLivreCourant, dgvCmdLivre, bdgCmdLivre);
                return;
            }
            txbCmdLivreTitre.Text = livre.Titre;
            txbCmdLivreAuteur.Text = livre.Auteur;
            lesCmdLivreCourant = controller.GetCommandesDocument(id) ?? new List<CommandeDocument>();
            AfficheCmdLivre(lesCmdLivreCourant, dgvCmdLivre, bdgCmdLivre);
            RemplirCbxSuivi(cbxCmdLivreSuivi);
        }

        private void BtnCmdLivreAjouter_Click(object sender, EventArgs e)
        {
            string idLivre = txbCmdLivreNum.Text.Trim();
            if (idLivre == "" || txbCmdLivreTitre.Text == "")
            {
                MessageBox.Show("Veuillez d'abord rechercher un livre.", "Information");
                return;
            }
            if (!TryParseMontant(txbCmdLivreMontant.Text, out double montant) || montant < 0)
            {
                MessageBox.Show("Montant invalide.", "Information"); return;
            }
            if (!int.TryParse(txbCmdLivreNbEx.Text, out int nb) || nb <= 0)
            {
                MessageBox.Show("Nombre d'exemplaires invalide.", "Information"); return;
            }
            if (controller.CreerCommandeDocument(dtpCmdLivreDate.Value, montant, nb, idLivre))
            {
                txbCmdLivreMontant.Text = ""; txbCmdLivreNbEx.Text = "";
                BtnCmdLivreRechercher_Click(sender, e);
            }
            else
            {
                MessageBox.Show("Échec de l'ajout de la commande.", "Erreur");
            }
        }

        private void BtnCmdLivreModifier_Click(object sender, EventArgs e)
        {
            CommandeDocument cmd = SelCmd(dgvCmdLivre, lesCmdLivreCourant);
            if (cmd == null) { MessageBox.Show("Sélectionner une commande."); return; }
            if (!(cbxCmdLivreSuivi.SelectedItem is Suivi nouv)) { MessageBox.Show("Choisir une étape."); return; }
            if (!controller.ModifierSuiviCommande(cmd.Id, nouv.Id))
            {
                MessageBox.Show(
                    "Modification refusée.\nRappel des règles :\n" +
                    "• une commande livrée ou réglée ne peut pas revenir en cours / relancée ;\n" +
                    "• une commande doit être livrée avant d'être réglée.",
                    "Refus");
                return;
            }
            BtnCmdLivreRechercher_Click(sender, e);
        }

        private void BtnCmdLivreSupprimer_Click(object sender, EventArgs e)
        {
            CommandeDocument cmd = SelCmd(dgvCmdLivre, lesCmdLivreCourant);
            if (cmd == null) { MessageBox.Show("Sélectionner une commande."); return; }
            if (cmd.LibelleSuivi == "livrée" || cmd.LibelleSuivi == "réglée")
            {
                MessageBox.Show("Suppression interdite : commande livrée ou réglée.", "Refus");
                return;
            }
            if (MessageBox.Show("Confirmer la suppression de la commande " + cmd.Id + " ?",
                "Confirmation", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            if (controller.SupprimerCommandeDocument(cmd.Id))
            {
                BtnCmdLivreRechercher_Click(sender, e);
            }
            else
            {
                string detail = controller.LastEcritureMessage;
                MessageBox.Show("Échec de la suppression.\n" + detail, "Erreur");
            }
        }

        private void DgvCmdLivre_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string col = dgvCmdLivre.Columns[e.ColumnIndex].HeaderText;
            List<CommandeDocument> sorted = TrierCmdDocument(lesCmdLivreCourant, col);
            AfficheCmdLivre(sorted, dgvCmdLivre, bdgCmdLivre);
        }

        private static List<CommandeDocument> TrierCmdDocument(List<CommandeDocument> data, string col)
        {
            switch (col)
            {
                case "Date":         return data.OrderByDescending(c => c.DateCommande).ToList();
                case "Montant":      return data.OrderBy(c => c.Montant).ToList();
                case "NbExemplaire": return data.OrderBy(c => c.NbExemplaire).ToList();
                case "Suivi":        return data.OrderBy(c => c.LibelleSuivi).ToList();
                default:             return data;
            }
        }

        // ==================================================================
        // Onglet COMMANDES DVD — handlers (identiques, source = lesDvd)
        // ==================================================================
        private void BtnCmdDvdRechercher_Click(object sender, EventArgs e)
        {
            string id = txbCmdDvdNum.Text.Trim();
            if (id == "") { MessageBox.Show("Saisir un numéro de DVD."); return; }
            if (lesDvd == null || lesDvd.Count == 0)
            {
                lesDvd = controller.GetAllDvd();
            }
            Dvd dvd = lesDvd.Find(x => x.Id == id);
            if (dvd == null)
            {
                MessageBox.Show("Numéro de DVD introuvable.", "Information");
                txbCmdDvdTitre.Text = ""; txbCmdDvdRealisateur.Text = "";
                lesCmdDvdCourant = new List<CommandeDocument>();
                AfficheCmdLivre(lesCmdDvdCourant, dgvCmdDvd, bdgCmdDvd);
                return;
            }
            txbCmdDvdTitre.Text = dvd.Titre;
            txbCmdDvdRealisateur.Text = dvd.Realisateur;
            lesCmdDvdCourant = controller.GetCommandesDocument(id) ?? new List<CommandeDocument>();
            AfficheCmdLivre(lesCmdDvdCourant, dgvCmdDvd, bdgCmdDvd);
            RemplirCbxSuivi(cbxCmdDvdSuivi);
        }

        private void BtnCmdDvdAjouter_Click(object sender, EventArgs e)
        {
            string idDvd = txbCmdDvdNum.Text.Trim();
            if (idDvd == "" || txbCmdDvdTitre.Text == "")
            {
                MessageBox.Show("Veuillez d'abord rechercher un DVD.", "Information"); return;
            }
            if (!TryParseMontant(txbCmdDvdMontant.Text, out double montant) || montant < 0)
            {
                MessageBox.Show("Montant invalide.", "Information"); return;
            }
            if (!int.TryParse(txbCmdDvdNbEx.Text, out int nb) || nb <= 0)
            {
                MessageBox.Show("Nombre d'exemplaires invalide.", "Information"); return;
            }
            if (controller.CreerCommandeDocument(dtpCmdDvdDate.Value, montant, nb, idDvd))
            {
                txbCmdDvdMontant.Text = ""; txbCmdDvdNbEx.Text = "";
                BtnCmdDvdRechercher_Click(sender, e);
            }
            else
            {
                MessageBox.Show("Échec de l'ajout de la commande.", "Erreur");
            }
        }

        private void BtnCmdDvdModifier_Click(object sender, EventArgs e)
        {
            CommandeDocument cmd = SelCmd(dgvCmdDvd, lesCmdDvdCourant);
            if (cmd == null) { MessageBox.Show("Sélectionner une commande."); return; }
            if (!(cbxCmdDvdSuivi.SelectedItem is Suivi nouv)) { MessageBox.Show("Choisir une étape."); return; }
            if (!controller.ModifierSuiviCommande(cmd.Id, nouv.Id))
            {
                MessageBox.Show(
                    "Modification refusée.\nRappel des règles :\n" +
                    "• une commande livrée ou réglée ne peut pas revenir en cours / relancée ;\n" +
                    "• une commande doit être livrée avant d'être réglée.",
                    "Refus");
                return;
            }
            BtnCmdDvdRechercher_Click(sender, e);
        }

        private void BtnCmdDvdSupprimer_Click(object sender, EventArgs e)
        {
            CommandeDocument cmd = SelCmd(dgvCmdDvd, lesCmdDvdCourant);
            if (cmd == null) { MessageBox.Show("Sélectionner une commande."); return; }
            if (cmd.LibelleSuivi == "livrée" || cmd.LibelleSuivi == "réglée")
            {
                MessageBox.Show("Suppression interdite : commande livrée ou réglée.", "Refus");
                return;
            }
            if (MessageBox.Show("Confirmer la suppression de la commande " + cmd.Id + " ?",
                "Confirmation", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            if (controller.SupprimerCommandeDocument(cmd.Id))
            {
                BtnCmdDvdRechercher_Click(sender, e);
            }
            else
            {
                string detail = controller.LastEcritureMessage;
                MessageBox.Show("Échec de la suppression.\n" + detail, "Erreur");
            }
        }

        private void DgvCmdDvd_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string col = dgvCmdDvd.Columns[e.ColumnIndex].HeaderText;
            AfficheCmdLivre(TrierCmdDocument(lesCmdDvdCourant, col), dgvCmdDvd, bdgCmdDvd);
        }

        // ==================================================================
        // Onglet COMMANDES REVUES — handlers
        // ==================================================================
        private void AfficheAbonnements(List<Abonnement> data)
        {
            bdgCmdRevue.DataSource = data
                .Select(a => new
                {
                    a.Id,
                    Date = a.DateCommande.ToShortDateString(),
                    a.Montant,
                    FinAbo = a.DateFinAbonnement.ToShortDateString()
                })
                .ToList();
            dgvCmdRevue.DataSource = bdgCmdRevue;
            if (dgvCmdRevue.Columns.Contains("Id"))
            {
                dgvCmdRevue.Columns["Id"].Visible = false;
            }
        }

        private void BtnCmdRevueRechercher_Click(object sender, EventArgs e)
        {
            string id = txbCmdRevueNum.Text.Trim();
            if (id == "") { MessageBox.Show("Saisir un numéro de revue."); return; }
            if (lesRevues == null || lesRevues.Count == 0)
            {
                lesRevues = controller.GetAllRevues();
            }
            Revue revue = lesRevues.Find(x => x.Id == id);
            if (revue == null)
            {
                MessageBox.Show("Numéro de revue introuvable.", "Information");
                txbCmdRevueTitre.Text = ""; txbCmdRevuePeriodicite.Text = "";
                lesAbonnementsCourant = new List<Abonnement>();
                AfficheAbonnements(lesAbonnementsCourant);
                return;
            }
            txbCmdRevueTitre.Text = revue.Titre;
            txbCmdRevuePeriodicite.Text = revue.Periodicite;
            lesAbonnementsCourant = controller.GetAbonnementsRevue(id) ?? new List<Abonnement>();
            AfficheAbonnements(lesAbonnementsCourant);
        }

        private void BtnCmdRevueAjouter_Click(object sender, EventArgs e)
        {
            string idRevue = txbCmdRevueNum.Text.Trim();
            if (idRevue == "" || txbCmdRevueTitre.Text == "")
            {
                MessageBox.Show("Veuillez d'abord rechercher une revue.", "Information"); return;
            }
            if (!TryParseMontant(txbCmdRevueMontant.Text, out double montant) || montant < 0)
            {
                MessageBox.Show("Montant invalide.", "Information"); return;
            }
            if (dtpCmdRevueFin.Value.Date <= dtpCmdRevueDate.Value.Date)
            {
                MessageBox.Show("La date de fin d'abonnement doit être postérieure à la date de commande.",
                    "Information");
                return;
            }
            if (controller.CreerAbonnement(dtpCmdRevueDate.Value, montant, dtpCmdRevueFin.Value, idRevue))
            {
                txbCmdRevueMontant.Text = "";
                BtnCmdRevueRechercher_Click(sender, e);
            }
            else
            {
                MessageBox.Show("Échec de l'ajout de l'abonnement.", "Erreur");
            }
        }

        private void BtnCmdRevueSupprimer_Click(object sender, EventArgs e)
        {
            if (dgvCmdRevue.CurrentRow == null) { MessageBox.Show("Sélectionner un abonnement."); return; }
            string id = (string)dgvCmdRevue.CurrentRow.Cells["Id"].Value;
            Abonnement abo = lesAbonnementsCourant.FirstOrDefault(x => x.Id == id);
            if (abo == null) return;

            if (MessageBox.Show("Confirmer la suppression de l'abonnement " + abo.Id + " ?",
                "Confirmation", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            var res = controller.SupprimerAbonnement(abo.Id);
            switch (res)
            {
                case Access.ResultatSuppressionAbonnement.Supprime:
                    BtnCmdRevueRechercher_Click(sender, e);
                    break;
                case Access.ResultatSuppressionAbonnement.RefuseExemplairePresent:
                    MessageBox.Show(
                        "Suppression refusée : au moins un exemplaire de la revue a été reçu " +
                        "pendant la période de cet abonnement.",
                        "Refus");
                    break;
                default:
                    MessageBox.Show("Erreur lors de la suppression.", "Erreur");
                    break;
            }
        }

        private void DgvCmdRevue_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string col = dgvCmdRevue.Columns[e.ColumnIndex].HeaderText;
            List<Abonnement> sorted;
            switch (col)
            {
                case "Date":    sorted = lesAbonnementsCourant.OrderByDescending(a => a.DateCommande).ToList(); break;
                case "Montant": sorted = lesAbonnementsCourant.OrderBy(a => a.Montant).ToList(); break;
                case "FinAbo":  sorted = lesAbonnementsCourant.OrderBy(a => a.DateFinAbonnement).ToList(); break;
                default:        sorted = lesAbonnementsCourant; break;
            }
            AfficheAbonnements(sorted);
        }
    }
}
