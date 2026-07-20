using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SecureCampusVoting.Database;

namespace SecureCampusVoting
{
    public partial class CheckVotingStatusForm : Form
    {
        private ComboBox cmbElection;
        private ComboBox cmbStatusFilter;
        private TextBox txtSearch;
        private DataGridView gridStatus;

        private Label lblTotalStudents;
        private Label lblVoted;
        private Label lblNotVoted;

        private string studentIdColumn = "";
        private string studentNameColumn = "";
        private string studentCourseColumn = "";

        private string voteStudentColumn = "";
        private string voteElectionColumn = "";
        private string voteDateColumn = "";
        private string voteIdColumn = "";

        private DataTable currentTable = new DataTable();

        private readonly Color DarkBlue = Color.FromArgb(15, 38, 71);
        private readonly Color MainBlue = Color.FromArgb(15, 78, 140);
        private readonly Color PageBg = Color.FromArgb(245, 247, 251);
        private readonly Color White = Color.White;
        private readonly Color Red = Color.FromArgb(180, 45, 45);
        private readonly Color Green = Color.FromArgb(35, 125, 80);
        private readonly Color GrayText = Color.FromArgb(70, 80, 95);
        private readonly Color LightGray = Color.FromArgb(232, 238, 247);

        public CheckVotingStatusForm()
        {
            InitializeComponent();

            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Check Voting Status";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1150, 740);
            BackColor = PageBg;

            DetectColumns();
            BuildDesign();
            LoadElections();
            LoadVotingStatus();
        }

        private void DetectColumns()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    // Check for columns in the database and assign them accordingly.
                    if (ColumnExists(conn, "students", "student_id"))
                        studentIdColumn = "student_id";
                    else if (ColumnExists(conn, "students", "student_id"))
                        studentIdColumn = "student_id";
                    else if (ColumnExists(conn, "students", "school_id"))
                        studentIdColumn = "school_id";

                    if (ColumnExists(conn, "students", "full_name"))
                        studentNameColumn = "full_name";
                    else if (ColumnExists(conn, "students", "fullname"))
                        studentNameColumn = "fullname";
                    else if (ColumnExists(conn, "students", "name"))
                        studentNameColumn = "name";
                    else if (ColumnExists(conn, "students", "student_name"))
                        studentNameColumn = "student_name";

                    if (ColumnExists(conn, "students", "course"))
                        studentCourseColumn = "course";
                    else if (ColumnExists(conn, "students", "program"))
                        studentCourseColumn = "program";
                    else if (ColumnExists(conn, "students", "department"))
                        studentCourseColumn = "department";

                    if (ColumnExists(conn, "votes", "student_id"))
                        voteStudentColumn = "student_id";
                    else if (ColumnExists(conn, "votes", "student_id"))
                        voteStudentColumn = "student_id";
                    else if (ColumnExists(conn, "votes", "voter_id"))
                        voteStudentColumn = "voter_id";

                    if (ColumnExists(conn, "votes", "election_id"))
                        voteElectionColumn = "election_id";

                    if (ColumnExists(conn, "votes", "vote_id"))
                        voteIdColumn = "vote_id";
                    else if (ColumnExists(conn, "votes", "id"))
                        voteIdColumn = "id";

                    if (ColumnExists(conn, "votes", "submitted_at"))
                        voteDateColumn = "submitted_at";
                    else if (ColumnExists(conn, "votes", "created_at"))
                        voteDateColumn = "created_at";
                    else if (ColumnExists(conn, "votes", "voted_at"))
                        voteDateColumn = "voted_at";
                    else if (ColumnExists(conn, "votes", "vote_date"))
                        voteDateColumn = "vote_date";
                    else if (ColumnExists(conn, "votes", "timestamp"))
                        voteDateColumn = "timestamp";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to check database columns:\n\n" + ex.Message);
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
            string missing = "";

            if (string.IsNullOrWhiteSpace(studentIdColumn))
                missing += "- students table needs student_id / school_id\n";

            if (string.IsNullOrWhiteSpace(studentNameColumn))
                missing += "- students table needs full_name / fullname / name / student_name\n";

            if (string.IsNullOrWhiteSpace(voteStudentColumn))
                missing += "- votes table needs student_id / voter_id\n";

            if (string.IsNullOrWhiteSpace(voteElectionColumn))
                missing += "- votes table needs election_id\n";

            if (string.IsNullOrWhiteSpace(voteIdColumn))
                missing += "- votes table needs vote_id / id\n";

            if (!string.IsNullOrWhiteSpace(missing))
            {
                MessageBox.Show(
                    "Cannot load voting status because these database columns are missing:\n\n" + missing,
                    "Database Column Missing",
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
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 165));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(mainLayout);

            Panel header = new Panel();
            header.Dock = DockStyle.Fill;
            header.BackColor = DarkBlue;
            header.Padding = new Padding(40, 25, 40, 20);

            Label title = new Label();
            title.Text = "Check Voting Status";
            title.Font = new Font("Segoe UI", 26, FontStyle.Bold);
            title.ForeColor = White;
            title.Dock = DockStyle.Top;
            title.Height = 75;
            title.TextAlign = ContentAlignment.MiddleLeft;

            Label subtitle = new Label();
            subtitle.Text = "Monitor which students have already voted and which students have not voted yet.";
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
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12));
            filterLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            filterLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            filterCard.Controls.Add(filterLayout);

            filterLayout.Controls.Add(CreateLabel("Select Election"), 0, 0);
            filterLayout.Controls.Add(CreateLabel("Search Student"), 1, 0);
            filterLayout.Controls.Add(CreateLabel("Status Filter"), 2, 0);

            cmbElection = CreateComboBox();
            cmbElection.SelectedIndexChanged += CmbElection_SelectedIndexChanged;
            filterLayout.Controls.Add(cmbElection, 0, 1);

            txtSearch = CreateTextBox();
            txtSearch.TextChanged += TxtSearch_TextChanged;
            filterLayout.Controls.Add(txtSearch, 1, 1);

            cmbStatusFilter = CreateComboBox();
            cmbStatusFilter.Items.Add("All");
            cmbStatusFilter.Items.Add("Voted");
            cmbStatusFilter.Items.Add("Not Voted");
            cmbStatusFilter.SelectedIndex = 0;
            cmbStatusFilter.SelectedIndexChanged += CmbStatusFilter_SelectedIndexChanged;
            filterLayout.Controls.Add(cmbStatusFilter, 2, 1);

            Button btnRefresh = CreateButton("Refresh", MainBlue, White);
            btnRefresh.Click += BtnRefresh_Click;
            filterLayout.Controls.Add(btnRefresh, 3, 1);

            Button btnBack = CreateButton("Back", Red, White);
            btnBack.Click += BtnBack_Click;
            filterLayout.Controls.Add(btnBack, 4, 1);

            TableLayoutPanel contentLayout = new TableLayoutPanel();
            contentLayout.Dock = DockStyle.Fill;
            contentLayout.RowCount = 2;
            contentLayout.ColumnCount = 1;
            contentLayout.Padding = new Padding(30, 10, 30, 30);
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 130));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            mainLayout.Controls.Add(contentLayout, 0, 2);

            TableLayoutPanel summaryCards = new TableLayoutPanel();
            summaryCards.Dock = DockStyle.Fill;
            summaryCards.ColumnCount = 3;
            summaryCards.RowCount = 1;
            summaryCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            summaryCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            summaryCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            contentLayout.Controls.Add(summaryCards, 0, 0);

            Panel totalCard = CreateSummaryCard("Total Students", MainBlue);
            lblTotalStudents = CreateSummaryValue("0");
            totalCard.Controls.Add(lblTotalStudents);
            summaryCards.Controls.Add(totalCard, 0, 0);

            Panel votedCard = CreateSummaryCard("Already Voted", Green);
            lblVoted = CreateSummaryValue("0");
            votedCard.Controls.Add(lblVoted);
            summaryCards.Controls.Add(votedCard, 1, 0);

            Panel notVotedCard = CreateSummaryCard("Not Voted", Red);
            lblNotVoted = CreateSummaryValue("0");
            notVotedCard.Controls.Add(lblNotVoted);
            summaryCards.Controls.Add(notVotedCard, 2, 0);

            Panel tableCard = new Panel();
            tableCard.Dock = DockStyle.Fill;
            tableCard.BackColor = White;
            tableCard.Padding = new Padding(25);
            tableCard.Margin = new Padding(0, 20, 0, 0);
            contentLayout.Controls.Add(tableCard, 0, 1);

            TableLayoutPanel tableLayout = new TableLayoutPanel();
            tableLayout.Dock = DockStyle.Fill;
            tableLayout.RowCount = 2;
            tableLayout.ColumnCount = 1;
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tableCard.Controls.Add(tableLayout);

            Label tableTitle = new Label();
            tableTitle.Text = "Student Voting Status";
            tableTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            tableTitle.ForeColor = DarkBlue;
            tableTitle.Dock = DockStyle.Fill;
            tableTitle.TextAlign = ContentAlignment.MiddleLeft;
            tableLayout.Controls.Add(tableTitle, 0, 0);

            gridStatus = new DataGridView();
            gridStatus.Dock = DockStyle.Fill;
            gridStatus.ReadOnly = true;
            gridStatus.AllowUserToAddRows = false;
            gridStatus.AllowUserToDeleteRows = false;
            gridStatus.AllowUserToResizeRows = false;
            gridStatus.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridStatus.MultiSelect = false;
            gridStatus.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridStatus.BackgroundColor = White;
            gridStatus.BorderStyle = BorderStyle.None;
            gridStatus.RowHeadersVisible = false;
            gridStatus.Font = new Font("Segoe UI", 10);
            gridStatus.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            gridStatus.ColumnHeadersHeight = 42;
            gridStatus.RowTemplate.Height = 38;
            gridStatus.EnableHeadersVisualStyles = false;
            gridStatus.ColumnHeadersDefaultCellStyle.BackColor = DarkBlue;
            gridStatus.ColumnHeadersDefaultCellStyle.ForeColor = White;
            gridStatus.DefaultCellStyle.SelectionBackColor = LightGray;
            gridStatus.DefaultCellStyle.SelectionForeColor = Color.Black;
            tableLayout.Controls.Add(gridStatus, 0, 1);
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

        private Panel CreateSummaryCard(string title, Color accentColor)
        {
            Panel card = new Panel();
            card.Dock = DockStyle.Fill;
            card.BackColor = White;
            card.Padding = new Padding(20);
            card.Margin = new Padding(0, 0, 18, 0);

            Panel accent = new Panel();
            accent.BackColor = accentColor;
            accent.Dock = DockStyle.Left;
            accent.Width = 8;

            Label titleLabel = new Label();
            titleLabel.Text = title;
            titleLabel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            titleLabel.ForeColor = GrayText;
            titleLabel.Dock = DockStyle.Top;
            titleLabel.Height = 38;
            titleLabel.Padding = new Padding(15, 0, 0, 0);
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;

            card.Controls.Add(titleLabel);
            card.Controls.Add(accent);

            return card;
        }

        private Label CreateSummaryValue(string text)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            label.ForeColor = DarkBlue;
            label.Dock = DockStyle.Fill;
            label.Padding = new Padding(25, 42, 0, 0);
            label.TextAlign = ContentAlignment.TopLeft;
            return label;
        }

        private void LoadElections()
        {
            try
            {
                cmbElection.Items.Clear();

                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT election_id, election_name, election_status
                        FROM elections
                        ORDER BY election_id DESC";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cmbElection.Items.Add(new ElectionItem
                            {
                                ElectionId = Convert.ToInt32(reader["election_id"]),
                                ElectionName = reader["election_name"].ToString(),
                                ElectionStatus = reader["election_status"].ToString()
                            });
                        }
                    }
                }

                if (cmbElection.Items.Count > 0)
                {
                    cmbElection.SelectedIndex = 0;
                }
                else
                {
                    ClearTable();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load elections:\n\n" + ex.Message);
            }
        }

        private int GetSelectedElectionId()
        {
            if (cmbElection.SelectedItem is ElectionItem selected)
            {
                return selected.ElectionId;
            }

            return 0;
        }

        private void LoadVotingStatus()
        {
            if (currentTable == null || currentTable.Columns.Count == 0)
            {
                ClearTable();
                return;
            }

            int electionId = GetSelectedElectionId();

            if (electionId == 0)
            {
                ClearTable();
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string query = @"
                SELECT
                    s.student_id AS 'Student ID',
                    s.full_name AS 'Full Name',
                    CASE
                        WHEN COUNT(v.vote_id) > 0 THEN 'Voted'
                        ELSE 'Not Voted'
                    END AS 'Voting Status'
                FROM students s
                LEFT JOIN votes v ON s.student_id = v.student_id AND v.election_id = @electionId
                GROUP BY s.student_id, s.full_name
                ORDER BY s.full_name";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@electionId", electionId);

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            currentTable = new DataTable();
                            adapter.Fill(currentTable);
                            gridStatus.DataSource = currentTable;
                        }
                    }
                }

                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to load voting status:\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void ApplyFilters()
        {
            if (currentTable == null || currentTable.Columns.Count == 0)
            {
                ClearTable();
                return;
            }

            string searchText = txtSearch != null ? txtSearch.Text.Trim().Replace("'", "''") : "";
            string statusFilter = cmbStatusFilter != null && cmbStatusFilter.SelectedItem != null
                ? cmbStatusFilter.SelectedItem.ToString()
                : "All";

            DataView view = new DataView(currentTable);

            string filter = "";

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                filter += "(Convert([Student ID], 'System.String') LIKE '%" + searchText + "%' OR [Full Name] LIKE '%" + searchText + "%'";

                // Check if Course column exists
                if (currentTable.Columns.Contains("Course"))
                {
                    filter += " OR [Course] LIKE '%" + searchText + "%'";
                }

                filter += ")";
            }

            // Apply status filter
            if (statusFilter != "All")
            {
                if (!string.IsNullOrWhiteSpace(filter))
                {
                    filter += " AND ";
                }

                filter += "[Voting Status] = '" + statusFilter + "'";
            }

            view.RowFilter = filter;
            gridStatus.DataSource = view;

            FormatGrid();
            UpdateSummary();
        }

        private void FormatGrid()
        {
            if (gridStatus.Columns.Contains("Student ID"))
                gridStatus.Columns["Student ID"].FillWeight = 18;

            if (gridStatus.Columns.Contains("Full Name"))
                gridStatus.Columns["Full Name"].FillWeight = 30;

            if (gridStatus.Columns.Contains("Voting Status"))
                gridStatus.Columns["Voting Status"].FillWeight = 15;

            foreach (DataGridViewRow row in gridStatus.Rows)
            {
                if (row.IsNewRow) continue;

                string status = row.Cells["Voting Status"].Value?.ToString() ?? "";

                if (status == "Voted")
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(225, 245, 235);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(20, 90, 55);
                    row.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 240, 240);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(140, 40, 40);
                    row.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
                }
            }

            gridStatus.ClearSelection();
        }

        private void UpdateSummary()
        {
            int total = 0;
            int voted = 0;
            int notVoted = 0;

            foreach (DataRow row in currentTable.Rows)
            {
                total++;

                string status = row["Voting Status"].ToString();

                if (status == "Voted")
                {
                    voted++;
                }
                else
                {
                    notVoted++;
                }
            }

            lblTotalStudents.Text = total.ToString();
            lblVoted.Text = voted.ToString();
            lblNotVoted.Text = notVoted.ToString();
        }

        private void ClearTable()
        {
            currentTable = new DataTable();
            currentTable.Columns.Add("Student ID");
            currentTable.Columns.Add("Full Name");
            currentTable.Columns.Add("Course");
            currentTable.Columns.Add("Voting Status");
            currentTable.Columns.Add("Submitted Votes");
            currentTable.Columns.Add("Voted Date/Time");

            if (gridStatus != null)
            {
                gridStatus.DataSource = currentTable;
            }

            if (lblTotalStudents != null) lblTotalStudents.Text = "0";
            if (lblVoted != null) lblVoted.Text = "0";
            if (lblNotVoted != null) lblNotVoted.Text = "0";
        }

        private void CmbElection_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadVotingStatus();
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void CmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadVotingStatus();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private class ElectionItem
        {
            public int ElectionId { get; set; }
            public string ElectionName { get; set; }
            public string ElectionStatus { get; set; }

            public override string ToString()
            {
                return ElectionName + " (" + ElectionStatus + ")";
            }
        }
    }
}