using SinsIIModListManager.Messages;
using SinsIIModListManager.Models;

namespace SinsIIModListManager.MessageResults
{
    /// <summary>
    /// Result of <see cref="CurrentSelectionMessage"/>.
    /// </summary>
    public class CurrentSelectionResult
    {
        /// <summary>
        /// Index of current selection.
        /// </summary>
        public int CurrentSelectionIndex { get; }

        /// <summary>
        /// Count of currently selected items.
        /// </summary>
        public int CurrentSelectionCount { get; }

        /// <summary>
        /// Currently selected items.
        /// </summary>
        public List<ModData>? CurrentSelection { get; }

        /// <summary>
        /// Initializes an instance of <see cref="CurrentSelectionResult"/>.
        /// </summary>
        /// <param name="index">Index of current selection.</param>
        /// <param name="count">Count of current selection.</param>
        /// <param name="selection">Current selection.</param>

        public CurrentSelectionResult(int index, int count, List<ModData>? selection = null)
        {
            CurrentSelectionIndex = index;
            CurrentSelectionCount = count;
            CurrentSelection = selection;
        }
    }
}