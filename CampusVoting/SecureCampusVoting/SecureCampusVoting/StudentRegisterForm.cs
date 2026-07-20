using System;
using System.Drawing;
using System.Net.Mail;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SecureCampusVoting.Database;
using SecureCampusVoting.Helpers;

namespace SecureCampusVoting
{
    public partial class StudentRegisterForm : Form
    {
        private TextBox txtStudentNumber;
        private TextBox txtLastName;
        private TextBox txtCourse;
        private TextBox txtEmail;
        private TextBox txtVerificationCode;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;

        private Label lblStatus;

        public StudentRegisterForm()
        {
            InitializeComponent();

            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.Text = "Student First-Time Registration";
            this.WindowState = FormWindowState.Maximized;
            this.MinimumSize = new Size(1150, 760);
            this.BackColor = Color.FromArgb(245, 247, 251);

            BuildDesign();
        }

        private void BuildDesign()
        {
            this.Controls.Clear();

            TableLayoutPanel mainLayout = new TableLayoutPanel();
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.RowCount = 2;
            mainLayout.ColumnCount = 1;
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 145));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            this.Controls.Add(mainLayout);

            Panel header = new Panel();
            header.Dock = DockStyle.Fill;
            header.BackColor = Color.FromArgb(15, 38, 71);
            header.Padding = new Padding(40, 25, 40, 20);

            Label title = new Label();
            title.Text = "Student First-Time Registration";
            title.Font = new Font("Segoe UI", 26, FontStyle.Bold);
            title.ForeColor = Color.White;
            title.Dock = DockStyle.Top;
            title.Height = 70;
            title.TextAlign = ContentAlignment.MiddleLeft;
            title.AutoSize = false;

            Label subtitle = new Label();
            subtitle.Text = "Verify your email before creating your student voting password.";
            subtitle.Font = new Font("Segoe UI", 12);
            subtitle.ForeColor = Color.FromArgb(210, 225, 245);
            subtitle.Dock = DockStyle.Top;
            subtitle.Height = 45;
            subtitle.TextAlign = ContentAlignment.MiddleLeft;
            subtitle.AutoSize = false;

            header.Controls.Add(subtitle);
            header.Controls.Add(title);
            mainLayout.Controls.Add(header, 0, 0);

            TableLayoutPanel wrapper = new TableLayoutPanel();
            wrapper.Dock = DockStyle.Fill;
            wrapper.ColumnCount = 3;
            wrapper.RowCount = 3;
            wrapper.Padding = new Padding(40);

            wrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24));
            wrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
            wrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24));

            wrapper.RowStyles.Add(new RowStyle(SizeType.Percent, 1));
            wrapper.RowStyles.Add(new RowStyle(SizeType.Percent, 98));
            wrapper.RowStyles.Add(new RowStyle(SizeType.Percent, 1));

            mainLayout.Controls.Add(wrapper, 0, 1);

            Panel card = new Panel();
            card.Dock = DockStyle.Fill;
            card.BackColor = Color.White;
            card.Padding = new Padding(45, 35, 45, 35);
            card.AutoScroll = true;

            wrapper.Controls.Add(card, 1, 1);

            TableLayoutPanel formLayout = new TableLayoutPanel();
            formLayout.Dock = DockStyle.Top;
            formLayout.AutoSize = true;
            formLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            formLayout.ColumnCount = 1;
            formLayout.RowCount = 22;

            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));

            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));

            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 15));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));

            card.Controls.Add(formLayout);

            Label cardTitle = new Label();
            cardTitle.Text = "Create Student Account";
            cardTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            cardTitle.ForeColor = Color.FromArgb(15, 38, 71);
            cardTitle.Dock = DockStyle.Fill;
            cardTitle.TextAlign = ContentAlignment.MiddleLeft;
            cardTitle.AutoSize = false;

            txtStudentNumber = CreateTextBox(false);
            txtLastName = CreateTextBox(false);
            txtCourse = CreateTextBox(false);
            txtEmail = CreateTextBox(false);
            txtVerificationCode = CreateTextBox(false);
            txtPassword = CreateTextBox(true);
            txtConfirmPassword = CreateTextBox(true);

            Panel passwordPanel = CreatePasswordPanel(txtPassword);
            Panel confirmPasswordPanel = CreatePasswordPanel(txtConfirmPassword);

            Button btnSendCode = CreateButton("Send Verification Code", Color.FromArgb(35, 125, 80), Color.White);
            btnSendCode.Click += BtnSendCode_Click;

            Button btnRegister = CreateButton("Register Account", Color.FromArgb(15, 78, 140), Color.White);
            btnRegister.Click += BtnRegister_Click;

            Button btnBack = CreateButton("Back to Login", Color.FromArgb(232, 238, 247), Color.FromArgb(15, 38, 71));
            btnBack.Click += BtnBack_Click;

            lblStatus = new Label();
            lblStatus.Text = "Enter your official voter information, then send a verification code.";
            lblStatus.Font = new Font("Segoe UI", 9);
            lblStatus.ForeColor = Color.FromArgb(90, 105, 130);
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.TextAlign = ContentAlignment.TopLeft;
            lblStatus.AutoSize = false;

            formLayout.Controls.Add(cardTitle, 0, 0);

            formLayout.Controls.Add(CreateLabel("Student ID"), 0, 1);
            formLayout.Controls.Add(txtStudentNumber, 0, 2);

            formLayout.Controls.Add(CreateLabel("Last Name"), 0, 3);
            formLayout.Controls.Add(txtLastName, 0, 4);

            formLayout.Controls.Add(CreateLabel("Course"), 0, 5);
            formLayout.Controls.Add(txtCourse, 0, 6);

            formLayout.Controls.Add(CreateLabel("Email Address"), 0, 7);
            formLayout.Controls.Add(txtEmail, 0, 8);

            formLayout.Controls.Add(btnSendCode, 0, 9);

            formLayout.Controls.Add(CreateLabel("Verification Code"), 0, 10);
            formLayout.Controls.Add(txtVerificationCode, 0, 11);

            formLayout.Controls.Add(CreateLabel("Create Password"), 0, 12);
            formLayout.Controls.Add(passwordPanel, 0, 13);

            formLayout.Controls.Add(CreateLabel("Confirm Password"), 0, 14);
            formLayout.Controls.Add(confirmPasswordPanel, 0, 15);

            formLayout.Controls.Add(new Label(), 0, 16);
            formLayout.Controls.Add(btnRegister, 0, 17);
            formLayout.Controls.Add(btnBack, 0, 18);
            formLayout.Controls.Add(lblStatus, 0, 19);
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
            string lastName = txtLastName.Text.Trim();
            string course = txtCourse.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(studentNumber) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(course) ||
                string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show(
                    "Please enter Student ID, Last Name, Course, and Email before sending a code.",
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
                        SELECT student_id, full_name, is_registered
                        FROM students
                        WHERE student_id = @studentNumber
                        AND last_name = @lastName
                        AND course = @course
                        AND is_active = 1";

                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@studentNumber", studentNumber);
                        checkCmd.Parameters.AddWithValue("@lastName", lastName);
                        checkCmd.Parameters.AddWithValue("@course", course);

                        using (MySqlDataReader reader = checkCmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show(
                                    "Student information does not match the official voter list.\n\nPlease contact the election officer.",
                                    "Verification Failed",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error
                                );
                                return;
                            }

                            bool isRegistered = Convert.ToInt32(reader["is_registered"]) == 1;

                            if (isRegistered)
                            {
                                MessageBox.Show(
                                    "This student account is already registered.\n\nPlease login instead.",
                                    "Already Registered",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning
                                );
                                return;
                            }
                        }
                    }

                    VerificationRequestHelper.CreateEmailRequest(studentNumber, email, "REGISTRATION");

                    InsertAuditLog(conn, "REGISTRATION_CODE_REQUESTED: Student ID " + studentNumber);

                    lblStatus.Text =
                        "Verification code requested. Keep the Super Admin Email Sender running on the server PC.\n" +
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
                    "Failed to request verification code:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            string studentNumber = txtStudentNumber.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string course = txtCourse.Text.Trim();
            string email = txtEmail.Text.Trim();
            string verificationCode = txtVerificationCode.Text.Trim();
            string password = txtPassword.Text.Trim();
            string confirmPassword = txtConfirmPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(studentNumber) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(course) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(verificationCode) ||
                string.IsNullOrWhiteSpace(password) ||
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

            if (password.Length < 8)
            {
                MessageBox.Show(
                    "Password must be at least 8 characters.",
                    "Weak Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (password != confirmPassword)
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
                    "REGISTRATION",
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
                        SELECT student_id, full_name, is_registered
                        FROM students
                        WHERE student_id = @studentNumber
                        AND last_name = @lastName
                        AND course = @course
                        AND is_active = 1";

                    int studentId = 0;
                    string fullName = "";
                    bool isRegistered = false;

                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@studentNumber", studentNumber);
                        checkCmd.Parameters.AddWithValue("@lastName", lastName);
                        checkCmd.Parameters.AddWithValue("@course", course);

                        using (MySqlDataReader reader = checkCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                studentId = Convert.ToInt32(reader["student_id"]);
                                fullName = reader["full_name"].ToString();
                                isRegistered = Convert.ToInt32(reader["is_registered"]) == 1;
                            }
                            else
                            {
                                MessageBox.Show(
                                    "Student information does not match the official voter list.\n\nPlease contact the election officer.",
                                    "Registration Failed",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error
                                );
                                return;
                            }
                        }
                    }

                    if (isRegistered)
                    {
                        MessageBox.Show(
                            "This student account is already registered.\n\nPlease login instead.",
                            "Already Registered",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        return;
                    }

                    string passwordHash = SecurityHelper.CreatePasswordHash(password);

                    string updateQuery = @"
                        UPDATE students
                        SET email = @email,
                            password_hash = @passwordHash,
                            is_registered = 1
                        WHERE student_id = @studentId";

                    using (MySqlCommand updateCmd = new MySqlCommand(updateQuery, conn))
                    {
                        updateCmd.Parameters.AddWithValue("@email", email);
                        updateCmd.Parameters.AddWithValue("@passwordHash", passwordHash);
                        updateCmd.Parameters.AddWithValue("@studentId", studentId);
                        updateCmd.ExecuteNonQuery();
                    }

                    InsertAuditLog(conn, "Student registered account with email verification: " + studentNumber);

                    MessageBox.Show(
                        "Registration successful!\n\nWelcome, " + fullName + ". You can now login.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    GoBackToLogin();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Registration error:\n\n" + ex.Message,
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
                // Do not block registration if audit logging fails.
            }
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            GoBackToLogin();
        }

        private void GoBackToLogin()
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Close();
        }
    }
}