namespace DRIT.Mail.Rfc.Pop3.UnitTest
{
    using System.Text;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class Pop3CommandFormatterTests
    {
        [TestMethod]
        public void User_FormatsCorrectly()
        {
            byte[] result = Pop3CommandFormatter.User("alice");
            Assert.AreEqual("USER alice\r\n", Encoding.ASCII.GetString(result));
        }

        [TestMethod]
        public void Pass_FormatsCorrectly()
        {
            byte[] result = Pop3CommandFormatter.Pass("secret");
            Assert.AreEqual("PASS secret\r\n", Encoding.ASCII.GetString(result));
        }

        [TestMethod]
        public void Stat_FormatsCorrectly()
        {
            byte[] result = Pop3CommandFormatter.Stat();
            Assert.AreEqual("STAT\r\n", Encoding.ASCII.GetString(result));
        }

        [TestMethod]
        public void List_FormatsCorrectly()
        {
            Assert.AreEqual("LIST\r\n", Encoding.ASCII.GetString(Pop3CommandFormatter.List()));
            Assert.AreEqual("LIST 1\r\n", Encoding.ASCII.GetString(Pop3CommandFormatter.List(1)));
        }

        [TestMethod]
        public void Uidl_FormatsCorrectly()
        {
            Assert.AreEqual("UIDL\r\n", Encoding.ASCII.GetString(Pop3CommandFormatter.Uidl()));
            Assert.AreEqual("UIDL 2\r\n", Encoding.ASCII.GetString(Pop3CommandFormatter.Uidl(2)));
        }

        [TestMethod]
        public void Retr_FormatsCorrectly()
        {
            byte[] result = Pop3CommandFormatter.Retr(3);
            Assert.AreEqual("RETR 3\r\n", Encoding.ASCII.GetString(result));
        }

        [TestMethod]
        public void Top_FormatsCorrectly()
        {
            Assert.AreEqual("TOP 1 0\r\n", Encoding.ASCII.GetString(Pop3CommandFormatter.Top(1, 0)));
            Assert.AreEqual("TOP 2 10\r\n", Encoding.ASCII.GetString(Pop3CommandFormatter.Top(2, 10)));
        }

        [TestMethod]
        public void Dele_FormatsCorrectly()
        {
            byte[] result = Pop3CommandFormatter.Dele(1);
            Assert.AreEqual("DELE 1\r\n", Encoding.ASCII.GetString(result));
        }

        [TestMethod]
        public void Rset_FormatsCorrectly()
        {
            Assert.AreEqual("RSET\r\n", Encoding.ASCII.GetString(Pop3CommandFormatter.Rset()));
        }

        [TestMethod]
        public void Noop_FormatsCorrectly()
        {
            Assert.AreEqual("NOOP\r\n", Encoding.ASCII.GetString(Pop3CommandFormatter.Noop()));
        }

        [TestMethod]
        public void Quit_FormatsCorrectly()
        {
            Assert.AreEqual("QUIT\r\n", Encoding.ASCII.GetString(Pop3CommandFormatter.Quit()));
        }

        [TestMethod]
        public void Stls_FormatsCorrectly()
        {
            Assert.AreEqual("STLS\r\n", Encoding.ASCII.GetString(Pop3CommandFormatter.Stls()));
        }

        [TestMethod]
        public void Capa_FormatsCorrectly()
        {
            Assert.AreEqual("CAPA\r\n", Encoding.ASCII.GetString(Pop3CommandFormatter.Capa()));
        }

        [TestMethod]
        public void Auth_FormatsCorrectly()
        {
            Assert.AreEqual("AUTH PLAIN\r\n",
                Encoding.ASCII.GetString(Pop3CommandFormatter.Auth("PLAIN", null)));
            Assert.AreEqual("AUTH PLAIN dXNlcg==\r\n",
                Encoding.ASCII.GetString(Pop3CommandFormatter.Auth("PLAIN", "dXNlcg==")));
        }

        [TestMethod]
        public void Apop_FormatsCorrectly()
        {
            byte[] result = Pop3CommandFormatter.Apop("alice", "<1234@server>", "secret");
            string text = Encoding.ASCII.GetString(result);

            Assert.IsTrue(text.StartsWith("APOP alice "), "Expected APOP command.");
            Assert.IsTrue(text.EndsWith("\r\n"));

            string digest = text.Substring("APOP alice ".Length).TrimEnd('\r', '\n');
            Assert.AreEqual(32, digest.Length, "MD5 hex digest should be 32 chars.");
        }
    }
}