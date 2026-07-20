using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SecureCampusVoting.Database;
using SecureCampusVoting.Helpers;

namespace SecureCampusVoting
{
    public partial class StudentVotingForm : Form
    {
        private int studentId;
        private string fullName;

        private int currentElectionId = 0;
        private string currentElectionName = "";

        private FlowLayoutPanel ballotPanel;
        private Button btnSubmitVote;
        private Button btnLogout;

        private Dictionary<string, List<CandidateItem>> candidatesByPosition = new Dictionary<string, List<CandidateItem>>();
        private Dictionary<string, GroupBox> positionGroups = new Dictionary<string, GroupBox>();

        public StudentVotingForm()
        {
            InitializeComponent();
        }

        public StudentVotingForm(int studentId, string fullName)
        {
            InitializeComponent();

            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.studentId = studentId;
            this.fullName = fullName;

            this.Text = "Student Voting Kiosk";
            this.WindowState = FormWindowState.Maximized;
            this.MinimumSize = new Size(1100, 720);
            this.BackColor = Color.FromArgb(245, 247, 251);

            BuildDesign();
            LoadElectionAndBallot();
        }

        private void BuildDesign()
        {
            this.Controls.Clear();

            TableLayoutPanel mainLayout = new TableLayoutPanel();
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.RowCount = 2;
            mainLayout.ColumnCount = 1;
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 145));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            this.Controls.Add(mainLayout);

            Panel header = new Panel();
            header.Dock = DockStyle.Fill;
            header.BackColor = Color.FromArgb(15, 38, 71);
            header.Padding = new Padding(40, 25, 40, 20);

            Label title = new Label();
            title.Text = "Welcome, " + fullName;
            title.Font = new Font("Segoe UI", 26, FontStyle.Bold);
            title.ForeColor = Color.White;
            title.Dock = DockStyle.Top;
            title.Height = 70;
            title.TextAlign = ContentAlignment.MiddleLeft;
            title.AutoSize = false;

            Label subtitle = new Label();
            subtitle.Text = "Cast your vote securely. You can vote only once in the current election.";
            subtitle.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            subtitle.ForeColor = Color.FromArgb(210, 225, 245);
            subtitle.Dock = DockStyle.Top;
            subtitle.Height = 45;
            subtitle.TextAlign = ContentAlignment.MiddleLeft;
            subtitle.AutoSize = false;

            header.Controls.Add(subtitle);
            header.Controls.Add(title);
            mainLayout.Controls.Add(header, 0, 0);

            TableLayoutPanel content = new TableLayoutPanel();
            content.Dock = DockStyle.Fill;
            content.RowCount = 2;
            content.ColumnCount = 1;
            content.Padding = new Padding(45);
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 75));
            mainLayout.Controls.Add(content, 0, 1);

            Panel ballotCard = new Panel();
            ballotCard.Dock = DockStyle.Fill;
            ballotCard.BackColor = Color.White;
            ballotCard.Padding = new Padding(30);
            content.Controls.Add(ballotCard, 0, 0);

            ballotPanel = new FlowLayoutPanel();
            ballotPanel.Dock = DockStyle.Fill;
            ballotPanel.FlowDirection = FlowDirection.TopDown;
            ballotPanel.WrapContents = false;
            ballotPanel.AutoScroll = true;
            ballotPanel.BackColor = Color.White;
            ballotCard.Controls.Add(ballotPanel);

            FlowLayoutPanel buttonPanel = new FlowLayoutPanel();
            buttonPanel.Dock = DockStyle.Fill;
            buttonPanel.FlowDirection = FlowDirection.RightToLeft;
            buttonPanel.Padding = new Padding(0, 15, 0, 0);

            btnSubmitVote = CreateButton("Submit Vote", Color.FromArgb(15, 78, 140), Color.White);
            btnSubmitVote.Width = 180;
            btnSubmitVote.Height = 50;
            btnSubmitVote.Dock = DockStyle.None;
            btnSubmitVote.Click += BtnSubmitVote_Click;

            btnLogout = CreateButton("Logout", Color.FromArgb(180, 45, 45), Color.White);
            btnLogout.Width = 150;
            btnLogout.Height = 50;
            btnLogout.Dock = DockStyle.None;
            btnLogout.Click += BtnLogout_Click;

            buttonPanel.Controls.Add(btnSubmitVote);
            buttonPanel.Controls.Add(btnLogout);
            content.Controls.Add(buttonPanel, 0, 1);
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
            button.Cursor = Cursors.Hand;
            return button;
        }

        private void LoadElectionAndBallot()
        {
            ballotPanel.Controls.Clear();
            positionGroups.Clear();
            candidatesByPosition.Clear();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    if (!LoadOpenElection(conn))
                    {
                        ShowMessageCard("No Open Election", "There is currently no open election. Please contact the election officer.");
                        btnSubmitVote.Enabled = false;
                        return;
                    }

                    if (HasAlreadyVoted(conn))
                    {
                        ShowMessageCard(
                            "You Have Already Voted",
                            "Your vote for " + currentElectionName + " has already been recorded. You cannot vote again until the next election."
                        );

                        btnSubmitVote.Enabled = false;
                        return;
                    }

                    LoadCandidates(conn);

                    if (candidatesByPosition.Count == 0)
                    {
                        ShowMessageCard("No Candidates Found", "There are no candidates available for the current election.");
                        btnSubmitVote.Enabled = false;
                        return;
                    }

                    BuildBallotUI();
                    btnSubmitVote.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to load voting screen:\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private bool LoadOpenElection(MySqlConnection conn)
        {
            string query = @"
                SELECT election_id, election_name
                FROM elections
                WHERE election_status = 'Open'
                ORDER BY election_id DESC
                LIMIT 1";

            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    currentElectionId = Convert.ToInt32(reader["election_id"]);
                    currentElectionName = reader["election_name"].ToString();
                    return true;
                }
            }

            return false;
        }

        private bool HasAlreadyVoted(MySqlConnection conn)
        {
            string query = @"
                SELECT COUNT(*)
                FROM voter_ledger
                WHERE student_id = @studentId
                AND election_id = @electionId
                AND has_voted = 1";

            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@studentId", studentId);
                cmd.Parameters.AddWithValue("@electionId", currentElectionId);

                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }

        private void LoadCandidates(MySqlConnection conn)
        {
            string query = @"
                SELECT 
                    c.candidate_id,
                    c.full_name,
                    c.position,
                    c.partylist
                FROM candidates c
                LEFT JOIN positions p ON c.position = p.position_name
                WHERE c.election_id = @electionId
                ORDER BY p.position_id ASC, c.candidate_id ASC";

            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@electionId", currentElectionId);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        CandidateItem candidate = new CandidateItem
                        {
                            CandidateId = Convert.ToInt32(reader["candidate_id"]),
                            FullName = reader["full_name"].ToString(),
                            Position = reader["position"].ToString(),
                            PartyList = reader["partylist"].ToString()
                        };

                        if (!candidatesByPosition.ContainsKey(candidate.Position))
                        {
                            candidatesByPosition[candidate.Position] = new List<CandidateItem>();
                        }

                        candidatesByPosition[candidate.Position].Add(candidate);
                    }
                }
            }
        }

        private void BuildBallotUI()
        {
            ballotPanel.Controls.Clear();

            Label electionTitle = new Label();
            electionTitle.Text = currentElectionName;
            electionTitle.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            electionTitle.ForeColor = Color.FromArgb(15, 38, 71);
            electionTitle.Width = 950;
            electionTitle.Height = 60;
            electionTitle.TextAlign = ContentAlignment.MiddleLeft;
            electionTitle.AutoSize = false;

            Label instruction = new Label();
            instruction.Text = "Select one candidate for each position, then click Submit Vote.";
            instruction.Font = new Font("Segoe UI", 12);
            instruction.ForeColor = Color.FromArgb(90, 100, 115);
            instruction.Width = 950;
            instruction.Height = 45;
            instruction.TextAlign = ContentAlignment.MiddleLeft;
            instruction.AutoSize = false;

            ballotPanel.Controls.Add(electionTitle);
            ballotPanel.Controls.Add(instruction);

            foreach (var position in candidatesByPosition.Keys)
            {
                GroupBox groupBox = new GroupBox();
                groupBox.Text = position;
                groupBox.Font = new Font("Segoe UI", 13, FontStyle.Bold);
                groupBox.ForeColor = Color.FromArgb(15, 38, 71);
                groupBox.Width = 950;
                groupBox.Height = 80 + (candidatesByPosition[position].Count * 50);
                groupBox.Padding = new Padding(20);
                groupBox.Margin = new Padding(0, 15, 0, 10);

                FlowLayoutPanel optionsPanel = new FlowLayoutPanel();
                optionsPanel.Dock = DockStyle.Fill;
                optionsPanel.FlowDirection = FlowDirection.TopDown;
                optionsPanel.WrapContents = false;
                optionsPanel.Padding = new Padding(15, 20, 15, 15);

                foreach (CandidateItem candidate in candidatesByPosition[position])
                {
                    RadioButton radio = new RadioButton();
                    radio.Text = candidate.FullName +
                        (string.IsNullOrWhiteSpace(candidate.PartyList) ? "" : "  -  " + candidate.PartyList);

                    radio.Font = new Font("Segoe UI", 11);
                    radio.ForeColor = Color.FromArgb(45, 55, 75);
                    radio.Width = 850;
                    radio.Height = 38;
                    radio.Tag = candidate;

                    optionsPanel.Controls.Add(radio);
                }

                groupBox.Controls.Add(optionsPanel);
                ballotPanel.Controls.Add(groupBox);

                positionGroups[position] = groupBox;
            }
        }

        private void ShowMessageCard(string titleText, string messageText)
        {
            ballotPanel.Controls.Clear();

            Panel card = new Panel();
            card.Width = 700;
            card.Height = 230;
            card.BackColor = Color.White;
            card.Padding = new Padding(35);
            card.Margin = new Padding(20);

            Label title = new Label();
            title.Text = titleText;
            title.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(15, 38, 71);
            title.Dock = DockStyle.Top;
            title.Height = 65;
            title.TextAlign = ContentAlignment.MiddleLeft;

            Label message = new Label();
            message.Text = messageText;
            message.Font = new Font("Segoe UI", 12);
            message.ForeColor = Color.FromArgb(90, 100, 115);
            message.Dock = DockStyle.Fill;
            message.TextAlign = ContentAlignment.TopLeft;

            card.Controls.Add(message);
            card.Controls.Add(title);
            ballotPanel.Controls.Add(card);
        }

        private void BtnSubmitVote_Click(object sender, EventArgs e)
        {
            List<CandidateItem> selectedCandidates = GetSelectedCandidates();

            if (selectedCandidates == null)
            {
                return;
            }

            string summary = "Please confirm your vote:\n\n";

            foreach (CandidateItem candidate in selectedCandidates)
            {
                summary += candidate.Position + ": " + candidate.FullName + "\n";
            }

            DialogResult confirm = MessageBox.Show(
                summary + "\nAfter submitting, you cannot vote again in this election.",
                "Confirm Vote",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            SubmitVote(selectedCandidates);
        }

        private List<CandidateItem> GetSelectedCandidates()
        {
            List<CandidateItem> selectedCandidates = new List<CandidateItem>();

            foreach (var position in positionGroups.Keys)
            {
                GroupBox groupBox = positionGroups[position];
                RadioButton selectedRadio = null;

                foreach (Control control in groupBox.Controls)
                {
                    if (control is FlowLayoutPanel panel)
                    {
                        foreach (Control option in panel.Controls)
                        {
                            if (option is RadioButton radio && radio.Checked)
                            {
                                selectedRadio = radio;
                                break;
                            }
                        }
                    }
                }

                if (selectedRadio == null)
                {
                    MessageBox.Show(
                        "Please select one candidate for: " + position,
                        "Incomplete Ballot",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return null;
                }

                selectedCandidates.Add((CandidateItem)selectedRadio.Tag);
            }

            return selectedCandidates;
        }

        private void SubmitVote(List<CandidateItem> selectedCandidates)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    using (MySqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            if (HasAlreadyVotedTransaction(conn, transaction))
                            {
                                MessageBox.Show(
                                    "You have already voted in this election.",
                                    "Vote Blocked",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning
                                );

                                transaction.Rollback();
                                return;
                            }

                            foreach (CandidateItem candidate in selectedCandidates)
                            {
                                // Ensure that a unique hash is generated for each vote based on election and candidate
                                string voteHashInput = currentElectionId + "|" +
                                                       candidate.CandidateId + "|" +
                                                       DateTime.Now.ToString("yyyyMMddHHmmssfff") + "|" +
                                                       Guid.NewGuid().ToString();

                                // Generate the hash for the vote submission
                                string voteHash = SecurityHelper.ComputeSha256Hash(voteHashInput);

                                // SQL query to insert the vote into the database
                                string insertVoteQuery = @"
                                INSERT INTO votes (student_id, election_id, candidate_id, vote_hash, submitted_at)
                                VALUES (@studentId, @electionId, @candidateId, @voteHash, NOW())";  // Added 'submitted_at' for timestamp

                                // Use a MySQL command to insert the vote record
                                using (MySqlCommand voteCmd = new MySqlCommand(insertVoteQuery, conn, transaction))
                                {
                                    // Make sure 'studentId' is passed correctly
                                    voteCmd.Parameters.AddWithValue("@studentId", studentId);  // Ensure studentId is correctly passed
                                    voteCmd.Parameters.AddWithValue("@electionId", currentElectionId);  // Correct election ID
                                    voteCmd.Parameters.AddWithValue("@candidateId", candidate.CandidateId);  // Candidate ID
                                    voteCmd.Parameters.AddWithValue("@voteHash", voteHash);  // Vote hash for secure submission
                                    voteCmd.ExecuteNonQuery();  // Execute the query
                                }
                            }

                            string ledgerQuery = @"
                                INSERT INTO voter_ledger (student_id, election_id, has_voted, voted_at)
                                VALUES (@studentId, @electionId, 1, NOW())
                                ON DUPLICATE KEY UPDATE
                                    has_voted = 1,
                                    voted_at = NOW()";

                            using (MySqlCommand ledgerCmd = new MySqlCommand(ledgerQuery, conn, transaction))
                            {
                                ledgerCmd.Parameters.AddWithValue("@studentId", studentId);
                                ledgerCmd.Parameters.AddWithValue("@electionId", currentElectionId);
                                ledgerCmd.ExecuteNonQuery();
                            }

                            string logQuery = "INSERT INTO audit_logs (action) VALUES (@action)";

                            using (MySqlCommand logCmd = new MySqlCommand(logQuery, conn, transaction))
                            {
                                logCmd.Parameters.AddWithValue("@action", "Student submitted vote for election ID: " + currentElectionId);
                                logCmd.ExecuteNonQuery();
                            }

                            transaction.Commit();

                            MessageBox.Show(
                                "Your vote has been submitted successfully.\n\nThank you for voting.",
                                "Vote Submitted",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );

                            LoginForm login = new LoginForm();
                            login.Show();
                            this.Close();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Vote submission failed:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private bool HasAlreadyVotedTransaction(MySqlConnection conn, MySqlTransaction transaction)
        {
            string query = @"
                SELECT COUNT(*)
                FROM voter_ledger
                WHERE student_id = @studentId
                AND election_id = @electionId
                AND has_voted = 1";

            using (MySqlCommand cmd = new MySqlCommand(query, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@studentId", studentId);
                cmd.Parameters.AddWithValue("@electionId", currentElectionId);

                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Close();
        }

        private class CandidateItem
        {
            public int CandidateId { get; set; }
            public string FullName { get; set; }
            public string Position { get; set; }
            public string PartyList { get; set; }
        }
    }
}