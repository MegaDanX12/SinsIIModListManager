namespace SinsIIModListManager.AppSettings
{
    /// <summary>
    /// Mod.io API settings.
    /// </summary>
    public class ModIoSettings
    {
        /// <summary>
        /// Mod.io API key.
        /// </summary>
        public string? ApiKey { get; set; } = string.Empty;

        /// <summary>
        /// Mod.io API address.
        /// </summary>
        public string? ApiAddress { get; set; } = string.Empty;

        /// <summary>
        /// Initialies a new instance of <see cref="ModIoSettings"/>.
        /// </summary>
        public ModIoSettings() { }

        /// <summary>
        /// Initializes a new instance of <see cref="ModIoSettings"/>.
        /// </summary>
        /// <param name="apiKey">Mod.io API key.</param>
        /// <param name="apiAddress">Mod.io API address.</param>
        public ModIoSettings(string apiKey, string apiAddress)
        {
            ApiKey = apiKey;
            ApiAddress = apiAddress;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="ModIoSettings"/>.
        /// </summary>
        /// <param name="other">Other instance of <see cref="ModIoSettings"/>.</param>
        public ModIoSettings(ModIoSettings other)
        {
            ApiKey = other.ApiKey;
            ApiAddress = other.ApiAddress;
        }
    }
}