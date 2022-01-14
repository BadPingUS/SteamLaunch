namespace SteamLaunch.Models
{
    using Newtonsoft.Json;

    public class ConfigSteamApp
    {
        [JsonProperty("appid")]
        public string AppId { get; set; }

        [JsonProperty("appname")]
        public string AppName { get; set; }
    }
}
