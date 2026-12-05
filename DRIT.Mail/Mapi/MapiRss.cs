namespace DRIT.Mail.Mapi
{
    using System;

    using DRIT.Mail.Mapi.Property;

    /// <summary>
    ///     Represents an item that is from a news feed.
    /// </summary>
    /// <remarks>
    ///     Reference: MS-OXORSS
    /// </remarks>
    public class MapiRss : MapiMessage
    {
        /// <summary>
        /// Stores the message class name value used by this type.
        /// </summary>
        public const string MessageClassName = "IPM.Post.RSS";

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiRss"/> class.
        /// </summary>
        public MapiRss():this(new StubMapiPropertyReaderWriter())
        {
            
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="MapiRss"/> class.
        /// </summary>
        /// <param name="mapiPropertyReaderWriter">The mapi property reader writer used by the operation.</param>
        internal MapiRss(AbstractMapiPropertyReaderWriter mapiPropertyReaderWriter)
            : base(mapiPropertyReaderWriter)
        {
           
        }

        /// <summary>
        ///    Gets or sets the URL of the RSS feed or atom feed from which the XML file came.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXORSS 2.2.1.1 PidLidPostRssChannelLink Property
        /// </remarks>
        public string PostRssChannelLink
        {
            get
            {
                return this.GetString(PropertySetIdentifier.PostRss, Constants.PidLidPostRssChannelLink);
            }

            set
            {
                this.SetString(PropertySetIdentifier.PostRss, Constants.PidLidPostRssChannelLink, value);    
            }
        }

        /// <summary>
        ///    Gets or sets the URL of the item or entry.
        /// </summary>
        /// <remarks>
        ///     For an RSS item, this property is set to the value of the link child element of the item element. For an atom entry, the following applies:
        ///         If the rel attribute is not present, or if it is present and set to "alternate", then this property is set to the value of the href attribute.
        ///         If the rel attribute is present and set to anything besides "alternate", then the PidLidPostRssItemLink property is not set.
        ///     <para>
        ///         Reference: MS-OXORSS 2.2.1.2 PidLidPostRssItemLink Property
        ///     </para>
        /// </remarks>
        public string PostRssItemLink
        {
            get
            {
                return this.GetString(PropertySetIdentifier.PostRss, Constants.PidLidPostRssItemLink);
            }

            set
            {
                this.SetString(PropertySetIdentifier.PostRss, Constants.PidLidPostRssItemLink, value);    
            }
        }

        /// <summary>
        ///     Gets or sets a hash of the XML from the RSS feed or the atom feed. The hash is computed by using an implementation-dependent algorithm and
        ///      is used to quickly determine whether two items are different.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXORSS 2.2.1.3 PidLidPostRssItemHash Property
        /// </remarks>
        public int? PostRssItemHash
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.PostRss, Constants.PidLidPostRssItemHash);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.PostRss, Constants.PidLidPostRssItemHash, value);
            }
        }

        /// <summary>
        ///     Gets or sets a unique identifier for the object.
        /// </summary>
        /// <remarks>
        ///     This property is set as follows:
        ///         For an RSS item, this property is set to the value of the GUID element or the link element.
        ///         For an atom entry, this property is set to the value of the id element. 
        ///             If the id element is not present, this property is set to the value of the href attribute of the link element.
        ///     <para>
        ///         Reference: MS-OXORSS 2.2.1.4 PidLidPostRssItemGuid Property
        ///     </para>
        /// </remarks>
        public string PostRssItemGuid
        {
            get
            {
                return this.GetString(PropertySetIdentifier.PostRss, Constants.PidLidPostRssItemGuid);
            }

            set
            {
                this.SetString(PropertySetIdentifier.PostRss, Constants.PidLidPostRssItemGuid,value);    
            }
        }

        /// <summary>
        ///     Gets or sets the title of the atom feed or the RSS feed. 
        /// </summary>
        /// <remarks>
        ///     For an atom feed, this property is set to the value of the title child element of the feed element. 
        ///     For an RSS feed, this property is set to the value of the title child element of the channel element.    
        ///     <para>
        ///         Reference: MS-OXORSS 2.2.1.5 PidLidPostRssChannel Property
        ///     </para>
        /// </remarks>
        public string PostRssChannel
        {
            get
            {
                return this.GetString(PropertySetIdentifier.PostRss, Constants.PidLidPostRssChannel);
            }

            set
            {
                this.SetString(PropertySetIdentifier.PostRss, Constants.PidLidPostRssChannel, value);
            }
        }

        /// <summary>
        ///     Gets or sets either the contents of the item element and all of its child elements from an RSS feed
        ///     or the contents of the entry element and all of its child elements from an atom feed.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXORSS 2.2.1.6 PidLidPostRssItemXml Property
        /// </remarks>
        public string PostRssItemXml
        {
            get
            {
                return this.GetString(PropertySetIdentifier.PostRss, Constants.PidLidPostRssItemXml);
            }

            set
            {
                this.SetString(PropertySetIdentifier.PostRss, Constants.PidLidPostRssItemXml, value);
            }
        }

        /// <summary>
        ///     Gets or sets the user's preferred name for the subscription.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXORSS 2.2.1.7 PidLidPostRssSubscription Property
        /// </remarks>
        public string PostRssSubscription
        {
            get
            {
                return this.GetString(PropertySetIdentifier.PostRss, Constants.PidLidPostRssSubscription);
            }

            set
            {
                this.SetString(PropertySetIdentifier.PostRss, Constants.PidLidPostRssSubscription, value);
            }
        }

        /// <summary>
        ///     Gets or sets the posting date, in Coordinated Universal Time (UTC), of the item or entry.
        /// </summary>
        /// <remarks>
        ///     This property is set as follows:
        ///         For an RSS item, this property is set to the value of the date element or the pubDate element. 
        ///             If neither of these elements is present in the RSS item, this property is set to the value of the lastBuildDate element.
        ///         For an atom entry, this property is set to the value of the modified, issued, updated, or published element. 
        ///             If none of these elements is present under the entry element, then the modified element or the updated element that is under the feed element is used.
        ///         This property can be set to the current time if none of the specified elements exist in the RSS item or the atom entry.
        ///     <para>
        ///         Reference: MS-OXORSS 2.2.1.8 PidTagMessageDeliveryTime Property
        ///     </para>
        /// </remarks>
        public DateTime? MessageDeliveryTime
        {
            get
            {
                return this.GetNullableTime(Constants.PidTagMessageDeliveryTime);
            }

            set
            {
                this.SetTime(Constants.PidTagMessageDeliveryTime, value);
            }
        }

        /// <summary>
        ///     Gets or sets the origination information about the RSS object.
        /// </summary>
        /// <remarks>
        ///     This property is set as follows:
        ///         For an RSS item, this property is set to the value of the author, publisher, or title element.
        ///         For an atom entry, this property is set to the value of the name or title element.
        ///         If none of the specified elements exist in the RSS item or the atom entry, this property is set to an empty string. 
        ///     <para>
        ///         Reference: MS-OXORSS 2.2.2.4 PidTagSenderName Property
        ///     </para>    
        /// </remarks>
        public override string SenderName
        {
            get
            {
                return this.GetString(Constants.PidTagSenderName);
            }

            set
            {
                this.SetString(Constants.PidTagSenderName, value);
            }
        }

        /// <summary>
        ///     Gets or sets the value of the email child element of the author element of an atom entry. If the email element is not present, this property is set to an empty string. 
        ///     This property does not apply to an RSS item.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXORSS 2.2.2.5 PidTagSenderEmailAddress Property
        /// </remarks>
        public override string SenderEmailAddress
        {
            get
            {
                return this.GetString(Constants.PidTagSenderEmailAddress);
            }

            set
            {
                this.SetString(Constants.PidTagSenderEmailAddress, value);
            }
        }

        /// <summary>
        ///     Gets or sets origination information about the RSS object.
        /// </summary>
        /// <remarks>
        ///     This property is set as follows:
        ///         For an RSS item, this property is set to the value of the author, publisher, or title element.
        ///         For an atom entry, this property is set either to the value of the title element or to the value of the name child element of the author element.
        ///         If none of the specified elements exist in the RSS item or the atom entry, this property is set to an empty string.
        ///     <para>
        ///         Reference: MS-OXORSS 2.2.2.6 PidTagSentRepresentingName Property
        ///     </para>
        /// </remarks>
        public override string SentRepresentingName
        {
            get
            {
                return this.GetString(Constants.PidTagSentRepresentingName);
            }

            set
            {
                this.SetString(Constants.PidTagSentRepresentingName,value);    
            }
        }

        /// <summary>
        ///     Gets or sets the contents of the email child element of the author element of an atom entry. 
        ///     If the email element is not present, this property is set to an empty string.
        /// </summary>
        /// <remarks>
        ///     This property does not apply to an RSS item.
        ///     <para>
        ///         Reference: MS-OXORSS 2.2.2.7 PidTagSentRepresentingEmailAddress Property
        ///     </para>
        /// </remarks>
        public override string SentRepresentingEmailAddress
        {
            get
            {
                return this.GetString(Constants.PidTagSentRepresentingEmailAddress);
            }

            set
            {
                this.SetString(Constants.PidTagSentRepresentingEmailAddress,value);
            }
        }
    }
}
