using SinsIIModListManager.Models;

namespace SinsIIModListManager.Messages
{
    /// <summary>
    /// Message to scroll a list.
    /// </summary>
    public class ListScrollActionMessage
    {
        /// <summary>
        /// List to scroll.
        /// </summary>
        public Utils.MoveTarget Target { get; }

        /// <summary>
        /// Mod on which to focus on.
        /// </summary>
        public ModData Mod { get; }

        /// <summary>
        /// Initializes a new instance of <see cref="ListScrollActionMessage"/>.
        /// </summary>
        /// <param name="target">List to scroll.</param>
        /// <param name="mod">Mod on which to focus on.</param>
        public ListScrollActionMessage(Utils.MoveTarget target, ModData mod) 
        {
            Target = target;
            Mod = mod;
        }
    }
}