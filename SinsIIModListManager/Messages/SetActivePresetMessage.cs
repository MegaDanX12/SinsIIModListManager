namespace SinsIIModListManager.Messages
{
    /// <summary>
    /// Message to set a selected item on a list.
    /// </summary>
    public class SetActivePresetMessage
    {
        /// <summary>
        /// Index to select.
        /// </summary>
        public int Index { get; }

        /// <summary>
        /// Initializes a new instance of <see cref="SetActivePresetMessage"/>.
        /// </summary>
        /// <param name="index">Index to select.</param>
        public SetActivePresetMessage(int index = -1)
        {
            Index = index;
        }
    }
}