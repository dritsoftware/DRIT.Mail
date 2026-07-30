namespace DRIT.Mail.Examples.Mbox
{
    using System;
    using System.IO;

    using DRIT.Mail.Rfc.Mbox;
    using DRIT.Mail.Rfc.Mime;

    internal static class Program
    {
        private static void Main()
        {
            // Load the message collection from an MBOX file.
            MboxMessageCollection messages = MboxMessageCollection.Load("Collection.mbox");

            Console.WriteLine("Loaded {0} message(s) from Collection.mbox", messages.Count);
            Console.WriteLine();

            // Display message information.
            foreach (MimeMessage message in messages)
            {
                Console.WriteLine("From: {0}", message.From);
                Console.WriteLine("Subject: {0}", message.Subject);
                Console.WriteLine("Body: {0}", message.TextBody);
                Console.WriteLine();
            }

            // Create a new message.
            MimeMessage newMessage = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("receiver@example.com"))
                .Subject("Test email message with a text body")
                .TextBody("This is a test message with a text body.")
                .Build();

            // Add the message to the collection.
            messages.Add(newMessage);

            // Save the message collection.
            messages.Save("Modified Collection.mbox");

            Console.WriteLine("Saved {0} message(s) to Modified Collection.mbox", messages.Count);
            Console.WriteLine();

            // Verify the saved file re-loads with count = original + 1.
            MboxMessageCollection reloaded = MboxMessageCollection.Load("Modified Collection.mbox");
            Console.WriteLine("Re-loaded {0} message(s) from Modified Collection.mbox", reloaded.Count);
        }
    }
}