using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SecureCampusVoting.Database;

namespace SecureCampusVoting
{
    public partial class AdminAppealForm : Form
    {
        private int userId;
        private string username;
        private string role;
        private string fullName;

        private TextBox txtReason;
        private Label lblStatus;

        private readonly Color DarkBlue = Color.FromArgb(15, 38, 71);
        private readonly Color MainBlue = Color.FromArgb(15, 78, 140);
        private readonly Color PageBg = Color.FromArgb(245, 247, 251);
        private readonly Color White = Color.White;
        private readonly Color Red = Color.FromArgb(185, 45, 45);
        private readonly Color Green = Color.FromArgb(35, 125, 80);
        private readonly Color GrayText = Color.FromArgb(70, 80, 95);
        private readonly Color LightBlue = Color.FromArgb(232, 238, 247);

        public AdminAppealForm(int userId, string username, string role, string fullName)
        {
            InitializeComponent();

            this.userId = userId;
            this.username = username;
            this.role = role;
            this.fullName = fullName;

            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Account Appeal";
            StartPosition = FormStartPosition.CenterParent;

            Size = new Size(840, 760);
            MinimumSize = new Size(840, 760);
            MaximumSize = new Size(840, 760);

            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ControlBox = true;
            ShowInTaskbar = false;
            WindowState = FormWindowState.Normal;

            BackColor = PageBg;

            BuildDesign();
        }

        private void BuildDesign()
        {
            Controls.Clear();

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.RowCount = 2;
            root.ColumnCount = 1;
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 145));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(root);

            Panel header = new Panel();
            header.Dock = DockStyle.Fill;
            header.BackColor = DarkBlue;
            header.Padding = new Padding(40, 25, 40, 20);
            root.Controls.Add(header, 0, 0);

            Label title = new Label();
            title.Text = "Account Disabled";
            title.Font = new Font("Segoe UI", 25, FontStyle.Bold);
            title.ForeColor = White;
            title.Dock = DockStyle.Top;
            title.Height = 65;
            title.TextAlign = ContentAlignment.MiddleLeft;

            Label subtitle = new Label();
            subtitle.Text = "Submit an appeal and wait for SuperAdmin approval.";
            subtitle.Font = new Font("Segoe UI", 12);
            subtitle.ForeColor = Color.FromArgb(210, 225, 245);
            subtitle.Dock = DockStyle.Top;
            subtitle.Height = 38;
            subtitle.TextAlign = ContentAlignment.MiddleLeft;

            header.Controls.Add(subtitle);
            header.Controls.Add(title);

            Panel content = new Panel();
            content.Dock = DockStyle.Fill;
            content.Padding = new Padding(40, 30, 40, 35);
            content.BackColor = PageBg;
            root.Controls.Add(content, 0, 1);

            Panel card = new Panel();
            card.Dock = DockStyle.Fill;
            card.BackColor = White;
            card.Padding = new Padding(38);
            card.AutoScroll = true;
            content.Controls.Add(card);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Top;
            layout.AutoSize = true;
            layout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            layout.RowCount = 10;
            layout.ColumnCount = 1;

            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 220));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));

            card.Controls.Add(layout);

            Label accountInfo = CreateInfoLabel("Username", username, true);
            Label nameInfo = CreateInfoLabel("Full Name", fullName, false);
            Label roleInfo = CreateInfoLabel("Role", role, false);

            Panel warningPanel = new Panel();
            warningPanel.Dock = DockStyle.Fill;
            warningPanel.BackColor = Color.FromArgb(255, 245, 245);
            warningPanel.Padding = new Padding(18, 12, 18, 12);

            Label warningText = new Label();
            warningText.Text =
                "Your account is currently disabled. Please explain why your account should be reactivated. " +
                "Your appeal will be reviewed by the SuperAdmin.";
            warningText.Font = new Font("Segoe UI", 10);
            warningText.ForeColor = Red;
            warningText.Dock = DockStyle.Fill;
            warningText.TextAlign = ContentAlignment.MiddleLeft;

            warningPanel.Controls.Add(warningText);

            Label reasonLabel = new Label();
            reasonLabel.Text = "Appeal Reason";
            reasonLabel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            reasonLabel.ForeColor = DarkBlue;
            reasonLabel.Dock = DockStyle.Fill;
            reasonLabel.TextAlign = ContentAlignment.BottomLeft;

            txtReason = new TextBox();
            txtReason.Font = new Font("Segoe UI", 11);
            txtReason.Multiline = true;
            txtReason.ScrollBars = ScrollBars.Vertical;
            txtReason.Dock = DockStyle.Fill;
            txtReason.BorderStyle = BorderStyle.FixedSingle;
            txtReason.Margin = new Padding(0, 5, 0, 5);

            TableLayoutPanel buttonLayout = new TableLayoutPanel();
            buttonLayout.Dock = DockStyle.Fill;
            buttonLayout.ColumnCount = 2;
            buttonLayout.RowCount = 1;
            buttonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            buttonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            Button btnCancel = CreateButton("Cancel", LightBlue, DarkBlue);
            btnCancel.Margin = new Padding(0, 8, 8, 8);
            btnCancel.Click += BtnCancel_Click;

            Button btnSubmit = CreateButton("Submit Appeal", Green, White);
            btnSubmit.Margin = new Padding(8, 8, 0, 8);
            btnSubmit.Click += BtnSubmit_Click;

            buttonLayout.Controls.Add(btnCancel, 0, 0);
            buttonLayout.Controls.Add(btnSubmit, 1, 0);

            lblStatus = new Label();
            lblStatus.Text = "Pending appeals are reviewed by the SuperAdmin.";
            lblStatus.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblStatus.ForeColor = GrayText;
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;

            layout.Controls.Add(accountInfo, 0, 0);
            layout.Controls.Add(nameInfo, 0, 1);
            layout.Controls.Add(roleInfo, 0, 2);
            layout.Controls.Add(warningPanel, 0, 3);
            layout.Controls.Add(reasonLabel, 0, 4);
            layout.Controls.Add(txtReason, 0, 5);
            layout.Controls.Add(new Label(), 0, 6);
            layout.Controls.Add(buttonLayout, 0, 7);
            layout.Controls.Add(lblStatus, 0, 8);
        }

        private Label CreateInfoLabel(string label, string value, bool isImportant)
        {
            Label infoLabel = new Label();

            infoLabel.Text = label + ": " + value;
            infoLabel.Font = isImportant
                ? new Font("Segoe UI", 12, FontStyle.Bold)
                : new Font("Segoe UI", 11);

            infoLabel.ForeColor = isImportant ? DarkBlue : GrayText;
            infoLabel.Dock = DockStyle.Fill;
            infoLabel.TextAlign = ContentAlignment.MiddleLeft;
            infoLabel.AutoSize = false;
            infoLabel.Padding = new Padding(0, 0, 0, 0);

            return infoLabel;
        }

        private Button CreateButton(string text, Color backColor, Color foreColor)
        {
            Button button = new Button();

            button.Text = text;
            button.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            button.Dock = DockStyle.Fill;
            button.BackColor = backColor;
            button.ForeColor = foreColor;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
            button.MinimumSize = new Size(0, 50);

            return button;
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            string reason = txtReason.Text.Trim();

            if (string.IsNullOrWhiteSpace(reason))
            {
                MessageBox.Show(
                    "Please enter your appeal reason.",
                    "Missing Reason",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (reason.Length < 10)
            {
                MessageBox.Show(
                    "Please provide a more detailed appeal reason.",
                    "Reason Too Short",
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
                        SELECT COUNT(*)
                        FROM admin_account_appeals
                        WHERE user_id = @userId
                        AND status = 'Pending'";

                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@userId", userId);

                        int existing = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (existing > 0)
                        {
                            MessageBox.Show(
                                "You already have a pending appeal.\n\nPlease wait for SuperAdmin review.",
                                "Appeal Already Pending",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );
                            return;
                        }
                    }

                    string insertQuery = @"
                        INSERT INTO admin_account_appeals
                        (user_id, username, role, full_name, appeal_reason, status)
                        VALUES
                        (@userId, @username, @role, @fullName, @reason, 'Pending')";

                    using (MySqlCommand cmd = new MySqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@role", role);
                        cmd.Parameters.AddWithValue("@fullName", fullName);
                        cmd.Parameters.AddWithValue("@reason", reason);
                        cmd.ExecuteNonQuery();
                    }

                    string auditQuery = "INSERT INTO audit_logs (action) VALUES (@action)";

                    using (MySqlCommand auditCmd = new MySqlCommand(auditQuery, conn))
                    {
                        auditCmd.Parameters.AddWithValue("@action", "ADMIN_APPEAL_SUBMITTED: " + username);
                        auditCmd.ExecuteNonQuery();
                    }

                    MessageBox.Show(
                        "Your appeal has been submitted.\n\nPlease wait for SuperAdmin approval.",
                        "Appeal Submitted",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to submit appeal:\n\n" + ex.Message,
                    "Appeal Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}