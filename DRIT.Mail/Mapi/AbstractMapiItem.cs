// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AbstractMapiItem.cs" company="">
//   
// </copyright>
// <summary>
//   Defines the AbstractMapiItem type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace DRIT.Mail.Mapi
{
    using System;

    using DRIT.Mail.Mapi.Property;

    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractMapiItem : AbstractReadOnlyMapiItem
    {
        /// <summary>
        /// Stores the reader writer value used by this type.
        /// </summary>
        internal AbstractMapiPropertyReaderWriter _readerWriter;

        private IMapiPropertyWriter _mapiPropertyWriter;

        /// <summary>
        /// Initializes a new instance of the <see cref="AbstractMapiItem"/> class.
        /// </summary>
        /// <param name="readerWriter">The reader writer used by the operation.</param>
        internal AbstractMapiItem(AbstractMapiPropertyReaderWriter readerWriter)
            : this(readerWriter, readerWriter)
        {
            this._readerWriter = readerWriter;
        }

        /// <summary>
        ///     Initializes a new instance of the AbstractMapiItem class with the specified property reader and writer.
        /// </summary>
        /// <param name="mapiPropertyReader"></param>
        /// <param name="mapiPropertyWriter"></param>
        internal AbstractMapiItem(IMapiPropertyReader mapiPropertyReader, IMapiPropertyWriter mapiPropertyWriter):base(mapiPropertyReader)
        {
            this._mapiPropertyWriter = mapiPropertyWriter;
        }

        internal AbstractMapiPropertyReaderWriter MapiPropertyReaderWriter
        {
            get
            {
                return this._readerWriter;
            }
        }

        /// <summary>
        /// Copies property values from the specified source.
        /// </summary>
        /// <param name="propertyReader">The property reader used by the operation.</param>
        internal void From(IMapiPropertyReader propertyReader)
        {
            this.MapiPropertyWriter.From(propertyReader);
        }

        /// <summary>
        /// Copies property values from the specified source.
        /// </summary>
        /// <param name="item">The item to process.</param>
        internal void From(AbstractMapiItem item)
        {
            this.MapiPropertyWriter.From(item.MapiPropertyReader);
        }

        #region Common Object Properties
        /// <summary>
        ///     Gets or sets the operations available to the client for the object.
        /// </summary>
        /// <remarks>
        ///     The value is a bitwise OR of zero or more values from the following table.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Value</term>
        ///             <description>Meaning</description>
        ///         </listheader>
        ///         <item>
        ///             <term>0x00000001</term>
        ///             <description>Modify</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000002</term>
        ///             <description>Read</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000004</term>
        ///             <description>Delete</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000008</term>
        ///             <description>Create hierarchy table</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000010</term>
        ///             <description>Create contents table</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000020</term>
        ///             <description>Create associated contents table</description>
        ///         </item>
        ///     </list>    
        ///     This property is read-only for the client.
        ///     <para>
        ///         Reference: MS-OXCPRPT 2.2.1.1 PidTagAccess Property
        ///     </para>
        /// </remarks>
        internal int? Access
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagAccess);
            }

            set
            {
                this.SetInteger32(Constants.PidTagAccess, value);
            }
        }

        /// <summary>
        ///     Gets or sets the client's access level to the object. 
        /// </summary>
        /// <remarks>
        ///     This property does not apply to Folder objects and Logon objects. This value of this
        ///     property MUST be one of the values in the following table. 
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Value</term>
        ///             <description>Meaning</description>
        ///         </listheader>
        ///         <item>
        ///             <term>0x00000000</term>
        ///             <description>Modify</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000001</term>
        ///             <description>Read</description>
        ///         </item>
        ///     </list>    
        ///     This property is read-only for the client.
        ///     <para>
        ///         Reference: MS-OXCPRPT 2.2.1.2 PidTagAccessLevel Property
        ///     </para>
        /// </remarks>
        internal int? AccessLevel
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagAccessLevel);
            }

            set
            {
                this.SetInteger32(Constants.PidTagAccessLevel, value);
            }
        }

        /// <summary>
        ///     Gets or sets a global identifier indicating the last change to the object.
        /// </summary>
        /// <remarks>
        ///     This property is read-only for clients.
        ///     <para>
        ///         Reference: MS-OXCPRPT 2.2.1.3 PidTagChangeKey Property
        ///     </para>
        /// </remarks>
        internal byte[] ChangeKey
        {
            get
            {
                return this.GetBinary(Constants.PidTagChangeKey);
            }

            set
            {
                this.SetBinary(Constants.PidTagChangeKey, value);
            }
        }

        /// <summary>
        ///     Gets or sets the time that the object was created in Coordinated Universal Time (UTC). 
        /// </summary>
        /// <remarks>
        ///     This property is read-only for clients.
        ///     <para>
        ///         Reference: MS-OXCPRPT 2.2.1.4 PidTagCreationTime Property
        ///     </para>
        /// </remarks>
        internal DateTime? CreationTime
        {
            get
            {
                return this.MapiPropertyReader.GetNullableTime(Constants.PidTagCreationTime);
            }

            set
            {
                this.MapiPropertyWriter.SetTime(Constants.PidTagCreationTime, value);
            }
        }

        /// <summary>
        ///     Gets or sets the the name of the last mail user to modify the object.
        /// </summary>
        /// <remarks>
        ///     This property is read-only for clients.
        ///     <para>
        ///         Reference: MS-OXCPRPT 2.2.1.5 PidTagLastModifierName Property
        ///     </para>
        /// </remarks>
        internal string LastModifierName
        {
            get
            {
                return this.MapiPropertyReader.GetString(Constants.PidTagLastModifierName);
            }

            set
            {
                this.MapiPropertyWriter.SetString(Constants.PidTagLastModifierName, value);
            }
        }

        /// <summary>
        ///     Gets or sets the time of the last modification to the object in UTC.
        /// </summary>
        /// <remarks>
        ///     This property is read-only for clients.
        ///     <para>
        ///         Reference: MS-OXCPRPT 2.2.1.6 PidTagLastModificationTime Property
        ///     </para>
        /// </remarks>
        internal DateTime? LastModificationTime
        {
            get
            {
                return this.MapiPropertyReader.GetNullableTime(Constants.PidTagLastModificationTime);
            }
            set
            {
                this.MapiPropertyWriter.SetTime(Constants.PidTagLastModificationTime, value);
            }
        }

        /// <summary>
        ///     Gets or sets the the type of Server object.
        /// </summary>
        /// <remarks>
        ///     This property does not apply to Folder objects and Logon objects. The value of this property
        ///     MUST be one of the values in the following table. This property is read-only for the client.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Value</term>
        ///             <description>Meaning</description>
        ///         </listheader>
        ///         <item>
        ///             <term>0x00000001</term>
        ///             <description>Store object</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000002</term>
        ///             <description>Address Book object</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000004</term>
        ///             <description>address book container</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000005</term>
        ///             <description>Message object</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000006</term>
        ///             <description>mail user</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000007</term>
        ///             <description>Attachment object</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000008</term>
        ///             <description>distribution list</description>
        ///         </item>
        ///     </list>    
        ///     This property is read-only for the client.
        ///     <para>
        ///         Reference: MS-OXCPRPT 2.2.1.7 PidTagObjectType Property
        ///     </para>
        /// </remarks>
        public virtual int? ObjectType
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagObjectType);
            }

            set
            {
                this.SetInteger32(Constants.PidTagObjectType, value);
            }
        }

        /// <summary>
        ///     Gets or sets a a unique binary-comparable identifier for a specific object.
        /// </summary>
        /// <remarks>
        ///     Whenever a copy of an object is created, the server generates a new identifier for the copied object. 
        ///     This property does not apply to Folder objects and Logon objects. This property is read-only for the client.
        ///     <para>
        ///         Reference: MS-OXCPRPT 2.2.1.8 PidTagRecordKey Property
        ///     </para>
        /// </remarks>
        public virtual byte[] RecordKey
        {
            get
            {
                return this.GetBinary(Constants.PidTagRecordKey);
            }

            set
            {
                this.SetBinary(Constants.PidTagRecordKey, value);
            }
        }

        /// <summary>
        ///     Gets or sets a unique binary-comparable key that identifies an object for a search.
        /// </summary>
        /// <remarks>
        ///     Whenever a copy of an object is created, the key is also copied from the original object.
        ///     This property does not apply to Folder objects and Logon objects.
        ///     This property is read-only for clients.
        ///     <para>
        ///         Reference: MS-OXCPRPT 2.2.1.9 PidTagSearchKey Property
        ///     </para>
        /// </remarks>
        public virtual byte[] SearchKey
        {
            get
            {
                return this.GetBinary(Constants.PidTagSearchKey);
            }

            set
            {
                this.SetBinary(Constants.PidTagSearchKey, value);
            }
        }

        #endregion

        /// <summary>
        ///     Gets or sets the display name value.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXPROPS 2.667 PidTagDisplayName
        /// </remarks>
        public virtual string DisplayName
        {
            get
            {
                return this.GetString(Constants.PidTagDisplayName);
            }

            set
            {
                this.SetString(Constants.PidTagDisplayName, value);
            }
        }

        #region Informational Flagging Protocol

        /// <summary>
        ///     Gets or sets the the flag state of the Message object.
        /// </summary>
        /// <remarks>
        ///     This property is present on the Message object only if the object has been flagged
        ///     and is not present otherwise. It must not exist on a meeting-related object, and it should
        ///     not exist on a Task object. When acting on other Message objects, this property is set to one
        ///     of the following values. 
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Numeric value</term>
        ///             <term>Name</term>
        ///             <term>Meaning</term>
        ///         </listheader>
        ///         <item>
        ///             <term>0x00000001</term>
        ///             <term>followupComplete</term>
        ///             <term>The object is flagged as complete. This value is valid only for a complete flag.</term>
        ///         </item>
        ///         <item>
        ///             <term>0x00000002</term>
        ///             <term>followupFlagged</term>
        ///             <term>The object is flagged for follow-up. This value is valid for a basic flag, a color flag, a time flag, and a recipient flag.</term>
        ///         </item>
        ///     </list>    
        ///     <para>
        ///         Reference: MS-OXOFLAG 2.2.1.1 PidTagFlagStatus Property
        ///     </para>
        /// </remarks>
        internal int? FlagStatus
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagFlagStatus);
            }

            set
            {
                this.SetInteger32(Constants.PidTagFlagStatus, value);
            }
        }

        /// <summary>
        ///     Gets or sets the the color of the flag that is set on the Message object.
        /// </summary>
        /// <remarks>
        ///     This property does not apply to Folder objects and Logon objects. This value of this
        ///     property MUST be one of the values in the following table. 
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Numeric value</term>
        ///             <description>Meaning</description>
        ///         </listheader>
        ///         <item>
        ///             <term>0x00000001</term>
        ///             <description>Purple flag</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000002</term>
        ///             <description>Orange flag</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000003</term>
        ///             <description>Green flag</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000004</term>
        ///             <description>Yellow flag</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000005</term>
        ///             <description>Blue flag</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000006</term>
        ///             <description>Red flag</description>
        ///         </item>
        ///     </list>    
        ///     This property is read-only for the client.
        ///     <para>
        ///         Reference: MS-OXOFLAG 2.2.1.2 PidTagFollowupIcon Property
        ///     </para>
        /// </remarks>
        internal int? FollowupIcon
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagFollowupIcon);
            }

            set
            {
                this.SetInteger32(Constants.PidTagFollowupIcon, value);
            }
        }

        /// <summary>
        ///     Gets or sets the the date and time, in Coordinated Universal Time (UTC), that the Message object was flagged as completed. 
        /// </summary>
        /// <remarks>
        ///     The time's smallest resolution MUST be minutes.
        ///     This property is present on the Message object only if the object's FlagStatus property
        ///     is set to 0x00000001. This property MUST NOT exist on a meeting-related object;
        ///     it SHOULD NOT exist on a Task object.
        ///     <para>
        ///         Reference: MS-OXOFLAG 2.2.1.3 PidTagFlagCompleteTime Property
        ///     </para>
        /// </remarks>
        internal DateTime? FlagCompleteTime
        {
            get
            {
                return this.MapiPropertyReader.GetNullableTime(Constants.PidTagFlagCompleteTime);
            }

            set
            {
                this.MapiPropertyWriter.SetTime(Constants.PidTagFlagCompleteTime, value);
            }
        }

        /// <summary>
        ///     Gets or sets the  user-supplied text to be associated with the flag that is set on the Message object.
        /// </summary>
        /// <remarks>
        ///     If the user does not supply a value, this property is set to "Follow up".
        ///     This property SHOULD NOT exist on a meeting-related object.
        ///     <para>
        ///         Reference: MS-OXOFLAG 2.2.1.9 PidLidFlagRequest Property
        ///     </para>
        /// </remarks>
        internal virtual string FlagRequest
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Common, Constants.PidLidFlagRequest);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Common, Constants.PidLidFlagRequest, value);
            }
        }

        /// <summary>
        ///     Gets or sets an integer that identifies a predefined text string to be associated with the flag. 
        /// </summary>
        /// <remarks>
        ///     This property MUST NOT exist on meeting related objects and is optional on other Message objects. Setting this property is optional for the
        ///     client. The server does not read or set this property. If this property is either not present on the
        ///     object or set to 0x00000000, the client associates the value of the FlagRequest property
        ///     with the flag; otherwise, the client uses the text identified by this property.     
        ///     <para>
        ///         The predefined text strings for Contact objects are as follows.
        ///         <list type="table">
        ///         <listheader>
        ///             <term>Value</term>
        ///             <description>English string</description>
        ///         </listheader>
        ///         <item>
        ///             <term>0x0000006E</term>
        ///             <description>"Follow up"</description>
        ///         </item>
        ///         <item>
        ///             <term>0x0000006F</term>
        ///             <description>"Call"</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000070</term>
        ///             <description>"Arrange Meeting"</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000071</term>
        ///             <description>"Send E-mail"</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000072</term>
        ///             <description>"Send Letter"</description>
        ///         </item>
        ///         </list>   
        ///     </para>
        ///     <para>
        ///         The predefined text strings for all other Message objects are as follows.
        ///         <list type="table">
        ///         <listheader>
        ///             <term>Value</term>
        ///             <description>English string</description>
        ///         </listheader>
        ///         <item>
        ///             <term>0x00000001</term>
        ///             <description>"Call"</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000002</term>
        ///             <description>"Do not Forward"</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000003</term>
        ///             <description>"Follow up"</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000004</term>
        ///             <description>"For Your Information"</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000005</term>
        ///             <description>"Forward"</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000006</term>
        ///             <description>"No Response Necessary"</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000007</term>
        ///             <description>"Read"</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000008</term>
        ///             <description>"Reply"</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000009</term>
        ///             <description>"Reply to All"</description>
        ///         </item>
        ///         <item>
        ///             <term>0x0000000A</term>
        ///             <description>"Review"</description>
        ///         </item>
        ///         </list>   
        ///     </para>
        ///     Reference: MS-OXOFLAG 2.2.1.10 PidLidFlagString Property
        /// </remarks>
        internal int? FlagString
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Common, Constants.PidLidFlagString);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Common, Constants.PidLidFlagString, value);
            }
        }

        //public AbstractMapiPropertyReaderWriter ReaderWriter
        //{
        //    get
        //    {
        //        return this._readerWriter;
        //    }
        //}

        /// <summary>
        /// Gets or sets the mapi property writer value.
        /// </summary>
        internal IMapiPropertyWriter MapiPropertyWriter
        {
            get
            {
                return this._mapiPropertyWriter;
            }
        }

        #endregion

        /// <summary>
        /// Sets the integer16.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetInteger16(ushort propertyId, short value)
        {
            this.MapiPropertyWriter.SetInteger16(propertyId, value);
        }

        /// <summary>
        /// Sets the integer16.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetInteger16(ushort propertyId, short? value)
        {
            this.MapiPropertyWriter.SetInteger16(propertyId, value);
        }

        /// <summary>
        /// Sets the integer16.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetInteger16(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, short value)
        {
            this.MapiPropertyWriter.SetInteger16(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the integer16.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetInteger16(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, short? value)
        {
            this.MapiPropertyWriter.SetInteger16(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the integer16.
        /// </summary>
        /// <param name="propertyName">The MAPI property name.</param>
        /// <param name="value">The value to process.</param>
        internal void SetInteger16(string propertyName, short value)
        {
            this.MapiPropertyWriter.SetInteger16(propertyName, value);
        }

        /// <summary>
        /// Sets the integer32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetInteger32(ushort propertyId, int value)
        {
            this.MapiPropertyWriter.SetInteger32(propertyId, value);
        }

        /// <summary>
        /// Sets the integer32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetInteger32(ushort propertyId, int? value)
        {
            this.MapiPropertyWriter.SetInteger32(propertyId, value);
        }

        /// <summary>
        /// Sets the integer32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetInteger32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, int value)
        {
            this.MapiPropertyWriter.SetInteger32(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the integer32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetInteger32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, int? value)
        {
            this.MapiPropertyWriter.SetInteger32(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the floating32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetFloating32(ushort propertyId, float value)
        {
            this.MapiPropertyWriter.SetFloating32(propertyId, value);
        }

        /// <summary>
        /// Sets the floating32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetFloating32(ushort propertyId, float? value)
        {
            this.MapiPropertyWriter.SetFloating32(propertyId, value);
        }

        /// <summary>
        /// Sets the floating32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetFloating32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, float value)
        {
            this.MapiPropertyWriter.SetFloating32(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the floating32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetFloating32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, float? value)
        {
            this.MapiPropertyWriter.SetFloating32(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the floating64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetFloating64(ushort propertyId, double value)
        {
            this.MapiPropertyWriter.SetFloating64(propertyId, value);
        }

        /// <summary>
        /// Sets the floating64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetFloating64(ushort propertyId, double? value)
        {
            this.MapiPropertyWriter.SetFloating64(propertyId, value);
        }

        /// <summary>
        /// Sets the floating64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetFloating64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, double value)
        {
            this.MapiPropertyWriter.SetFloating64(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the floating64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetFloating64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, double? value)
        {
            this.MapiPropertyWriter.SetFloating64(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the currency.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetCurrency(ushort propertyId, decimal value)
        {
            this.MapiPropertyWriter.SetCurrency(propertyId, value);
        }

        /// <summary>
        /// Sets the currency.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetCurrency(ushort propertyId, decimal? value)
        {
            this.MapiPropertyWriter.SetCurrency(propertyId, value);
        }

        /// <summary>
        /// Sets the currency.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetCurrency(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, decimal value)
        {
            this.MapiPropertyWriter.SetCurrency(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the currency.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetCurrency(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, decimal? value)
        {
            this.MapiPropertyWriter.SetCurrency(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the floating time.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetFloatingTime(ushort propertyId, DateTime value)
        {
            this.MapiPropertyWriter.SetFloatingTime(propertyId, value);
        }

        /// <summary>
        /// Sets the floating time.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetFloatingTime(ushort propertyId, DateTime? value)
        {
            this.MapiPropertyWriter.SetFloatingTime(propertyId, value);
        }

        /// <summary>
        /// Sets the floating time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetFloatingTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, DateTime value)
        {
            this.MapiPropertyWriter.SetFloatingTime(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the floating time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetFloatingTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, DateTime? value)
        {
            this.MapiPropertyWriter.SetFloatingTime(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        ///     Sets a Boolean value specified by the property identifier to the storage.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="value">The Boolean value to set.</param>
        internal void SetBoolean(ushort propertyId, bool value)
        {
            this.MapiPropertyWriter.SetBoolean(propertyId, value);
        }

        /// <summary>
        /// Sets the boolean.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetBoolean(ushort propertyId, bool? value)
        {
            this.MapiPropertyWriter.SetBoolean(propertyId, value);
        }

        /// <summary>
        /// Sets the boolean.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetBoolean(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, bool value)
        {
            this.MapiPropertyWriter.SetBoolean(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the boolean.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetBoolean(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, bool? value)
        {
            this.MapiPropertyWriter.SetBoolean(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the integer64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetInteger64(ushort propertyId, long value)
        {
            this.MapiPropertyWriter.SetInteger64(propertyId, value);
        }

        /// <summary>
        /// Sets the integer64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetInteger64(ushort propertyId, long? value)
        {
            this.MapiPropertyWriter.SetInteger64(propertyId, value);
        }

        /// <summary>
        /// Sets the integer64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetInteger64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, long value)
        {
            this.MapiPropertyWriter.SetInteger64(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the integer64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetInteger64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, long? value)
        {
            this.MapiPropertyWriter.SetInteger64(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the string.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetString(ushort propertyId, string value)
        {
            this.MapiPropertyWriter.SetString(propertyId, value);
        }

        /// <summary>
        /// Sets the string.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetString(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, string value)
        {
            this.MapiPropertyWriter.SetString(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the string.
        /// </summary>
        /// <param name="propertyName">The MAPI property name.</param>
        /// <param name="value">The value to process.</param>
        internal void SetString(string propertyName, string value)
        {
            this.MapiPropertyWriter.SetString(propertyName, value);
        }

        /// <summary>
        /// Sets the string8.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        /// <param name="encoding">The encoding to use.</param>
        internal void SetString8(ushort propertyId, string value, System.Text.Encoding encoding)
        {
            this.MapiPropertyWriter.SetString8(propertyId, value, encoding);
        }

        /// <summary>
        /// Sets the string8.
        /// </summary>
        internal void SetString8(
            PropertySetIdentifier propertySetIdentifier,
            ushort propertyLongId,
            string value,
            System.Text.Encoding encoding)
        {
            this.MapiPropertyWriter.SetString8(propertySetIdentifier, propertyLongId, value, encoding);
        }

        /// <summary>
        ///     Sets a DateTime value specified by the property identifier to the storage.
        ///     Used with PtypTime property types.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="value">The DateTime value to set.</param>
        internal void SetTime(ushort propertyId, DateTime value)
        {
            this.MapiPropertyWriter.SetTime(propertyId, value);
        }

        /// <summary>
        ///     Sets a DateTime value specified by the property identifier to the storage.
        ///     Used with PtypTime property types.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="value">The DateTime value to set.</param>
        internal void SetTime(ushort propertyId, DateTime? value)
        {
            this.MapiPropertyWriter.SetTime(propertyId, value);
        }

        /// <summary>
        /// Sets the time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, DateTime value)
        {
            this.MapiPropertyWriter.SetTime(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, DateTime? value)
        {
            this.MapiPropertyWriter.SetTime(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the guid.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetGuid(ushort propertyId, Guid value)
        {
            this.MapiPropertyWriter.SetGuid(propertyId, value);
        }

        /// <summary>
        /// Sets the guid.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetGuid(ushort propertyId, Guid? value)
        {
            this.MapiPropertyWriter.SetGuid(propertyId, value);
        }

        /// <summary>
        /// Sets the guid.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetGuid(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, Guid value)
        {
            this.MapiPropertyWriter.SetGuid(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the guid.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetGuid(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, Guid? value)
        {
            this.MapiPropertyWriter.SetGuid(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the value of a property of the type object; a null value removes the property.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetObject(ushort propertyId, byte[] value)
        {
            this.MapiPropertyWriter.SetObject(propertyId, value);
        }

        /// <summary>
        /// Sets the binary.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetBinary(ushort propertyId, byte[] value)
        {
            this.MapiPropertyWriter.SetBinary(propertyId, value);
        }

        /// <summary>
        /// Sets the binary.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetBinary(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, byte[] value)
        {
            this.MapiPropertyWriter.SetBinary(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the multiple integer16.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetMultipleInteger16(ushort propertyId, short[] value)
        {
            this.MapiPropertyWriter.SetMultipleInteger16(propertyId, value);
        }

        /// <summary>
        /// Sets the multiple integer16.
        /// </summary>
        internal void SetMultipleInteger16(
            PropertySetIdentifier propertySetIdentifier,
            ushort propertyLongId,
            short[] value)
        {
            this.MapiPropertyWriter.SetMultipleInteger16(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the multiple integer32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetMultipleInteger32(ushort propertyId, int[] value)
        {
            this.MapiPropertyWriter.SetMultipleInteger32(propertyId, value);
        }

        /// <summary>
        /// Sets the multiple integer32.
        /// </summary>
        internal void SetMultipleInteger32(
            PropertySetIdentifier propertySetIdentifier,
            ushort propertyLongId,
            int[] value)
        {
            this.MapiPropertyWriter.SetMultipleInteger32(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the multiple floating32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetMultipleFloating32(ushort propertyId, float[] value)
        {
            this.MapiPropertyWriter.SetMultipleFloating32(propertyId, value);
        }

        /// <summary>
        /// Sets the multiple floating32.
        /// </summary>
        internal void SetMultipleFloating32(
            PropertySetIdentifier propertySetIdentifier,
            ushort propertyLongId,
            float[] value)
        {
            this.MapiPropertyWriter.SetMultipleFloating32(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the multiple floating64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetMultipleFloating64(ushort propertyId, double[] value)
        {
            this.MapiPropertyWriter.SetMultipleFloating64(propertyId, value);
        }

        /// <summary>
        /// Sets the multiple floating64.
        /// </summary>
        internal void SetMultipleFloating64(
            PropertySetIdentifier propertySetIdentifier,
            ushort propertyLongId,
            double[] value)
        {
            this.MapiPropertyWriter.SetMultipleFloating64(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the multiple currency.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetMultipleCurrency(ushort propertyId, decimal[] value)
        {
            this.MapiPropertyWriter.SetMultipleCurrency(propertyId, value);
        }

        /// <summary>
        /// Sets the multiple currency.
        /// </summary>
        internal void SetMultipleCurrency(
            PropertySetIdentifier propertySetIdentifier,
            ushort propertyLongId,
            decimal[] value)
        {
            this.MapiPropertyWriter.SetMultipleCurrency(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the multiple floating time.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetMultipleFloatingTime(ushort propertyId, DateTime[] value)
        {
            this.MapiPropertyWriter.SetMultipleFloatingTime(propertyId, value);
        }

        /// <summary>
        /// Sets the multiple floating time.
        /// </summary>
        internal void SetMultipleFloatingTime(
            PropertySetIdentifier propertySetIdentifier,
            ushort propertyLongId,
            DateTime[] value)
        {
            this.MapiPropertyWriter.SetMultipleFloatingTime(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the multiple integer64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetMultipleInteger64(ushort propertyId, long[] value)
        {
            this.MapiPropertyWriter.SetMultipleInteger64(propertyId, value);
        }

        /// <summary>
        /// Sets the multiple integer64.
        /// </summary>
        internal void SetMultipleInteger64(
            PropertySetIdentifier propertySetIdentifier,
            ushort propertyLongId,
            long[] value)
        {
            this.MapiPropertyWriter.SetMultipleInteger64(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the multiple string.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetMultipleString(ushort propertyId, string[] value)
        {
            this.MapiPropertyWriter.SetMultipleString(propertyId, value);
        }

        /// <summary>
        /// Sets the multiple string.
        /// </summary>
        internal void SetMultipleString(
            PropertySetIdentifier propertySetIdentifier,
            ushort propertyLongId,
            string[] value)
        {
            this.MapiPropertyWriter.SetMultipleString(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the multiple string.
        /// </summary>
        /// <param name="propertyName">The MAPI property name.</param>
        /// <param name="value">The value to process.</param>
        internal void SetMultipleString(string propertyName, string[] value)
        {
            this.MapiPropertyWriter.SetMultipleString(propertyName, value);
        }

        /// <summary>
        /// Sets the multiple string8.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        /// <param name="encoding">The encoding to use.</param>
        internal void SetMultipleString8(ushort propertyId, string[] value, System.Text.Encoding encoding)
        {
            this.MapiPropertyWriter.SetMultipleString8(propertyId, value, encoding);
        }

        /// <summary>
        /// Sets the multiple string8.
        /// </summary>
        internal void SetMultipleString8(
            PropertySetIdentifier propertySetIdentifier,
            ushort propertyLongId,
            string[] value,
            System.Text.Encoding encoding)
        {
            this.MapiPropertyWriter.SetMultipleString8(propertySetIdentifier, propertyLongId, value, encoding);
        }

        /// <summary>
        /// Sets the multiple time.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetMultipleTime(ushort propertyId, DateTime[] value)
        {
            this.MapiPropertyWriter.SetMultipleTime(propertyId, value);
        }

        /// <summary>
        /// Sets the multiple time.
        /// </summary>
        internal void SetMultipleTime(
            PropertySetIdentifier propertySetIdentifier,
            ushort propertyLongId,
            DateTime[] value)
        {
            this.MapiPropertyWriter.SetMultipleTime(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the multiple guid.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetMultipleGuid(ushort propertyId, Guid[] value)
        {
            this.MapiPropertyWriter.SetMultipleGuid(propertyId, value);
        }

        /// <summary>
        /// Sets the multiple guid.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetMultipleGuid(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, Guid[] value)
        {
            this.MapiPropertyWriter.SetMultipleGuid(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the multiple binary.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        internal void SetMultipleBinary(ushort propertyId, byte[][] value)
        {
            this.MapiPropertyWriter.SetMultipleBinary(propertyId, value);
        }

        /// <summary>
        /// Sets the multiple binary.
        /// </summary>
        internal void SetMultipleBinary(
            PropertySetIdentifier propertySetIdentifier,
            ushort propertyLongId,
            byte[][] value)
        {
            this.MapiPropertyWriter.SetMultipleBinary(propertySetIdentifier, propertyLongId, value);
        }

        /// <summary>
        /// Sets the null.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="propertyType">The property type used by the operation.</param>
        internal void SetNull(ushort propertyId, PropertyType propertyType)
        {
            this.MapiPropertyWriter.SetNull(propertyId, propertyType);
        }

        /// <summary>
        /// Sets the null.
        /// </summary>
        internal void SetNull(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId,
            PropertyType propertyType)
        {
            this.MapiPropertyWriter.SetNull(propertySetIdentifier,propertyLongId, propertyType);
        }

        /// <summary>
        /// Sets the value.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="propertyType">The property type used by the operation.</param>
        /// <param name="value">The value to process.</param>
        internal void SetValue(ushort propertyId, PropertyType propertyType, byte[] value)
        {
            this.MapiPropertyWriter.SetValue(propertyId, propertyType,value);
        }

        /// <summary>
        /// Sets the value.
        /// </summary>
        internal void SetValue(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId,
            PropertyType propertyType,byte[] value)
        {
            this.MapiPropertyWriter.SetValue(propertySetIdentifier, propertyLongId, propertyType,value);
        }
    }
}
