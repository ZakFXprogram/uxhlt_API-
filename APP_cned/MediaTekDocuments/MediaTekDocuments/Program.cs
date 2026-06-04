using MediaTekDocuments.controller;
using MediaTekDocuments.model;
using MediaTekDocuments.view;
using System;
using System.Windows.Forms;

namespace MediaTekDocuments
{
    static class Program
    {
        /// <summary>
        /// Point d'entrée principal de l'application.
        /// Mission 4 : authentification préalable + filtrage par service.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            FrmMediatekController controller = new FrmMediatekController();

            // 1. Authentification
            Utilisateur user;
            using (FrmConnexion frmCnx = new FrmConnexion(controller))
            {
                if (frmCnx.ShowDialog() != DialogResult.OK) return;
                user = frmCnx.Utilisateur;
            }
            if (user == null) return;

            // 2. Service Culture : aucun accès
            if (user.LibelleService == ServiceLibelles.Culture)
            {
                MessageBox.Show(
                    "Aucune fonctionnalité n'est disponible pour les employés du service Culture.",
                    "Accès refusé",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            // 3. Mission 2 — alerte abonnements expirant < 30 jours
            //    (uniquement pour les profils ayant accès aux commandes)
            if (user.LibelleService != ServiceLibelles.Prets)
            {
                try
                {
                    var alerts = controller.GetAbonnementsExpiration();
                    if (alerts != null && alerts.Count > 0)
                    {
                        using (var frm = new FrmAlerteAbonnements(alerts))
                        {
                            frm.ShowDialog();
                        }
                    }
                }
                catch
                {
                    // l'alerte n'est jamais bloquante au démarrage
                }
            }

            // 4. Lancement de l'application principale
            Application.Run(new FrmMediatek(user));
        }
    }
}


