using SinsIIModListManager.Messages;
using System.Windows;

namespace SinsIIModListManager.MessageResults
{
    /// <summary>
    /// Result of an <see cref="OpenWindowMessage"/>.
    /// </summary>
    public class OpenWindowResult
    {
        /// <summary>
        /// Result of <see cref="Window.ShowDialog"/>.
        /// </summary>
        public bool? Result { get; }

        /// <summary>
        /// Window viewmodel.
        /// </summary>
        public object Viewmodel { get; }

        /// <summary>
        /// Initializes a new instance of <see cref="OpenWindowResult"/>.
        /// </summary>
        /// <param name="result">Result of <see cref="Window.ShowDialog"/>.</param>
        /// <param name="viewmodel">Window viewmodel.</param>
        public OpenWindowResult(bool? result, object viewmodel)
        {
            Result = result;
            Viewmodel = viewmodel;
        }
    }
}