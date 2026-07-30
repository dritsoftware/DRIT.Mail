namespace DRIT.Mail.Mapi.Property
{
    using System.Collections.Generic;

    /// <summary>
    ///     
    /// </summary>
    /// <remarks>
    ///     Reference: http://msdn.microsoft.com/en-us/library/bb159765.aspx
    /// </remarks>
    internal class PropertyIdRanges
    {
        private List<PropertyIdRange> _items;

        /// <summary>
        /// Initializes a new instance of the <see cref="PropertyIdRanges"/> class.
        /// </summary>
        public PropertyIdRanges()
        {
            this._items = new List<PropertyIdRange>();

            this._items.Add(new PropertyIdRange(0x0001, 0x0BFF, "Message envelope properties defined by MAPI."));
            this._items.Add(new PropertyIdRange(0x0C00, 0x0DFF, "Recipient properties defined by MAPI."));
            this._items.Add(new PropertyIdRange(0x0E00, 0x0FFF, "Non-transmittable message properties defined by MAPI."));
            this._items.Add(new PropertyIdRange(0x1000, 0x2FFF, "Message content properties defined by MAPI."));

            this._items.Add(new PropertyIdRange(0x3000, 0x32FF, "Common properties that appear on multiple objects."));
            this._items.Add(new PropertyIdRange(0x3200, 0x33FF, "Form properties."));
            this._items.Add(new PropertyIdRange(0x3400, 0x35FF, "Message Store properties."));
            this._items.Add(new PropertyIdRange(0x3600, 0x36FF, "Folder and Address Book Container properties."));
            this._items.Add(new PropertyIdRange(0x3700, 0x38FF, "Attachment properties."));
            this._items.Add(new PropertyIdRange(0x3900, 0x39FF, "Address Book properties."));
            this._items.Add(new PropertyIdRange(0x3A00, 0x3BFF, "Messaging User properties."));
            this._items.Add(new PropertyIdRange(0x3C00, 0x3CFF, "Distribution List properties."));
            this._items.Add(new PropertyIdRange(0x3D00, 0x3DFF, "Profile properties."));
            this._items.Add(new PropertyIdRange(0x3E00, 0x3FFF, "Status object properties."));

            this._items.Add(new PropertyIdRange(0x4000, 0x57FF, "Message envelope properties defined by Transport Providers."));
            this._items.Add(new PropertyIdRange(0x5800, 0x5FFF, "Recipient properties defined by Transport and Address Book Providers."));
            this._items.Add(new PropertyIdRange(0x6000, 0x65FF, "Non-transmittable message properties defined by Clients."));
            this._items.Add(new PropertyIdRange(0x6600, 0x67FF, "Non-transmittable properties defined by a Service Provider. These properties can be visible or invisible to users."));
            this._items.Add(new PropertyIdRange(0x6800, 0x7BFF, "Message content properties for custom message classes defined by creators of those classes."));
            this._items.Add(new PropertyIdRange(0x7C00, 0x7FFF, "Non-transmittable properties for custom message classes defined by creators of those classes."));
        }
    }
}
