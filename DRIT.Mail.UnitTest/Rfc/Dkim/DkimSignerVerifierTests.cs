namespace DRIT.Mail.Rfc.Dkim.UnitTest
{
    using System;
    using System.Collections.Generic;
    using System.Security.Cryptography;
    using System.Text;

    using DRIT.Mail.Rfc.Crypto;
    using DRIT.Mail.Rfc.Crypto.Asn1;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class DkimSignerVerifierTests
    {
        [TestMethod]
        public void Sign_Then_Verify_RoundTrip_RelaxedRelaxed()
        {
            byte[] message = MakeMessage(
                "from", "alice@example.com",
                "to", "bob@example.com",
                "subject", "Hello World",
                "date", "Fri, 19 Jul 2026 12:00:00 +0000",
                "message-id", "<test@example.com>");

            using RSA rsa = RSA.Create(2048);
            var resolver = new InMemoryKeyResolver(rsa);
            var signer = new DkimSigner(new DkimSignerOptions
            {
                Domain = "example.com",
                Selector = "selector1",
                PrivateKey = rsa,
                HeaderCanonicalization = DkimCanonicalizationMode.Relaxed,
                BodyCanonicalization = DkimCanonicalizationMode.Relaxed,
                SignedHeaders = new[] { "From", "To", "Subject", "Date" },
            });

            byte[] signed = signer.Sign(message);

            var verifier = new DkimVerifier(resolver);
            DkimVerificationResult result = verifier.Verify(signed);

            Assert.IsTrue(result.HasValidSignature, "Expected at least one valid signature");
            Assert.AreEqual(1, result.Signatures.Count);
            Assert.AreEqual(DkimVerificationStatus.Passed, result.Signatures[0].Status);
            Assert.AreEqual("example.com", result.Signatures[0].Domain);
            Assert.AreEqual("selector1", result.Signatures[0].Selector);
        }

        [TestMethod]
        public void Sign_Then_Verify_RoundTrip_SimpleSimple()
        {
            byte[] message = MakeMessage(
                "from", "alice@example.com",
                "to", "bob@example.com",
                "subject", "Hello World",
                "date", "Fri, 19 Jul 2026 12:00:00 +0000");

            using RSA rsa = RSA.Create(2048);
            var resolver = new InMemoryKeyResolver(rsa);
            var signer = new DkimSigner(new DkimSignerOptions
            {
                Domain = "example.com",
                Selector = "sel",
                PrivateKey = rsa,
                HeaderCanonicalization = DkimCanonicalizationMode.Simple,
                BodyCanonicalization = DkimCanonicalizationMode.Simple,
                SignedHeaders = new[] { "From", "To", "Subject" },
            });

            byte[] signed = signer.Sign(message);

            var verifier = new DkimVerifier(resolver);
            DkimVerificationResult result = verifier.Verify(signed);

            Assert.IsTrue(result.HasValidSignature);
            Assert.AreEqual(DkimVerificationStatus.Passed, result.Signatures[0].Status);
        }

        [TestMethod]
        public void Sign_Then_Verify_RoundTrip_MixedCanonicalization()
        {
            byte[] message = MakeMessage(
                "from", "alice@example.com",
                "subject", "Mixed Test");

            using RSA rsa = RSA.Create(2048);
            var resolver = new InMemoryKeyResolver(rsa);
            var signer = new DkimSigner(new DkimSignerOptions
            {
                Domain = "example.com",
                Selector = "sel",
                PrivateKey = rsa,
                HeaderCanonicalization = DkimCanonicalizationMode.Relaxed,
                BodyCanonicalization = DkimCanonicalizationMode.Simple,
                SignedHeaders = new[] { "From", "Subject" },
            });

            byte[] signed = signer.Sign(message);

            var verifier = new DkimVerifier(resolver);
            DkimVerificationResult result = verifier.Verify(signed);

            Assert.IsTrue(result.HasValidSignature);
        }

        [TestMethod]
        public void Sign_Then_Verify_WithTimestampAndExpiration()
        {
            byte[] message = MakeMessage("from", "alice@example.com", "subject", "Expiry");

            using RSA rsa = RSA.Create(2048);
            var resolver = new InMemoryKeyResolver(rsa);
            var signer = new DkimSigner(new DkimSignerOptions
            {
                Domain = "example.com",
                Selector = "sel",
                PrivateKey = rsa,
                IncludeTimestamp = true,
                Expiration = TimeSpan.FromHours(1),
                SignedHeaders = new[] { "From", "Subject" },
            });

            byte[] signed = signer.Sign(message);

            var verifier = new DkimVerifier(resolver);
            DkimVerificationResult result = verifier.Verify(signed);

            Assert.IsTrue(result.HasValidSignature);
            Assert.IsNotNull(result.Signatures[0].SignedAt);
            Assert.IsNotNull(result.Signatures[0].ExpiresAt);
        }

        [TestMethod]
        public void Sign_Then_Verify_WithBodyLength()
        {
            byte[] message = MakeMessage("from", "alice@example.com", "subject", "Body Length");
            using RSA rsa = RSA.Create(2048);
            var resolver = new InMemoryKeyResolver(rsa);
            var signer = new DkimSigner(new DkimSignerOptions
            {
                Domain = "example.com",
                Selector = "sel",
                PrivateKey = rsa,
                BodyLength = 10,
                SignedHeaders = new[] { "From", "Subject" },
            });

            byte[] signed = signer.Sign(message);

            var verifier = new DkimVerifier(resolver);
            DkimVerificationResult result = verifier.Verify(signed);

            Assert.IsTrue(result.HasValidSignature);
        }

        [TestMethod]
        public void Sign_Then_Verify_RsaSha1()
        {
            byte[] message = MakeMessage("from", "alice@example.com", "subject", "SHA1");

            using RSA rsa = RSA.Create(2048);
            var resolver = new InMemoryKeyResolver(rsa);
            var signer = new DkimSigner(new DkimSignerOptions
            {
                Domain = "example.com",
                Selector = "sel",
                PrivateKey = rsa,
                Algorithm = DkimSigningAlgorithm.RsaSha1,
                SignedHeaders = new[] { "From", "Subject" },
            });

            byte[] signed = signer.Sign(message);

            var verifier = new DkimVerifier(resolver);
            DkimVerificationResult result = verifier.Verify(signed);

            Assert.IsTrue(result.HasValidSignature);
        }

        [TestMethod]
        public void Verify_NoDkimHeader_ReturnsNone()
        {
            byte[] message = MakeMessage("from", "alice@example.com", "subject", "No DKIM");

            var verifier = new DkimVerifier(new InMemoryKeyResolver());
            DkimVerificationResult result = verifier.Verify(message);

            Assert.AreEqual(0, result.Signatures.Count);
            Assert.IsFalse(result.HasValidSignature);
        }

        [TestMethod]
        public void Verify_BodyModified_FailsBodyHash()
        {
            byte[] message = MakeMessage("from", "alice@example.com", "subject", "Original");

            using RSA rsa = RSA.Create(2048);
            var resolver = new InMemoryKeyResolver(rsa);
            var signer = new DkimSigner(new DkimSignerOptions
            {
                Domain = "example.com",
                Selector = "sel",
                PrivateKey = rsa,
                SignedHeaders = new[] { "From", "Subject" },
            });

            byte[] signed = signer.Sign(message);

            int bodyStart = FindBodyStart(signed);
            signed[bodyStart] = (byte)'X';

            var verifier = new DkimVerifier(resolver);
            DkimVerificationResult result = verifier.Verify(signed);

            Assert.IsFalse(result.HasValidSignature);
            Assert.AreEqual(DkimVerificationStatus.Failed, result.Signatures[0].Status);
            Assert.IsTrue(result.Signatures[0].FailureReason!.Contains("Body hash"));
        }

        [TestMethod]
        public void Verify_TamperedSignature_FailsSignatureCheck()
        {
            byte[] message = MakeMessage("from", "alice@example.com", "subject", "Tamper");

            using RSA rsa = RSA.Create(2048);
            var resolver = new InMemoryKeyResolver(rsa);
            var signer = new DkimSigner(new DkimSignerOptions
            {
                Domain = "example.com",
                Selector = "sel",
                PrivateKey = rsa,
                SignedHeaders = new[] { "From", "Subject" },
            });

            byte[] signed = signer.Sign(message);

            string text = Encoding.ASCII.GetString(signed);
            int bIndex = text.IndexOf("b=", StringComparison.Ordinal);
            int semicolon = text.IndexOf(';', bIndex);
            if (semicolon < 0)
            {
                semicolon = text.IndexOf('\r', bIndex);
            }

            char[] chars = text.ToCharArray();
            if (chars[bIndex + 2] == 'A')
            {
                chars[bIndex + 2] = 'B';
            }
            else
            {
                chars[bIndex + 2] = 'A';
            }

            byte[] tampered = Encoding.ASCII.GetBytes(chars);

            var verifier = new DkimVerifier(resolver);
            DkimVerificationResult result = verifier.Verify(tampered);

            Assert.IsFalse(result.HasValidSignature);
        }

        [TestMethod]
        public void Verify_WrongPublicKey_Fails()
        {
            byte[] message = MakeMessage("from", "alice@example.com", "subject", "Wrong Key");

            using RSA signingKey = RSA.Create(2048);
            using RSA otherKey = RSA.Create(2048);
            var resolver = new InMemoryKeyResolver(otherKey);
            var signer = new DkimSigner(new DkimSignerOptions
            {
                Domain = "example.com",
                Selector = "sel",
                PrivateKey = signingKey,
                SignedHeaders = new[] { "From", "Subject" },
            });

            byte[] signed = signer.Sign(message);

            var verifier = new DkimVerifier(resolver);
            DkimVerificationResult result = verifier.Verify(signed);

            Assert.IsFalse(result.HasValidSignature);
        }

        [TestMethod]
        public void Verify_RevokedKey_Permerror()
        {
            byte[] message = MakeMessage("from", "alice@example.com", "subject", "Revoked");

            using RSA rsa = RSA.Create(2048);
            var resolver = new InMemoryKeyResolver(rsa, revoked: true);
            var signer = new DkimSigner(new DkimSignerOptions
            {
                Domain = "example.com",
                Selector = "sel",
                PrivateKey = rsa,
                SignedHeaders = new[] { "From", "Subject" },
            });

            byte[] signed = signer.Sign(message);

            var verifier = new DkimVerifier(resolver);
            DkimVerificationResult result = verifier.Verify(signed);

            Assert.IsFalse(result.HasValidSignature);
            Assert.AreEqual(DkimVerificationStatus.Permerror, result.Signatures[0].Status);
        }

        [TestMethod]
        public void Verify_TestingKey_Skipped()
        {
            byte[] message = MakeMessage("from", "alice@example.com", "subject", "Testing");

            using RSA rsa = RSA.Create(2048);
            var resolver = new InMemoryKeyResolver(rsa, testing: true);
            var signer = new DkimSigner(new DkimSignerOptions
            {
                Domain = "example.com",
                Selector = "sel",
                PrivateKey = rsa,
                SignedHeaders = new[] { "From", "Subject" },
            });

            byte[] signed = signer.Sign(message);

            var verifier = new DkimVerifier(resolver);
            DkimVerificationResult result = verifier.Verify(signed);

            Assert.IsFalse(result.HasValidSignature);
            Assert.AreEqual(DkimVerificationStatus.Skipped, result.Signatures[0].Status);
        }

        [TestMethod]
        public void Verify_DnsResolverFailure_Temperror()
        {
            byte[] message = MakeMessage("from", "alice@example.com", "subject", "DNS fail");

            using RSA rsa = RSA.Create(2048);
            var signer = new DkimSigner(new DkimSignerOptions
            {
                Domain = "example.com",
                Selector = "sel",
                PrivateKey = rsa,
                SignedHeaders = new[] { "From", "Subject" },
            });

            byte[] signed = signer.Sign(message);

            var verifier = new DkimVerifier(new ThrowingKeyResolver());
            DkimVerificationResult result = verifier.Verify(signed);

            Assert.AreEqual(DkimVerificationStatus.Temperror, result.Signatures[0].Status);
        }

        [TestMethod]
        public void Verify_KeyNotFound_Permerror()
        {
            byte[] message = MakeMessage("from", "alice@example.com", "subject", "No key");

            using RSA rsa = RSA.Create(2048);
            var signer = new DkimSigner(new DkimSignerOptions
            {
                Domain = "example.com",
                Selector = "sel",
                PrivateKey = rsa,
                SignedHeaders = new[] { "From", "Subject" },
            });

            byte[] signed = signer.Sign(message);

            var verifier = new DkimVerifier(new NullKeyResolver());
            DkimVerificationResult result = verifier.Verify(signed);

            Assert.AreEqual(DkimVerificationStatus.Permerror, result.Signatures[0].Status);
        }

        [TestMethod]
        public void Verify_ExpiredSignature_Fails()
        {
            byte[] message = MakeMessage("from", "alice@example.com", "subject", "Expired");

            using RSA rsa = RSA.Create(2048);
            var resolver = new InMemoryKeyResolver(rsa);

            var header = new DkimSignatureHeader(
                version: 1,
                algorithm: DkimSigningAlgorithm.RsaSha256,
                signature: null,
                bodyHash: "placeholder",
                headerCanonicalization: DkimCanonicalizationMode.Relaxed,
                bodyCanonicalization: DkimCanonicalizationMode.Relaxed,
                domain: "example.com",
                signedHeaders: new[] { "From" },
                identity: null,
                bodyLength: null,
                queryMethod: "dns/txt",
                selector: "sel",
                timestamp: DateTimeOffset.UtcNow.AddHours(-2),
                expiration: DateTimeOffset.UtcNow.AddHours(-1),
                copiedHeaders: Array.Empty<string>());

            byte[] headerHash = DkimHeaderHasher.Compute(
                DkimMessageParser.Parse(message),
                header,
                DkimCanonicalizationMode.Relaxed,
                DkimSigningAlgorithm.RsaSha256);

            string bodyHash = DkimBodyHasher.Compute(
                DkimMessageParser.Parse(message).Body,
                DkimCanonicalizationMode.Relaxed,
                DkimSigningAlgorithm.RsaSha256,
                null);

            byte[] sig = rsa.SignHash(headerHash, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);

            var signedHeader = new DkimSignatureHeader(
                1, DkimSigningAlgorithm.RsaSha256, Convert.ToBase64String(sig), bodyHash,
                DkimCanonicalizationMode.Relaxed, DkimCanonicalizationMode.Relaxed,
                "example.com", new[] { "From" }, null, null, "dns/txt", "sel",
                header.Timestamp, header.Expiration, Array.Empty<string>());

            string dkimLine = DkimSignatureFormatter.Format(signedHeader.ToString(true));
            byte[] dkimBytes = Encoding.ASCII.GetBytes(dkimLine);
            byte[] signed = new byte[dkimBytes.Length + message.Length];
            Array.Copy(dkimBytes, 0, signed, 0, dkimBytes.Length);
            Array.Copy(message, 0, signed, dkimBytes.Length, message.Length);

            var verifier = new DkimVerifier(resolver);
            DkimVerificationResult result = verifier.Verify(signed);

            Assert.AreEqual(DkimVerificationStatus.Failed, result.Signatures[0].Status);
            Assert.IsTrue(result.Signatures[0].FailureReason!.Contains("expired"));
        }

        [TestMethod]
        public void Sign_InvalidIdentityDomain_Throws()
        {
            using RSA rsa = RSA.Create(2048);
            var signer = new DkimSigner(new DkimSignerOptions
            {
                Domain = "example.com",
                Selector = "sel",
                PrivateKey = rsa,
                Identity = "@other.com",
                SignedHeaders = new[] { "From" },
            });

            byte[] message = MakeMessage("from", "alice@example.com", "subject", "Identity");
            byte[] signed = signer.Sign(message);

            var verifier = new DkimVerifier(new InMemoryKeyResolver(rsa));
            DkimVerificationResult result = verifier.Verify(signed);

            Assert.AreEqual(DkimVerificationStatus.Permerror, result.Signatures[0].Status);
            Assert.IsTrue(result.Signatures[0].FailureReason!.Contains("i="));
        }

        private static byte[] MakeMessage(params string[] headersAndValues)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < headersAndValues.Length; i += 2)
            {
                sb.Append(headersAndValues[i]).Append(": ").Append(headersAndValues[i + 1]).Append("\r\n");
            }

            sb.Append("\r\n");
            sb.Append("This is the body of the message.\r\n");
            sb.Append("It has two lines.\r\n");
            return Encoding.ASCII.GetBytes(sb.ToString());
        }

        private static int FindBodyStart(byte[] message)
        {
            for (int i = 0; i <= message.Length - 4; i++)
            {
                if (message[i] == 0x0D && message[i + 1] == 0x0A && message[i + 2] == 0x0D && message[i + 3] == 0x0A)
                {
                    return i + 4;
                }
            }

            return -1;
        }

        private sealed class InMemoryKeyResolver : IDkimKeyResolver
        {
            private readonly RSA? rsa;
            private readonly bool revoked;
            private readonly bool testing;

            public InMemoryKeyResolver()
            {
                this.rsa = null;
            }

            public InMemoryKeyResolver(RSA rsa, bool revoked = false, bool testing = false)
            {
                this.rsa = rsa;
                this.revoked = revoked;
                this.testing = testing;
            }

            public DkimKeyRecord? Resolve(string selector, string domain)
            {
                if (this.rsa == null)
                {
                    return null;
                }

                RSAParameters p = this.rsa.ExportParameters(false);
                byte[] spki = WritePkcs1PublicKey(p);
                string base64 = Convert.ToBase64String(spki);

                string flags = this.testing ? "y" : string.Empty;
                string publicKey = this.revoked ? string.Empty : base64;

                string record = "v=DKIM1; k=rsa; p=" + publicKey;
                if (flags.Length > 0)
                {
                    record += "; t=" + flags;
                }

                return DkimKeyRecord.Parse(record);
            }

            private static byte[] WritePkcs1PublicKey(RSAParameters p)
            {
                var writer = new AsnWriter();
                writer.WriteSequence(w =>
                {
                    w.WriteInteger(p.Modulus!);
                    w.WriteInteger(p.Exponent!);
                });
                return writer.ToArray();
            }
        }

        private sealed class ThrowingKeyResolver : IDkimKeyResolver
        {
            public DkimKeyRecord? Resolve(string selector, string domain)
            {
                throw new DkimException("DNS failure");
            }
        }

        private sealed class NullKeyResolver : IDkimKeyResolver
        {
            public DkimKeyRecord? Resolve(string selector, string domain)
            {
                return null;
            }
        }
    }
}