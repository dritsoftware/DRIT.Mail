namespace DRIT.Mail.Mapi.UnitTest
{
    using System;
    using System.Text;

    using DRIT.Mail.Mapi.Property;

    using FluentAssertions;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class AbstractMapiPropertyReaderWriterTests
    {
        private StubMapiPropertyReaderWriter _propertyStorage;

        [TestInitialize]
        public void TestInitialize()
        {
            this._propertyStorage = new StubMapiPropertyReaderWriter();
        }

        [TestMethod]
        public void Integer16_Exceptions()
        {
            Action a1 = () => this._propertyStorage.GetInteger16(1);
            a1.ShouldThrow<ApplicationException>();

            Action a2 = () => this._propertyStorage.GetInteger16(PropertySetIdentifier.Mapi, 1);
            a2.ShouldThrow<ApplicationException>();
        }

        [TestMethod]
        public void Integer16()
        {
            Assert.IsNull(this._propertyStorage.GetNullableInteger16(1));
            Assert.IsNull(this._propertyStorage.GetNullableInteger16(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetInteger16(1, 2);

            Assert.AreEqual(2, this._propertyStorage.GetInteger16(1));
            Assert.AreEqual(2, this._propertyStorage.GetNullableInteger16(1).Value);

            this._propertyStorage.SetInteger16(1, (short?)short.MinValue);
            Assert.AreEqual(short.MinValue, this._propertyStorage.GetInteger16(1));

            this._propertyStorage.SetInteger16(1, null);
            Assert.IsNull(this._propertyStorage.GetNullableInteger16(1));

            this._propertyStorage.SetInteger16(PropertySetIdentifier.Mapi, 1, 2);

            Assert.AreEqual(2, this._propertyStorage.GetInteger16(PropertySetIdentifier.Mapi, 1));
            Assert.AreEqual(2, this._propertyStorage.GetNullableInteger16(PropertySetIdentifier.Mapi, 1).Value);

            this._propertyStorage.SetInteger16(PropertySetIdentifier.Mapi, 1, null);
            Assert.IsNull(this._propertyStorage.GetNullableInteger16(PropertySetIdentifier.Mapi, 1));
        }

        [TestMethod]
        public void Integer32_Exceptions()
        {
            Action a1 = () => this._propertyStorage.GetInteger32(1);
            a1.ShouldThrow<ApplicationException>();

            Action a2 = () => this._propertyStorage.GetInteger32(PropertySetIdentifier.Mapi, 1);
            a2.ShouldThrow<ApplicationException>();
        }

        [TestMethod]
        public void Integer32()
        {
            
            Assert.IsNull(this._propertyStorage.GetNullableInteger32(1));
            Assert.IsNull(this._propertyStorage.GetNullableInteger32(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetInteger32(1, 2);

            Assert.AreEqual(2, this._propertyStorage.GetInteger32(1));
            Assert.AreEqual(2, this._propertyStorage.GetNullableInteger32(1).Value);

            this._propertyStorage.SetInteger32(1, (int?)int.MinValue);
            Assert.AreEqual(int.MinValue, this._propertyStorage.GetInteger32(1));

            this._propertyStorage.SetInteger32(1, null);
            Assert.IsNull(this._propertyStorage.GetNullableInteger32(1));

            this._propertyStorage.SetInteger32(PropertySetIdentifier.Mapi, 1, 2);

            Assert.AreEqual(2, this._propertyStorage.GetInteger32(PropertySetIdentifier.Mapi, 1));
            Assert.AreEqual(2, this._propertyStorage.GetNullableInteger32(PropertySetIdentifier.Mapi, 1).Value);

            this._propertyStorage.SetInteger32(PropertySetIdentifier.Mapi, 1, null);
            Assert.IsNull(this._propertyStorage.GetNullableInteger32(PropertySetIdentifier.Mapi, 1));
        }

        [TestMethod]
        public void Floating32()
        {
            Action a1 = () => this._propertyStorage.GetFloating32(1);
            a1.ShouldThrow<ApplicationException>();

            Action a2 = () => this._propertyStorage.GetFloating32(PropertySetIdentifier.Mapi, 1);
            a2.ShouldThrow<ApplicationException>();

            Assert.IsNull(this._propertyStorage.GetNullableFloating32(1));
            Assert.IsNull(this._propertyStorage.GetNullableFloating32(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetFloating32(1, float.MaxValue);

            Assert.AreEqual(float.MaxValue, this._propertyStorage.GetFloating32(1));
            Assert.AreEqual(float.MaxValue, this._propertyStorage.GetNullableFloating32(1).Value);

            this._propertyStorage.SetFloating32(1, (float?)float.MinValue);
            Assert.AreEqual(float.MinValue, this._propertyStorage.GetFloating32(1));

            this._propertyStorage.SetFloating32(1, null);
            Assert.IsNull(this._propertyStorage.GetNullableFloating32(1));

            this._propertyStorage.SetFloating32(PropertySetIdentifier.Mapi, 1, float.MaxValue);

            Assert.AreEqual(float.MaxValue, this._propertyStorage.GetFloating32(PropertySetIdentifier.Mapi, 1));
            Assert.AreEqual(float.MaxValue, this._propertyStorage.GetNullableFloating32(PropertySetIdentifier.Mapi, 1).Value);

            this._propertyStorage.SetFloating32(PropertySetIdentifier.Mapi, 1, null);
            Assert.IsNull(this._propertyStorage.GetNullableFloating32(PropertySetIdentifier.Mapi, 1));
        }

        [TestMethod]
        public void Floating64()
        {
            Action a1 = () => this._propertyStorage.GetFloating64(1);
            a1.ShouldThrow<ApplicationException>();

            Action a2 = () => this._propertyStorage.GetFloating64(PropertySetIdentifier.Mapi, 1);
            a2.ShouldThrow<ApplicationException>();

            Assert.IsNull(this._propertyStorage.GetNullableFloating64(1));
            Assert.IsNull(this._propertyStorage.GetNullableFloating64(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetFloating64(1, double.MaxValue);

            Assert.AreEqual(double.MaxValue, this._propertyStorage.GetFloating64(1));
            Assert.AreEqual(double.MaxValue, this._propertyStorage.GetNullableFloating64(1).Value);

            this._propertyStorage.SetFloating64(1, (double?)double.MinValue);
            Assert.AreEqual(double.MinValue, this._propertyStorage.GetFloating64(1));

            this._propertyStorage.SetFloating64(1, null);
            Assert.IsNull(this._propertyStorage.GetNullableFloating64(1));

            this._propertyStorage.SetFloating64(PropertySetIdentifier.Mapi, 1, double.MaxValue);

            Assert.AreEqual(double.MaxValue, this._propertyStorage.GetFloating64(PropertySetIdentifier.Mapi, 1));
            Assert.AreEqual(double.MaxValue, this._propertyStorage.GetNullableFloating64(PropertySetIdentifier.Mapi, 1).Value);

            this._propertyStorage.SetFloating64(PropertySetIdentifier.Mapi, 1, null);
            Assert.IsNull(this._propertyStorage.GetNullableFloating64(PropertySetIdentifier.Mapi, 1));
        }

        [TestMethod]
        public void Currency()
        {
            Action a1 = () => this._propertyStorage.GetCurrency(1);
            a1.ShouldThrow<ApplicationException>();

            Action a2 = () => this._propertyStorage.GetCurrency(PropertySetIdentifier.Mapi, 1);
            a2.ShouldThrow<ApplicationException>();

            Assert.IsNull(this._propertyStorage.GetNullableCurrency(1));
            Assert.IsNull(this._propertyStorage.GetNullableCurrency(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetCurrency(1, 1.1m);

            Assert.AreEqual(1.1m, this._propertyStorage.GetCurrency(1));
            Assert.AreEqual(1.1m, this._propertyStorage.GetNullableCurrency(1).Value);

            this._propertyStorage.SetCurrency(1, (decimal?)1.2m);
            Assert.AreEqual(1.2m, this._propertyStorage.GetCurrency(1));

            this._propertyStorage.SetCurrency(1, null);
            Assert.IsNull(this._propertyStorage.GetNullableCurrency(1));

            this._propertyStorage.SetCurrency(PropertySetIdentifier.Mapi, 1, 1.1m);

            Assert.AreEqual(1.1m, this._propertyStorage.GetCurrency(PropertySetIdentifier.Mapi, 1));
            Assert.AreEqual(1.1m, this._propertyStorage.GetNullableCurrency(PropertySetIdentifier.Mapi, 1).Value);

            this._propertyStorage.SetCurrency(PropertySetIdentifier.Mapi, 1, null);
            Assert.IsNull(this._propertyStorage.GetNullableCurrency(PropertySetIdentifier.Mapi, 1));
        }

        [TestMethod]
        public void FloatingTime_Exceptions()
        {
            Action a1 = () => this._propertyStorage.GetFloatingTime(1);
            a1.ShouldThrow<ApplicationException>();

            Action a2 = () => this._propertyStorage.GetFloatingTime(PropertySetIdentifier.Mapi, 1);
            a2.ShouldThrow<ApplicationException>();
        }

        [TestMethod]
        public void FloatingTime()
        {
            var expected = new DateTime(2010, 3, 25);
            var expected2 = new DateTime(2010, 3, 25);

            Assert.IsNull(this._propertyStorage.GetNullableFloatingTime(1));
            Assert.IsNull(this._propertyStorage.GetNullableFloatingTime(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetFloatingTime(1, expected);

            Assert.AreEqual(expected, this._propertyStorage.GetFloatingTime(1));
            Assert.AreEqual(expected, this._propertyStorage.GetNullableFloatingTime(1).Value);

            this._propertyStorage.SetFloatingTime(1, (DateTime?)expected2);
            Assert.AreEqual(expected2, this._propertyStorage.GetFloatingTime(1));

            this._propertyStorage.SetFloatingTime(1, null);
            Assert.IsNull(this._propertyStorage.GetNullableFloatingTime(1));

            this._propertyStorage.SetFloatingTime(PropertySetIdentifier.Mapi, 1, expected);

            Assert.AreEqual(expected, this._propertyStorage.GetFloatingTime(PropertySetIdentifier.Mapi, 1));
            Assert.AreEqual(expected, this._propertyStorage.GetNullableFloatingTime(PropertySetIdentifier.Mapi, 1).Value);

            this._propertyStorage.SetFloatingTime(PropertySetIdentifier.Mapi, 1, null);
            Assert.IsNull(this._propertyStorage.GetNullableFloatingTime(PropertySetIdentifier.Mapi, 1));
        }

        [TestMethod]
        public void Boolean_Exceptions()
        {
            Action a1 = () => this._propertyStorage.GetBoolean(1);
            a1.ShouldThrow<ApplicationException>();

            Action a2 = () => this._propertyStorage.GetBoolean(PropertySetIdentifier.Mapi, 1);
            a2.ShouldThrow<ApplicationException>();
        }

        [TestMethod]
        public void Boolean()
        {
            
            Assert.IsNull(this._propertyStorage.GetNullableBoolean(1));
            Assert.IsNull(this._propertyStorage.GetNullableBoolean(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetBoolean(1, true);

            Assert.AreEqual(true, this._propertyStorage.GetBoolean(1));
            Assert.AreEqual(true, this._propertyStorage.GetNullableBoolean(1).Value);

            this._propertyStorage.SetBoolean(1, (bool?)false);
            Assert.AreEqual(false, this._propertyStorage.GetBoolean(1));

            this._propertyStorage.SetBoolean(1, null);
            Assert.IsNull(this._propertyStorage.GetNullableBoolean(1));

            this._propertyStorage.SetBoolean(PropertySetIdentifier.Mapi, 1, true);

            Assert.AreEqual(true, this._propertyStorage.GetBoolean(PropertySetIdentifier.Mapi, 1));
            Assert.AreEqual(true, this._propertyStorage.GetNullableBoolean(PropertySetIdentifier.Mapi, 1).Value);

            this._propertyStorage.SetBoolean(PropertySetIdentifier.Mapi, 1, null);
            Assert.IsNull(this._propertyStorage.GetNullableBoolean(PropertySetIdentifier.Mapi, 1));
        }

        [TestMethod]
        public void Integer64_Exceptions()
        {
            Action a1 = () => this._propertyStorage.GetInteger64(1);
            a1.ShouldThrow<ApplicationException>();

            Action a2 = () => this._propertyStorage.GetInteger64(PropertySetIdentifier.Mapi, 1);
            a2.ShouldThrow<ApplicationException>();
        }

        [TestMethod]
        public void Integer64()
        {
            
            Assert.IsNull(this._propertyStorage.GetNullableInteger64(1));
            Assert.IsNull(this._propertyStorage.GetNullableInteger64(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetInteger64(1, long.MaxValue);

            Assert.AreEqual(long.MaxValue, this._propertyStorage.GetInteger64(1));
            Assert.AreEqual(long.MaxValue, this._propertyStorage.GetNullableInteger64(1).Value);

            this._propertyStorage.SetInteger64(1, (long?)long.MinValue);
            Assert.AreEqual(long.MinValue, this._propertyStorage.GetInteger64(1));

            this._propertyStorage.SetInteger64(1, null);
            Assert.IsNull(this._propertyStorage.GetNullableInteger64(1));

            this._propertyStorage.SetInteger64(PropertySetIdentifier.Mapi, 1, long.MaxValue);

            Assert.AreEqual(long.MaxValue, this._propertyStorage.GetInteger64(PropertySetIdentifier.Mapi, 1));
            Assert.AreEqual(long.MaxValue, this._propertyStorage.GetNullableInteger64(PropertySetIdentifier.Mapi, 1).Value);

            this._propertyStorage.SetInteger64(PropertySetIdentifier.Mapi, 1, null);
            Assert.IsNull(this._propertyStorage.GetNullableInteger64(PropertySetIdentifier.Mapi, 1));
        }

        [TestMethod]
        public void String()
        {
            var expected = "Test";

            Assert.IsNull(this._propertyStorage.GetString(1));
            Assert.IsNull(this._propertyStorage.GetString(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetString(1, expected);

            Assert.AreEqual(expected, this._propertyStorage.GetString(1));


            this._propertyStorage.SetString(1, null);
            Assert.IsNull(this._propertyStorage.GetString(1));

            this._propertyStorage.SetString(PropertySetIdentifier.Mapi, 1, expected);

            Assert.AreEqual(expected, this._propertyStorage.GetString(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetString(PropertySetIdentifier.Mapi, 1, null);
            Assert.IsNull(this._propertyStorage.GetString(PropertySetIdentifier.Mapi, 1));
        }

        [TestMethod]
        public void String_PropertyString()
        {
            var propertyName = "Name";
            var expected = "Test";

            Assert.IsNull(this._propertyStorage.GetString(propertyName));


            this._propertyStorage.SetString(propertyName, expected);

            Assert.AreEqual(expected, this._propertyStorage.GetString(propertyName));


            this._propertyStorage.SetString(propertyName, null);
            Assert.IsNull(this._propertyStorage.GetString(propertyName));
        }

        [TestMethod]
        public void String8()
        {
            var encoding = Encoding.ASCII;

            var expected = "Test";

            Assert.IsNull(this._propertyStorage.GetString8(1, encoding));
            Assert.IsNull(this._propertyStorage.GetString8(PropertySetIdentifier.Mapi, 1, encoding));

            this._propertyStorage.SetString8(1, expected, encoding);

            Assert.AreEqual(expected, this._propertyStorage.GetString8(1, encoding));


            this._propertyStorage.SetString8(1, null, encoding);
            Assert.IsNull(this._propertyStorage.GetString8(1, encoding));

            this._propertyStorage.SetString8(PropertySetIdentifier.Mapi, 1, expected, encoding);

            Assert.AreEqual(expected, this._propertyStorage.GetString8(PropertySetIdentifier.Mapi, 1, encoding));

            this._propertyStorage.SetString8(PropertySetIdentifier.Mapi, 1, null, encoding);
            Assert.IsNull(this._propertyStorage.GetString8(PropertySetIdentifier.Mapi, 1, encoding));
        }

        [TestMethod]
        public void Time_Exceptions()
        {
            Action a1 = () => this._propertyStorage.GetTime(1);
            a1.ShouldThrow<ApplicationException>();

            Action a2 = () => this._propertyStorage.GetTime(PropertySetIdentifier.Mapi, 1);
            a2.ShouldThrow<ApplicationException>();
        }

        [TestMethod]
        public void Time()
        {
            var expected = new DateTime(2010, 3, 25);
            var expected2 = new DateTime(2012, 3, 25);

            Assert.IsNull(this._propertyStorage.GetNullableTime(1));
            Assert.IsNull(this._propertyStorage.GetNullableTime(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetTime(1, expected);

            Assert.AreEqual(expected, this._propertyStorage.GetTime(1));
            Assert.AreEqual(expected, this._propertyStorage.GetNullableTime(1).Value);

            this._propertyStorage.SetTime(1, expected2);
            Assert.AreEqual(expected2, this._propertyStorage.GetTime(1));

            this._propertyStorage.SetTime(1, null);
            Assert.IsNull(this._propertyStorage.GetNullableTime(1));

            this._propertyStorage.SetTime(PropertySetIdentifier.Mapi, 1, expected);

            Assert.AreEqual(expected, this._propertyStorage.GetTime(PropertySetIdentifier.Mapi, 1));
            Assert.AreEqual(expected, this._propertyStorage.GetNullableTime(PropertySetIdentifier.Mapi, 1).Value);

            this._propertyStorage.SetTime(PropertySetIdentifier.Mapi, 1, null);
            Assert.IsNull(this._propertyStorage.GetNullableTime(PropertySetIdentifier.Mapi, 1));
        }

        

        [TestMethod]
        public void Guid_Exceptions()
        {
            Action a1 = () => this._propertyStorage.GetGuid(1);
            a1.ShouldThrow<ApplicationException>();

            Action a2 = () => this._propertyStorage.GetGuid(PropertySetIdentifier.Mapi, 1);
            a2.ShouldThrow<ApplicationException>();
        }

        [TestMethod]
        public void Guid()
        {
            var expected = new Guid("22AE2D6C-3EF0-4B01-85E2-056D391FB6B1");
            var expected2 = new Guid("32AE2D6C-3EF0-4B01-85E2-056D391FB6B1");

            Assert.IsNull(this._propertyStorage.GetNullableGuid(1));
            Assert.IsNull(this._propertyStorage.GetNullableGuid(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetGuid(1, expected);

            Assert.AreEqual(expected, this._propertyStorage.GetGuid(1));
            Assert.AreEqual(expected, this._propertyStorage.GetNullableGuid(1).Value);

            this._propertyStorage.SetGuid(1, expected2);
            Assert.AreEqual(expected2, this._propertyStorage.GetGuid(1));


            this._propertyStorage.SetGuid(1, null);
            Assert.IsNull(this._propertyStorage.GetNullableGuid(1));



            this._propertyStorage.SetGuid(PropertySetIdentifier.Mapi, 1, expected);

            Assert.AreEqual(expected, this._propertyStorage.GetGuid(PropertySetIdentifier.Mapi, 1));
            Assert.AreEqual(expected, this._propertyStorage.GetNullableGuid(PropertySetIdentifier.Mapi, 1).Value);

            this._propertyStorage.SetGuid(PropertySetIdentifier.Mapi, 1, null);
            Assert.IsNull(this._propertyStorage.GetNullableGuid(PropertySetIdentifier.Mapi, 1));
        }

        [TestMethod]
        public void Binary()
        {
            var expected = new byte[] { 1, 2, 3, 4, 5 };

            Assert.IsNull(this._propertyStorage.GetBinary(1));
            Assert.IsNull(this._propertyStorage.GetBinary(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetBinary(1, expected);

            Assert.AreEqual(expected, this._propertyStorage.GetBinary(1));


            this._propertyStorage.SetBinary(1, null);
            Assert.IsNull(this._propertyStorage.GetBinary(1));

            this._propertyStorage.SetBinary(PropertySetIdentifier.Mapi, 1, expected);

            Assert.AreEqual(expected, this._propertyStorage.GetBinary(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetBinary(PropertySetIdentifier.Mapi, 1, null);
            Assert.IsNull(this._propertyStorage.GetBinary(PropertySetIdentifier.Mapi, 1));
        }

        [TestMethod]
        public void MultipleInteger16()
        {
            var expected = new short[] { 1, 2, 3, 4, 5 };

            Assert.IsNull(this._propertyStorage.GetMultipleInteger16(1));
            Assert.IsNull(this._propertyStorage.GetMultipleInteger16(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetMultipleInteger16(1, expected);

            CollectionAssert.AreEqual(expected, this._propertyStorage.GetMultipleInteger16(1));


            this._propertyStorage.SetMultipleInteger16(1, null);
            Assert.IsNull(this._propertyStorage.GetMultipleInteger16(1));

            this._propertyStorage.SetMultipleInteger16(PropertySetIdentifier.Mapi, 1, expected);

            CollectionAssert.AreEqual(expected, this._propertyStorage.GetMultipleInteger16(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetMultipleInteger16(PropertySetIdentifier.Mapi, 1, null);
            Assert.IsNull(this._propertyStorage.GetMultipleInteger16(PropertySetIdentifier.Mapi, 1));
        }

        [TestMethod]
        public void MultipleInteger32()
        {
            var expected = new[] { int.MaxValue - 1, int.MaxValue - 2, int.MaxValue - 3, int.MaxValue - 4, int.MaxValue - 5 };

            Assert.IsNull(this._propertyStorage.GetMultipleInteger32(1));
            Assert.IsNull(this._propertyStorage.GetMultipleInteger32(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetMultipleInteger32(1, expected);

            CollectionAssert.AreEqual(expected, this._propertyStorage.GetMultipleInteger32(1));


            this._propertyStorage.SetMultipleInteger32(1, null);
            Assert.IsNull(this._propertyStorage.GetMultipleInteger32(1));

            this._propertyStorage.SetMultipleInteger32(PropertySetIdentifier.Mapi, 1, expected);

            CollectionAssert.AreEqual(expected, this._propertyStorage.GetMultipleInteger32(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetMultipleInteger32(PropertySetIdentifier.Mapi, 1, null);
            Assert.IsNull(this._propertyStorage.GetMultipleInteger32(PropertySetIdentifier.Mapi, 1));
        }

        [TestMethod]
        public void MultipleFloating32()
        {
            var expected = new[] { float.MaxValue - 1, float.MaxValue - 2, float.MaxValue - 3, float.MaxValue - 4, float.MaxValue - 5 };

            Assert.IsNull(this._propertyStorage.GetMultipleFloating32(1));
            Assert.IsNull(this._propertyStorage.GetMultipleFloating32(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetMultipleFloating32(1, expected);

            CollectionAssert.AreEqual(expected, this._propertyStorage.GetMultipleFloating32(1));


            this._propertyStorage.SetMultipleFloating32(1, null);
            Assert.IsNull(this._propertyStorage.GetMultipleFloating32(1));

            this._propertyStorage.SetMultipleFloating32(PropertySetIdentifier.Mapi, 1, expected);

            CollectionAssert.AreEqual(expected, this._propertyStorage.GetMultipleFloating32(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetMultipleFloating32(PropertySetIdentifier.Mapi, 1, null);
            Assert.IsNull(this._propertyStorage.GetMultipleFloating32(PropertySetIdentifier.Mapi, 1));
        }

        [TestMethod]
        public void MultipleFloating64()
        {
            var expected = new[] { double.MaxValue - 1, double.MaxValue - 2, double.MaxValue - 3, double.MaxValue - 4, double.MaxValue - 5 };

            Assert.IsNull(this._propertyStorage.GetMultipleFloating64(1));
            Assert.IsNull(this._propertyStorage.GetMultipleFloating64(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetMultipleFloating64(1, expected);

            CollectionAssert.AreEqual(expected, this._propertyStorage.GetMultipleFloating64(1));


            this._propertyStorage.SetMultipleFloating64(1, null);
            Assert.IsNull(this._propertyStorage.GetMultipleFloating64(1));

            this._propertyStorage.SetMultipleFloating64(PropertySetIdentifier.Mapi, 1, expected);

            CollectionAssert.AreEqual(expected, this._propertyStorage.GetMultipleFloating64(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetMultipleFloating64(PropertySetIdentifier.Mapi, 1, null);
            Assert.IsNull(this._propertyStorage.GetMultipleFloating64(PropertySetIdentifier.Mapi, 1));
        }


        [TestMethod]
        public void MultipleCurrency()
        {
            var expected = new[] { 1.1m, 2.2m, 3.3m, 4.4m, 5.5m };

            Assert.IsNull(this._propertyStorage.GetMultipleCurrency(1));
            Assert.IsNull(this._propertyStorage.GetMultipleCurrency(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetMultipleCurrency(1, expected);

            CollectionAssert.AreEqual(expected, this._propertyStorage.GetMultipleCurrency(1));


            this._propertyStorage.SetMultipleCurrency(1, null);
            Assert.IsNull(this._propertyStorage.GetMultipleCurrency(1));

            this._propertyStorage.SetMultipleCurrency(PropertySetIdentifier.Mapi, 1, expected);

            CollectionAssert.AreEqual(expected, this._propertyStorage.GetMultipleCurrency(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetMultipleCurrency(PropertySetIdentifier.Mapi, 1, null);
            Assert.IsNull(this._propertyStorage.GetMultipleCurrency(PropertySetIdentifier.Mapi, 1));
        }

        [TestMethod]
        public void MultipleFloatingTime()
        {
            var baseDate = new DateTime(2010, 3, 25);
            var expected = new[] { baseDate, baseDate.AddDays(1), baseDate.AddDays(2), baseDate.AddDays(3), baseDate.AddDays(4) };

            Assert.IsNull(this._propertyStorage.GetMultipleFloatingTime(1));
            Assert.IsNull(this._propertyStorage.GetMultipleFloatingTime(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetMultipleFloatingTime(1, expected);

            CollectionAssert.AreEqual(expected, this._propertyStorage.GetMultipleFloatingTime(1));


            this._propertyStorage.SetMultipleFloatingTime(1, null);
            Assert.IsNull(this._propertyStorage.GetMultipleFloatingTime(1));

            this._propertyStorage.SetMultipleFloatingTime(PropertySetIdentifier.Mapi, 1, expected);

            CollectionAssert.AreEqual(expected, this._propertyStorage.GetMultipleFloatingTime(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetMultipleFloatingTime(PropertySetIdentifier.Mapi, 1, null);
            Assert.IsNull(this._propertyStorage.GetMultipleFloatingTime(PropertySetIdentifier.Mapi, 1));
        }

        [TestMethod]
        public void MultipleInteger64()
        {
            var expected = new[] { long.MaxValue - 1, long.MaxValue - 2, long.MaxValue - 3, long.MaxValue - 4, long.MaxValue - 5 };

            Assert.IsNull(this._propertyStorage.GetMultipleInteger64(1));
            Assert.IsNull(this._propertyStorage.GetMultipleInteger64(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetMultipleInteger64(1, expected);

            CollectionAssert.AreEqual(expected, this._propertyStorage.GetMultipleInteger64(1));


            this._propertyStorage.SetMultipleInteger64(1, null);
            Assert.IsNull(this._propertyStorage.GetMultipleInteger64(1));

            this._propertyStorage.SetMultipleInteger64(PropertySetIdentifier.Mapi, 1, expected);

            CollectionAssert.AreEqual(expected, this._propertyStorage.GetMultipleInteger64(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetMultipleInteger64(PropertySetIdentifier.Mapi, 1, null);
            Assert.IsNull(this._propertyStorage.GetMultipleInteger64(PropertySetIdentifier.Mapi, 1));
        }

        [TestMethod]
        public void MultipleString()
        {
            var expected = new[] { "Test1", "Test2", "Test3", "Test4", "Test5" };

            Assert.IsNull(this._propertyStorage.GetMultipleString(1));
            Assert.IsNull(this._propertyStorage.GetMultipleString(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetMultipleString(1, expected);

            CollectionAssert.AreEqual(expected, this._propertyStorage.GetMultipleString(1));


            this._propertyStorage.SetMultipleString(1, null);
            Assert.IsNull(this._propertyStorage.GetMultipleString(1));

            this._propertyStorage.SetMultipleString(PropertySetIdentifier.Mapi, 1, expected);

            CollectionAssert.AreEqual(expected, this._propertyStorage.GetMultipleString(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetMultipleString(PropertySetIdentifier.Mapi, 1, null);
            Assert.IsNull(this._propertyStorage.GetMultipleString(PropertySetIdentifier.Mapi, 1));
        }

        [TestMethod]
        public void MultipleString_PropertyString()
        {
            var propertyName = "Name";
            var expected = new[] { "Test1", "Test2", "Test3", "Test4", "Test5" };

            Assert.IsNull(this._propertyStorage.GetMultipleString(propertyName));


            this._propertyStorage.SetMultipleString(propertyName, expected);

            CollectionAssert.AreEqual(expected, this._propertyStorage.GetMultipleString(propertyName));


            this._propertyStorage.SetMultipleString(propertyName, null);
            Assert.IsNull(this._propertyStorage.GetMultipleString(propertyName));
        }

        [TestMethod]
        public void MultipleString8()
        {
            var encoding = Encoding.ASCII;
            var expected = new[] { "Test1", "Test2", "Test3", "Test4", "Test5" };

            Assert.IsNull(this._propertyStorage.GetMultipleString8(1, encoding));
            Assert.IsNull(this._propertyStorage.GetMultipleString8(PropertySetIdentifier.Mapi, 1, encoding));

            this._propertyStorage.SetMultipleString8(1, expected, encoding);

            CollectionAssert.AreEqual(expected, this._propertyStorage.GetMultipleString8(1, encoding));


            this._propertyStorage.SetMultipleString8(1, null, encoding);
            Assert.IsNull(this._propertyStorage.GetMultipleString8(1, encoding));

            this._propertyStorage.SetMultipleString8(PropertySetIdentifier.Mapi, 1, expected, encoding);

            CollectionAssert.AreEqual(expected, this._propertyStorage.GetMultipleString8(PropertySetIdentifier.Mapi, 1, encoding));

            this._propertyStorage.SetMultipleString8(PropertySetIdentifier.Mapi, 1, null, encoding);
            Assert.IsNull(this._propertyStorage.GetMultipleString8(PropertySetIdentifier.Mapi, 1, encoding));
        }

        [TestMethod]
        public void MultipleTime()
        {
            var baseDate = new DateTime(2010, 3, 25);
            var expected = new[] { baseDate, baseDate.AddDays(1), baseDate.AddDays(2), baseDate.AddDays(3), baseDate.AddDays(4) };

            Assert.IsNull(this._propertyStorage.GetMultipleTime(1));
            Assert.IsNull(this._propertyStorage.GetMultipleTime(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetMultipleTime(1, expected);

            CollectionAssert.AreEqual(expected, this._propertyStorage.GetMultipleTime(1));


            this._propertyStorage.SetMultipleTime(1, null);
            Assert.IsNull(this._propertyStorage.GetMultipleTime(1));

            this._propertyStorage.SetMultipleTime(PropertySetIdentifier.Mapi, 1, expected);

            CollectionAssert.AreEqual(expected, this._propertyStorage.GetMultipleTime(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetMultipleTime(PropertySetIdentifier.Mapi, 1, null);
            Assert.IsNull(this._propertyStorage.GetMultipleTime(PropertySetIdentifier.Mapi, 1));
        }

        [TestMethod]
        public void MultipleGuid()
        {

            var expected = new[] { new Guid(), new Guid(), new Guid(), new Guid() };

            Assert.IsNull(this._propertyStorage.GetMultipleGuid(1));
            Assert.IsNull(this._propertyStorage.GetMultipleGuid(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetMultipleGuid(1, expected);

            CollectionAssert.AreEqual(expected, this._propertyStorage.GetMultipleGuid(1));


            this._propertyStorage.SetMultipleGuid(1, null);
            Assert.IsNull(this._propertyStorage.GetMultipleGuid(1));

            this._propertyStorage.SetMultipleGuid(PropertySetIdentifier.Mapi, 1, expected);

            CollectionAssert.AreEqual(expected, this._propertyStorage.GetMultipleGuid(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetMultipleGuid(PropertySetIdentifier.Mapi, 1, null);
            Assert.IsNull(this._propertyStorage.GetMultipleGuid(PropertySetIdentifier.Mapi, 1));
        }

        [TestMethod]
        public void MultipleBinary()
        {

            var expected = new[] { new byte[] { 1, 2 }, new byte[] { 3, 4 }, new byte[] { 5, 6 }, new byte[] { 7, 8 } };

            Assert.IsNull(this._propertyStorage.GetMultipleBinary(1));
            Assert.IsNull(this._propertyStorage.GetMultipleBinary(PropertySetIdentifier.Mapi, 1));

            this._propertyStorage.SetMultipleBinary(1, expected);

            var actual1 = this._propertyStorage.GetMultipleBinary(1);
            CollectionAssert.AreEqual(expected[0], actual1[0]);
            CollectionAssert.AreEqual(expected[1], actual1[1]);
            CollectionAssert.AreEqual(expected[2], actual1[2]);
            CollectionAssert.AreEqual(expected[3], actual1[3]);


            this._propertyStorage.SetMultipleBinary(1, null);
            Assert.IsNull(this._propertyStorage.GetMultipleBinary(1));

            this._propertyStorage.SetMultipleBinary(PropertySetIdentifier.Mapi, 1, expected);

            var actual2 = this._propertyStorage.GetMultipleBinary(PropertySetIdentifier.Mapi, 1);
           
            CollectionAssert.AreEqual(expected[0], actual2[0]);
            CollectionAssert.AreEqual(expected[1], actual2[1]);
            CollectionAssert.AreEqual(expected[2], actual2[2]);
            CollectionAssert.AreEqual(expected[3], actual2[3]);

            this._propertyStorage.SetMultipleBinary(PropertySetIdentifier.Mapi, 1, null);
            Assert.IsNull(this._propertyStorage.GetMultipleBinary(PropertySetIdentifier.Mapi, 1));
        }
    }
}
