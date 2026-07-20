using System;
using System.Drawing;
using System.Windows.Forms;
using SecureCampusVoting.Helpers;

namespace SecureCampusVoting
{
    public partial class RoleAccessForm : Form
    {
        private TextBox txtSearch;
        private ComboBox cmbCategory;
        private DataGridView dgvPermissions;
        private Label lblStatus;

        private readonly Color DarkBlue = Color.FromArgb(15, 38, 71);
        private readonly Color MainBlue = Color.FromArgb(15, 78, 140);
        private readonly Color PageBg = Color.FromArgb(242, 246, 252);
        private readonly Color White = Color.White;
        private readonly Color Green = Color.FromArgb(35, 125, 80);
        private readonly Color Red = Color.FromArgb(185, 45, 45);
        private readonly Color Orange = Color.FromArgb(210, 130, 35);
        private readonly Color GrayText = Color.FromArgb(70, 80, 95);
        private readonly Color LightBorder = Color.FromArgb(225, 232, 242);

        private readonly string[] roles =
        {
            "SuperAdmin",
            "Admin",
            "Student"
        };

        private PermissionItem[] permissions =
        {
            new PermissionItem("MANAGE_ADMINS", "Manage Admins", "Admin Controls", "Create, update, reset, or disable admin accounts."),
            new PermissionItem("MANAGE_STUDENTS", "Manage Students", "Admin Controls", "Add and manage official student voter records."),

            new PermissionItem("MANAGE_ELECTIONS", "Manage Elections", "Election Controls", "Create, edit, open, and close elections."),
            new PermissionItem("MANAGE_CANDIDATES", "Manage Candidates", "Election Controls", "Add or update candidates for elections."),
            new PermissionItem("CHECK_VOTING_STATUS", "Check Voting Status", "Election Controls", "View which students have voted or not voted."),
            new PermissionItem("VIEW_RESULTS", "View Results", "Election Controls", "View election results."),

            new PermissionItem("AUDIT_LOGS", "Audit Logs", "Security Controls", "View system activity and security logs."),
            new PermissionItem("ROLE_ACCESS", "Role Access Checklist", "Security Controls", "Change what each role can access."),

            new PermissionItem("IP_SETTINGS", "IP Settings", "System Controls", "Change database server IP settings."),
            new PermissionItem("DATABASE_BACKUP", "Database Backup", "System Controls", "Export the database into a backup SQL file."),
            new PermissionItem("EMAIL_SENDER", "Email Sender", "System Controls", "Start or stop the server-side email sender."),

            new PermissionItem("STUDENT_REGISTER", "Student Registration", "Student Controls", "Allow students to create their voting account."),
            new PermissionItem("STUDENT_PASSWORD_RESET", "Student Password Reset", "Student Controls", "Allow students to reset password using email verification."),
            new PermissionItem("STUDENT_VOTING", "Student Voting", "Student Controls", "Allow students to vote in an active election."),
            new PermissionItem("STUDENT_CHECK_STATUS", "Student Check Status", "Student Controls", "Allow students to check their voting status.")
        };

        public RoleAccessForm()
        {
            InitializeComponent();

            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Role Access Checklist";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1200, 780);
            BackColor = PageBg;

            BuildDesign();
            LoadPermissionTable();
        }

        private void BuildDesign()
        {
            Controls.Clear();

            TableLayoutPanel mainLayout = new TableLayoutPanel();
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.RowCount = 4;
            mainLayout.ColumnCount = 1;
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 135));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 95));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 85));
            Controls.Add(mainLayout);

            Panel header = new Panel();
            header.Dock = DockStyle.Fill;
            header.BackColor = DarkBlue;
            header.Padding = new Padding(40, 24, 40, 20);

            Label title = new Label();
            title.Text = "Role-Based Access Checklist";
            title.Font = new Font("Segoe UI", 26, FontStyle.Bold);
            title.ForeColor = White;
            title.Dock = DockStyle.Top;
            title.Height = 60;
            title.TextAlign = ContentAlignment.MiddleLeft;

            Label subtitle = new Label();
            subtitle.Text = "Control feature access for SuperAdmin, Admin, and Student roles.";
            subtitle.Font = new Font("Segoe UI", 12);
            subtitle.ForeColor = Color.FromArgb(210, 225, 245);
            subtitle.Dock = DockStyle.Top;
            subtitle.Height = 35;
            subtitle.TextAlign = ContentAlignment.MiddleLeft;

            header.Controls.Add(subtitle);
            header.Controls.Add(title);
            mainLayout.Controls.Add(header, 0, 0);

            Panel filterPanel = new Panel();
            filterPanel.Dock = DockStyle.Fill;
            filterPanel.BackColor = PageBg;
            filterPanel.Padding = new Padding(40, 18, 40, 12);
            mainLayout.Controls.Add(filterPanel, 0, 1);

            TableLayoutPanel filterLayout = new TableLayoutPanel();
            filterLayout.Dock = DockStyle.Fill;
            filterLayout.RowCount = 1;
            filterLayout.ColumnCount = 5;
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 95));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145));
            filterPanel.Controls.Add(filterLayout);

            Label searchLabel = CreateFilterLabel("Search:");

            txtSearch = new TextBox();
            txtSearch.Font = new Font("Segoe UI", 12);
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Margin = new Padding(0, 6, 20, 6);
            txtSearch.TextChanged += TxtSearch_TextChanged;

            Label categoryLabel = CreateFilterLabel("Filter:");

            cmbCategory = new ComboBox();
            cmbCategory.Font = new Font("Segoe UI", 12);
            cmbCategory.Dock = DockStyle.Fill;
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Margin = new Padding(0, 6, 20, 6);
            cmbCategory.Items.Add("All Features");
            cmbCategory.Items.Add("Admin Controls");
            cmbCategory.Items.Add("Election Controls");
            cmbCategory.Items.Add("Security Controls");
            cmbCategory.Items.Add("System Controls");
            cmbCategory.Items.Add("Student Controls");
            cmbCategory.SelectedIndex = 0;
            cmbCategory.SelectedIndexChanged += CmbCategory_SelectedIndexChanged;

            Button btnClearFilter = CreateButton("Clear Filter", Orange, White);
            btnClearFilter.Click += BtnClearFilter_Click;

            filterLayout.Controls.Add(searchLabel, 0, 0);
            filterLayout.Controls.Add(txtSearch, 1, 0);
            filterLayout.Controls.Add(categoryLabel, 2, 0);
            filterLayout.Controls.Add(cmbCategory, 3, 0);
            filterLayout.Controls.Add(btnClearFilter, 4, 0);

            Panel tablePanel = new Panel();
            tablePanel.Dock = DockStyle.Fill;
            tablePanel.BackColor = PageBg;
            tablePanel.Padding = new Padding(40, 0, 40, 0);
            mainLayout.Controls.Add(tablePanel, 0, 2);

            dgvPermissions = new DataGridView();
            dgvPermissions.Dock = DockStyle.Fill;
            dgvPermissions.BackgroundColor = White;
            dgvPermissions.BorderStyle = BorderStyle.None;
            dgvPermissions.AllowUserToAddRows = false;
            dgvPermissions.AllowUserToDeleteRows = false;
            dgvPermissions.AllowUserToResizeRows = false;
            dgvPermissions.RowHeadersVisible = false;
            dgvPermissions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPermissions.MultiSelect = false;
            dgvPermissions.AutoGenerateColumns = false;
            dgvPermissions.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvPermissions.EnableHeadersVisualStyles = false;
            dgvPermissions.CurrentCellDirtyStateChanged += DgvPermissions_CurrentCellDirtyStateChanged;
            dgvPermissions.CellContentClick += DgvPermissions_CellContentClick;
            dgvPermissions.CellBeginEdit += DgvPermissions_CellBeginEdit;

            dgvPermissions.ColumnHeadersDefaultCellStyle.BackColor = DarkBlue;
            dgvPermissions.ColumnHeadersDefaultCellStyle.ForeColor = White;
            dgvPermissions.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            dgvPermissions.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvPermissions.ColumnHeadersHeight = 48;

            dgvPermissions.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvPermissions.DefaultCellStyle.ForeColor = Color.FromArgb(40, 50, 65);
            dgvPermissions.DefaultCellStyle.BackColor = White;
            dgvPermissions.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 235, 255);
            dgvPermissions.DefaultCellStyle.SelectionForeColor = DarkBlue;
            dgvPermissions.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            dgvPermissions.GridColor = LightBorder;
            dgvPermissions.RowTemplate.Height = 62;

            DataGridViewTextBoxColumn featureColumn = new DataGridViewTextBoxColumn();
            featureColumn.Name = "Feature";
            featureColumn.HeaderText = "Feature";
            featureColumn.ReadOnly = true;
            featureColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            featureColumn.FillWeight = 55;

            DataGridViewCheckBoxColumn superAdminColumn = new DataGridViewCheckBoxColumn();
            superAdminColumn.Name = "SuperAdmin";
            superAdminColumn.HeaderText = "SuperAdmin";
            superAdminColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            superAdminColumn.FillWeight = 15;

            DataGridViewCheckBoxColumn adminColumn = new DataGridViewCheckBoxColumn();
            adminColumn.Name = "Admin";
            adminColumn.HeaderText = "Admin";
            adminColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            adminColumn.FillWeight = 15;

            DataGridViewCheckBoxColumn studentColumn = new DataGridViewCheckBoxColumn();
            studentColumn.Name = "Student";
            studentColumn.HeaderText = "Student";
            studentColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            studentColumn.FillWeight = 15;

            dgvPermissions.Columns.Add(featureColumn);
            dgvPermissions.Columns.Add(superAdminColumn);
            dgvPermissions.Columns.Add(adminColumn);
            dgvPermissions.Columns.Add(studentColumn);

            tablePanel.Controls.Add(dgvPermissions);

            Panel footer = new Panel();
            footer.Dock = DockStyle.Fill;
            footer.BackColor = PageBg;
            footer.Padding = new Padding(40, 12, 40, 18);
            mainLayout.Controls.Add(footer, 0, 3);

            TableLayoutPanel footerLayout = new TableLayoutPanel();
            footerLayout.Dock = DockStyle.Fill;
            footerLayout.RowCount = 1;
            footerLayout.ColumnCount = 5;
            footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165));
            footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165));
            footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 185));
            footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145));
            footer.Controls.Add(footerLayout);

            lblStatus = new Label();
            lblStatus.Text = "Ready.";
            lblStatus.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblStatus.ForeColor = MainBlue;
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;

            Button btnSelectAll = CreateButton("Select All", MainBlue, White);
            btnSelectAll.Click += BtnSelectAll_Click;

            Button btnClearAll = CreateButton("Clear All", Red, White);
            btnClearAll.Click += BtnClearAll_Click;

            Button btnSave = CreateButton("Save Permissions", Green, White);
            btnSave.Click += BtnSave_Click;

            Button btnBack = CreateButton("Back", Color.FromArgb(90, 105, 130), White);
            btnBack.Click += BtnBack_Click;

            footerLayout.Controls.Add(lblStatus, 0, 0);
            footerLayout.Controls.Add(btnSelectAll, 1, 0);
            footerLayout.Controls.Add(btnClearAll, 2, 0);
            footerLayout.Controls.Add(btnSave, 3, 0);
            footerLayout.Controls.Add(btnBack, 4, 0);
        }

        private Label CreateFilterLabel(string text)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            label.ForeColor = DarkBlue;
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleLeft;
            return label;
        }

        private Button CreateButton(string text, Color backColor, Color foreColor)
        {
            Button button = new Button();
            button.Text = text;
            button.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(6);
            button.BackColor = backColor;
            button.ForeColor = foreColor;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
            return button;
        }

        private void LoadPermissionTable()
        {
            dgvPermissions.Rows.Clear();

            string searchText = txtSearch == null ? "" : txtSearch.Text.Trim().ToLower();
            string selectedCategory = "All Features";

            if (cmbCategory != null && cmbCategory.SelectedItem != null)
            {
                selectedCategory = cmbCategory.SelectedItem.ToString();
            }

            foreach (PermissionItem permission in permissions)
            {
                bool matchesCategory =
                    selectedCategory == "All Features" ||
                    permission.Category == selectedCategory;

                bool matchesSearch =
                    string.IsNullOrWhiteSpace(searchText) ||
                    permission.Name.ToLower().Contains(searchText) ||
                    permission.Description.ToLower().Contains(searchText) ||
                    permission.Category.ToLower().Contains(searchText) ||
                    permission.Key.ToLower().Contains(searchText);

                if (!matchesCategory || !matchesSearch)
                {
                    continue;
                }

                bool superAdminAllowed = AccessControlHelper.CanAccess("SuperAdmin", permission.Key);
                bool adminAllowed = AccessControlHelper.CanAccess("Admin", permission.Key);
                bool studentAllowed = AccessControlHelper.CanAccess("Student", permission.Key);

                if (IsProtectedSuperAdminPermission(permission.Key))
                {
                    superAdminAllowed = true;
                }

                if (IsAdminOnlyFeature(permission.Key))
                {
                    studentAllowed = false;
                }

                int rowIndex = dgvPermissions.Rows.Add(
                    permission.Name + "\n" + permission.Description,
                    superAdminAllowed,
                    adminAllowed,
                    studentAllowed
                );

                DataGridViewRow row = dgvPermissions.Rows[rowIndex];
                row.Tag = permission;

                row.Cells["Feature"].Style.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                row.Cells["Feature"].Style.Alignment = DataGridViewContentAlignment.MiddleLeft;

                row.Cells["SuperAdmin"].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                row.Cells["Admin"].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                row.Cells["Student"].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

                if (IsProtectedSuperAdminPermission(permission.Key))
                {
                    row.Cells["SuperAdmin"].ReadOnly = true;
                    row.Cells["SuperAdmin"].Style.BackColor = Color.FromArgb(235, 245, 238);
                    row.Cells["SuperAdmin"].ToolTipText = "Protected permission. SuperAdmin cannot lose this access.";
                }

                if (IsAdminOnlyFeature(permission.Key))
                {
                    row.Cells["Student"].Value = false;
                    row.Cells["Student"].ReadOnly = true;
                    row.Cells["Student"].Style.BackColor = Color.FromArgb(245, 245, 245);
                    row.Cells["Student"].ToolTipText = "Students cannot access admin-only or system-only features.";
                }
            }

            lblStatus.Text = "Showing " + dgvPermissions.Rows.Count + " feature(s).";
            lblStatus.ForeColor = MainBlue;
        }

        private bool IsProtectedSuperAdminPermission(string featureKey)
        {
            return featureKey == "ROLE_ACCESS" || featureKey == "MANAGE_ADMINS";
        }

        private bool IsStudentFeature(string featureKey)
        {
            return featureKey == "STUDENT_REGISTER" ||
                   featureKey == "STUDENT_PASSWORD_RESET" ||
                   featureKey == "STUDENT_VOTING" ||
                   featureKey == "STUDENT_CHECK_STATUS";
        }

        private bool IsAdminOnlyFeature(string featureKey)
        {
            return !IsStudentFeature(featureKey);
        }

        private bool GetCellBool(DataGridViewRow row, string columnName)
        {
            object value = row.Cells[columnName].Value;

            if (value == null || value == DBNull.Value)
            {
                return false;
            }

            return Convert.ToBoolean(value);
        }

        private void DgvPermissions_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvPermissions.IsCurrentCellDirty)
            {
                dgvPermissions.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void DgvPermissions_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string columnName = dgvPermissions.Columns[e.ColumnIndex].Name;
            PermissionItem item = dgvPermissions.Rows[e.RowIndex].Tag as PermissionItem;

            if (item == null) return;

            if (columnName == "SuperAdmin" && IsProtectedSuperAdminPermission(item.Key))
            {
                e.Cancel = true;
                return;
            }

            if (columnName == "Student" && IsAdminOnlyFeature(item.Key))
            {
                e.Cancel = true;
                return;
            }
        }

        private void DgvPermissions_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex < 0) return;

            string columnName = dgvPermissions.Columns[e.ColumnIndex].Name;
            PermissionItem item = dgvPermissions.Rows[e.RowIndex].Tag as PermissionItem;

            if (item == null) return;

            if (columnName == "SuperAdmin" && IsProtectedSuperAdminPermission(item.Key))
            {
                dgvPermissions.Rows[e.RowIndex].Cells["SuperAdmin"].Value = true;

                MessageBox.Show(
                    "SuperAdmin must always keep this permission to avoid being locked out.",
                    "Protected Permission",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            if (columnName == "Student" && IsAdminOnlyFeature(item.Key))
            {
                dgvPermissions.Rows[e.RowIndex].Cells["Student"].Value = false;

                MessageBox.Show(
                    "Students cannot access admin-only or system-only features.",
                    "Protected Permission",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadPermissionTable();
        }

        private void CmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadPermissionTable();
        }

        private void BtnClearFilter_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            cmbCategory.SelectedIndex = 0;
            LoadPermissionTable();
        }

        private void BtnSelectAll_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvPermissions.Rows)
            {
                PermissionItem item = row.Tag as PermissionItem;

                row.Cells["SuperAdmin"].Value = true;
                row.Cells["Admin"].Value = true;

                if (item != null && IsAdminOnlyFeature(item.Key))
                {
                    row.Cells["Student"].Value = false;
                }
                else
                {
                    row.Cells["Student"].Value = true;
                }
            }

            lblStatus.Text = "All visible permissions selected. Click Save Permissions to apply.";
            lblStatus.ForeColor = MainBlue;
        }

        private void BtnClearAll_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvPermissions.Rows)
            {
                PermissionItem item = row.Tag as PermissionItem;

                if (item == null) continue;

                row.Cells["SuperAdmin"].Value = IsProtectedSuperAdminPermission(item.Key);
                row.Cells["Admin"].Value = false;
                row.Cells["Student"].Value = false;
            }

            lblStatus.Text = "Visible permissions cleared. Protected SuperAdmin permissions stayed checked.";
            lblStatus.ForeColor = Red;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            dgvPermissions.EndEdit();

            try
            {
                foreach (DataGridViewRow row in dgvPermissions.Rows)
                {
                    PermissionItem item = row.Tag as PermissionItem;

                    if (item == null) continue;

                    bool superAdminAllowed = GetCellBool(row, "SuperAdmin");
                    bool adminAllowed = GetCellBool(row, "Admin");
                    bool studentAllowed = GetCellBool(row, "Student");

                    if (IsProtectedSuperAdminPermission(item.Key))
                    {
                        superAdminAllowed = true;
                    }

                    if (IsAdminOnlyFeature(item.Key))
                    {
                        studentAllowed = false;
                    }

                    AccessControlHelper.SetPermission("SuperAdmin", item.Key, superAdminAllowed);
                    AccessControlHelper.SetPermission("Admin", item.Key, adminAllowed);
                    AccessControlHelper.SetPermission("Student", item.Key, studentAllowed);
                }

                AccessControlHelper.InsertAuditLog("ROLE_PERMISSIONS_UPDATED: SuperAdmin/Admin/Student");

                lblStatus.Text = "Permissions saved successfully.";
                lblStatus.ForeColor = Green;

                MessageBox.Show(
                    "Role permissions saved successfully.",
                    "Saved",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LoadPermissionTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to save permissions:\n\n" + ex.Message,
                    "Permission Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private class PermissionItem
        {
            public string Key { get; private set; }
            public string Name { get; private set; }
            public string Category { get; private set; }
            public string Description { get; private set; }

            public PermissionItem(string key, string name, string category, string description)
            {
                Key = key;
                Name = name;
                Category = category;
                Description = description;
            }
        }
    }
}