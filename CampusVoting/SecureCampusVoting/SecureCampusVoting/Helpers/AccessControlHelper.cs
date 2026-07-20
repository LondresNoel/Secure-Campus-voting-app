using System;
using MySql.Data.MySqlClient;
using SecureCampusVoting.Database;

namespace SecureCampusVoting.Helpers
{
    public static class AccessControlHelper
    {
        public static bool CanAccess(string roleName, string featureKey)
        {
            if (string.IsNullOrWhiteSpace(roleName) || string.IsNullOrWhiteSpace(featureKey))
            {
                return false;
            }

            // Safety rule: never lock Super Admin out of these important controls.
            if (roleName == "SuperAdmin" &&
                (featureKey == "ROLE_ACCESS" || featureKey == "MANAGE_ADMINS"))
            {
                return true;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT can_access
                        FROM role_permissions
                        WHERE role_name = @roleName
                        AND feature_key = @featureKey
                        LIMIT 1";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@roleName", roleName);
                        cmd.Parameters.AddWithValue("@featureKey", featureKey);

                        object result = cmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            return false;
                        }

                        return Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        public static void SetPermission(string roleName, string featureKey, bool canAccess)
        {
            using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
            {
                conn.Open();

                string query = @"
                    INSERT INTO role_permissions
                    (role_name, feature_key, can_access, created_at, updated_at)
                    VALUES
                    (@roleName, @featureKey, @canAccess, NOW(), NOW())
                    ON DUPLICATE KEY UPDATE
                    can_access = @canAccess,
                    updated_at = NOW()";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@roleName", roleName);
                    cmd.Parameters.AddWithValue("@featureKey", featureKey);
                    cmd.Parameters.AddWithValue("@canAccess", canAccess ? 1 : 0);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void InsertAuditLog(string action)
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
                // Do not block permission saving if audit logging fails.
            }
        }
    }
}