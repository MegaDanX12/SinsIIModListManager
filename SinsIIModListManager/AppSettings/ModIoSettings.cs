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
        public string? ApiKey { get; set; }

        /// <summary>
        /// Mod.io API address.
        /// </summary>
        public string? ApiAddress { get; set; }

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
    }
}