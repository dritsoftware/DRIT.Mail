namespace DRIT.Mail.Rfc.Imap.UnitTest
{
    using System;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class ImapCommandFormatterTests
    {
        [TestMethod]
        public void Capability_ProducesCorrectText()
        {
            var cmd = ImapCommandFormatter.Capability();
            Assert.AreEqual("CAPABILITY", cmd.Text);
            Assert.AreEqual(0, cmd.Literals.Count);
        }

        [TestMethod]
        public void Noop_ProducesCorrectText()
        {
            var cmd = ImapCommandFormatter.Noop();
            Assert.AreEqual("NOOP", cmd.Text);
        }

        [TestMethod]
        public void StartTls_ProducesCorrectText()
        {
            var cmd = ImapCommandFormatter.StartTls();
            Assert.AreEqual("STARTTLS", cmd.Text);
        }

        [TestMethod]
        public void Logout_ProducesCorrectText()
        {
            var cmd = ImapCommandFormatter.Logout();
            Assert.AreEqual("LOGOUT", cmd.Text);
        }

        [TestMethod]
        public void Close_ProducesCorrectText()
        {
            var cmd = ImapCommandFormatter.Close();
            Assert.AreEqual("CLOSE", cmd.Text);
        }

        [TestMethod]
        public void Login_SimpleCredentials_UsesAtoms()
        {
            var cmd = ImapCommandFormatter.Login("user", "pass");
            Assert.AreEqual("LOGIN user pass", cmd.Text);
            Assert.AreEqual(0, cmd.Literals.Count);
        }

        [TestMethod]
        public void Login_PasswordWithSpecialChars_UsesQuotedString()
        {
            var cmd = ImapCommandFormatter.Login("user", "p@ss word");
            Assert.AreEqual("LOGIN user \"p@ss word\"", cmd.Text);
            Assert.AreEqual(0, cmd.Literals.Count);
        }

        [TestMethod]
        public void Login_PasswordWithNewline_UsesLiteral()
        {
            var cmd = ImapCommandFormatter.Login("user", "pass\nword");
            Assert.IsTrue(cmd.Text.Contains("{9}"));
            Assert.AreEqual(1, cmd.Literals.Count);
            Assert.AreEqual(9, cmd.Literals[0].Length);
        }

        [TestMethod]
        public void Select_Inbox_UsesAtom()
        {
            var cmd = ImapCommandFormatter.Select("INBOX");
            Assert.AreEqual("SELECT INBOX", cmd.Text);
            Assert.AreEqual(0, cmd.Literals.Count);
        }

        [TestMethod]
        public void Select_FolderWithSpaces_UsesQuotedString()
        {
            var cmd = ImapCommandFormatter.Select("Sent Items");
            Assert.AreEqual("SELECT \"Sent Items\"", cmd.Text);
        }

        [TestMethod]
        public void Examine_Inbox_UsesAtom()
        {
            var cmd = ImapCommandFormatter.Examine("INBOX");
            Assert.AreEqual("EXAMINE INBOX", cmd.Text);
        }

        [TestMethod]
        public void Authenticate_WithInitialResponse()
        {
            var cmd = ImapCommandFormatter.Authenticate("PLAIN", "dXNlcg==");
            Assert.AreEqual("AUTHENTICATE PLAIN dXNlcg==", cmd.Text);
        }

        [TestMethod]
        public void Authenticate_WithoutInitialResponse()
        {
            var cmd = ImapCommandFormatter.Authenticate("CRAM-MD5", null);
            Assert.AreEqual("AUTHENTICATE CRAM-MD5", cmd.Text);
        }

        [TestMethod]
        public void Fetch_SingleMessage_AllOptions()
        {
            var cmd = ImapCommandFormatter.Fetch(
                ImapMessageSet.Single(1), ImapFetchOptions.All);
            Assert.AreEqual("FETCH 1 (ENVELOPE FLAGS INTERNALDATE UID RFC822.SIZE)", cmd.Text);
        }

        [TestMethod]
        public void Fetch_UidSet_ProducesUidFetch()
        {
            var cmd = ImapCommandFormatter.Fetch(
                ImapMessageSet.FromUids(new long[] { 1, 2 }), ImapFetchOptions.Uid | ImapFetchOptions.Flags);
            Assert.AreEqual("UID FETCH 1:2 (FLAGS UID)", cmd.Text);
        }

        [TestMethod]
        public void Fetch_BodyOption_ProducesBodyPeek()
        {
            var cmd = ImapCommandFormatter.Fetch(
                ImapMessageSet.Single(1), ImapFetchOptions.Body);
            Assert.IsTrue(cmd.Text.Contains("BODY.PEEK[]"));
        }

        [TestMethod]
        public void Fetch_HeadersOption_ProducesBodyPeekHeader()
        {
            var cmd = ImapCommandFormatter.Fetch(
                ImapMessageSet.Single(1), ImapFetchOptions.Headers);
            Assert.IsTrue(cmd.Text.Contains("BODY.PEEK[HEADER]"));
        }

        [TestMethod]
        public void BuildFetchItems_None_ReturnsUid()
        {
            Assert.AreEqual("UID", ImapCommandFormatter.BuildFetchItems(ImapFetchOptions.None));
        }

        [TestMethod]
        public void List_DefaultPattern_ProducesListCommand()
        {
            var cmd = ImapCommandFormatter.List("", "*");
            Assert.AreEqual("LIST \"\" \"*\"", cmd.Text);
        }

        [TestMethod]
        public void List_WithReference_ProducesListCommand()
        {
            var cmd = ImapCommandFormatter.List("INBOX", "Sub*");
            Assert.AreEqual("LIST INBOX \"Sub*\"", cmd.Text);
        }

        [TestMethod]
        public void Lsub_ProducesLsubCommand()
        {
            var cmd = ImapCommandFormatter.Lsub("", "*");
            Assert.AreEqual("LSUB \"\" \"*\"", cmd.Text);
        }

        [TestMethod]
        public void Create_ProducesCreateCommand()
        {
            var cmd = ImapCommandFormatter.Create("NewFolder");
            Assert.AreEqual("CREATE NewFolder", cmd.Text);
        }

        [TestMethod]
        public void Create_WithSpaces_QuotedMailbox()
        {
            var cmd = ImapCommandFormatter.Create("Sent Items");
            Assert.AreEqual("CREATE \"Sent Items\"", cmd.Text);
        }

        [TestMethod]
        public void Delete_ProducesDeleteCommand()
        {
            var cmd = ImapCommandFormatter.Delete("OldFolder");
            Assert.AreEqual("DELETE OldFolder", cmd.Text);
        }

        [TestMethod]
        public void Rename_ProducesRenameCommand()
        {
            var cmd = ImapCommandFormatter.Rename("Old", "New");
            Assert.AreEqual("RENAME Old New", cmd.Text);
        }

        [TestMethod]
        public void Subscribe_ProducesSubscribeCommand()
        {
            var cmd = ImapCommandFormatter.Subscribe("INBOX");
            Assert.AreEqual("SUBSCRIBE INBOX", cmd.Text);
        }

        [TestMethod]
        public void Unsubscribe_ProducesUnsubscribeCommand()
        {
            var cmd = ImapCommandFormatter.Unsubscribe("INBOX");
            Assert.AreEqual("UNSUBSCRIBE INBOX", cmd.Text);
        }

        [TestMethod]
        public void Store_AddFlags_ProducesPlusFlags()
        {
            var cmd = ImapCommandFormatter.Store(
                ImapMessageSet.Single(1),
                ImapFlagOperation.Add,
                ImapMessageFlags.Seen | ImapMessageFlags.Flagged,
                silent: false);
            Assert.AreEqual("STORE 1 +FLAGS (\\Seen \\Flagged)", cmd.Text);
        }

        [TestMethod]
        public void Store_RemoveFlags_ProducesMinusFlags()
        {
            var cmd = ImapCommandFormatter.Store(
                ImapMessageSet.Single(1),
                ImapFlagOperation.Remove,
                ImapMessageFlags.Deleted,
                silent: false);
            Assert.AreEqual("STORE 1 -FLAGS (\\Deleted)", cmd.Text);
        }

        [TestMethod]
        public void Store_SetFlags_ProducesFlagsReplace()
        {
            var cmd = ImapCommandFormatter.Store(
                ImapMessageSet.Single(1),
                ImapFlagOperation.Set,
                ImapMessageFlags.Seen,
                silent: false);
            Assert.AreEqual("STORE 1 FLAGS (\\Seen)", cmd.Text);
        }

        [TestMethod]
        public void Store_Silent_AppendsSilentSuffix()
        {
            var cmd = ImapCommandFormatter.Store(
                ImapMessageSet.Single(1),
                ImapFlagOperation.Add,
                ImapMessageFlags.Seen,
                silent: true);
            Assert.AreEqual("STORE 1 +FLAGS.SILENT (\\Seen)", cmd.Text);
        }

        [TestMethod]
        public void Store_KeywordsOnly_ProducesKeywordList()
        {
            var cmd = ImapCommandFormatter.Store(
                ImapMessageSet.Single(1),
                ImapFlagOperation.Add,
                new[] { "$Junk", "$Label1" },
                silent: false);
            Assert.AreEqual("STORE 1 +FLAGS ($Junk $Label1)", cmd.Text);
        }

        [TestMethod]
        public void Store_CombinedFlagsAndKeywords()
        {
            var cmd = ImapCommandFormatter.Store(
                ImapMessageSet.Single(1),
                ImapFlagOperation.Add,
                ImapMessageFlags.Seen,
                new[] { "$Junk" },
                silent: false);
            Assert.AreEqual("STORE 1 +FLAGS (\\Seen $Junk)", cmd.Text);
        }

        [TestMethod]
        public void Store_UidSet_ProducesUidStore()
        {
            var cmd = ImapCommandFormatter.Store(
                ImapMessageSet.FromUids(new long[] { 10, 11 }),
                ImapFlagOperation.Add,
                ImapMessageFlags.Seen,
                silent: false);
            Assert.AreEqual("UID STORE 10:11 +FLAGS (\\Seen)", cmd.Text);
        }

        [TestMethod]
        public void Copy_ProducesCopyCommand()
        {
            var cmd = ImapCommandFormatter.Copy(ImapMessageSet.Single(1), "Archive");
            Assert.AreEqual("COPY 1 Archive", cmd.Text);
        }

        [TestMethod]
        public void Copy_Range_ProducesRangeCommand()
        {
            var cmd = ImapCommandFormatter.Copy(ImapMessageSet.Range(1, 5), "Archive");
            Assert.AreEqual("COPY 1:5 Archive", cmd.Text);
        }

        [TestMethod]
        public void Copy_UidSet_ProducesUidCopy()
        {
            var cmd = ImapCommandFormatter.Copy(
                ImapMessageSet.FromUids(new long[] { 10, 11 }), "Archive");
            Assert.AreEqual("UID COPY 10:11 Archive", cmd.Text);
        }

        [TestMethod]
        public void Copy_DestinationWithSpaces_QuotedMailbox()
        {
            var cmd = ImapCommandFormatter.Copy(ImapMessageSet.Single(1), "Sent Items");
            Assert.AreEqual("COPY 1 \"Sent Items\"", cmd.Text);
        }

        [TestMethod]
        public void Move_ProducesMoveCommand()
        {
            var cmd = ImapCommandFormatter.Move(ImapMessageSet.Single(1), "Trash");
            Assert.AreEqual("MOVE 1 Trash", cmd.Text);
        }

        [TestMethod]
        public void Move_UidSet_ProducesUidMove()
        {
            var cmd = ImapCommandFormatter.Move(
                ImapMessageSet.FromUids(new long[] { 10, 11 }), "Trash");
            Assert.AreEqual("UID MOVE 10:11 Trash", cmd.Text);
        }

        [TestMethod]
        public void Expunge_ProducesExpungeCommand()
        {
            var cmd = ImapCommandFormatter.Expunge();
            Assert.AreEqual("EXPUNGE", cmd.Text);
        }

        [TestMethod]
        public void Status_AllItems_ProducesStatusCommand()
        {
            var cmd = ImapCommandFormatter.Status(
                "INBOX",
                ImapStatusItems.Messages | ImapStatusItems.Recent | ImapStatusItems.Unseen |
                ImapStatusItems.UidNext | ImapStatusItems.UidValidity);
            Assert.AreEqual("STATUS INBOX (MESSAGES RECENT UNSEEN UIDNEXT UIDVALIDITY)", cmd.Text);
        }

        [TestMethod]
        public void Status_PartialItems_OnlyIncludesRequested()
        {
            var cmd = ImapCommandFormatter.Status("INBOX", ImapStatusItems.Messages | ImapStatusItems.Unseen);
            Assert.AreEqual("STATUS INBOX (MESSAGES UNSEEN)", cmd.Text);
        }

        [TestMethod]
        public void Status_FolderWithSpaces_QuotedMailbox()
        {
            var cmd = ImapCommandFormatter.Status("Sent Items", ImapStatusItems.Messages);
            Assert.AreEqual("STATUS \"Sent Items\" (MESSAGES)", cmd.Text);
        }

        [TestMethod]
        public void Search_SimpleCriteria_ProducesSearchCommand()
        {
            var cmd = ImapCommandFormatter.Search(
                ImapSearchCriteria.Create().From("alice").Unseen());
            Assert.AreEqual("SEARCH FROM \"alice\" UNSEEN", cmd.Text);
        }

        [TestMethod]
        public void Search_AllCriteria_ProducesSearchAll()
        {
            var cmd = ImapCommandFormatter.Search(ImapSearchCriteria.Create().All());
            Assert.AreEqual("SEARCH ALL", cmd.Text);
        }

        [TestMethod]
        public void UidSearch_ProducesUidSearchCommand()
        {
            var cmd = ImapCommandFormatter.UidSearch(
                ImapSearchCriteria.Create().Unseen());
            Assert.AreEqual("UID SEARCH UNSEEN", cmd.Text);
        }

        [TestMethod]
        public void Search_NullCriteria_Throws()
        {
            Assert.ThrowsException<ArgumentNullException>(() =>
                ImapCommandFormatter.Search(null!));
        }

        [TestMethod]
        public void UidSearch_NullCriteria_Throws()
        {
            Assert.ThrowsException<ArgumentNullException>(() =>
                ImapCommandFormatter.UidSearch(null!));
        }

        [TestMethod]
        public void FetchBodyPart_ProducesPartialFetchCommand()
        {
            var cmd = ImapCommandFormatter.FetchBodyPart(
                ImapMessageSet.Single(1), "1", 0, 1024);
            Assert.AreEqual("FETCH 1 BODY.PEEK[1]<0.1024>", cmd.Text);
        }

        [TestMethod]
        public void FetchBodyPart_HeaderSection_ProducesHeaderPartial()
        {
            var cmd = ImapCommandFormatter.FetchBodyPart(
                ImapMessageSet.Single(1), "HEADER", 0, 100);
            Assert.AreEqual("FETCH 1 BODY.PEEK[HEADER]<0.100>", cmd.Text);
        }

        [TestMethod]
        public void FetchBodyPart_NestedSection_ProducesNestedPartial()
        {
            var cmd = ImapCommandFormatter.FetchBodyPart(
                ImapMessageSet.Single(1), "2.1", 50, 200);
            Assert.AreEqual("FETCH 1 BODY.PEEK[2.1]<50.200>", cmd.Text);
        }

        [TestMethod]
        public void FetchBodyPart_UidSet_ProducesUidFetch()
        {
            var cmd = ImapCommandFormatter.FetchBodyPart(
                ImapMessageSet.FromUids(new long[] { 101 }), "1", 0, 100);
            Assert.AreEqual("UID FETCH 101 BODY.PEEK[1]<0.100>", cmd.Text);
        }

        [TestMethod]
        public void FetchBodyPart_NullArguments_Throw()
        {
            Assert.ThrowsException<ArgumentNullException>(() =>
                ImapCommandFormatter.FetchBodyPart(null!, "1", 0, 100));
            Assert.ThrowsException<ArgumentNullException>(() =>
                ImapCommandFormatter.FetchBodyPart(ImapMessageSet.Single(1), null!, 0, 100));
        }

        [TestMethod]
        public void Idle_ProducesIdleCommand()
        {
            var cmd = ImapCommandFormatter.Idle();
            Assert.AreEqual("IDLE", cmd.Text);
            Assert.AreEqual(0, cmd.Literals.Count);
        }
    }
}
