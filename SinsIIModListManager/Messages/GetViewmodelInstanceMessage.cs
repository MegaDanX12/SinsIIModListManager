using CommunityToolkit.Mvvm.Messaging.Messages;
using SinsIIModListManager.ViewModels;

namespace SinsIIModListManager.Messages
{
    /// <summary>
    /// Message to retrieve the instance of the viewmodel who receives it.
    /// </summary>
    public class GetViewmodelInstanceMessage : RequestMessage<ViewmodelBase>
    {
    }
}