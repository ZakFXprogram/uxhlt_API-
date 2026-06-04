using System;
using System.Drawing;
using System.Windows.Forms;
using MediaTekDocuments.controller;
using MediaTekDocuments.model;

namespace MediaTekDocuments.view
{
    /// <summary>
    /// Fenêtre d'authentification affichée au démarrage (Mission 4).
    /// Construit entièrement par code, sans fichier .Designer.cs.
    /// </summary>
    public class FrmConnexion : Form
    {
        private readonly FrmMediatekController controller;
        private readonly TextBox txbLogin;
        private readonly TextBox txbPwd;
        private readonly Label lblErreur;

        /// <summary>Utilisateur authentifié si <c>DialogResult.OK</c>.</summary>
        public Utilisateur Utilisateur { get; private set; }

        internal FrmConnexion(FrmMediatekController controller)
        {
            this.controller = controller;

            this.Text = "MediaTek86 — Connexion";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(360, 220);

            Label lblTitre = new Label
            {
                Text = "Authentification",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Location = new Point(20, 15),
                AutoSize = true
            };
            this.Controls.Add(lblTitre);

            Label lblLogin = new Label { Text = "Identifiant :", Location = new Point(20, 55), AutoSize = true };
            this.Controls.Add(lblLogin);
            txbLogin = new TextBox { Location = new Point(130, 52), Width = 190 };
            this.Controls.Add(txbLogin);

            Label lblPwd = new Label { Text = "Mot de passe :", Location = new Point(20, 85), AutoSize = true };
            this.Controls.Add(lblPwd);
            txbPwd = new TextBox { Location = new Point(130, 82), Width = 190, UseSystemPasswordChar = true };
            this.Controls.Add(txbPwd);

            lblErreur = new Label
            {
                Location = new Point(20, 115),
                Size = new Size(310, 20),
                ForeColor = Color.Firebrick,
                Text = ""
            };
            this.Controls.Add(lblErreur);

            Button btnAnnuler = new Button
            {
                Text = "Annuler",
                Location = new Point(160, 145),
                Width = 75,
                DialogResult = DialogResult.Cancel
            };
            this.Controls.Add(btnAnnuler);

            Button btnOk = new Button
            {
                Text = "Connexion",
                Location = new Point(245, 145),
                Width = 80
            };
            btnOk.Click += BtnOk_Click;
            this.Controls.Add(btnOk);

            this.AcceptButton = btnOk;
            this.CancelButton = btnAnnuler;
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            string login = txbLogin.Text.Trim();
            string pwd = txbPwd.Text;
            if (login.Length == 0 || pwd.Length == 0)
            {
                lblErreur.Text = "Saisir un identifiant et un mot de passe.";
                return;
            }

            Cursor = Cursors.WaitCursor;
            Utilisateur user;
            try
            {
                user = controller.Authentifier(login, pwd);
            }
            catch (Exception ex)
            {
                lblErreur.Text = "Erreur réseau : " + ex.Message;
                Cursor = Cursors.Default;
                return;
            }
            Cursor = Cursors.Default;

            if (user == null)
            {
                lblErreur.Text = "Identifiant ou mot de passe incorrect.";
                txbPwd.Clear();
                txbPwd.Focus();
                return;
            }

            Utilisateur = user;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
