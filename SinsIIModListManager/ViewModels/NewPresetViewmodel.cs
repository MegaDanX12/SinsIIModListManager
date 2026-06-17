using SinsIIModListManager.Commands;
using SinsIIModListManager.Models;

namespace SinsIIModListManager.ViewModels
{
    /// <summary>
    /// Viewmodel for new preset window.
    /// </summary>
    public class NewPresetViewmodel
    {
        /// <summary>
        /// New preset.
        /// </summary>
        internal ModPreset? NewPreset { get; set; }

        /// <summary>
        /// New preset name.
        /// </summary>
        public string? NewPresetName { get; set; }

        /// <summary>
        /// Command to confirm the creation of a new preset.
        /// </summary>
        public NewPresetConfirmCommand NewPresetConfirmCommand { get; }

        /// <summary>
        /// Initializes a new instance of <see cref="NewPresetViewmodel"/>.
        /// </summary>
        public NewPresetViewmodel()
        {
            NewPresetConfirmCommand = new(this);
        }
    }
}