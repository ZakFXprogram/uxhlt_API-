using System;
using MediaTekDocuments.controller;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MediaTekDocuments.Tests
{
    /// <summary>
    /// Tests unitaires de FrmMediatekController.
    /// Couvre la méthode pure ParutionDansAbonnement exigée par la Mission 2.
    /// </summary>
    [TestClass]
    public class FrmMediatekControllerTests
    {
        private static readonly DateTime DateCmd = new DateTime(2026, 1, 1);
        private static readonly DateTime DateFin = new DateTime(2026, 12, 31);

        [TestMethod]
        public void ParutionDansAbonnement_DateAvant_RetourneFalse()
        {
            Assert.IsFalse(FrmMediatekController.ParutionDansAbonnement(
                DateCmd, DateFin, new DateTime(2025, 12, 31)));
        }

        [TestMethod]
        public void ParutionDansAbonnement_DateAprès_RetourneFalse()
        {
            Assert.IsFalse(FrmMediatekController.ParutionDansAbonnement(
                DateCmd, DateFin, new DateTime(2027, 1, 1)));
        }

        [TestMethod]
        public void ParutionDansAbonnement_DateAuMilieu_RetourneTrue()
        {
            Assert.IsTrue(FrmMediatekController.ParutionDansAbonnement(
                DateCmd, DateFin, new DateTime(2026, 6, 15)));
        }

        [TestMethod]
        public void ParutionDansAbonnement_DateBorneDebut_RetourneTrue()
        {
            Assert.IsTrue(FrmMediatekController.ParutionDansAbonnement(
                DateCmd, DateFin, DateCmd));
        }

        [TestMethod]
        public void ParutionDansAbonnement_DateBorneFin_RetourneTrue()
        {
            Assert.IsTrue(FrmMediatekController.ParutionDansAbonnement(
                DateCmd, DateFin, DateFin));
        }

        [TestMethod]
        public void ParutionDansAbonnement_HeureIgnoree()
        {
            // L'heure ne doit pas influencer le test : on compare des dates.
            DateTime parution = DateFin.AddHours(23).AddMinutes(59);
            Assert.IsTrue(FrmMediatekController.ParutionDansAbonnement(
                DateCmd, DateFin, parution));
        }
    }
}
