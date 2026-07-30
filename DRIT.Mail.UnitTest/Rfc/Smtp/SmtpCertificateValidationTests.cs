namespace DRIT.Mail.Rfc.Smtp.UnitTest
{
    using System.Net.Security;
    using System.Security.Cryptography.X509Certificates;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class SmtpCertificateValidationTests
    {
        [TestMethod]
        public void AcceptAll_ReturnsTrue_ForNoErrors()
        {
            Assert.IsTrue(SmtpCertificateValidation.AcceptAll(
                null, null, null, SslPolicyErrors.None));
        }

        [TestMethod]
        public void AcceptAll_ReturnsTrue_ForChainErrors()
        {
            Assert.IsTrue(SmtpCertificateValidation.AcceptAll(
                null, null, null, SslPolicyErrors.RemoteCertificateChainErrors));
        }

        [TestMethod]
        public void AcceptAll_ReturnsTrue_ForNameMismatch()
        {
            Assert.IsTrue(SmtpCertificateValidation.AcceptAll(
                null, null, null, SslPolicyErrors.RemoteCertificateNameMismatch));
        }

        [TestMethod]
        public void AcceptAll_ReturnsTrue_ForNoCertificate()
        {
            Assert.IsTrue(SmtpCertificateValidation.AcceptAll(
                null, null, null, SslPolicyErrors.RemoteCertificateNotAvailable));
        }

        [TestMethod]
        public void AcceptAll_ReturnsTrue_ForAllErrors()
        {
            var allErrors = SslPolicyErrors.RemoteCertificateChainErrors |
                SslPolicyErrors.RemoteCertificateNameMismatch |
                SslPolicyErrors.RemoteCertificateNotAvailable;

            Assert.IsTrue(SmtpCertificateValidation.AcceptAll(
                null, null, null, allErrors));
        }

        [TestMethod]
        public void ValidateChainAndHostname_ReturnsTrue_WhenNoErrors()
        {
            Assert.IsTrue(SmtpCertificateValidation.ValidateChainAndHostname(
                null, null, null, SslPolicyErrors.None));
        }

        [TestMethod]
        public void ValidateChainAndHostname_ReturnsFalse_ForChainErrors()
        {
            Assert.IsFalse(SmtpCertificateValidation.ValidateChainAndHostname(
                null, null, null, SslPolicyErrors.RemoteCertificateChainErrors));
        }

        [TestMethod]
        public void ValidateChainAndHostname_ReturnsFalse_ForNameMismatch()
        {
            Assert.IsFalse(SmtpCertificateValidation.ValidateChainAndHostname(
                null, null, null, SslPolicyErrors.RemoteCertificateNameMismatch));
        }

        [TestMethod]
        public void ValidateChainAndHostname_ReturnsFalse_ForNoCertificate()
        {
            Assert.IsFalse(SmtpCertificateValidation.ValidateChainAndHostname(
                null, null, null, SslPolicyErrors.RemoteCertificateNotAvailable));
        }

        [TestMethod]
        public void ValidateChainAndHostname_ReturnsFalse_ForMultipleErrors()
        {
            var multipleErrors = SslPolicyErrors.RemoteCertificateChainErrors |
                SslPolicyErrors.RemoteCertificateNameMismatch;

            Assert.IsFalse(SmtpCertificateValidation.ValidateChainAndHostname(
                null, null, null, multipleErrors));
        }
    }
}