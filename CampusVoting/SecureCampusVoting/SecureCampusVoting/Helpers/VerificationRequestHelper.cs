using System;
using MySql.Data.MySqlClient;
using SecureCampusVoting.Database;

namespace SecureCampusVoting.Helpers
{
    public static class VerificationRequestHelper
    {
        public static void CreateEmailRequest(string studentId, string email, string purpose)
        {
            using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
            {
                conn.Open();

                string expireOldRequests = @"
                    UPDATE email_verification_requests
                    SET status = 'EXPIRED'
                    WHERE student_id = @studentId
                    AND email = @email
                    AND purpose = @purpose
                    AND status IN ('PENDING', 'SENT')";

                using (MySqlCommand expireCmd = new MySqlCommand(expireOldRequests, conn))
                {
                    expireCmd.Parameters.AddWithValue("@studentId", studentId);
                    expireCmd.Parameters.AddWithValue("@email", email);
                    expireCmd.Parameters.AddWithValue("@purpose", purpose);
                    expireCmd.ExecuteNonQuery();
                }

                string insertQuery = @"
                    INSERT INTO email_verification_requests
                    (student_id, email, purpose, status, created_at)
                    VALUES
                    (@studentId, @email, @purpose, 'PENDING', NOW())";

                using (MySqlCommand insertCmd = new MySqlCommand(insertQuery, conn))
                {
                    insertCmd.Parameters.AddWithValue("@studentId", studentId);
                    insertCmd.Parameters.AddWithValue("@email", email);
                    insertCmd.Parameters.AddWithValue("@purpose", purpose);
                    insertCmd.ExecuteNonQuery();
                }
            }
        }

        public static bool VerifyCode(string studentId, string email, string purpose, string code)
        {
            string codeHash = SecurityHelper.ComputeSha256Hash(code);

            using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
            {
                conn.Open();

                string checkQuery = @"
                    SELECT request_id
                    FROM email_verification_requests
                    WHERE student_id = @studentId
                    AND email = @email
                    AND purpose = @purpose
                    AND code_hash = @codeHash
                    AND status = 'SENT'
                    AND expires_at > NOW()
                    ORDER BY request_id DESC
                    LIMIT 1";

                int requestId = 0;

                using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@studentId", studentId);
                    checkCmd.Parameters.AddWithValue("@email", email);
                    checkCmd.Parameters.AddWithValue("@purpose", purpose);
                    checkCmd.Parameters.AddWithValue("@codeHash", codeHash);

                    object result = checkCmd.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        return false;
                    }

                    requestId = Convert.ToInt32(result);
                }

                string updateQuery = @"
                    UPDATE email_verification_requests
                    SET status = 'USED',
                        used_at = NOW()
                    WHERE request_id = @requestId";

                using (MySqlCommand updateCmd = new MySqlCommand(updateQuery, conn))
                {
                    updateCmd.Parameters.AddWithValue("@requestId", requestId);
                    updateCmd.ExecuteNonQuery();
                }

                return true;
            }
        }

        public static bool HasPendingOrSentRequest(string studentId, string email, string purpose)
        {
            using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
            {
                conn.Open();

                string query = @"
                    SELECT COUNT(*)
                    FROM email_verification_requests
                    WHERE student_id = @studentId
                    AND email = @email
                    AND purpose = @purpose
                    AND status IN ('PENDING', 'SENT')
                    AND created_at >= DATE_SUB(NOW(), INTERVAL 10 MINUTE)";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@studentId", studentId);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@purpose", purpose);

                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }
    }
}