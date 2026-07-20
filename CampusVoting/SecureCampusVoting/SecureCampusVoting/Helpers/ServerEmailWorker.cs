using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SecureCampusVoting.Database;

namespace SecureCampusVoting.Helpers
{
    public static class ServerEmailWorker
    {
        private static System.Windows.Forms.Timer timer;
        private static bool isProcessing = false;

        public static bool IsRunning
        {
            get
            {
                return timer != null && timer.Enabled;
            }
        }

        public static void Start()
        {
            if (timer == null)
            {
                timer = new System.Windows.Forms.Timer();
                timer.Interval = 10000; // Check every 10 seconds
                timer.Tick += Timer_Tick;
            }

            timer.Start();
            ProcessPendingRequests();
        }

        public static void Stop()
        {
            if (timer != null)
            {
                timer.Stop();
            }
        }

        private static void Timer_Tick(object sender, EventArgs e)
        {
            ProcessPendingRequests();
        }

        private static void ProcessPendingRequests()
        {
            if (isProcessing)
            {
                return;
            }

            isProcessing = true;

            try
            {
                List<EmailRequestItem> requests = new List<EmailRequestItem>();

                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string selectQuery = @"
                        SELECT request_id, student_id, email, purpose
                        FROM email_verification_requests
                        WHERE status = 'PENDING'
                        ORDER BY request_id ASC
                        LIMIT 5";

                    using (MySqlCommand selectCmd = new MySqlCommand(selectQuery, conn))
                    using (MySqlDataReader reader = selectCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            EmailRequestItem item = new EmailRequestItem();

                            item.RequestId = Convert.ToInt32(reader["request_id"]);
                            item.StudentId = reader["student_id"].ToString();
                            item.Email = reader["email"].ToString();
                            item.Purpose = reader["purpose"].ToString();

                            requests.Add(item);
                        }
                    }
                }

                foreach (EmailRequestItem request in requests)
                {
                    ProcessOneRequest(
                        request.RequestId,
                        request.StudentId,
                        request.Email,
                        request.Purpose
                    );
                }
            }
            catch
            {
                // Do not crash the Super Admin dashboard if email checking fails.
            }
            finally
            {
                isProcessing = false;
            }
        }

        private static void ProcessOneRequest(int requestId, string studentId, string email, string purpose)
        {
            try
            {
                string code = GenerateCode();
                string codeHash = SecurityHelper.ComputeSha256Hash(code);

                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string markProcessingQuery = @"
                        UPDATE email_verification_requests
                        SET status = 'PROCESSING'
                        WHERE request_id = @requestId
                        AND status = 'PENDING'";

                    using (MySqlCommand cmd = new MySqlCommand(markProcessingQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@requestId", requestId);

                        int affectedRows = cmd.ExecuteNonQuery();

                        if (affectedRows == 0)
                        {
                            return;
                        }
                    }
                }

                EmailHelper.SendVerificationCode(email, code, purpose);

                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string updateQuery = @"
                        UPDATE email_verification_requests
                        SET code_hash = @codeHash,
                            status = 'SENT',
                            expires_at = DATE_ADD(NOW(), INTERVAL 10 MINUTE),
                            sent_at = NOW(),
                            error_message = NULL
                        WHERE request_id = @requestId";

                    using (MySqlCommand cmd = new MySqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@codeHash", codeHash);
                        cmd.Parameters.AddWithValue("@requestId", requestId);
                        cmd.ExecuteNonQuery();
                    }

                    InsertAuditLog(conn, "EMAIL_CODE_SENT: " + purpose + " for Student ID " + studentId);
                }
            }
            catch (Exception ex)
            {
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                    {
                        conn.Open();

                        string errorQuery = @"
                            UPDATE email_verification_requests
                            SET status = 'ERROR',
                                error_message = @errorMessage
                            WHERE request_id = @requestId";

                        using (MySqlCommand cmd = new MySqlCommand(errorQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@errorMessage", ex.Message);
                            cmd.Parameters.AddWithValue("@requestId", requestId);
                            cmd.ExecuteNonQuery();
                        }

                        InsertAuditLog(conn, "EMAIL_CODE_FAILED: Request ID " + requestId);
                    }
                }
                catch
                {
                    // Ignore secondary error.
                }
            }
        }

        private static string GenerateCode()
        {
            byte[] randomNumber = new byte[4];

            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
            }

            int number = BitConverter.ToInt32(randomNumber, 0);
            number = Math.Abs(number % 900000) + 100000;

            return number.ToString();
        }

        private static void InsertAuditLog(MySqlConnection conn, string action)
        {
            try
            {
                string query = "INSERT INTO audit_logs (action) VALUES (@action)";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@action", action);
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                // Do not block email sending if audit logging fails.
            }
        }

        private class EmailRequestItem
        {
            public int RequestId { get; set; }
            public string StudentId { get; set; }
            public string Email { get; set; }
            public string Purpose { get; set; }
        }
    }
}