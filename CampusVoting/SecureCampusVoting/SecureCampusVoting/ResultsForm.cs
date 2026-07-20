using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SecureCampusVoting.Database;

namespace SecureCampusVoting
{
    public partial class ResultsForm : Form
    {
        private ComboBox cmbElection;
        private DataGridView gridResults;
        private Label lblElectionStatus;
        private Label lblTotalVotes;
        private Label lblTotalCandidates;

        private string candidateNameColumn = "";
        private string candidatePositionTextColumn = "";
        private string candidatePositionIdColumn = "";
        private string candidatePartyTextColumn = "";
        private string candidatePartyIdColumn = "";
        private string voteIdColumn = "";
        private string voteElectionColumn = "";

        private readonly Color DarkBlue = Color.FromArgb(15, 38, 71);
        private readonly Color MainBlue = Color.FromArgb(15, 78, 140);
        private readonly Color PageBg = Color.FromArgb(245, 247, 251);
        private readonly Color Green = Color.FromArgb(35, 125, 80);
        private readonly Color Red = Color.FromArgb(180, 45, 45);
        private readonly Color White = Color.White;
        private readonly Color GrayText = Color.FromArgb(70, 80, 95);
        private readonly Color HeaderBg = Color.FromArgb(232, 238, 247);
        private readonly Color WinnerBg = Color.FromArgb(225, 245, 235);
        private readonly Color WinnerText = Color.FromArgb(20, 90, 55);

        public ResultsForm()
        {
            InitializeComponent();

            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Election Results";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1180, 760);
            BackColor = PageBg;

            DetectTableColumns();
            BuildDesign();
            LoadElections();
            LoadResults();
        }

        private void DetectTableColumns()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    if (ColumnExists(conn, "candidates", "full_name"))
                        candidateNameColumn = "full_name";
                    else if (ColumnExists(conn, "candidates", "candidate_name"))
                        candidateNameColumn = "candidate_name";
                    else if (ColumnExists(conn, "candidates", "name"))
                        candidateNameColumn = "name";

                    if (ColumnExists(conn, "candidates", "position"))
                        candidatePositionTextColumn = "position";
                    else if (ColumnExists(conn, "candidates", "candidate_position"))
                        candidatePositionTextColumn = "candidate_position";
                    else if (ColumnExists(conn, "candidates", "position_name"))
                        candidatePositionTextColumn = "position_name";
                    else if (ColumnExists(conn, "candidates", "position_id"))
                        candidatePositionIdColumn = "position_id";

                    if (ColumnExists(conn, "candidates", "partylist"))
                        candidatePartyTextColumn = "partylist";
                    else if (ColumnExists(conn, "candidates", "party_list"))
                        candidatePartyTextColumn = "party_list";
                    else if (ColumnExists(conn, "candidates", "partylist_name"))
                        candidatePartyTextColumn = "partylist_name";
                    else if (ColumnExists(conn, "candidates", "party_list_name"))
                        candidatePartyTextColumn = "party_list_name";
                    else if (ColumnExists(conn, "candidates", "partylist_id"))
                        candidatePartyIdColumn = "partylist_id";
                    else if (ColumnExists(conn, "candidates", "party_list_id"))
                        candidatePartyIdColumn = "party_list_id";

                    if (ColumnExists(conn, "votes", "vote_id"))
                        voteIdColumn = "vote_id";
                    else if (ColumnExists(conn, "votes", "id"))
                        voteIdColumn = "id";

                    if (ColumnExists(conn, "votes", "election_id"))
                        voteElectionColumn = "election_id";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to check table columns:\n\n" + ex.Message);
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

            if (string.IsNullOrWhiteSpace(candidateNameColumn))
                missing += "- candidates table needs a candidate name column: full_name / candidate_name / name\n";

            if (string.IsNullOrWhiteSpace(candidatePositionTextColumn) &&
                string.IsNullOrWhiteSpace(candidatePositionIdColumn))
                missing += "- candidates table needs a position column: position / candidate_position / position_name / position_id\n";

            if (string.IsNullOrWhiteSpace(voteIdColumn))
                missing += "- votes table needs a vote ID column: vote_id / id\n";

            if (!string.IsNullOrWhiteSpace(missing))
            {
                MessageBox.Show(
                    "Cannot load results because these columns are missing:\n\n" + missing,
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
            title.Text = "Election Results";
            title.Font = new Font("Segoe UI", 26, FontStyle.Bold);
            title.ForeColor = White;
            title.Dock = DockStyle.Top;
            title.Height = 75;
            title.TextAlign = ContentAlignment.MiddleLeft;

            Label subtitle = new Label();
            subtitle.Text = "View official candidate vote counts, winners, and results grouped by position.";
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
            filterLayout.ColumnCount = 4;
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 19));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 19));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 19));
            filterLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            filterLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            filterCard.Controls.Add(filterLayout);

            Label electionLabel = CreateLabel("Select Election");
            filterLayout.Controls.Add(electionLabel, 0, 0);

            cmbElection = CreateComboBox();
            cmbElection.SelectedIndexChanged += CmbElection_SelectedIndexChanged;
            filterLayout.Controls.Add(cmbElection, 0, 1);

            Button btnRefresh = CreateButton("Refresh", MainBlue, White);
            btnRefresh.Click += BtnRefresh_Click;
            filterLayout.Controls.Add(btnRefresh, 1, 1);

            Button btnPreview = CreateButton("Official Report", Green, White);
            btnPreview.Click += BtnPreview_Click;
            filterLayout.Controls.Add(btnPreview, 2, 1);

            Button btnBack = CreateButton("Back", Red, White);
            btnBack.Click += BtnBack_Click;
            filterLayout.Controls.Add(btnBack, 3, 1);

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

            Panel statusCard = CreateSummaryCard("Election Status", MainBlue);
            lblElectionStatus = CreateSummaryValue("No Election");
            statusCard.Controls.Add(lblElectionStatus);
            summaryCards.Controls.Add(statusCard, 0, 0);

            Panel votesCard = CreateSummaryCard("Total Votes Cast", Green);
            lblTotalVotes = CreateSummaryValue("0");
            votesCard.Controls.Add(lblTotalVotes);
            summaryCards.Controls.Add(votesCard, 1, 0);

            Panel candidatesCard = CreateSummaryCard("Total Candidates", Color.FromArgb(90, 105, 130));
            lblTotalCandidates = CreateSummaryValue("0");
            candidatesCard.Controls.Add(lblTotalCandidates);
            summaryCards.Controls.Add(candidatesCard, 2, 0);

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

            Label resultTitle = new Label();
            resultTitle.Text = "Official Result Summary";
            resultTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            resultTitle.ForeColor = DarkBlue;
            resultTitle.Dock = DockStyle.Fill;
            resultTitle.TextAlign = ContentAlignment.MiddleLeft;
            tableLayout.Controls.Add(resultTitle, 0, 0);

            gridResults = new DataGridView();
            gridResults.Dock = DockStyle.Fill;
            gridResults.ReadOnly = true;
            gridResults.AllowUserToAddRows = false;
            gridResults.AllowUserToDeleteRows = false;
            gridResults.AllowUserToResizeRows = false;
            gridResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridResults.MultiSelect = false;
            gridResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridResults.BackgroundColor = White;
            gridResults.BorderStyle = BorderStyle.None;
            gridResults.RowHeadersVisible = false;
            gridResults.Font = new Font("Segoe UI", 10);
            gridResults.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            gridResults.ColumnHeadersHeight = 42;
            gridResults.RowTemplate.Height = 38;
            gridResults.EnableHeadersVisualStyles = false;
            gridResults.ColumnHeadersDefaultCellStyle.BackColor = DarkBlue;
            gridResults.ColumnHeadersDefaultCellStyle.ForeColor = White;
            gridResults.DefaultCellStyle.SelectionBackColor = White;
            gridResults.DefaultCellStyle.SelectionForeColor = Color.Black;
            gridResults.CellClick += GridResults_CellClick;
            gridResults.SelectionChanged += GridResults_SelectionChanged;

            tableLayout.Controls.Add(gridResults, 0, 1);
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
            label.Font = new Font("Segoe UI", 21, FontStyle.Bold);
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
                    ClearResults();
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

        private ElectionItem GetSelectedElection()
        {
            if (cmbElection.SelectedItem is ElectionItem selected)
            {
                return selected;
            }

            return null;
        }

        private void LoadResults()
        {
            if (!HasRequiredColumns())
            {
                ClearResults();
                return;
            }

            int electionId = GetSelectedElectionId();

            if (electionId == 0)
            {
                ClearResults();
                return;
            }

            try
            {
                LoadSummary(electionId);
                LoadResultTable(electionId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load results:\n\n" + ex.Message, "Database Error");
            }
        }

        private void LoadSummary(int electionId)
        {
            ElectionItem selectedElection = GetSelectedElection();

            lblElectionStatus.Text = selectedElection != null ? selectedElection.ElectionStatus : "Unknown";

            using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
            {
                conn.Open();

                string totalVotesQuery;

                if (!string.IsNullOrWhiteSpace(voteElectionColumn))
                {
                    totalVotesQuery = "SELECT COUNT(*) FROM votes WHERE " + Col(voteElectionColumn) + " = @electionId";
                }
                else
                {
                    totalVotesQuery = @"
                        SELECT COUNT(v." + Col(voteIdColumn) + @")
                        FROM votes v
                        INNER JOIN candidates c ON v.candidate_id = c.candidate_id
                        WHERE c.election_id = @electionId";
                }

                using (MySqlCommand cmd = new MySqlCommand(totalVotesQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@electionId", electionId);
                    lblTotalVotes.Text = Convert.ToInt32(cmd.ExecuteScalar()).ToString();
                }

                string candidatesQuery = "SELECT COUNT(*) FROM candidates WHERE election_id = @electionId";

                using (MySqlCommand cmd = new MySqlCommand(candidatesQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@electionId", electionId);
                    lblTotalCandidates.Text = Convert.ToInt32(cmd.ExecuteScalar()).ToString();
                }
            }
        }

        private void LoadResultTable(int electionId)
        {
            using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
            {
                conn.Open();

                string positionSelect;
                string positionJoin = "";
                string positionOrder = "999";

                if (!string.IsNullOrWhiteSpace(candidatePositionTextColumn))
                {
                    positionSelect = "c." + Col(candidatePositionTextColumn);
                    positionJoin = "LEFT JOIN positions p ON c." + Col(candidatePositionTextColumn) + " = p.position_name";
                    positionOrder = "IFNULL(p.position_id, 999)";
                }
                else
                {
                    positionSelect = "IFNULL(p.position_name, '')";
                    positionJoin = "LEFT JOIN positions p ON c." + Col(candidatePositionIdColumn) + " = p.position_id";
                    positionOrder = "IFNULL(p.position_id, 999)";
                }

                string partySelect;

                if (!string.IsNullOrWhiteSpace(candidatePartyTextColumn))
                {
                    partySelect = "c." + Col(candidatePartyTextColumn);
                }
                else if (!string.IsNullOrWhiteSpace(candidatePartyIdColumn))
                {
                    partySelect = "IFNULL(pl.partylist_name, '')";
                }
                else
                {
                    partySelect = "''";
                }

                string partyJoin = "";

                if (!string.IsNullOrWhiteSpace(candidatePartyIdColumn))
                {
                    partyJoin = "LEFT JOIN party_lists pl ON c." + Col(candidatePartyIdColumn) + " = pl.partylist_id";
                }

                string voteJoin;

                if (!string.IsNullOrWhiteSpace(voteElectionColumn))
                {
                    voteJoin = "LEFT JOIN votes v ON c.candidate_id = v.candidate_id AND v." + Col(voteElectionColumn) + " = @electionId";
                }
                else
                {
                    voteJoin = "LEFT JOIN votes v ON c.candidate_id = v.candidate_id";
                }

                string query = @"
                    SELECT
                        " + positionSelect + @" AS `Position`,
                        c." + Col(candidateNameColumn) + @" AS `Candidate Name`,
                        " + partySelect + @" AS `Party List`,
                        COUNT(v." + Col(voteIdColumn) + @") AS `Votes`,
                        '' AS `Result`
                    FROM candidates c
                    " + voteJoin + @"
                    " + positionJoin + @"
                    " + partyJoin + @"
                    WHERE c.election_id = @electionId
                    GROUP BY c.candidate_id, `Position`, `Candidate Name`, `Party List`
                    ORDER BY " + positionOrder + @", COUNT(v." + Col(voteIdColumn) + @") DESC, c.candidate_id ASC";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@electionId", electionId);

                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        DataTable rawTable = new DataTable();
                        adapter.Fill(rawTable);

                        MarkWinners(rawTable);

                        DataTable displayTable = BuildSeparatedResultTable(rawTable);
                        gridResults.DataSource = displayTable;
                    }
                }

                FormatGrid();
            }
        }

        private void MarkWinners(DataTable table)
        {
            foreach (DataRow row in table.Rows)
            {
                row["Result"] = "";
            }

            foreach (DataRow row in table.Rows)
            {
                string position = row["Position"].ToString();
                int maxVotes = 0;

                foreach (DataRow compareRow in table.Rows)
                {
                    if (compareRow["Position"].ToString() == position)
                    {
                        int votes = Convert.ToInt32(compareRow["Votes"]);

                        if (votes > maxVotes)
                        {
                            maxVotes = votes;
                        }
                    }
                }

                if (maxVotes <= 0)
                {
                    continue;
                }

                foreach (DataRow winnerRow in table.Rows)
                {
                    if (winnerRow["Position"].ToString() == position &&
                        Convert.ToInt32(winnerRow["Votes"]) == maxVotes)
                    {
                        winnerRow["Result"] = "Winner";
                    }
                }
            }
        }

        private DataTable BuildSeparatedResultTable(DataTable rawTable)
        {
            DataTable displayTable = new DataTable();
            displayTable.Columns.Add("Position");
            displayTable.Columns.Add("Candidate Name");
            displayTable.Columns.Add("Party List");
            displayTable.Columns.Add("Votes");
            displayTable.Columns.Add("Result");
            displayTable.Columns.Add("Row Type");

            string currentPosition = "";

            foreach (DataRow rawRow in rawTable.Rows)
            {
                string position = rawRow["Position"].ToString();

                if (position != currentPosition)
                {
                    currentPosition = position;

                    DataRow headerRow = displayTable.NewRow();
                    headerRow["Position"] = "  " + position.ToUpper();
                    headerRow["Candidate Name"] = "";
                    headerRow["Party List"] = "";
                    headerRow["Votes"] = "";
                    headerRow["Result"] = "";
                    headerRow["Row Type"] = "Header";
                    displayTable.Rows.Add(headerRow);
                }

                DataRow candidateRow = displayTable.NewRow();
                candidateRow["Position"] = "";
                candidateRow["Candidate Name"] = rawRow["Candidate Name"].ToString();
                candidateRow["Party List"] = rawRow["Party List"].ToString();
                candidateRow["Votes"] = rawRow["Votes"].ToString();
                candidateRow["Result"] = rawRow["Result"].ToString();
                candidateRow["Row Type"] = "Candidate";
                displayTable.Rows.Add(candidateRow);
            }

            return displayTable;
        }

        private void FormatGrid()
        {
            if (gridResults.Columns.Contains("Row Type"))
            {
                gridResults.Columns["Row Type"].Visible = false;
            }

            if (gridResults.Columns.Contains("Position"))
                gridResults.Columns["Position"].FillWeight = 25;

            if (gridResults.Columns.Contains("Candidate Name"))
                gridResults.Columns["Candidate Name"].FillWeight = 35;

            if (gridResults.Columns.Contains("Party List"))
                gridResults.Columns["Party List"].FillWeight = 25;

            if (gridResults.Columns.Contains("Votes"))
                gridResults.Columns["Votes"].FillWeight = 10;

            if (gridResults.Columns.Contains("Result"))
                gridResults.Columns["Result"].FillWeight = 15;

            foreach (DataGridViewRow row in gridResults.Rows)
            {
                if (row.IsNewRow) continue;

                string rowType = "";

                if (gridResults.Columns.Contains("Row Type"))
                    rowType = row.Cells["Row Type"].Value?.ToString() ?? "";

                string result = "";

                if (gridResults.Columns.Contains("Result"))
                    result = row.Cells["Result"].Value?.ToString() ?? "";

                if (rowType == "Header")
                {
                    row.Height = 42;
                    row.DefaultCellStyle.BackColor = HeaderBg;
                    row.DefaultCellStyle.ForeColor = DarkBlue;
                    row.DefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                    row.DefaultCellStyle.SelectionBackColor = HeaderBg;
                    row.DefaultCellStyle.SelectionForeColor = DarkBlue;
                }
                else if (result == "Winner")
                {
                    row.Height = 38;
                    row.DefaultCellStyle.BackColor = WinnerBg;
                    row.DefaultCellStyle.ForeColor = WinnerText;
                    row.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    row.DefaultCellStyle.SelectionBackColor = WinnerBg;
                    row.DefaultCellStyle.SelectionForeColor = WinnerText;
                }
                else
                {
                    row.Height = 38;
                    row.DefaultCellStyle.BackColor = White;
                    row.DefaultCellStyle.ForeColor = Color.Black;
                    row.DefaultCellStyle.SelectionBackColor = White;
                    row.DefaultCellStyle.SelectionForeColor = Color.Black;
                }
            }

            gridResults.ClearSelection();
            gridResults.CurrentCell = null;
        }

        private void ClearResults()
        {
            if (lblElectionStatus != null)
                lblElectionStatus.Text = "No Election";

            if (lblTotalVotes != null)
                lblTotalVotes.Text = "0";

            if (lblTotalCandidates != null)
                lblTotalCandidates.Text = "0";

            if (gridResults != null)
            {
                DataTable table = new DataTable();
                table.Columns.Add("Position");
                table.Columns.Add("Candidate Name");
                table.Columns.Add("Party List");
                table.Columns.Add("Votes");
                table.Columns.Add("Result");
                table.Columns.Add("Row Type");

                gridResults.DataSource = table;

                if (gridResults.Columns.Contains("Row Type"))
                    gridResults.Columns["Row Type"].Visible = false;

                gridResults.ClearSelection();
                gridResults.CurrentCell = null;
            }
        }

        private void GridResults_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            gridResults.ClearSelection();
            gridResults.CurrentCell = null;
        }

        private void GridResults_SelectionChanged(object sender, EventArgs e)
        {
            gridResults.ClearSelection();
            gridResults.CurrentCell = null;
        }

        private void CmbElection_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadResults();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadResults();
        }

        private void BtnPreview_Click(object sender, EventArgs e)
        {
            Form previewForm = new Form();
            previewForm.Text = "Official Election Result Report";
            previewForm.WindowState = FormWindowState.Maximized;
            previewForm.MinimumSize = new Size(1050, 720);
            previewForm.BackColor = PageBg;

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.RowCount = 2;
            layout.ColumnCount = 1;
            layout.Padding = new Padding(35);
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 75));
            previewForm.Controls.Add(layout);

            RichTextBox reportBox = new RichTextBox();
            reportBox.Dock = DockStyle.Fill;
            reportBox.ReadOnly = true;
            reportBox.BorderStyle = BorderStyle.None;
            reportBox.BackColor = Color.White;
            reportBox.Font = new Font("Segoe UI", 11);
            reportBox.Margin = new Padding(0);
            reportBox.ScrollBars = RichTextBoxScrollBars.Vertical;

            BuildProfessionalReport(reportBox);

            FlowLayoutPanel buttonsPanel = new FlowLayoutPanel();
            buttonsPanel.Dock = DockStyle.Fill;
            buttonsPanel.FlowDirection = FlowDirection.RightToLeft;
            buttonsPanel.Padding = new Padding(0, 15, 0, 0);

            Button btnClose = CreateButton("Close", Red, White);
            btnClose.Width = 140;
            btnClose.Height = 45;
            btnClose.Dock = DockStyle.None;
            btnClose.Click += (s, e) => previewForm.Close();

            Button btnCopy = CreateButton("Copy Report", MainBlue, White);
            btnCopy.Width = 150;
            btnCopy.Height = 45;
            btnCopy.Dock = DockStyle.None;
            btnCopy.Click += (s, e) =>
            {
                Clipboard.SetText(BuildPlainTextReport());
                MessageBox.Show("Official result report copied.");
            };

            buttonsPanel.Controls.Add(btnClose);
            buttonsPanel.Controls.Add(btnCopy);

            layout.Controls.Add(reportBox, 0, 0);
            layout.Controls.Add(buttonsPanel, 0, 1);

            previewForm.ShowDialog();
        }

        private void BuildProfessionalReport(RichTextBox box)
        {
            ElectionItem election = GetSelectedElection();

            string electionName = election != null ? election.ElectionName : "Unknown Election";
            string electionStatus = election != null ? election.ElectionStatus : "Unknown";

            box.Clear();

            AppendCentered(box, "SECURE CAMPUS ELECTORAL & POLLING KIOSK", 20, FontStyle.Bold, DarkBlue);
            AppendCentered(box, "Official Election Result Report", 15, FontStyle.Regular, GrayText);
            AppendLine(box, "");

            AppendSeparator(box);

            AppendInfoRow(box, "Election Name", electionName);
            AppendInfoRow(box, "Election Status", electionStatus);
            AppendInfoRow(box, "Total Votes Cast", lblTotalVotes.Text);
            AppendInfoRow(box, "Total Candidates", lblTotalCandidates.Text);
            AppendInfoRow(box, "Generated On", DateTime.Now.ToString("MMMM dd, yyyy hh:mm tt"));

            AppendLine(box, "");
            AppendSeparator(box);
            AppendCentered(box, "RESULT SUMMARY", 15, FontStyle.Bold, DarkBlue);
            AppendSeparator(box);
            AppendLine(box, "");

            foreach (DataGridViewRow row in gridResults.Rows)
            {
                if (row.IsNewRow) continue;

                string rowType = "";

                if (gridResults.Columns.Contains("Row Type"))
                    rowType = row.Cells["Row Type"].Value?.ToString() ?? "";

                if (rowType == "Header")
                {
                    string positionHeader = row.Cells["Position"].Value?.ToString() ?? "";
                    positionHeader = positionHeader.Trim();

                    AppendLine(box, "");
                    AppendSectionHeader(box, positionHeader);
                    AppendTableHeader(box);
                    continue;
                }

                string candidate = row.Cells["Candidate Name"].Value?.ToString() ?? "";
                string partyList = row.Cells["Party List"].Value?.ToString() ?? "";
                string votes = row.Cells["Votes"].Value?.ToString() ?? "0";
                string result = row.Cells["Result"].Value?.ToString() ?? "";

                if (string.IsNullOrWhiteSpace(candidate))
                    continue;

                AppendCandidateRow(box, candidate, partyList, votes, result);
            }

            AppendLine(box, "");
            AppendSeparator(box);
            AppendCentered(box, "END OF REPORT", 12, FontStyle.Bold, GrayText);
            AppendSeparator(box);

            AppendLine(box, "");
            AppendLine(box, "Prepared by:  ________________________________", 11, FontStyle.Regular, Color.Black);
            AppendLine(box, "");
            AppendLine(box, "Verified by:  ________________________________", 11, FontStyle.Regular, Color.Black);
            AppendLine(box, "");
            AppendLine(box, "Date Signed:  ________________________________", 11, FontStyle.Regular, Color.Black);

            box.SelectionStart = 0;
            box.SelectionLength = 0;
        }

        private void AppendCentered(RichTextBox box, string text, int size, FontStyle style, Color color)
        {
            box.SelectionAlignment = HorizontalAlignment.Center;
            box.SelectionFont = new Font("Segoe UI", size, style);
            box.SelectionColor = color;
            box.AppendText(text + "\n");
            box.SelectionAlignment = HorizontalAlignment.Left;
        }

        private void AppendLine(RichTextBox box, string text)
        {
            AppendLine(box, text, 11, FontStyle.Regular, Color.Black);
        }

        private void AppendLine(RichTextBox box, string text, int size, FontStyle style, Color color)
        {
            box.SelectionFont = new Font("Segoe UI", size, style);
            box.SelectionColor = color;
            box.SelectionAlignment = HorizontalAlignment.Left;
            box.AppendText(text + "\n");
        }

        private void AppendSeparator(RichTextBox box)
        {
            box.SelectionFont = new Font("Segoe UI", 10, FontStyle.Regular);
            box.SelectionColor = Color.FromArgb(180, 190, 205);
            box.AppendText(new string('─', 95) + "\n");
        }

        private void AppendInfoRow(RichTextBox box, string label, string value)
        {
            box.SelectionFont = new Font("Segoe UI", 11, FontStyle.Bold);
            box.SelectionColor = DarkBlue;
            box.AppendText(label.PadRight(20));

            box.SelectionFont = new Font("Segoe UI", 11, FontStyle.Regular);
            box.SelectionColor = Color.Black;
            box.AppendText(": " + value + "\n");
        }

        private void AppendSectionHeader(RichTextBox box, string position)
        {
            box.SelectionBackColor = HeaderBg;
            box.SelectionFont = new Font("Segoe UI", 13, FontStyle.Bold);
            box.SelectionColor = DarkBlue;
            box.AppendText("  " + position.ToUpper() + "\n");
            box.SelectionBackColor = Color.White;
        }

        private void AppendTableHeader(RichTextBox box)
        {
            box.SelectionFont = new Font("Consolas", 10, FontStyle.Bold);
            box.SelectionColor = GrayText;
            box.AppendText(
                PadText("Candidate Name", 32) +
                PadText("Party List", 25) +
                PadText("Votes", 10) +
                "Result\n"
            );

            box.SelectionColor = Color.FromArgb(190, 195, 205);
            box.AppendText(new string('-', 82) + "\n");
        }

        private void AppendCandidateRow(RichTextBox box, string candidate, string partyList, string votes, string result)
        {
            bool isWinner = result == "Winner";

            box.SelectionFont = new Font("Consolas", 10, isWinner ? FontStyle.Bold : FontStyle.Regular);
            box.SelectionColor = isWinner ? WinnerText : Color.Black;
            box.SelectionBackColor = isWinner ? WinnerBg : Color.White;

            string resultText = isWinner ? "Winner" : "";

            box.AppendText(
                PadText(candidate, 32) +
                PadText(partyList, 25) +
                PadText(votes, 10) +
                resultText + "\n"
            );

            box.SelectionBackColor = Color.White;
        }

        private string BuildPlainTextReport()
        {
            ElectionItem election = GetSelectedElection();

            string electionName = election != null ? election.ElectionName : "Unknown Election";
            string electionStatus = election != null ? election.ElectionStatus : "Unknown";

            string text = "";

            text += "SECURE CAMPUS ELECTORAL & POLLING KIOSK\n";
            text += "OFFICIAL ELECTION RESULT REPORT\n\n";
            text += "Election Name    : " + electionName + "\n";
            text += "Election Status  : " + electionStatus + "\n";
            text += "Total Votes Cast : " + lblTotalVotes.Text + "\n";
            text += "Total Candidates : " + lblTotalCandidates.Text + "\n";
            text += "Generated On     : " + DateTime.Now.ToString("MMMM dd, yyyy hh:mm tt") + "\n\n";
            text += "RESULT SUMMARY\n\n";

            foreach (DataGridViewRow row in gridResults.Rows)
            {
                if (row.IsNewRow) continue;

                string rowType = "";

                if (gridResults.Columns.Contains("Row Type"))
                    rowType = row.Cells["Row Type"].Value?.ToString() ?? "";

                if (rowType == "Header")
                {
                    string positionHeader = row.Cells["Position"].Value?.ToString() ?? "";
                    text += "\n" + positionHeader.Trim().ToUpper() + "\n";
                    text += new string('-', 80) + "\n";
                    text += PadText("Candidate Name", 32) + PadText("Party List", 25) + PadText("Votes", 10) + "Result\n";
                    text += new string('-', 80) + "\n";
                    continue;
                }

                string candidate = row.Cells["Candidate Name"].Value?.ToString() ?? "";
                string partyList = row.Cells["Party List"].Value?.ToString() ?? "";
                string votes = row.Cells["Votes"].Value?.ToString() ?? "0";
                string result = row.Cells["Result"].Value?.ToString() ?? "";

                if (string.IsNullOrWhiteSpace(candidate))
                    continue;

                text += PadText(candidate, 32) + PadText(partyList, 25) + PadText(votes, 10) + result + "\n";
            }

            text += "\nPrepared by: ________________________________\n";
            text += "Verified by: ________________________________\n";
            text += "Date Signed: ________________________________\n";

            return text;
        }

        private string PadText(string text, int width)
        {
            if (text == null)
                text = "";

            if (text.Length > width - 1)
                text = text.Substring(0, width - 4) + "...";

            return text.PadRight(width);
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