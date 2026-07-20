using System;
using System.Drawing;
using System.Windows.Forms;
using SecureCampusVoting.Database;
using SecureCampusVoting.Helpers;

namespace SecureCampusVoting
{
    public partial class SuperAdminDashboard : Form
    {
        private string fullName;

        private Panel sidebarPanel;
        private Panel mainPanel;

        private Label lblTitle;
        private Label lblWelcome;
        private Label lblRole;

        private Button btnDashboard;
        private Button btnManageAdmins;
        private Button btnAdminAppeals;
        private Button btnManageStudents;
        private Button btnManageCandidates;
        private Button btnCheckVotingStatus;
        private Button btnViewResults;
        private Button btnAuditLogs;
        private Button btnDatabaseSettings;
        private Button btnDatabaseBackup;
        private Button btnRoleAccess;
        private Button btnEmailSender;
        private Button btnLogout;

        private readonly Color DarkBlue = Color.FromArgb(15, 38, 71);
        private readonly Color MainBlue = Color.FromArgb(15, 78, 140);
        private readonly Color SidebarButton = Color.FromArgb(28, 62, 105);
        private readonly Color PageBg = Color.FromArgb(242, 246, 252);
        private readonly Color White = Color.White;
        private readonly Color Red = Color.FromArgb(185, 45, 45);
        private readonly Color Green = Color.FromArgb(35, 125, 80);
        private readonly Color Orange = Color.FromArgb(210, 130, 35);
        private readonly Color Purple = Color.FromArgb(120, 90, 180);
        private readonly Color GrayText = Color.FromArgb(70, 80, 95);

        public SuperAdminDashboard()
        {
            InitializeComponent();

            fullName = "Super Admin";

            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Super Admin Dashboard";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1280, 780);
            BackColor = PageBg;

            BuildDesign();
            ShowHome();
        }

        public SuperAdminDashboard(string fullName)
        {
            InitializeComponent();

            this.fullName = string.IsNullOrWhiteSpace(fullName) ? "Super Admin" : fullName;

            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Super Admin Dashboard";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1280, 780);
            BackColor = PageBg;

            BuildDesign();
            ShowHome();
        }

        private void BuildDesign()
        {
            Controls.Clear();

            TableLayoutPanel mainLayout = new TableLayoutPanel();
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.RowCount = 1;
            mainLayout.ColumnCount = 2;
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 360));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            Controls.Add(mainLayout);

            sidebarPanel = new Panel();
            sidebarPanel.Dock = DockStyle.Fill;
            sidebarPanel.BackColor = DarkBlue;
            sidebarPanel.Padding = new Padding(24, 25, 24, 20);
            mainLayout.Controls.Add(sidebarPanel, 0, 0);

            TableLayoutPanel sidebarLayout = new TableLayoutPanel();
            sidebarLayout.Dock = DockStyle.Fill;
            sidebarLayout.RowCount = 16;
            sidebarLayout.ColumnCount = 1;

            sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 150));
            sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 5));

            sidebarPanel.Controls.Add(sidebarLayout);

            Panel brandPanel = new Panel();
            brandPanel.Dock = DockStyle.Fill;

            Label brandTitle = new Label();
            brandTitle.Text = "Secure Campus";
            brandTitle.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            brandTitle.ForeColor = White;
            brandTitle.Dock = DockStyle.Top;
            brandTitle.Height = 52;
            brandTitle.TextAlign = ContentAlignment.MiddleLeft;

            Label brandSubtitle = new Label();
            brandSubtitle.Text = "Voting Administration System";
            brandSubtitle.Font = new Font("Segoe UI", 10);
            brandSubtitle.ForeColor = Color.FromArgb(210, 225, 245);
            brandSubtitle.Dock = DockStyle.Top;
            brandSubtitle.Height = 34;
            brandSubtitle.TextAlign = ContentAlignment.MiddleLeft;

            Label brandBadge = new Label();
            brandBadge.Text = "SUPER ADMIN PANEL";
            brandBadge.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            brandBadge.ForeColor = Color.FromArgb(220, 235, 255);
            brandBadge.BackColor = Color.FromArgb(28, 73, 125);
            brandBadge.Dock = DockStyle.Top;
            brandBadge.Height = 32;
            brandBadge.TextAlign = ContentAlignment.MiddleCenter;

            Label brandLine = new Label();
            brandLine.Text = "";
            brandLine.Dock = DockStyle.Top;
            brandLine.Height = 10;

            brandPanel.Controls.Add(brandBadge);
            brandPanel.Controls.Add(brandLine);
            brandPanel.Controls.Add(brandSubtitle);
            brandPanel.Controls.Add(brandTitle);

            sidebarLayout.Controls.Add(brandPanel, 0, 0);

            btnDashboard = CreateMenuButton("Dashboard");
            btnDashboard.Click += BtnDashboard_Click;

            btnManageAdmins = CreateMenuButton("Manage Admins");
            btnManageAdmins.Click += BtnManageAdmins_Click;

            btnAdminAppeals = CreateMenuButton("Admin Appeals");
            btnAdminAppeals.Click += BtnAdminAppeals_Click;

            btnManageStudents = CreateMenuButton("Manage Students");
            btnManageStudents.Click += BtnManageStudents_Click;

            btnManageCandidates = CreateMenuButton("Manage Elections");
            btnManageCandidates.Click += BtnManageCandidates_Click;

            btnCheckVotingStatus = CreateMenuButton("Check Voting Status");
            btnCheckVotingStatus.Click += BtnCheckVotingStatus_Click;

            btnViewResults = CreateMenuButton("View Results");
            btnViewResults.Click += BtnViewResults_Click;

            btnAuditLogs = CreateMenuButton("Audit Logs");
            btnAuditLogs.Click += BtnAuditLogs_Click;

            btnDatabaseSettings = CreateMenuButton("IP Settings");
            btnDatabaseSettings.Click += BtnDatabaseSettings_Click;

            btnDatabaseBackup = CreateMenuButton("Database Backup");
            btnDatabaseBackup.Click += BtnDatabaseBackup_Click;

            btnRoleAccess = CreateMenuButton("Role Access Checklist");
            btnRoleAccess.Click += BtnRoleAccess_Click;

            btnEmailSender = CreateMenuButton("Start Email Sender");
            btnEmailSender.Click += BtnEmailSender_Click;

            btnLogout = CreateMenuButton("Logout");
            btnLogout.BackColor = Red;
            btnLogout.ForeColor = White;
            btnLogout.Click += BtnLogout_Click;

            sidebarLayout.Controls.Add(btnDashboard, 0, 1);
            sidebarLayout.Controls.Add(btnManageAdmins, 0, 2);
            sidebarLayout.Controls.Add(btnAdminAppeals, 0, 3);
            sidebarLayout.Controls.Add(btnManageStudents, 0, 4);
            sidebarLayout.Controls.Add(btnManageCandidates, 0, 5);
            sidebarLayout.Controls.Add(btnCheckVotingStatus, 0, 6);
            sidebarLayout.Controls.Add(btnViewResults, 0, 7);
            sidebarLayout.Controls.Add(btnAuditLogs, 0, 8);
            sidebarLayout.Controls.Add(btnDatabaseSettings, 0, 9);
            sidebarLayout.Controls.Add(btnDatabaseBackup, 0, 10);
            sidebarLayout.Controls.Add(btnRoleAccess, 0, 11);
            sidebarLayout.Controls.Add(btnEmailSender, 0, 12);
            sidebarLayout.Controls.Add(btnLogout, 0, 14);

            mainPanel = new Panel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.BackColor = PageBg;
            mainPanel.Padding = new Padding(30);
            mainPanel.AutoScroll = true;
            mainLayout.Controls.Add(mainPanel, 1, 0);

            RefreshEmailSenderButton();
        }

        private Button CreateMenuButton(string text)
        {
            Button button = new Button();
            button.Text = text;
            button.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            button.Height = 48;
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(0, 4, 0, 4);
            button.BackColor = SidebarButton;
            button.ForeColor = White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(20, 0, 0, 0);
            button.Cursor = Cursors.Hand;
            return button;
        }

        private void SetActiveButton(Button activeButton)
        {
            Button[] buttons =
            {
                btnDashboard,
                btnManageAdmins,
                btnAdminAppeals,
                btnManageStudents,
                btnManageCandidates,
                btnCheckVotingStatus,
                btnViewResults,
                btnAuditLogs,
                btnDatabaseSettings,
                btnDatabaseBackup,
                btnRoleAccess
            };

            foreach (Button button in buttons)
            {
                if (button != null)
                {
                    button.BackColor = SidebarButton;
                    button.ForeColor = White;
                }
            }

            if (activeButton != null)
            {
                activeButton.BackColor = White;
                activeButton.ForeColor = DarkBlue;
            }

            RefreshEmailSenderButton();
        }

        private void RefreshEmailSenderButton()
        {
            if (btnEmailSender == null) return;

            if (ServerEmailWorker.IsRunning)
            {
                btnEmailSender.Text = "Stop Email Sender";
                btnEmailSender.BackColor = Green;
                btnEmailSender.ForeColor = White;
            }
            else
            {
                btnEmailSender.Text = "Start Email Sender";
                btnEmailSender.BackColor = Orange;
                btnEmailSender.ForeColor = White;
            }
        }

        private void ShowHome()
        {
            SetActiveButton(btnDashboard);
            RefreshEmailSenderButton();

            mainPanel.Controls.Clear();
            mainPanel.AutoScroll = true;
            mainPanel.Padding = new Padding(30);

            TableLayoutPanel pageLayout = new TableLayoutPanel();
            pageLayout.Dock = DockStyle.Top;
            pageLayout.AutoSize = true;
            pageLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pageLayout.RowCount = 6;
            pageLayout.ColumnCount = 1;

            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 185));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 185));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 250));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 250));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 460));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));

            mainPanel.Controls.Add(pageLayout);

            Panel headerCard = CreateWhiteCard();

            TableLayoutPanel headerLayout = new TableLayoutPanel();
            headerLayout.Dock = DockStyle.Fill;
            headerLayout.RowCount = 3;
            headerLayout.ColumnCount = 2;
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            headerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            headerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            headerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));

            lblTitle = new Label();
            lblTitle.Text = "Super Admin Dashboard";
            lblTitle.Font = new Font("Segoe UI", 25, FontStyle.Bold);
            lblTitle.ForeColor = DarkBlue;
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;

            lblWelcome = new Label();
            lblWelcome.Text = "Welcome, " + fullName;
            lblWelcome.Font = new Font("Segoe UI", 12);
            lblWelcome.ForeColor = GrayText;
            lblWelcome.Dock = DockStyle.Fill;
            lblWelcome.TextAlign = ContentAlignment.MiddleLeft;

            Label serverInfo = new Label();
            serverInfo.Text = "Current Server: " + DbConnection.ServerIp;
            serverInfo.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            serverInfo.ForeColor = MainBlue;
            serverInfo.Dock = DockStyle.Fill;
            serverInfo.TextAlign = ContentAlignment.MiddleLeft;

            Label statusBadge = new Label();
            statusBadge.Text = ServerEmailWorker.IsRunning ? "EMAIL SENDER: RUNNING" : "EMAIL SENDER: STOPPED";
            statusBadge.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            statusBadge.ForeColor = White;
            statusBadge.BackColor = ServerEmailWorker.IsRunning ? Green : Orange;
            statusBadge.Dock = DockStyle.Top;
            statusBadge.Height = 36;
            statusBadge.TextAlign = ContentAlignment.MiddleCenter;
            statusBadge.Margin = new Padding(0, 10, 0, 0);

            headerLayout.Controls.Add(lblTitle, 0, 0);
            headerLayout.Controls.Add(lblWelcome, 0, 1);
            headerLayout.Controls.Add(serverInfo, 0, 2);
            headerLayout.Controls.Add(statusBadge, 1, 0);
            headerLayout.SetRowSpan(statusBadge, 3);

            headerCard.Controls.Add(headerLayout);
            pageLayout.Controls.Add(headerCard, 0, 0);

            Panel roleCard = CreateWhiteCard();

            TableLayoutPanel roleLayout = new TableLayoutPanel();
            roleLayout.Dock = DockStyle.Fill;
            roleLayout.RowCount = 2;
            roleLayout.ColumnCount = 1;
            roleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            roleLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            lblRole = new Label();
            lblRole.Text = "Role: Super Admin";
            lblRole.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblRole.ForeColor = MainBlue;
            lblRole.Dock = DockStyle.Fill;
            lblRole.TextAlign = ContentAlignment.MiddleLeft;

            Label roleDescription = new Label();
            roleDescription.Text =
                "You have full access to administrator management, student voter records, election setup, voting monitoring, results, audit logs, IP settings, database backup, role access checklist, and email verification sender.";
            roleDescription.Font = new Font("Segoe UI", 11);
            roleDescription.ForeColor = GrayText;
            roleDescription.Dock = DockStyle.Fill;
            roleDescription.TextAlign = ContentAlignment.TopLeft;

            roleLayout.Controls.Add(lblRole, 0, 0);
            roleLayout.Controls.Add(roleDescription, 0, 1);

            roleCard.Controls.Add(roleLayout);
            pageLayout.Controls.Add(roleCard, 0, 1);

            TableLayoutPanel firstCards = CreateThreeColumnLayout();

            firstCards.Controls.Add(CreateInfoCard(
                "Election Control",
                "Create, manage, open, and close elections. Keep only one election active at a time to prevent voting conflicts.",
                MainBlue
            ), 0, 0);

            firstCards.Controls.Add(CreateInfoCard(
                "Student Management",
                "Add official student voters, review student registration eligibility, and keep voter records organized.",
                Green
            ), 1, 0);

            firstCards.Controls.Add(CreateInfoCard(
                "Audit Logs",
                "Review login attempts, registration activity, password resets, backups, and important security events.",
                Purple
            ), 2, 0);

            pageLayout.Controls.Add(firstCards, 0, 2);

            TableLayoutPanel secondCards = CreateThreeColumnLayout();

            string emailStatus = ServerEmailWorker.IsRunning
                ? "Email Sender is running. Registration and password reset verification codes can now be sent."
                : "Email Sender is stopped. Start it on the server PC before sending registration or password reset codes.";

            secondCards.Controls.Add(CreateInfoCard(
                "Email Verification",
                emailStatus,
                ServerEmailWorker.IsRunning ? Green : Orange
            ), 0, 0);

            secondCards.Controls.Add(CreateInfoCard(
                "Database Backup",
                "Export the secure_campus_voting database into a .sql backup file without opening phpMyAdmin manually.",
                Color.FromArgb(70, 110, 170)
            ), 1, 0);

            secondCards.Controls.Add(CreateInfoCard(
                "Role Access",
                "Open the checklist to control which features Admin or SuperAdmin roles can access.",
                Color.FromArgb(105, 90, 180)
            ), 2, 0);

            pageLayout.Controls.Add(secondCards, 0, 3);

            Panel notesCard = CreateWhiteCard();

            TableLayoutPanel notesLayout = new TableLayoutPanel();
            notesLayout.Dock = DockStyle.Fill;
            notesLayout.RowCount = 2;
            notesLayout.ColumnCount = 1;
            notesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            notesLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Label infoTitle = new Label();
            infoTitle.Text = "System Notes";
            infoTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            infoTitle.ForeColor = DarkBlue;
            infoTitle.Dock = DockStyle.Fill;
            infoTitle.TextAlign = ContentAlignment.MiddleLeft;

            Label infoText = new Label();
            infoText.Text =
                "• Keep at least one Super Admin account active at all times.\n\n" +
                "• Use Database Backup regularly before changing election records, student records, or administrator accounts.\n\n" +
                "• Start Email Sender on the server PC before sending registration or password reset verification codes.\n\n" +
                "• If you logout while Email Sender is running, it will continue running while the app remains open.\n\n" +
                "• Use Role Access Checklist to control what Admin and SuperAdmin accounts can access.\n\n" +
                "• SuperAdmin will always keep Manage Admins and Role Access permission to prevent lockout.\n\n" +
                "• Use Audit Logs to review important system actions and security events.\n\n" +
                "• Use IP Settings when switching between localhost and server-client setup.";
            infoText.Font = new Font("Segoe UI", 11);
            infoText.ForeColor = GrayText;
            infoText.Dock = DockStyle.Fill;
            infoText.TextAlign = ContentAlignment.TopLeft;

            notesLayout.Controls.Add(infoTitle, 0, 0);
            notesLayout.Controls.Add(infoText, 0, 1);

            notesCard.Controls.Add(notesLayout);
            pageLayout.Controls.Add(notesCard, 0, 4);
        }

        private TableLayoutPanel CreateThreeColumnLayout()
        {
            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 3;
            layout.RowCount = 1;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            return layout;
        }

        private Panel CreateWhiteCard()
        {
            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.BackColor = White;
            panel.Padding = new Padding(28);
            panel.Margin = new Padding(0, 0, 0, 22);
            return panel;
        }

        private Panel CreateInfoCard(string title, string description, Color accentColor)
        {
            Panel card = new Panel();
            card.Dock = DockStyle.Fill;
            card.BackColor = White;
            card.Padding = new Padding(0);
            card.Margin = new Padding(0, 0, 18, 22);

            TableLayoutPanel outerLayout = new TableLayoutPanel();
            outerLayout.Dock = DockStyle.Fill;
            outerLayout.RowCount = 1;
            outerLayout.ColumnCount = 2;
            outerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 10));
            outerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            Panel accent = new Panel();
            accent.BackColor = accentColor;
            accent.Dock = DockStyle.Fill;

            Panel contentPanel = new Panel();
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Padding = new Padding(22, 18, 22, 18);
            contentPanel.BackColor = White;

            TableLayoutPanel cardLayout = new TableLayoutPanel();
            cardLayout.Dock = DockStyle.Fill;
            cardLayout.RowCount = 2;
            cardLayout.ColumnCount = 1;
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Label titleLabel = new Label();
            titleLabel.Text = title;
            titleLabel.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            titleLabel.ForeColor = DarkBlue;
            titleLabel.Dock = DockStyle.Fill;
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;

            Label descLabel = new Label();
            descLabel.Text = description;
            descLabel.Font = new Font("Segoe UI", 10);
            descLabel.ForeColor = GrayText;
            descLabel.Dock = DockStyle.Fill;
            descLabel.TextAlign = ContentAlignment.TopLeft;

            cardLayout.Controls.Add(titleLabel, 0, 0);
            cardLayout.Controls.Add(descLabel, 0, 1);

            contentPanel.Controls.Add(cardLayout);

            outerLayout.Controls.Add(accent, 0, 0);
            outerLayout.Controls.Add(contentPanel, 1, 0);

            card.Controls.Add(outerLayout);

            return card;
        }

        private void BtnDashboard_Click(object sender, EventArgs e)
        {
            ShowHome();
        }

        private void BtnManageAdmins_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnManageAdmins);

            try
            {
                ManageAdminsForm form = new ManageAdminsForm();
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to open Manage Admins:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            ShowHome();
        }

        private void BtnAdminAppeals_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnAdminAppeals);

            try
            {
                AdminAppealReviewForm form = new AdminAppealReviewForm();
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to open Admin Appeals:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            ShowHome();
        }

        private void BtnManageStudents_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnManageStudents);

            try
            {
                ManageStudentsForm form = new ManageStudentsForm();
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to open Manage Students:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            ShowHome();
        }

        private void BtnManageCandidates_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnManageCandidates);

            try
            {
                ManageCandidatesForm form = new ManageCandidatesForm();
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to open Manage Elections:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            ShowHome();
        }

        private void BtnCheckVotingStatus_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnCheckVotingStatus);

            try
            {
                CheckVotingStatusForm form = new CheckVotingStatusForm();
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to open Check Voting Status:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            ShowHome();
        }

        private void BtnViewResults_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnViewResults);

            try
            {
                ResultsForm form = new ResultsForm();
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to open View Results:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            ShowHome();
        }

        private void BtnAuditLogs_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnAuditLogs);

            try
            {
                AuditLogsForm form = new AuditLogsForm();
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to open Audit Logs:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            ShowHome();
        }

        private void BtnDatabaseSettings_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnDatabaseSettings);

            try
            {
                ServerConfigForm form = new ServerConfigForm();
                form.ShowDialog();

                MessageBox.Show(
                    "Database server setting has been updated.\n\n" +
                    "Current Server: " + DbConnection.ServerIp + "\n\n" +
                    "New database actions will now use this server IP.",
                    "Database Settings Updated",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to open IP Settings:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            ShowHome();
        }

        private void BtnDatabaseBackup_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnDatabaseBackup);

            DialogResult confirm = MessageBox.Show(
                "Create a database backup now?\n\n" +
                "This will export the secure_campus_voting database into a .sql file.",
                "Confirm Database Backup",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes)
            {
                ShowHome();
                return;
            }

            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Title = "Save Database Backup";
                saveDialog.Filter = "SQL Backup File (*.sql)|*.sql";
                saveDialog.FileName = DatabaseBackupHelper.GetDefaultBackupFileName();

                if (saveDialog.ShowDialog() != DialogResult.OK)
                {
                    ShowHome();
                    return;
                }

                try
                {
                    DatabaseBackupHelper.BackupDatabase(saveDialog.FileName);

                    MessageBox.Show(
                        "Database backup created successfully!\n\n" +
                        "Saved to:\n" + saveDialog.FileName,
                        "Backup Complete",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Database backup failed:\n\n" + ex.Message,
                        "Backup Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }

            ShowHome();
        }

        private void BtnRoleAccess_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnRoleAccess);

            try
            {
                RoleAccessForm form = new RoleAccessForm();
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to open Role Access Checklist:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            ShowHome();
        }

        private void BtnEmailSender_Click(object sender, EventArgs e)
        {
            try
            {
                if (ServerEmailWorker.IsRunning)
                {
                    ServerEmailWorker.Stop();

                    MessageBox.Show(
                        "Email Sender stopped.",
                        "Email Sender",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    RefreshEmailSenderButton();
                    ShowHome();
                    return;
                }

                string senderEmail = Environment.GetEnvironmentVariable("SCV_EMAIL_ADDRESS") ?? "";
                string senderPassword = Environment.GetEnvironmentVariable("SCV_EMAIL_APP_PASSWORD") ?? "";

                if (string.IsNullOrWhiteSpace(senderEmail) || string.IsNullOrWhiteSpace(senderPassword))
                {
                    MessageBox.Show(
                        "Email sender is not configured on this server PC.\n\n" +
                        "Open CMD and run these commands:\n\n" +
                        "setx SCV_EMAIL_ADDRESS \"yourgmail@gmail.com\"\n" +
                        "setx SCV_EMAIL_APP_PASSWORD \"your_16_character_app_password\"\n\n" +
                        "After that, restart Visual Studio or restart the app.",
                        "Email Sender Not Configured",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    RefreshEmailSenderButton();
                    ShowHome();
                    return;
                }

                ServerEmailWorker.Start();

                MessageBox.Show(
                    "Email Sender started.\n\n" +
                    "This server PC can now send registration and password reset verification codes.",
                    "Email Sender Started",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                RefreshEmailSenderButton();
                ShowHome();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to start or stop Email Sender:\n\n" + ex.Message,
                    "Email Sender Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                RefreshEmailSenderButton();
                ShowHome();
            }
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            string message = "Are you sure you want to logout?";

            if (ServerEmailWorker.IsRunning)
            {
                message =
                    "Email Sender is currently running on this server PC.\n\n" +
                    "If you logout, the Email Sender will continue running while this app remains open.\n\n" +
                    "It will only stop if you close the whole app or login again as Super Admin and click Stop Email Sender.\n\n" +
                    "Are you sure you want to logout?";
            }

            DialogResult confirm = MessageBox.Show(
                message,
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            LoginForm login = new LoginForm();
            login.Show();
            Close();
        }
    }
}