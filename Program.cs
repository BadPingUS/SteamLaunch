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

    using Newtonsoft.Json.Linq;

    using SteamLaunch.Helpers;

    internal static class Program
    {
        /// <summary>
        /// Gets the default launch parameters.
        /// </summary>
        public static string[] Parameters
        {
            get
            {
                // return new string[] { "-steam_login_pub" };
                //return new string[] { "RogueCompany", "-oss=steam", "-hirezenv=RETAIL", "-homedir=RogueCompany" };
                return new string[] { "-HitchFpsPercentage=20", "-CrashSendLog", "-XeVersion=0.1.0.0", "-LobbyUrl=https://prod-live-front.playbattlegrounds.com/index.html", "-XeAlways", "-EnableScreenshotWhenCrash", "-UserBE", "-Xe", "-WatchDogPort=62044" };
            }
        }

        /// <summary>
        /// Defines the entry point of the application.
        /// </summary>
        /// <param name="InArgs">The arguments.</param>
        private static async Task Main(string[] InArgs)
        {
            // var GameName = "New World";
            // var GameAppId = "1063730";
            // var GameName = "New World Public Test Realm";
            // var GameAppId = "1205550";
            // var GameName = "Lost Ark Beta Playtest";
            // var GameAppId = "1793660";
            //var GameName = "Rogue Company";
            //var GameAppId = "872200";
            var GameName = "PUBG";
            var GameAppId = "578080";

            if (SteamUtils.IsGameInstalled(GameName))
            {
                var ConfigPath = Path.Combine(SteamUtils.GetConfigPath(), "loginusers.vdf");
                var ConfigFile = new FileInfo(ConfigPath);

                if (ConfigFile.Exists == false)
                {
                    throw new FileNotFoundException("loginusers.vdf don't exist.");
                }

                var ConfigValue = File.ReadAllText(ConfigFile.FullName);
                var ConfigUsers = VdfConvert.Deserialize(ConfigValue).ToJson();
                var Users = ConfigUsers.Value;

                if (Users.HasValues == false)
                {
                    Console.WriteLine("[*] Unable to find any saved steam users.");
                    return;
                }

                var MostRecent    = Users.Values().FirstOrDefault(User => User.Value<int>("MostRecent") != 0);

                if (MostRecent == null)
                {
                    Console.WriteLine("[*] Unable to find the most recently logged in steam user.");
                    return;
                }

                var CurrentUser   = new Dictionary<string, object>
                {
                    {
                      "STEAMID", MostRecent.Parent.ToObject<JProperty>().Name
                    },
                    {
                      "SteamUser", MostRecent.Value<string>("AccountName")
                    },
                    {
                      "SteamAppUser", MostRecent.Value<string>("AccountName")
                    },
                    {
                      "SteamAppId", GameAppId
                    },
                    {
                      "SteamPath", SteamUtils.GetSteamPath()
                    }
                };

                // ..

                // var ExecutablePath = Path.Combine(SteamUtils.GetGamePath(GameName), @"Binaries\Win64\LOSTARK.exe");
                // var ExecutablePath = Path.Combine(SteamUtils.GetGamePath(GameName), @"Bin64\NewWorld.exe");
                // var ExecutablePath = Path.Combine(SteamUtils.GetGamePath(GameName), @"RogueCompany\Binaries\Win64\RogueCompany.exe");
                var ExecutablePath = Path.Combine(SteamUtils.GetGamePath(GameName), @"TslGame\Binaries\Win64\TslGame.exe");
                var ExecutableFile = new FileInfo(ExecutablePath);

                // ..

                Console.WriteLine("ExecutablePath : " + ExecutablePath);

                // ..

                if (ExecutableFile.Exists)
                {
                    var LaunchArgs = (string[]) null;

                    if (InArgs.Length == 0)
                    {
                        LaunchArgs = Parameters;
                    }
                    else
                    {
                        LaunchArgs = new string[Parameters.Length + InArgs.Length];

                        // ..

                        Array.Copy(Parameters, 0, LaunchArgs, 0, Parameters.Length);
                        Array.Copy(InArgs, 0, LaunchArgs, Parameters.Length, InArgs.Length);
                    }

                    var Executable = new ProcessStartInfo(ExecutablePath, arguments: string.Join(" ", LaunchArgs))
                    {
                        UseShellExecute = false
                    };

                    // Steam

                    Executable.EnvironmentVariables.Add("STEAMID",              (string) CurrentUser["STEAMID"]);
                    Executable.EnvironmentVariables.Add("SteamPath",            (string) CurrentUser["SteamPath"]);
                    Executable.EnvironmentVariables.Add("SteamUser",            (string) CurrentUser["SteamUser"]);
                    Executable.EnvironmentVariables.Add("SteamAppUser",         (string) CurrentUser["SteamAppUser"]);
                    Executable.EnvironmentVariables.Add("SteamGameId",          (string) CurrentUser["SteamAppId"]);
                    Executable.EnvironmentVariables.Add("SteamAppId",           (string) CurrentUser["SteamAppId"]);
                    Executable.EnvironmentVariables.Add("SteamControllerAppId", (string) CurrentUser["SteamAppId"]);

                    // Extras

                    Executable.EnvironmentVariables.Add("ENABLE_VK_LAYER_VALVE_steam_overlay_1", "1");
                    Executable.EnvironmentVariables.Add("SDL_GAMECONTROLLER_ALLOW_STEAM_VIRTUAL_GAMEPAD", "1");
                    Executable.EnvironmentVariables.Add("EnableConfiguratorSupport", "0");

                    // Streaming

                    Executable.EnvironmentVariables.Add("SteamStreamingHardwareEncodingNVIDIA", "1");
                    Executable.EnvironmentVariables.Add("SteamStreamingHardwareEncodingAMD", "1");
                    Executable.EnvironmentVariables.Add("SteamStreamingHardwareEncodingIntel", "1");

                    // Start the process..

                    var Processus = Process.Start(Executable);

                    if (Processus != null)
                    {
                        var Handle = Processus.Handle;
                        var SafeHandle = Processus.SafeHandle;
                        var ProcId = Processus.Id;

                        Processus.WaitForInputIdle(500);
                        return;
                    }
                    else
                    {
                        Console.WriteLine("[*] The game failed to start.");
                    }
                }
                else
                {
                    Console.WriteLine("[*] The game is corrupted.");
                }
            }
            else
            {
                Console.WriteLine("[*] The game is not installed.");
            }

            Console.ReadKey(true);
        }
    }
}
