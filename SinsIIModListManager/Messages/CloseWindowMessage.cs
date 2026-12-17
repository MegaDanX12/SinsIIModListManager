using System.Windows;

namespace SinsIIModListManager.Messages
{
    /// <summary>
    /// Message to close a window and set the <see cref="Window.DialogResult"/> property.
    /// </summary>
    public class CloseWindowMessage
    {
        /// <summary>
        /// Value of <see cref="Window.DialogResult"/> property.
        /// </summary>
        public bool Result { get; }

        /// <summary>
        /// Initializes a new instance of <see cref="CloseWindowMessage"/>.
        /// </summary>
        /// <param name="result">Value of <see cref="Window.DialogResult"/> property.</param>
        public CloseWindowMessage(bool result)
        {
            Result = result;
        }
    }
}