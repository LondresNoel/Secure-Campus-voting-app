using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SecureCampusVoting.Database;
using SecureCampusVoting.Helpers;

namespace SecureCampusVoting
{
    public partial class LoginForm : Form
    {
        private Panel leftPanel;
        private Panel rightPanel;
        private Panel loginCard;

        private Label lblSystemName;
        private Label lblSubtitle;
        private Label lblSecurityText;
        private Label lblCardTitle;
        private Label lblUsername;
        private Label lblPassword;
        private Label lblFooter;

        private TextBox txtUsername;
        private TextBox txtPassword;
        private ComboBox cmbRole;

        private Button btnLogin;
        private Button btnRegister;
        private Button btnDatabaseSettings;
        private Button btnAdminPortal;

        private Button btnShowPassword;
        private LinkLabel lnkChangePassword;

        public LoginForm()
        {
            InitializeComponent();

            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Secure Campus Electoral & Polling Kiosk";
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1100, 720);
            BackColor = Color.White;

            BuildDesign();
        }

        private void BuildDesign()
        {
            Controls.Clear();

            TableLayoutPanel mainLayout = new TableLayoutPanel();
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.ColumnCount = 2;
            mainLayout.RowCount = 1;
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
            Controls.Add(mainLayout);

            BuildLeftPanel();
            BuildRightPanel();

            mainLayout.Controls.Add(leftPanel, 0, 0);
            mainLayout.Controls.Add(rightPanel, 1, 0);
        }

        private void BuildLeftPanel()
        {
            leftPanel = new Panel();
            leftPanel.Dock = DockStyle.Fill;
            leftPanel.BackColor = Color.FromArgb(15, 38, 71);
            leftPanel.Padding = new Padding(55);

            TableLayoutPanel leftLayout = new TableLayoutPanel();
            leftLayout.Dock = DockStyle.Fill;
            leftLayout.RowCount = 5;
            leftLayout.ColumnCount = 1;

            leftLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 120));
            leftLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 230));
            leftLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));
            leftLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            leftLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));

            leftPanel.Controls.Add(leftLayout);

            Label lblIcon = new Label();
            lblIcon.Text = "🗳️";
            lblIcon.Font = new Font("Segoe UI Emoji", 54, FontStyle.Regular);
            lblIcon.ForeColor = Color.White;
            lblIcon.TextAlign = ContentAlignment.MiddleLeft;
            lblIcon.Dock = DockStyle.Fill;
            lblIcon.AutoSize = false;

            lblSystemName = new Label();
            lblSystemName.Text = "Secure Campus\nElectoral & Polling\nKiosk";
            lblSystemName.Font = new Font("Segoe UI", 25, FontStyle.Bold);
            lblSystemName.ForeColor = Color.White;
            lblSystemName.Dock = DockStyle.Fill;
            lblSystemName.TextAlign = ContentAlignment.MiddleLeft;
            lblSystemName.AutoSize = false;

            lblSubtitle = new Label();
            lblSubtitle.Text = "A secure voting platform for campus elections.";
            lblSubtitle.Font = new Font("Segoe UI", 13);
            lblSubtitle.ForeColor = Color.FromArgb(210, 225, 245);
            lblSubtitle.Dock = DockStyle.Fill;
            lblSubtitle.TextAlign = ContentAlignment.TopLeft;
            lblSubtitle.AutoSize = false;

            lblSecurityText = new Label();
            lblSecurityText.Text =
                "Security Features:\n\n" +
                "✓ Student-created password\n" +
                "✓ One student, one vote\n" +
                "✓ Role-based access control\n" +
                "✓ Salted PBKDF2 password hashing\n" +
                "✓ Secure database queries\n" +
                "✓ Admin auto-disable after 6 failed attempts";

            lblSecurityText.Font = new Font("Segoe UI", 12);
            lblSecurityText.ForeColor = Color.FromArgb(230, 238, 250);
            lblSecurityText.Dock = DockStyle.Fill;
            lblSecurityText.TextAlign = ContentAlignment.MiddleLeft;
            lblSecurityText.AutoSize = false;

            Label lblCopyright = new Label();
            lblCopyright.Text = "Asian Development Foundation College";
            lblCopyright.Font = new Font("Segoe UI", 10);
            lblCopyright.ForeColor = Color.FromArgb(180, 200, 225);
            lblCopyright.Dock = DockStyle.Fill;
            lblCopyright.TextAlign = ContentAlignment.BottomLeft;
            lblCopyright.AutoSize = false;

            leftLayout.Controls.Add(lblIcon, 0, 0);
            leftLayout.Controls.Add(lblSystemName, 0, 1);
            leftLayout.Controls.Add(lblSubtitle, 0, 2);
            leftLayout.Controls.Add(lblSecurityText, 0, 3);
            leftLayout.Controls.Add(lblCopyright, 0, 4);
        }

        private void BuildRightPanel()
        {
            rightPanel = new Panel();
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.BackColor = Color.FromArgb(245, 247, 251);
            rightPanel.Padding = new Padding(45);

            TableLayoutPanel wrapper = new TableLayoutPanel();
            wrapper.Dock = DockStyle.Fill;
            wrapper.ColumnCount = 3;
            wrapper.RowCount = 3;

            wrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10));
            wrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80));
            wrapper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10));

            wrapper.RowStyles.Add(new RowStyle(SizeType.Percent, 4));
            wrapper.RowStyles.Add(new RowStyle(SizeType.Percent, 92));
            wrapper.RowStyles.Add(new RowStyle(SizeType.Percent, 4));

            rightPanel.Controls.Add(wrapper);

            loginCard = new Panel();
            loginCard.Dock = DockStyle.Fill;
            loginCard.BackColor = Color.White;
            loginCard.Padding = new Padding(50, 38, 50, 35);
            loginCard.AutoScroll = true;

            wrapper.Controls.Add(loginCard, 1, 1);

            TableLayoutPanel cardLayout = new TableLayoutPanel();
            cardLayout.Dock = DockStyle.Top;
            cardLayout.AutoSize = true;
            cardLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cardLayout.ColumnCount = 1;
            cardLayout.RowCount = 13;

            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 105));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));

            loginCard.Controls.Add(cardLayout);

            lblCardTitle = new Label();
            lblCardTitle.Text = "Student Login";
            lblCardTitle.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            lblCardTitle.ForeColor = Color.FromArgb(25, 35, 55);
            lblCardTitle.Dock = DockStyle.Fill;
            lblCardTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblCardTitle.AutoSize = false;

            Label lblCardSub = new Label();
            lblCardSub.Text = "Enter your Student ID and password to continue.";
            lblCardSub.Font = new Font("Segoe UI", 11);
            lblCardSub.ForeColor = Color.FromArgb(105, 115, 130);
            lblCardSub.Dock = DockStyle.Fill;
            lblCardSub.TextAlign = ContentAlignment.MiddleLeft;
            lblCardSub.AutoSize = false;

            btnAdminPortal = CreateTopButton("Admin / Super Admin");
            btnAdminPortal.Width = 190;
            btnAdminPortal.Height = 40;
            btnAdminPortal.Click += BtnAdminPortal_Click;

            TableLayoutPanel headerLayout = new TableLayoutPanel();
            headerLayout.Dock = DockStyle.Fill;
            headerLayout.ColumnCount = 2;
            headerLayout.RowCount = 1;
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));

            Panel titlePanel = new Panel();
            titlePanel.Dock = DockStyle.Fill;
            titlePanel.Controls.Add(lblCardTitle);

            FlowLayoutPanel adminButtonPanel = new FlowLayoutPanel();
            adminButtonPanel.Dock = DockStyle.Fill;
            adminButtonPanel.FlowDirection = FlowDirection.RightToLeft;
            adminButtonPanel.WrapContents = false;
            adminButtonPanel.Padding = new Padding(0, 25, 0, 0);
            adminButtonPanel.Controls.Add(btnAdminPortal);

            headerLayout.Controls.Add(titlePanel, 0, 0);
            headerLayout.Controls.Add(adminButtonPanel, 1, 0);

            lblUsername = CreateLabel("Username / Student ID");

            txtUsername = new TextBox();
            txtUsername.Font = new Font("Segoe UI", 12);
            txtUsername.BorderStyle = BorderStyle.None;
            txtUsername.Dock = DockStyle.Fill;
            txtUsername.Margin = new Padding(0);

            Panel userWrapper = CreateProfessionalInputWrapper(txtUsername);

            lblPassword = CreateLabel("Password");

            txtPassword = new TextBox();
            txtPassword.Font = new Font("Segoe UI", 12);
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.Dock = DockStyle.Fill;
            txtPassword.Margin = new Padding(0);

            btnShowPassword = new Button();
            btnShowPassword.Text = "👁️";
            btnShowPassword.Font = new Font("Segoe UI", 10);
            btnShowPassword.FlatStyle = FlatStyle.Flat;
            btnShowPassword.FlatAppearance.BorderSize = 0;
            btnShowPassword.Cursor = Cursors.Hand;
            btnShowPassword.Dock = DockStyle.Right;
            btnShowPassword.Width = 45;
            btnShowPassword.BackColor = Color.White;
            btnShowPassword.Margin = new Padding(0);
            btnShowPassword.Click += BtnShowPassword_Click;

            Panel passWrapper = CreateProfessionalPasswordWrapper(txtPassword, btnShowPassword);

            lnkChangePassword = new LinkLabel();
            lnkChangePassword.Text = "Forgot / Change Password?";
            lnkChangePassword.Font = new Font("Segoe UI", 9);
            lnkChangePassword.LinkColor = Color.FromArgb(15, 78, 140);
            lnkChangePassword.ActiveLinkColor = Color.FromArgb(35, 125, 80);
            lnkChangePassword.LinkBehavior = LinkBehavior.HoverUnderline;
            lnkChangePassword.Dock = DockStyle.Fill;
            lnkChangePassword.TextAlign = ContentAlignment.MiddleRight;
            lnkChangePassword.Cursor = Cursors.Hand;
            lnkChangePassword.Margin = new Padding(0, 5, 0, 0);
            lnkChangePassword.Click += LnkChangePassword_Click;

            cmbRole = new ComboBox();
            cmbRole.Items.Add("Student");
            cmbRole.Items.Add("SuperAdmin");
            cmbRole.Items.Add("Admin");
            cmbRole.SelectedIndex = 0;
            cmbRole.Visible = false;

            btnLogin = CreateButton("Login as Student", Color.FromArgb(15, 78, 140), Color.White);
            btnLogin.Click += BtnLogin_Click;

            btnRegister = CreateButton("Student First-Time Registration", Color.FromArgb(232, 238, 247), Color.FromArgb(15, 38, 71));
            btnRegister.Click += BtnRegister_Click;

            btnDatabaseSettings = CreateButton("Server IP", Color.FromArgb(35, 125, 80), Color.White);
            btnDatabaseSettings.Click += BtnDatabaseSettings_Click;

            lblFooter = new Label();
            lblFooter.Text = "Current Server: " + DbConnection.ServerIp + " • Protected voting access";
            lblFooter.Font = new Font("Segoe UI", 9);
            lblFooter.ForeColor = Color.FromArgb(120, 130, 145);
            lblFooter.Dock = DockStyle.Fill;
            lblFooter.TextAlign = ContentAlignment.BottomCenter;
            lblFooter.AutoSize = false;

            cardLayout.Controls.Add(headerLayout, 0, 0);
            cardLayout.Controls.Add(lblCardSub, 0, 1);
            cardLayout.Controls.Add(lblUsername, 0, 2);
            cardLayout.Controls.Add(userWrapper, 0, 3);
            cardLayout.Controls.Add(lblPassword, 0, 4);
            cardLayout.Controls.Add(passWrapper, 0, 5);
            cardLayout.Controls.Add(lnkChangePassword, 0, 6);
            cardLayout.Controls.Add(new Label(), 0, 7);
            cardLayout.Controls.Add(btnLogin, 0, 8);
            cardLayout.Controls.Add(btnRegister, 0, 9);
            cardLayout.Controls.Add(btnDatabaseSettings, 0, 10);
            cardLayout.Controls.Add(new Label(), 0, 11);
            cardLayout.Controls.Add(lblFooter, 0, 12);
        }

        private void BtnAdminPortal_Click(object sender, EventArgs e)
        {
            ShowAdminLoginModal();
        }

        private void ShowAdminLoginModal()
        {
            Form adminModal = new Form();
            adminModal.Text = "Administrator Login";
            adminModal.StartPosition = FormStartPosition.CenterParent;
            adminModal.Size = new Size(680, 700);
            adminModal.MinimumSize = new Size(680, 700);
            adminModal.MaximumSize = new Size(680, 700);
            adminModal.FormBorderStyle = FormBorderStyle.FixedDialog;
            adminModal.MaximizeBox = false;
            adminModal.MinimizeBox = false;
            adminModal.BackColor = Color.FromArgb(245, 247, 251);
            adminModal.ShowInTaskbar = false;

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.RowCount = 2;
            root.ColumnCount = 1;
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 120));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            adminModal.Controls.Add(root);

            Panel header = new Panel();
            header.Dock = DockStyle.Fill;
            header.BackColor = Color.FromArgb(15, 38, 71);
            header.Padding = new Padding(35, 22, 35, 20);

            Label title = new Label();
            title.Text = "Administrator Access";
            title.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            title.ForeColor = Color.White;
            title.Dock = DockStyle.Top;
            title.Height = 52;
            title.TextAlign = ContentAlignment.MiddleLeft;

            Label subtitle = new Label();
            subtitle.Text = "For authorized Admin and SuperAdmin users only.";
            subtitle.Font = new Font("Segoe UI", 10);
            subtitle.ForeColor = Color.FromArgb(210, 225, 245);
            subtitle.Dock = DockStyle.Top;
            subtitle.Height = 30;
            subtitle.TextAlign = ContentAlignment.MiddleLeft;

            header.Controls.Add(subtitle);
            header.Controls.Add(title);
            root.Controls.Add(header, 0, 0);

            Panel content = new Panel();
            content.Dock = DockStyle.Fill;
            content.BackColor = Color.FromArgb(245, 247, 251);
            content.Padding = new Padding(38);
            root.Controls.Add(content, 0, 1);

            Panel card = new Panel();
            card.Dock = DockStyle.Fill;
            card.BackColor = Color.White;
            card.Padding = new Padding(35);
            content.Controls.Add(card);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 9;

            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 75));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            card.Controls.Add(layout);

            Label lblAdminRole = CreateModalLabel("Login Type");

            ComboBox cmbAdminRole = new ComboBox();
            cmbAdminRole.Font = new Font("Segoe UI", 12);
            cmbAdminRole.Dock = DockStyle.Fill;
            cmbAdminRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAdminRole.BackColor = Color.White;
            cmbAdminRole.Margin = new Padding(0, 0, 0, 10);
            cmbAdminRole.Items.Add("SuperAdmin");
            cmbAdminRole.Items.Add("Admin");
            cmbAdminRole.SelectedIndex = 0;

            Label lblAdminUsername = CreateModalLabel("Username");

            TextBox txtAdminUsername = new TextBox();
            txtAdminUsername.Font = new Font("Segoe UI", 12);
            txtAdminUsername.BorderStyle = BorderStyle.None;
            txtAdminUsername.Dock = DockStyle.Fill;
            txtAdminUsername.Margin = new Padding(0);

            Panel usernamePanel = CreateProfessionalInputWrapper(txtAdminUsername);

            Label lblAdminPassword = CreateModalLabel("Password");

            TextBox txtAdminPassword = new TextBox();
            txtAdminPassword.Font = new Font("Segoe UI", 12);
            txtAdminPassword.BorderStyle = BorderStyle.None;
            txtAdminPassword.UseSystemPasswordChar = true;
            txtAdminPassword.Dock = DockStyle.Fill;
            txtAdminPassword.Margin = new Padding(0);

            Button btnAdminShowPassword = new Button();
            btnAdminShowPassword.Text = "👁️";
            btnAdminShowPassword.Font = new Font("Segoe UI", 10);
            btnAdminShowPassword.FlatStyle = FlatStyle.Flat;
            btnAdminShowPassword.FlatAppearance.BorderSize = 0;
            btnAdminShowPassword.Cursor = Cursors.Hand;
            btnAdminShowPassword.Dock = DockStyle.Right;
            btnAdminShowPassword.Width = 45;
            btnAdminShowPassword.BackColor = Color.White;
            btnAdminShowPassword.Margin = new Padding(0);
            btnAdminShowPassword.Click += (s, e) =>
            {
                txtAdminPassword.UseSystemPasswordChar = !txtAdminPassword.UseSystemPasswordChar;
            };

            Panel passwordPanel = CreateProfessionalPasswordWrapper(txtAdminPassword, btnAdminShowPassword);

            TableLayoutPanel buttonLayout = new TableLayoutPanel();
            buttonLayout.Dock = DockStyle.Fill;
            buttonLayout.ColumnCount = 2;
            buttonLayout.RowCount = 1;
            buttonLayout.Padding = new Padding(0, 8, 0, 8);
            buttonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            buttonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            Button btnModalCancel = CreateModalButton("Cancel", Color.FromArgb(232, 238, 247), Color.FromArgb(15, 38, 71));
            btnModalCancel.Margin = new Padding(0, 0, 10, 0);
            btnModalCancel.MinimumSize = new Size(0, 48);
            btnModalCancel.Click += (s, e) =>
            {
                adminModal.Close();
            };

            Button btnModalLogin = CreateModalButton("Login", Color.FromArgb(15, 78, 140), Color.White);
            btnModalLogin.Margin = new Padding(10, 0, 0, 0);
            btnModalLogin.MinimumSize = new Size(0, 48);
            btnModalLogin.Click += (s, e) =>
            {
                string username = txtAdminUsername.Text.Trim();
                string password = txtAdminPassword.Text.Trim();
                string role = cmbAdminRole.Text;

                if (string.IsNullOrWhiteSpace(username) ||
                    string.IsNullOrWhiteSpace(password) ||
                    string.IsNullOrWhiteSpace(role))
                {
                    MessageBox.Show(
                        "Please complete all admin login fields.",
                        "Missing Information",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                bool loggedIn = LoginUser(username, password, role);

                if (loggedIn)
                {
                    adminModal.Close();
                }
            };

            buttonLayout.Controls.Add(btnModalCancel, 0, 0);
            buttonLayout.Controls.Add(btnModalLogin, 1, 0);

            Label modalFooter = new Label();
            modalFooter.Text = "Admin access is protected. Admin accounts are disabled after 6 failed login attempts.";
            modalFooter.Font = new Font("Segoe UI", 9);
            modalFooter.ForeColor = Color.FromArgb(120, 130, 145);
            modalFooter.Dock = DockStyle.Fill;
            modalFooter.TextAlign = ContentAlignment.TopCenter;
            modalFooter.Padding = new Padding(0, 15, 0, 0);

            layout.Controls.Add(lblAdminRole, 0, 0);
            layout.Controls.Add(cmbAdminRole, 0, 1);
            layout.Controls.Add(lblAdminUsername, 0, 2);
            layout.Controls.Add(usernamePanel, 0, 3);
            layout.Controls.Add(lblAdminPassword, 0, 4);
            layout.Controls.Add(passwordPanel, 0, 5);
            layout.Controls.Add(new Label(), 0, 6);
            layout.Controls.Add(buttonLayout, 0, 7);
            layout.Controls.Add(modalFooter, 0, 8);

            adminModal.AcceptButton = btnModalLogin;
            adminModal.CancelButton = btnModalCancel;

            adminModal.ShowDialog(this);
        }

        private void BtnShowPassword_Click(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
        }

        private void LnkChangePassword_Click(object sender, EventArgs e)
        {
            if (!AccessControlHelper.CanAccess("Student", "STUDENT_PASSWORD_RESET"))
            {
                MessageBox.Show(
                    "Password reset is currently disabled for Student accounts.\n\nPlease contact the administrator.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            StudentForgotPasswordForm forgotForm = new StudentForgotPasswordForm();
            forgotForm.ShowDialog();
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

        private Label CreateModalLabel(string text)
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

        private Panel CreateProfessionalInputWrapper(TextBox textBox)
        {
            Panel wrapper = new Panel();
            wrapper.Dock = DockStyle.Fill;
            wrapper.BackColor = Color.White;
            wrapper.BorderStyle = BorderStyle.FixedSingle;
            wrapper.Margin = new Padding(0, 0, 0, 8);
            wrapper.Padding = new Padding(12, 10, 12, 0);

            textBox.BorderStyle = BorderStyle.None;
            textBox.Dock = DockStyle.Fill;
            textBox.Margin = new Padding(0);

            wrapper.Controls.Add(textBox);

            return wrapper;
        }

        private Panel CreateProfessionalPasswordWrapper(TextBox passwordTextBox, Button showButton)
        {
            Panel wrapper = new Panel();
            wrapper.Dock = DockStyle.Fill;
            wrapper.BackColor = Color.White;
            wrapper.BorderStyle = BorderStyle.FixedSingle;
            wrapper.Margin = new Padding(0, 0, 0, 8);
            wrapper.Padding = new Padding(12, 10, 0, 0);

            passwordTextBox.BorderStyle = BorderStyle.None;
            passwordTextBox.Dock = DockStyle.Fill;
            passwordTextBox.Margin = new Padding(0);

            showButton.Dock = DockStyle.Right;
            showButton.Width = 45;
            showButton.BackColor = Color.White;
            showButton.Margin = new Padding(0);

            wrapper.Controls.Add(showButton);
            wrapper.Controls.Add(passwordTextBox);

            return wrapper;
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
            button.Cursor = Cursors.Hand;
            button.FlatAppearance.BorderSize = 0;
            button.Margin = new Padding(0, 5, 0, 5);
            return button;
        }

        private Button CreateTopButton(string text)
        {
            Button button = new Button();
            button.Text = text;
            button.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            button.Width = 175;
            button.Height = 36;
            button.BackColor = Color.FromArgb(232, 238, 247);
            button.ForeColor = Color.FromArgb(15, 38, 71);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
            button.Margin = new Padding(0);
            return button;
        }

        private Button CreateModalButton(string text, Color backColor, Color foreColor)
        {
            Button button = new Button();
            button.Text = text;
            button.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            button.Dock = DockStyle.Fill;
            button.BackColor = backColor;
            button.ForeColor = foreColor;
            button.FlatStyle = FlatStyle.Flat;
            button.Cursor = Cursors.Hand;
            button.FlatAppearance.BorderSize = 0;
            button.Margin = new Padding(0, 5, 0, 5);
            return button;
        }

        private void BtnDatabaseSettings_Click(object sender, EventArgs e)
        {
            ServerConfigForm form = new ServerConfigForm();
            form.ShowDialog();
            lblFooter.Text = "Current Server: " + DbConnection.ServerIp + " • Protected voting access";
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            cmbRole.SelectedItem = "Student";

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Please complete all fields.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            LoginStudent(username, password);
        }

        private bool LoginUser(string username, string password, string role)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT user_id, username, password_hash, role, full_name, is_active,
                               failed_login_attempts, lockout_until
                        FROM users
                        WHERE username = @username
                        AND role = @role";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@role", role);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                reader.Close();

                                InsertAuditLog(conn, "LOGIN_FAILED: Unknown user or wrong role - " + username);

                                MessageBox.Show(
                                    "Invalid username, password, or role.",
                                    "Login Failed",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error
                                );

                                return false;
                            }

                            int userId = Convert.ToInt32(reader["user_id"]);
                            string storedHash = reader["password_hash"].ToString();
                            string loggedRole = reader["role"].ToString();
                            string fullName = reader["full_name"].ToString();
                            bool isActive = Convert.ToInt32(reader["is_active"]) == 1;

                            if (reader["lockout_until"] != DBNull.Value)
                            {
                                DateTime lockoutUntil = Convert.ToDateTime(reader["lockout_until"]);

                                if (lockoutUntil > DateTime.Now)
                                {
                                    reader.Close();

                                    InsertAuditLog(conn, "LOGIN_BLOCKED: Account temporarily locked - " + username);

                                    MessageBox.Show(
                                        "This account is temporarily locked because of too many failed login attempts.\n\nPlease try again later.",
                                        "Account Locked",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning
                                    );

                                    return false;
                                }
                            }

                            bool passwordValid = SecurityHelper.VerifyPassword(password, storedHash);

                            reader.Close();

                            if (!passwordValid)
                            {
                                bool adminDisabledNow = RegisterFailedUserLogin(conn, userId, username, loggedRole);

                                if (adminDisabledNow)
                                {
                                    MessageBox.Show(
                                        "This Admin account has exceeded 6 failed login attempts and has been automatically disabled.\n\n" +
                                        "The Admin may submit an appeal after entering the correct credentials.",
                                        "Admin Account Disabled",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning
                                    );
                                }
                                else
                                {
                                    MessageBox.Show(
                                        "Invalid username, password, or role.",
                                        "Login Failed",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error
                                    );
                                }

                                return false;
                            }

                            if (!isActive)
                            {
                                InsertAuditLog(conn, "DISABLED_ACCOUNT_LOGIN_ATTEMPT: " + loggedRole + " - " + username);

                                if (loggedRole == "Admin")
                                {
                                    DialogResult appealChoice = MessageBox.Show(
                                        "Your Admin account is currently disabled.\n\nWould you like to submit an appeal to the SuperAdmin?",
                                        "Account Disabled",
                                        MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Warning
                                    );

                                    if (appealChoice == DialogResult.Yes)
                                    {
                                        AdminAppealForm appealForm = new AdminAppealForm(userId, username, loggedRole, fullName);
                                        appealForm.ShowDialog(this);
                                    }
                                }
                                else
                                {
                                    MessageBox.Show(
                                        "This account is currently disabled.",
                                        "Account Disabled",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning
                                    );
                                }

                                return false;
                            }

                            ResetUserLoginSecurity(conn, userId);

                            if (SecurityHelper.NeedsPasswordRehash(storedHash))
                            {
                                string newHash = SecurityHelper.CreatePasswordHash(password);

                                string updateHashQuery = "UPDATE users SET password_hash = @passwordHash WHERE user_id = @userId";

                                using (MySqlCommand updateHashCmd = new MySqlCommand(updateHashQuery, conn))
                                {
                                    updateHashCmd.Parameters.AddWithValue("@passwordHash", newHash);
                                    updateHashCmd.Parameters.AddWithValue("@userId", userId);
                                    updateHashCmd.ExecuteNonQuery();
                                }
                            }

                            InsertAuditLog(conn, "LOGIN_SUCCESS: " + loggedRole + " - " + username);

                            if (loggedRole == "SuperAdmin")
                            {
                                SuperAdminDashboard dashboard = new SuperAdminDashboard(fullName);
                                dashboard.Show();
                                Hide();
                                return true;
                            }

                            if (loggedRole == "Admin")
                            {
                                AdminDashboard dashboard = new AdminDashboard(fullName);
                                dashboard.Show();
                                Hide();
                                return true;
                            }

                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Login error:\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return false;
            }
        }

        private bool LoginStudent(string studentNumber, string password)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT student_id, full_name, password_hash,
                               failed_login_attempts, lockout_until
                        FROM students
                        WHERE student_id = @studentNumber
                        AND is_registered = 1
                        AND is_active = 1";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@studentNumber", studentNumber);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                reader.Close();

                                InsertAuditLog(conn, "STUDENT_LOGIN_FAILED: Unknown or unregistered student - " + studentNumber);

                                MessageBox.Show(
                                    "Invalid student login or account not yet registered.",
                                    "Login Failed",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error
                                );

                                return false;
                            }

                            int studentId = Convert.ToInt32(reader["student_id"]);
                            string fullName = reader["full_name"].ToString();
                            string storedHash = reader["password_hash"].ToString();

                            if (reader["lockout_until"] != DBNull.Value)
                            {
                                DateTime lockoutUntil = Convert.ToDateTime(reader["lockout_until"]);

                                if (lockoutUntil > DateTime.Now)
                                {
                                    reader.Close();

                                    InsertAuditLog(conn, "STUDENT_LOGIN_BLOCKED: Account locked - " + studentNumber);

                                    MessageBox.Show(
                                        "This student account is temporarily locked because of too many failed login attempts.\n\nPlease try again later.",
                                        "Account Locked",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning
                                    );

                                    return false;
                                }
                            }

                            bool passwordValid = SecurityHelper.VerifyPassword(password, storedHash);

                            reader.Close();

                            if (!passwordValid)
                            {
                                RegisterFailedStudentLogin(conn, studentId, studentNumber);

                                MessageBox.Show(
                                    "Invalid student login or account not yet registered.",
                                    "Login Failed",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error
                                );

                                return false;
                            }

                            ResetStudentLoginSecurity(conn, studentId);

                            if (SecurityHelper.NeedsPasswordRehash(storedHash))
                            {
                                string newHash = SecurityHelper.CreatePasswordHash(password);

                                string updateHashQuery = "UPDATE students SET password_hash = @passwordHash WHERE student_id = @studentId";

                                using (MySqlCommand updateHashCmd = new MySqlCommand(updateHashQuery, conn))
                                {
                                    updateHashCmd.Parameters.AddWithValue("@passwordHash", newHash);
                                    updateHashCmd.Parameters.AddWithValue("@studentId", studentId);
                                    updateHashCmd.ExecuteNonQuery();
                                }
                            }

                            InsertAuditLog(conn, "STUDENT_LOGIN_SUCCESS: " + studentNumber);

                            if (!AccessControlHelper.CanAccess("Student", "STUDENT_VOTING"))
                            {
                                MessageBox.Show(
                                    "Student voting access is currently disabled.\n\nPlease contact the administrator.",
                                    "Access Denied",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning
                                );

                                InsertAuditLog(conn, "ACCESS_DENIED: Student tried to login to voting - " + studentNumber);
                                return false;
                            }

                            StudentVotingForm votingForm = new StudentVotingForm(studentId, fullName);
                            votingForm.Show();
                            Hide();

                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Student login error:\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return false;
            }
        }

        private bool RegisterFailedUserLogin(MySqlConnection conn, int userId, string username, string role)
        {
            if (role == "Admin")
            {
                string updateQuery = @"
                    UPDATE users
                    SET failed_login_attempts = failed_login_attempts + 1,
                        is_active = CASE
                            WHEN failed_login_attempts + 1 >= 6 THEN 0
                            ELSE is_active
                        END,
                        lockout_until = NULL
                    WHERE user_id = @userId
                    AND role = 'Admin'";

                using (MySqlCommand cmd = new MySqlCommand(updateQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    cmd.ExecuteNonQuery();
                }

                int attempts = 0;
                bool isActive = true;

                string checkQuery = @"
                    SELECT failed_login_attempts, is_active
                    FROM users
                    WHERE user_id = @userId";

                using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@userId", userId);

                    using (MySqlDataReader reader = checkCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            attempts = Convert.ToInt32(reader["failed_login_attempts"]);
                            isActive = Convert.ToInt32(reader["is_active"]) == 1;
                        }
                    }
                }

                if (!isActive)
                {
                    InsertAuditLog(conn, "ADMIN_AUTO_DISABLED_AFTER_6_FAILED_ATTEMPTS: " + username);
                    return true;
                }

                InsertAuditLog(conn, "LOGIN_FAILED: Wrong Admin password - " + username + " Attempt " + attempts + "/6");
                return false;
            }

            string superAdminQuery = @"
                UPDATE users
                SET failed_login_attempts = failed_login_attempts + 1,
                    lockout_until = CASE
                        WHEN failed_login_attempts + 1 >= 6 THEN DATE_ADD(NOW(), INTERVAL 15 MINUTE)
                        ELSE lockout_until
                    END
                WHERE user_id = @userId
                AND role = 'SuperAdmin'";

            using (MySqlCommand cmd = new MySqlCommand(superAdminQuery, conn))
            {
                cmd.Parameters.AddWithValue("@userId", userId);
                cmd.ExecuteNonQuery();
            }

            InsertAuditLog(conn, "LOGIN_FAILED: Wrong SuperAdmin password - " + username);
            return false;
        }

        private void RegisterFailedStudentLogin(MySqlConnection conn, int studentId, string studentNumber)
        {
            string query = @"
                UPDATE students
                SET failed_login_attempts = failed_login_attempts + 1,
                    lockout_until = CASE
                        WHEN failed_login_attempts + 1 >= 5 THEN DATE_ADD(NOW(), INTERVAL 15 MINUTE)
                        ELSE lockout_until
                    END
                WHERE student_id = @studentId";

            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@studentId", studentId);
                cmd.ExecuteNonQuery();
            }

            InsertAuditLog(conn, "STUDENT_LOGIN_FAILED: Wrong password - " + studentNumber);
        }

        private void ResetUserLoginSecurity(MySqlConnection conn, int userId)
        {
            string query = @"
                UPDATE users
                SET failed_login_attempts = 0,
                    lockout_until = NULL,
                    last_login_at = NOW()
                WHERE user_id = @userId";

            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@userId", userId);
                cmd.ExecuteNonQuery();
            }
        }

        private void ResetStudentLoginSecurity(MySqlConnection conn, int studentId)
        {
            string query = @"
                UPDATE students
                SET failed_login_attempts = 0,
                    lockout_until = NULL,
                    last_login_at = NOW()
                WHERE student_id = @studentId";

            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@studentId", studentId);
                cmd.ExecuteNonQuery();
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
                // Do not block login if audit logging fails.
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            if (!AccessControlHelper.CanAccess("Student", "STUDENT_REGISTER"))
            {
                MessageBox.Show(
                    "Student registration is currently disabled.\n\nPlease contact the administrator.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            StudentRegisterForm registerForm = new StudentRegisterForm();
            registerForm.Show();
            Hide();
        }
    }
}