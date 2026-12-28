using CommunityToolkit.Mvvm.Messaging.Messages;
using SinsIIModListManager.Models;

namespace SinsIIModListManager.Messages
{
    /// <summary>
    /// Message to retrieve an instance of <see cref="ModData"/> associated with a mod.
    /// </summary>
    public class GetModMessage : RequestMessage<ModData>
    {
        /// <summary>
        /// Id of the mod.
        /// </summary>
        public int ModId { get; set; }

        /// <summary>
        /// Initializes a new instance of <see cref="GetModMessage"/>.
        /// </summary>
        /// <param name="modId">Id of the mod.</param>
        public GetModMessage(int modId)
        {
            ModId = modId;
        }
    }
}