using System;
using System.IO;
using System.Text;
using DRIT.Mail.Pst.LTPLayer.PropertyContext;
using DRIT.Mail.Mapi.Property;
using DRIT.Mail.Pst.NDBLayer;
using DRIT.Mail.Pst.PhysicalLayout;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DRIT.Mail.Pst.UnitTest.LTPLayer.PropertyContext
{
    [TestClass]
    public class UnicodePropertyContextTests
    {
        [TestMethod]
        public void SetValue()
        {
            using (var stream = new MemoryStream())
            {
                var file = new PstFile(stream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var propertyContext = PropertyContextReaderWriter.Create(file.NodeDatabase, node);

                propertyContext.SetValue(Constants.PidTagMessageCodepage, PropertyType.PtypInteger32,
                    BitConverter.GetBytes(1201));
                propertyContext.SetValue(Constants.PidTagSubject, PropertyType.PtypString,
                    Encoding.Unicode.GetBytes("TestValue"));

                CollectionAssert.AreEqual(BitConverter.GetBytes(1201),
                    propertyContext.GetValue(Constants.PidTagMessageCodepage));
                CollectionAssert.AreEqual(Encoding.Unicode.GetBytes("TestValue"),
                    propertyContext.GetValue(Constants.PidTagSubject));
            }
        }

        [TestMethod]
        public void Write_Read()
        {
            using (var stream = new MemoryStream())
            {
                var file =  PstFile.CreateBlank(stream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var propertyContext =
                    PropertyContextReaderWriter.Create(file.NodeDatabase, node);

                propertyContext.SetValue(
                    Constants.PidTagMessageCodepage,
                    PropertyType.PtypInteger32,
                    BitConverter.GetBytes(1201));
                propertyContext.SetValue(
                    Constants.PidTagSubject,
                    PropertyType.PtypString,
                    Encoding.Unicode.GetBytes("TestValue"));

                propertyContext.Write();

                file.Write();

                var readFile = new PstFile(stream);

                var readPropertyContext = new PropertyContextReaderWriter(readFile, (uint) node.NbtEntry.NidValue);
                readPropertyContext.Read();

                Assert.AreEqual(2, readPropertyContext.PropertyContextStorage.Records.Count);

                Assert.AreEqual(1201,
                    BitConverter.ToInt32(readPropertyContext.GetValue(Constants.PidTagMessageCodepage), 0));
                Assert.AreEqual("TestValue",
                    Encoding.Unicode.GetString(readPropertyContext.GetValue(Constants.PidTagSubject)));
            }
        }

        [TestMethod]
        public void Change_Property_Value_Integer32()
        {
            using (var stream = new MemoryStream())
            {
                var file =  PstFile.CreateBlank(stream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var propertyContext =
                    PropertyContextReaderWriter.Create(file.NodeDatabase, node);

                propertyContext.SetValue(
                    Constants.PidTagMessageCodepage,
                    PropertyType.PtypInteger32,
                    BitConverter.GetBytes(1201));
                propertyContext.SetValue(
                    Constants.PidTagSubject,
                    PropertyType.PtypString,
                    Encoding.Unicode.GetBytes("TestValue"));

                propertyContext.Write();
                file.Write();

                var readFile = new PstFile(stream);

                var readPropertyContext = new PropertyContextReaderWriter(readFile, (uint) node.NbtEntry.NidValue);
                readPropertyContext.Read();

                Assert.AreEqual("TestValue",
                    Encoding.Unicode.GetString(readPropertyContext.GetValue(Constants.PidTagSubject)));
                readPropertyContext.SetValue(
                    Constants.PidTagMessageCodepage,
                    PropertyType.PtypInteger32,
                    BitConverter.GetBytes(1202));
                readPropertyContext.Write();

                readFile.Write();

                var changedFile = new PstFile(stream);

                var changedPropertyContext = new PropertyContextReaderWriter(changedFile,
                    (uint) node.NbtEntry.NidValue);
                changedPropertyContext.Read();


                Assert.AreEqual(2, changedPropertyContext.PropertyContextStorage.Records.Count);

                Assert.AreEqual(1202,
                    BitConverter.ToInt32(changedPropertyContext.GetValue(Constants.PidTagMessageCodepage), 0));
                Assert.AreEqual("TestValue",
                    Encoding.Unicode.GetString(changedPropertyContext.GetValue(Constants.PidTagSubject)));
            }
        }

        [TestMethod]
        public void Change_Property_Value_String()
        {
            using (var stream = new MemoryStream())
            {
                var file =  PstFile.CreateBlank(stream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var propertyContext =PropertyContextReaderWriter.Create(file.NodeDatabase, node);

                propertyContext.SetValue(
                    Constants.PidTagMessageCodepage,
                    PropertyType.PtypInteger32,
                    BitConverter.GetBytes(1201));
                propertyContext.SetValue(
                    Constants.PidTagSubject,
                    PropertyType.PtypString,
                    Encoding.Unicode.GetBytes("TestValue"));

                propertyContext.Write();
                file.Write();

                var readFile = new PstFile(stream);

                var readPropertyContext = new PropertyContextReaderWriter(readFile, (uint)node.NbtEntry.NidValue);
                readPropertyContext.Read();

                readPropertyContext.SetValue(
                    Constants.PidTagSubject,
                    PropertyType.PtypString,
                    Encoding.Unicode.GetBytes("TestValue2"));
                readPropertyContext.Write();

                readFile.Write();

                var changedFile = new PstFile(stream);

                var changedPropertyContext = new PropertyContextReaderWriter(changedFile,
                    (uint)node.NbtEntry.NidValue);
                changedPropertyContext.Read();


                Assert.AreEqual(2, changedPropertyContext.PropertyContextStorage.Records.Count);

                Assert.AreEqual(1201,
                    BitConverter.ToInt32(readPropertyContext.GetValue(Constants.PidTagMessageCodepage), 0));
                Assert.AreEqual("TestValue2",
                    Encoding.Unicode.GetString(readPropertyContext.GetValue(Constants.PidTagSubject)));
            }
        }

        [TestMethod]
        public void Remove_Property_Value()
        {
            using (var stream = new MemoryStream())
            {
                var file =  PstFile.CreateBlank(stream);
                Node node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);

                var propertyContext =
                    PropertyContextReaderWriter.Create(file.NodeDatabase, node);

                propertyContext.SetValue(
                    Constants.PidTagMessageCodepage,
                    PropertyType.PtypInteger32,
                    BitConverter.GetBytes(1201));
                propertyContext.SetValue(
                    Constants.PidTagSubject,
                    PropertyType.PtypString,
                    Encoding.Unicode.GetBytes("TestValue"));

                propertyContext.Write();
                file.Write();

                var readFile = new PstFile(stream);

                var readPropertyContext = new PropertyContextReaderWriter(readFile, (uint)node.NbtEntry.NidValue);
                readPropertyContext.Read();

                readPropertyContext.PropertyContextStorage.Records.Remove(Constants.PidTagMessageCodepage);
                readPropertyContext.Write();

                readFile.Write();

                var changedFile = new PstFile(stream);

                var changedPropertyContext = new PropertyContextReaderWriter(changedFile,
                    (uint)node.NbtEntry.NidValue);
                changedPropertyContext.Read();


                Assert.AreEqual(1, changedPropertyContext.PropertyContextStorage.Records.Count);

                Assert.IsNull(readPropertyContext.GetValue(Constants.PidTagMessageCodepage));
                Assert.AreEqual("TestValue",
                    Encoding.Unicode.GetString(readPropertyContext.GetValue(Constants.PidTagSubject)));
            }
        }
    }
}
