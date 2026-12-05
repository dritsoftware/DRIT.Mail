namespace DRIT.Mail.Rfc.SMime.UnitTest
{
    using System;
    using System.IO;
    using System.Security.Cryptography;
    using System.Security.Cryptography.X509Certificates;
    using System.Text;

    using DRIT.Mail.Rfc.Crypto.X509;
    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Whether the signer certificate belongs to the sender (RFC 8550 §3): the addresses of the certificate (subject
    ///     alternative name, emailAddress of the subject) against the From and Sender of the message. Reported by default;
    ///     a failure only with SMimeVerifierOptions.CheckSignerAddress.
    /// </summary>
    [TestClass]
    public class SMimeSignerAddressTests
    {
        private static X509Certificate2 Certificate(string subject, params string[] alternativeNames)
        {
            using (RSA key = RSA.Create(2048))
            {
                var request = new CertificateRequest(subject, key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                if (alternativeNames.Length > 0)
                {
                    var names = new SubjectAlternativeNameBuilder();
                    foreach (string name in alternativeNames)
                    {
                        names.AddEmailAddress(name);
                    }

                    request.CertificateExtensions.Add(names.Build());
                }

                DateTimeOffset now = DateTimeOffset.UtcNow;
                using (X509Certificate2 created = request.CreateSelfSigned(now.AddDays(-1), now.AddDays(30)))
                {
                    return new X509Certificate2(created.Export(X509ContentType.Pfx, "p"), "p", X509KeyStorageFlags.Exportable);
                }
            }
        }

        private static SMimeSigner Signer(X509Certificate2 certificate)
        {
            return new SMimeSigner(new SMimeSignerOptions
            {
                SignerCertificate = X509CertificateReader.Read(certificate.RawData),
                PrivateKey = certificate.GetRSAPrivateKey(),
                DigestAlgorithm = SMimeDigestAlgorithm.Sha256,
            });
        }

        private static MimeMessage Message(string from, string? sender = null, string? secondFrom = null)
        {
            var builder = new MimeMessageBuilder()
                .To(new MailboxAddress("bob@example.net"))
                .Subject("Signer address")
                .TextBody("Hello.");
            builder = secondFrom == null
                ? builder.From(new MailboxAddress(from))
                : builder.From(new MailboxAddress(from), new MailboxAddress(secondFrom));
            MimeMessage message = builder.Build();
            if (sender != null)
            {
                message.Headers.Add(new MimeHeader("Sender", sender));
            }

            return message;
        }

        private static SMimeSignatureInfo Verify(MimeMessage signed, SMimeVerifierOptions? options = null)
        {
            // the message goes through its bytes, as a received one does
            using (var stream = new MemoryStream())
            {
                signed.Write(stream);
                stream.Position = 0;
                MimeMessage received = MimeMessage.Load(stream);
                var verifier = options == null ? new SMimeVerifier() : new SMimeVerifier(options);
                return verifier.Verify(received).Signatures[0];
            }
        }

        [TestMethod]
        public void FromInTheSubjectAlternativeName_Matches()
        {
            using (X509Certificate2 certificate = Certificate("CN=Alice", "alice@example.com"))
            {
                SMimeSignatureInfo result = Verify(Signer(certificate).SignDetached(Message("alice@example.com")));

                Assert.AreEqual(SMimeSignatureStatus.Valid, result.Status);
                CollectionAssert.AreEqual(new[] { "alice@example.com" }, new System.Collections.Generic.List<string>(result.SignerAddresses));
                Assert.AreEqual(true, result.SignerAddressMatches);
            }
        }

        [TestMethod]
        public void FromInOtherCase_Matches()
        {
            using (X509Certificate2 certificate = Certificate("CN=Alice", "alice@example.com"))
            {
                Assert.AreEqual(true, Verify(Signer(certificate).SignDetached(Message("ALICE@Example.COM"))).SignerAddressMatches);
            }
        }

        [TestMethod]
        public void SomeoneElsesCertificate_IsReportedButValidByDefault()
        {
            using (X509Certificate2 certificate = Certificate("CN=Mallory", "mallory@example.org"))
            {
                SMimeSignatureInfo result = Verify(Signer(certificate).SignDetached(Message("alice@example.com")));

                Assert.AreEqual(SMimeSignatureStatus.Valid, result.Status);
                Assert.AreEqual(false, result.SignerAddressMatches);
            }
        }

        [TestMethod]
        public void SomeoneElsesCertificate_FailsWhenTheAddressIsChecked()
        {
            using (X509Certificate2 certificate = Certificate("CN=Mallory", "mallory@example.org"))
            {
                SMimeSignatureInfo result = Verify(
                    Signer(certificate).SignDetached(Message("alice@example.com")),
                    new SMimeVerifierOptions { CheckSignerAddress = true });

                Assert.AreEqual(SMimeSignatureStatus.SignerAddressMismatch, result.Status);
                StringAssert.Contains(result.FailureReason, "mallory@example.org");
                Assert.IsFalse(result.IsValid);
            }
        }

        [TestMethod]
        public void SenderInTheCertificate_MatchesAlsoWhenFromIsAnother()
        {
            using (X509Certificate2 certificate = Certificate("CN=Assistant", "assistant@example.com"))
            {
                MimeMessage message = Message("boss@example.com", sender: "Assistant <assistant@example.com>");

                Assert.AreEqual(true, Verify(Signer(certificate).SignDetached(message)).SignerAddressMatches);
            }
        }

        [TestMethod]
        public void Signing_KeepsTheOtherHeadersOfTheMessage()
        {
            using (X509Certificate2 certificate = Certificate("CN=Alice", "alice@example.com"))
            {
                MimeMessage built = Message("alice@example.com", sender: "assistant@example.com");
                built.Headers.Add(new MimeHeader("X-Priority", "1"));
                built.Headers.Add(new MimeHeader("List-Id", "<team.example.com>"));

                // a received message also has its content headers in the header block: they stay with the signed body
                MimeMessage received;
                using (var stream = new MemoryStream())
                {
                    built.Write(stream);
                    stream.Position = 0;
                    received = MimeMessage.Load(stream);
                }

                foreach (MimeMessage message in new[] { built, received })
                {
                    foreach (MimeMessage signed in new[] { Signer(certificate).SignDetached(message), Signer(certificate).SignOpaque(message) })
                    {
                        Assert.AreEqual("assistant@example.com", signed.Headers.GetValue("Sender"));
                        Assert.AreEqual("1", signed.Headers.GetValue("X-Priority"));
                        Assert.AreEqual("<team.example.com>", signed.Headers.GetValue("List-Id"));
                        Assert.AreEqual(0, Count(signed, "Content-Type") + Count(signed, "Content-Transfer-Encoding"));

                        string text;
                        using (var stream = new MemoryStream())
                        {
                            signed.Write(stream);
                            text = Encoding.UTF8.GetString(stream.ToArray());
                        }

                        string head = text.Substring(0, text.IndexOf("\r\n\r\n", StringComparison.Ordinal));
                        Assert.AreEqual(1, System.Text.RegularExpressions.Regex.Matches(head, "^Content-Type:", System.Text.RegularExpressions.RegexOptions.Multiline).Count, head);
                        Assert.AreEqual(1, System.Text.RegularExpressions.Regex.Matches(head, "^Sender:", System.Text.RegularExpressions.RegexOptions.Multiline).Count, head);
                    }
                }
            }
        }

        private static int Count(MimeMessage message, string name)
        {
            int count = 0;
            foreach (MimeHeader header in message.Headers)
            {
                if (string.Equals(header.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    count++;
                }
            }

            return count;
        }

        [TestMethod]
        public void SeveralFromAddresses_AllHaveToBeInTheCertificate()
        {
            using (X509Certificate2 certificate = Certificate("CN=Alice", "alice@example.com"))
            {
                MimeMessage message = Message("alice@example.com", secondFrom: "carol@example.com");

                Assert.AreEqual(false, Verify(Signer(certificate).SignDetached(message)).SignerAddressMatches);
            }
        }

        [TestMethod]
        public void EmailAddressInTheSubject_IsAnAddressOfTheCertificate()
        {
            using (X509Certificate2 certificate = Certificate("CN=Old Style, E=alice@example.com"))
            {
                SMimeSignatureInfo result = Verify(Signer(certificate).SignDetached(Message("alice@example.com")));

                CollectionAssert.Contains(new System.Collections.Generic.List<string>(result.SignerAddresses), "alice@example.com");
                Assert.AreEqual(true, result.SignerAddressMatches);
            }
        }

        [TestMethod]
        public void CertificateWithoutAddresses_DoesNotMatch()
        {
            using (X509Certificate2 certificate = Certificate("CN=No Address"))
            {
                SMimeSignatureInfo result = Verify(Signer(certificate).SignDetached(Message("alice@example.com")));

                Assert.AreEqual(0, result.SignerAddresses.Count);
                Assert.AreEqual(false, result.SignerAddressMatches);
            }
        }

        [TestMethod]
        public void InternationalDomain_MatchesItsAsciiForm()
        {
            using (X509Certificate2 certificate = Certificate("CN=IDN", "user@xn--bcher-kva.example"))
            {
                Assert.AreEqual(true, Verify(Signer(certificate).SignDetached(Message("user@bücher.example"))).SignerAddressMatches);
            }
        }

        [TestMethod]
        public void Opaque_OuterFromChangedAfterSigning_DoesNotMatch()
        {
            using (X509Certificate2 certificate = Certificate("CN=Alice", "alice@example.com"))
            {
                MimeMessage signed = Signer(certificate).SignOpaque(Message("alice@example.com"));
                Assert.AreEqual(true, Verify(signed).SignerAddressMatches);

                // the outer headers are not signed: someone changes the From that a reader sees
                string text;
                using (var stream = new MemoryStream())
                {
                    signed.Write(stream);
                    text = Encoding.UTF8.GetString(stream.ToArray());
                }

                MimeMessage forged = MimeMessage.Load(new MemoryStream(Encoding.UTF8.GetBytes(text.Replace("alice@example.com", "ceo@example.com"))));

                SMimeSignatureInfo result = Verify(forged);
                Assert.AreEqual(SMimeSignatureStatus.Valid, result.Status);
                Assert.AreEqual(false, result.SignerAddressMatches);
            }
        }

        [TestMethod]
        public void BadSignature_KeepsItsStatusWhenTheAddressIsChecked()
        {
            using (X509Certificate2 certificate = Certificate("CN=Mallory", "mallory@example.org"))
            {
                MimeMessage signed = Signer(certificate).SignDetached(Message("alice@example.com"));
                string text;
                using (var stream = new MemoryStream())
                {
                    signed.Write(stream);
                    text = Encoding.UTF8.GetString(stream.ToArray());
                }

                MimeMessage tampered = MimeMessage.Load(new MemoryStream(Encoding.UTF8.GetBytes(text.Replace("Hello.", "Changed"))));

                SMimeSignatureInfo result = new SMimeVerifier(new SMimeVerifierOptions { CheckSignerAddress = true }).Verify(tampered).Signatures[0];

                // the changed body fails before the certificate is looked at: there is nothing to compare
                Assert.AreNotEqual(SMimeSignatureStatus.Valid, result.Status);
                Assert.AreNotEqual(SMimeSignatureStatus.SignerAddressMismatch, result.Status);
                Assert.AreNotEqual(true, result.SignerAddressMatches);
            }
        }
    }
}
