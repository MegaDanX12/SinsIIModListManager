using CommunityToolkit.Mvvm.Messaging.Messages;
using SinsIIModListManager.MessageResults;

namespace SinsIIModListManager.Messages
{
    /// <summary>
    /// Message to open a new window.
    /// </summary>
    public class OpenWindowMessage : RequestMessage<OpenWindowResult>
    {
        /// <summary>
        /// Type of window to open.
        /// </summary>
        public Type WindowType { get; }

        /// <summary>
        /// Viewmodel.
        /// </summary>
        public object? Viewmodel { get; }

        /// <summary>
        /// Initializes a new instance of <see cref="OpenWindowMessage"/>.
        /// </summary>
        /// <param name="windowType">Type of window to open.</param>
        /// <param name="viewmodel">Viewmodel.</param>
        public OpenWindowMessage(Type windowType, object? viewmodel = null)
        {
            WindowType = windowType;
            Viewmodel = viewmodel;
        }
    }
}