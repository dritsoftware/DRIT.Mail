namespace DRIT.Mail.Msg.UnitTest
{
    using System;
    using System.IO;

    using DRIT.Mail.Mapi.Property;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class FixedLengthPropertyEntryTests
    {
        [TestMethod]
        public void CreationTime_Write_Read()
        {
            var entry = new FixedLengthPropertyEntry();
            entry.PropertyType = PropertyType.PtypTime;
            entry.PropertyIdentifier = Constants.PidTagCreationTime;
            entry.Readable = true;
        
            long fileTimeUtc = new DateTime(2010, 3, 2).ToFileTimeUtc();
            entry.Value = BitConverter.GetBytes(fileTimeUtc);

            var actualEntry = new FixedLengthPropertyEntry();
            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);

                entry.Write(writer);
                stream.Position = 0;

                var reader = new BinaryReader(stream);
                actualEntry.Read(reader);
            }

            Assert.AreEqual(entry.PropertyType,actualEntry.PropertyType);
            Assert.AreEqual(entry.PropertyIdentifier, actualEntry.PropertyIdentifier);
            Assert.AreEqual(entry.Flags, actualEntry.Flags);
            Assert.AreEqual(fileTimeUtc, BitConverter.ToInt64(actualEntry.Value, 0));
        }
    }
}
