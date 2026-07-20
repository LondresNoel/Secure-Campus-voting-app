using System;
using System.Diagnostics;
using System.IO;
using MySql.Data.MySqlClient;
using SecureCampusVoting.Database;

namespace SecureCampusVoting.Helpers
{
    public static class DatabaseBackupHelper
    {
        private const string DatabaseName = "secure_campus_voting";
        private const string DatabaseUser = "campus_user";
        private const string DatabasePassword = "campus123";
        private const string DatabasePort = "3306";

        public static string GetDefaultBackupFileName()
        {
            return "secure_campus_voting_backup_" +
                   DateTime.Now.ToString("yyyyMMdd_HHmmss") +
                   ".sql";
        }

        public static void BackupDatabase(string outputFilePath)
        {
            if (string.IsNullOrWhiteSpace(outputFilePath))
            {
                throw new Exception("Backup file path is empty.");
            }

            string mysqldumpPath = FindMysqldumpPath();

            if (string.IsNullOrWhiteSpace(mysqldumpPath))
            {
                throw new Exception(
                    "mysqldump.exe was not found.\n\n" +
                    "Please make sure XAMPP is installed.\n\n" +
                    "Expected path:\n" +
                    @"C:\xampp\mysql\bin\mysqldump.exe"
                );
            }

            string outputFolder = Path.GetDirectoryName(outputFilePath);

            if (!Directory.Exists(outputFolder))
            {
                Directory.CreateDirectory(outputFolder);
            }

            string arguments =
                "--host=" + DbConnection.ServerIp + " " +
                "--port=" + DatabasePort + " " +
                "--user=" + DatabaseUser + " " +
                "--password=" + DatabasePassword + " " +
                "--routines " +
                "--events " +
                "--single-transaction " +
                "--databases " + DatabaseName + " " +
                "--result-file=\"" + outputFilePath + "\"";

            ProcessStartInfo startInfo = new ProcessStartInfo();
            startInfo.FileName = mysqldumpPath;
            startInfo.Arguments = arguments;
            startInfo.UseShellExecute = false;
            startInfo.RedirectStandardError = true;
            startInfo.RedirectStandardOutput = true;
            startInfo.CreateNoWindow = true;

            using (Process process = new Process())
            {
                process.StartInfo = startInfo;
                process.Start();

                string errorOutput = process.StandardError.ReadToEnd();
                process.WaitForExit();

                if (process.ExitCode != 0)
                {
                    throw new Exception(
                        "Database backup failed.\n\n" +
                        "Error:\n" + errorOutput
                    );
                }
            }

            if (!File.Exists(outputFilePath))
            {
                throw new Exception("Backup failed because the SQL file was not created.");
            }

            FileInfo backupFile = new FileInfo(outputFilePath);

            if (backupFile.Length <= 0)
            {
                throw new Exception("Backup failed because the SQL file is empty.");
            }

            InsertAuditLog("DATABASE_BACKUP_CREATED: " + outputFilePath);
        }

        private static string FindMysqldumpPath()
        {
            string[] possiblePaths =
            {
                @"C:\xampp\mysql\bin\mysqldump.exe",
                @"C:\Program Files\MySQL\MySQL Server 8.0\bin\mysqldump.exe",
                @"C:\Program Files\MySQL\MySQL Server 5.7\bin\mysqldump.exe",
                @"C:\Program Files (x86)\MySQL\MySQL Server 8.0\bin\mysqldump.exe",
                @"C:\Program Files (x86)\MySQL\MySQL Server 5.7\bin\mysqldump.exe"
            };

            foreach (string path in possiblePaths)
            {
                if (File.Exists(path))
                {
                    return path;
                }
            }

            return "";
        }

        private static void InsertAuditLog(string action)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string query = "INSERT INTO audit_logs (action) VALUES (@action)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@action", action);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                // Do not block backup if audit logging fails.
            }
        }
    }
}