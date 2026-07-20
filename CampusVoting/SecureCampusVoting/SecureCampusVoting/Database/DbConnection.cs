using System;
using System.IO;

namespace SecureCampusVoting.Database
{
    public static class DbConnection
    {
        private static readonly string ConfigFolder =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SecureCampusVoting");

        private static readonly string ConfigFile =
            Path.Combine(ConfigFolder, "server_config.txt");

        public static string ServerIp
        {
            get
            {
                try
                {
                    if (!Directory.Exists(ConfigFolder))
                    {
                        Directory.CreateDirectory(ConfigFolder);
                    }

                    if (!File.Exists(ConfigFile))
                    {
                        File.WriteAllText(ConfigFile, "localhost");
                        return "localhost";
                    }

                    string savedIp = File.ReadAllText(ConfigFile).Trim();

                    if (string.IsNullOrWhiteSpace(savedIp))
                    {
                        return "localhost";
                    }

                    return savedIp;
                }
                catch
                {
                    return "localhost";
                }
            }
        }

        public static string ConnectionString
        {
            get
            {
                return
                    "server=" + ServerIp + ";" +
                    "port=3306;" +
                    "database=secure_campus_voting;" +
                    "uid=campus_user;" +
                    "pwd=campus123;" +
                    "SslMode=Disabled;";
            }
        }

        public static void SaveServerIp(string serverIp)
        {
            if (!Directory.Exists(ConfigFolder))
            {
                Directory.CreateDirectory(ConfigFolder);
            }

            File.WriteAllText(ConfigFile, serverIp.Trim());
        }
    }
}