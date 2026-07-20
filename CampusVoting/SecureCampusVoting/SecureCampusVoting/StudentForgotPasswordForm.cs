using System;
using System.Drawing;
using System.Net.Mail;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SecureCampusVoting.Database;
using SecureCampusVoting.Helpers;

namespace SecureCampusVoting
{
    public partial class StudentForgotPasswordForm : Form
    {
        private TextBox txtStudentNumber;
        private TextBox txtEmail;
        private TextBox txtVerificationCode;
        private TextBox txtNewPassword;
        private TextBox txtConfirmPassword;

        private Label lblStatus;

        public StudentForgotPasswordForm()
        {
            InitializeComponent();

            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Forgot Password";
            StartPosition = FormStartPosition.CenterParent;

            Size = new Size(720, 620);
            MinimumSize = new Size(720, 620);
            MaximumSize = new Size(720, 620);

            FormBorderStyle = FormBorderStyle.FixedDialog;

            MaximizeBox = false;
            MinimizeBox = false;
            ControlBox = true;

            ShowInTaskbar = false;
            WindowState = FormWindowState.Normal;

            BackColor = Color.FromArgb(245, 247, 251);

            BuildDesign();
        }

        private void BuildDesign()
        {
            Controls.Clear();

            Panel card = new Panel();
            card.Dock = DockStyle.Fill;
            card.BackColor = Color.White;
            card.Padding = new Padding(40);
            card.AutoScroll = true;
            Controls.Add(card);

            TableLayoutPanel formLayout = new TableLayoutPanel();
            formLayout.Dock = DockStyle.Top;
            formLayout.AutoSize = true;
            formLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            formLayout.ColumnCount = 1;
            formLayout.RowCount = 18;

            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));

            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));

            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 15));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));

            card.Controls.Add(formLayout);

            Label title = new Label();
            title.Text = "Reset Student Password";
            title.Font = new Font("Segoe UI", 21, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(15, 38, 71);
            title.Dock = DockStyle.Fill;
            title.TextAlign = ContentAlignment.MiddleLeft;
            title.AutoSize = false;

            txtStudentNumber = CreateTextBox(false);
            txtEmail = CreateTextBox(false);
            txtVerificationCode = CreateTextBox(false);

            txtNewPassword = CreateTextBox(true);
            txtConfirmPassword = CreateTextBox(true);

            Panel newPasswordPanel = CreatePasswordPanel(txtNewPassword);
            Panel confirmPasswordPanel = CreatePasswordPanel(txtConfirmPassword);

            Button btnSendCode = CreateButton("Send Verification Code", Color.FromArgb(35, 125, 80), Color.White);
            btnSendCode.Click += BtnSendCode_Click;

            Button btnResetPassword = CreateButton("Reset Password", Color.FromArgb(15, 78, 140), Color.White);
            btnResetPassword.Click += BtnResetPassword_Click;

            Button btnCancel = CreateButton("Cancel", Color.FromArgb(232, 238, 247), Color.FromArgb(15, 38, 71));
            btnCancel.Click += BtnCancel_Click;

            lblStatus = new Label();
            lblStatus.Text =
                "Enter your Student ID and registered email. A verification code will be sent before your password can be changed.";
            lblStatus.Font = new Font("Segoe UI", 9);
            lblStatus.ForeColor = Color.FromArgb(90, 105, 130);
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.TextAlign = ContentAlignment.TopLeft;
            lblStatus.AutoSize = false;

            formLayout.Controls.Add(title, 0, 0);

            formLayout.Controls.Add(CreateLabel("Student ID"), 0, 1);
            formLayout.Controls.Add(txtStudentNumber, 0, 2);

            formLayout.Controls.Add(CreateLabel("Registered Email Address"), 0, 3);
            formLayout.Controls.Add(txtEmail, 0, 4);

            formLayout.Controls.Add(btnSendCode, 0, 5);

            formLayout.Controls.Add(CreateLabel("Verification Code"), 0, 6);
            formLayout.Controls.Add(txtVerificationCode, 0, 7);

            formLayout.Controls.Add(CreateLabel("New Password"), 0, 8);
            formLayout.Controls.Add(newPasswordPanel, 0, 9);

            formLayout.Controls.Add(CreateLabel("Confirm New Password"), 0, 10);
            formLayout.Controls.Add(confirmPasswordPanel, 0, 11);

            formLayout.Controls.Add(new Label(), 0, 12);
            formLayout.Controls.Add(btnResetPassword, 0, 13);
            formLayout.Controls.Add(btnCancel, 0, 14);
            formLayout.Controls.Add(lblStatus, 0, 15);
        }

        private Label CreateLabel(string text)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(45, 55, 75);
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.BottomLeft;
            label.AutoSize = false;
            return label;
        }

        private TextBox CreateTextBox(bool isPassword)
        {
            TextBox textBox = new TextBox();
            textBox.Font = new Font("Segoe UI", 12);
            textBox.Dock = DockStyle.Fill;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.UseSystemPasswordChar = isPassword;
            textBox.Margin = new Padding(0, 0, 0, 6);
            return textBox;
        }

        private Panel CreatePasswordPanel(TextBox passwordTextBox)
        {
            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.BackColor = Color.White;
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Margin = new Padding(0, 0, 0, 6);
            panel.Padding = new Padding(10, 7, 0, 0);

            passwordTextBox.BorderStyle = BorderStyle.None;
            passwordTextBox.Dock = DockStyle.Fill;
            passwordTextBox.Margin = new Padding(0);
            passwordTextBox.UseSystemPasswordChar = true;

            Button btnShow = new Button();
            btnShow.Text = "👁️";
            btnShow.Font = new Font("Segoe UI", 10);
            btnShow.FlatStyle = FlatStyle.Flat;
            btnShow.FlatAppearance.BorderSize = 0;
            btnShow.Cursor = Cursors.Hand;
            btnShow.Dock = DockStyle.Right;
            btnShow.Width = 42;
            btnShow.BackColor = Color.White;
            btnShow.Margin = new Padding(0);
            btnShow.Click += (s, e) =>
            {
                passwordTextBox.UseSystemPasswordChar = !passwordTextBox.UseSystemPasswordChar;
            };

            panel.Controls.Add(btnShow);
            panel.Controls.Add(passwordTextBox);

            return panel;
        }

        private Button CreateButton(string text, Color backColor, Color foreColor)
        {
            Button button = new Button();
            button.Text = text;
            button.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(0, 4, 0, 4);
            button.BackColor = backColor;
            button.ForeColor = foreColor;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
            return button;
        }

        private void BtnSendCode_Click(object sender, EventArgs e)
        {
            string studentNumber = txtStudentNumber.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(studentNumber) ||
                string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show(
                    "Please enter your Student ID and registered email address.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (!IsValidEmail(email))
            {
                MessageBox.Show(
                    "Please enter a valid email address.",
                    "Invalid Email",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string checkQuery = @"
                        SELECT student_id, full_name, email, is_registered
                        FROM students
                        WHERE student_id = @studentNumber
                        AND LOWER(email) = LOWER(@email)
                        AND is_registered = 1
                        AND is_active = 1";

                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@studentNumber", studentNumber);
                        checkCmd.Parameters.AddWithValue("@email", email);

                        using (MySqlDataReader reader = checkCmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show(
                                    "Student ID and email do not match a registered student account.\n\nPlease make sure you entered the email used during registration.",
                                    "Verification Failed",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error
                                );
                                return;
                            }
                        }
                    }

                    VerificationRequestHelper.CreateEmailRequest(studentNumber, email, "PASSWORD_RESET");

                    InsertAuditLog(conn, "PASSWORD_RESET_CODE_REQUESTED: Student ID " + studentNumber);

                    lblStatus.Text =
                        "Password reset code requested. Keep the Super Admin Email Sender running on the server PC.\n" +
                        "Check your email and enter the code below.";

                    lblStatus.ForeColor = Color.FromArgb(35, 125, 80);

                    MessageBox.Show(
                        "Verification request created.\n\n" +
                        "The code will be emailed when the Super Admin Email Sender is running on the server PC.",
                        "Verification Code Requested",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to request password reset code:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void BtnResetPassword_Click(object sender, EventArgs e)
        {
            string studentNumber = txtStudentNumber.Text.Trim();
            string email = txtEmail.Text.Trim();
            string verificationCode = txtVerificationCode.Text.Trim();
            string newPassword = txtNewPassword.Text.Trim();
            string confirmPassword = txtConfirmPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(studentNumber) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(verificationCode) ||
                string.IsNullOrWhiteSpace(newPassword) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show(
                    "Please complete all fields.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (!IsValidEmail(email))
            {
                MessageBox.Show(
                    "Please enter a valid email address.",
                    "Invalid Email",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (verificationCode.Length != 6)
            {
                MessageBox.Show(
                    "Verification code must be 6 digits.",
                    "Invalid Code",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (newPassword.Length < 8)
            {
                MessageBox.Show(
                    "New password must be at least 8 characters.",
                    "Weak Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show(
                    "Passwords do not match.",
                    "Password Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                bool codeValid = VerificationRequestHelper.VerifyCode(
                    studentNumber,
                    email,
                    "PASSWORD_RESET",
                    verificationCode
                );

                if (!codeValid)
                {
                    MessageBox.Show(
                        "Invalid or expired verification code.\n\nPlease request a new code.",
                        "Verification Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }

                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string checkQuery = @"
                        SELECT student_id, full_name
                        FROM students
                        WHERE student_id = @studentNumber
                        AND LOWER(email) = LOWER(@email)
                        AND is_registered = 1
                        AND is_active = 1";

                    string fullName = "";

                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@studentNumber", studentNumber);
                        checkCmd.Parameters.AddWithValue("@email", email);

                        using (MySqlDataReader reader = checkCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                fullName = reader["full_name"].ToString();
                            }
                            else
                            {
                                MessageBox.Show(
                                    "Student ID and email do not match a registered student account.",
                                    "Reset Failed",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error
                                );
                                return;
                            }
                        }
                    }

                    string passwordHash = SecurityHelper.CreatePasswordHash(newPassword);

                    string updateQuery = @"
                        UPDATE students
                        SET password_hash = @passwordHash,
                            failed_login_attempts = 0,
                            lockout_until = NULL
                        WHERE student_id = @studentNumber
                        AND LOWER(email) = LOWER(@email)
                        AND is_registered = 1
                        AND is_active = 1";

                    using (MySqlCommand updateCmd = new MySqlCommand(updateQuery, conn))
                    {
                        updateCmd.Parameters.AddWithValue("@passwordHash", passwordHash);
                        updateCmd.Parameters.AddWithValue("@studentNumber", studentNumber);
                        updateCmd.Parameters.AddWithValue("@email", email);
                        updateCmd.ExecuteNonQuery();
                    }

                    InsertAuditLog(conn, "PASSWORD_RESET_SUCCESS: Student ID " + studentNumber);

                    MessageBox.Show(
                        "Password reset successful!\n\n" +
                        "Student: " + fullName + "\n\n" +
                        "You can now login using your new password.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Password reset error:\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                MailAddress address = new MailAddress(email);
                return address.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void InsertAuditLog(MySqlConnection conn, string action)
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
                // Do not block password reset if audit logging fails.
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}