namespace DRIT.Mail.Msg.Office.Compound.Interop
{
    /// <summary>
    /// Feature flag for staged enablement of CompoundV2.
    /// When enabled, <see cref="CompoundFileFactoryAdapter"/> routes
    /// calls through the V2 engine instead of the legacy Compound implementation.
    /// </summary>
    internal static class CompoundFeatureFlag
    {
        /// <summary>
        /// Whether CompoundV2 is enabled for new file creation.
        /// </summary>
        internal static bool EnableV2ForCreate { get; set; } = false;

        /// <summary>
        /// Whether CompoundV2 is enabled for file loading (read).
        /// </summary>
        internal static bool EnableV2ForLoad { get; set; } = false;

        /// <summary>
        /// Whether CompoundV2 is enabled for save/update operations.
        /// </summary>
        internal static bool EnableV2ForSave { get; set; } = false;

        /// <summary>
        /// Enables all V2 operations (create, load, save).
        /// </summary>
        internal static void EnableAll()
        {
            EnableV2ForCreate = true;
            EnableV2ForLoad = true;
            EnableV2ForSave = true;
        }

        /// <summary>
        /// Disables all V2 operations, falling back to legacy engine.
        /// </summary>
        internal static void DisableAll()
        {
            EnableV2ForCreate = false;
            EnableV2ForLoad = false;
            EnableV2ForSave = false;
        }

        /// <summary>
        /// Resets all flags to their default (disabled) state.
        /// </summary>
        internal static void Reset()
        {
            DisableAll();
        }
    }
}
