using CommunityToolkit.Mvvm.Messaging.Messages;

namespace SinsIIModListManager.Messages
{
    /// <summary>
    /// Message to retrieve the index of the current active tab.
    /// </summary>
    public class GetActiveTabMessage : RequestMessage<int>
    {
    }
}