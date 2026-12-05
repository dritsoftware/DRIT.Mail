namespace DRIT.Mail.Mapi
{
    using System.Linq;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;
    using DRIT.Mail.Mapi.NamePropertyLookup;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.Shared.Extensions;

    /// <summary>
    /// </summary>
    internal abstract class AbstractMapiPropertyReaderWriter : IMapiPropertyReader, IMapiPropertyWriter
    {
        private Encoding _defaultStringEncoding;

        /// <summary>
        /// Initializes a new instance of the <see cref="AbstractMapiPropertyReaderWriter"/> class.
        /// </summary>
        protected AbstractMapiPropertyReaderWriter()
        {
            this._defaultStringEncoding = Encoding.Unicode;
        }

        /// <summary>
        ///     Sets the values for all property ids in the specified property reader writer to the current one.
        /// </summary>
        /// <param name="propertyReader"></param>
        public virtual void From(IMapiPropertyReader propertyReader)
        {
            this.From(propertyReader,new uint[]{});
        }

        /// <summary>
        /// Copies property values from the specified source.
        /// </summary>
        /// <param name="propertyReader">The property reader used by the operation.</param>
        /// <param name="ignorePropertyIds">The ignore property ids used by the operation.</param>
        public void From(IMapiPropertyReader propertyReader, uint[] ignorePropertyIds)
        {
            // A source such as a table row has no named properties and therefore no name map.
            var sourceNamePropertyLookupMap = propertyReader.NamePropertyLookupMap;

            foreach (ushort propertyId in propertyReader.GetPropertyIds())
            {
                if (ignorePropertyIds.Contains(propertyId))
                {
                    continue;
                }

                // an object property (the embedded message of an attachment) is a storage, not a value: the owner of the
                // properties copies the object itself
                if (propertyReader.GetPropertyType(propertyId) == PropertyType.PtypObject)
                {
                    continue;
                }

                if (sourceNamePropertyLookupMap != null
                    && sourceNamePropertyLookupMap.PropertyLongIdToPropertyIdMap.Reverse.ContainsKey(propertyId))
                {
                    var otherPropertySetLongIdPair = sourceNamePropertyLookupMap.PropertyLongIdToPropertyIdMap.Reverse[propertyId];

                    var propertyIdentifier = this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(
                        (ushort)otherPropertySetLongIdPair.PropertyLongId,
                        otherPropertySetLongIdPair.PropertySetIdentifierGuid);
                    this.SetValue(propertyIdentifier, propertyReader.GetPropertyType(propertyId), propertyReader.GetValue(propertyId));
                }
                else if (sourceNamePropertyLookupMap != null
                    && sourceNamePropertyLookupMap.PropertyNameToPropertyIdMap.Reverse.ContainsKey(propertyId))
                {
                    // A property with a name (not a number) in the source: the identifier in the target is its own.
                    string propertyName = sourceNamePropertyLookupMap.PropertyNameToPropertyIdMap.Reverse[propertyId];
                    var propertyIdentifier = this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyName);
                    this.NamePropertyLookupMap.SetPropertyNameSet(propertyName, sourceNamePropertyLookupMap.GetPropertyNameSet(propertyName));
                    this.SetValue(propertyIdentifier, propertyReader.GetPropertyType(propertyId), propertyReader.GetValue(propertyId));
                }
                else
                {
                    this.SetValue(propertyId, propertyReader.GetPropertyType(propertyId), propertyReader.GetValue(propertyId));
                }
            }
        }


        /// <summary>
        /// Determines whether the specified property identifier is set.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public abstract bool IsPropertyIdSet(ushort propertyId);

        /// <summary>
        /// Gets the property ids.
        /// </summary>
        public abstract IEnumerable<ushort> GetPropertyIds();

        /// <summary>
        /// Gets the property type.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public abstract PropertyType GetPropertyType(ushort propertyId);

        /// <summary>
        /// Gets the property id type pairs.
        /// </summary>
        public abstract IEnumerable<PropertyIdTypePair> GetPropertyIdTypePairs(); 

        #region IMapiPropertyReader

        /// <summary>
        /// Gets the integer16.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public short GetInteger16(ushort propertyId)
        {
            byte[] value = this.GetValue(propertyId);
            if (value == null)
            {
                throw new ApplicationException(this.GetValueNotFoundForPropertyIdentifierExceptionMessage(propertyId));
            }
            return BitConverter.ToInt16(value, 0);
        }

        /// <summary>
        /// Gets the integer16.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public short GetInteger16(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                throw new ApplicationException(this.GetPropertyIdentifierNotFoundForPropertyLongIdExceptionMessage(propertyLongId));
            }

            return this.GetInteger16(propertyId.Value);
        }

        /// <summary>
        /// Gets the nullable integer16.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public short? GetNullableInteger16(ushort propertyId)
        {
            byte[] value = this.GetValue(propertyId);
            if (value == null)
            {
                return null;
            }
            return BitConverter.ToInt16(value, 0);
        }

        /// <summary>
        /// Gets the nullable integer16.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public short? GetNullableInteger16(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                return null;
            }

            return this.GetNullableInteger16(propertyId.Value);
        }

        /// <summary>
        /// Gets the nullable integer16.
        /// </summary>
        /// <param name="propertyName">The MAPI property name.</param>
        public short? GetNullableInteger16(string propertyName)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyName);

            if (!propertyId.HasValue)
            {
                return null;
            }

            return this.GetNullableInteger16(propertyId.Value);
        }
        /// <summary>
        /// Gets the integer32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public int GetInteger32(ushort propertyId)
        {
            byte[] value = this.GetValue(propertyId);
            if (value == null)
            {
                throw new ApplicationException(this.GetValueNotFoundForPropertyIdentifierExceptionMessage(propertyId));
            }
            return BitConverter.ToInt32(value, 0);
        }

        /// <summary>
        /// Gets the integer32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public int GetInteger32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                throw new ApplicationException(this.GetPropertyIdentifierNotFoundForPropertyLongIdExceptionMessage(propertyLongId));
            }

            return this.GetInteger32(propertyId.Value);
        }

        /// <summary>
        /// Gets the nullable integer32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public int? GetNullableInteger32(ushort propertyId)
        {
            byte[] value = this.GetValue(propertyId);
            if (value == null)
            {
                return null;
            }
            return BitConverter.ToInt32(value, 0);
        }

        /// <summary>
        /// Gets the nullable integer32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public int? GetNullableInteger32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                return null;
            }

            return this.GetNullableInteger32(propertyId.Value);
        }

        /// <summary>
        /// Gets the floating32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public float GetFloating32(ushort propertyId)
        {
            byte[] value = this.GetValue(propertyId);
            if (value == null)
            {
                throw new ApplicationException(this.GetValueNotFoundForPropertyIdentifierExceptionMessage(propertyId));
            }

            return BitConverter.ToSingle(value, 0);
        }

        /// <summary>
        /// Gets the floating32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public float GetFloating32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                throw new ApplicationException(this.GetPropertyIdentifierNotFoundForPropertyLongIdExceptionMessage(propertyLongId));
            }

            return this.GetFloating32(propertyId.Value);
        }

        /// <summary>
        /// Gets the nullable floating32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public float? GetNullableFloating32(ushort propertyId)
        {
            byte[] value = this.GetValue(propertyId);
            if (value == null)
            {
                return null;
            }

            return BitConverter.ToSingle(value, 0);
        }

        /// <summary>
        /// Gets the nullable floating32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public float? GetNullableFloating32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                return null;
            }

            return this.GetNullableFloating32(propertyId.Value);
        }

        /// <summary>
        /// Gets the floating64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public double GetFloating64(ushort propertyId)
        {
            byte[] value = this.GetValue(propertyId);
            if (value == null)
            {
                throw new ApplicationException(this.GetValueNotFoundForPropertyIdentifierExceptionMessage(propertyId));
            }

            return BitConverter.ToDouble(value, 0);
        }

        /// <summary>
        /// Gets the floating64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public double GetFloating64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                throw new ApplicationException(this.GetPropertyIdentifierNotFoundForPropertyLongIdExceptionMessage(propertyLongId));
            }

            return this.GetFloating64(propertyId.Value);
        }

        /// <summary>
        /// Gets the nullable floating64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public double? GetNullableFloating64(ushort propertyId)
        {
            byte[] value = this.GetValue(propertyId);
            if (value == null)
            {
                return null;
            }

            return BitConverter.ToDouble(value, 0);
        }

        /// <summary>
        /// Gets the nullable floating64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public double? GetNullableFloating64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                return null;
            }

            return this.GetNullableFloating64(propertyId.Value);
        }

        /// <summary>
        /// Gets the currency.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public decimal GetCurrency(ushort propertyId)
        {
            byte[] value = this.GetValue(propertyId);
            if (value == null)
            {
                throw new ApplicationException(this.GetValueNotFoundForPropertyIdentifierExceptionMessage(propertyId));
            }

            return Decimal.FromOACurrency(BitConverter.ToInt64(value, 0));
        }

        /// <summary>
        /// Gets the currency.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public decimal GetCurrency(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                throw new ApplicationException(this.GetPropertyIdentifierNotFoundForPropertyLongIdExceptionMessage(propertyLongId));
            }

            return  this.GetCurrency(propertyId.Value);
        }

        /// <summary>
        /// Gets the nullable currency.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public decimal? GetNullableCurrency(ushort propertyId)
        {
            byte[] value = this.GetValue(propertyId);
            if (value == null)
            {
                return null;
            }

            return Decimal.FromOACurrency(BitConverter.ToInt64(value, 0));
        }

        /// <summary>
        /// Gets the nullable currency.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public decimal? GetNullableCurrency(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                return null;
            }

            return this.GetNullableCurrency(propertyId.Value);
        }

        /// <summary>
        /// Gets the floating time.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public DateTime GetFloatingTime(ushort propertyId)
        {
            byte[] value = this.GetValue(propertyId);
            if (value == null)
            {
                throw new ApplicationException(this.GetValueNotFoundForPropertyIdentifierExceptionMessage(propertyId));
            }

            return DateTime.FromOADate(BitConverter.ToDouble(value, 0));
        }

        /// <summary>
        /// Gets the floating time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public DateTime GetFloatingTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                throw new ApplicationException(this.GetPropertyIdentifierNotFoundForPropertyLongIdExceptionMessage(propertyLongId));
            }

            return this.GetFloatingTime(propertyId.Value);
        }

        /// <summary>
        /// Gets the nullable floating time.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public DateTime? GetNullableFloatingTime(ushort propertyId)
        {
            byte[] value = this.GetValue(propertyId);
            if (value == null)
            {
                return null;
            }

            return DateTime.FromOADate(BitConverter.ToDouble(value, 0));
        }

        /// <summary>
        /// Gets the nullable floating time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public DateTime? GetNullableFloatingTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                return null;
            }

            return this.GetNullableFloatingTime(propertyId.Value);
        }

        /// <summary>
        ///     Gets the value of the given Property ID as boolean.
        /// </summary>
        /// <param name="propertyId">MAPI (Exchange) Property ID </param>
        /// <returns></returns>
        public bool GetBoolean(ushort propertyId)
        {
            byte[] value = this.GetValue(propertyId);
            if (value == null)
            {
                throw new ApplicationException(this.GetValueNotFoundForPropertyIdentifierExceptionMessage(propertyId));
            }
            return value[0] != 0;
        }

        /// <summary>
        /// Gets the boolean.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public bool GetBoolean(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                throw new ApplicationException(this.GetPropertyIdentifierNotFoundForPropertyLongIdExceptionMessage(propertyLongId));
            }

            return this.GetBoolean(propertyId.Value);
        }

        /// <summary>
        /// Gets the nullable boolean.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public bool? GetNullableBoolean(ushort propertyId)
        {
            byte[] value = this.GetValue(propertyId);
            if (value == null)
            {
                return null;
            }

            return BitConverter.ToBoolean(value, 0);
        }

        /// <summary>
        /// Gets the nullable boolean.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public bool? GetNullableBoolean(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                return null;
            }

            return this.GetNullableBoolean(propertyId.Value);
        }

        /// <summary>
        /// Gets the integer64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public long GetInteger64(ushort propertyId)
        {
            byte[] value = this.GetValue(propertyId);
            if (value == null)
            {
                throw new ApplicationException(this.GetValueNotFoundForPropertyIdentifierExceptionMessage(propertyId));
            }
            return BitConverter.ToInt64(value, 0);
        }

        /// <summary>
        /// Gets the integer64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public long GetInteger64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                throw new ApplicationException(this.GetPropertyIdentifierNotFoundForPropertyLongIdExceptionMessage(propertyLongId));
            }

            return this.GetInteger64(propertyId.Value);
        }

        /// <summary>
        /// Gets the nullable integer64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public long? GetNullableInteger64(ushort propertyId)
        {
            byte[] value = this.GetValue(propertyId);
            if (value == null)
            {
                return null;
            }
            return BitConverter.ToInt64(value, 0);
        }

        /// <summary>
        /// Gets the nullable integer64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public long? GetNullableInteger64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                return null;
            }

            return this.GetNullableInteger64(propertyId.Value);
        }

        /// <summary>
        /// Gets the string.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public string GetString(ushort propertyId)
        {
            if (!this.PropertyIdExists(propertyId))
            {
                return null;
            }

            PropertyType propertyType = this.GetPropertyType(propertyId);
            if (propertyType == PropertyType.PtypString)
            {
                return this.GetString8(propertyId, Encoding.Unicode);
            }

            return this.GetString8(propertyId, this._defaultStringEncoding);
        }

        /// <summary>
        ///     Gets a named string property specified by its property set and identifier.
        /// </summary>
        /// <param name="propertySetIdentifier"></param>
        /// <param name="propertyLongId"></param>
        /// <returns></returns>
        public string GetString(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                return null;
            }

            return this.GetString(propertyId.Value);
        }

        /// <summary>
        /// Gets the string.
        /// </summary>
        /// <param name="propertyName">The MAPI property name.</param>
        public string GetString(string propertyName)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyName);

            if (!propertyId.HasValue)
            {
                return null;
            }

            return this.GetString(propertyId.Value);
        }

        /// <summary>
        /// Gets the string8.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="encoding">The encoding to use.</param>
        public string GetString8(ushort propertyId, Encoding encoding)
        {
            if (!this.PropertyIdExists(propertyId))
            {
                return null;
            }

            byte[] value = this.GetValue(propertyId);

            if (value == null)
            {
                return null;
            }

            return encoding.GetString(value);
        }

        /// <summary>
        /// Gets the string8.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="encoding">The encoding to use.</param>
        public string GetString8(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, Encoding encoding)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                return null;
            }

            return this.GetString8(propertyId.Value, encoding);
        }

        /// <summary>
        ///     Gets the value of the given Property ID as boolean.
        /// </summary>
        /// <param name="propertyId"></param>
        /// <returns></returns>
        /// <remarks>
        ///     Used for PtypTime typed properties. Stored as a 64-bit integer representing
        ///     the number of 100-nanosecond intervals since January 1, 1601.
        /// </remarks>
        public DateTime GetTime(ushort propertyId)
        {
            byte[] value = this.GetValue(propertyId);
            if (value == null)
            {
                throw new ApplicationException(this.GetValueNotFoundForPropertyIdentifierExceptionMessage(propertyId));
            }

            return DateTime.FromFileTimeUtc(BitConverter.ToInt64(value, 0));
        }

        /// <summary>
        /// Gets the time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public DateTime GetTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                throw new ApplicationException(this.GetPropertyIdentifierNotFoundForPropertyLongIdExceptionMessage(propertyLongId));
            }

            return this.GetTime(propertyId.Value);
        }

        /// <summary>
        /// Gets the nullable time.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public DateTime? GetNullableTime(ushort propertyId)
        {
            byte[] value = this.GetValue(propertyId);
            if (value == null)
            {
                return null;
            }

            return DateTime.FromFileTimeUtc(BitConverter.ToInt64(value, 0));
        }

        /// <summary>
        /// Gets the nullable time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public DateTime? GetNullableTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                return null;
            }

            return this.GetNullableTime(propertyId.Value);
        }

        /// <summary>
        /// Gets the guid.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public Guid GetGuid(ushort propertyId)
        {
            byte[] value = this.GetValue(propertyId);

            if (value == null)
            {
                throw new ApplicationException(this.GetValueNotFoundForPropertyIdentifierExceptionMessage(propertyId));
            }

            return new Guid(value);
        }

        /// <summary>
        /// Gets the guid.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public Guid GetGuid(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                throw new ApplicationException(this.GetPropertyIdentifierNotFoundForPropertyLongIdExceptionMessage(propertyLongId));
            }

            return this.GetGuid(propertyId.Value);
        }

        /// <summary>
        /// Gets the nullable guid.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public Guid? GetNullableGuid(ushort propertyId)
        {
            byte[] value = this.GetValue(propertyId);
            if (value == null)
            {
                return null;
            }
            return new Guid(value);
        }

        /// <summary>
        /// Gets the nullable guid.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public Guid? GetNullableGuid(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                return null;
            }

            return this.GetNullableGuid(propertyId.Value);
        }

        /// <summary>
        /// Gets the binary.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public byte[] GetBinary(ushort propertyId)
        {
            return this.GetValue(propertyId);
        }

        /// <summary>
        /// Gets the binary.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public byte[] GetBinary(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                return null;
            }

            return this.GetBinary(propertyId.Value);
        }

        /// <summary>
        ///     Gets the value of the given Property ID as an array of Int16.
        /// </summary>
        /// <param name="propertyId"></param>
        /// <returns></returns>
        /// <remarks>
        ///     Used for PtypMultipleInteger16 typed properties.
        /// </remarks>
        public short[] GetMultipleInteger16(ushort propertyId)
        {
            if (!this.PropertyIdExists(propertyId))
            {
                return null;
            }

            byte[] value = this.GetValue(propertyId);

            return ReadFixedItems(value, 2, reader => reader.ReadInt16());
        }

        /// <summary>
        /// Gets the multiple integer16.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public short[] GetMultipleInteger16(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                return null;
            }

            return this.GetMultipleInteger16(propertyId.Value);
        }

        /// <summary>
        ///     Gets the value of the given Property ID as an array of Int32.
        /// </summary>
        /// <param name="propertyId"></param>
        /// <returns></returns>
        /// <remarks>
        ///     Used for PtypMultipleInteger32 typed properties.
        /// </remarks>
        public int[] GetMultipleInteger32(ushort propertyId)
        {
            if (!this.PropertyIdExists(propertyId))
            {
                return null;
            }

            byte[] value = this.GetValue(propertyId);
            return GetMultipleInteger32(value);
        }

        /// <summary>
        /// Gets the multiple integer32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public int[] GetMultipleInteger32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                return null;
            }

            return this.GetMultipleInteger32(propertyId.Value);
        }

        /// <summary>
        ///     Reads the items of a multi-valued property whose items have a fixed size (the value is the items one after
        ///     the other, without a count). An empty value has no items; a value that is not a whole number of items or
        ///     an item that cannot be a value of its type is <see cref="System.IO.InvalidDataException"/>.
        /// </summary>
        private static T[] ReadFixedItems<T>(byte[] value, int itemSize, Func<BinaryReader, T> readItem)
        {
            if (value.Length % itemSize != 0)
            {
                throw new System.IO.InvalidDataException(
                    "The value of a multi-valued property is not a whole number of items of " + itemSize + " bytes.");
            }

            var result = new T[value.Length / itemSize];
            using (var stream = new MemoryStream(value))
            {
                var reader = new BinaryReader(stream);
                try
                {
                    for (int i = 0; i < result.Length; i++)
                    {
                        result[i] = readItem(reader);
                    }
                }
                catch (Exception ex) when (ex is ArgumentException || ex is OverflowException)
                {
                    // For example a time that is not a date.
                    throw new System.IO.InvalidDataException("An item of a multi-valued property is not a value of its type.", ex);
                }
            }

            return result;
        }

        internal static int[] GetMultipleInteger32(byte[] value)
        {
            return ReadFixedItems(value, 4, reader => reader.ReadInt32());
        }

        /// <summary>
        ///     Gets the value of the given Property ID as an array of Single.
        /// </summary>
        /// <param name="propertyId"></param>
        /// <returns></returns>
        /// <remarks>
        ///     Used for PtypMultipleFloating32  typed properties.
        /// </remarks>
        public float[] GetMultipleFloating32(ushort propertyId)
        {
            if (!this.PropertyIdExists(propertyId))
            {
                return null;
            }

            byte[] value = this.GetValue(propertyId);

            return ReadFixedItems(value, 4, reader => reader.ReadSingle());
        }

        /// <summary>
        /// Gets the multiple floating32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public float[] GetMultipleFloating32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                return null;
            }

            return this.GetMultipleFloating32(propertyId.Value);
        }

        /// <summary>
        ///     Gets the value of the given Property ID as an array of Single.
        /// </summary>
        /// <param name="propertyId"></param>
        /// <returns></returns>
        /// <remarks>
        ///     Used for PtypMultipleFloating64 typed properties.
        /// </remarks>
        public Double[] GetMultipleFloating64(ushort propertyId)
        {
            if (!this.PropertyIdExists(propertyId))
            {
                return null;
            }

            byte[] value = this.GetValue(propertyId);
            return ReadFixedItems(value, 8, reader => reader.ReadDouble());
        }

        /// <summary>
        /// Gets the multiple floating64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public double[] GetMultipleFloating64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                return null;
            }

            return this.GetMultipleFloating64(propertyId.Value);
        }

        /// <summary>
        /// Gets the multiple currency.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public decimal[] GetMultipleCurrency(ushort propertyId)
        {
            if (!this.PropertyIdExists(propertyId))
            {
                return null;
            }

            byte[] value = this.GetValue(propertyId);

            return ReadFixedItems(value, 8, reader => Decimal.FromOACurrency(reader.ReadInt64()));
        }

        /// <summary>
        /// Gets the multiple currency.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public decimal[] GetMultipleCurrency(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                return null;
            }

            return this.GetMultipleCurrency(propertyId.Value);
        }

        /// <summary>
        /// Gets the multiple floating time.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public DateTime[] GetMultipleFloatingTime(ushort propertyId)
        {
            if (!this.PropertyIdExists(propertyId))
            {
                return null;
            }

            byte[] value = this.GetValue(propertyId);
            return ReadFixedItems(value, 8, reader => DateTime.FromOADate(reader.ReadDouble()));
        }

        /// <summary>
        /// Gets the multiple floating time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public DateTime[] GetMultipleFloatingTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                return null;
            }

            return this.GetMultipleFloatingTime(propertyId.Value);
        }

        /// <summary>
        /// Gets the multiple integer64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public long[] GetMultipleInteger64(ushort propertyId)
        {
            if (!this.PropertyIdExists(propertyId))
            {
                return null;
            }

            byte[] value = this.GetValue(propertyId);

            return ReadFixedItems(value, 8, reader => reader.ReadInt64());
        }

        /// <summary>
        /// Gets the multiple integer64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public long[] GetMultipleInteger64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                return null;
            }

            return this.GetMultipleInteger64(propertyId.Value);
        }

        /// <summary>
        ///     Gets the value of the given Property ID as an array of strings.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <returns>The decoded string values, or <see langword="null"/> when the property is not present.</returns>
        /// <remarks>
        ///     Storing variable length properties requires a mechanism for indicating the size of each item.
        ///     2.3.3.4.2 MV Properties with Variable-size Base Type
        /// </remarks>
        public virtual string[] GetMultipleString(ushort propertyId)
        {
            if (!this.PropertyIdExists(propertyId))
            {
                return null;
            }

            var value = this.GetValue(propertyId);

            string[] rgDataItems = GetMultiValuedVariableSizeBaseTypePropertiesItems(value).Select(x => x.ToStringAsUnicode()).ToArray();

            return rgDataItems;
        }

        /// <summary>
        /// Gets the multiple string.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public string[] GetMultipleString(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                return null;
            }

            return this.GetMultipleString(propertyId.Value);
        }

        /// <summary>
        /// Gets the multiple string.
        /// </summary>
        /// <param name="propertyName">The MAPI property name.</param>
        public string[] GetMultipleString(string propertyName)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyName);

            if (!propertyId.HasValue)
            {
                return null;
            }

            return this.GetMultipleString(propertyId.Value);
        }

        /// <summary>
        /// Gets the multiple string8.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="encoding">The encoding to use.</param>
        public virtual string[] GetMultipleString8(ushort propertyId, Encoding encoding)
        {
            if (!this.PropertyIdExists(propertyId))
            {
                return null;
            }

            var value = this.GetValue(propertyId);

            string[] rgDataItems = GetMultiValuedVariableSizeBaseTypePropertiesItems(value).Select(x => encoding.GetString(x)).ToArray();

            return rgDataItems;
        }

        /// <summary>
        /// Gets the multiple string8.
        /// </summary>
        public string[] GetMultipleString8(
            PropertySetIdentifier propertySetIdentifier,
            ushort propertyLongId,
            Encoding encoding)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                return null;
            }

            return this.GetMultipleString8(propertyId.Value, encoding);
        }

        /// <summary>
        /// Gets the multiple time.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public DateTime[] GetMultipleTime(ushort propertyId)
        {
            if (!this.PropertyIdExists(propertyId))
            {
                return null;
            }

            byte[] value = this.GetValue(propertyId);

            return ReadFixedItems(value, 8, reader => DateTime.FromFileTimeUtc(reader.ReadInt64()));
        }

        /// <summary>
        /// Gets the multiple time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public DateTime[] GetMultipleTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                return null;
            }

            return this.GetMultipleTime(propertyId.Value);
        }

        /// <summary>
        /// Gets the multiple guid.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public Guid[] GetMultipleGuid(ushort propertyId)
        {
            if (!this.PropertyIdExists(propertyId))
            {
                return null;
            }

            byte[] value = this.GetValue(propertyId);

            return ReadFixedItems(value, 16, reader => new Guid(reader.ReadBytes(16)));
        }

        /// <summary>
        /// Gets the multiple guid.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public Guid[] GetMultipleGuid(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                return null;
            }

            return this.GetMultipleGuid(propertyId.Value);
        }

        /// <summary>
        /// Gets the multiple binary.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public virtual byte[][] GetMultipleBinary(ushort propertyId)
        {
            if (!this.PropertyIdExists(propertyId))
            {
                return null;
            }
            return GetMultiValuedVariableSizeBaseTypePropertiesItems(this.GetValue(propertyId)).ToArray();
        }

        /// <summary>
        /// Gets the multiple binary.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public byte[][] GetMultipleBinary(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyLongId, propertySetIdentifier);

            if (!propertyId.HasValue)
            {
                return null;
            }

            return this.GetMultipleBinary(propertyId.Value);
        }

        /// <summary>
        /// Gets the multiple binary.
        /// </summary>
        /// <param name="propertyName">The MAPI property name.</param>
        public byte[][] GetMultipleBinary(string propertyName)
        {
            ushort? propertyId = this.NamePropertyLookupMap.GetPropertyIdentifier(propertyName);

            if (!propertyId.HasValue)
            {
                return null;
            }

            return this.GetMultipleBinary(propertyId.Value);
        }

        /// <summary>
        ///     
        /// </summary>
        /// <param name="value"></param>
        /// <returns>The sequence of values as byte array.</returns>
        /// <remarks>
        ///     When the MV property contains variable-size elements, such as PtypBinary, PtypString, or 
        ///     PtypString8), the data layout is more complex. The following is the data format of a multi-valued 
        ///     property with variable-size base type.
        /// 
        ///     Reference 2.3.3.4.2 MV Properties with Variable-size Base Type
        /// </remarks>
        internal static IEnumerable<byte[]> GetMultiValuedVariableSizeBaseTypePropertiesItems(byte[] value)
        {
            using (var stream = new MemoryStream(value))
            {

                return GetMultiValuedVariableSizeBaseTypePropertiesItems(new BinaryReader(stream));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        /// <returns></returns>
        internal static IEnumerable<byte[]> GetMultiValuedVariableSizeBaseTypePropertiesItems(BinaryReader reader)
        {
            uint ulCount = reader.ReadUInt32();

            // The offsets come from the data: there must be room for them, and each item must lie inside the value and
            // not before the item that precedes it.
            DRIT.Mail.Mapi.Structures.SafeRead.EnsureItems(reader, ulCount, 4);
            uint[] rgulDataOffset = new uint[ulCount];

            for (int i = 0; i < ulCount; i++)
            {
                rgulDataOffset[i] = reader.ReadUInt32();
            }

            long length = reader.BaseStream.Length;
            var result = new List<byte[]>();
            for (int i = 0; i < ulCount; i++)
            {
                long start = rgulDataOffset[i];
                long end = i + 1 < ulCount ? rgulDataOffset[i + 1] : length;

                if (start > length || end > length || end < start)
                {
                    throw new System.IO.InvalidDataException("The offsets of the items of a multi-valued property are not inside the value or not in order.");
                }

                reader.BaseStream.Position = start;
                result.Add(reader.ReadBytes((int)(end - start)));
            }

            return result;
        }

        internal static byte[] GetMultiValuedVariableSizeBaseTypePropertiesByteValue(List<byte[]> values)
        {
            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);
                SetMultiValuedVariableSizeBaseTypeProperties(values, writer);
                return stream.ToArray();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="values"></param>
        /// <param name="writer"></param>
        /// <remarks>
        /// </remarks>
        internal static void SetMultiValuedVariableSizeBaseTypeProperties(List<byte[]> values, BinaryWriter writer)
        {
            uint ulCount = Convert.ToUInt32(values.Count);

            writer.Write(ulCount);

            uint offset = Convert.ToUInt32(4 + (4 * values.Count));

            writer.Write(offset);

            for (int i = 0; i < values.Count - 1; i++)
            {
                offset = Convert.ToUInt32(offset + values[i].Length);
                writer.Write(offset);
            }

            foreach (var value in values)
            {
                writer.Write(value);
            }
        }

        /// <summary>
        /// Gets the value.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public abstract byte[] GetValue(ushort propertyId);

        /// <summary>
        /// Determines whether the specified property identifier exists.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        protected abstract bool PropertyIdExists(ushort propertyId);


        /// <summary>
        /// Gets or sets the name property lookup map value.
        /// </summary>
        public virtual AbstractNamePropertyLookupMap NamePropertyLookupMap { get; set; }

        internal Encoding DefaultStringEncoding
        {
            get { return _defaultStringEncoding; }
            set { _defaultStringEncoding = value; }
        }

        private string GetValueNotFoundForPropertyIdentifierExceptionMessage(ushort propertyId)
        {
            return String.Format("Value not found for Property ID:{0}", propertyId);
        }

        private string GetPropertyIdentifierNotFoundForPropertyLongIdExceptionMessage(ushort propertyLongId)
        {
            return String.Format("Property ID not found for Property Long ID:{0}", propertyLongId);
        }

        #endregion

        #region IMapiPropertyWriter

        /// <summary>
        /// Removes the specified property.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        public abstract void RemoveProperty(ushort propertyId);

        /// <summary>
        /// Sets the integer16.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetInteger16(ushort propertyId, short value)
        {
            this.SetValue(propertyId,PropertyType.PtypInteger16, BitConverter.GetBytes(value));
        }

        /// <summary>
        /// Sets the integer16.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetInteger16(ushort propertyId, short? value)
        {
            if (!value.HasValue)
            {
                this.RemoveProperty(propertyId);
            }
            else
            {
                this.SetInteger16(propertyId, value.Value);
            }
        }

        /// <summary>
        /// Sets the integer16.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetInteger16(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, short value)
        {
            this.SetInteger16(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the integer16.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetInteger16(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, short? value)
        {
            this.SetInteger16(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the integer16.
        /// </summary>
        /// <param name="propertyName">The MAPI property name.</param>
        /// <param name="value">The value to process.</param>
        public void SetInteger16(string propertyName, short value)
        {
            this.SetInteger16(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyName), value);
        }

        /// <summary>
        /// Sets the integer32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetInteger32(ushort propertyId, int value)
        {
            this.SetValue(propertyId,PropertyType.PtypInteger32, BitConverter.GetBytes(value));
        }

        /// <summary>
        /// Sets the integer32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetInteger32(ushort propertyId, int? value)
        {
            if (!value.HasValue)
            {
                this.RemoveProperty(propertyId);
            }
            else
            {
                this.SetInteger32(propertyId, value.Value);
            }
        }

        /// <summary>
        /// Sets the integer32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetInteger32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, int value)
        {
            this.SetInteger32(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the integer32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetInteger32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, int? value)
        {
            this.SetInteger32(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the floating32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetFloating32(ushort propertyId, float value)
        {
            this.SetValue(propertyId, PropertyType.PtypFloating32,BitConverter.GetBytes(value));
        }

        /// <summary>
        /// Sets the floating32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetFloating32(ushort propertyId, float? value)
        {
            if (!value.HasValue)
            {
                this.RemoveProperty(propertyId);
            }
            else
            {
                this.SetFloating32(propertyId, value.Value);
            }
        }

        /// <summary>
        /// Sets the floating32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetFloating32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, float value)
        {
            this.SetFloating32(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the floating32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetFloating32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, float? value)
        {
            this.SetFloating32(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the floating64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetFloating64(ushort propertyId, double value)
        {
            this.SetValue(propertyId, PropertyType.PtypFloating64, BitConverter.GetBytes(value));
        }

        /// <summary>
        /// Sets the floating64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetFloating64(ushort propertyId, double? value)
        {
            if (!value.HasValue)
            {
                this.RemoveProperty(propertyId);
            }
            else
            {
                this.SetFloating64(propertyId, value.Value);
            }
        }

        /// <summary>
        /// Sets the floating64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetFloating64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, double value)
        {
            this.SetFloating64(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the floating64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetFloating64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, double? value)
        {
            this.SetFloating64(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the currency.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetCurrency(ushort propertyId, decimal value)
        {
            this.SetValue(propertyId, PropertyType.PtypCurrency, BitConverter.GetBytes(Decimal.ToOACurrency(value)));
        }

        /// <summary>
        /// Sets the currency.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetCurrency(ushort propertyId, decimal? value)
        {
            if (!value.HasValue)
            {
                this.RemoveProperty(propertyId);
            }
            else
            {
                this.SetCurrency(propertyId, value.Value);
            }
        }

        /// <summary>
        /// Sets the currency.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetCurrency(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, decimal value)
        {
            this.SetCurrency(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the currency.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetCurrency(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, decimal? value)
        {
            this.SetCurrency(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the floating time.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetFloatingTime(ushort propertyId, DateTime value)
        {
            this.SetValue(propertyId, PropertyType.PtypFloatingTime, BitConverter.GetBytes(value.ToOADate()));
        }

        /// <summary>
        /// Sets the floating time.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetFloatingTime(ushort propertyId, DateTime? value)
        {
            if (!value.HasValue)
            {
                this.RemoveProperty(propertyId);
            }
            else
            {
                this.SetFloatingTime(propertyId, value.Value);
            }
        }

        /// <summary>
        /// Sets the floating time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetFloatingTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, DateTime value)
        {
            this.SetFloatingTime(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the floating time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetFloatingTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, DateTime? value)
        {
            this.SetFloatingTime(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the boolean.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public virtual void SetBoolean(ushort propertyId, bool value)
        {
            this.SetValue(propertyId, PropertyType.PtypBoolean, BitConverter.GetBytes(value));
        }

        /// <summary>
        /// Sets the boolean.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetBoolean(ushort propertyId, bool? value)
        {
            if (!value.HasValue)
            {
                this.RemoveProperty(propertyId);
            }
            else
            {
                this.SetBoolean(propertyId, value.Value);
            }
        }

        /// <summary>
        /// Sets the boolean.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetBoolean(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, bool value)
        {
            this.SetBoolean(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the boolean.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetBoolean(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, bool? value)
        {
            this.SetBoolean(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the integer64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetInteger64(ushort propertyId, long value)
        {
            this.SetValue(propertyId, PropertyType.PtypInteger64, BitConverter.GetBytes(value));
        }

        /// <summary>
        /// Sets the integer64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetInteger64(ushort propertyId, long? value)
        {
            if (!value.HasValue)
            {
                this.RemoveProperty(propertyId);
            }
            else
            {
                this.SetInteger64(propertyId, value.Value);
            }
        }

        /// <summary>
        /// Sets the integer64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetInteger64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, long value)
        {
            this.SetInteger64(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the integer64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetInteger64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, long? value)
        {
            this.SetInteger64(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the string.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetString(ushort propertyId, string value)
        {
            if (value == null)
            {
                this.RemoveProperty(propertyId);
            }
            else
            {
                this.SetValue(propertyId, PropertyType.PtypString, Encoding.Unicode.GetBytes(value));
            }
        }

        /// <summary>
        /// Sets the string.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetString(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, string value)
        {
            this.SetString(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the string.
        /// </summary>
        /// <param name="propertyName">The MAPI property name.</param>
        /// <param name="value">The value to process.</param>
        public void SetString(string propertyName, string value)
        {
            this.SetString(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyName), value);
        }

        /// <summary>
        /// Sets the string8.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        /// <param name="encoding">The encoding to use.</param>
        public void SetString8(ushort propertyId, string value, Encoding encoding)
        {
            if (value == null)
            {
                this.RemoveProperty(propertyId);
            }
            else
            {
                this.SetValue(propertyId,PropertyType.PtypString8, encoding.GetBytes(value));
            }
        }

        /// <summary>
        /// Sets the string8.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        /// <param name="encoding">The encoding to use.</param>
        public void SetString8(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, string value, Encoding encoding)
        {
            this.SetString8(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value, encoding);
        }

        /// <summary>
        /// Sets the time.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetTime(ushort propertyId, DateTime value)
        {
            this.SetValue(propertyId, PropertyType.PtypTime, BitConverter.GetBytes(value.ToFileTimeUtc()));
        }

        /// <summary>
        /// Sets the time.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetTime(ushort propertyId, DateTime? value)
        {
            if (!value.HasValue)
            {
                this.RemoveProperty(propertyId);
            }
            else
            {
                this.SetTime(propertyId, value.Value);
            }
        }

        /// <summary>
        /// Sets the time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, DateTime value)
        {
            this.SetTime(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, DateTime? value)
        {
            this.SetTime(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the guid.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetGuid(ushort propertyId, Guid value)
        {
            this.SetValue(propertyId, PropertyType.PtypGuid, value.ToByteArray());
        }

        /// <summary>
        /// Sets the guid.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetGuid(ushort propertyId, Guid? value)
        {
            if (!value.HasValue)
            {
                this.RemoveProperty(propertyId);
            }
            else
            {
                this.SetGuid(propertyId, value.Value);
            }
        }

        /// <summary>
        /// Sets the guid.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetGuid(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, Guid value)
        {
            this.SetGuid(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the guid.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetGuid(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, Guid? value)
        {
            this.SetGuid(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        ///     Sets the value of a property of the type object (a table or an embedded message that is kept apart from the
        ///     properties, as the recipients and the attachments of a message are). The value is the structure of that type
        ///     (in a PST file the node identifier and the size of the data), a null value removes the property.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetObject(ushort propertyId, byte[] value)
        {
            if (value == null)
            {
                this.RemoveProperty(propertyId);
                return;
            }

            this.SetValue(propertyId, PropertyType.PtypObject, value);
        }

        /// <summary>
        /// Sets the binary.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetBinary(ushort propertyId, byte[] value)
        {
            if (value == null)
            {
                this.RemoveProperty(propertyId);
                return;
            }

            this.SetValue(propertyId, PropertyType.PtypBinary,value);
        }

        /// <summary>
        /// Sets the binary.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetBinary(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, byte[] value)
        {
            this.SetBinary(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the multiple integer16.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetMultipleInteger16(ushort propertyId, short[] value)
        {
            if (value == null)
            {
                this.RemoveProperty(propertyId);
                return;
            }

            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);

                foreach (var item in value)
                {
                    writer.Write(item);
                }

                this.SetValue(propertyId, PropertyType.PtypMultipleInteger16, stream.ToArray());
            }
        }

        /// <summary>
        /// Sets the multiple integer16.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetMultipleInteger16(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, short[] value)
        {
            this.SetMultipleInteger16(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the multiple integer32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetMultipleInteger32(ushort propertyId, int[] value)
        {
            if (value == null)
            {
                this.RemoveProperty(propertyId);
                return;
            }

            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);

                foreach (var item in value)
                {
                    writer.Write(item);
                }

                this.SetValue(propertyId, PropertyType.PtypMultipleInteger32, stream.ToArray());
            }
        }

        /// <summary>
        /// Sets the multiple integer32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetMultipleInteger32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, int[] value)
        {
            this.SetMultipleInteger32(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the multiple floating32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetMultipleFloating32(ushort propertyId, float[] value)
        {
            if (value == null)
            {
                this.RemoveProperty(propertyId);
                return;
            }

            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);

                foreach (var item in value)
                {
                    writer.Write(item);
                }

                this.SetValue(propertyId, PropertyType.PtypMultipleFloating32,stream.ToArray());
            }
        }

        /// <summary>
        /// Sets the multiple floating32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetMultipleFloating32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, float[] value)
        {
            this.SetMultipleFloating32(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the multiple floating64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetMultipleFloating64(ushort propertyId, double[] value)
        {
            if (value == null)
            {
                this.RemoveProperty(propertyId);
                return;
            }

            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);

                foreach (var item in value)
                {
                    writer.Write(item);
                }

                this.SetValue(propertyId, PropertyType.PtypMultipleFloating64, stream.ToArray());
            }
        }

        /// <summary>
        /// Sets the multiple floating64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetMultipleFloating64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, double[] value)
        {
            this.SetMultipleFloating64(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the multiple currency.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetMultipleCurrency(ushort propertyId, decimal[] value)
        {
            if (value == null)
            {
                this.RemoveProperty(propertyId);
                return;
            }

            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);

                foreach (var item in value)
                {
                    writer.Write(Decimal.ToOACurrency(item));
                }

                this.SetValue(propertyId, PropertyType.PtypMultipleCurrency, stream.ToArray());
            }
        }

        /// <summary>
        /// Sets the multiple currency.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetMultipleCurrency(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, decimal[] value)
        {
            this.SetMultipleCurrency(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the multiple floating time.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetMultipleFloatingTime(ushort propertyId, DateTime[] value)
        {
            if (value == null)
            {
                this.RemoveProperty(propertyId);
                return;
            }

            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);

                foreach (var item in value)
                {
                    writer.Write(item.ToOADate());
                }

                this.SetValue(propertyId, PropertyType.PtypMultipleFloatingTime, stream.ToArray());
            }
        }

        /// <summary>
        /// Sets the multiple floating time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetMultipleFloatingTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, DateTime[] value)
        {
            this.SetMultipleFloatingTime(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the multiple integer64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetMultipleInteger64(ushort propertyId, long[] value)
        {
            if (value == null)
            {
                this.RemoveProperty(propertyId);
                return;
            }

            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);

                foreach (var item in value)
                {
                    writer.Write(item);
                }

                this.SetValue(propertyId, PropertyType.PtypMultipleInteger64, stream.ToArray());
            }
        }

        /// <summary>
        /// Sets the multiple integer64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetMultipleInteger64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, long[] value)
        {
            this.SetMultipleInteger64(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the multiple string.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public virtual void SetMultipleString(ushort propertyId, string[] value)
        {
            var byteValue = GetMultiValuedVariableSizeBaseTypePropertiesByteValue(value.Select(x => this._defaultStringEncoding.GetBytes(x)).ToList());

            this.SetValue(propertyId, PropertyType.PtypMultipleString, byteValue);
        }

        /// <summary>
        /// Sets the multiple string.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetMultipleString(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, string[] value)
        {
            this.SetMultipleString(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the multiple string.
        /// </summary>
        /// <param name="propertyName">The MAPI property name.</param>
        /// <param name="value">The value to process.</param>
        public void SetMultipleString(string propertyName, string[] value)
        {
            this.SetMultipleString(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyName), value);
        }

        /// <summary>
        /// Sets the multiple string8.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        /// <param name="encoding">The encoding to use.</param>
        public virtual void SetMultipleString8(ushort propertyId, string[] value, Encoding encoding)
        {
            var byteValue = GetMultiValuedVariableSizeBaseTypePropertiesByteValue(value.Select(x => encoding.GetBytes(x)).ToList());

            this.SetValue(propertyId, PropertyType.PtypMultipleString8, byteValue);
        }

        /// <summary>
        /// Sets the multiple string8.
        /// </summary>
        public void SetMultipleString8(
            PropertySetIdentifier propertySetIdentifier,
            ushort propertyLongId,
            string[] value,
            Encoding encoding)
        {
            this.SetMultipleString8(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value, encoding);
        }

        /// <summary>
        /// Sets the multiple time.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetMultipleTime(ushort propertyId, DateTime[] value)
        {
            if (value == null)
            {
                this.RemoveProperty(propertyId);
                return;
            }

            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);

                foreach (var item in value)
                {
                    writer.Write(item.ToFileTimeUtc());
                }

                this.SetValue(propertyId, PropertyType.PtypMultipleTime, stream.ToArray());
            }
        }

        /// <summary>
        /// Sets the multiple time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetMultipleTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, DateTime[] value)
        {
            this.SetMultipleTime(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the multiple guid.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetMultipleGuid(ushort propertyId, Guid[] value)
        {
            if (value == null)
            {
                this.RemoveProperty(propertyId);
                return;
            }

            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);

                foreach (var item in value)
                {
                    writer.Write(item.ToByteArray());
                }

                this.SetValue(propertyId, PropertyType.PtypMultipleGuid, stream.ToArray());
            }
        }

        /// <summary>
        /// Sets the multiple guid.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetMultipleGuid(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, Guid[] value)
        {
            this.SetMultipleGuid(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the multiple binary.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public virtual void SetMultipleBinary(ushort propertyId, byte[][] value)
        {
            var byteValue = GetMultiValuedVariableSizeBaseTypePropertiesByteValue(value.Select(x => x).ToList());

            this.SetValue(propertyId, PropertyType.PtypMultipleBinary, byteValue);
        }

        /// <summary>
        /// Sets the multiple binary.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        public void SetMultipleBinary(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, byte[][] value)
        {
            this.SetMultipleBinary(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), value);
        }

        /// <summary>
        /// Sets the multiple binary.
        /// </summary>
        /// <param name="propertyName">The MAPI property name.</param>
        /// <param name="value">The value to process.</param>
        public void SetMultipleBinary(string propertyName, byte[][] value)
        {
            this.SetMultipleBinary(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyName), value);
        }

        /// <summary>
        /// Sets the null.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="propertyType">The property type used by the operation.</param>
        public void SetNull(ushort propertyId, PropertyType propertyType)
        {
            this.SetValue(propertyId,propertyType,null);
        }

        /// <summary>
        /// Sets the null.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="propertyType">The property type used by the operation.</param>
        public void SetNull(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, PropertyType propertyType)
        {
            this.SetValue(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), propertyType, null);
        }

        void IMapiPropertyWriter.SetValue(ushort propertyId, PropertyType propertyType, byte[] value)
        {
            SetValue(propertyId, propertyType, value);
        }

        /// <summary>
        /// Sets the value.
        /// </summary>
        public void SetValue(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, PropertyType propertyType,
            byte[] value)
        {
            this.SetValue(this.NamePropertyLookupMap.CreateOrGetPropertyIdentifier(propertyLongId, propertySetIdentifier), propertyType, value);
        }

        internal abstract void SetValue(ushort propertyId,PropertyType propertyType, byte[] value);



        #endregion

        /// <summary>
        /// Gets the property value as string.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="propertyType">The property type used by the operation.</param>
        public string GetPropertyValueAsString(ushort propertyId, PropertyType propertyType)
        {
            if (propertyType == PropertyType.PtypInteger32)
            {
                var result = this.GetNullableInteger32(propertyId);
                if (!result.HasValue)
                {
                    return null;
                }
                return result.Value.ToString();
            }
            else if (propertyType == PropertyType.PtypString)
            {
                return this.GetString(propertyId);
            }

            return null;
        }
    }
}
