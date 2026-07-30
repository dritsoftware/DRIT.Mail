namespace DRIT.Mail.Rfc.Imap.UnitTest
{
    using System;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class ImapSearchCriteriaTests
    {
        [TestMethod]
        public void Create_Empty_ReturnsAll()
        {
            var criteria = ImapSearchCriteria.Create();
            Assert.AreEqual("ALL", criteria.ToCommandString());
        }

        [TestMethod]
        public void All_ProducesAll()
        {
            var criteria = ImapSearchCriteria.Create().All();
            Assert.AreEqual("ALL", criteria.ToCommandString());
        }

        [TestMethod]
        public void From_ProducesQuotedAddress()
        {
            var criteria = ImapSearchCriteria.Create().From("alice@example.com");
            Assert.AreEqual("FROM \"alice@example.com\"", criteria.ToCommandString());
        }

        [TestMethod]
        public void To_ProducesQuotedAddress()
        {
            var criteria = ImapSearchCriteria.Create().To("bob@example.com");
            Assert.AreEqual("TO \"bob@example.com\"", criteria.ToCommandString());
        }

        [TestMethod]
        public void Cc_ProducesQuotedAddress()
        {
            var criteria = ImapSearchCriteria.Create().Cc("cc@example.com");
            Assert.AreEqual("CC \"cc@example.com\"", criteria.ToCommandString());
        }

        [TestMethod]
        public void Bcc_ProducesQuotedAddress()
        {
            var criteria = ImapSearchCriteria.Create().Bcc("bcc@example.com");
            Assert.AreEqual("BCC \"bcc@example.com\"", criteria.ToCommandString());
        }

        [TestMethod]
        public void Subject_ProducesQuotedText()
        {
            var criteria = ImapSearchCriteria.Create().Subject("hello world");
            Assert.AreEqual("SUBJECT \"hello world\"", criteria.ToCommandString());
        }

        [TestMethod]
        public void Body_ProducesQuotedText()
        {
            var criteria = ImapSearchCriteria.Create().Body("search term");
            Assert.AreEqual("BODY \"search term\"", criteria.ToCommandString());
        }

        [TestMethod]
        public void Text_ProducesQuotedText()
        {
            var criteria = ImapSearchCriteria.Create().Text("anywhere");
            Assert.AreEqual("TEXT \"anywhere\"", criteria.ToCommandString());
        }

        [TestMethod]
        public void Header_ProducesQuotedNameAndValue()
        {
            var criteria = ImapSearchCriteria.Create().Header("Message-ID", "<abc@def>");
            Assert.AreEqual("HEADER \"Message-ID\" \"<abc@def>\"", criteria.ToCommandString());
        }

        [TestMethod]
        public void Since_ProducesFormattedDate()
        {
            var date = new DateTimeOffset(2026, 7, 20, 10, 0, 0, TimeSpan.Zero);
            var criteria = ImapSearchCriteria.Create().Since(date);
            Assert.AreEqual("SINCE 20-Jul-2026", criteria.ToCommandString());
        }

        [TestMethod]
        public void Before_ProducesFormattedDate()
        {
            var date = new DateTimeOffset(2026, 1, 15, 0, 0, 0, TimeSpan.Zero);
            var criteria = ImapSearchCriteria.Create().Before(date);
            Assert.AreEqual("BEFORE 15-Jan-2026", criteria.ToCommandString());
        }

        [TestMethod]
        public void On_ProducesFormattedDate()
        {
            var date = new DateTimeOffset(2026, 12, 31, 23, 59, 0, TimeSpan.Zero);
            var criteria = ImapSearchCriteria.Create().On(date);
            Assert.AreEqual("ON 31-Dec-2026", criteria.ToCommandString());
        }

        [TestMethod]
        public void SentSince_ProducesFormattedDate()
        {
            var date = new DateTimeOffset(2026, 3, 1, 0, 0, 0, TimeSpan.Zero);
            var criteria = ImapSearchCriteria.Create().SentSince(date);
            Assert.AreEqual("SENTSINCE 01-Mar-2026", criteria.ToCommandString());
        }

        [TestMethod]
        public void SentBefore_ProducesFormattedDate()
        {
            var date = new DateTimeOffset(2026, 3, 1, 0, 0, 0, TimeSpan.Zero);
            var criteria = ImapSearchCriteria.Create().SentBefore(date);
            Assert.AreEqual("SENTBEFORE 01-Mar-2026", criteria.ToCommandString());
        }

        [TestMethod]
        public void SentOn_ProducesFormattedDate()
        {
            var date = new DateTimeOffset(2026, 3, 1, 0, 0, 0, TimeSpan.Zero);
            var criteria = ImapSearchCriteria.Create().SentOn(date);
            Assert.AreEqual("SENTON 01-Mar-2026", criteria.ToCommandString());
        }

        [TestMethod]
        public void Seen_ProducesSeen()
        {
            Assert.AreEqual("SEEN", ImapSearchCriteria.Create().Seen().ToCommandString());
        }

        [TestMethod]
        public void Unseen_ProducesUnseen()
        {
            Assert.AreEqual("UNSEEN", ImapSearchCriteria.Create().Unseen().ToCommandString());
        }

        [TestMethod]
        public void Answered_ProducesAnswered()
        {
            Assert.AreEqual("ANSWERED", ImapSearchCriteria.Create().Answered().ToCommandString());
        }

        [TestMethod]
        public void Unanswered_ProducesUnanswered()
        {
            Assert.AreEqual("UNANSWERED", ImapSearchCriteria.Create().Unanswered().ToCommandString());
        }

        [TestMethod]
        public void Flagged_ProducesFlagged()
        {
            Assert.AreEqual("FLAGGED", ImapSearchCriteria.Create().Flagged().ToCommandString());
        }

        [TestMethod]
        public void Unflagged_ProducesUnflagged()
        {
            Assert.AreEqual("UNFLAGGED", ImapSearchCriteria.Create().Unflagged().ToCommandString());
        }

        [TestMethod]
        public void Deleted_ProducesDeleted()
        {
            Assert.AreEqual("DELETED", ImapSearchCriteria.Create().Deleted().ToCommandString());
        }

        [TestMethod]
        public void Undeleted_ProducesUndeleted()
        {
            Assert.AreEqual("UNDELETED", ImapSearchCriteria.Create().Undeleted().ToCommandString());
        }

        [TestMethod]
        public void Draft_ProducesDraft()
        {
            Assert.AreEqual("DRAFT", ImapSearchCriteria.Create().Draft().ToCommandString());
        }

        [TestMethod]
        public void New_ProducesNew()
        {
            Assert.AreEqual("NEW", ImapSearchCriteria.Create().New().ToCommandString());
        }

        [TestMethod]
        public void Old_ProducesOld()
        {
            Assert.AreEqual("OLD", ImapSearchCriteria.Create().Old().ToCommandString());
        }

        [TestMethod]
        public void Recent_ProducesRecent()
        {
            Assert.AreEqual("RECENT", ImapSearchCriteria.Create().Recent().ToCommandString());
        }

        [TestMethod]
        public void Keyword_ProducesKeyword()
        {
            var criteria = ImapSearchCriteria.Create().Keyword("$Junk");
            Assert.AreEqual("KEYWORD $Junk", criteria.ToCommandString());
        }

        [TestMethod]
        public void Unkeyword_ProducesUnkeyword()
        {
            var criteria = ImapSearchCriteria.Create().Unkeyword("$Junk");
            Assert.AreEqual("UNKEYWORD $Junk", criteria.ToCommandString());
        }

        [TestMethod]
        public void Larger_ProducesLarger()
        {
            var criteria = ImapSearchCriteria.Create().Larger(1024);
            Assert.AreEqual("LARGER 1024", criteria.ToCommandString());
        }

        [TestMethod]
        public void Smaller_ProducesSmaller()
        {
            var criteria = ImapSearchCriteria.Create().Smaller(4096);
            Assert.AreEqual("SMALLER 4096", criteria.ToCommandString());
        }

        [TestMethod]
        public void Uid_ProducesUidSet()
        {
            var criteria = ImapSearchCriteria.Create().Uid(ImapMessageSet.FromUids(new long[] { 10, 11 }));
            Assert.AreEqual("UID 10:11", criteria.ToCommandString());
        }

        [TestMethod]
        public void ChainedCriteria_AreSpaceJoined()
        {
            var criteria = ImapSearchCriteria.Create()
                .From("alice@example.com")
                .Unseen()
                .Since(new DateTimeOffset(2026, 7, 20, 0, 0, 0, TimeSpan.Zero));

            Assert.AreEqual("FROM \"alice@example.com\" UNSEEN SINCE 20-Jul-2026",
                criteria.ToCommandString());
        }

        [TestMethod]
        public void And_ConcatenatesCriteria()
        {
            var a = ImapSearchCriteria.Create().From("alice@example.com");
            var b = ImapSearchCriteria.Create().Unseen();
            var combined = ImapSearchCriteria.And(a, b);

            Assert.AreEqual("FROM \"alice@example.com\" UNSEEN", combined.ToCommandString());
        }

        [TestMethod]
        public void Or_SingleTerms_NoParentheses()
        {
            var a = ImapSearchCriteria.Create().From("alice@example.com");
            var b = ImapSearchCriteria.Create().From("bob@example.com");
            var combined = ImapSearchCriteria.Or(a, b);

            Assert.AreEqual("OR FROM \"alice@example.com\" FROM \"bob@example.com\"",
                combined.ToCommandString());
        }

        [TestMethod]
        public void Or_MultiTermOperand_Parenthesized()
        {
            var a = ImapSearchCriteria.Create().From("alice@example.com").Unseen();
            var b = ImapSearchCriteria.Create().From("bob@example.com");
            var combined = ImapSearchCriteria.Or(a, b);

            Assert.AreEqual("OR (FROM \"alice@example.com\" UNSEEN) FROM \"bob@example.com\"",
                combined.ToCommandString());
        }

        [TestMethod]
        public void Not_SingleTerm_NoParentheses()
        {
            var a = ImapSearchCriteria.Create().From("alice@example.com");
            var combined = ImapSearchCriteria.Not(a);

            Assert.AreEqual("NOT FROM \"alice@example.com\"", combined.ToCommandString());
        }

        [TestMethod]
        public void Not_MultiTerm_Parenthesized()
        {
            var a = ImapSearchCriteria.Create().From("alice@example.com").Unseen();
            var combined = ImapSearchCriteria.Not(a);

            Assert.AreEqual("NOT (FROM \"alice@example.com\" UNSEEN)", combined.ToCommandString());
        }

        [TestMethod]
        public void NestedOrInAnd_ProducesCorrectString()
        {
            var orPart = ImapSearchCriteria.Or(
                ImapSearchCriteria.Create().From("alice@example.com"),
                ImapSearchCriteria.Create().From("bob@example.com"));
            var combined = ImapSearchCriteria.And(orPart, ImapSearchCriteria.Create().Unseen());

            Assert.AreEqual("OR FROM \"alice@example.com\" FROM \"bob@example.com\" UNSEEN",
                combined.ToCommandString());
        }

        [TestMethod]
        public void Quoting_EscapesDoubleQuote()
        {
            var criteria = ImapSearchCriteria.Create().Subject("say \"hi\"");
            Assert.AreEqual("SUBJECT \"say \\\"hi\\\"\"", criteria.ToCommandString());
        }

        [TestMethod]
        public void Quoting_EscapesBackslash()
        {
            var criteria = ImapSearchCriteria.Create().Subject("path\\to\\file");
            Assert.AreEqual("SUBJECT \"path\\\\to\\\\file\"", criteria.ToCommandString());
        }

        [TestMethod]
        public void ComplexCriteria_FromUnseenSinceDate()
        {
            var criteria = ImapSearchCriteria.Create()
                .From("alice")
                .Unseen()
                .Since(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));

            Assert.AreEqual("FROM \"alice\" UNSEEN SINCE 01-Jan-2026",
                criteria.ToCommandString());
        }
    }
}