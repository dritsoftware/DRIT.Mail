namespace DRIT.Mail.Pst.Search
{
    internal struct SUD
    {
        /// <summary>
        ///     SUD Flags. Applicable SUD Flags depend on the associated SUD Type.
        /// </summary>
        public SUDFlags wFlags;

        /// <summary>
        ///     SUD Type. This indicated the type of update that is described in this SUD 
        ///     and is used as the selector field into the appropriate structure to use for SUDData.
        /// </summary>
        public SUDType wSUDType;

        /// <summary>
        ///      This is the data associated with the SUD. The structure of this data depends 
        ///      on the SUD Type indicated in wSUDType.
        /// </summary>
        public byte[] SUDData;
    }
}
