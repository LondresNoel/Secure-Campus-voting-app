using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SecureCampusVoting.Database;

namespace SecureCampusVoting
{
    public partial class AuditLogsForm : Form
    {
        private DataGridView gridLogs;
        private TextBox txtSearch;
        private ComboBox cmbFilter;
        private Label lblTotalLogs;

        private string logIdColumn = "";
        private string actionColumn = "";
        private string dateColumn = "";

        private readonly Color DarkBlue = Color.FromArgb(15, 38, 71);
        private readonly Color MainBlue = Color.FromArgb(15, 78, 140);
        private readonly Color PageBg = Color.FromArgb(245, 247, 251);
        private readonly Color White = Color.White;
        private readonly Color Red = Color.FromArgb(180, 45, 45);
        private readonly Color Green = Color.FromArgb(35, 125, 80);
        private readonly Color GrayText = Color.FromArgb(70, 80, 95);

        public AuditLogsForm()
        {
            InitializeComponent();

            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Audit Logs";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1100, 720);
            BackColor = PageBg;

            DetectAuditLogColumns();
            BuildDesign();
            LoadLogs();
        }

        private void DetectAuditLogColumns()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    if (ColumnExists(conn, "audit_logs", "log_id"))
                        logIdColumn = "log_id";
                    else if (ColumnExists(conn, "audit_logs", "id"))
                        logIdColumn = "id";
                    else if (ColumnExists(conn, "audit_logs", "audit_id"))
                        logIdColumn = "audit_id";

                    if (ColumnExists(conn, "audit_logs", "action"))
                        actionColumn = "action";
                    else if (ColumnExists(conn, "audit_logs", "activity"))
                        actionColumn = "activity";
                    else if (ColumnExists(conn, "audit_logs", "description"))
                        actionColumn = "description";
                    else if (ColumnExists(conn, "audit_logs", "log_action"))
                        actionColumn = "log_action";

                    if (ColumnExists(conn, "audit_logs", "created_at"))
                        dateColumn = "created_at";
                    else if (ColumnExists(conn, "audit_logs", "log_date"))
                        dateColumn = "log_date";
                    else if (ColumnExists(conn, "audit_logs", "date_created"))
                        dateColumn = "date_created";
                    else if (ColumnExists(conn, "audit_logs", "timestamp"))
                        dateColumn = "timestamp";
                }

                if (string.IsNullOrWhiteSpace(actionColumn))
                {
                    MessageBox.Show(
                        "Your audit_logs table needs an action column.\n\nAccepted names:\naction, activity, description, log_action",
                        "Missing Column",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to check audit_logs table:\n\n" + ex.Message);
            }
        }

        private bool ColumnExists(MySqlConnection conn, string tableName, string columnName)
        {
            string query = @"
                SELECT COUNT(*)
                FROM INFORMATION_SCHEMA.COLUMNS
                WHERE TABLE_SCHEMA = DATABASE()
                AND TABLE_NAME = @tableName
                AND COLUMN_NAME = @columnName";

            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@tableName", tableName);
                cmd.Parameters.AddWithValue("@columnName", columnName);

                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }

        private string Col(string columnName)
        {
            return "`" + columnName + "`";
        }

        private bool HasRequiredColumns()
        {
            if (string.IsNullOrWhiteSpace(actionColumn))
            {
                MessageBox.Show(
                    "Cannot load audit logs because the action column was not found.\n\n" +
                    "Please make sure your audit_logs table has one of these columns:\n" +
                    "action, activity, description, log_action",
                    "Missing Column",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return false;
            }

            return true;
        }

        private void BuildDesign()
        {
            Controls.Clear();

            TableLayoutPanel mainLayout = new TableLayoutPanel();
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.RowCount = 3;
            mainLayout.ColumnCount = 1;
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 155));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 150));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(mainLayout);

            Panel header = new Panel();
            header.Dock = DockStyle.Fill;
            header.BackColor = DarkBlue;
            header.Padding = new Padding(40, 25, 40, 20);

            Label title = new Label();
            title.Text = "Audit Logs";
            title.Font = new Font("Segoe UI", 26, FontStyle.Bold);
            title.ForeColor = White;
            title.Dock = DockStyle.Top;
            title.Height = 75;
            title.TextAlign = ContentAlignment.MiddleLeft;

            Label subtitle = new Label();
            subtitle.Text = "Track important system actions performed by admins and super admins.";
            subtitle.Font = new Font("Segoe UI", 12);
            subtitle.ForeColor = Color.FromArgb(210, 225, 245);
            subtitle.Dock = DockStyle.Top;
            subtitle.Height = 45;
            subtitle.TextAlign = ContentAlignment.MiddleLeft;

            header.Controls.Add(subtitle);
            header.Controls.Add(title);
            mainLayout.Controls.Add(header, 0, 0);

            Panel filterCard = new Panel();
            filterCard.Dock = DockStyle.Fill;
            filterCard.BackColor = White;
            filterCard.Padding = new Padding(35, 22, 35, 22);
            filterCard.Margin = new Padding(30, 25, 30, 10);
            mainLayout.Controls.Add(filterCard, 0, 1);

            TableLayoutPanel filterLayout = new TableLayoutPanel();
            filterLayout.Dock = DockStyle.Fill;
            filterLayout.RowCount = 2;
            filterLayout.ColumnCount = 5;
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13));
            filterLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            filterLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            filterCard.Controls.Add(filterLayout);

            filterLayout.Controls.Add(CreateLabel("Search Action"), 0, 0);
            filterLayout.Controls.Add(CreateLabel("Filter"), 1, 0);

            txtSearch = CreateTextBox();
            txtSearch.TextChanged += TxtSearch_TextChanged;
            filterLayout.Controls.Add(txtSearch, 0, 1);

            cmbFilter = CreateComboBox();
            cmbFilter.Items.Add("All Logs");
            cmbFilter.Items.Add("Admin");
            cmbFilter.Items.Add("Student");
            cmbFilter.Items.Add("Candidate");
            cmbFilter.Items.Add("Election");
            cmbFilter.Items.Add("Party List");
            cmbFilter.Items.Add("Position");
            cmbFilter.Items.Add("Password");
            cmbFilter.SelectedIndex = 0;
            cmbFilter.SelectedIndexChanged += CmbFilter_SelectedIndexChanged;
            filterLayout.Controls.Add(cmbFilter, 1, 1);

            Button btnRefresh = CreateButton("Refresh", MainBlue, White);
            btnRefresh.Click += BtnRefresh_Click;
            filterLayout.Controls.Add(btnRefresh, 2, 1);

            Button btnClear = CreateButton("Clear Filters", Green, White);
            btnClear.Click += BtnClear_Click;
            filterLayout.Controls.Add(btnClear, 3, 1);

            Button btnBack = CreateButton("Back", Red, White);
            btnBack.Click += BtnBack_Click;
            filterLayout.Controls.Add(btnBack, 4, 1);

            Panel tableCard = new Panel();
            tableCard.Dock = DockStyle.Fill;
            tableCard.BackColor = White;
            tableCard.Padding = new Padding(25);
            tableCard.Margin = new Padding(30, 10, 30, 30);
            mainLayout.Controls.Add(tableCard, 0, 2);

            TableLayoutPanel tableLayout = new TableLayoutPanel();
            tableLayout.Dock = DockStyle.Fill;
            tableLayout.RowCount = 3;
            tableLayout.ColumnCount = 1;
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
            tableCard.Controls.Add(tableLayout);

            Label listTitle = new Label();
            listTitle.Text = "System Activity History";
            listTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            listTitle.ForeColor = DarkBlue;
            listTitle.Dock = DockStyle.Fill;
            listTitle.TextAlign = ContentAlignment.MiddleLeft;
            tableLayout.Controls.Add(listTitle, 0, 0);

            gridLogs = new DataGridView();
            gridLogs.Dock = DockStyle.Fill;
            gridLogs.ReadOnly = true;
            gridLogs.AllowUserToAddRows = false;
            gridLogs.AllowUserToDeleteRows = false;
            gridLogs.AllowUserToResizeRows = false;
            gridLogs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridLogs.MultiSelect = false;
            gridLogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridLogs.BackgroundColor = White;
            gridLogs.BorderStyle = BorderStyle.None;
            gridLogs.RowHeadersVisible = false;
            gridLogs.Font = new Font("Segoe UI", 10);
            gridLogs.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            gridLogs.ColumnHeadersHeight = 42;
            gridLogs.RowTemplate.Height = 38;
            gridLogs.EnableHeadersVisualStyles = false;
            gridLogs.ColumnHeadersDefaultCellStyle.BackColor = DarkBlue;
            gridLogs.ColumnHeadersDefaultCellStyle.ForeColor = White;
            gridLogs.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 238, 247);
            gridLogs.DefaultCellStyle.SelectionForeColor = Color.Black;
            tableLayout.Controls.Add(gridLogs, 0, 1);

            lblTotalLogs = new Label();
            lblTotalLogs.Text = "Total Logs: 0";
            lblTotalLogs.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblTotalLogs.ForeColor = GrayText;
            lblTotalLogs.Dock = DockStyle.Fill;
            lblTotalLogs.TextAlign = ContentAlignment.MiddleLeft;
            tableLayout.Controls.Add(lblTotalLogs, 0, 2);
        }

        private Label CreateLabel(string text)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            label.ForeColor = GrayText;
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.BottomLeft;
            return label;
        }

        private TextBox CreateTextBox()
        {
            TextBox textBox = new TextBox();
            textBox.Font = new Font("Segoe UI", 11);
            textBox.Dock = DockStyle.Fill;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            return textBox;
        }

        private ComboBox CreateComboBox()
        {
            ComboBox comboBox = new ComboBox();
            comboBox.Font = new Font("Segoe UI", 11);
            comboBox.Dock = DockStyle.Fill;
            comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            return comboBox;
        }

        private Button CreateButton(string text, Color backColor, Color foreColor)
        {
            Button button = new Button();
            button.Text = text;
            button.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            button.Dock = DockStyle.Fill;
            button.Height = 48;
            button.Margin = new Padding(10, 0, 0, 0);
            button.BackColor = backColor;
            button.ForeColor = foreColor;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
            return button;
        }

        private void LoadLogs()
        {
            if (!HasRequiredColumns())
            {
                ClearTable();
                return;
            }

            try
            {
                string searchText = txtSearch != null ? txtSearch.Text.Trim() : "";
                string filterText = cmbFilter != null && cmbFilter.SelectedItem != null ? cmbFilter.SelectedItem.ToString() : "All Logs";

                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string idSelect = string.IsNullOrWhiteSpace(logIdColumn)
                        ? "0 AS `ID`"
                        : Col(logIdColumn) + " AS `ID`";

                    string dateSelect = string.IsNullOrWhiteSpace(dateColumn)
                        ? "'' AS `Date/Time`"
                        : Col(dateColumn) + " AS `Date/Time`";

                    string orderBy = string.IsNullOrWhiteSpace(dateColumn)
                        ? "ORDER BY `ID` DESC"
                        : "ORDER BY " + Col(dateColumn) + " DESC";

                    string query = @"
                        SELECT
                            " + idSelect + @",
                            " + Col(actionColumn) + @" AS `Action`,
                            " + dateSelect + @"
                        FROM audit_logs
                        WHERE (@searchText = '' OR " + Col(actionColumn) + @" LIKE @searchPattern)
                        AND (
                            @filterText = 'All Logs'
                            OR " + Col(actionColumn) + @" LIKE @filterPattern
                        )
                        " + orderBy;

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@searchText", searchText);
                        cmd.Parameters.AddWithValue("@searchPattern", "%" + searchText + "%");
                        cmd.Parameters.AddWithValue("@filterText", filterText);
                        cmd.Parameters.AddWithValue("@filterPattern", "%" + filterText + "%");

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            DataTable table = new DataTable();
                            adapter.Fill(table);
                            gridLogs.DataSource = table;
                        }
                    }

                    FormatGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to load audit logs:\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void FormatGrid()
        {
            if (gridLogs.Columns.Contains("ID"))
            {
                gridLogs.Columns["ID"].FillWeight = 10;
            }

            if (gridLogs.Columns.Contains("Action"))
            {
                gridLogs.Columns["Action"].FillWeight = 65;
            }

            if (gridLogs.Columns.Contains("Date/Time"))
            {
                gridLogs.Columns["Date/Time"].FillWeight = 25;
            }

            int count = 0;

            foreach (DataGridViewRow row in gridLogs.Rows)
            {
                if (row.IsNewRow) continue;

                count++;

                if (count % 2 == 0)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(248, 250, 253);
                }
                else
                {
                    row.DefaultCellStyle.BackColor = White;
                }

                row.DefaultCellStyle.ForeColor = Color.Black;
            }

            lblTotalLogs.Text = "Total Logs: " + count;
            gridLogs.ClearSelection();
        }

        private void ClearTable()
        {
            DataTable table = new DataTable();
            table.Columns.Add("ID");
            table.Columns.Add("Action");
            table.Columns.Add("Date/Time");

            if (gridLogs != null)
            {
                gridLogs.DataSource = table;
            }

            if (lblTotalLogs != null)
            {
                lblTotalLogs.Text = "Total Logs: 0";
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadLogs();
        }

        private void CmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadLogs();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadLogs();
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();

            if (cmbFilter.Items.Count > 0)
            {
                cmbFilter.SelectedIndex = 0;
            }

            LoadLogs();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}