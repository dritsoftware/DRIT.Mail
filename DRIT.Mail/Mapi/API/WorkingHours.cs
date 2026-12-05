namespace DRIT.Mail.Mapi.API
{
    using System;
    using System.Text;
    using System.Xml.Linq;

    using DRIT.Mail.Mapi.Property;

    /// <summary>
    ///     Represents a Working Hours configuration.
    /// </summary>
    /// <remarks>
    ///     MS-OXOCFG 4.1.2 Working Hours
    /// </remarks>
    public class WorkingHours
    {
        private AbstractMapiItem _mapiItem;

        /// <summary>
        /// Initializes a new instance of the <see cref="WorkingHours"/> class.
        /// </summary>
        public WorkingHours()
            : this(new MapiMeeting())
        {
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="WorkingHours"/> class.
        /// </summary>
        /// <param name="mapiItem">The mapi item used by the operation.</param>
        public WorkingHours(AbstractMapiItem mapiItem)
        {
            this._mapiItem = mapiItem;
        }

        /// <summary>
        /// Gets or sets the start value.
        /// </summary>
        public DateTime Start { get; set; }

        /// <summary>
        /// Gets or sets the end value.
        /// </summary>
        public DateTime End { get; set; }

        //public IEnumerable<DayOfWeek> GetWorkdaysAsDayOfWeeks()
        //{
            
        //}

        /// <summary>
        /// Gets or sets the workdays value.
        /// </summary>
        public string Workdays { get; set; }

        /// <summary>
        /// Loads data from the specified source.
        /// </summary>
        public void Load()
        {
            string xml = Encoding.UTF8.GetString(this._mapiItem.GetBinary(Constants.PidTagRoamingXmlStream));

            var mainElement = XElement.Parse(xml);

            //foreach (var element in mainElement.Elements())
            //{
            //    yield return this.Create(componentElement);
            //}
        }
    }
}
