using CommunityToolkit.Mvvm.Messaging.Messages;
using SinsIIModListManager.MessageResults;

namespace SinsIIModListManager.Messages
{
    /// <summary>
    /// Message that allows to retrieve the current index of a list.
    /// </summary>
    public class CurrentSelectionMessage : RequestMessage<CurrentSelectionResult>
    {
        /// <summary>
        /// Where to retrieve the index.
        /// </summary>
        public Utils.Source Source { get; }

        /// <summary>
        /// Type of selection (index or item list).
        /// </summary>
        public Utils.SelectionDataType Type { get; }

        /// <summary>
        /// Initializes a new instance of <see cref="CurrentSelectionMessage"/>.
        /// </summary>
        /// <param name="source">Where to retrieve the index.</param>
        /// <param name="type">Type of selection (index or item list).</param>
        public CurrentSelectionMessage(Utils.Source source, Utils.SelectionDataType type)
        {
            Source = source;
            Type = type;
        }
    }
}