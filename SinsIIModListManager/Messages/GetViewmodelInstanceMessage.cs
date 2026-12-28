using CommunityToolkit.Mvvm.Messaging.Messages;
using SinsIIModListManager.ViewModels;

namespace SinsIIModListManager.Messages
{
    /// <summary>
    /// Message to retrieve the instance of the viewmodel who receives it.
    /// </summary>
    public class GetViewmodelInstanceMessage : RequestMessage<ViewmodelBase>
    {
        /// <summary>
        /// Type of requested viewmodel.
        /// </summary>
        public Type ViewmodelType { get; }

        /// <summary>
        /// Initializes a new instance of <see cref="GetViewmodelInstanceMessage"/>.
        /// </summary>
        /// <param name="viewmodelType">Type of requested viewmodel.</param>
        public GetViewmodelInstanceMessage(Type viewmodelType)
        {
            ViewmodelType = viewmodelType;
        }
    }
}