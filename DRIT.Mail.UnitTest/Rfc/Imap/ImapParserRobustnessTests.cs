namespace DRIT.Mail.Rfc.Imap.UnitTest
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     A server can send anything: the parser has to end, and it may fail only with an ImapProtocolException.
    /// </summary>
    [TestClass]
    public class ImapParserRobustnessTests
    {
        private static readonly string[] Seeds =
        {
            "1 FETCH (UID 4 FLAGS (\\Seen \\Answered $Foo) INTERNALDATE \"17-Jul-1996 02:44:25 -0700\" RFC822.SIZE 4286 ENVELOPE (\"Wed, 17 Jul 1996 02:23:25 -0700 (PDT)\" \"summary\" ((\"Terry Gray\" NIL \"gray\" \"cac.washington.edu\")) ((\"Terry Gray\" NIL \"gray\" \"cac.washington.edu\")) ((\"Terry Gray\" NIL \"gray\" \"cac.washington.edu\")) ((NIL NIL \"imap\" \"cac.washington.edu\")) ((NIL NIL \"minutes\" \"CNRI.Reston.VA.US\")(\"John Klensin\" NIL \"KLENSIN\" \"MIT.EDU\")) NIL NIL \"<B27397-0100000@cac.washington.edu>\"))",
            "2 FETCH (FLAGS (\\Seen) BODY[HEADER.FIELDS (SUBJECT FROM)] {45}\r\nSubject: hello\r\nFrom: a@example.com\r\n\r\n BODY[] {5}\r\nhello)",
            "3 FETCH (UID 99 BODY[] \"quoted body\" FLAGS ())",
        };

        private static string Mutate(string text, Random random)
        {
            var sb = new StringBuilder(text);
            int changes = random.Next(1, 6);
            for (int i = 0; i < changes && sb.Length > 0; i++)
            {
                int at = random.Next(sb.Length);
                switch (random.Next(6))
                {
                    case 0:
                        sb[at] = (char)random.Next(32, 127);
                        break;
                    case 1:
                        sb.Insert(at, "\"()\\{}[]<>"[random.Next(10)]);
                        break;
                    case 2:
                        sb.Remove(at, 1);
                        break;
                    case 3:
                        sb.Insert(at, new string((char)random.Next(48, 58), random.Next(1, 25)));
                        break;
                    case 4:
                        sb.Length = at;
                        break;
                    default:
                        sb[at] = (char)random.Next(0, 300);
                        break;
                }
            }

            return sb.ToString();
        }

        [TestMethod]
        [Timeout(10000)]
        public void EnvelopeWithStrayCharactersInTheAddressList_Ends()
        {
            // a ']' or '}' is not the start of any value: skipping it must move on
            var envelope = ImapParser.ParseEnvelope("(NIL \"subject\" ((NIL NIL \"a\" \"b\") ] } \\ ) NIL NIL NIL NIL NIL NIL NIL)");

            Assert.AreEqual("subject", envelope.Subject);
        }

        [TestMethod]
        [Timeout(10000)]
        public void FetchWithStrayCharacters_Ends()
        {
            var info = ImapParser.ParseFetchResponse("1 FETCH (UID 5 ] } FLAGS (\\Seen))", new List<byte[]>());

            Assert.AreEqual(5, info.Uid);
        }

        [TestMethod]
        public void NumberThatDoesNotFitALong_IsAProtocolError()
        {
            Assert.ThrowsException<ImapProtocolException>(() =>
                ImapParser.ParseFetchResponse("1 FETCH (UID 99999999999999999999999999)", new List<byte[]>()));
        }

        [TestMethod]
        [Timeout(120000)]
        public void MutatedResponses_EndAndFailOnlyWithAProtocolException()
        {
            var random = new Random(2026);
            var failures = new List<string>();
            for (int i = 0; i < 6000; i++)
            {
                string text = Mutate(Seeds[random.Next(Seeds.Length)], random);
                var literals = new List<byte[]> { System.Text.Encoding.ASCII.GetBytes("Subject: x\r\n\r\n"), new byte[random.Next(0, 20)] };
                Action[] calls =
                {
                    () => ImapParser.ParseFetchResponse(text, literals),
                    () => ImapParser.ParseEnvelope(text),
                    () => ImapParser.ParseListResponse(text),
                    () => ImapParser.ParseStatusResponse(text),
                    () => ImapParser.ParseSearchResponse(text),
                    () => ImapParser.ParseFlags(text),
                    () => ImapParser.ParseInternalDate(text),
                };
                foreach (Action call in calls)
                {
                    try
                    {
                        call();
                    }
                    catch (ImapProtocolException)
                    {
                    }
                    catch (Exception ex)
                    {
                        failures.Add(ex.GetType().Name + " for " + text.Replace("\r", "<CR>").Replace("\n", "<LF>"));
                    }
                }
            }

            Assert.AreEqual(0, failures.Count, string.Join("\n", failures.Take(10)));
        }
    }
}
