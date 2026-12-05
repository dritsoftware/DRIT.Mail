namespace DRIT.Mail.Mapi.Property
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    ///     
    /// </summary>
    /// <remarks>
    ///     1.3.2 Commonly Used Property Sets
    /// </remarks>
    internal class PropertySetDefinitions
    {
        private List<PropertySetDefinition> _items;

        private List<Guid> _guids;
 
        /// <summary>
        /// Initializes a new instance of the <see cref="PropertySetDefinitions"/> class.
        /// </summary>
        public PropertySetDefinitions()
        {
            this._items = new List<PropertySetDefinition>();
            this._guids = new List<Guid>();

            this.Add(new PropertySetDefinition(PropertySetIdentifier.PublicStrings, "Common", "PS_PUBLIC_STRINGS", new Guid("00020329-0000-0000-C000-000000000046")));
            this.Add(new PropertySetDefinition(PropertySetIdentifier.Common, "Common", "PSETID_Common", new Guid("00062008-0000-0000-C000-000000000046")));
            this.Add(new PropertySetDefinition(PropertySetIdentifier.Address, "Contact", "PSETID_Address", new Guid("00062004-0000-0000-C000-000000000046")));
            this.Add(new PropertySetDefinition(PropertySetIdentifier.InternetHeaders, "E-mail", "PS_INTERNET_HEADERS", new Guid("00020386-0000-0000-C000-000000000046")));
            this.Add(new PropertySetDefinition(PropertySetIdentifier.Appointment, "Calendar", "PSETID_Appointment", new Guid("00062002-0000-0000-C000-000000000046")));
            this.Add(new PropertySetDefinition(PropertySetIdentifier.Meeting, "Calendar", "PSETID_Meeting", new Guid("6ED8DA90-450B-101B-98DA-00AA003F1305")));
            this.Add(new PropertySetDefinition(PropertySetIdentifier.Log, "Journal", "PSETID_Log", new Guid("0006200A-0000-0000-C000-000000000046")));
            this.Add(new PropertySetDefinition(PropertySetIdentifier.Messaging, "Messaging", "PSETID_Messaging", new Guid("41F28F13-83F4-4114-A584-EEDB5A6B0BFF")));
            this.Add(new PropertySetDefinition(PropertySetIdentifier.Note, "Sticky note", "PSETID_Note", new Guid("0006200E-0000-0000-C000-000000000046")));
            this.Add(new PropertySetDefinition(PropertySetIdentifier.PostRss, "RSS feed", "PSETID_PostRss", new Guid("00062041-0000-0000-C000-000000000046")));
            this.Add(new PropertySetDefinition(PropertySetIdentifier.Task, "Task", "PSETID_Task", new Guid("00062003-0000-0000-C000-000000000046")));
            this.Add(new PropertySetDefinition(PropertySetIdentifier.UnifiedMessaging, "Unified Messaging", "PSETID_UnifiedMessaging", new Guid("4442858E-A9E3-4E80-B900-317A210CC15B")));
            // PS_MAPI is the set of the MAPI property tags themselves; the name map stores it as wGuid 1.
            this.Add(new PropertySetDefinition(PropertySetIdentifier.Mapi, "Common", "PS_MAPI", new Guid("00020328-0000-0000-C000-000000000046")));
            this.Add(new PropertySetDefinition(PropertySetIdentifier.AirSync, "Sync", "PSETID_AirSync", new Guid("71035549-0739-4DCB-9163-00F0580DBBDF")));
            this.Add(new PropertySetDefinition(PropertySetIdentifier.Sharing, "Sharing", "PSETID_Sharing", new Guid("00062040-0000-0000-C000-000000000046")));
            this.Add(new PropertySetDefinition(PropertySetIdentifier.ExtractedEntities, "Extracted entities", "PSETID_XmlExtractedEntities", new Guid("23239608-685D-4732-9C55-4C95CB4E8E33")));
            this.Add(new PropertySetDefinition(PropertySetIdentifier.CalendarAssistant, "Calendar Assistant", "PSETID_CalendarAssistant", new Guid("11000E07-B51B-40D6-AF21-CAA85EDAB1D0")));
        }

        /// <summary>
        /// Adds the specified item.
        /// </summary>
        /// <param name="definition">Specifies the definition value.</param>
        public void Add(PropertySetDefinition definition)
        {
            this._items.Add(definition);
            this._guids.Add(definition.Guid);
        }

        /// <summary>
        /// Processes the index of data.
        /// </summary>
        /// <param name="guid">The guid identifier.</param>
        public int IndexOf(Guid guid)
        {
            return this._guids.IndexOf(guid);
        }

        /// <summary>
        /// The this[int] method.
        /// </summary>
        public PropertySetDefinition this[int index]
        {
            get
            {
                return this._items[index];
            }
        }

        /// <summary>
        /// Gets the by guid.
        /// </summary>
        /// <param name="guid">The guid identifier.</param>
        public PropertySetDefinition GetByGuid(Guid guid)
        {
            return this._items.FirstOrDefault(
                x => x.Guid == guid);
        }

        /// <summary>
        /// Gets the by identifier.
        /// </summary>
        /// <param name="identifier">The identifier identifier.</param>
        public PropertySetDefinition GetByIdentifier(PropertySetIdentifier identifier)
        {
            return this._items.FirstOrDefault(
                x => x.PropertySetIdentifier == identifier);
        }

        /// <summary>
        /// Gets the by name.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        public PropertySetDefinition GetByName(string name)
        {
            return this._items.FirstOrDefault(
                x => string.Equals(x.PropertySetName, name));
        }
    }
}
