namespace DRIT.Mail.Mapi.API.Calendar
{
    using System.Collections.Generic;

    /// <summary>
    /// 
    /// </summary>
    /// <remarks>
    ///     Dictionary is used so it is easier to overview the Index upon initialization.
    /// </remarks>
    public class PidLidTimeZone
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PidLidTimeZone"/> class.
        /// </summary>
        public PidLidTimeZone()
        {
            Items = new Dictionary<int, PidLidTimeZoneItem>();

            Items.Add(0, new PidLidTimeZoneItem(0));
            Items.Add(
                1, 
                new PidLidTimeZoneItem(
                    12 * 60, 
                    new PidLidTimeZoneItemAdjustment(10, 0, 5, 2), 
                    new PidLidTimeZoneItemAdjustment(3, 0, 5, 1)));
            Items.Add(
                2, 
                new PidLidTimeZoneItem(
                    11 * 60, 
                    new PidLidTimeZoneItemAdjustment(9, 0, 5, 2), 
                    new PidLidTimeZoneItemAdjustment(3, 0, 5, 1)));
            Items.Add(3, new PidLidTimeZoneItem(11 * 60, new PidLidTimeZoneItemAdjustment(10, 0, 5, 3), new PidLidTimeZoneItemAdjustment(3, 0, 5, 2)));
            Items.Add(4, new PidLidTimeZoneItem(11 * 60, new PidLidTimeZoneItemAdjustment(10, 0, 5, 3), new PidLidTimeZoneItemAdjustment(3, 0, 5, 2)));
            Items.Add(5, new PidLidTimeZoneItem(10 * 60, new PidLidTimeZoneItemAdjustment(9, 0, 5, 1), new PidLidTimeZoneItemAdjustment(3, 0, 5, 0)));
            Items.Add(6, new PidLidTimeZoneItem(11 * 60, new PidLidTimeZoneItemAdjustment(9, 0, 5, 1), new PidLidTimeZoneItemAdjustment(3, 0, 5, 0)));
            Items.Add(7, new PidLidTimeZoneItem(10 * 60, new PidLidTimeZoneItemAdjustment(10, 0, 5, 4), new PidLidTimeZoneItemAdjustment(3, 0, 5, 3)));
            Items.Add(8, new PidLidTimeZoneItem(15 * 60, new PidLidTimeZoneItemAdjustment(2, 0, 2, 2), new PidLidTimeZoneItemAdjustment(10, 0, 3, 2)));
            Items.Add(9, new PidLidTimeZoneItem(16 * 60, new PidLidTimeZoneItemAdjustment(11, 0, 1, 2), new PidLidTimeZoneItemAdjustment(3, 0, 2, 2)));
            Items.Add(10, new PidLidTimeZoneItem(17 * 60, new PidLidTimeZoneItemAdjustment(11, 0, 1, 2), new PidLidTimeZoneItemAdjustment(3, 0, 2, 2)));
            Items.Add(11, new PidLidTimeZoneItem(18 * 60, new PidLidTimeZoneItemAdjustment(11, 0, 1, 2), new PidLidTimeZoneItemAdjustment(3, 0, 2, 2)));
            Items.Add(12, new PidLidTimeZoneItem(19 * 60, new PidLidTimeZoneItemAdjustment(11, 0, 1, 2), new PidLidTimeZoneItemAdjustment(3, 0, 2, 2)));
            Items.Add(13, new PidLidTimeZoneItem(20 * 60, new PidLidTimeZoneItemAdjustment(11, 0, 1, 2), new PidLidTimeZoneItemAdjustment(3, 0, 2, 2)));
            Items.Add(
                14,
                new PidLidTimeZoneItem(
                    21 * 60,
                    new PidLidTimeZoneItemAdjustment(11, 0, 1, 2),
                    new PidLidTimeZoneItemAdjustment(3, 0, 2, 2)));
            Items.Add(15, new PidLidTimeZoneItem(22 * 60));
            Items.Add(16, new PidLidTimeZoneItem(23 * 60));
            Items.Add(17, new PidLidTimeZoneItem(0 * 60, new PidLidTimeZoneItemAdjustment(4, 0, 1, 3), new PidLidTimeZoneItemAdjustment(9, 0, 5, 2)));
            Items.Add(
                18,
                new PidLidTimeZoneItem(
                    2 * 60,
                    new PidLidTimeZoneItemAdjustment(3, 0, 5, 3),
                    new PidLidTimeZoneItemAdjustment(10, 0, 5, 2)));
            Items.Add(
                19,
                new PidLidTimeZoneItem(
                    2 * 60 + 30,
                    new PidLidTimeZoneItemAdjustment(3, 0, 5, 3),
                    new PidLidTimeZoneItemAdjustment(10, 0, 5, 2)));
            Items.Add(20, new PidLidTimeZoneItem(3 * 60));
            Items.Add(21, new PidLidTimeZoneItem(4 * 60));
            Items.Add(22, new PidLidTimeZoneItem(5 * 60));
            Items.Add(23, new PidLidTimeZoneItem(6 * 60 + 30));
            Items.Add(24, new PidLidTimeZoneItem(8 * 60));
            Items.Add(
                25,
                new PidLidTimeZoneItem(
                    8 * 60 + 30,
                    new PidLidTimeZoneItemAdjustment(9, 2, 4, 2),
                    new PidLidTimeZoneItemAdjustment(3, 0, 1, 2)));
            Items.Add(26, new PidLidTimeZoneItem(9 * 60));
            Items.Add(
                27,
                new PidLidTimeZoneItem(
                    10 * 60,
                    new PidLidTimeZoneItemAdjustment(9, 0, 3, 2),
                    new PidLidTimeZoneItemAdjustment(3, 5, 5, 2)));
            Items.Add(
                28,
                new PidLidTimeZoneItem(
                    15 * 60 + 30,
                    new PidLidTimeZoneItemAdjustment(11, 0, 1, 0),
                    new PidLidTimeZoneItemAdjustment(3, 0, 2, 0)));
            Items.Add(
                29,
                new PidLidTimeZoneItem(
                    13 * 60,
                    new PidLidTimeZoneItemAdjustment(10, 0, 5, 1),
                    new PidLidTimeZoneItemAdjustment(3, 0, 5, 0)));
            Items.Add(30, new PidLidTimeZoneItem(14 * 60, new PidLidTimeZoneItemAdjustment(10, 0, 5, 1), new PidLidTimeZoneItemAdjustment(3, 0, 5, 0)));
            Items.Add(31, new PidLidTimeZoneItem(12 * 60));
            Items.Add(32, new PidLidTimeZoneItem(15 * 60));
            Items.Add(33, new PidLidTimeZoneItem(16 * 60));
            Items.Add(34, new PidLidTimeZoneItem(17 * 60));
            Items.Add(35, new PidLidTimeZoneItem(17 * 60));
            Items.Add(36, new PidLidTimeZoneItem(18 * 60));
            Items.Add(
                37,
                new PidLidTimeZoneItem(
                    18 * 60,
                    new PidLidTimeZoneItemAdjustment(10, 0, 5, 2),
                    new PidLidTimeZoneItemAdjustment(4, 0, 1, 2)));
            Items.Add(38, new PidLidTimeZoneItem(19 * 60));
            Items.Add(39, new PidLidTimeZoneItem(24 * 60));
            Items.Add(40, new PidLidTimeZoneItem(0 * 60));
            Items.Add(41, new PidLidTimeZoneItem(1 * 60));
            Items.Add(
                42,
                new PidLidTimeZoneItem(
                    2 * 60,
                    new PidLidTimeZoneItemAdjustment(3, 0, 5, 2),
                    new PidLidTimeZoneItemAdjustment(10, 0, 1, 2)));
            Items.Add(43, new PidLidTimeZoneItem(2 * 60));
            Items.Add(44, new PidLidTimeZoneItem(2 * 60 + 30));
            Items.Add(
                45,
                new PidLidTimeZoneItem(
                    4 * 60,
                    new PidLidTimeZoneItemAdjustment(9, 0, 2, 2),
                    new PidLidTimeZoneItemAdjustment(4, 0, 2, 2)));
            Items.Add(46, new PidLidTimeZoneItem(6 * 60));
            Items.Add(47, new PidLidTimeZoneItem(7 * 60));
            Items.Add(48, new PidLidTimeZoneItem(7 * 60 + 30));
            Items.Add(
                49,
                new PidLidTimeZoneItem(
                    10 * 60,
                    new PidLidTimeZoneItemAdjustment(9, 4, 5, 2),
                    new PidLidTimeZoneItemAdjustment(5, 5, 1, 2)));
            Items.Add(50, new PidLidTimeZoneItem(10 * 60));
            Items.Add(
                51,
                new PidLidTimeZoneItem(
                    9 * 60,
                    new PidLidTimeZoneItemAdjustment(10, 0, 5, 1),
                    new PidLidTimeZoneItemAdjustment(3, 0, 5, 0)));
            Items.Add(
                52,
                new PidLidTimeZoneItem(
                    2 * 60,
                    new PidLidTimeZoneItemAdjustment(3, 0, 5, 2),
                    new PidLidTimeZoneItemAdjustment(8, 0, 5, 2)));
            Items.Add(
                53,
                new PidLidTimeZoneItem(
                    2 * 60,
                    new PidLidTimeZoneItemAdjustment(4, 0, 1, 3),
                    new PidLidTimeZoneItemAdjustment(10, 0, 5, 2)));
            Items.Add(
                54,
                new PidLidTimeZoneItem(
                    2 * 60 + 30,
                    new PidLidTimeZoneItemAdjustment(4, 0, 1, 3),
                    new PidLidTimeZoneItemAdjustment(10, 0, 5, 2)));
            Items.Add(
                55,
                new PidLidTimeZoneItem(
                    2 * 60,
                    new PidLidTimeZoneItemAdjustment(4, 0, 1, 3),
                    new PidLidTimeZoneItemAdjustment(10, 0, 1, 2)));
            Items.Add(
                56,
                new PidLidTimeZoneItem(
                    16 * 60,
                    new PidLidTimeZoneItemAdjustment(3, 6, 2, 23),
                    new PidLidTimeZoneItemAdjustment(10, 6, 2, 23)));
            Items.Add(
                57,
                new PidLidTimeZoneItem(
                    4 * 60,
                    new PidLidTimeZoneItemAdjustment(3, 0, 5, 3),
                    new PidLidTimeZoneItemAdjustment(10, 0, 5, 2)));
            Items.Add(
                58,
                new PidLidTimeZoneItem(
                    19 * 60,
                    new PidLidTimeZoneItemAdjustment(10, 0, 5, 2),
                    new PidLidTimeZoneItemAdjustment(4, 0, 1, 2)));
            Items.Add(
                59,
                new PidLidTimeZoneItem(
                    20 * 60,
                    new PidLidTimeZoneItemAdjustment(10, 0, 5, 2),
                    new PidLidTimeZoneItemAdjustment(4, 0, 1, 2)));
        }

        /// <summary>
        /// Gets or sets the items value.
        /// </summary>
        public Dictionary<int,PidLidTimeZoneItem> Items { get; private set; } 
    }
}
