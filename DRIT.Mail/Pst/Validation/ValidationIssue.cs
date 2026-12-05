namespace DRIT.Mail.Pst.Validation
{
    using System;

    /// <summary>
    ///     Represents a single validation issue found while reading or validating a PST file.
    /// </summary>
    /// <remarks>
    ///     Issues are collected into <see cref="ValidationResults"/> rather than thrown as
    ///     exceptions, so that a full corruption report can be assembled in a single read pass.
    ///     Each issue records the layer, component, and optional file offset / node ID where
    ///     the problem was detected, enabling both user-facing reports and future repair logic.
    /// </remarks>
    public class ValidationIssue
    {
        /// <summary>
        ///     Initializes a new instance of <see cref="ValidationIssue"/>.
        /// </summary>
        public ValidationIssue()
        {
        }

        /// <summary>
        ///     Initializes a new instance of <see cref="ValidationIssue"/> with the specified
        ///     severity, layer, component, and message.
        /// </summary>
        /// <param name="severity">The severity of the issue.</param>
        /// <param name="layer">The PST layer where the issue was detected (e.g. "NDB", "LTP", "PhysicalLayout").</param>
        /// <param name="component">The specific component that detected the issue (e.g. "HeapOnNodeBlock", "BTreeOnHeap").</param>
        /// <param name="message">A human-readable description of the issue.</param>
        public ValidationIssue(ValidationSeverity severity, string layer, string component, string message)
        {
            Severity = severity;
            Layer = layer;
            Component = component;
            Message = message;
        }

        /// <summary>
        ///     Gets or sets the severity of this issue.
        /// </summary>
        public ValidationSeverity Severity { get; set; }

        /// <summary>
        ///     Gets or sets the PST layer where the issue was detected.
        ///     Common values: "NDB", "LTP", "PhysicalLayout", "MessagingLayer", "Folders", "TNEF".
        /// </summary>
        public string Layer { get; set; }

        /// <summary>
        ///     Gets or sets the specific component that detected the issue.
        ///     Example: "HeapOnNodeBlock", "BTreeOnHeapReaderWriter", "CrcValidator".
        /// </summary>
        public string Component { get; set; }

        /// <summary>
        ///     Gets or sets a human-readable description of the issue.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        ///     Gets or sets the byte offset in the PST file where the issue was detected,
        ///     if known. <see langword="null"/> when the offset is not applicable or unknown.
        /// </summary>
        public long? Offset { get; set; }

        /// <summary>
        ///     Gets or sets the node or block identifier (NID or BID) associated with the issue,
        ///     if known. <see langword="null"/> when no identifier is applicable.
        /// </summary>
        public long? NodeId { get; set; }

/// <summary>
    ///     Gets or sets the exception that triggered this issue, if the issue was
    ///     created from a caught exception. <see langword="null"/> when no exception is involved.
    /// </summary>
    public Exception Exception { get; set; }

    /// <summary>
    ///     Gets or sets a repair action that can fix this issue, if one is available.
    /// <see langword="null"/> when no repair is possible.
    /// </summary>
    /// <remarks>
    ///     Repair actions are populated by read-path code that detects a specific
    ///     corruption and knows how to fix it (e.g. recomputing a bad <c>ibHnpm</c>
    ///     from the actual allocation table). The <see cref="PstRepair"/> class
    ///     iterates all issues with a non-null <see cref="RepairAction"/> and applies
    ///     them.
    /// </remarks>
    public Action<ValidationIssue> RepairAction { get; set; }

    /// <summary>
    ///     Gets a value indicating whether this issue has an associated repair action.
    /// </summary>
    public bool IsRepairable
    {
        get { return RepairAction != null; }
    }

        /// <summary>
        ///     Returns a string representation of this issue, including severity, layer,
        ///     component, and message.
        /// </summary>
        public override string ToString()
        {
            var nodeIdPart = NodeId.HasValue
                ? string.Format(" NID:0x{0:X}", NodeId.Value)
                : "";
            var offsetPart = Offset.HasValue
                ? string.Format(" @0x{0:X}", Offset.Value)
                : "";
            return string.Format("[{0}] {1}/{2}: {3}{4}{5}",
                Severity, Layer, Component, Message, offsetPart, nodeIdPart);
        }
    }
}
