using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SecureCampusVoting.Database;
using SecureCampusVoting.Helpers;

namespace SecureCampusVoting
{
    public partial class ManageAdminsForm : Form
    {
        private TextBox txtAdminId;
        private TextBox txtFullName;
        private TextBox txtPassword;
        private TextBox txtSearch;

        private DataGridView gridAdmins;

        private Label lblStatus;
        private Label lblSelectedAccount;
        private Label lblRoleDisplay;

        private Button btnAdd;
        private Button btnUpdate;
        private Button btnResetPassword;
        private Button btnDisable;
        private Button btnClear;

        private int selectedUserId = 0;
        private string selectedUsername = "";
        private string selectedRole = "";

        private readonly Color DarkBlue = Color.FromArgb(15, 38, 71);
        private readonly Color MainBlue = Color.FromArgb(15, 78, 140);
        private readonly Color LightBlue = Color.FromArgb(232, 238, 247);
        private readonly Color PageBg = Color.FromArgb(242, 246, 252);
        private readonly Color White = Color.White;
        private readonly Color Green = Color.FromArgb(35, 125, 80);
        private readonly Color Red = Color.FromArgb(185, 45, 45);
        private readonly Color Purple = Color.FromArgb(120, 90, 180);
        private readonly Color GrayText = Color.FromArgb(70, 80, 95);
        private readonly Color BorderGray = Color.FromArgb(220, 228, 238);

        public ManageAdminsForm()
        {
            InitializeComponent();

            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Manage Admins";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1400, 850);
            BackColor = PageBg;

            BuildDesign();
            LoadAdmins();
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
            header.Padding = new Padding(44, 25, 44, 20);
            root.Controls.Add(header, 0, 0);

            Label title = new Label();
            title.Text = "Manage Admin Accounts";
            title.Font = new Font("Segoe UI", 26, FontStyle.Bold);
            title.ForeColor = White;
            title.Dock = DockStyle.Top;
            title.Height = 65;
            title.TextAlign = ContentAlignment.MiddleLeft;
            title.AutoSize = false;

            Label subtitle = new Label();
            subtitle.Text = "Create Admin accounts, update details, reset passwords, and safely disable accounts.";
            subtitle.Font = new Font("Segoe UI", 12);
            subtitle.ForeColor = Color.FromArgb(210, 225, 245);
            subtitle.Dock = DockStyle.Top;
            subtitle.Height = 40;
            subtitle.TextAlign = ContentAlignment.MiddleLeft;
            subtitle.AutoSize = false;

            header.Controls.Add(subtitle);
            header.Controls.Add(title);

            TableLayoutPanel content = new TableLayoutPanel();
            content.Dock = DockStyle.Fill;
            content.ColumnCount = 2;
            content.RowCount = 1;
            content.Padding = new Padding(32);
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 560));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.Controls.Add(content, 0, 1);

            Panel formCard = CreateCard();
            formCard.Margin = new Padding(0, 0, 24, 0);
            formCard.AutoScroll = true;
            content.Controls.Add(formCard, 0, 0);

            BuildFormCard(formCard);

            Panel tableCard = CreateCard();
            tableCard.Margin = new Padding(0);
            content.Controls.Add(tableCard, 1, 0);

            BuildTableCard(tableCard);
        }

        private void BuildFormCard(Panel formCard)
        {
            TableLayoutPanel formLayout = new TableLayoutPanel();
            formLayout.Dock = DockStyle.Top;
            formLayout.Height = 890;
            formLayout.ColumnCount = 1;
            formLayout.RowCount = 19;

            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 82));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            formCard.Controls.Add(formLayout);

            Label formTitle = new Label();
            formTitle.Text = "Admin Details";
            formTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            formTitle.ForeColor = DarkBlue;
            formTitle.Dock = DockStyle.Fill;
            formTitle.TextAlign = ContentAlignment.MiddleLeft;
            formTitle.AutoSize = false;

            Panel noticePanel = new Panel();
            noticePanel.Dock = DockStyle.Fill;
            noticePanel.BackColor = Color.FromArgb(245, 249, 255);
            noticePanel.Padding = new Padding(18, 12, 18, 12);
            noticePanel.Margin = new Padding(0, 0, 0, 12);

            Label noticeText = new Label();
            noticeText.Text =
                "Only normal Admin accounts can be added here.\n" +
                "SuperAdmin is protected and cannot be disabled.";
            noticeText.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            noticeText.ForeColor = MainBlue;
            noticeText.Dock = DockStyle.Fill;
            noticeText.TextAlign = ContentAlignment.MiddleLeft;
            noticeText.AutoSize = false;

            noticePanel.Controls.Add(noticeText);

            txtAdminId = CreatePlainTextBox(false);
            Panel adminIdInput = CreateInputWrapper(txtAdminId);

            txtFullName = CreatePlainTextBox(false);
            Panel fullNameInput = CreateInputWrapper(txtFullName);

            txtPassword = CreatePlainTextBox(true);

            Button btnShowPassword = new Button();
            btnShowPassword.Text = "👁️";
            btnShowPassword.Font = new Font("Segoe UI", 9);
            btnShowPassword.Dock = DockStyle.Right;
            btnShowPassword.Width = 48;
            btnShowPassword.BackColor = White;
            btnShowPassword.FlatStyle = FlatStyle.Flat;
            btnShowPassword.FlatAppearance.BorderSize = 0;
            btnShowPassword.Cursor = Cursors.Hand;
            btnShowPassword.Click += BtnShowPassword_Click;

            Panel passwordInput = CreatePasswordWrapper(txtPassword, btnShowPassword);

            lblRoleDisplay = new Label();
            lblRoleDisplay.Text = "Admin";
            lblRoleDisplay.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblRoleDisplay.ForeColor = MainBlue;
            lblRoleDisplay.Dock = DockStyle.Fill;
            lblRoleDisplay.TextAlign = ContentAlignment.MiddleLeft;
            lblRoleDisplay.AutoSize = false;
            lblRoleDisplay.Padding = new Padding(16, 0, 16, 0);
            lblRoleDisplay.BackColor = Color.FromArgb(245, 249, 255);
            lblRoleDisplay.BorderStyle = BorderStyle.FixedSingle;
            lblRoleDisplay.Margin = new Padding(0, 5, 0, 10);

            btnAdd = CreateActionButton("Add Admin", MainBlue, White);
            btnAdd.Click += BtnAdd_Click;

            btnUpdate = CreateActionButton("Update Selected Account", Green, White);
            btnUpdate.Click += BtnUpdate_Click;

            btnResetPassword = CreateActionButton("Reset Password", Purple, White);
            btnResetPassword.Click += BtnResetPassword_Click;

            btnDisable = CreateActionButton("Disable Selected Admin", Red, White);
            btnDisable.Click += BtnDisable_Click;

            btnClear = CreateActionButton("Clear Fields", LightBlue, DarkBlue);
            btnClear.Click += BtnClear_Click;

            lblSelectedAccount = new Label();
            lblSelectedAccount.Text = "No account selected.";
            lblSelectedAccount.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblSelectedAccount.ForeColor = GrayText;
            lblSelectedAccount.Dock = DockStyle.Fill;
            lblSelectedAccount.TextAlign = ContentAlignment.MiddleCenter;
            lblSelectedAccount.AutoSize = false;

            lblStatus = new Label();
            lblStatus.Text = "Ready.";
            lblStatus.Font = new Font("Segoe UI", 9);
            lblStatus.ForeColor = GrayText;
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.TextAlign = ContentAlignment.TopCenter;
            lblStatus.AutoSize = false;

            formLayout.Controls.Add(formTitle, 0, 0);
            formLayout.Controls.Add(noticePanel, 0, 1);

            formLayout.Controls.Add(CreateFieldLabel("Admin ID / Username"), 0, 2);
            formLayout.Controls.Add(adminIdInput, 0, 3);

            formLayout.Controls.Add(CreateFieldLabel("Full Name"), 0, 4);
            formLayout.Controls.Add(fullNameInput, 0, 5);

            formLayout.Controls.Add(CreateFieldLabel("Password"), 0, 6);
            formLayout.Controls.Add(passwordInput, 0, 7);

            formLayout.Controls.Add(CreateFieldLabel("Role"), 0, 8);
            formLayout.Controls.Add(lblRoleDisplay, 0, 9);

            formLayout.Controls.Add(new Label(), 0, 10);

            formLayout.Controls.Add(btnAdd, 0, 11);
            formLayout.Controls.Add(btnUpdate, 0, 12);
            formLayout.Controls.Add(btnResetPassword, 0, 13);
            formLayout.Controls.Add(btnDisable, 0, 14);
            formLayout.Controls.Add(btnClear, 0, 15);

            formLayout.Controls.Add(lblSelectedAccount, 0, 16);
            formLayout.Controls.Add(lblStatus, 0, 17);
        }

        private void BuildTableCard(Panel tableCard)
        {
            TableLayoutPanel tableLayout = new TableLayoutPanel();
            tableLayout.Dock = DockStyle.Fill;
            tableLayout.RowCount = 4;
            tableLayout.ColumnCount = 1;
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 85));
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            tableCard.Controls.Add(tableLayout);

            Label listTitle = new Label();
            listTitle.Text = "Admin and SuperAdmin Accounts";
            listTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            listTitle.ForeColor = DarkBlue;
            listTitle.Dock = DockStyle.Fill;
            listTitle.TextAlign = ContentAlignment.MiddleLeft;
            listTitle.AutoSize = false;

            TableLayoutPanel searchArea = new TableLayoutPanel();
            searchArea.Dock = DockStyle.Fill;
            searchArea.RowCount = 2;
            searchArea.ColumnCount = 1;
            searchArea.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            searchArea.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));

            Label searchLabel = new Label();
            searchLabel.Text = "Search admin accounts";
            searchLabel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            searchLabel.ForeColor = GrayText;
            searchLabel.Dock = DockStyle.Fill;
            searchLabel.TextAlign = ContentAlignment.MiddleLeft;
            searchLabel.AutoSize = false;

            TableLayoutPanel searchLayout = new TableLayoutPanel();
            searchLayout.Dock = DockStyle.Fill;
            searchLayout.RowCount = 1;
            searchLayout.ColumnCount = 3;
            searchLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115));
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115));
            searchLayout.Margin = new Padding(0);

            txtSearch = CreatePlainTextBox(false);
            txtSearch.TextChanged += TxtSearch_TextChanged;

            Panel searchInput = CreateSearchInputWrapper(txtSearch);
            searchInput.Margin = new Padding(0, 0, 14, 0);

            Button btnRefresh = CreateSmallButton("Refresh", MainBlue, White);
            btnRefresh.Margin = new Padding(0, 0, 14, 0);
            btnRefresh.Click += BtnRefresh_Click;

            Button btnBack = CreateSmallButton("Back", Red, White);
            btnBack.Margin = new Padding(0);
            btnBack.Click += BtnBack_Click;

            searchLayout.Controls.Add(searchInput, 0, 0);
            searchLayout.Controls.Add(btnRefresh, 1, 0);
            searchLayout.Controls.Add(btnBack, 2, 0);

            searchArea.Controls.Add(searchLabel, 0, 0);
            searchArea.Controls.Add(searchLayout, 0, 1);

            gridAdmins = new DataGridView();
            gridAdmins.Dock = DockStyle.Fill;
            gridAdmins.ReadOnly = true;
            gridAdmins.AllowUserToAddRows = false;
            gridAdmins.AllowUserToDeleteRows = false;
            gridAdmins.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridAdmins.MultiSelect = false;
            gridAdmins.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridAdmins.BackgroundColor = White;
            gridAdmins.BorderStyle = BorderStyle.None;
            gridAdmins.RowHeadersVisible = false;
            gridAdmins.Font = new Font("Segoe UI", 10);
            gridAdmins.EnableHeadersVisualStyles = false;
            gridAdmins.ColumnHeadersDefaultCellStyle.BackColor = DarkBlue;
            gridAdmins.ColumnHeadersDefaultCellStyle.ForeColor = White;
            gridAdmins.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            gridAdmins.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            gridAdmins.ColumnHeadersHeight = 46;
            gridAdmins.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            gridAdmins.DefaultCellStyle.ForeColor = Color.FromArgb(40, 50, 65);
            gridAdmins.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 235, 255);
            gridAdmins.DefaultCellStyle.SelectionForeColor = DarkBlue;
            gridAdmins.RowTemplate.Height = 40;
            gridAdmins.GridColor = BorderGray;
            gridAdmins.CellClick += GridAdmins_CellClick;
            gridAdmins.CellFormatting += GridAdmins_CellFormatting;

            Panel footerPanel = new Panel();
            footerPanel.Dock = DockStyle.Fill;
            footerPanel.BackColor = Color.FromArgb(245, 249, 255);
            footerPanel.Padding = new Padding(18, 10, 18, 10);

            Label footerText = new Label();
            footerText.Text = "Tip: Disabled Admin accounts can submit an appeal during login. SuperAdmin accounts are protected.";
            footerText.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            footerText.ForeColor = MainBlue;
            footerText.Dock = DockStyle.Fill;
            footerText.TextAlign = ContentAlignment.MiddleLeft;
            footerText.AutoSize = false;

            footerPanel.Controls.Add(footerText);

            tableLayout.Controls.Add(listTitle, 0, 0);
            tableLayout.Controls.Add(searchArea, 0, 1);
            tableLayout.Controls.Add(gridAdmins, 0, 2);
            tableLayout.Controls.Add(footerPanel, 0, 3);
        }

        private Panel CreateCard()
        {
            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.BackColor = White;
            panel.Padding = new Padding(30);
            return panel;
        }

        private Label CreateFieldLabel(string text)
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

        private TextBox CreatePlainTextBox(bool isPassword)
        {
            TextBox textBox = new TextBox();
            textBox.Font = new Font("Segoe UI", 12);
            textBox.BorderStyle = BorderStyle.None;
            textBox.Dock = DockStyle.Fill;
            textBox.Margin = new Padding(0);
            textBox.UseSystemPasswordChar = isPassword;
            return textBox;
        }

        private Panel CreateInputWrapper(TextBox textBox)
        {
            Panel wrapper = new Panel();
            wrapper.Dock = DockStyle.Fill;
            wrapper.BackColor = White;
            wrapper.BorderStyle = BorderStyle.FixedSingle;
            wrapper.Margin = new Padding(0, 5, 0, 10);
            wrapper.Padding = new Padding(14, 11, 14, 0);

            textBox.BorderStyle = BorderStyle.None;
            textBox.Dock = DockStyle.Fill;
            textBox.Margin = new Padding(0);

            wrapper.Controls.Add(textBox);

            return wrapper;
        }

        private Panel CreateSearchInputWrapper(TextBox textBox)
        {
            Panel wrapper = new Panel();
            wrapper.Dock = DockStyle.Fill;
            wrapper.BackColor = White;
            wrapper.BorderStyle = BorderStyle.FixedSingle;
            wrapper.Margin = new Padding(0);
            wrapper.Padding = new Padding(14, 11, 14, 0);

            textBox.BorderStyle = BorderStyle.None;
            textBox.Dock = DockStyle.Fill;
            textBox.Margin = new Padding(0);

            wrapper.Controls.Add(textBox);

            return wrapper;
        }

        private Panel CreatePasswordWrapper(TextBox passwordTextBox, Button showButton)
        {
            Panel wrapper = new Panel();
            wrapper.Dock = DockStyle.Fill;
            wrapper.BackColor = White;
            wrapper.BorderStyle = BorderStyle.FixedSingle;
            wrapper.Margin = new Padding(0, 5, 0, 10);
            wrapper.Padding = new Padding(14, 11, 0, 0);

            passwordTextBox.BorderStyle = BorderStyle.None;
            passwordTextBox.Dock = DockStyle.Fill;
            passwordTextBox.Margin = new Padding(0);

            showButton.Dock = DockStyle.Right;
            showButton.Width = 48;
            showButton.BackColor = White;
            showButton.Margin = new Padding(0);

            wrapper.Controls.Add(showButton);
            wrapper.Controls.Add(passwordTextBox);

            return wrapper;
        }

        private Button CreateActionButton(string text, Color backColor, Color foreColor)
        {
            Button button = new Button();
            button.Text = text;
            button.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(0, 6, 0, 6);
            button.BackColor = backColor;
            button.ForeColor = foreColor;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.TextAlign = ContentAlignment.MiddleCenter;
            button.Cursor = Cursors.Hand;
            button.MinimumSize = new Size(0, 52);
            return button;
        }

        private Button CreateSmallButton(string text, Color backColor, Color foreColor)
        {
            Button button = new Button();
            button.Text = text;
            button.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(0);
            button.BackColor = backColor;
            button.ForeColor = foreColor;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.TextAlign = ContentAlignment.MiddleCenter;
            button.UseVisualStyleBackColor = false;
            button.Cursor = Cursors.Hand;
            return button;
        }

        private void LoadAdmins()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string search = txtSearch == null ? "" : txtSearch.Text.Trim();

                    string query = @"
                        SELECT
                            user_id AS 'ID',
                            username AS 'Admin ID',
                            full_name AS 'Full Name',
                            role AS 'Role',
                            CASE
                                WHEN is_active = 1 THEN 'Active'
                                ELSE 'Disabled'
                            END AS 'Status',
                            failed_login_attempts AS 'Failed Attempts',
                            lockout_until AS 'Lockout Until',
                            last_login_at AS 'Last Login'
                        FROM users
                        WHERE role IN ('Admin', 'SuperAdmin')
                        AND (
                            @search = ''
                            OR username LIKE @searchLike
                            OR full_name LIKE @searchLike
                            OR role LIKE @searchLike
                            OR CASE WHEN is_active = 1 THEN 'Active' ELSE 'Disabled' END LIKE @searchLike
                        )
                        ORDER BY
                            CASE WHEN role = 'SuperAdmin' THEN 0 ELSE 1 END,
                            username ASC";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@search", search);
                        cmd.Parameters.AddWithValue("@searchLike", "%" + search + "%");

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            DataTable table = new DataTable();
                            adapter.Fill(table);
                            gridAdmins.DataSource = table;
                        }
                    }

                    if (gridAdmins.Columns.Contains("ID"))
                    {
                        gridAdmins.Columns["ID"].Visible = false;
                    }

                    if (gridAdmins.Columns.Contains("Admin ID"))
                    {
                        gridAdmins.Columns["Admin ID"].FillWeight = 120;
                    }

                    if (gridAdmins.Columns.Contains("Full Name"))
                    {
                        gridAdmins.Columns["Full Name"].FillWeight = 170;
                    }

                    if (gridAdmins.Columns.Contains("Role"))
                    {
                        gridAdmins.Columns["Role"].FillWeight = 90;
                    }

                    if (gridAdmins.Columns.Contains("Status"))
                    {
                        gridAdmins.Columns["Status"].FillWeight = 90;
                    }

                    if (gridAdmins.Columns.Contains("Failed Attempts"))
                    {
                        gridAdmins.Columns["Failed Attempts"].FillWeight = 90;
                    }

                    selectedUserId = 0;
                    selectedUsername = "";
                    selectedRole = "";

                    ClearFields();

                    lblSelectedAccount.Text = "No account selected.";
                    lblSelectedAccount.ForeColor = GrayText;
                    lblStatus.Text = "Admin list loaded.";
                    lblStatus.ForeColor = GrayText;

                    btnDisable.Enabled = true;
                    btnDisable.BackColor = Red;
                    lblRoleDisplay.Text = "Admin";
                    lblRoleDisplay.ForeColor = MainBlue;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to load admin accounts:\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void GridAdmins_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (gridAdmins.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                string status = e.Value.ToString();

                if (status == "Active")
                {
                    e.CellStyle.ForeColor = Green;
                    e.CellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                }
                else if (status == "Disabled")
                {
                    e.CellStyle.ForeColor = Red;
                    e.CellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                }
            }

            if (gridAdmins.Columns[e.ColumnIndex].Name == "Role" && e.Value != null)
            {
                string role = e.Value.ToString();

                if (role == "SuperAdmin")
                {
                    e.CellStyle.ForeColor = Purple;
                    e.CellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                }
            }
        }

        private void GridAdmins_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = gridAdmins.Rows[e.RowIndex];

            if (row.Cells["ID"].Value == null) return;

            selectedUserId = Convert.ToInt32(row.Cells["ID"].Value);
            selectedUsername = row.Cells["Admin ID"].Value?.ToString() ?? "";
            selectedRole = row.Cells["Role"].Value?.ToString() ?? "";

            txtAdminId.Text = selectedUsername;
            txtFullName.Text = row.Cells["Full Name"].Value?.ToString() ?? "";
            txtPassword.Clear();

            lblRoleDisplay.Text = selectedRole;
            lblRoleDisplay.ForeColor = selectedRole == "SuperAdmin" ? Purple : MainBlue;

            lblSelectedAccount.Text = "Selected: " + selectedUsername + " (" + selectedRole + ")";
            lblSelectedAccount.ForeColor = selectedRole == "SuperAdmin" ? Purple : MainBlue;

            if (selectedRole == "SuperAdmin")
            {
                btnDisable.Enabled = false;
                btnDisable.BackColor = Color.FromArgb(160, 160, 160);

                lblStatus.Text = "SuperAdmin is protected and cannot be disabled.";
                lblStatus.ForeColor = Purple;
            }
            else
            {
                btnDisable.Enabled = true;
                btnDisable.BackColor = Red;

                lblStatus.Text = "Selected Admin account. You can update, reset password, or disable this account.";
                lblStatus.ForeColor = MainBlue;
            }
        }

        private void BtnShowPassword_Click(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            string adminId = txtAdminId.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(adminId))
            {
                MessageBox.Show(
                    "Admin ID / Username is required.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show(
                    "Full name is required.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Password is required.",
                    "Missing Information",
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

            DialogResult confirm = MessageBox.Show(
                "Create this Admin account?\n\n" +
                "Username: " + adminId + "\n" +
                "Full Name: " + fullName + "\n" +
                "Role: Admin",
                "Confirm Add Admin",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                string passwordHash = SecurityHelper.CreatePasswordHash(password);

                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string checkQuery = "SELECT COUNT(*) FROM users WHERE username = @username";

                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@username", adminId);

                        int existing = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (existing > 0)
                        {
                            MessageBox.Show(
                                "This username already exists.",
                                "Duplicate Username",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );
                            return;
                        }
                    }

                    string query = @"
                        INSERT INTO users
                        (username, full_name, password_hash, role, is_active, failed_login_attempts, lockout_until)
                        VALUES
                        (@username, @fullName, @passwordHash, 'Admin', 1, 0, NULL)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", adminId);
                        cmd.Parameters.AddWithValue("@fullName", fullName);
                        cmd.Parameters.AddWithValue("@passwordHash", passwordHash);
                        cmd.ExecuteNonQuery();
                    }

                    InsertAuditLog("Added new Admin account: " + adminId);

                    MessageBox.Show(
                        "Admin account added successfully.",
                        "Account Added",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    LoadAdmins();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to add admin account:\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedUserId == 0)
            {
                MessageBox.Show(
                    "Please select an account first.",
                    "No Account Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            string adminId = txtAdminId.Text.Trim();
            string fullName = txtFullName.Text.Trim();

            if (string.IsNullOrWhiteSpace(adminId))
            {
                MessageBox.Show(
                    "Admin ID / Username is required.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show(
                    "Full name is required.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Update this account?\n\n" +
                "Username: " + adminId + "\n" +
                "Full Name: " + fullName + "\n" +
                "Role: " + selectedRole,
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string checkQuery = @"
                        SELECT COUNT(*)
                        FROM users
                        WHERE username = @username
                        AND user_id <> @userId";

                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@username", adminId);
                        checkCmd.Parameters.AddWithValue("@userId", selectedUserId);

                        int existing = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (existing > 0)
                        {
                            MessageBox.Show(
                                "This username is already used by another account.",
                                "Duplicate Username",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );
                            return;
                        }
                    }

                    string query = @"
                        UPDATE users
                        SET username = @username,
                            full_name = @fullName
                        WHERE user_id = @userId
                        AND role IN ('Admin', 'SuperAdmin')";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", adminId);
                        cmd.Parameters.AddWithValue("@fullName", fullName);
                        cmd.Parameters.AddWithValue("@userId", selectedUserId);
                        cmd.ExecuteNonQuery();
                    }

                    InsertAuditLog("Updated account ID: " + selectedUserId);

                    MessageBox.Show(
                        "Account updated successfully.",
                        "Account Updated",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    LoadAdmins();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to update account:\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void BtnResetPassword_Click(object sender, EventArgs e)
        {
            if (selectedUserId == 0)
            {
                MessageBox.Show(
                    "Please select an account first.",
                    "No Account Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            string password = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Enter the new password in the Password field.",
                    "Missing Password",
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

            DialogResult confirm = MessageBox.Show(
                "Reset password for this account?\n\n" +
                "Username: " + selectedUsername,
                "Confirm Password Reset",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                string passwordHash = SecurityHelper.CreatePasswordHash(password);

                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string query = @"
                        UPDATE users
                        SET password_hash = @passwordHash,
                            failed_login_attempts = 0,
                            lockout_until = NULL
                        WHERE user_id = @userId
                        AND role IN ('Admin', 'SuperAdmin')";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@passwordHash", passwordHash);
                        cmd.Parameters.AddWithValue("@userId", selectedUserId);
                        cmd.ExecuteNonQuery();
                    }

                    InsertAuditLog("Reset password for account ID: " + selectedUserId);

                    MessageBox.Show(
                        "Password reset successfully.",
                        "Password Reset",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    txtPassword.Clear();
                    LoadAdmins();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to reset password:\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void BtnDisable_Click(object sender, EventArgs e)
        {
            if (selectedUserId == 0)
            {
                MessageBox.Show(
                    "Please select an Admin account first.",
                    "No Account Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (selectedRole == "SuperAdmin")
            {
                MessageBox.Show(
                    "SuperAdmin accounts are protected and cannot be disabled.",
                    "Protected SuperAdmin",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Disable this Admin account?\n\n" +
                "Username: " + selectedUsername + "\n\n" +
                "The user will not be able to login, but they can submit an appeal.",
                "Confirm Disable Account",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string query = @"
                        UPDATE users
                        SET is_active = 0
                        WHERE user_id = @userId
                        AND role = 'Admin'";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", selectedUserId);
                        cmd.ExecuteNonQuery();
                    }

                    InsertAuditLog("Disabled Admin account ID: " + selectedUserId + " username: " + selectedUsername);

                    MessageBox.Show(
                        "Admin account disabled successfully.\n\nThe user may submit an appeal during login.",
                        "Account Disabled",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    LoadAdmins();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to disable account:\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            selectedUserId = 0;
            selectedUsername = "";
            selectedRole = "";

            ClearFields();

            if (gridAdmins != null)
            {
                gridAdmins.ClearSelection();
            }

            lblRoleDisplay.Text = "Admin";
            lblRoleDisplay.ForeColor = MainBlue;

            lblSelectedAccount.Text = "No account selected.";
            lblSelectedAccount.ForeColor = GrayText;
            lblStatus.Text = "Fields cleared.";
            lblStatus.ForeColor = GrayText;

            btnDisable.Enabled = true;
            btnDisable.BackColor = Red;
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadAdmins();

            MessageBox.Show(
                "Admin list refreshed.",
                "Refresh",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadAdmins();
        }

        private void ClearFields()
        {
            if (txtAdminId != null) txtAdminId.Clear();
            if (txtFullName != null) txtFullName.Clear();
            if (txtPassword != null) txtPassword.Clear();

            if (lblRoleDisplay != null)
            {
                lblRoleDisplay.Text = "Admin";
                lblRoleDisplay.ForeColor = MainBlue;
            }
        }

        private void InsertAuditLog(string action)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string query = "INSERT INTO audit_logs (action) VALUES (@action)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@action", action);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                // Do not block admin management if audit logging fails.
            }
        }
    }
}