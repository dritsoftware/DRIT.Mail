namespace DRIT.Mail.Rfc.Dkim.UnitTest
{
    using System;
    using System.Linq;
    using System.Security.Cryptography;
    using System.Text;
    using System.Text.RegularExpressions;

    using DRIT.Mail.Rfc.Crypto.Asn1;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     DKIM signatures against an independent calculation of RFC 6376 §3.7 in the test: what the
    ///     library signs must verify with it, and the other way round.
    /// </summary>
    [TestClass]
    public class DkimInteroperabilityTests
    {
        private const string Message =
            "From: Alice <alice@example.com>\r\nTo: Bob <bob@example.net>\r\nSubject: Interop  test\r\n" +
            "Date: Fri, 21 Nov 2025 10:00:00 +0000\r\nMessage-ID: <a1@example.com>\r\n\r\nLine one\r\nLine two  \r\n\r\n";

        [DataTestMethod]
        [DataRow(DkimCanonicalizationMode.Relaxed)]
        [DataRow(DkimCanonicalizationMode.Simple)]
        public void Sign_SignatureCoversTheSignatureHeaderWithoutItsLineEnd(DkimCanonicalizationMode mode)
        {
            using RSA rsa = RSA.Create(2048);
            byte[] signed = NewSigner(rsa, mode).Sign(Encoding.ASCII.GetBytes(Message));

            string text = Encoding.ASCII.GetString(signed);
            string block = text.Substring(0, text.IndexOf("\r\n\r\n", StringComparison.Ordinal) + 2);
            string rawSignatureHeader = block.Substring(0, block.IndexOf("\r\nFrom:", StringComparison.Ordinal) + 2);

            // b= is the last tag: everything after "b=" is the value (with its folding).
            int valueStart = rawSignatureHeader.LastIndexOf("b=", StringComparison.Ordinal) + 2;
            byte[] signature = Convert.FromBase64String(Regex.Replace(rawSignatureHeader.Substring(valueStart), @"\s", string.Empty));
            string emptied = rawSignatureHeader.Substring(0, valueStart);

            string hashed = string.Concat(new[] { "From", "To", "Subject" }.Select(name => Canonical(FindHeader(block, name), mode)))
                + Canonical(emptied, mode).TrimEnd('\r', '\n');

            Assert.IsTrue(
                rsa.VerifyData(Encoding.ASCII.GetBytes(hashed), signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1),
                "the signature must be over the headers and the DKIM-Signature header without its CRLF");
        }

        [DataTestMethod]
        [DataRow(DkimCanonicalizationMode.Relaxed)]
        [DataRow(DkimCanonicalizationMode.Simple)]
        public void Verify_SignatureMadeByAnIndependentSigner_IsPassed(DkimCanonicalizationMode mode)
        {
            using RSA rsa = RSA.Create(2048);
            byte[] message = Encoding.ASCII.GetBytes(Message);

            string bodyHash = Convert.ToBase64String(SHA256.Create().ComputeHash(
                Encoding.ASCII.GetBytes(mode == DkimCanonicalizationMode.Relaxed ? "Line one\r\nLine two\r\n" : "Line one\r\nLine two  \r\n")));
            string c = mode == DkimCanonicalizationMode.Relaxed ? "relaxed" : "simple";
            string withoutSignature = "DKIM-Signature: v=1; a=rsa-sha256; c=" + c + "/" + c + "; d=example.com; s=sel; h=from:to:subject;\r\n bh=" + bodyHash + "; b=";
            string hashed = Canonical(FindHeader(Message, "From"), mode) + Canonical(FindHeader(Message, "To"), mode) + Canonical(FindHeader(Message, "Subject"), mode)
                + Canonical(withoutSignature, mode).TrimEnd('\r', '\n');
            string signature = Convert.ToBase64String(rsa.SignData(Encoding.ASCII.GetBytes(hashed), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));
            byte[] signed = Encoding.ASCII.GetBytes(withoutSignature + signature + "\r\n" + Message);

            DkimVerificationResult result = new DkimVerifier(new SingleKeyResolver(rsa, spki: true)).Verify(signed);

            Assert.AreEqual(DkimVerificationStatus.Passed, result.Signatures[0].Status, result.Signatures[0].FailureReason);
        }

        [TestMethod]
        public void Verify_KeyPublishedAsSubjectPublicKeyInfo_IsPassed()
        {
            using RSA rsa = RSA.Create(2048);
            byte[] signed = NewSigner(rsa, DkimCanonicalizationMode.Relaxed).Sign(Encoding.ASCII.GetBytes(Message));

            DkimVerificationResult result = new DkimVerifier(new SingleKeyResolver(rsa, spki: true)).Verify(signed);

            Assert.AreEqual(DkimVerificationStatus.Passed, result.Signatures[0].Status, result.Signatures[0].FailureReason);
        }

        [TestMethod]
        public void Verify_KeyPublishedAsPkcs1_IsPassed()
        {
            using RSA rsa = RSA.Create(2048);
            byte[] signed = NewSigner(rsa, DkimCanonicalizationMode.Relaxed).Sign(Encoding.ASCII.GetBytes(Message));

            DkimVerificationResult result = new DkimVerifier(new SingleKeyResolver(rsa, spki: false)).Verify(signed);

            Assert.AreEqual(DkimVerificationStatus.Passed, result.Signatures[0].Status, result.Signatures[0].FailureReason);
        }

        [TestMethod]
        public void Sign_MessageWithBareLineFeeds_IsSignedAsCrlfMessage()
        {
            using RSA rsa = RSA.Create(2048);
            byte[] signed = NewSigner(rsa, DkimCanonicalizationMode.Relaxed).Sign(Encoding.ASCII.GetBytes(Message.Replace("\r\n", "\n")));

            string text = Encoding.ASCII.GetString(signed);
            Assert.AreEqual(text.Split('\n').Length - 1, text.Split(new[] { "\r\n" }, StringSplitOptions.None).Length - 1, "every line end is CRLF");
            Assert.AreEqual(DkimVerificationStatus.Passed, new DkimVerifier(new SingleKeyResolver(rsa, true)).Verify(signed).Signatures[0].Status);
        }

        [TestMethod]
        public void Verify_SignedMessageStoredWithBareLineFeeds_IsPassed()
        {
            using RSA rsa = RSA.Create(2048);
            byte[] signed = NewSigner(rsa, DkimCanonicalizationMode.Relaxed).Sign(Encoding.ASCII.GetBytes(Message));
            byte[] stored = Encoding.ASCII.GetBytes(Encoding.ASCII.GetString(signed).Replace("\r\n", "\n"));

            DkimVerificationResult result = new DkimVerifier(new SingleKeyResolver(rsa, true)).Verify(stored);

            Assert.AreEqual(DkimVerificationStatus.Passed, result.Signatures[0].Status, result.Signatures[0].FailureReason);
        }

        [TestMethod]
        public void Verify_RepeatedHeader_TakesTheInstancesFromTheBottomUp()
        {
            using RSA rsa = RSA.Create(2048);
            string message = "Received: top\r\nReceived: bottom\r\nFrom: alice@example.com\r\nSubject: s\r\n\r\nbody\r\n";
            var signer = new DkimSigner(new DkimSignerOptions
            {
                Domain = "example.com", Selector = "sel", PrivateKey = rsa, IncludeTimestamp = false,
                SignedHeaders = new[] { "Received", "From" },
            });
            byte[] signed = signer.Sign(Encoding.ASCII.GetBytes(message));
            string text = Encoding.ASCII.GetString(signed);

            // h= lists Received once, so only the bottom one is covered
            Assert.AreEqual(DkimVerificationStatus.Passed, Verify(rsa, text.Replace("Received: top", "Received: changed")));
            Assert.AreEqual(DkimVerificationStatus.Failed, Verify(rsa, text.Replace("Received: bottom", "Received: changed")));
        }

        [TestMethod]
        public void RemoveSignatureValue_EmptiesOnlyTheTagB()
        {
            byte[] raw = Encoding.ASCII.GetBytes("DKIM-Signature: v=1; bh=AAAA; b=BBBB\r\n CCCC; d=example.com\r\n");

            string result = Encoding.ASCII.GetString(DkimHeaderHasher.RemoveSignatureValue(raw));

            Assert.AreEqual("DKIM-Signature: v=1; bh=AAAA; b=; d=example.com\r\n", result);
        }

        [TestMethod]
        public void Sign_EmptyBodyWithSimpleCanonicalization_HashesOneCrlf()
        {
            using RSA rsa = RSA.Create(2048);
            var signer = new DkimSigner(new DkimSignerOptions
            {
                Domain = "example.com", Selector = "sel", PrivateKey = rsa, IncludeTimestamp = false,
                HeaderCanonicalization = DkimCanonicalizationMode.Simple, BodyCanonicalization = DkimCanonicalizationMode.Simple,
            });

            string text = Encoding.ASCII.GetString(signer.Sign(Encoding.ASCII.GetBytes("From: a@example.com\r\n\r\n")));

            string expected = Convert.ToBase64String(SHA256.Create().ComputeHash(new byte[] { 13, 10 }));
            StringAssert.Contains(Regex.Replace(text, @"\r\n ", string.Empty), "bh=" + expected);
        }

        private static DkimVerificationStatus Verify(RSA rsa, string text)
        {
            return new DkimVerifier(new SingleKeyResolver(rsa, true)).Verify(Encoding.ASCII.GetBytes(text)).Signatures[0].Status;
        }

        private static DkimSigner NewSigner(RSA rsa, DkimCanonicalizationMode mode)
        {
            return new DkimSigner(new DkimSignerOptions
            {
                Domain = "example.com", Selector = "sel", PrivateKey = rsa, IncludeTimestamp = false,
                HeaderCanonicalization = mode, BodyCanonicalization = mode,
                SignedHeaders = new[] { "From", "To", "Subject" },
            });
        }

        private static string FindHeader(string text, string name)
        {
            Match match = Regex.Match(text, "(?im)^" + name + @":[^\r\n]*(\r\n[ \t][^\r\n]*)*\r\n");
            return match.Value;
        }

        /// <summary>RFC 6376 §3.4.1 and §3.4.2, written independently of the library.</summary>
        private static string Canonical(string header, DkimCanonicalizationMode mode)
        {
            if (mode == DkimCanonicalizationMode.Simple)
            {
                return header;
            }

            int colon = header.IndexOf(':');
            string value = Regex.Replace(header.Substring(colon + 1), @"\r\n(?=[ \t])", string.Empty);
            value = Regex.Replace(value, @"[ \t]+", " ").Trim(' ', '\r', '\n');
            return header.Substring(0, colon).Trim().ToLowerInvariant() + ":" + value + "\r\n";
        }

        private sealed class SingleKeyResolver : IDkimKeyResolver
        {
            private readonly DkimKeyRecord record;

            public SingleKeyResolver(RSA rsa, bool spki)
            {
                RSAParameters p = rsa.ExportParameters(false);
                var pkcs1 = new AsnWriter();
                pkcs1.WriteSequence(w =>
                {
                    w.WriteInteger(p.Modulus!);
                    w.WriteInteger(p.Exponent!);
                });

                byte[] key = pkcs1.ToArray();
                if (spki)
                {
                    var info = new AsnWriter();
                    info.WriteSequence(w =>
                    {
                        w.WriteSequence(a =>
                        {
                            a.WriteOid("1.2.840.113549.1.1.1");
                            a.WriteNull();
                        });
                        w.WriteBitString(key);
                    });
                    key = info.ToArray();
                }

                this.record = DkimKeyRecord.Parse("v=DKIM1; k=rsa; p=" + Convert.ToBase64String(key));
            }

            public DkimKeyRecord? Resolve(string selector, string domain)
            {
                return this.record;
            }
        }
    }
}
