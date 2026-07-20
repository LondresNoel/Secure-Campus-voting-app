using System;
using System.Net;
using System.Net.Mail;

namespace SecureCampusVoting.Helpers
{
    public static class EmailHelper
    {
        public static void SendVerificationCode(string toEmail, string code, string purpose)
        {
            string senderEmail = Environment.GetEnvironmentVariable("SCV_EMAIL_ADDRESS") ?? "";
            string senderPassword = Environment.GetEnvironmentVariable("SCV_EMAIL_APP_PASSWORD") ?? "";

            if (string.IsNullOrWhiteSpace(senderEmail) || string.IsNullOrWhiteSpace(senderPassword))
            {
                throw new Exception(
                    "Email sender is not configured.\n\n" +
                    "Please set SCV_EMAIL_ADDRESS and SCV_EMAIL_APP_PASSWORD in Windows Environment Variables."
                );
            }

            string subject = "Secure Campus Voting Verification Code";

            string body =
                "Your Secure Campus Voting verification code is: " + code + "\n\n" +
                "Purpose: " + purpose + "\n" +
                "This code will expire in 10 minutes.\n\n" +
                "If you did not request this code, please ignore this email.";

            using (MailMessage message = new MailMessage())
            {
                message.From = new MailAddress(senderEmail, "Secure Campus Voting");
                message.To.Add(toEmail);
                message.Subject = subject;
                message.Body = body;

                using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.EnableSsl = true;
                    smtp.Credentials = new NetworkCredential(senderEmail, senderPassword);
                    smtp.Send(message);
                }
            }
        }
    }
}