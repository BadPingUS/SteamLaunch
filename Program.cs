namespace SteamLaunch
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;

    using Gameloop.Vdf;
    using Gameloop.Vdf.JsonConverter;

    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    using SteamLaunch.Helpers;
    using SteamLaunch.Models;

    internal static class Program
    {
        /// <summary>
        /// Defines the entry point of the application.
        /// </summary>
        /// <param name="InArgs">The arguments.</param>
        private static async Task Main(string[] InArgs)
        {
            var ConfigFilePath = (string) null;

            // 
            // Did the user pass a config file path ?
            // 
            
            if (InArgs.Length > 0)
                ConfigFilePath = InArgs[0];
            else
                ConfigFilePath = Path.Combine(Directory.GetCurrentDirectory(), "config.json");

            // 
            // Does the config file exist ?
            // 
            
            if (!File.Exists(ConfigFilePath))
            {
                Console.WriteLine("[*] The config file does not exist.");
                await Task.Delay(1000);
                return;
            }

            // 
            // Read the config file.
            // 

            var ConfigFileContent = (string) null;
            try { ConfigFileContent = await File.ReadAllTextAsync(ConfigFilePath); } catch { }

            if (ConfigFileContent == null)
            {
                Console.WriteLine("[*] The config file is unavailable.");
                await Task.Delay(1000);
                return;
            }

            // 
            // Parse the config file.
            // 

            var ConfigJson = (Config) null;
            try { ConfigJson = JsonConvert.DeserializeObject<Config>(ConfigFileContent); } catch { }

            if (ConfigJson == null)
            {
                Console.WriteLine("[*] The config file is malformatted.");
                await Task.Delay(1000);
                return;
            }

            // 
            // Check if the game is installed.
            // 
            
            if (!SteamUtils.IsGameInstalled(ConfigJson.SteamApp.AppName))
            {
                Console.WriteLine("[*] The game is not installed on this computer.");
                await Task.Delay(1000);
                return;
            }

            // 
            // Attempt to launch the game.
            // 

            await LaunchGameAsync(ConfigJson);
        }

        /// <summary>
        /// Launches the game.
        /// </summary>
        /// <param name="InConfig">The configuration.</param>
        /// <exception cref="System.IO.FileNotFoundException">loginusers.vdf don't exist.</exception>
        private static async Task LaunchGameAsync(Config InConfig)
        {
            // 
            // Check if the 'loginusers.vdf' file exists.
            // 

            var LoginUsersFilePath = Path.Combine(SteamUtils.GetConfigPath(), "loginusers.vdf");

            if (!File.Exists(LoginUsersFilePath))
            {
                Console.WriteLine("[*] The 'loginusers.vdf' does not exist.");
                await Task.Delay(1000);
                return;
            }
            
            // 
            // Read the 'loginusers.vdf' file.
            // 
                
            var LoginUsersFileContent = (string) null;
            try { LoginUsersFileContent = await File.ReadAllTextAsync(LoginUsersFilePath); } catch { }

            if (LoginUsersFileContent == null)
            {
                Console.WriteLine("[*] The 'loginusers.vdf' file is unvailable.");
                await Task.Delay(1000);
                return;
            }

            // 
            // Parse the 'loginusers.vdf' file.
            // 
            
            var LoginUsersJson = VdfConvert.Deserialize(LoginUsersFileContent).ToJson();
            var LoginUsers = LoginUsersJson.Value;

            if (LoginUsers.HasValues == false)
            {
                Console.WriteLine("[*] The 'loginusers.vdf' file does not contain any entries.");
                await Task.Delay(1000);
                return;
            }

            // 
            // Retrieve the most recent steam login used on this computer.
            // 

            var MostRecentUser = LoginUsers.Values().FirstOrDefault(User => User.Value<int>("MostRecent") != 0);

            if (MostRecentUser == null)
            {
                Console.WriteLine("[*] The 'loginusers.vdf' file does not contain any user login marked as 'most recent'.");
                await Task.Delay(1000);
                return;
            }

            // 
            // Check if the game's executable file exists.
            // 

            var GameFilePath = Path.Combine(SteamUtils.GetGamePath(InConfig.SteamApp.AppName), InConfig.Path);

            if (!File.Exists(GameFilePath))
            {
                Console.WriteLine("[*] The game's executable file does not exist.");
                await Task.Delay(1000);
                return;
            }

            // 
            // Prepare to launch the game.
            // 

            var GameEnv = new ProcessStartInfo(GameFilePath, arguments: InConfig.Parameters?.Length == 0 ? string.Empty : string.Join(' ', InConfig.Parameters)) { UseShellExecute = false };
            GameEnv.EnvironmentVariables.Add("STEAMID",              MostRecentUser.Parent.ToObject<JProperty>().Name);
            GameEnv.EnvironmentVariables.Add("SteamPath",            SteamUtils.GetSteamPath());
            GameEnv.EnvironmentVariables.Add("SteamUser",            MostRecentUser.Value<string>("AccountName"));
            GameEnv.EnvironmentVariables.Add("SteamAppUser",         MostRecentUser.Value<string>("AccountName"));
            GameEnv.EnvironmentVariables.Add("SteamGameId",          InConfig.SteamApp.AppId);
            GameEnv.EnvironmentVariables.Add("SteamAppId",           InConfig.SteamApp.AppId);
            GameEnv.EnvironmentVariables.Add("SteamControllerAppId", InConfig.SteamApp.AppId);

            GameEnv.EnvironmentVariables.Add("ENABLE_VK_LAYER_VALVE_steam_overlay_1", "1");
            GameEnv.EnvironmentVariables.Add("SDL_GAMECONTROLLER_ALLOW_STEAM_VIRTUAL_GAMEPAD", "1");
            GameEnv.EnvironmentVariables.Add("EnableConfiguratorSupport", "0");

            GameEnv.EnvironmentVariables.Add("SteamStreamingHardwareEncodingNVIDIA", "1");
            GameEnv.EnvironmentVariables.Add("SteamStreamingHardwareEncodingAMD", "1");
            GameEnv.EnvironmentVariables.Add("SteamStreamingHardwareEncodingIntel", "1");

            // 
            // Launch the game.
            // 

            var GameProcess = (Process) null;
            try { GameProcess = Process.Start(GameEnv); } catch { }

            if (GameProcess == null)
            {
                Console.WriteLine("[*] The game failed to launch.");
                await Task.Delay(1000);
                return;
            }

            // 
            // Wait a maximum of 1 second, for the game to open.
            // 

            GameProcess.WaitForInputIdle(1000);
        }
    }
}
