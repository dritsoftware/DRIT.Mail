using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Msg.UnitTest
{
    using System.IO;

    using DRIT.Mail.Mapi;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class EmbeddedMessageTests
    {
        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        ///     If there are multiple levels of Attachment objects; for example, if the Embedded Message object further has Attachment objects,
        ///     they are represented by substorages contained in the Embedded Message object storage and follow the regular storage semantics for Attachment objects. 
        ///     For each Recipient object of the Embedded Message object, there is a Recipient object storage contained in the Embedded Message object storage.
        ///     <para>
        ///         MS-OXMSG 2.2.2.1 Embedded Message Object Storage
        ///     </para>
        /// </remarks>
        [TestMethod]
        public void Four_levels_of_embedded_messages()
        {
            //TODO
        }

        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        ///     However, named property mapping information for any named properties on the Embedded Message object MUST be stored in the named property mapping storage under the top level, 
        ///     and the Embedded Message object MUST NOT contain a named property mapping storage.
        ///     <para>
        ///         MS-OXMSG 2.2.2.1 Embedded Message Object Storage
        ///     </para>
        /// </remarks>
        [TestMethod]
        public void When_embedding_a_msg_its_named_properties_should_be_added_to_top_level()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);

                var embeddedSource = new MapiMessage();
                embeddedSource.Subject = "Embedded Subject";
                embeddedSource.Classification = "TestClassification";

                var attachment = new MapiAttachment();
                attachment.AttachMethod = 5;
                attachment.EmbeddedMessage = embeddedSource;

                message.Attachments.Add(attachment);
                message.Save();
                stream.Position = 0;

                var loadedMessage = MsgMapiMessage.Load(stream);
                Assert.AreEqual(1, loadedMessage.Attachments.Count);
                Assert.IsTrue(loadedMessage.Attachments[0].IsEmbeddedMessage);

                var loadedEmbedded = loadedMessage.Attachments[0].EmbeddedMessage as MsgMapiMessage;
                Assert.IsNotNull(loadedEmbedded);
                Assert.AreEqual("Embedded Subject", loadedEmbedded.Subject);
                Assert.AreEqual("TestClassification", loadedEmbedded.Classification);
            }
        }
    }
}
