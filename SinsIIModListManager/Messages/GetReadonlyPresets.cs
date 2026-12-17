using CommunityToolkit.Mvvm.Messaging.Messages;
using SinsIIModListManager.Models;
using System.Collections.ObjectModel;

namespace SinsIIModListManager.Messages
{
    /// <summary>
    /// Message to retrieve the list of presets as a <see cref="ReadOnlyCollection"/>.
    /// </summary>
    public class GetReadonlyPresets : RequestMessage<ReadOnlyCollection<ModPreset>>
    {
    }
}