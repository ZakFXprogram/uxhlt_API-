using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MediaTekDocuments.controller;
using MediaTekDocuments.model;

namespace MediaTekDocuments.view
{
    /// <summary>
    /// Petite fenêtre générique de saisie / modification d'un document
    /// (Livre, DVD ou Revue). Conçue pour l'usage Administrateur (bonus
    /// hors-mission). Construite par code — pas de Designer associé.
    /// </summary>
    internal class FrmSaisieDocument : Form
    {
        public enum TypeDoc { Livre, Dvd, Revue }

        private readonly TypeDoc type;
        private readonly bool modification;
        private readonly FrmMediatekController controller;

        private readonly TextBox txtId = new TextBox();
        private readonly TextBox txtTitre = new TextBox();
        private readonly TextBox txtImage = new TextBox();
        private readonly ComboBox cbxGenre = new ComboBox();
        private readonly ComboBox cbxPublic = new ComboBox();
        private readonly ComboBox cbxRayon = new ComboBox();

        // Livre
        private readonly TextBox txtIsbn = new TextBox();
        private readonly TextBox txtAuteur = new TextBox();
        private readonly TextBox txtCollection = new TextBox();
        // DVD
        private readonly TextBox txtRealisateur = new TextBox();
        private readonly TextBox txtSynopsis = new TextBox();
        private readonly NumericUpDown numDuree = new NumericUpDown();
        // Revue
        private readonly TextBox txtPeriodicite = new TextBox();
        private readonly NumericUpDown numDelai = new NumericUpDown();

        public Livre LivreSaisi { get; private set; }
        public Dvd DvdSaisi { get; private set; }
        public Revue RevueSaisie { get; private set; }

        public FrmSaisieDocument(FrmMediatekController controller, TypeDoc type, object existant)
        {
            this.controller = controller;
            this.type = type;
            this.modification = existant != null;

            this.Text = (modification ? "Modifier " : "Ajouter ") + type.ToString();
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MinimizeBox = false;
            this.MaximizeBox = false;
            this.Size = new Size(460, 520);

            ConstruireUI();
            RemplirCombos();
            if (modification) PreRemplir(existant);
            else txtId.Text = ProposerId();
        }

        private void ConstruireUI()
        {
            int y = 10;
            void AjouterLigne(string label, Control champ, int hauteur = 22)
            {
                this.Controls.Add(new Label { Text = label, Location = new Point(10, y + 3), AutoSize = true });
                champ.Location = new Point(140, y);
                champ.Size = new Size(280, hauteur);
                this.Controls.Add(champ);
                y += hauteur + 8;
            }

            AjouterLigne("Id", txtId);
            txtId.ReadOnly = modification;
            AjouterLigne("Titre", txtTitre);
            AjouterLigne("Image (URL)", txtImage);
            AjouterLigne("Genre", cbxGenre);
            cbxGenre.DropDownStyle = ComboBoxStyle.DropDownList;
            AjouterLigne("Public", cbxPublic);
            cbxPublic.DropDownStyle = ComboBoxStyle.DropDownList;
            AjouterLigne("Rayon", cbxRayon);
            cbxRayon.DropDownStyle = ComboBoxStyle.DropDownList;

            switch (type)
            {
                case TypeDoc.Livre:
                    AjouterLigne("ISBN", txtIsbn);
                    AjouterLigne("Auteur", txtAuteur);
                    AjouterLigne("Collection", txtCollection);
                    break;
                case TypeDoc.Dvd:
                    AjouterLigne("Réalisateur", txtRealisateur);
                    AjouterLigne("Synopsis", txtSynopsis, 60);
                    txtSynopsis.Multiline = true;
                    txtSynopsis.ScrollBars = ScrollBars.Vertical;
                    numDuree.Maximum = 100000;
                    AjouterLigne("Durée (min)", numDuree);
                    break;
                case TypeDoc.Revue:
                    AjouterLigne("Périodicité", txtPeriodicite);
                    numDelai.Maximum = 10000;
                    AjouterLigne("Délai mise à dispo (j)", numDelai);
                    break;
            }

            Button btnOk = new Button { Text = "Valider", Location = new Point(240, y + 10), Width = 90, DialogResult = DialogResult.OK };
            Button btnCancel = new Button { Text = "Annuler", Location = new Point(335, y + 10), Width = 90, DialogResult = DialogResult.Cancel };
            btnOk.Click += BtnOk_Click;
            this.Controls.Add(btnOk);
            this.Controls.Add(btnCancel);
            this.AcceptButton = btnOk;
            this.CancelButton = btnCancel;
            this.Height = y + 80;
        }

        private void RemplirCombos()
        {
            cbxGenre.DisplayMember = "Libelle";
            cbxGenre.ValueMember = "Id";
            cbxGenre.DataSource = controller.GetAllGenres();
            cbxPublic.DisplayMember = "Libelle";
            cbxPublic.ValueMember = "Id";
            cbxPublic.DataSource = controller.GetAllPublics();
            cbxRayon.DisplayMember = "Libelle";
            cbxRayon.ValueMember = "Id";
            cbxRayon.DataSource = controller.GetAllRayons();
            cbxGenre.SelectedIndex = -1;
            cbxPublic.SelectedIndex = -1;
            cbxRayon.SelectedIndex = -1;
        }

        private void PreRemplir(object existant)
        {
            switch (existant)
            {
                case Livre l:
                    txtId.Text = l.Id; txtTitre.Text = l.Titre; txtImage.Text = l.Image;
                    cbxGenre.SelectedValue = l.IdGenre; cbxPublic.SelectedValue = l.IdPublic; cbxRayon.SelectedValue = l.IdRayon;
                    txtIsbn.Text = l.Isbn; txtAuteur.Text = l.Auteur; txtCollection.Text = l.Collection;
                    break;
                case Dvd d:
                    txtId.Text = d.Id; txtTitre.Text = d.Titre; txtImage.Text = d.Image;
                    cbxGenre.SelectedValue = d.IdGenre; cbxPublic.SelectedValue = d.IdPublic; cbxRayon.SelectedValue = d.IdRayon;
                    txtRealisateur.Text = d.Realisateur; txtSynopsis.Text = d.Synopsis; numDuree.Value = d.Duree;
                    break;
                case Revue r:
                    txtId.Text = r.Id; txtTitre.Text = r.Titre; txtImage.Text = r.Image;
                    cbxGenre.SelectedValue = r.IdGenre; cbxPublic.SelectedValue = r.IdPublic; cbxRayon.SelectedValue = r.IdRayon;
                    txtPeriodicite.Text = r.Periodicite; numDelai.Value = r.DelaiMiseADispo;
                    break;
            }
        }

        /// <summary>Propose un id libre (max+1) selon le type.</summary>
        private string ProposerId()
        {
            int max = 0;
            switch (type)
            {
                case TypeDoc.Livre:
                    foreach (var l in controller.GetAllLivres())
                        if (int.TryParse(l.Id, out int n) && n < 10000 && n > max) max = n;
                    if (max < 1) max = 0;
                    return (max + 1).ToString("D5");
                case TypeDoc.Revue:
                    foreach (var r in controller.GetAllRevues())
                        if (int.TryParse(r.Id, out int n) && n >= 10000 && n < 20000 && n > max) max = n;
                    if (max == 0) max = 10000;
                    return (max + 1).ToString("D5");
                case TypeDoc.Dvd:
                    foreach (var d in controller.GetAllDvd())
                        if (int.TryParse(d.Id, out int n) && n >= 20000 && n < 30000 && n > max) max = n;
                    if (max == 0) max = 20000;
                    return (max + 1).ToString("D5");
            }
            return "";
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text) || string.IsNullOrWhiteSpace(txtTitre.Text)
                || cbxGenre.SelectedValue == null || cbxPublic.SelectedValue == null || cbxRayon.SelectedValue == null)
            {
                MessageBox.Show("Id, Titre, Genre, Public et Rayon sont obligatoires.",
                    "Champs manquants", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None;
                return;
            }

            string id = txtId.Text.Trim();
            string titre = txtTitre.Text.Trim();
            string image = txtImage.Text.Trim();
            string idGenre = cbxGenre.SelectedValue.ToString();
            string libGenre = (cbxGenre.SelectedItem as Categorie)?.Libelle ?? "";
            string idPublic = cbxPublic.SelectedValue.ToString();
            string libPublic = (cbxPublic.SelectedItem as Categorie)?.Libelle ?? "";
            string idRayon = cbxRayon.SelectedValue.ToString();
            string libRayon = (cbxRayon.SelectedItem as Categorie)?.Libelle ?? "";

            switch (type)
            {
                case TypeDoc.Livre:
                    LivreSaisi = new Livre(id, titre, image, txtIsbn.Text.Trim(),
                        txtAuteur.Text.Trim(), txtCollection.Text.Trim(),
                        idGenre, libGenre, idPublic, libPublic, idRayon, libRayon);
                    break;
                case TypeDoc.Dvd:
                    DvdSaisi = new Dvd(id, titre, image, (int)numDuree.Value,
                        txtRealisateur.Text.Trim(), txtSynopsis.Text.Trim(),
                        idGenre, libGenre, idPublic, libPublic, idRayon, libRayon);
                    break;
                case TypeDoc.Revue:
                    RevueSaisie = new Revue(id, titre, image,
                        idGenre, libGenre, idPublic, libPublic, idRayon, libRayon,
                        txtPeriodicite.Text.Trim(), (int)numDelai.Value);
                    break;
            }
        }
    }
}
