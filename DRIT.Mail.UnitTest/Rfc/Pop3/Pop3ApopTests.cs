namespace DRIT.Mail.Rfc.Pop3.UnitTest
{
    using System.Text;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     APOP (RFC 1939 §7): the digest, and the challenge that a server may send. The challenge has to be a message id: a
    ///     server that can pick any bytes can choose one that leaks the password from the digest (Leurent 2007).
    /// </summary>
    [TestClass]
    public class Pop3ApopTests
    {
        [TestMethod]
        public void Digest_IsTheExampleOfRfc1939()
        {
            // RFC 1939 §7: the timestamp <1896.697170952@dbc.mtview.ca.us>, user mrose, password tanstaaf
            byte[] command = Pop3CommandFormatter.Apop("mrose", "<1896.697170952@dbc.mtview.ca.us>", "tanstaaf");

            Assert.AreEqual("APOP mrose c4c9334bac560ecc979e58001b3e22fb\r\n", Encoding.ASCII.GetString(command));
        }

        [DataTestMethod]
        [DataRow("POP3 server ready <1896.697170952@dbc.mtview.ca.us>", "<1896.697170952@dbc.mtview.ca.us>")]
        [DataRow("<1896.697170952@dbc.mtview.ca.us> ready", "<1896.697170952@dbc.mtview.ca.us>")]
        [DataRow("Dovecot ready. <2e9c.5a1b2c3d@mail.example.org>", "<2e9c.5a1b2c3d@mail.example.org>")]
        [DataRow("ready <pid+1/2=3@host-1.example>", "<pid+1/2=3@host-1.example>")]
        public void ValidChallenge_IsUsed(string greeting, string expected)
        {
            Assert.AreEqual(expected, Pop3Client.ExtractApopTimestamp(greeting));
        }

        [DataTestMethod]
        [DataRow("ready")]
        [DataRow("ready <no-at-sign>")]
        [DataRow("ready <a b@host>")]
        [DataRow("ready <a@host name>")]
        [DataRow("ready <>")]
        [DataRow("ready <@host>")]
        [DataRow("ready <a@>")]
        [DataRow("ready <a<b@host>")]
        [DataRow("ready <café@host>")]
        [DataRow("ready <a\u0001b@host>")]
        [DataRow("ready <a@host> <b@host>")]
        [DataRow("ready <ready> <a@host>")]
        [DataRow("ready <a@host>>")]
        public void ChallengeThatIsNotAMessageId_IsNotUsed(string greeting)
        {
            Assert.IsNull(Pop3Client.ExtractApopTimestamp(greeting));
        }

        [TestMethod]
        public void ChallengeThatIsTooLong_IsNotUsed()
        {
            Assert.IsNull(Pop3Client.ExtractApopTimestamp("ready <" + new string('a', 200) + "@host>"));
            Assert.IsNull(Pop3Client.ExtractApopTimestamp("ready <a@" + new string('h', 200) + ">"));
        }
    }
}
