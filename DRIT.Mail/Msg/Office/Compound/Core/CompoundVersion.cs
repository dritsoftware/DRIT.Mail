namespace DRIT.Mail.Msg.Office.Compound.Core
{
    /// <summary>
    /// Compound file version identifiers as defined by MS-CFB.
    /// </summary>
    internal enum CompoundVersion : ushort
    {
        /// <summary>Version 3 — 512-byte sectors, 64-byte mini sectors, max file size ~3.9 GB.</summary>
        V3 = 3,

        /// <summary>Version 4 — 4096-byte sectors, 64-byte mini sectors, max file size ~127 TB.</summary>
        V4 = 4,
    }
}