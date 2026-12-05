namespace DRIT.Mail.Mapi.Structures
{
    using DRIT.Mail.Mapi.Structures.OXCDATA;
    using DRIT.Mail.Pst.Shared.Bytes;

    /// <summary>
    ///     Represents flags indicating which of several standard properties are present.
    /// </summary>
    /// <remarks>
    ///     Reference: MS-OXCDATA 2.8.3.1 RecipientFlags Field
    /// </remarks>
    internal class RecipientFlags
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecipientFlags"/> class.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public RecipientFlags(ushort value)
        {
            this.Value = value;
        }

        /// <summary>
        /// Gets or sets the value value.
        /// </summary>
        public ushort Value { get; set; }

        /// <summary>
        ///     Gets or sets whether a different transport is responsible for delivery to this recipient.
        /// </summary>
        public bool DifferentTransportResponsibleForDelivery
        {
            get
            {
                return GetDifferentTransportResponsibleForDelivery(this.Value);
            }

            set
            {
                this.Value = SetDifferentTransportResponsibleForDelivery(this.Value, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the value of the TransmittableDisplayName field is the same as the value of the DisplayName field.
        /// </summary>
        public bool AreTransmittableDisplayNameAndDisplayNameSame
        {
            get
            {
                return GetAreTransmittableDisplayNameAndDisplayNameSame(this.Value);
            }

            set
            {
                this.Value = SetAreTransmittableDisplayNameAndDisplayNameSame(this.Value, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the the TransmittableDisplayName field is included.
        /// </summary>
        public bool IsTransmittableDisplayNameIncluded
        {
            get
            {
                return GetIsTransmittableDisplayNameIncluded(this.Value);
            }

            set
            {
                this.Value = SetIsTransmittableDisplayNameIncluded(this.Value, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the the DisplayName field is included.
        /// </summary>
        public bool IsDisplayNameIncluded
        {
            get
            {
                return GetIsDisplayNameIncluded(this.Value);
            }

            set
            {
                this.Value = SetIsDisplayNameIncluded(this.Value, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the the EmailAddress field is included.
        /// </summary>
        public bool IsEmailAddressIncluded
        {
            get
            {
                return GetIsEmailAddressIncluded(this.Value);
            }

            set
            {
                this.Value = SetIsEmailAddressIncluded(this.Value, value);
            }
        }

        /// <summary>
        ///     Gets or sets the type of address.
        /// </summary>
        public RecipientFlagAddressType AddressType
        {
            get
            {
                return GetAddressType(this.Value);
            }

            set
            {
                this.Value = SetAddressType(this.Value, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether this recipient has a non-standard address type and the AddressType field is included.
        /// </summary>
        public bool IsAddressTypeIncluded
        {
            get
            {
                return GetIsAddressTypeIncluded(this.Value);
            }

            set
            {
                this.Value = SetIsAddressTypeIncluded(this.Value, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the the SimpleDisplayName field is included.
        /// </summary>
        public bool IsSimpleDisplayNameIncluded
        {
            get
            {
                return GetIsSimpleDisplayNameIncluded(this.Value);
            }

            set
            {
                this.Value = SetIsSimpleDisplayNameIncluded(this.Value, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the associated string properties are in Unicode with a 2-byte terminating null character.
        ///     If false then the string properties are MBCS with a single terminating null character.
        /// </summary>
        public bool IsUnicode
        {
            get
            {
                return GetIsUnicode(this.Value);
            }

            set
            {
                this.Value = SetIsUnicode(this.Value, value);
            }
        }

        /// <summary>
        ///     Gets or set whether the recipient does not support receiving rich text messages.
        /// </summary>
        public bool ReceivingRichTextMessagesNotSupported
        {
            get
            {
                return GetReceivingRichTextMessagesNotSupported(this.Value);
            }

            set
            {
                this.Value = SetReceivingRichTextMessagesNotSupported(this.Value, value);
            }
        }

        /// <summary>
        /// Gets the different transport responsible for delivery.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public static bool GetDifferentTransportResponsibleForDelivery(ushort value)
        {
            return BitManipulation.GetBit(value, 0);
        }

        /// <summary>
        /// Sets the different transport responsible for delivery.
        /// </summary>
        /// <param name="value">The value to process.</param>
        /// <param name="flag">Specifies the flag value.</param>
        public static ushort SetDifferentTransportResponsibleForDelivery(ushort value, bool flag)
        {
            return BitManipulation.SetBit(value, 0, flag);
        }

        /// <summary>
        /// Gets the are transmittable display name and display name same.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public static bool GetAreTransmittableDisplayNameAndDisplayNameSame(ushort value)
        {
            return BitManipulation.GetBit(value, 1);
        }

        /// <summary>
        /// Sets the are transmittable display name and display name same.
        /// </summary>
        /// <param name="value">The value to process.</param>
        /// <param name="flag">Specifies the flag value.</param>
        public static ushort SetAreTransmittableDisplayNameAndDisplayNameSame(ushort value, bool flag)
        {
            return BitManipulation.SetBit(value, 1, flag);
        }

        /// <summary>
        /// Gets the is transmittable display name included.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public static bool GetIsTransmittableDisplayNameIncluded(ushort value)
        {
            return BitManipulation.GetBit(value, 2);
        }

        /// <summary>
        /// Sets the is transmittable display name included.
        /// </summary>
        /// <param name="value">The value to process.</param>
        /// <param name="flag">Specifies the flag value.</param>
        public static ushort SetIsTransmittableDisplayNameIncluded(ushort value, bool flag)
        {
            return BitManipulation.SetBit(value, 2, flag);
        }

        /// <summary>
        /// Gets the is display name included.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public static bool GetIsDisplayNameIncluded(ushort value)
        {
            return BitManipulation.GetBit(value, 3);
        }

        /// <summary>
        /// Sets the is display name included.
        /// </summary>
        /// <param name="value">The value to process.</param>
        /// <param name="flag">Specifies the flag value.</param>
        public static ushort SetIsDisplayNameIncluded(ushort value, bool flag)
        {
            return BitManipulation.SetBit(value, 3, flag);
        }

        /// <summary>
        /// Gets the is email address included.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public static bool GetIsEmailAddressIncluded(ushort value)
        {
            return BitManipulation.GetBit(value, 4);
        }

        /// <summary>
        /// Sets the is email address included.
        /// </summary>
        /// <param name="value">The value to process.</param>
        /// <param name="flag">Specifies the flag value.</param>
        public static ushort SetIsEmailAddressIncluded(ushort value, bool flag)
        {
            return BitManipulation.SetBit(value, 4, flag);
        }

        /// <summary>
        /// Gets the address type.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public static RecipientFlagAddressType GetAddressType(ushort value)
        {
            return (RecipientFlagAddressType)BitManipulation.GetBits(value, 5, 3);
        }

        /// <summary>
        /// Sets the address type.
        /// </summary>
        /// <param name="value">The value to process.</param>
        /// <param name="partialValue">The partial value used by the operation.</param>
        public static ushort SetAddressType(ushort value, RecipientFlagAddressType partialValue)
        {
            return BitManipulation.SetBits(value, (ushort)partialValue, 5, 3);
        }

        /// <summary>
        /// Gets the is address type included.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public static bool GetIsAddressTypeIncluded(ushort value)
        {
            return BitManipulation.GetBit(value, 8);
        }

        /// <summary>
        /// Sets the is address type included.
        /// </summary>
        /// <param name="value">The value to process.</param>
        /// <param name="flag">Specifies the flag value.</param>
        public static ushort SetIsAddressTypeIncluded(ushort value, bool flag)
        {
            return BitManipulation.SetBit(value, 8, flag);
        }

        /// <summary>
        /// Gets the is simple display name included.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public static bool GetIsSimpleDisplayNameIncluded(ushort value)
        {
            return BitManipulation.GetBit(value, 13);
        }

        /// <summary>
        /// Sets the is simple display name included.
        /// </summary>
        /// <param name="value">The value to process.</param>
        /// <param name="flag">Specifies the flag value.</param>
        public static ushort SetIsSimpleDisplayNameIncluded(ushort value, bool flag)
        {
            return BitManipulation.SetBit(value, 13, flag);
        }

        /// <summary>
        /// Gets the is unicode.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public static bool GetIsUnicode(ushort value)
        {
            return BitManipulation.GetBit(value, 14);
        }

        /// <summary>
        /// Sets the is unicode.
        /// </summary>
        /// <param name="value">The value to process.</param>
        /// <param name="flag">Specifies the flag value.</param>
        public static ushort SetIsUnicode(ushort value, bool flag)
        {
            return BitManipulation.SetBit(value, 14, flag);
        }

        /// <summary>
        /// Gets the receiving rich text messages not supported.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public static bool GetReceivingRichTextMessagesNotSupported(ushort value)
        {
            return BitManipulation.GetBit(value, 15);
        }

        /// <summary>
        /// Sets the receiving rich text messages not supported.
        /// </summary>
        /// <param name="value">The value to process.</param>
        /// <param name="flag">Specifies the flag value.</param>
        public static ushort SetReceivingRichTextMessagesNotSupported(ushort value, bool flag)
        {
            return BitManipulation.SetBit(value, 15, flag);
        }
    }
}
