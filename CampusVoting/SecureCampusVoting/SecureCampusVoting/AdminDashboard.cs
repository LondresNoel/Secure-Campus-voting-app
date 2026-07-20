using System;
using System.Drawing;
using System.Windows.Forms;
using SecureCampusVoting.Database;
using SecureCampusVoting.Helpers;

namespace SecureCampusVoting
{
    public partial class AdminDashboard : Form
    {
        private string fullName;

        private Panel mainPanel;
        private FlowLayoutPanel menuPanel;

        private Button btnDashboard;
        private Button btnManageAdmins;
        private Button btnManageStudents;
        private Button btnManageElections;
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
        private readonly Color LightBorder = Color.FromArgb(225, 232, 242);

        private const string CurrentRole = "Admin";

        private FeatureInfo[] featureList =
        {
            new FeatureInfo("MANAGE_ADMINS", "Manage Admins", "Create, update, reset, or disable administrator accounts.", Color.FromArgb(120, 90, 180)),
            new FeatureInfo("MANAGE_STUDENTS", "Manage Students", "Add, update, and manage official student voter records.", Color.FromArgb(15, 78, 140)),
            new FeatureInfo("MANAGE_ELECTIONS", "Manage Elections", "Create, edit, open, and close elections when permitted.", Color.FromArgb(35, 125, 80)),
            new FeatureInfo("MANAGE_CANDIDATES", "Manage Candidates", "Add or update candidates for existing elections.", Color.FromArgb(35, 125, 80)),
            new FeatureInfo("CHECK_VOTING_STATUS", "Voting Status", "Monitor which students have voted or not voted.", Color.FromArgb(90, 105, 130)),
            new FeatureInfo("VIEW_RESULTS", "View Results", "View official election results grouped by position.", Color.FromArgb(120, 90, 150)),
            new FeatureInfo("AUDIT_LOGS", "Audit Logs", "Review login attempts, backups, password resets, and system activity.", Color.FromArgb(120, 90, 180)),
            new FeatureInfo("IP_SETTINGS", "IP Settings", "Change the database server IP for server-client setup.", Color.FromArgb(90, 105, 130)),
            new FeatureInfo("DATABASE_BACKUP", "Database Backup", "Export the database into a .sql backup file.", Color.FromArgb(70, 110, 170)),
            new FeatureInfo("ROLE_ACCESS", "Role Access", "Control role permissions using the access checklist.", Color.FromArgb(105, 90, 180)),
            new FeatureInfo("EMAIL_SENDER", "Email Sender", "Start or stop the email verification sender on the server PC.", Color.FromArgb(210, 130, 35))
        };

        public AdminDashboard()
        {
            InitializeComponent();

            fullName = "Admin";

            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Admin Dashboard";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1280, 780);
            BackColor = PageBg;

            BuildDesign();
            ShowHome();
        }

        public AdminDashboard(string fullName)
        {
            InitializeComponent();

            this.fullName = string.IsNullOrWhiteSpace(fullName) ? "Admin" : fullName;

            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Admin Dashboard";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1280, 780);
            BackColor = PageBg;

            BuildDesign();
            ShowHome();
        }

        private void BuildDesign()
        {
            Controls.Clear();

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.RowCount = 1;
            root.ColumnCount = 2;
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 430));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            Controls.Add(root);

            Panel sidebar = new Panel();
            sidebar.Dock = DockStyle.Fill;
            sidebar.BackColor = DarkBlue;
            sidebar.Padding = new Padding(28, 25, 28, 25);
            root.Controls.Add(sidebar, 0, 0);

            TableLayoutPanel sidebarLayout = new TableLayoutPanel();
            sidebarLayout.Dock = DockStyle.Fill;
            sidebarLayout.RowCount = 3;
            sidebarLayout.ColumnCount = 1;
            sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 165));
            sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            sidebar.Controls.Add(sidebarLayout);

            Panel brandPanel = new Panel();
            brandPanel.Dock = DockStyle.Fill;

            Label brandTitle = new Label();
            brandTitle.Text = "Secure Campus";
            brandTitle.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            brandTitle.ForeColor = White;
            brandTitle.Dock = DockStyle.Top;
            brandTitle.Height = 55;
            brandTitle.TextAlign = ContentAlignment.MiddleLeft;

            Label brandSubtitle = new Label();
            brandSubtitle.Text = "Admin Access Panel";
            brandSubtitle.Font = new Font("Segoe UI", 11);
            brandSubtitle.ForeColor = Color.FromArgb(210, 225, 245);
            brandSubtitle.Dock = DockStyle.Top;
            brandSubtitle.Height = 38;
            brandSubtitle.TextAlign = ContentAlignment.MiddleLeft;

            Label brandBadge = new Label();
            brandBadge.Text = "PERMISSION CONTROLLED";
            brandBadge.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            brandBadge.ForeColor = Color.FromArgb(220, 235, 255);
            brandBadge.BackColor = Color.FromArgb(28, 73, 125);
            brandBadge.Dock = DockStyle.Top;
            brandBadge.Height = 34;
            brandBadge.TextAlign = ContentAlignment.MiddleCenter;

            Label spacer = new Label();
            spacer.Dock = DockStyle.Top;
            spacer.Height = 12;

            brandPanel.Controls.Add(brandBadge);
            brandPanel.Controls.Add(spacer);
            brandPanel.Controls.Add(brandSubtitle);
            brandPanel.Controls.Add(brandTitle);

            sidebarLayout.Controls.Add(brandPanel, 0, 0);

            menuPanel = new FlowLayoutPanel();
            menuPanel.Dock = DockStyle.Fill;
            menuPanel.FlowDirection = FlowDirection.TopDown;
            menuPanel.WrapContents = false;
            menuPanel.AutoScroll = true;
            menuPanel.Padding = new Padding(0, 8, 0, 8);
            sidebarLayout.Controls.Add(menuPanel, 0, 1);

            btnDashboard = CreateMenuButton("Dashboard");
            btnDashboard.Click += BtnDashboard_Click;
            AddMenuButton(btnDashboard);

            if (CanAccess("MANAGE_ADMINS"))
            {
                btnManageAdmins = CreateMenuButton("Manage Admins");
                btnManageAdmins.Click += BtnManageAdmins_Click;
                AddMenuButton(btnManageAdmins);
            }

            if (CanAccess("MANAGE_STUDENTS"))
            {
                btnManageStudents = CreateMenuButton("Manage Students");
                btnManageStudents.Click += BtnManageStudents_Click;
                AddMenuButton(btnManageStudents);
            }

            if (CanAccess("MANAGE_ELECTIONS"))
            {
                btnManageElections = CreateMenuButton("Manage Elections");
                btnManageElections.Click += BtnManageElections_Click;
                AddMenuButton(btnManageElections);
            }

            if (CanAccess("MANAGE_CANDIDATES"))
            {
                btnManageCandidates = CreateMenuButton("Manage Candidates");
                btnManageCandidates.Click += BtnManageCandidates_Click;
                AddMenuButton(btnManageCandidates);
            }

            if (CanAccess("CHECK_VOTING_STATUS"))
            {
                btnCheckVotingStatus = CreateMenuButton("Voting Status");
                btnCheckVotingStatus.Click += BtnCheckVotingStatus_Click;
                AddMenuButton(btnCheckVotingStatus);
            }

            if (CanAccess("VIEW_RESULTS"))
            {
                btnViewResults = CreateMenuButton("View Results");
                btnViewResults.Click += BtnViewResults_Click;
                AddMenuButton(btnViewResults);
            }

            if (CanAccess("AUDIT_LOGS"))
            {
                btnAuditLogs = CreateMenuButton("Audit Logs");
                btnAuditLogs.Click += BtnAuditLogs_Click;
                AddMenuButton(btnAuditLogs);
            }

            if (CanAccess("IP_SETTINGS"))
            {
                btnDatabaseSettings = CreateMenuButton("IP Settings");
                btnDatabaseSettings.Click += BtnDatabaseSettings_Click;
                AddMenuButton(btnDatabaseSettings);
            }

            if (CanAccess("DATABASE_BACKUP"))
            {
                btnDatabaseBackup = CreateMenuButton("Database Backup");
                btnDatabaseBackup.Click += BtnDatabaseBackup_Click;
                AddMenuButton(btnDatabaseBackup);
            }

            if (CanAccess("ROLE_ACCESS"))
            {
                btnRoleAccess = CreateMenuButton("Role Access");
                btnRoleAccess.Click += BtnRoleAccess_Click;
                AddMenuButton(btnRoleAccess);
            }

            if (CanAccess("EMAIL_SENDER"))
            {
                btnEmailSender = CreateMenuButton("Start Email Sender");
                btnEmailSender.Click += BtnEmailSender_Click;
                AddMenuButton(btnEmailSender);
            }

            btnLogout = CreateMenuButton("Logout");
            btnLogout.BackColor = Red;
            btnLogout.ForeColor = White;
            btnLogout.Click += BtnLogout_Click;
            sidebarLayout.Controls.Add(btnLogout, 0, 2);

            mainPanel = new Panel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.BackColor = PageBg;
            mainPanel.Padding = new Padding(35);
            mainPanel.AutoScroll = true;
            root.Controls.Add(mainPanel, 1, 0);

            RefreshEmailSenderButton();
        }

        private Button CreateMenuButton(string text)
        {
            Button button = new Button();
            button.Text = text;
            button.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            button.Height = 54;
            button.Width = 355;
            button.BackColor = SidebarButton;
            button.ForeColor = White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(22, 0, 0, 0);
            button.Cursor = Cursors.Hand;
            button.Margin = new Padding(0, 5, 0, 5);
            return button;
        }

        private void AddMenuButton(Button button)
        {
            button.Width = 355;
            button.Height = 54;
            button.Margin = new Padding(0, 5, 0, 5);
            menuPanel.Controls.Add(button);
        }

        private bool CanAccess(string featureKey)
        {
            return AccessControlHelper.CanAccess(CurrentRole, featureKey);
        }

        private bool RequireAccess(string featureKey, string featureName)
        {
            if (CanAccess(featureKey))
            {
                return true;
            }

            MessageBox.Show(
                "Access denied.\n\nYour role is not allowed to access: " + featureName,
                "Permission Denied",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );

            AccessControlHelper.InsertAuditLog("ACCESS_DENIED: Admin tried to open " + featureKey);
            return false;
        }

        private void SetActiveButton(Button activeButton)
        {
            Button[] buttons =
            {
                btnDashboard,
                btnManageAdmins,
                btnManageStudents,
                btnManageElections,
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

            mainPanel.Controls.Clear();
            mainPanel.AutoScroll = true;
            mainPanel.Padding = new Padding(35);

            TableLayoutPanel page = new TableLayoutPanel();
            page.Dock = DockStyle.Top;
            page.AutoSize = true;
            page.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            page.ColumnCount = 1;
            page.RowCount = 6;
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 190));
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 190));
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 130));
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
            page.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 360));
            mainPanel.Controls.Add(page);

            Panel headerCard = CreateWhiteCard();

            TableLayoutPanel headerLayout = new TableLayoutPanel();
            headerLayout.Dock = DockStyle.Fill;
            headerLayout.RowCount = 3;
            headerLayout.ColumnCount = 2;
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68));
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
            headerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            headerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            headerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));

            Label title = new Label();
            title.Text = "Admin Dashboard";
            title.Font = new Font("Segoe UI", 25, FontStyle.Bold);
            title.ForeColor = DarkBlue;
            title.Dock = DockStyle.Fill;
            title.TextAlign = ContentAlignment.MiddleLeft;

            Label welcome = new Label();
            welcome.Text = "Welcome, " + fullName;
            welcome.Font = new Font("Segoe UI", 12);
            welcome.ForeColor = GrayText;
            welcome.Dock = DockStyle.Fill;
            welcome.TextAlign = ContentAlignment.MiddleLeft;

            Label serverInfo = new Label();
            serverInfo.Text = "Current Server: " + DbConnection.ServerIp;
            serverInfo.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            serverInfo.ForeColor = MainBlue;
            serverInfo.Dock = DockStyle.Fill;
            serverInfo.TextAlign = ContentAlignment.MiddleLeft;

            Label roleBadge = new Label();
            roleBadge.Text = "ROLE: ADMIN";
            roleBadge.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            roleBadge.ForeColor = White;
            roleBadge.BackColor = MainBlue;
            roleBadge.Dock = DockStyle.Top;
            roleBadge.Height = 40;
            roleBadge.TextAlign = ContentAlignment.MiddleCenter;

            headerLayout.Controls.Add(title, 0, 0);
            headerLayout.Controls.Add(welcome, 0, 1);
            headerLayout.Controls.Add(serverInfo, 0, 2);
            headerLayout.Controls.Add(roleBadge, 1, 0);
            headerLayout.SetRowSpan(roleBadge, 3);

            headerCard.Controls.Add(headerLayout);
            page.Controls.Add(headerCard, 0, 0);

            Panel permissionCard = CreateWhiteCard();

            TableLayoutPanel permissionLayout = new TableLayoutPanel();
            permissionLayout.Dock = DockStyle.Fill;
            permissionLayout.RowCount = 2;
            permissionLayout.ColumnCount = 1;
            permissionLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            permissionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Label permissionTitle = new Label();
            permissionTitle.Text = "Permission-Based Access";
            permissionTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            permissionTitle.ForeColor = MainBlue;
            permissionTitle.Dock = DockStyle.Fill;
            permissionTitle.TextAlign = ContentAlignment.MiddleLeft;

            Label permissionDescription = new Label();
            permissionDescription.Text =
                "Only features checked for the Admin role are visible here. If Super Admin removes a permission, the feature will disappear after login refresh.";
            permissionDescription.Font = new Font("Segoe UI", 11);
            permissionDescription.ForeColor = GrayText;
            permissionDescription.Dock = DockStyle.Fill;
            permissionDescription.TextAlign = ContentAlignment.TopLeft;

            permissionLayout.Controls.Add(permissionTitle, 0, 0);
            permissionLayout.Controls.Add(permissionDescription, 0, 1);

            permissionCard.Controls.Add(permissionLayout);
            page.Controls.Add(permissionCard, 0, 1);

            TableLayoutPanel summary = new TableLayoutPanel();
            summary.Dock = DockStyle.Fill;
            summary.ColumnCount = 3;
            summary.RowCount = 1;
            summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));

            summary.Controls.Add(CreateSummaryCard("Allowed Features", CountAllowedFeatures().ToString(), MainBlue), 0, 0);
            summary.Controls.Add(CreateSummaryCard("Email Sender", ServerEmailWorker.IsRunning ? "Running" : "Stopped", ServerEmailWorker.IsRunning ? Green : Orange), 1, 0);
            summary.Controls.Add(CreateSummaryCard("Access Mode", "Controlled", Purple), 2, 0);

            page.Controls.Add(summary, 0, 2);

            Label featureTitle = new Label();
            featureTitle.Text = "Available Features";
            featureTitle.Font = new Font("Segoe UI", 19, FontStyle.Bold);
            featureTitle.ForeColor = DarkBlue;
            featureTitle.Dock = DockStyle.Fill;
            featureTitle.TextAlign = ContentAlignment.MiddleLeft;
            page.Controls.Add(featureTitle, 0, 3);

            TableLayoutPanel featureRows = new TableLayoutPanel();
            featureRows.Dock = DockStyle.Top;
            featureRows.AutoSize = true;
            featureRows.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            featureRows.ColumnCount = 1;

            int row = 0;

            foreach (FeatureInfo feature in featureList)
            {
                if (CanAccess(feature.Key))
                {
                    featureRows.RowStyles.Add(new RowStyle(SizeType.Absolute, 125));
                    featureRows.Controls.Add(CreateFeatureRow(feature.Title, feature.Description, feature.AccentColor), 0, row);
                    row++;
                }
            }

            if (row == 0)
            {
                featureRows.RowStyles.Add(new RowStyle(SizeType.Absolute, 135));
                featureRows.Controls.Add(CreateFeatureRow(
                    "No Features Assigned",
                    "This Admin role currently has no checked permissions. Ask the Super Admin to update the Role Access Checklist.",
                    Red
                ), 0, row);
                row++;
            }

            featureRows.RowCount = row;
            page.Controls.Add(featureRows, 0, 4);

            Panel notesCard = CreateWhiteCard();

            TableLayoutPanel notesLayout = new TableLayoutPanel();
            notesLayout.Dock = DockStyle.Fill;
            notesLayout.RowCount = 2;
            notesLayout.ColumnCount = 1;
            notesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            notesLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Label notesTitle = new Label();
            notesTitle.Text = "Admin Permission Notes";
            notesTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            notesTitle.ForeColor = DarkBlue;
            notesTitle.Dock = DockStyle.Fill;
            notesTitle.TextAlign = ContentAlignment.MiddleLeft;

            Label notesText = new Label();
            notesText.Text =
                "• The sidebar and feature list follow the Role Access Checklist.\n\n" +
                "• If permissions are changed while this dashboard is open, logout and login again to refresh.\n\n" +
                "• Denied access attempts are saved in Audit Logs.\n\n" +
                "• Database Backup and Email Sender should normally be used only on the server PC.\n\n" +
                "• Super Admin controls all role permissions.";
            notesText.Font = new Font("Segoe UI", 11);
            notesText.ForeColor = GrayText;
            notesText.Dock = DockStyle.Fill;
            notesText.TextAlign = ContentAlignment.TopLeft;

            notesLayout.Controls.Add(notesTitle, 0, 0);
            notesLayout.Controls.Add(notesText, 0, 1);

            notesCard.Controls.Add(notesLayout);
            page.Controls.Add(notesCard, 0, 5);
        }

        private int CountAllowedFeatures()
        {
            int count = 0;

            foreach (FeatureInfo feature in featureList)
            {
                if (CanAccess(feature.Key))
                {
                    count++;
                }
            }

            return count;
        }

        private Panel CreateWhiteCard()
        {
            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.BackColor = White;
            panel.Padding = new Padding(30);
            panel.Margin = new Padding(0, 0, 0, 22);
            return panel;
        }

        private Panel CreateSummaryCard(string title, string value, Color accentColor)
        {
            Panel card = new Panel();
            card.Dock = DockStyle.Fill;
            card.BackColor = White;
            card.Margin = new Padding(0, 0, 18, 22);
            card.Padding = new Padding(0);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 2;
            layout.RowCount = 1;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 10));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            Panel accent = new Panel();
            accent.BackColor = accentColor;
            accent.Dock = DockStyle.Fill;

            TableLayoutPanel textLayout = new TableLayoutPanel();
            textLayout.Dock = DockStyle.Fill;
            textLayout.Padding = new Padding(20, 12, 20, 12);
            textLayout.RowCount = 2;
            textLayout.ColumnCount = 1;
            textLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            textLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Label titleLabel = new Label();
            titleLabel.Text = title;
            titleLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            titleLabel.ForeColor = GrayText;
            titleLabel.Dock = DockStyle.Fill;
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;

            Label valueLabel = new Label();
            valueLabel.Text = value;
            valueLabel.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            valueLabel.ForeColor = DarkBlue;
            valueLabel.Dock = DockStyle.Fill;
            valueLabel.TextAlign = ContentAlignment.MiddleLeft;

            textLayout.Controls.Add(titleLabel, 0, 0);
            textLayout.Controls.Add(valueLabel, 0, 1);

            layout.Controls.Add(accent, 0, 0);
            layout.Controls.Add(textLayout, 1, 0);

            card.Controls.Add(layout);
            return card;
        }

        private Panel CreateFeatureRow(string title, string description, Color accentColor)
        {
            Panel rowPanel = new Panel();
            rowPanel.Dock = DockStyle.Fill;
            rowPanel.BackColor = White;
            rowPanel.Margin = new Padding(0, 0, 0, 16);
            rowPanel.Padding = new Padding(0);
            rowPanel.BorderStyle = BorderStyle.FixedSingle;

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 2;
            layout.RowCount = 1;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 12));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            Panel accent = new Panel();
            accent.BackColor = accentColor;
            accent.Dock = DockStyle.Fill;

            TableLayoutPanel content = new TableLayoutPanel();
            content.Dock = DockStyle.Fill;
            content.Padding = new Padding(25, 15, 25, 15);
            content.RowCount = 2;
            content.ColumnCount = 1;
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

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

            content.Controls.Add(titleLabel, 0, 0);
            content.Controls.Add(descLabel, 0, 1);

            layout.Controls.Add(accent, 0, 0);
            layout.Controls.Add(content, 1, 0);

            rowPanel.Controls.Add(layout);
            return rowPanel;
        }

        private void BtnDashboard_Click(object sender, EventArgs e)
        {
            ShowHome();
        }

        private void BtnManageAdmins_Click(object sender, EventArgs e)
        {
            if (!RequireAccess("MANAGE_ADMINS", "Manage Admins")) return;

            SetActiveButton(btnManageAdmins);

            try
            {
                ManageAdminsForm form = new ManageAdminsForm();
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to open Manage Admins:\n\n" + ex.Message);
            }

            ShowHome();
        }

        private void BtnManageStudents_Click(object sender, EventArgs e)
        {
            if (!RequireAccess("MANAGE_STUDENTS", "Manage Students")) return;

            SetActiveButton(btnManageStudents);

            try
            {
                ManageStudentsForm form = new ManageStudentsForm();
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to open Manage Students:\n\n" + ex.Message);
            }

            ShowHome();
        }

        private void BtnManageElections_Click(object sender, EventArgs e)
        {
            if (!RequireAccess("MANAGE_ELECTIONS", "Manage Elections")) return;

            SetActiveButton(btnManageElections);

            try
            {
                ManageCandidatesForm form = new ManageCandidatesForm();
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to open Manage Elections:\n\n" + ex.Message);
            }

            ShowHome();
        }

        private void BtnManageCandidates_Click(object sender, EventArgs e)
        {
            if (!RequireAccess("MANAGE_CANDIDATES", "Manage Candidates")) return;

            SetActiveButton(btnManageCandidates);

            try
            {
                ManageCandidatesForm form = new ManageCandidatesForm(true);
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to open Manage Candidates:\n\n" + ex.Message);
            }

            ShowHome();
        }

        private void BtnCheckVotingStatus_Click(object sender, EventArgs e)
        {
            if (!RequireAccess("CHECK_VOTING_STATUS", "Check Voting Status")) return;

            SetActiveButton(btnCheckVotingStatus);

            try
            {
                CheckVotingStatusForm form = new CheckVotingStatusForm();
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to open Check Voting Status:\n\n" + ex.Message);
            }

            ShowHome();
        }

        private void BtnViewResults_Click(object sender, EventArgs e)
        {
            if (!RequireAccess("VIEW_RESULTS", "View Results")) return;

            SetActiveButton(btnViewResults);

            try
            {
                ResultsForm form = new ResultsForm();
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to open View Results:\n\n" + ex.Message);
            }

            ShowHome();
        }

        private void BtnAuditLogs_Click(object sender, EventArgs e)
        {
            if (!RequireAccess("AUDIT_LOGS", "Audit Logs")) return;

            SetActiveButton(btnAuditLogs);

            try
            {
                AuditLogsForm form = new AuditLogsForm();
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to open Audit Logs:\n\n" + ex.Message);
            }

            ShowHome();
        }

        private void BtnDatabaseSettings_Click(object sender, EventArgs e)
        {
            if (!RequireAccess("IP_SETTINGS", "IP Settings")) return;

            SetActiveButton(btnDatabaseSettings);

            try
            {
                ServerConfigForm form = new ServerConfigForm();
                form.ShowDialog();

                MessageBox.Show(
                    "Database server setting has been updated.\n\nCurrent Server: " + DbConnection.ServerIp,
                    "Database Settings Updated",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to open IP Settings:\n\n" + ex.Message);
            }

            ShowHome();
        }

        private void BtnDatabaseBackup_Click(object sender, EventArgs e)
        {
            if (!RequireAccess("DATABASE_BACKUP", "Database Backup")) return;

            SetActiveButton(btnDatabaseBackup);

            DialogResult confirm = MessageBox.Show(
                "Create a database backup now?",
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
                        "Database backup created successfully!\n\nSaved to:\n" + saveDialog.FileName,
                        "Backup Complete",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database backup failed:\n\n" + ex.Message);
                }
            }

            ShowHome();
        }

        private void BtnRoleAccess_Click(object sender, EventArgs e)
        {
            if (!RequireAccess("ROLE_ACCESS", "Role Access")) return;

            SetActiveButton(btnRoleAccess);

            try
            {
                RoleAccessForm form = new RoleAccessForm();
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to open Role Access:\n\n" + ex.Message);
            }

            BuildDesign();
            ShowHome();
        }

        private void BtnEmailSender_Click(object sender, EventArgs e)
        {
            if (!RequireAccess("EMAIL_SENDER", "Email Sender")) return;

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
                        "Email sender is not configured on this PC.\n\nOnly the server PC should start the Email Sender.",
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
                    "Email Sender started.",
                    "Email Sender Started",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                RefreshEmailSenderButton();
                ShowHome();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Email Sender error:\n\n" + ex.Message);
            }
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to logout?",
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

        private class FeatureInfo
        {
            public string Key { get; private set; }
            public string Title { get; private set; }
            public string Description { get; private set; }
            public Color AccentColor { get; private set; }

            public FeatureInfo(string key, string title, string description, Color accentColor)
            {
                Key = key;
                Title = title;
                Description = description;
                AccentColor = accentColor;
            }
        }
    }
}