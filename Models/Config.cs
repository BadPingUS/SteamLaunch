namespace SteamLaunch.Models
{
    using Newtonsoft.Json;

    public class Config
    {
        [JsonProperty("steam")]
        public ConfigSteamApp SteamApp { get; set; } = new ConfigSteamApp();

        [JsonProperty("path")]
        public string Path { get; set; }

        [JsonProperty("parameters")]
        public string[] Parameters { get; set; }
    }
}
