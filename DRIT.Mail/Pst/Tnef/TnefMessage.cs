namespace DRIT.Mail.Pst.Tnef
{
    using System;
    using System.Collections;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.API;
    using DRIT.Mail.Pst.MessagingLayer;

    /// <summary>
    ///     Decodes
    ///     <a href="http://msdn.microsoft.com/library/en-us/mapi/html/ca148ec3-8586-4c74-8ff8-cd542256e385.asp">ms-tnef</a>
    ///     streams (those winmail.dat attachments).
    /// </summary>
    /// <remarks>
    ///     Decodes TNEF attributes and encapsulated MAPI properties. While decoding, the checksum of each
    ///     attribute is verified to ensure the TNEF stream is not corrupt.
    /// </remarks>
    public class TnefMessage : IDisposable
    {
        private const int TnefSignature = 0x223e9f78;

        private const int AttributeHeaderSize = 9;
        private const int AttributeChecksumSize = 2;
        private const int MaxAttributeSize = 64 * 1024 * 1024;

        private BinaryReader _reader;
        private bool _disposed;

        /// <summary>
        ///     Initializes a new instance of the <see cref="TnefMessage" /> class based on the supplied
        ///     <see cref="System.IO.Stream" />.
        /// </summary>
        /// <param name="input"><see cref="System.IO.Stream" /> that contains the ms-tnef stream.</param>
        /// <remarks>
        ///     The tnef stream isn't automatically parsed, you must call <see cref="Parse()" />.
        /// </remarks>
        public TnefMessage(Stream input)
        {
            if (input != null && input.CanRead)
            {
                if (input is BufferedStream)
                {
                    this._reader = new BinaryReader(input);
                }
                else
                {
                    this._reader = new BinaryReader(new BufferedStream(input));
                }
            }
        }

        /// <summary>
        /// Gets or sets the tnef version value.
        /// </summary>
        public int TnefVersion { get; private set; }

        /// <summary>
        /// Gets or sets the mapi message value.
        /// </summary>
        public MapiMessage MapiMessage { get; private set; }

        /// <summary>
        /// Gets or sets the message value.
        /// </summary>
        public Message Message { get; private set; }

        /// <summary>
        ///     Closes and releases the reading resources associated with this instance.
        /// </summary>
        /// <remarks>Be careful before calling this method, as it also closes the underlying <see cref="System.IO.Stream" />.</remarks>
        public void Close()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        ///     Parses the ms-tnef stream from the provided <see cref="System.IO.Stream" />.
        /// </summary>
        /// <returns><b>true</b> if parsing is successful. <b>false</b> otherwise.</returns>
        public bool Parse()
        {
            if (this._reader == null || !this._reader.BaseStream.CanRead)
            {
                return false;
            }

            int sig = this._reader.ReadInt32();
            if (sig != TnefSignature)
            {
                return false;
            }

            bool error = false;

            ushort key = this._reader.ReadUInt16();
            Encoding encoding = Encoding.ASCII;
            MapiAttachment attachment = null;

            while (this._reader.BaseStream.Position < this._reader.BaseStream.Length)
            {
                long remaining = this._reader.BaseStream.Length - this._reader.BaseStream.Position;

                if (remaining < AttributeHeaderSize + AttributeChecksumSize)
                {
                    break;
                }

                var level = (TnefLevel)this._reader.ReadByte();

                int type = this._reader.ReadInt32();
                int size = this._reader.ReadInt32();

                ushort attributeTypePart = (ushort)((type << 16) >> 16);
                ushort dataTypePart = (ushort)(type >> 16);

                var attributeType = (TnefAttributeType)attributeTypePart;
                var dataType = (TnefDataType)dataTypePart;

                if (size < 0 || size > MaxAttributeSize)
                {
                    error = true;
                    break;
                }

                remaining = this._reader.BaseStream.Length - this._reader.BaseStream.Position;
                if (size > remaining - AttributeChecksumSize)
                {
                    error = true;
                    break;
                }

                byte[] buffer = this._reader.ReadBytes(size);

                if (buffer.Length != size)
                {
                    error = true;
                    break;
                }

                ushort checksum = this._reader.ReadUInt16();
                if (!this.VerifyChecksum(buffer, checksum))
                {
                    error = true;
                    break;
                }
                size = buffer.Length;

                if (level == TnefLevel.Message)
                {
                    if (this.MapiMessage == null)
                    {
                        this.MapiMessage = new MapiMessage(new StubMapiPropertyReaderWriter());
                        this.Message = new Message(this.MapiMessage);
                    }

                    if (attributeType == TnefAttributeType.TnefVersion)
                    {
                        var attribute = new TnefVersionAttribute(size, buffer);
                        this.TnefVersion = attribute.Value;
                    }
                    else if (attributeType == TnefAttributeType.OemCodepage)
                    {
                        var attribute = new OemCodepageAttribute(size, buffer);
                        if (attribute.CodePage > 0)
                        {
                            this.MapiMessage.InternetCodepage = attribute.CodePage;
                        }

                        if (attribute.Encoding != null)
                        {
                            encoding = attribute.Encoding;
                        }
                    }
                    else if (attributeType == TnefAttributeType.From)
                    {
                        var attribute = new FromAttribute(size, buffer, encoding);
                        this.MapiMessage.SenderName = attribute.SenderDisplayName;
                        this.MapiMessage.SenderEmailAddress = attribute.SenderEmail;
                    }
                    else if (attributeType == TnefAttributeType.DateSent)
                    {
                        var attribute = new DateSentAttribute(size, buffer);
                        this.MapiMessage.SetTime(Constants.PidTagClientSubmitTime, attribute.Value);
                    }
                    else if (attributeType == TnefAttributeType.DateRecd)
                    {
                        var attribute = new DateRecdAttribute(size, buffer);
                        this.MapiMessage.SetTime(Constants.PidTagMessageDeliveryTime, attribute.Value);
                    }
                    else if (attributeType == TnefAttributeType.DateModified)
                    {
                        var attribute = new DateModifiedAttribute(size, buffer);
                        this.MapiMessage.LastModificationTime = attribute.Value;
                    }
                    else if (attributeType == TnefAttributeType.DateStart)
                    {
                        var attribute = new DateStartAttribute(size, buffer);
                        this.MapiMessage.CommonStart = attribute.Value;
                    }
                    else if (attributeType == TnefAttributeType.DateEnd)
                    {
                        var attribute = new DateEndAttribute(size, buffer);
                        this.MapiMessage.CommonEnd = attribute.Value;
                    }
                    else if (attributeType == TnefAttributeType.MessageClass)
                    {
                        var attribute = new TextAttribute(size, buffer, encoding);
                        this.MapiMessage.MessageClass = attribute.Value;
                    }
                    else if (attributeType == TnefAttributeType.OriginalMessageClass)
                    {
                        var attribute = new TextAttribute(size, buffer, encoding);
                        this.MapiMessage.SetString(Constants.PidTagOriginalMessageClass, attribute.Value);
                    }
                    else if (attributeType == TnefAttributeType.MessageId)
                    {
                        var attribute = new TextAttribute(size, buffer, encoding);
                        this.MapiMessage.SetString(Constants.PidTagInternetMessageId, attribute.Value);
                    }
                    else if (attributeType == TnefAttributeType.Subject)
                    {
                        var attribute = new TextAttribute(size, buffer, encoding);
                        this.MapiMessage.Subject = attribute.Value;
                    }
                    else if (attributeType == TnefAttributeType.Body)
                    {
                        var attribute = new BodyAttribute(size, buffer, encoding);
                        this.MapiMessage.Body = attribute.Value;
                    }
                    else if (attributeType == TnefAttributeType.MessageStatus)
                    {
                        var attribute = new MessageStatusAttribute(size, buffer);
                        this.MapiMessage.MessageStatus = attribute.Value;
                    }
                    else if (attributeType == TnefAttributeType.Priority)
                    {
                        var attribute = new IntegerAttribute(size, buffer);
                        this.MapiMessage.SetInteger32(Constants.PidTagPriority, attribute.Value);
                    }
                    else if (attributeType == TnefAttributeType.MapiProps)
                    {
                        this.ReadMapi(this.MapiMessage, buffer, size, encoding);
                    }
                }
                else if (level == TnefLevel.Attachment)
                {
                    if (attributeType == TnefAttributeType.AttachRendData)
                    {
                        if (attachment != null)
                        {
                            this.MapiMessage.Attachments.Add(attachment);
                        }
                        attachment = new MapiAttachment(new StubMapiPropertyReaderWriter());
                        var attribute = new AttachRendDataAttribute(size, buffer);
                    }
                    else
                    {
                        if (attachment == null)
                        {
                            attachment = new MapiAttachment(new StubMapiPropertyReaderWriter());
                        }

                        if (attributeType == TnefAttributeType.AttachTitle)
                        {
                            var attribute = new AttachTitleAttribute(size, buffer, encoding);
                            attachment.AttachLongFilename = attribute.Value;
                        }
                        else if (attributeType == TnefAttributeType.AttachCreateDate)
                        {
                            var attribute = new AttachCreateDateAttribute(size, buffer);
                            attachment.CreationTime = attribute.Value;
                        }
                        else if (attributeType == TnefAttributeType.AttachModifyDate)
                        {
                            var attribute = new AttachModifyDateAttribute(size, buffer);
                            attachment.LastModificationTime = attribute.Value;
                        }
                        else if (attributeType == TnefAttributeType.AttachData)
                        {
                            var attribute = new AttachDataAttribute(size, buffer);
                            attachment.AttachDataBinary = attribute.Value;
                        }
                        else if (attributeType == TnefAttributeType.Attachment)
                        {
                            this.ReadMapi(attachment, buffer, size, encoding);
                        }
                    }
                }
            }

            if (attachment != null)
            {
                if (this.MapiMessage == null)
                {
                    this.MapiMessage = new MapiMessage(new StubMapiPropertyReaderWriter());
                    this.Message = new Message(this.MapiMessage);
                }
                this.MapiMessage.Attachments.Add(attachment);
                attachment = null;
            }

            return !error;
        }

        /// <summary>
        ///     Parses the encapsulated MAPI property stream (attMAPIProps / attAttachment) and sets each
        ///     property on the supplied <paramref name="target"/>.
        /// </summary>
        /// <param name="target">The MAPI item (message or attachment) to receive the parsed properties.</param>
        /// <param name="data">The raw attribute payload.</param>
        /// <param name="size">The number of valid bytes in <paramref name="data"/>.</param>
        /// <param name="encoding">The encoding to use for PtypString8 values.</param>
        /// <remarks>
        ///     Reference: [MS-OXTNEF] 2.1.3.11 attMAPIProps Attribute, 2.2.3 TNEFMAPIStream,
        ///     2.2.4 PropertyValue, 2.2.5 PropertyName.
        /// </remarks>
        private void ReadMapi(AbstractMapiItem target, byte[] data, int size, Encoding encoding)
        {
            if (target == null || data == null || size < 4)
            {
                return;
            }

            // The values of named properties that cannot be mapped (see ReadNamedPropertyDescriptor) go into this scratch item.
            AbstractMapiItem unmappedSink = null;

            using (var stream = new MemoryStream(data, 0, size))
            using (var reader = new BinaryReader(stream))
            {
                int count = reader.ReadInt32();

                for (int i = 0; i < count; i++)
                {
                    if (stream.Position + 4 > stream.Length)
                    {
                        break;
                    }

                    // A MAPI property tag is (property ID << 16) | property type.
                    int tag = reader.ReadInt32();
                    ushort propertyType = (ushort)(tag & 0xFFFF);
                    ushort propertyId = (ushort)((tag >> 16) & 0xFFFF);

                    // Property IDs from 0x8000 are named properties: a GUID and a number or a name follow the tag, and the
                    // ID itself is only a placeholder that is unique within this stream. The name is mapped onto an
                    // identifier of the target (its own name map assigns them), so the value is stored under that.
                    AbstractMapiItem valueTarget = target;
                    if (propertyId >= 0x8000)
                    {
                        ushort? targetPropertyId;
                        if (!this.ReadNamedPropertyDescriptor(reader, target, out targetPropertyId))
                        {
                            break;
                        }

                        if (targetPropertyId.HasValue)
                        {
                            propertyId = targetPropertyId.Value;
                        }
                        else
                        {
                            if (unmappedSink == null)
                            {
                                unmappedSink = new MapiAttachment(new StubMapiPropertyReaderWriter());
                            }

                            valueTarget = unmappedSink;
                        }
                    }

                    if (!this.ReadAndSetPropertyValue(reader, valueTarget, propertyId, propertyType, encoding))
                    {
                        break;
                    }
                }
            }
        }

        /// <summary>
        ///     Reads a named-property descriptor (GUID + kind + number or name) and returns the identifier that the target
        ///     gives the property.
        /// </summary>
        /// <param name="reader">Specifies the reader value.</param>
        /// <param name="target">The item that gets the property.</param>
        /// <param name="targetPropertyId">
        ///     The identifier of the property in the target, or <c>null</c> when the target cannot hold it (a number
        ///     that does not fit 16 bits, or a name that is empty).
        /// </param>
        /// <returns><c>true</c> if the descriptor was read successfully; <c>false</c> if the stream was exhausted.</returns>
        /// <remarks>
        ///     Reference: [MS-OXTNEF] 2.2.5 PropertyName. MNID_ID (0): a 4 byte number follows. MNID_STRING (1): the length
        ///     of a Unicode name (with its terminating zero) and the padded name follow. Names are kept without the
        ///     property set: the name map of the library identifies a name by its text only.
        /// </remarks>
        private bool ReadNamedPropertyDescriptor(BinaryReader reader, AbstractMapiItem target, out ushort? targetPropertyId)
        {
            targetPropertyId = null;
            if (reader.BaseStream.Position + 20 > reader.BaseStream.Length)
            {
                return false;
            }

            var propertySet = new Guid(reader.ReadBytes(16));

            // MNID_ID (0): a 4 byte number follows. MNID_STRING (1): the length of a Unicode name and the name follow.
            int kind = reader.ReadInt32();
            var nameMap = target.MapiPropertyReader.NamePropertyLookupMap;

            if (kind == 1)
            {
                if (reader.BaseStream.Position + 4 > reader.BaseStream.Length)
                {
                    return false;
                }

                int nameLength = reader.ReadInt32();
                if (nameLength < 0 || reader.BaseStream.Position + nameLength > reader.BaseStream.Length)
                {
                    return false;
                }

                byte[] nameBytes = reader.ReadBytes(nameLength);
                int padding = (4 - (nameLength % 4)) % 4;
                if (reader.BaseStream.Position + padding > reader.BaseStream.Length)
                {
                    return false;
                }

                reader.ReadBytes(padding);

                string name = Encoding.Unicode.GetString(nameBytes).TrimEnd('\0');
                if (name.Length > 0 && nameMap != null)
                {
                    targetPropertyId = nameMap.CreateOrGetPropertyIdentifier(name);
                }
            }
            else
            {
                if (reader.BaseStream.Position + 4 > reader.BaseStream.Length)
                {
                    return false;
                }

                uint number = reader.ReadUInt32();
                if (number <= ushort.MaxValue && nameMap != null)
                {
                    targetPropertyId = nameMap.CreateOrGetPropertyIdentifier((ushort)number, propertySet);
                }
            }

            return true;
        }

        /// <summary>
        ///     Reads a single property value from the TNEF MAPI stream and sets it on the target item.
        /// </summary>
        /// <returns><c>true</c> if the value was read successfully; <c>false</c> if the stream was exhausted.</returns>
        private bool ReadAndSetPropertyValue(BinaryReader reader, AbstractMapiItem target,
            ushort propertyId, ushort propertyTypeValue, Encoding encoding)
        {
            PropertyType propertyType = (PropertyType)propertyTypeValue;

            try
            {
                switch (propertyType)
                {
                    case PropertyType.PtypNull:
                        break;

                    case PropertyType.PtypInteger16:
                        // A 16 bit value occupies a 4 byte slot in the stream.
                        if (!this.HasBytes(reader, 4)) return false;
                        target.SetInteger16(propertyId, reader.ReadInt16());
                        reader.ReadInt16();
                        break;

                    case PropertyType.PtypInteger32:
                        if (!this.HasBytes(reader, 4)) return false;
                        target.SetInteger32(propertyId, reader.ReadInt32());
                        break;

                    case PropertyType.PtypFloating32:
                        if (!this.HasBytes(reader, 4)) return false;
                        target.SetFloating32(propertyId, reader.ReadSingle());
                        break;

                    case PropertyType.PtypFloating64:
                        if (!this.HasBytes(reader, 8)) return false;
                        target.SetFloating64(propertyId, reader.ReadDouble());
                        break;

                    case PropertyType.PtypCurrency:
                        if (!this.HasBytes(reader, 8)) return false;
                        target.SetCurrency(propertyId, decimal.FromOACurrency(reader.ReadInt64()));
                        break;

                    case PropertyType.PtypFloatingTime:
                        if (!this.HasBytes(reader, 8)) return false;
                        target.SetFloatingTime(propertyId, DateTime.FromOADate(reader.ReadDouble()));
                        break;

                    case PropertyType.PtypBoolean:
                        // Stored like a 16 bit value: 2 bytes in a 4 byte slot.
                        if (!this.HasBytes(reader, 4)) return false;
                        target.SetBoolean(propertyId, reader.ReadInt16() != 0);
                        reader.ReadInt16();
                        break;

                    case PropertyType.PtypInteger64:
                        if (!this.HasBytes(reader, 8)) return false;
                        target.SetInteger64(propertyId, reader.ReadInt64());
                        break;

                    case PropertyType.PtypTime:
                        if (!this.HasBytes(reader, 8)) return false;
                        target.SetTime(propertyId, DateTime.FromFileTimeUtc(reader.ReadInt64()));
                        break;

                    case PropertyType.PtypGuid:
                        if (!this.HasBytes(reader, 16)) return false;
                        target.SetGuid(propertyId, new Guid(reader.ReadBytes(16)));
                        break;

                    case PropertyType.PtypString:
                        {
                            byte[] bytes;
                            if (!this.TryReadSingleVariableValue(reader, false, out bytes)) return false;
                            string value = Encoding.Unicode.GetString(bytes).TrimEnd('\0');
                            target.SetString(propertyId, value);
                            break;
                        }

                    case PropertyType.PtypString8:
                        {
                            byte[] bytes;
                            if (!this.TryReadSingleVariableValue(reader, false, out bytes)) return false;
                            // The model reads text properties as Unicode (Subject, MessageClass, attachment names), so an
                            // 8 bit string is decoded with the stream's code page and stored as Unicode.
                            string value = encoding.GetString(bytes).TrimEnd('\0');
                            target.SetString(propertyId, value);
                            break;
                        }

                    case PropertyType.PtypBinary:
                        {
                            byte[] value;
                            if (!this.TryReadSingleVariableValue(reader, false, out value)) return false;
                            target.SetBinary(propertyId, value);
                            break;
                        }

                    case PropertyType.PtypObject:
                        {
                            byte[] value;
                            if (!this.TryReadSingleVariableValue(reader, true, out value)) return false;
                            target.SetValue(propertyId, propertyType, value);
                            break;
                        }

                    case PropertyType.PtypMultipleInteger16:
                        {
                            if (!this.HasBytes(reader, 4)) return false;
                            int mvCount = reader.ReadInt32();
                            if (mvCount < 0 || !this.HasBytes(reader, mvCount * 2)) return false;
                            var values = new short[mvCount];
                            for (int j = 0; j < mvCount; j++) values[j] = reader.ReadInt16();
                            target.SetMultipleInteger16(propertyId, values);
                            break;
                        }

                    case PropertyType.PtypMultipleInteger32:
                        {
                            if (!this.HasBytes(reader, 4)) return false;
                            int mvCount = reader.ReadInt32();
                            if (mvCount < 0 || !this.HasBytes(reader, mvCount * 4)) return false;
                            var values = new int[mvCount];
                            for (int j = 0; j < mvCount; j++) values[j] = reader.ReadInt32();
                            target.SetMultipleInteger32(propertyId, values);
                            break;
                        }

                    case PropertyType.PtypMultipleInteger64:
                        {
                            if (!this.HasBytes(reader, 4)) return false;
                            int mvCount = reader.ReadInt32();
                            if (mvCount < 0 || !this.HasBytes(reader, mvCount * 8)) return false;
                            var values = new long[mvCount];
                            for (int j = 0; j < mvCount; j++) values[j] = reader.ReadInt64();
                            target.SetMultipleInteger64(propertyId, values);
                            break;
                        }

                    case PropertyType.PtypMultipleTime:
                        {
                            if (!this.HasBytes(reader, 4)) return false;
                            int mvCount = reader.ReadInt32();
                            if (mvCount < 0 || !this.HasBytes(reader, mvCount * 8)) return false;
                            var values = new DateTime[mvCount];
                            for (int j = 0; j < mvCount; j++) values[j] = DateTime.FromFileTimeUtc(reader.ReadInt64());
                            target.SetMultipleTime(propertyId, values);
                            break;
                        }

                    case PropertyType.PtypMultipleString:
                        {
                            if (!this.HasBytes(reader, 4)) return false;
                            int mvCount = reader.ReadInt32();
                            if (mvCount < 0) return false;
                            var values = new string[mvCount];
                            for (int j = 0; j < mvCount; j++)
                            {
                                byte[] valueBytes;
                                if (!this.TryReadCountedValue(reader, false, out valueBytes)) return false;
                                values[j] = Encoding.Unicode.GetString(valueBytes).TrimEnd('\0');
                            }
                            target.SetMultipleString(propertyId, values);
                            break;
                        }

                    case PropertyType.PtypMultipleString8:
                        {
                            if (!this.HasBytes(reader, 4)) return false;
                            int mvCount = reader.ReadInt32();
                            if (mvCount < 0) return false;
                            var values = new string[mvCount];
                            for (int j = 0; j < mvCount; j++)
                            {
                                byte[] valueBytes;
                                if (!this.TryReadCountedValue(reader, false, out valueBytes)) return false;
                                values[j] = encoding.GetString(valueBytes).TrimEnd('\0');
                            }
                            target.SetMultipleString(propertyId, values);
                            break;
                        }

                    case PropertyType.PtypMultipleBinary:
                        {
                            if (!this.HasBytes(reader, 4)) return false;
                            int mvCount = reader.ReadInt32();
                            if (mvCount < 0) return false;
                            var values = new byte[mvCount][];
                            for (int j = 0; j < mvCount; j++)
                            {
                                byte[] valueBytes;
                                if (!this.TryReadCountedValue(reader, false, out valueBytes)) return false;
                                values[j] = valueBytes;
                            }
                            target.SetMultipleBinary(propertyId, values);
                            break;
                        }

                    case PropertyType.PtypMultipleFloating32:
                        {
                            if (!this.HasBytes(reader, 4)) return false;
                            int mvCount = reader.ReadInt32();
                            if (mvCount < 0 || !this.HasBytes(reader, mvCount * 4)) return false;
                            var values = new float[mvCount];
                            for (int j = 0; j < mvCount; j++) values[j] = reader.ReadSingle();
                            target.SetMultipleFloating32(propertyId, values);
                            break;
                        }

                    case PropertyType.PtypMultipleFloating64:
                        {
                            if (!this.HasBytes(reader, 4)) return false;
                            int mvCount = reader.ReadInt32();
                            if (mvCount < 0 || !this.HasBytes(reader, mvCount * 8)) return false;
                            var values = new double[mvCount];
                            for (int j = 0; j < mvCount; j++) values[j] = reader.ReadDouble();
                            target.SetMultipleFloating64(propertyId, values);
                            break;
                        }

                    case PropertyType.PtypMultipleGuid:
                        {
                            if (!this.HasBytes(reader, 4)) return false;
                            int mvCount = reader.ReadInt32();
                            if (mvCount < 0 || !this.HasBytes(reader, mvCount * 16)) return false;
                            var values = new Guid[mvCount];
                            for (int j = 0; j < mvCount; j++) values[j] = new Guid(reader.ReadBytes(16));
                            target.SetMultipleGuid(propertyId, values);
                            break;
                        }

                    case PropertyType.PtypMultipleCurrency:
                        {
                            if (!this.HasBytes(reader, 4)) return false;
                            int mvCount = reader.ReadInt32();
                            if (mvCount < 0 || !this.HasBytes(reader, mvCount * 8)) return false;
                            var values = new decimal[mvCount];
                            for (int j = 0; j < mvCount; j++) values[j] = decimal.FromOACurrency(reader.ReadInt64());
                            target.SetMultipleCurrency(propertyId, values);
                            break;
                        }

                    case PropertyType.PtypMultipleFloatingTime:
                        {
                            if (!this.HasBytes(reader, 4)) return false;
                            int mvCount = reader.ReadInt32();
                            if (mvCount < 0 || !this.HasBytes(reader, mvCount * 8)) return false;
                            var values = new DateTime[mvCount];
                            for (int j = 0; j < mvCount; j++) values[j] = DateTime.FromOADate(reader.ReadDouble());
                            target.SetMultipleFloatingTime(propertyId, values);
                            break;
                        }

                    default:
                        if (!this.SkipUnknownValue(reader, propertyType)) return false;
                        break;
                }
            }
            catch (Exception)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        ///     Skips an unknown or unsupported property value, advancing the reader past it.
        /// </summary>
        /// <param name="reader">Specifies the reader value.</param>
        /// <param name="propertyType">The property type used by the operation.</param>
        private bool SkipUnknownValue(BinaryReader reader, PropertyType propertyType)
        {
            ushort baseType = (ushort)((ushort)propertyType & 0x0FFF);
            bool isMultiValued = ((ushort)propertyType & 0x1000) != 0;

            if (isMultiValued)
            {
                if (!this.HasBytes(reader, 4)) return false;
                int mvCount = reader.ReadInt32();
                if (mvCount < 0) return false;

                for (int j = 0; j < mvCount; j++)
                {
                    bool variableLength = baseType == (ushort)PropertyType.PtypString
                                          || baseType == (ushort)PropertyType.PtypString8
                                          || baseType == (ushort)PropertyType.PtypBinary
                                          || baseType == (ushort)PropertyType.PtypObject;
                    if (variableLength)
                    {
                        byte[] skippedValue;
                        if (!this.TryReadCountedValue(reader, baseType == (ushort)PropertyType.PtypObject, out skippedValue)) return false;
                    }
                    else if (!this.SkipSingleValue(reader, (PropertyType)baseType))
                    {
                        return false;
                    }
                }
                return true;
            }

            return this.SkipSingleValue(reader, propertyType);
        }

        private bool SkipSingleValue(BinaryReader reader, PropertyType propertyType)
        {
            switch (propertyType)
            {
                case PropertyType.PtypNull:
                case PropertyType.PtypUnspecified:
                    return true;
                case PropertyType.PtypInteger16:
                case PropertyType.PtypBoolean:
                    // Occupies a 4 byte slot.
                    if (!this.HasBytes(reader, 4)) return false;
                    reader.ReadBytes(4);
                    return true;
                case PropertyType.PtypInteger32:
                case PropertyType.PtypErrorCode:
                case PropertyType.PtypFloating32:
                    if (!this.HasBytes(reader, 4)) return false;
                    reader.ReadBytes(4);
                    return true;
                case PropertyType.PtypFloating64:
                case PropertyType.PtypCurrency:
                case PropertyType.PtypFloatingTime:
                case PropertyType.PtypInteger64:
                case PropertyType.PtypTime:
                    if (!this.HasBytes(reader, 8)) return false;
                    reader.ReadBytes(8);
                    return true;
                case PropertyType.PtypGuid:
                    if (!this.HasBytes(reader, 16)) return false;
                    reader.ReadBytes(16);
                    return true;
                case PropertyType.PtypString:
                case PropertyType.PtypString8:
                case PropertyType.PtypBinary:
                case PropertyType.PtypObject:
                    byte[] skipped;
                    return this.TryReadSingleVariableValue(reader, propertyType == PropertyType.PtypObject, out skipped);
                default:
                    return false;
            }
        }

        /// <summary>
        ///     Reads a single-valued variable length property value: a count (always 1), then the value.
        /// </summary>
        /// <remarks>Reference: [MS-OXTNEF] 2.2.4 PropertyValue.</remarks>
        private bool TryReadSingleVariableValue(BinaryReader reader, bool hasInterfaceId, out byte[] value)
        {
            value = null;
            if (!this.HasBytes(reader, 4))
            {
                return false;
            }

            if (reader.ReadInt32() != 1)
            {
                return false;
            }

            return this.TryReadCountedValue(reader, hasInterfaceId, out value);
        }

        /// <summary>
        ///     Reads one variable length value: its length, for an object the 16 byte interface ID, the data, and the
        ///     padding that rounds the data up to a multiple of 4 bytes.
        /// </summary>
        private bool TryReadCountedValue(BinaryReader reader, bool hasInterfaceId, out byte[] value)
        {
            value = null;
            if (!this.HasBytes(reader, 4))
            {
                return false;
            }

            int length = reader.ReadInt32();
            if (length < 0)
            {
                return false;
            }

            if (hasInterfaceId)
            {
                if (!this.HasBytes(reader, 16))
                {
                    return false;
                }

                reader.ReadBytes(16);
            }

            if (!this.HasBytes(reader, length))
            {
                return false;
            }

            value = reader.ReadBytes(length);

            // The padding may be missing after the last value of the stream.
            int padding = (4 - (length % 4)) % 4;
            if (padding > 0)
            {
                long available = reader.BaseStream.Length - reader.BaseStream.Position;
                reader.ReadBytes((int)Math.Min(padding, available));
            }

            return true;
        }

        private bool HasBytes(BinaryReader reader, int count)
        {
            return reader.BaseStream.Position + count <= reader.BaseStream.Length;
        }

        private bool VerifyChecksum(byte[] data, ushort checksum)
        {
            if (data == null)
            {
                return false;
            }
            ushort checksum_calc = 0;
            for (int i = 0, count = data.Length; i < count; i++)
            {
                checksum_calc += data[i];
            }
            checksum_calc = (ushort)(checksum_calc % 65536);
            return (checksum_calc == checksum);
        }

        /// <summary>
        /// Processes the dispose data.
        /// </summary>
        /// <param name="disposing">Specifies the disposing value.</param>
        protected virtual void Dispose(bool disposing)
        {
            if (!this._disposed)
            {
                if (disposing)
                {
                    if (this._reader != null)
                    {
                        this._reader.Close();
                    }
                    this._reader = null;
                }
                this._disposed = true;
            }
        }

        /// <summary>
        /// Processes the dispose data.
        /// </summary>
        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
