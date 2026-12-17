namespace SinsIIModListManager.Messages
{
    /// <summary>
    /// Message to reset search text.
    /// </summary>
    public class ResetSearchMessage
    {
        /// <summary>
        /// Which text to reset.
        /// </summary>
        public Utils.Source Target { get; }

        /// <summary>
        /// Initializes a new instance of <see cref="ResetSearchMessage"/>.
        /// </summary>
        /// <param name="target">Which text to reset.</param>
        public ResetSearchMessage(Utils.Source target)
        {
            Target = target;
        }
    }
}