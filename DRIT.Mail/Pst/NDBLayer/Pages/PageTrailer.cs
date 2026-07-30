namespace DRIT.Mail.Pst.NDBLayer.Pages
{
    using System.Diagnostics.CodeAnalysis;
    using System.IO;

    /// <summary>
    /// <para>The Unicode store version of the page trailer</para>
    /// <para>The last structure in every page, aligned to the page_size</para>
    /// <para>[MS-PST] 2.2.2.7.1</para>
    /// </summary>
    [SuppressMessage("StyleCop.CSharp.MaintainabilityRules", "SA1401:FieldsMustBePrivate", Justification = "Reviewed. Suppression is OK here.")]
    internal abstract class PageTrailer
    {
        public PageTrailer()
        {

        }

        /// <summary>
        ///     This value indicates the type of data contained within the page. This field MUST contain one of the following values.
        /// </summary>
        
        public PageType ptype;

        /// <summary>
        ///     MUST be set to the same value as ptype.
        /// </summary>
        public PageType ptypeRepeat;

        /// <summary>
        /// Signature of this page, as calculated by the compute_signature function
        /// </summary>
        public ushort wSig;

        public PageType PageType
        {
            get
            {
                return this.ptype;
            }
            set
            {
                this.ptype = value;
                this.ptypeRepeat = value;
            }
        }

        public abstract void Read(BinaryReader reader);

        public abstract void Write(BinaryWriter writer);

        public abstract int Size();

    }
}
