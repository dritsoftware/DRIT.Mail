namespace DRIT.Mail.Mapi.API.Contacts
{
    /// <summary>
    /// 
    /// </summary>
    /// <remarks>
    ///     Reference:
    ///         2.2.1.7.1 PidLidBusinessCardDisplayDefinition Property - TemplateID
    /// </remarks>
    public enum BusinessCardDisplayDefinitionTemplate
    {
        /// <summary>
        ///     The image area will be left aligned, stretching the full height of the card vertically; text 
        ///     fields will appear to the right of the image area.
        /// </summary>
        ImageAreaLeftAligned = 0x00,

        /// <summary>
        ///     The image area will be right aligned, stretching the full height of the card vertically; text 
        ///     fields will appear to the left of the image area.
        /// </summary>
        ImageAreaRightAligned = 0x01,

        /// <summary>
        ///     The image area will be aligned to the top, stretching the full width of the card horizontally; 
        ///     text fields will appear under the image area.
        /// </summary>
        ImageAreaTopAligned = 0x02,

        /// <summary>
        ///     The image area will be aligned to the bottom, stretching the full width of the card 
        ///     horizontally; text fields will appear above the image area.
        /// </summary>
        ImageAreaBottomAligned = 0x03,

        /// <summary>
        ///     No image area is included in the card, only text fields are included. In this case, the 
        ///     PidLidBusinessCardCardPicture property (section 2.2.1.7.2) SHOULD NOT be set on 
        ///     the Contact object.
        /// </summary>
        NoImageArea = 0x04,

        /// <summary>
        ///     The image area will be used as a background for the card, stretching the full height and 
        ///     width of the card. Text fields are displayed on top of the image area.
        /// </summary>
        ImageAreaAsBackground = 0x05
    }
}
