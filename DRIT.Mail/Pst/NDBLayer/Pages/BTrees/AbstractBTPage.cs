using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.NDBLayer.Pages.BTrees
{
    /// <summary>
    ///     Represents a common base class for BT Pages.
    /// </summary>
    internal abstract class AbstractBTPage
    {
        /// <summary>
        /// Number of entries on this page
        /// </summary>
        public byte cEnt;

        /// <summary>
        /// Maximum number of entries on this page
        /// </summary>
        public byte cEntMax;

        /// <summary>
        /// The size of each IEntry
        /// </summary>
        public byte cbEnt;

        /// <summary>
        /// The level of this page. A level of zero indicates a leaf.
        /// </summary>
        public byte cLevel;

        public int NumberOfEntries
        {
            get
            {
                return this.cEnt;
            }

            set
            {
                this.cEnt = Convert.ToByte(value);
            }
        }

        public int MaximumNumberOfEntries
        {
            get
            {
                return this.cEntMax;
            }

            set
            {
                this.cEntMax = Convert.ToByte(value);
            }
        }

        public byte EntrySize
        {
            get
            {
                return this.cbEnt;
            }

            set
            {
                this.cbEnt = value;
            }
        }

        public byte Level
        {
            get
            {
                return this.cLevel;
            }

            set
            {
                this.cLevel = value;
            }
        }
    }
}
