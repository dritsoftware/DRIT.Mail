namespace DRIT.Mail.Pst.LTPLayer.HeapOnNode
{
    internal class HeapOnNodeDifferences
    {
        /// <summary>
        ///     Gets property definitions present only in the A set.
        /// </summary>
        public HeapIDValuePair[] OnlyInA { get; set; }

        /// <summary>
        ///     Gets property definitions present only in the B set.
        /// </summary>
        public HeapIDValuePair[] OnlyInB { get; set; }

        /// <summary>
        ///     Gets property definitions present both in A and B sets.
        /// </summary>
        public HeapIDValuePair[] Same { get; set; }

        public HeapIDValueDifference[] Different { get; set; }
    }
}
