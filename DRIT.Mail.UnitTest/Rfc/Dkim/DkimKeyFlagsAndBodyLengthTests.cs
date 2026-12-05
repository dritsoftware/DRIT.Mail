namespace DRIT.Mail.Rfc.Dkim.UnitTest
{
    using System;
    using System.Collections.Generic;
    using System.Security.Cryptography;
    using System.Text;

    using DRIT.Mail.Rfc.Crypto.Asn1;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     The flags of the key record that limit a key (t=s: no subdomains in i=, s=: the services), a body length tag
    ///     (l=) that leaves text unsigned, and messages that carry several signatures.
    /// </summary>
    [TestClass]
    public class DkimKeyFlagsAndBodyLengthTests
    {
        private const string Body = "This is the body of the message.\r\nIt has two lines.\r\n";

        private static byte[] Message(string body = Body)
        {
            return Encoding.ASCII.GetBytes(
                "From: alice@example.com\r\nTo: bob@example.net\r\nSubject: Flags\r\nDate: Fri, 19 Jul 2026 12:00:00 +0000\r\n\r\n" + body);
        }

        private static string PublicKey(RSA rsa)
        {
            RSAParameters p = rsa.ExportParameters(false);
            var writer = new AsnWriter();
            writer.WriteSequence(w =>
            {
                w.WriteInteger(p.Modulus!);
                w.WriteInteger(p.Exponent!);
            });
            return Convert.ToBase64String(writer.ToArray());
        }

        /// <summary>Key records by selector; each is "v=DKIM1; k=rsa; p=..." followed by the extra tags given.</summary>
        private sealed class Resolver : IDkimKeyResolver
        {
            private readonly Dictionary<string, DkimKeyRecord> records = new Dictionary<string, DkimKeyRecord>(StringComparer.OrdinalIgnoreCase);

            public Resolver Add(string selector, RSA rsa, string extraTags = "")
            {
                this.records[selector] = DkimKeyRecord.Parse("v=DKIM1; k=rsa; p=" + PublicKey(rsa) + extraTags);
                return this;
            }

            public DkimKeyRecord? Resolve(string selector, string domain)
            {
                return this.records.TryGetValue(selector, out DkimKeyRecord? record) ? record : null;
            }
        }

        private static byte[] Sign(byte[] message, RSA rsa, string selector, string? identity = null, long? bodyLength = null)
        {
            return new DkimSigner(new DkimSignerOptions
            {
                Domain = "example.com",
                Selector = selector,
                PrivateKey = rsa,
                SignedHeaders = new[] { "From", "To", "Subject", "Date" },
                Identity = identity,
                BodyLength = bodyLength,
            }).Sign(message);
        }

        private static DkimSignatureResult VerifyOne(byte[] signed, IDkimKeyResolver resolver, DkimVerifierOptions? options = null)
        {
            var verifier = options == null ? new DkimVerifier(resolver) : new DkimVerifier(resolver, options);
            DkimVerificationResult result = verifier.Verify(signed);
            Assert.AreEqual(1, result.Signatures.Count);
            return result.Signatures[0];
        }

        [TestMethod]
        public void NoSubdomainsKey_WithIdentityInASubdomain_IsPermerror()
        {
            using (RSA rsa = RSA.Create(2048))
            {
                byte[] signed = Sign(Message(), rsa, "s1", identity: "alice@mail.example.com");

                DkimSignatureResult result = VerifyOne(signed, new Resolver().Add("s1", rsa, "; t=s"));

                Assert.AreEqual(DkimVerificationStatus.Permerror, result.Status);
                StringAssert.Contains(result.FailureReason, "t=s");
            }
        }

        [TestMethod]
        public void NoSubdomainsKey_WithIdentityInTheSigningDomain_Passes()
        {
            using (RSA rsa = RSA.Create(2048))
            {
                byte[] signed = Sign(Message(), rsa, "s1", identity: "alice@EXAMPLE.com");

                Assert.AreEqual(DkimVerificationStatus.Passed, VerifyOne(signed, new Resolver().Add("s1", rsa, "; t=s")).Status);
            }
        }

        [TestMethod]
        public void KeyWithoutTheFlag_AllowsAnIdentityInASubdomain()
        {
            using (RSA rsa = RSA.Create(2048))
            {
                byte[] signed = Sign(Message(), rsa, "s1", identity: "alice@mail.example.com");

                Assert.AreEqual(DkimVerificationStatus.Passed, VerifyOne(signed, new Resolver().Add("s1", rsa)).Status);
            }
        }

        [TestMethod]
        public void KeyForAnotherService_IsPermerror()
        {
            using (RSA rsa = RSA.Create(2048))
            {
                byte[] signed = Sign(Message(), rsa, "s1");

                DkimSignatureResult result = VerifyOne(signed, new Resolver().Add("s1", rsa, "; s=other"));

                Assert.AreEqual(DkimVerificationStatus.Permerror, result.Status);
                StringAssert.Contains(result.FailureReason, "not for email");
            }
        }

        [TestMethod]
        public void KeyForEmailOrAnyService_Passes()
        {
            using (RSA rsa = RSA.Create(2048))
            {
                byte[] signed = Sign(Message(), rsa, "s1");

                Assert.AreEqual(DkimVerificationStatus.Passed, VerifyOne(signed, new Resolver().Add("s1", rsa, "; s=other:email")).Status);
                Assert.AreEqual(DkimVerificationStatus.Passed, VerifyOne(signed, new Resolver().Add("s1", rsa, "; s=*")).Status);
            }
        }

        [TestMethod]
        public void WholeBodySignature_ReportsNothingUnsigned()
        {
            using (RSA rsa = RSA.Create(2048))
            {
                DkimSignatureResult result = VerifyOne(Sign(Message(), rsa, "s1"), new Resolver().Add("s1", rsa));

                Assert.AreEqual(DkimVerificationStatus.Passed, result.Status);
                Assert.IsNull(result.SignedBodyLength);
                Assert.AreEqual(0L, result.UnsignedBodyLength);
            }
        }

        [TestMethod]
        public void BodyLength_TextAppendedAfterSigning_PassesButIsReported()
        {
            using (RSA rsa = RSA.Create(2048))
            {
                byte[] signed = Sign(Message(), rsa, "s1", bodyLength: Body.Length);
                const string appended = "Click here: http://attacker.example/\r\n";
                byte[] tampered = Encoding.ASCII.GetBytes(Encoding.ASCII.GetString(signed) + appended);

                DkimSignatureResult result = VerifyOne(tampered, new Resolver().Add("s1", rsa));

                Assert.AreEqual(DkimVerificationStatus.Passed, result.Status);
                Assert.AreEqual((long)Body.Length, result.SignedBodyLength);
                Assert.AreEqual((long)appended.Length, result.UnsignedBodyLength);
            }
        }

        [TestMethod]
        public void BodyLength_TextAppendedAfterSigning_FailsWhenPartialBodiesAreRejected()
        {
            using (RSA rsa = RSA.Create(2048))
            {
                byte[] signed = Sign(Message(), rsa, "s1", bodyLength: Body.Length);
                byte[] tampered = Encoding.ASCII.GetBytes(Encoding.ASCII.GetString(signed) + "Appended.\r\n");

                DkimSignatureResult result = VerifyOne(tampered, new Resolver().Add("s1", rsa), new DkimVerifierOptions { RejectPartialBody = true });

                Assert.AreEqual(DkimVerificationStatus.Failed, result.Status);
                Assert.AreEqual(11L, result.UnsignedBodyLength);
            }
        }

        [TestMethod]
        public void BodyLength_CoveringTheWholeBody_PassesAlsoWhenPartialBodiesAreRejected()
        {
            using (RSA rsa = RSA.Create(2048))
            {
                byte[] signed = Sign(Message(), rsa, "s1", bodyLength: Body.Length);

                DkimSignatureResult result = VerifyOne(signed, new Resolver().Add("s1", rsa), new DkimVerifierOptions { RejectPartialBody = true });

                Assert.AreEqual(DkimVerificationStatus.Passed, result.Status);
                Assert.AreEqual(0L, result.UnsignedBodyLength);
            }
        }

        [TestMethod]
        public void BodyLength_ChangeInsideTheSignedPart_Fails()
        {
            using (RSA rsa = RSA.Create(2048))
            {
                byte[] signed = Sign(Message(), rsa, "s1", bodyLength: Body.Length);
                byte[] tampered = Encoding.ASCII.GetBytes(Encoding.ASCII.GetString(signed).Replace("two lines", "2 lines!!"));

                Assert.AreEqual(DkimVerificationStatus.Failed, VerifyOne(tampered, new Resolver().Add("s1", rsa)).Status);
            }
        }

        [TestMethod]
        public void TwoSignatures_BothGood_BothPass()
        {
            using (RSA first = RSA.Create(2048))
            using (RSA second = RSA.Create(2048))
            {
                byte[] signed = Sign(Sign(Message(), first, "s1"), second, "s2");

                DkimVerificationResult result = new DkimVerifier(new Resolver().Add("s1", first).Add("s2", second)).Verify(signed);

                Assert.AreEqual(2, result.Signatures.Count);
                Assert.IsTrue(result.HasValidSignature);
                Assert.AreEqual(DkimVerificationStatus.Passed, result.Signatures[0].Status);
                Assert.AreEqual(DkimVerificationStatus.Passed, result.Signatures[1].Status);
            }
        }

        [TestMethod]
        public void TwoSignatures_FirstBadSecondGood_HasAValidSignature()
        {
            using (RSA first = RSA.Create(2048))
            using (RSA second = RSA.Create(2048))
            using (RSA other = RSA.Create(2048))
            {
                // the outer signature (s2, the first header) is checked against a key that did not make it
                byte[] signed = Sign(Sign(Message(), first, "s1"), second, "s2");

                DkimVerificationResult result = new DkimVerifier(new Resolver().Add("s1", first).Add("s2", other)).Verify(signed);

                Assert.AreEqual(2, result.Signatures.Count);
                Assert.AreEqual(DkimVerificationStatus.Failed, result.Signatures[0].Status);
                Assert.AreEqual("s2", result.Signatures[0].Selector);
                Assert.AreEqual(DkimVerificationStatus.Passed, result.Signatures[1].Status);
                Assert.IsTrue(result.HasValidSignature);
            }
        }

        [TestMethod]
        public void TwoSignatures_BodyChanged_BothFail()
        {
            using (RSA first = RSA.Create(2048))
            using (RSA second = RSA.Create(2048))
            {
                byte[] signed = Sign(Sign(Message(), first, "s1"), second, "s2");
                byte[] tampered = Encoding.ASCII.GetBytes(Encoding.ASCII.GetString(signed).Replace("two lines", "three lines"));

                DkimVerificationResult result = new DkimVerifier(new Resolver().Add("s1", first).Add("s2", second)).Verify(tampered);

                Assert.IsFalse(result.HasValidSignature);
                Assert.AreEqual(DkimVerificationStatus.Failed, result.Signatures[0].Status);
                Assert.AreEqual(DkimVerificationStatus.Failed, result.Signatures[1].Status);
            }
        }
    }
}
