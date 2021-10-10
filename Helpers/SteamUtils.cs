namespace ACore.Helpers.Utils
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;

    using Gameloop.Vdf;
    using Gameloop.Vdf.JsonConverter;
    using Gameloop.Vdf.Linq;

    using Newtonsoft.Json.Linq;

    public static class SteamUtils
    {
        /// <summary>
        /// Detects the steam path.
        /// </summary>
        public static string GetSteamPath()
        {
            string FilesPath = Environment.GetEnvironmentVariable(Environment.Is64BitOperatingSystem ? "ProgramFiles(x86)" : "ProgramFiles");

            if (Directory.Exists(FilesPath))
            {
                var ProgramFiles = Directory.GetDirectories(FilesPath);

                if (ProgramFiles.Contains("Steam", new PathEndingComparer()))
                {
                    var SteamPath = Path.Combine(FilesPath, "Steam");

                    if (string.IsNullOrEmpty(SteamPath) == false)
                    {
                        return SteamPath;
                    }
                }
            }

            return string.Empty;
        }

        /// <summary>
        /// Detects the steam apps path.
        /// </summary>
        public static string GetSteamAppsPath()
        {
            var SteamPath = GetSteamPath();

            if (string.IsNullOrEmpty(SteamPath) == false)
            {
                var SteamFiles = Directory.GetDirectories(SteamPath);

                if (SteamFiles.Contains("steamapps", new PathEndingComparer()))
                {
                    return Path.Combine(SteamPath, "steamapps");
                }
            }

            return string.Empty;
        }

        /// <summary>
        /// Detects the steam games library path.
        /// </summary>
        public static string GetLibraryPath()
        {
            var AppsPath = GetSteamAppsPath();

            if (string.IsNullOrEmpty(AppsPath) == false)
            {
                var AppsFiles = Directory.GetFiles(AppsPath);

                if (AppsFiles.Contains("libraryfolders.vdf", new PathEndingComparer()))
                {
                    return Path.Combine(AppsPath, "libraryfolders.vdf");
                }
            }

            return string.Empty;
        }

        /// <summary>
        /// Detects the steam config path.
        /// </summary>
        public static string GetConfigPath()
        {
            var SteamPath = GetSteamPath();

            if (string.IsNullOrEmpty(SteamPath) == false)
            {
                return Path.Combine(SteamPath, "config");
            }

            return string.Empty;
        }

        /// <summary>
        /// Gets the games folder path.
        /// </summary>
        public static IEnumerable<string> GetGamesFolderPaths()
        {
            string SteamPath = GetSteamAppsPath();
            string LibraryPath = GetLibraryPath();
            string LibraryFile = File.ReadAllText(LibraryPath);

            if (string.IsNullOrEmpty(LibraryFile) == false)
            {
                VProperty Library = VdfConvert.Deserialize(LibraryFile);
                JProperty Json = Library.ToJson();

                if (Json.Value["1"] != null)
                {
                    string GamesPath = Json.Value["1"].ToObject<string>();

                    if (string.IsNullOrEmpty(GamesPath) == false)
                    {
                        if (string.IsNullOrEmpty(GamesPath) == false)
                        {
                            string CommonPath = Path.Combine(GamesPath, "steamapps\\common\\");

                            if (string.IsNullOrEmpty(CommonPath) == false)
                            {
                                yield return CommonPath;
                            }
                        }
                    }
                }
            }

            yield return Path.Combine(SteamPath, "common");
        }

        /// <summary>
        /// Gets the installed games.
        /// </summary>
        public static IEnumerable<string> GetInstalledGames()
        {
            var GameFolders = GetGamesFolderPaths().ToList();

            if (GameFolders.Any())
            {
                foreach (var GameFolder in GameFolders)
                {
                    var Games = Directory.GetDirectories(GameFolder);

                    foreach (var Game in Games)
                    {
                        int LastSlash = Game.LastIndexOf('\\') + 1;

                        if (LastSlash != 0)
                        {
                            yield return Game.Substring(LastSlash, Game.Length - LastSlash);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Determines whether the specified game is installed.0
        /// </summary>
        /// <param name="GameName">Name of the game.</param>
        public static bool IsGameInstalled(string GameName)
        {
            return GetInstalledGames().Contains(GameName);
        }

        /// <summary>
        /// Gets the game path.
        /// </summary>
        /// <param name="GameName">Name of the game.</param>
        public static string GetGamePath(string GameName)
        {
            if (IsGameInstalled(GameName))
            {
                var GameFolders = GetGamesFolderPaths().ToList();

                if (GameFolders.Any())
                {
                    foreach (var GameFolder in GameFolders)
                    {
                        var Games = Directory.GetDirectories(GameFolder);

                        if (Games.Contains(GameName, new PathEndingComparer()))
                        {
                            return Path.Combine(GameFolder, GameName);
                        }
                    }
                }
            }

            return string.Empty;
        }
    }

    public class PathEndingComparer : IEqualityComparer<string>
    {
        /// <summary>
        /// Determines if one value is equal to another.
        /// </summary>
        /// <param name="Value1">The first value.</param>
        /// <param name="Value2">The second value.</param>
        public bool Equals(string Value1, string Value2)
        {
            if (Value1.EndsWith(Value2))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Returns a hash code for this instance.
        /// </summary>
        /// <param name="Object">The object.</param>
        /// <returns>
        /// A hash code for this instance, suitable for use in hashing algorithms and data structures like a hash table. 
        /// </returns>
        public int GetHashCode(string Object)
        {
            if (Object.Length > 0)
            {
                return 89 * Object[0] + Object.Length + Object[Object.Length - 1] + Object.Length;
            }

            return 0;
        }
    }
}