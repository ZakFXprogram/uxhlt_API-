using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MediaTekDocuments.model;

namespace MediaTekDocuments.view
{
    /// <summary>
    /// Petite fenêtre d'alerte affichée au démarrage : liste des
    /// abonnements dont la date de fin tombe dans les 30 jours.
    /// </summary>
    public class FrmAlerteAbonnements : Form
    {
        public FrmAlerteAbonnements(List<AbonnementExpire> abonnements)
        {
            this.Text = "Abonnements à renouveler (< 30 jours)";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(520, 360);
            this.MinimizeBox = false;
            this.MaximizeBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            Label lbl = new Label
            {
                Text = "Les abonnements suivants se terminent dans moins de 30 jours :",
                Location = new Point(10, 10),
                AutoSize = true
            };
            this.Controls.Add(lbl);

            DataGridView dgv = new DataGridView
            {
                Location = new Point(10, 40),
                Size = new Size(480, 240),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgv.DataSource = abonnements
                .OrderBy(a => a.DateFinAbonnement)
                .Select(a => new
                {
                    Titre = a.Titre,
                    FinAbonnement = a.DateFinAbonnement.ToShortDateString()
                })
                .ToList();
            this.Controls.Add(dgv);

            Button btnOk = new Button
            {
                Text = "OK",
                Location = new Point(410, 290),
                Width = 80,
                DialogResult = DialogResult.OK
            };
            btnOk.Click += (s, e) => this.Close();
            this.Controls.Add(btnOk);
            this.AcceptButton = btnOk;
        }
    }
}
