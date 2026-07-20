using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SecureCampusVoting.Database;

namespace SecureCampusVoting
{
    public partial class ServerConfigForm : Form
    {
        private TextBox txtServerIp;
        private Label lblCurrentServer;
        private Label lblStatus;

        private Button btnCancel;
        private Button btnTestConnection;
        private Button btnSaveIp;

        private readonly Color DarkBlue = Color.FromArgb(15, 38, 71);
        private readonly Color MainBlue = Color.FromArgb(15, 78, 140);
        private readonly Color PageBg = Color.FromArgb(245, 247, 251);
        private readonly Color White = Color.White;
        private readonly Color Green = Color.FromArgb(35, 125, 80);
        private readonly Color Red = Color.FromArgb(185, 45, 45);
        private readonly Color Orange = Color.FromArgb(210, 130, 35);
        private readonly Color GrayText = Color.FromArgb(70, 80, 95);
        private readonly Color LightBlue = Color.FromArgb(232, 238, 247);

        public ServerConfigForm()
        {
            InitializeComponent();

            AutoScaleMode = AutoScaleMode.None;

            Text = "Server IP Settings";
            StartPosition = FormStartPosition.CenterParent;

            ClientSize = new Size(820, 620);
            MinimumSize = new Size(836, 659);
            MaximumSize = new Size(836, 659);

            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ControlBox = true;
            ShowInTaskbar = false;
            BackColor = PageBg;

            BuildDesign();
        }

        private void BuildDesign()
        {
            Controls.Clear();

            Panel headerPanel = new Panel();
            headerPanel.SetBounds(0, 0, 820, 125);
            headerPanel.BackColor = DarkBlue;
            headerPanel.Padding = new Padding(0);
            Controls.Add(headerPanel);

            Label title = new Label();
            title.Text = "Server IP Settings";
            title.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            title.ForeColor = White;
            title.SetBounds(40, 28, 740, 50);
            title.TextAlign = ContentAlignment.MiddleLeft;
            title.AutoSize = false;
            headerPanel.Controls.Add(title);

            Label subtitle = new Label();
            subtitle.Text = "Set the Server PC IP address where XAMPP/MySQL is running.";
            subtitle.Font = new Font("Segoe UI", 11);
            subtitle.ForeColor = Color.FromArgb(210, 225, 245);
            subtitle.SetBounds(42, 78, 740, 32);
            subtitle.TextAlign = ContentAlignment.MiddleLeft;
            subtitle.AutoSize = false;
            headerPanel.Controls.Add(subtitle);

            Panel card = new Panel();
            card.SetBounds(35, 150, 750, 350);
            card.BackColor = White;
            card.BorderStyle = BorderStyle.None;
            Controls.Add(card);

            lblCurrentServer = new Label();
            lblCurrentServer.Text = "Current Server: " + DbConnection.ServerIp;
            lblCurrentServer.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblCurrentServer.ForeColor = MainBlue;
            lblCurrentServer.SetBounds(32, 25, 686, 30);
            lblCurrentServer.TextAlign = ContentAlignment.MiddleLeft;
            lblCurrentServer.AutoSize = false;
            card.Controls.Add(lblCurrentServer);

            Panel infoPanel = new Panel();
            infoPanel.SetBounds(32, 68, 686, 55);
            infoPanel.BackColor = Color.FromArgb(245, 249, 255);
            card.Controls.Add(infoPanel);

            Label infoText = new Label();
            infoText.Text = "Use localhost on the server PC. Use the server computer's LAN IP address on client PCs.";
            infoText.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            infoText.ForeColor = GrayText;
            infoText.SetBounds(15, 10, 656, 35);
            infoText.TextAlign = ContentAlignment.MiddleLeft;
            infoText.AutoSize = false;
            infoPanel.Controls.Add(infoText);

            Label lblServerIp = new Label();
            lblServerIp.Text = "Server IP Address";
            lblServerIp.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblServerIp.ForeColor = Color.FromArgb(45, 55, 75);
            lblServerIp.SetBounds(32, 140, 686, 25);
            lblServerIp.TextAlign = ContentAlignment.BottomLeft;
            lblServerIp.AutoSize = false;
            card.Controls.Add(lblServerIp);

            Panel inputWrapper = new Panel();
            inputWrapper.SetBounds(32, 170, 686, 50);
            inputWrapper.BackColor = White;
            inputWrapper.BorderStyle = BorderStyle.FixedSingle;
            card.Controls.Add(inputWrapper);

            txtServerIp = new TextBox();
            txtServerIp.Text = DbConnection.ServerIp;
            txtServerIp.Font = new Font("Segoe UI", 12);
            txtServerIp.BorderStyle = BorderStyle.None;
            txtServerIp.SetBounds(14, 13, 656, 25);
            txtServerIp.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
            inputWrapper.Controls.Add(txtServerIp);

            Label example = new Label();
            example.Text = "Example: localhost or 192.168.1.25";
            example.Font = new Font("Segoe UI", 9);
            example.ForeColor = Color.FromArgb(100, 110, 125);
            example.SetBounds(34, 224, 684, 25);
            example.TextAlign = ContentAlignment.MiddleLeft;
            example.AutoSize = false;
            card.Controls.Add(example);

            Panel warningPanel = new Panel();
            warningPanel.SetBounds(32, 260, 686, 55);
            warningPanel.BackColor = Color.FromArgb(255, 248, 235);
            card.Controls.Add(warningPanel);

            Label warningText = new Label();
            warningText.Text = "Before testing, make sure MySQL is running and port 3306 is allowed.";
            warningText.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            warningText.ForeColor = Orange;
            warningText.SetBounds(15, 10, 656, 35);
            warningText.TextAlign = ContentAlignment.MiddleLeft;
            warningText.AutoSize = false;
            warningPanel.Controls.Add(warningText);

            lblStatus = new Label();
            lblStatus.Text = "Ready.";
            lblStatus.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblStatus.ForeColor = GrayText;
            lblStatus.SetBounds(32, 318, 686, 28);
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            lblStatus.AutoSize = false;
            card.Controls.Add(lblStatus);

            Panel buttonBar = new Panel();
            buttonBar.SetBounds(35, 525, 750, 65);
            buttonBar.BackColor = PageBg;
            Controls.Add(buttonBar);

            btnCancel = CreateButton("Cancel", LightBlue, DarkBlue);
            btnCancel.SetBounds(0, 0, 230, 58);
            btnCancel.Click += BtnCancel_Click;
            buttonBar.Controls.Add(btnCancel);

            btnTestConnection = CreateButton("Test Connection", Green, White);
            btnTestConnection.SetBounds(260, 0, 230, 58);
            btnTestConnection.Click += BtnTestConnection_Click;
            buttonBar.Controls.Add(btnTestConnection);

            btnSaveIp = CreateButton("Save IP", MainBlue, White);
            btnSaveIp.SetBounds(520, 0, 230, 58);
            btnSaveIp.Click += BtnSaveIp_Click;
            buttonBar.Controls.Add(btnSaveIp);

            buttonBar.BringToFront();

            AcceptButton = btnSaveIp;
            CancelButton = btnCancel;
        }

        private Button CreateButton(string text, Color backColor, Color foreColor)
        {
            Button button = new Button();

            button.Text = text;
            button.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            button.BackColor = backColor;
            button.ForeColor = foreColor;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.TextAlign = ContentAlignment.MiddleCenter;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;

            return button;
        }

        private string BuildTestConnectionString(string serverIp)
        {
            return
                "server=" + serverIp + ";" +
                "port=3306;" +
                "database=secure_campus_voting;" +
                "uid=campus_user;" +
                "pwd=campus123;" +
                "Connection Timeout=5;" +
                "SslMode=Disabled;";
        }

        private void BtnTestConnection_Click(object sender, EventArgs e)
        {
            string serverIp = txtServerIp.Text.Trim();

            if (string.IsNullOrWhiteSpace(serverIp))
            {
                MessageBox.Show(
                    "Please enter the server IP address.",
                    "Missing Server IP",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            SetButtonsEnabled(false);
            lblStatus.Text = "Testing connection...";
            lblStatus.ForeColor = MainBlue;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(BuildTestConnectionString(serverIp)))
                {
                    conn.Open();
                }

                lblStatus.Text = "Connection successful.";
                lblStatus.ForeColor = Green;

                MessageBox.Show(
                    "Connection successful!",
                    "Test Connection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Connection failed.";
                lblStatus.ForeColor = Red;

                MessageBox.Show(
                    "Connection failed.\n\nError:\n" + ex.Message,
                    "Test Connection Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                SetButtonsEnabled(true);
            }
        }

        private void BtnSaveIp_Click(object sender, EventArgs e)
        {
            string serverIp = txtServerIp.Text.Trim();

            if (string.IsNullOrWhiteSpace(serverIp))
            {
                MessageBox.Show(
                    "Please enter the server IP address.",
                    "Missing Server IP",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Save this server IP?\n\nServer IP: " + serverIp,
                "Confirm Save",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                DbConnection.SaveServerIp(serverIp);

                lblCurrentServer.Text = "Current Server: " + DbConnection.ServerIp;
                lblStatus.Text = "Server IP saved.";
                lblStatus.ForeColor = Green;

                MessageBox.Show(
                    "Server IP saved successfully.",
                    "Save IP",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                Close();
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Save failed.";
                lblStatus.ForeColor = Red;

                MessageBox.Show(
                    "Failed to save server IP:\n\n" + ex.Message,
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void SetButtonsEnabled(bool enabled)
        {
            btnCancel.Enabled = enabled;
            btnTestConnection.Enabled = enabled;
            btnSaveIp.Enabled = enabled;
        }
    }
}