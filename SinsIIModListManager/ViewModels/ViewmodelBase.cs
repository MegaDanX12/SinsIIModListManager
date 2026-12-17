using CommunityToolkit.Mvvm.Messaging;

namespace SinsIIModListManager.ViewModels
{
    /// <summary>
    /// Base class for viewmodels.
    /// </summary>
    public abstract class ViewmodelBase
    {
        /// <summary>
        /// Allows comunication between a viewmodel and its window.
        /// </summary>
        public WeakReferenceMessenger Messenger { get; }

        /// <summary>
        /// Initializes a new instance of <see cref="ViewmodelBase"/>.
        /// </summary>
        protected ViewmodelBase()
        {
            Messenger = new();
        }
    }
}