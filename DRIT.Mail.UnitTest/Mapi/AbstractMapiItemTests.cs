using DRIT.Mail.Pst.Shared.Date;

namespace DRIT.Mail.Mapi.UnitTest
{
    using System;
    using System.Text;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.Property;

    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class AbstractMapiItemTests
    {
        private StubMapiPropertyReaderWriter _propertyStorage;

        private StubMapiItem _mapiItem;

        [TestInitialize]
        public void TestInitialize()
        {
            this._propertyStorage = new StubMapiPropertyReaderWriter();
            this._mapiItem = new StubMapiItem(this._propertyStorage);
        }

        [TestMethod]
        public void Boolean()
        {
            Assert.IsNull(this._mapiItem.GetNullableBoolean(1));
            Assert.IsNull(this._mapiItem.GetNullableBoolean(PropertySetIdentifier.Mapi, 1));

            this._mapiItem.SetBoolean(1, true);

            Assert.IsTrue(this._mapiItem.GetBoolean(1));
            Assert.IsTrue(this._mapiItem.GetNullableBoolean(1).Value);


            this._mapiItem.SetBoolean(PropertySetIdentifier.Mapi, 1, true);

            Assert.IsTrue(this._mapiItem.GetBoolean(PropertySetIdentifier.Mapi, 1));
            Assert.IsTrue(this._mapiItem.GetNullableBoolean(PropertySetIdentifier.Mapi, 1).Value);

        }

        [TestMethod]
        public void Integer16_Exceptions()
        {
            Action a1 = () => this._mapiItem.GetInteger16(1);
            a1.ShouldThrow<ApplicationException>();

            Action a2 = () => this._mapiItem.GetInteger16(PropertySetIdentifier.Mapi, 1);
            a2.ShouldThrow<ApplicationException>();
        }

        [TestMethod]
        public void Integer16()
        {

            Assert.IsNull(this._mapiItem.GetNullableInteger16(1));
            Assert.IsNull(this._mapiItem.GetNullableInteger16(PropertySetIdentifier.Mapi, 1));
            Assert.IsNull(this._mapiItem.GetNullableInteger16("1"));

            this._mapiItem.SetInteger16(1, 2);

            Assert.AreEqual(2, this._mapiItem.GetInteger16(1));
            Assert.AreEqual(2, this._mapiItem.GetNullableInteger16(1).Value);

            this._mapiItem.SetInteger16(1, (short?)short.MinValue);
            Assert.AreEqual(short.MinValue, this._mapiItem.GetInteger16(1));

            this._mapiItem.SetInteger16(1, null);
            Assert.IsNull(this._mapiItem.GetNullableInteger16(1));

            this._mapiItem.SetInteger16(PropertySetIdentifier.Mapi, 1, 2);

            Assert.AreEqual(2, this._mapiItem.GetInteger16(PropertySetIdentifier.Mapi, 1));
            Assert.AreEqual(2, this._mapiItem.GetNullableInteger16(PropertySetIdentifier.Mapi, 1).Value);

            this._mapiItem.SetInteger16(PropertySetIdentifier.Mapi, 1, null);
            Assert.IsNull(this._mapiItem.GetNullableInteger16(PropertySetIdentifier.Mapi, 1));

            this._mapiItem.SetInteger16("1",3);
            Assert.AreEqual(3, this._mapiItem.GetNullableInteger16("1").Value);
        }

        [TestMethod]
        public void Integer32_Exceptions()
        {
            Action a1 = () => this._mapiItem.GetInteger32(1);
            a1.ShouldThrow<ApplicationException>();

            Action a2 = () => this._mapiItem.GetInteger32(PropertySetIdentifier.Mapi, 1);
            a2.ShouldThrow<ApplicationException>();
        }

        [TestMethod]
        public void Integer32()
        {

            Assert.IsNull(this._mapiItem.GetNullableInteger32(1));
            Assert.IsNull(this._mapiItem.GetNullableInteger32(PropertySetIdentifier.Mapi, 1));

            this._mapiItem.SetInteger32(1, 2);

            Assert.AreEqual(2, this._mapiItem.GetInteger32(1));
            Assert.AreEqual(2, this._mapiItem.GetNullableInteger32(1).Value);

            this._mapiItem.SetInteger32(1, (int?)int.MinValue);
            Assert.AreEqual(int.MinValue, this._mapiItem.GetInteger32(1));

            this._mapiItem.SetInteger32(1, null);
            Assert.IsNull(this._mapiItem.GetNullableInteger32(1));

            this._mapiItem.SetInteger32(PropertySetIdentifier.Mapi, 1, 2);

            Assert.AreEqual(2, this._mapiItem.GetInteger32(PropertySetIdentifier.Mapi, 1));
            Assert.AreEqual(2, this._mapiItem.GetNullableInteger32(PropertySetIdentifier.Mapi, 1).Value);

            this._mapiItem.SetInteger32(PropertySetIdentifier.Mapi, 1, null);
            Assert.IsNull(this._mapiItem.GetNullableInteger32(PropertySetIdentifier.Mapi, 1));
        }

        [TestMethod]
        public void Integer64()
        {

            Assert.IsNull(this._mapiItem.GetNullableInteger64(1));
            Assert.IsNull(this._mapiItem.GetNullableInteger64(PropertySetIdentifier.Mapi, 1));

            this._mapiItem.SetInteger64(1, 2);

            Assert.AreEqual(2, this._mapiItem.GetInteger64(1));
            Assert.AreEqual(2, this._mapiItem.GetNullableInteger64(1).Value);

            this._mapiItem.SetInteger64(1, (long?)long.MinValue);
            Assert.AreEqual(long.MinValue, this._mapiItem.GetInteger64(1));

            this._mapiItem.SetInteger64(1, null);
            Assert.IsNull(this._mapiItem.GetNullableInteger64(1));

            this._mapiItem.SetInteger64(PropertySetIdentifier.Mapi, 1, 2);

            Assert.AreEqual(2, this._mapiItem.GetInteger64(PropertySetIdentifier.Mapi, 1));
            Assert.AreEqual(2, this._mapiItem.GetNullableInteger64(PropertySetIdentifier.Mapi, 1).Value);

            this._mapiItem.SetInteger64(PropertySetIdentifier.Mapi, 1, null);
            Assert.IsNull(this._mapiItem.GetNullableInteger64(PropertySetIdentifier.Mapi, 1));
        }

        [TestMethod]
        public void Floating32()
        {
            Action a1 = () => this._mapiItem.GetFloating32(1);
            a1.ShouldThrow<ApplicationException>();

            Action a2 = () => this._mapiItem.GetFloating32(PropertySetIdentifier.Mapi, 1);
            a2.ShouldThrow<ApplicationException>();

            Assert.IsNull(this._mapiItem.GetNullableFloating32(1));
            Assert.IsNull(this._mapiItem.GetNullableFloating32(PropertySetIdentifier.Mapi, 1));

            this._mapiItem.SetFloating32(1, float.MaxValue);

            Assert.AreEqual(float.MaxValue, this._mapiItem.GetFloating32(1));
            Assert.AreEqual(float.MaxValue, this._mapiItem.GetNullableFloating32(1).Value);

            this._mapiItem.SetFloating32(1, (float?)float.MinValue);
            Assert.AreEqual(float.MinValue, this._mapiItem.GetFloating32(1));

            this._mapiItem.SetFloating32(1, null);
            Assert.IsNull(this._mapiItem.GetNullableFloating32(1));

            this._mapiItem.SetFloating32(PropertySetIdentifier.Mapi, 1, float.MaxValue);

            Assert.AreEqual(float.MaxValue, this._mapiItem.GetFloating32(PropertySetIdentifier.Mapi, 1));
            Assert.AreEqual(float.MaxValue, this._mapiItem.GetNullableFloating32(PropertySetIdentifier.Mapi, 1).Value);

            this._mapiItem.SetFloating32(PropertySetIdentifier.Mapi, 1, null);
            Assert.IsNull(this._mapiItem.GetNullableFloating32(PropertySetIdentifier.Mapi, 1));
        }

        [TestMethod]
        public void Floating64()
        {
            Action a1 = () => this._mapiItem.GetFloating64(1);
            a1.ShouldThrow<ApplicationException>();

            Action a2 = () => this._mapiItem.GetFloating64(PropertySetIdentifier.Mapi, 1);
            a2.ShouldThrow<ApplicationException>();

            Assert.IsNull(this._mapiItem.GetNullableFloating64(1));
            Assert.IsNull(this._mapiItem.GetNullableFloating64(PropertySetIdentifier.Mapi, 1));

            this._mapiItem.SetFloating64(1, float.MaxValue);

            Assert.AreEqual(float.MaxValue, this._mapiItem.GetFloating64(1));
            Assert.AreEqual(float.MaxValue, this._mapiItem.GetNullableFloating64(1).Value);

            this._mapiItem.SetFloating64(1, (float?)float.MinValue);
            Assert.AreEqual(float.MinValue, this._mapiItem.GetFloating64(1));

            this._mapiItem.SetFloating64(1, null);
            Assert.IsNull(this._mapiItem.GetNullableFloating64(1));

            this._mapiItem.SetFloating64(PropertySetIdentifier.Mapi, 1, float.MaxValue);

            Assert.AreEqual(float.MaxValue, this._mapiItem.GetFloating64(PropertySetIdentifier.Mapi, 1));
            Assert.AreEqual(float.MaxValue, this._mapiItem.GetNullableFloating64(PropertySetIdentifier.Mapi, 1).Value);

            this._mapiItem.SetFloating64(PropertySetIdentifier.Mapi, 1, null);
            Assert.IsNull(this._mapiItem.GetNullableFloating64(PropertySetIdentifier.Mapi, 1));
        }

        [TestMethod]
        public void FloatingTime()
        {
            Assert.IsNull(this._mapiItem.GetNullableFloatingTime(1));
            this._mapiItem.SetFloatingTime(1, new DateTime(2010, 1, 2));
            Assert.AreEqual(new DateTime(2010, 1, 2),this._mapiItem.GetFloatingTime(1));

            this._mapiItem.SetFloatingTime(1,null);
            Assert.IsNull(this._mapiItem.GetNullableFloatingTime(1));

            this._mapiItem.SetFloatingTime(PropertySetIdentifier.Mapi, 1, new DateTime(2010, 1, 3));
            Assert.AreEqual(new DateTime(2010, 1, 3), this._mapiItem.GetFloatingTime(PropertySetIdentifier.Mapi, 1));
            Assert.AreEqual(new DateTime(2010, 1, 3), this._mapiItem.GetNullableFloatingTime(PropertySetIdentifier.Mapi, 1));

            this._mapiItem.SetFloatingTime(PropertySetIdentifier.Mapi, 1, null);
            Assert.IsNull(this._mapiItem.GetNullableFloatingTime(PropertySetIdentifier.Mapi, 1));
        }

        [TestMethod]
        public void Time()
        {
            Assert.IsNull(this._mapiItem.GetNullableTime(1));
            this._mapiItem.SetTime(1, new DateTime(2010, 1, 2));
            Assert.AreEqual(new DateTime(2010, 1, 2), this._mapiItem.GetTime(1));

            this._mapiItem.SetFloatingTime(1, null);
            Assert.IsNull(this._mapiItem.GetNullableTime(1));

            this._mapiItem.SetTime(PropertySetIdentifier.Mapi, 1, new DateTime(2010, 1, 3));
            Assert.AreEqual(new DateTime(2010, 1, 3), this._mapiItem.GetTime(PropertySetIdentifier.Mapi, 1));
            Assert.AreEqual(new DateTime(2010, 1, 3), this._mapiItem.GetNullableTime(PropertySetIdentifier.Mapi, 1));

            this._mapiItem.SetTime(PropertySetIdentifier.Mapi, 1, null);
            Assert.IsNull(this._mapiItem.GetNullableTime(PropertySetIdentifier.Mapi, 1));
        }

        [TestMethod]
        public void Currency()
        {
            Assert.IsNull(this._mapiItem.GetNullableCurrency(1));
            this._mapiItem.SetCurrency(1, 9);
            Assert.AreEqual(9, this._mapiItem.GetCurrency(1));

            this._mapiItem.SetCurrency(1,null);
            Assert.IsNull(this._mapiItem.GetNullableCurrency(1));

            this._mapiItem.SetCurrency(PropertySetIdentifier.Mapi, 1, 10);
            Assert.AreEqual(10, this._mapiItem.GetCurrency(PropertySetIdentifier.Mapi, 1));
            Assert.AreEqual(10, this._mapiItem.GetNullableCurrency(PropertySetIdentifier.Mapi, 1));
        }

        [TestMethod]
        public void Guid()
        {
            //[Guid("93DF87A3-30E7-4F12-8959-E4993831F31F")]
            Assert.IsNull(this._mapiItem.GetNullableGuid(1));
            this._mapiItem.SetGuid(1, new Guid("93DF87A3-30E7-4F12-8959-E4993831F31F"));
            Assert.AreEqual(new Guid("93DF87A3-30E7-4F12-8959-E4993831F31F"), this._mapiItem.GetGuid(1));

            this._mapiItem.SetGuid(1, null);
            Assert.IsNull(this._mapiItem.GetNullableGuid(1));

            this._mapiItem.SetGuid(PropertySetIdentifier.Mapi, 1, new Guid("93DF87A3-30E7-4F12-8959-E4993831F31F"));
            Assert.AreEqual(new Guid("93DF87A3-30E7-4F12-8959-E4993831F31F"), this._mapiItem.GetGuid(PropertySetIdentifier.Mapi, 1));
            Assert.AreEqual(new Guid("93DF87A3-30E7-4F12-8959-E4993831F31F"), this._mapiItem.GetNullableGuid(PropertySetIdentifier.Mapi, 1));
        }

        [TestMethod]
        public void String8()
        {
            this._mapiItem.SetString8(1, "Test", Encoding.ASCII);
            Assert.AreEqual("Test", this._mapiItem.GetString8(1, Encoding.ASCII));

            this._mapiItem.SetString8(PropertySetIdentifier.Mapi, 2, "Test", Encoding.ASCII);
            Assert.AreEqual("Test", this._mapiItem.GetString8(PropertySetIdentifier.Mapi, 2, Encoding.ASCII));
        }

        [TestMethod]
        public void MultipleCurrency()
        {
            this._mapiItem.SetMultipleCurrency(1, new decimal[]{2, 3});
            CollectionAssert.AreEqual(new decimal[] { 2, 3 }, this._mapiItem.MapiPropertyReader.GetMultipleCurrency(1));

            this._mapiItem.SetMultipleCurrency(PropertySetIdentifier.Mapi, 2, new decimal[] { 3, 4 });
            CollectionAssert.AreEqual(new decimal[] { 3, 4 }, this._mapiItem.MapiPropertyReader.GetMultipleCurrency(PropertySetIdentifier.Mapi, 2));
        }

        [TestMethod]
        public void MultipleInteger16()
        {
            this._mapiItem.SetMultipleInteger16(1, new short[] { short.MinValue, short.MaxValue });
            CollectionAssert.AreEqual(new short[] { short.MinValue, short.MaxValue }, this._mapiItem.MapiPropertyReader.GetMultipleInteger16(1));

            this._mapiItem.SetMultipleInteger16(PropertySetIdentifier.Mapi, 2, new short[] { short.MinValue, short.MaxValue });
            CollectionAssert.AreEqual(new short[] { short.MinValue, short.MaxValue }, this._mapiItem.MapiPropertyReader.GetMultipleInteger16(PropertySetIdentifier.Mapi, 2));
        }

        [TestMethod]
        public void MultipleInteger64()
        {
            this._mapiItem.SetMultipleInteger64(1, new long[] { long.MinValue, long.MaxValue });
            CollectionAssert.AreEqual(new long[] { long.MinValue, long.MaxValue }, this._mapiItem.MapiPropertyReader.GetMultipleInteger64(1));

            this._mapiItem.SetMultipleInteger64(PropertySetIdentifier.Mapi, 2, new long[] { long.MinValue, long.MaxValue });
            CollectionAssert.AreEqual(new long[] { long.MinValue, long.MaxValue }, this._mapiItem.MapiPropertyReader.GetMultipleInteger64(PropertySetIdentifier.Mapi, 2));
        }

        [TestMethod]
        public void MultipleFloating32()
        {
            this._mapiItem.SetMultipleFloating32(1, new float[] { float.MinValue, float.MaxValue });
            CollectionAssert.AreEqual(new float[] { float.MinValue, float.MaxValue }, this._mapiItem.MapiPropertyReader.GetMultipleFloating32(1));

            this._mapiItem.SetMultipleFloating32(PropertySetIdentifier.Mapi, 2, new float[] { 3, 4 });
            CollectionAssert.AreEqual(new float[] { 3, 4 }, this._mapiItem.MapiPropertyReader.GetMultipleFloating32(PropertySetIdentifier.Mapi, 2));
        }

        [TestMethod]
        public void MultipleFloating64()
        {
            this._mapiItem.SetMultipleFloating64(1, new double[] { double.MinValue, double.MaxValue });
            CollectionAssert.AreEqual(new double[] { double.MinValue, double.MaxValue }, this._mapiItem.MapiPropertyReaderWriter.GetMultipleFloating64(1));

            this._mapiItem.SetMultipleFloating64(PropertySetIdentifier.Mapi, 2, new double[] { 3, 4 });
            CollectionAssert.AreEqual(new double[] { 3, 4 }, this._mapiItem.MapiPropertyReaderWriter.GetMultipleFloating64(PropertySetIdentifier.Mapi, 2));
        }

        /// <summary>
        ///     
        /// </summary>
        /// <remarks>
        ///     The OADate MaxValue claims to be the same as the DateTime.MaxValue, however there is a 9999 difference in the number of ticks.
        /// </remarks>
        [TestMethod]
        public void MultipleFloatingTime()
        {

            this._mapiItem.SetMultipleFloatingTime(1, new DateTime[] { new DateTime(1899, 12, 30), DateTime.MaxValue });
            var actualMaxValue = this._mapiItem.MapiPropertyReaderWriter.GetMultipleFloatingTime(1)[1];
            Assert.AreEqual(DateTime.MaxValue.Ticks-9999, actualMaxValue.Ticks);

            this._mapiItem.SetMultipleFloatingTime(1, new DateTime[] { new DateTime(2010, 1, 2), new DateTime(2010, 1, 3) });
            CollectionAssert.AreEqual(new DateTime[] { new DateTime(2010, 1, 2), new DateTime(2010, 1, 3) }, this._mapiItem.MapiPropertyReaderWriter.GetMultipleFloatingTime(1));

            this._mapiItem.SetMultipleFloatingTime(PropertySetIdentifier.Mapi, 2, new DateTime[] { new DateTime(2010, 1, 2), new DateTime(2010, 1, 3) });
            CollectionAssert.AreEqual(new DateTime[] { new DateTime(2010, 1, 2), new DateTime(2010, 1, 3) }, this._mapiItem.MapiPropertyReaderWriter.GetMultipleFloatingTime(PropertySetIdentifier.Mapi, 2));
        }

        [TestMethod]
        public void MultipleTime()
        {

            this._mapiItem.SetMultipleTime(1, new DateTime[] { new DateTime(1601, 1, 1, 0, 0, 0, DateTimeKind.Utc), DateTime.MaxValue });
            var actualMaxValue = this._mapiItem.MapiPropertyReaderWriter.GetMultipleTime(1)[1];
            Assert.AreEqual(DateTime.MaxValue.Ticks, actualMaxValue.Ticks);

            this._mapiItem.SetMultipleTime(1, new DateTime[] { new DateTime(2010, 1, 2), new DateTime(2010, 1, 3) });
            CollectionAssert.AreEqual(new DateTime[] { new DateTime(2010, 1, 2), new DateTime(2010, 1, 3) }, this._mapiItem.MapiPropertyReaderWriter.GetMultipleTime(1));

            this._mapiItem.SetMultipleTime(PropertySetIdentifier.Mapi, 2, new DateTime[] { new DateTime(2010, 1, 2), new DateTime(2010, 1, 3) });
            CollectionAssert.AreEqual(new DateTime[] { new DateTime(2010, 1, 2), new DateTime(2010, 1, 3) }, this._mapiItem.MapiPropertyReaderWriter.GetMultipleTime(PropertySetIdentifier.Mapi, 2));
        }

        [TestMethod]
        public void MultipleGuid()
        {
            //[Guid("B6DF117E-ECCF-4766-AFBD-90EC080C8B26")]
            this._mapiItem.SetMultipleGuid(1, new Guid[] { new Guid("93DF87A3-30E7-4F12-8959-E4993831F31F"), new Guid("B6DF117E-ECCF-4766-AFBD-90EC080C8B26") });
            CollectionAssert.AreEqual(new Guid[] { new Guid("93DF87A3-30E7-4F12-8959-E4993831F31F"), new Guid("B6DF117E-ECCF-4766-AFBD-90EC080C8B26") }, this._mapiItem.MapiPropertyReader.GetMultipleGuid(1));

            this._mapiItem.SetMultipleGuid(PropertySetIdentifier.Mapi, 2, new Guid[] { new Guid("93DF87A3-30E7-4F12-8959-E4993831F31F"), new Guid("B6DF117E-ECCF-4766-AFBD-90EC080C8B26") });
            CollectionAssert.AreEqual(new Guid[] { new Guid("93DF87A3-30E7-4F12-8959-E4993831F31F"), new Guid("B6DF117E-ECCF-4766-AFBD-90EC080C8B26") }, this._mapiItem.MapiPropertyReader.GetMultipleGuid(PropertySetIdentifier.Mapi, 2));
        }

        [TestMethod]
        public void MultipleString8()
        {
            this._mapiItem.SetMultipleString8(1, new string[]{"Test1","Test2"}, Encoding.ASCII);
            CollectionAssert.AreEqual(new string[] { "Test1", "Test2" }, this._mapiItem.GetMultipleString8(1, Encoding.ASCII));

            this._mapiItem.SetMultipleString8(PropertySetIdentifier.Mapi, 2, new string[] { "Test1", "Test2" }, Encoding.ASCII);
            CollectionAssert.AreEqual(new string[] { "Test1", "Test2" }, this._mapiItem.GetMultipleString8(PropertySetIdentifier.Mapi, 2, Encoding.ASCII));
        }

        [TestMethod]
        public void Properties()
        {
            this._mapiItem.Access = 1;
            Assert.AreEqual(1, this._mapiItem.Access);

            this._mapiItem.AccessLevel = 2;
            Assert.AreEqual(2, this._mapiItem.AccessLevel);

            this._mapiItem.ChangeKey = new byte[]{1, 2};
            CollectionAssert.AreEqual(new byte[] { 1, 2 }, this._mapiItem.ChangeKey);

            this._mapiItem.CreationTime = new DateTime(2010, 1, 2);
            Assert.AreEqual(new DateTime(2010, 1, 2), this._mapiItem.CreationTime);

            this._mapiItem.DisplayName = "TestDisplayName";
            Assert.AreEqual("TestDisplayName", this._mapiItem.DisplayName);

            this._mapiItem.FlagCompleteTime = new DateTime(2010, 1, 3);
            Assert.AreEqual(new DateTime(2010, 1, 3), this._mapiItem.FlagCompleteTime);
            
            this._mapiItem.FlagRequest = "TestFlagRequest";
            Assert.AreEqual("TestFlagRequest", this._mapiItem.FlagRequest);

            this._mapiItem.FlagStatus = 3;
            Assert.AreEqual(3,this._mapiItem.FlagStatus);

            this._mapiItem.FlagString = 4;
            Assert.AreEqual(4, this._mapiItem.FlagString);

            this._mapiItem.FollowupIcon = 5;
            Assert.AreEqual(5, this._mapiItem.FollowupIcon);

            this._mapiItem.LastModificationTime = new DateTime(2010, 1, 4);
            Assert.AreEqual(new DateTime(2010, 1, 4), this._mapiItem.LastModificationTime);

            this._mapiItem.LastModifierName = "TestLastModifierName";
            Assert.AreEqual("TestLastModifierName", this._mapiItem.LastModifierName);

            this._mapiItem.ObjectType = 6;
            Assert.AreEqual(6, this._mapiItem.ObjectType);

            this._mapiItem.RecordKey = new byte[] { 2, 3 };
            CollectionAssert.AreEqual(new byte[] { 2, 3 }, this._mapiItem.RecordKey);

            this._mapiItem.SearchKey = new byte[] { 3, 4 };
            CollectionAssert.AreEqual(new byte[] { 3, 4 }, this._mapiItem.SearchKey);
        }
    }

}
