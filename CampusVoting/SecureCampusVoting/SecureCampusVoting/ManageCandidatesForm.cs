using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SecureCampusVoting.Database;

namespace SecureCampusVoting
{
    public partial class ManageCandidatesForm : Form
    {
        private TextBox txtElectionTitle;
        private TextBox txtNewElectionTitle;
        private TextBox txtPartyListName;
        private TextBox txtPositionName;
        private TextBox txtFullName;

        private ComboBox cmbElection;
        private ComboBox cmbPartyList;
        private ComboBox cmbPosition;
        private ComboBox cmbCandidatePartyList;

        private DataGridView gridCandidates;

        private Panel sectionPanel;

        private Button btnNavElection;
        private Button btnNavPartyList;
        private Button btnNavPosition;
        private Button btnNavCandidate;

        private int selectedCandidateId = 0;
        private int selectedCandidateElectionId = 0;
        private int lastSelectedElectionId = 0;

        private bool isAdminMode = false;

        private bool isLoadingElectionCombo = false;
        private bool isLoadingPartyListCombo = false;
        private bool isLoadingPositionCombo = false;
        private bool isLoadingCandidateFromTable = false;

        private string currentSection = "Election";

        private readonly Color DarkBlue = Color.FromArgb(15, 38, 71);
        private readonly Color MainBlue = Color.FromArgb(15, 78, 140);
        private readonly Color LightGray = Color.FromArgb(232, 238, 247);
        private readonly Color PageBg = Color.FromArgb(245, 247, 251);
        private readonly Color Green = Color.FromArgb(35, 125, 80);
        private readonly Color Red = Color.FromArgb(180, 45, 45);

        public ManageCandidatesForm()
        {
            InitializeComponent();

            isAdminMode = false;

            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Manage Elections & Candidates";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1150, 750);
            BackColor = PageBg;

            BuildDesign();
            ShowElectionSection();
            LoadCandidatesForSelectedElection();
        }

        public ManageCandidatesForm(bool adminMode)
        {
            InitializeComponent();

            isAdminMode = adminMode;

            AutoScaleMode = AutoScaleMode.Dpi;
            Text = isAdminMode ? "Manage Candidates - Admin Mode" : "Manage Elections & Candidates";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1150, 750);
            BackColor = PageBg;

            BuildDesign();

            if (isAdminMode)
            {
                ShowCandidateSection();
            }
            else
            {
                ShowElectionSection();
            }

            LoadCandidatesForSelectedElection();
        }

        private void BuildDesign()
        {
            Controls.Clear();

            TableLayoutPanel mainLayout = new TableLayoutPanel();
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.RowCount = 2;
            mainLayout.ColumnCount = 1;
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 145));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(mainLayout);

            Panel header = new Panel();
            header.Dock = DockStyle.Fill;
            header.BackColor = DarkBlue;
            header.Padding = new Padding(40, 25, 40, 20);

            Label title = new Label();
            title.Text = isAdminMode ? "Manage Candidates" : "Manage Elections & Candidates";
            title.Font = new Font("Segoe UI", 26, FontStyle.Bold);
            title.ForeColor = Color.White;
            title.Dock = DockStyle.Top;
            title.Height = 70;
            title.TextAlign = ContentAlignment.MiddleLeft;

            Label subtitle = new Label();
            subtitle.Text = isAdminMode
                ? "Add, update, and manage candidates for existing elections."
                : "Create elections, manage party lists, positions, and candidates per election.";
            subtitle.Font = new Font("Segoe UI", 12);
            subtitle.ForeColor = Color.FromArgb(210, 225, 245);
            subtitle.Dock = DockStyle.Top;
            subtitle.Height = 45;
            subtitle.TextAlign = ContentAlignment.MiddleLeft;

            header.Controls.Add(subtitle);
            header.Controls.Add(title);
            mainLayout.Controls.Add(header, 0, 0);

            TableLayoutPanel content = new TableLayoutPanel();
            content.Dock = DockStyle.Fill;
            content.ColumnCount = 2;
            content.RowCount = 1;
            content.Padding = new Padding(30);
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 480));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            mainLayout.Controls.Add(content, 0, 1);

            Panel leftCard = new Panel();
            leftCard.Dock = DockStyle.Fill;
            leftCard.BackColor = Color.White;
            leftCard.Padding = new Padding(20);
            content.Controls.Add(leftCard, 0, 0);

            TableLayoutPanel leftLayout = new TableLayoutPanel();
            leftLayout.Dock = DockStyle.Fill;
            leftLayout.RowCount = 2;
            leftLayout.ColumnCount = 1;
            leftLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            leftLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            leftCard.Controls.Add(leftLayout);

            FlowLayoutPanel navPanel = new FlowLayoutPanel();
            navPanel.Dock = DockStyle.Fill;
            navPanel.FlowDirection = FlowDirection.LeftToRight;
            navPanel.WrapContents = false;
            navPanel.Padding = new Padding(0, 5, 0, 5);

            btnNavElection = CreateNavButton("Election");
            btnNavPartyList = CreateNavButton("Party List");
            btnNavPosition = CreateNavButton("Position");
            btnNavCandidate = CreateNavButton("Candidate");

            btnNavElection.Click += (s, e) => ShowElectionSection();
            btnNavPartyList.Click += (s, e) => ShowPartyListSection();
            btnNavPosition.Click += (s, e) => ShowPositionSection();
            btnNavCandidate.Click += (s, e) => ShowCandidateSection();

            if (!isAdminMode)
            {
                navPanel.Controls.Add(btnNavElection);
            }

            navPanel.Controls.Add(btnNavPartyList);
            navPanel.Controls.Add(btnNavPosition);
            navPanel.Controls.Add(btnNavCandidate);

            leftLayout.Controls.Add(navPanel, 0, 0);

            sectionPanel = new Panel();
            sectionPanel.Dock = DockStyle.Fill;
            sectionPanel.BackColor = Color.White;
            sectionPanel.Padding = new Padding(5, 15, 5, 5);
            leftLayout.Controls.Add(sectionPanel, 0, 1);

            Panel tableCard = new Panel();
            tableCard.Dock = DockStyle.Fill;
            tableCard.BackColor = Color.White;
            tableCard.Padding = new Padding(25);
            content.Controls.Add(tableCard, 1, 0);

            TableLayoutPanel tableLayout = new TableLayoutPanel();
            tableLayout.Dock = DockStyle.Fill;
            tableLayout.RowCount = 3;
            tableLayout.ColumnCount = 1;
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            tableCard.Controls.Add(tableLayout);

            Label listTitle = new Label();
            listTitle.Text = "Candidate List";
            listTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            listTitle.ForeColor = DarkBlue;
            listTitle.Dock = DockStyle.Fill;
            listTitle.TextAlign = ContentAlignment.MiddleLeft;

            gridCandidates = new DataGridView();
            gridCandidates.Dock = DockStyle.Fill;
            gridCandidates.ReadOnly = true;
            gridCandidates.AllowUserToAddRows = false;
            gridCandidates.AllowUserToDeleteRows = false;
            gridCandidates.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridCandidates.MultiSelect = false;
            gridCandidates.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridCandidates.BackgroundColor = Color.White;
            gridCandidates.BorderStyle = BorderStyle.None;
            gridCandidates.RowHeadersVisible = false;
            gridCandidates.Font = new Font("Segoe UI", 10);
            gridCandidates.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            gridCandidates.RowTemplate.Height = 35;
            gridCandidates.CellClick += GridCandidates_CellClick;

            FlowLayoutPanel bottomButtons = new FlowLayoutPanel();
            bottomButtons.Dock = DockStyle.Fill;
            bottomButtons.FlowDirection = FlowDirection.LeftToRight;
            bottomButtons.Padding = new Padding(0, 10, 0, 0);

            Button btnRefresh = CreateButton("Refresh", MainBlue, Color.White);
            btnRefresh.Width = 140;
            btnRefresh.Height = 45;
            btnRefresh.Dock = DockStyle.None;
            btnRefresh.Click += (s, e) =>
            {
                RefreshCurrentSection();
            };

            Button btnBack = CreateButton("Back", Red, Color.White);
            btnBack.Width = 140;
            btnBack.Height = 45;
            btnBack.Dock = DockStyle.None;
            btnBack.Click += (s, e) => Close();

            bottomButtons.Controls.Add(btnRefresh);
            bottomButtons.Controls.Add(btnBack);

            tableLayout.Controls.Add(listTitle, 0, 0);
            tableLayout.Controls.Add(gridCandidates, 0, 1);
            tableLayout.Controls.Add(bottomButtons, 0, 2);
        }

        private Button CreateNavButton(string text)
        {
            Button button = new Button();
            button.Text = text;
            button.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            button.Width = 100;
            button.Height = 42;
            button.Margin = new Padding(0, 0, 8, 0);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
            button.BackColor = LightGray;
            button.ForeColor = DarkBlue;
            return button;
        }

        private void SetActiveNav(Button activeButton)
        {
            Button[] buttons = { btnNavElection, btnNavPartyList, btnNavPosition, btnNavCandidate };

            foreach (Button btn in buttons)
            {
                if (btn == null) continue;
                btn.BackColor = LightGray;
                btn.ForeColor = DarkBlue;
            }

            activeButton.BackColor = MainBlue;
            activeButton.ForeColor = Color.White;
        }

        private void RefreshCurrentSection()
        {
            if (currentSection == "Election")
            {
                ShowElectionSection();
            }
            else if (currentSection == "PartyList")
            {
                ShowPartyListSection();
            }
            else if (currentSection == "Position")
            {
                ShowPositionSection();
            }
            else if (currentSection == "Candidate")
            {
                ShowCandidateSection(lastSelectedElectionId);
            }
        }

        private void ShowElectionSection()
        {
            if (isAdminMode)
            {
                MessageBox.Show(
                    "Admins cannot create, update, open, or close elections.\n\nElection control is reserved for Super Admin.",
                    "Access Restricted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                ShowCandidateSection();
                return;
            }

            currentSection = "Election";
            SetActiveNav(btnNavElection);
            sectionPanel.Controls.Clear();

            TableLayoutPanel layout = CreateSectionLayout(13);
            sectionPanel.Controls.Add(layout);

            Label sectionTitle = CreateSectionTitle("Election Setup");

            cmbElection = CreateComboBox();
            cmbElection.SelectedIndexChanged += CmbElection_SelectedIndexChanged;

            txtElectionTitle = CreateTextBox();
            txtNewElectionTitle = CreateTextBox();

            Button btnAddElection = CreateButton("Add New Election", MainBlue, Color.White);
            btnAddElection.Click += BtnAddElection_Click;

            Button btnUpdate = CreateButton("Update Selected Election Title", Green, Color.White);
            btnUpdate.Click += BtnUpdateElectionTitle_Click;

            Button btnOpen = CreateButton("Open Selected Election", MainBlue, Color.White);
            btnOpen.Click += BtnOpenElection_Click;

            Button btnClose = CreateButton("Close Selected Election", Red, Color.White);
            btnClose.Click += BtnCloseElection_Click;

            layout.Controls.Add(sectionTitle, 0, 0);
            layout.Controls.Add(CreateLabel("New Election Title"), 0, 1);
            layout.Controls.Add(txtNewElectionTitle, 0, 2);
            layout.Controls.Add(btnAddElection, 0, 3);
            layout.Controls.Add(CreateLabel("Select Existing Election"), 0, 4);
            layout.Controls.Add(cmbElection, 0, 5);
            layout.Controls.Add(CreateLabel("Selected Election Title"), 0, 6);
            layout.Controls.Add(txtElectionTitle, 0, 7);
            layout.Controls.Add(btnUpdate, 0, 8);
            layout.Controls.Add(btnOpen, 0, 9);
            layout.Controls.Add(btnClose, 0, 10);

            LoadElections(lastSelectedElectionId);
            LoadCandidatesForSelectedElection();
        }

        private void ShowPartyListSection()
        {
            currentSection = "PartyList";
            SetActiveNav(btnNavPartyList);
            sectionPanel.Controls.Clear();

            TableLayoutPanel layout = CreateSectionLayout(13);
            sectionPanel.Controls.Add(layout);

            Label sectionTitle = CreateSectionTitle("Party List Setup");

            cmbElection = CreateComboBox();
            cmbElection.SelectedIndexChanged += PartyListElection_SelectedIndexChanged;

            cmbPartyList = CreateComboBox();
            cmbPartyList.SelectedIndexChanged += CmbPartyList_SelectedIndexChanged;

            txtPartyListName = CreateTextBox();

            Button btnAdd = CreateButton("Register Party List", MainBlue, Color.White);
            btnAdd.Click += BtnAddPartyList_Click;

            Button btnUpdate = CreateButton("Update Selected Party List", Green, Color.White);
            btnUpdate.Click += BtnUpdatePartyList_Click;

            Button btnDelete = CreateButton("Delete Selected Party List", Red, Color.White);
            btnDelete.Click += BtnDeletePartyList_Click;

            layout.Controls.Add(sectionTitle, 0, 0);
            layout.Controls.Add(CreateLabel("Election"), 0, 1);
            layout.Controls.Add(cmbElection, 0, 2);
            layout.Controls.Add(CreateLabel("Select Party List"), 0, 3);
            layout.Controls.Add(cmbPartyList, 0, 4);
            layout.Controls.Add(CreateLabel("Party List Name"), 0, 5);
            layout.Controls.Add(txtPartyListName, 0, 6);
            layout.Controls.Add(btnAdd, 0, 7);
            layout.Controls.Add(btnUpdate, 0, 8);
            layout.Controls.Add(btnDelete, 0, 9);

            LoadElections(lastSelectedElectionId);
            LoadPartyLists();

            if (cmbPartyList.Items.Count > 0)
            {
                LoadCandidatesBySelectedPartyList();
            }
            else
            {
                ClearCandidateTable();
            }
        }

        private void ShowPositionSection()
        {
            currentSection = "Position";
            SetActiveNav(btnNavPosition);
            sectionPanel.Controls.Clear();

            TableLayoutPanel layout = CreateSectionLayout(11);
            sectionPanel.Controls.Add(layout);

            Label sectionTitle = CreateSectionTitle("Position Setup");

            cmbPosition = CreateComboBox();
            cmbPosition.SelectedIndexChanged += CmbPosition_SelectedIndexChanged;

            txtPositionName = CreateTextBox();

            Button btnAdd = CreateButton("Register Position", MainBlue, Color.White);
            btnAdd.Click += BtnAddPosition_Click;

            Button btnUpdate = CreateButton("Update Selected Position", Green, Color.White);
            btnUpdate.Click += BtnUpdatePosition_Click;

            Button btnDelete = CreateButton("Delete Selected Position", Red, Color.White);
            btnDelete.Click += BtnDeletePosition_Click;

            layout.Controls.Add(sectionTitle, 0, 0);
            layout.Controls.Add(CreateLabel("Select Position"), 0, 1);
            layout.Controls.Add(cmbPosition, 0, 2);
            layout.Controls.Add(CreateLabel("Position Name"), 0, 3);
            layout.Controls.Add(txtPositionName, 0, 4);
            layout.Controls.Add(btnAdd, 0, 5);
            layout.Controls.Add(btnUpdate, 0, 6);
            layout.Controls.Add(btnDelete, 0, 7);

            LoadPositions(true);
            LoadCandidatesForSelectedElection();
        }

        private void ShowCandidateSection()
        {
            ShowCandidateSection(lastSelectedElectionId);
        }

        private void ShowCandidateSection(int preferredElectionId)
        {
            currentSection = "Candidate";
            SetActiveNav(btnNavCandidate);
            sectionPanel.Controls.Clear();

            TableLayoutPanel layout = CreateSectionLayout(15);
            sectionPanel.Controls.Add(layout);

            Label sectionTitle = CreateSectionTitle("Candidate Setup");

            cmbElection = CreateComboBox();
            cmbElection.SelectedIndexChanged += CandidateElection_SelectedIndexChanged;

            txtFullName = CreateTextBox();
            cmbPosition = CreateComboBox();
            cmbCandidatePartyList = CreateComboBox();

            Button btnAdd = CreateButton("Add Candidate", MainBlue, Color.White);
            btnAdd.Click += BtnAddCandidate_Click;

            Button btnUpdate = CreateButton("Update Selected Candidate", Green, Color.White);
            btnUpdate.Click += BtnUpdateCandidate_Click;

            Button btnDelete = CreateButton("Delete Selected Candidate", Red, Color.White);
            btnDelete.Click += BtnDeleteCandidate_Click;

            Button btnClear = CreateButton("Clear Fields", LightGray, DarkBlue);
            btnClear.Click += BtnClear_Click;

            layout.Controls.Add(sectionTitle, 0, 0);
            layout.Controls.Add(CreateLabel("Election"), 0, 1);
            layout.Controls.Add(cmbElection, 0, 2);
            layout.Controls.Add(CreateLabel("Candidate Full Name"), 0, 3);
            layout.Controls.Add(txtFullName, 0, 4);
            layout.Controls.Add(CreateLabel("Position"), 0, 5);
            layout.Controls.Add(cmbPosition, 0, 6);
            layout.Controls.Add(CreateLabel("Party List"), 0, 7);
            layout.Controls.Add(cmbCandidatePartyList, 0, 8);
            layout.Controls.Add(btnAdd, 0, 9);
            layout.Controls.Add(btnUpdate, 0, 10);
            layout.Controls.Add(btnDelete, 0, 11);
            layout.Controls.Add(btnClear, 0, 12);

            LoadElections(preferredElectionId);
            LoadPositions(false);
            LoadPartyLists();
            LoadCandidatesForSelectedElection();
        }

        // DESIGN FIX: Adjusted RowHeights so Button text isn't cut off
        private TableLayoutPanel CreateSectionLayout(int rows)
        {
            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = rows;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));

            for (int i = 1; i < rows - 1; i++)
            {
                // Changed from 52 to 60 for better button height
                // Changed from 35 to 40 for better label spacing
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, i % 2 == 1 ? 40 : 60));
            }

            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            return layout;
        }

        private Label CreateSectionTitle(string text)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            label.ForeColor = DarkBlue;
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleLeft;
            return label;
        }

        private Label CreateLabel(string text)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(45, 55, 75);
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

        // DESIGN FIX: Adjusted Font, Alignment, and Margin to prevent cut-off
        private Button CreateButton(string text, Color backColor, Color foreColor)
        {
            Button button = new Button();
            button.Text = text;
            button.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold); // Adjusted font
            button.Dock = DockStyle.Fill;
            button.BackColor = backColor;
            button.ForeColor = foreColor;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
            button.TextAlign = ContentAlignment.MiddleCenter; // Centered
            button.Margin = new Padding(0, 3, 0, 3); // Better padding
            return button;
        }

        private int GetSelectedElectionId()
        {
            if (cmbElection != null && cmbElection.SelectedItem is ElectionItem selected)
            {
                lastSelectedElectionId = selected.ElectionId;
                return selected.ElectionId;
            }

            return lastSelectedElectionId;
        }

        private void LoadElections()
        {
            LoadElections(lastSelectedElectionId);
        }

        // DATABASE FIX: Safe reading to prevent Line 440 error
        private void LoadElections(int preferredElectionId)
        {
            if (cmbElection == null) return;

            try
            {
                isLoadingElectionCombo = true;

                int electionIdToSelect = preferredElectionId;

                if (electionIdToSelect == 0 && cmbElection.SelectedItem is ElectionItem selectedBefore)
                {
                    electionIdToSelect = selectedBefore.ElectionId;
                }

                cmbElection.Items.Clear();

                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string query = "SELECT election_id, election_name, election_status FROM elections ORDER BY election_id DESC";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = Convert.ToInt32(reader["election_id"]);
                            string name = reader["election_name"].ToString();
                            string status = "Pending";

                            try
                            {
                                if (reader["election_status"] != DBNull.Value)
                                {
                                    status = reader["election_status"].ToString();
                                }
                            }
                            catch { }

                            cmbElection.Items.Add(new ElectionItem
                            {
                                ElectionId = id,
                                ElectionName = name,
                                ElectionStatus = status
                            });
                        }
                    }
                }

                if (cmbElection.Items.Count > 0)
                {
                    int indexToSelect = 0;

                    for (int i = 0; i < cmbElection.Items.Count; i++)
                    {
                        ElectionItem item = (ElectionItem)cmbElection.Items[i];

                        if (item.ElectionId == electionIdToSelect)
                        {
                            indexToSelect = i;
                            break;
                        }
                    }

                    cmbElection.SelectedIndex = indexToSelect;

                    if (cmbElection.SelectedItem is ElectionItem selected)
                    {
                        lastSelectedElectionId = selected.ElectionId;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load elections:\n\n" + ex.Message);
            }
            finally
            {
                isLoadingElectionCombo = false;
            }
        }

        private void LoadPartyLists()
        {
            try
            {
                int electionId = GetSelectedElectionId();

                isLoadingPartyListCombo = true;

                if (cmbPartyList != null)
                {
                    cmbPartyList.Items.Clear();
                }

                if (cmbCandidatePartyList != null)
                {
                    cmbCandidatePartyList.Items.Clear();
                }

                if (electionId == 0)
                {
                    isLoadingPartyListCombo = false;
                    return;
                }

                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT partylist_name
                        FROM party_lists
                        WHERE election_id = @electionId
                        ORDER BY partylist_id ASC";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@electionId", electionId);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string name = reader["partylist_name"].ToString();

                                if (cmbPartyList != null)
                                {
                                    cmbPartyList.Items.Add(name);
                                }

                                if (cmbCandidatePartyList != null)
                                {
                                    cmbCandidatePartyList.Items.Add(name);
                                }
                            }
                        }
                    }
                }

                if (cmbPartyList != null && cmbPartyList.Items.Count > 0)
                {
                    cmbPartyList.SelectedIndex = 0;
                }

                if (cmbCandidatePartyList != null && cmbCandidatePartyList.Items.Count > 0)
                {
                    cmbCandidatePartyList.SelectedIndex = 0;
                }

                isLoadingPartyListCombo = false;
            }
            catch (Exception ex)
            {
                isLoadingPartyListCombo = false;
                MessageBox.Show("Failed to load party lists:\n\n" + ex.Message);
            }
        }

        private void LoadPositions(bool includeAllPositions)
        {
            try
            {
                if (cmbPosition == null) return;

                isLoadingPositionCombo = true;

                cmbPosition.Items.Clear();

                if (includeAllPositions)
                {
                    cmbPosition.Items.Add("All Positions");
                }

                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT position_name
                        FROM positions
                        ORDER BY position_id ASC";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cmbPosition.Items.Add(reader["position_name"].ToString());
                        }
                    }
                }

                if (cmbPosition.Items.Count > 0)
                {
                    cmbPosition.SelectedIndex = 0;
                }

                isLoadingPositionCombo = false;
            }
            catch (Exception ex)
            {
                isLoadingPositionCombo = false;
                MessageBox.Show("Failed to load positions:\n\n" + ex.Message);
            }
        }

        private void ClearCandidateTable()
        {
            DataTable table = new DataTable();
            table.Columns.Add("Election ID");
            table.Columns.Add("ID");
            table.Columns.Add("Election");
            table.Columns.Add("Candidate Name");
            table.Columns.Add("Position");
            table.Columns.Add("Party List");

            gridCandidates.DataSource = table;

            if (gridCandidates.Columns.Contains("Election ID"))
            {
                gridCandidates.Columns["Election ID"].Visible = false;
            }
        }

        private void LoadCandidatesForSelectedElection()
        {
            int electionId = GetSelectedElectionId();
            LoadCandidates(electionId, "", "");
        }

        private void LoadCandidatesBySelectedPartyList()
        {
            if (cmbPartyList == null || cmbPartyList.SelectedItem == null)
            {
                ClearCandidateTable();
                return;
            }

            int electionId = GetSelectedElectionId();
            string partyList = cmbPartyList.SelectedItem.ToString();

            LoadCandidates(electionId, partyList, "");
        }

        private void LoadCandidatesBySelectedPosition()
        {
            if (cmbPosition == null || cmbPosition.SelectedItem == null)
            {
                LoadCandidatesForSelectedElection();
                return;
            }

            string selectedPosition = cmbPosition.SelectedItem.ToString();

            if (selectedPosition == "All Positions")
            {
                LoadCandidatesForSelectedElection();
                return;
            }

            int electionId = GetSelectedElectionId();
            LoadCandidates(electionId, "", selectedPosition);
        }

        private void LoadCandidates(int electionId, string partyListFilter, string positionFilter)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            c.election_id AS 'Election ID',
                            c.candidate_id AS 'ID',
                            e.election_name AS 'Election',
                            c.full_name AS 'Candidate Name',
                            c.position AS 'Position',
                            c.partylist AS 'Party List'
                        FROM candidates c
                        INNER JOIN elections e ON c.election_id = e.election_id
                        LEFT JOIN positions p ON c.position = p.position_name
                        WHERE (@electionId = 0 OR c.election_id = @electionId)
                        AND (@partyList = '' OR c.partylist = @partyList)
                        AND (@positionName = '' OR c.position = @positionName)
                        ORDER BY e.election_id DESC, p.position_id ASC, c.candidate_id ASC";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@electionId", electionId);
                        cmd.Parameters.AddWithValue("@partyList", partyListFilter);
                        cmd.Parameters.AddWithValue("@positionName", positionFilter);

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            DataTable table = new DataTable();
                            adapter.Fill(table);
                            gridCandidates.DataSource = table;
                        }
                    }

                    if (gridCandidates.Columns.Contains("Election ID"))
                    {
                        gridCandidates.Columns["Election ID"].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load candidates:\n\n" + ex.Message);
            }
        }

        private void HighlightCandidateRow(int candidateId)
        {
            if (gridCandidates == null || gridCandidates.Rows.Count == 0)
            {
                return;
            }

            gridCandidates.ClearSelection();

            foreach (DataGridViewRow row in gridCandidates.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells["ID"].Value != null &&
                    int.TryParse(row.Cells["ID"].Value.ToString(), out int rowCandidateId) &&
                    rowCandidateId == candidateId)
                {
                    row.Selected = true;

                    if (gridCandidates.Columns.Contains("Candidate Name"))
                    {
                        gridCandidates.CurrentCell = row.Cells["Candidate Name"];
                    }
                    else
                    {
                        gridCandidates.CurrentCell = row.Cells[0];
                    }

                    if (row.Index >= 0)
                    {
                        gridCandidates.FirstDisplayedScrollingRowIndex = row.Index;
                    }

                    break;
                }
            }
        }

        private void GridCandidates_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (isLoadingCandidateFromTable) return;
            if (e.RowIndex < 0) return;
            if (gridCandidates.Rows[e.RowIndex].IsNewRow) return;

            DataGridViewRow row = gridCandidates.Rows[e.RowIndex];

            if (row.Cells["Election ID"].Value == null ||
                row.Cells["ID"].Value == null ||
                string.IsNullOrWhiteSpace(row.Cells["ID"].Value.ToString()))
            {
                return;
            }

            isLoadingCandidateFromTable = true;

            selectedCandidateElectionId = Convert.ToInt32(row.Cells["Election ID"].Value);
            selectedCandidateId = Convert.ToInt32(row.Cells["ID"].Value);
            lastSelectedElectionId = selectedCandidateElectionId;

            string candidateName = row.Cells["Candidate Name"].Value?.ToString() ?? "";
            string position = row.Cells["Position"].Value?.ToString() ?? "";
            string partyList = row.Cells["Party List"].Value?.ToString() ?? "";

            int clickedCandidateId = selectedCandidateId;

            ShowCandidateSection(selectedCandidateElectionId);

            txtFullName.Text = candidateName;

            if (!string.IsNullOrWhiteSpace(position) && cmbPosition.Items.Contains(position))
            {
                cmbPosition.SelectedItem = position;
            }

            if (!string.IsNullOrWhiteSpace(partyList) && cmbCandidatePartyList.Items.Contains(partyList))
            {
                cmbCandidatePartyList.SelectedItem = partyList;
            }

            HighlightCandidateRow(clickedCandidateId);

            isLoadingCandidateFromTable = false;
        }

        private void CandidateElection_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoadingElectionCombo) return;
            if (isLoadingCandidateFromTable) return;

            lastSelectedElectionId = GetSelectedElectionId();

            LoadPositions(false);
            LoadPartyLists();
            LoadCandidatesForSelectedElection();
        }

        private void PartyListElection_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoadingElectionCombo) return;

            lastSelectedElectionId = GetSelectedElectionId();

            LoadPartyLists();

            if (cmbPartyList != null && cmbPartyList.Items.Count > 0)
            {
                LoadCandidatesBySelectedPartyList();
            }
            else
            {
                ClearCandidateTable();
            }
        }

        private void CmbElection_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoadingElectionCombo) return;

            if (cmbElection.SelectedItem is ElectionItem selectedElection && txtElectionTitle != null)
            {
                lastSelectedElectionId = selectedElection.ElectionId;
                txtElectionTitle.Text = selectedElection.ElectionName;
                LoadCandidatesForSelectedElection();
            }
        }

        private void CmbPartyList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoadingPartyListCombo) return;

            if (cmbPartyList.SelectedItem != null && txtPartyListName != null)
            {
                txtPartyListName.Text = cmbPartyList.SelectedItem.ToString();

                if (currentSection == "PartyList")
                {
                    LoadCandidatesBySelectedPartyList();
                }
            }
        }

        private void CmbPosition_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoadingPositionCombo) return;

            if (cmbPosition.SelectedItem != null && txtPositionName != null)
            {
                string selectedPosition = cmbPosition.SelectedItem.ToString();

                if (selectedPosition == "All Positions")
                {
                    txtPositionName.Clear();
                }
                else
                {
                    txtPositionName.Text = selectedPosition;
                }

                if (currentSection == "Position")
                {
                    LoadCandidatesBySelectedPosition();
                }
            }
        }

        // POLICY FIX: Add Election as 'Pending'
        private void BtnAddElection_Click(object sender, EventArgs e)
        {
            if (isAdminMode)
            {
                MessageBox.Show("Admins cannot add elections.");
                return;
            }

            string electionTitle = txtNewElectionTitle.Text.Trim();

            if (string.IsNullOrWhiteSpace(electionTitle))
            {
                MessageBox.Show("New election title is required.");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string query = @"
                        INSERT INTO elections (election_name, election_status)
                        VALUES (@electionName, 'Pending')"; // Fixed to Pending

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@electionName", electionTitle);
                        cmd.ExecuteNonQuery();
                    }

                    InsertAuditLog("Added new election: " + electionTitle);

                    MessageBox.Show("New election added successfully.");
                    txtNewElectionTitle.Clear();
                    LoadElections();
                    LoadCandidatesForSelectedElection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to add election:\n\n" + ex.Message);
            }
        }

        private void BtnUpdateElectionTitle_Click(object sender, EventArgs e)
        {
            if (isAdminMode)
            {
                MessageBox.Show("Admins cannot update election titles.");
                return;
            }

            int electionId = GetSelectedElectionId();

            if (electionId == 0)
            {
                MessageBox.Show("No election selected.");
                return;
            }

            string newTitle = txtElectionTitle.Text.Trim();

            if (string.IsNullOrWhiteSpace(newTitle))
            {
                MessageBox.Show("Election title cannot be empty.");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string query = @"
                        UPDATE elections
                        SET election_name = @electionName
                        WHERE election_id = @electionId";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@electionName", newTitle);
                        cmd.Parameters.AddWithValue("@electionId", electionId);
                        cmd.ExecuteNonQuery();
                    }

                    InsertAuditLog("Updated election title to: " + newTitle);

                    MessageBox.Show("Election title updated successfully.");
                    LoadElections(electionId);
                    LoadCandidatesForSelectedElection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update election title:\n\n" + ex.Message);
            }
        }

        // POLICY FIX: Block opening if Closed
        private void BtnOpenElection_Click(object sender, EventArgs e)
        {
            if (isAdminMode)
            {
                MessageBox.Show("Admins cannot open elections.");
                return;
            }

            int electionId = GetSelectedElectionId();

            if (electionId == 0)
            {
                MessageBox.Show("No election selected.");
                return;
            }

            if (cmbElection.SelectedItem is ElectionItem selected)
            {
                if (selected.ElectionStatus == "Closed")
                {
                    MessageBox.Show(
                        "This election has already been finalized and closed.\n\n" +
                        "System policy prohibits reopening closed elections to maintain audit integrity.",
                        "Reopening Prohibited",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Stop
                    );
                    return;
                }
            }

            DialogResult confirm = MessageBox.Show(
                "Open this election?\n\nAll other elections will be closed.",
                "Confirm Open Election",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    using (MySqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            string closeAll = "UPDATE elections SET election_status = 'Closed'";

                            using (MySqlCommand cmd = new MySqlCommand(closeAll, conn, transaction))
                            {
                                cmd.ExecuteNonQuery();
                            }

                            string openSelected = @"
                                UPDATE elections
                                SET election_status = 'Open'
                                WHERE election_id = @electionId";

                            using (MySqlCommand cmd = new MySqlCommand(openSelected, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@electionId", electionId);
                                cmd.ExecuteNonQuery();
                            }

                            InsertAuditLogTransaction(conn, transaction, "Opened election ID: " + electionId);

                            transaction.Commit();

                            MessageBox.Show("Election opened successfully.");
                            LoadElections(electionId);
                            LoadCandidatesForSelectedElection();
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
                MessageBox.Show("Failed to open election:\n\n" + ex.Message);
            }
        }

        // POLICY FIX: Updated Warning Message
        private void BtnCloseElection_Click(object sender, EventArgs e)
        {
            if (isAdminMode)
            {
                MessageBox.Show("Admins cannot close elections.");
                return;
            }

            int electionId = GetSelectedElectionId();

            if (electionId == 0)
            {
                MessageBox.Show("No election selected.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Close this election permanently?\n\nWARNING: You will not be able to reopen it.",
                "Confirm Permanent Closure",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string query = @"
                        UPDATE elections
                        SET election_status = 'Closed'
                        WHERE election_id = @electionId";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@electionId", electionId);
                        cmd.ExecuteNonQuery();
                    }

                    InsertAuditLog("Closed election ID: " + electionId);

                    MessageBox.Show("Election closed successfully.");
                    LoadElections(electionId);
                    LoadCandidatesForSelectedElection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to close election:\n\n" + ex.Message);
            }
        }

        private void BtnAddPartyList_Click(object sender, EventArgs e)
        {
            int electionId = GetSelectedElectionId();

            if (electionId == 0)
            {
                MessageBox.Show("Please select an election first.");
                return;
            }

            string partyListName = txtPartyListName.Text.Trim();

            if (string.IsNullOrWhiteSpace(partyListName))
            {
                MessageBox.Show("Party list name is required.");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string query = @"
                        INSERT INTO party_lists (election_id, partylist_name)
                        VALUES (@electionId, @partyListName)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@electionId", electionId);
                        cmd.Parameters.AddWithValue("@partyListName", partyListName);
                        cmd.ExecuteNonQuery();
                    }

                    InsertAuditLog("Registered party list: " + partyListName + " for election ID: " + electionId);

                    MessageBox.Show("Party list registered successfully.");
                    LoadPartyLists();
                    LoadCandidatesBySelectedPartyList();
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    MessageBox.Show("Party list already exists.");
                }
                else
                {
                    MessageBox.Show("Database error:\n\n" + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:\n\n" + ex.Message);
            }
        }

        private void BtnUpdatePartyList_Click(object sender, EventArgs e)
        {
            int electionId = GetSelectedElectionId();

            if (electionId == 0 || cmbPartyList.SelectedItem == null)
            {
                MessageBox.Show("Please select an election and party list.");
                return;
            }

            string oldName = cmbPartyList.SelectedItem.ToString();
            string newName = txtPartyListName.Text.Trim();

            if (string.IsNullOrWhiteSpace(newName))
            {
                MessageBox.Show("Party list name cannot be empty.");
                return;
            }

            if (oldName == newName)
            {
                MessageBox.Show("No changes detected.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Update party list from:\n\n" + oldName + "\n\nto:\n\n" + newName + "?",
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    using (MySqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            string updatePartyList = @"
                                UPDATE party_lists
                                SET partylist_name = @newName
                                WHERE partylist_name = @oldName
                                AND election_id = @electionId";

                            using (MySqlCommand cmd = new MySqlCommand(updatePartyList, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@newName", newName);
                                cmd.Parameters.AddWithValue("@oldName", oldName);
                                cmd.Parameters.AddWithValue("@electionId", electionId);
                                cmd.ExecuteNonQuery();
                            }

                            string updateCandidates = @"
                                UPDATE candidates
                                SET partylist = @newName
                                WHERE partylist = @oldName
                                AND election_id = @electionId";

                            using (MySqlCommand cmd = new MySqlCommand(updateCandidates, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@newName", newName);
                                cmd.Parameters.AddWithValue("@oldName", oldName);
                                cmd.Parameters.AddWithValue("@electionId", electionId);
                                cmd.ExecuteNonQuery();
                            }

                            InsertAuditLogTransaction(conn, transaction, "Updated party list: " + oldName + " to " + newName);

                            transaction.Commit();

                            MessageBox.Show("Party list updated successfully.");
                            LoadPartyLists();
                            LoadCandidatesBySelectedPartyList();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    MessageBox.Show("Another party list with that name already exists.");
                }
                else
                {
                    MessageBox.Show("Database error:\n\n" + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update party list:\n\n" + ex.Message);
            }
        }

        private void BtnDeletePartyList_Click(object sender, EventArgs e)
        {
            int electionId = GetSelectedElectionId();

            if (electionId == 0 || cmbPartyList.SelectedItem == null)
            {
                MessageBox.Show("Please select an election and party list.");
                return;
            }

            string partyListName = cmbPartyList.SelectedItem.ToString();

            DialogResult confirm = MessageBox.Show(
                "Delete this party list?\n\n" + partyListName + "\n\nCandidates using this party list will keep no party list.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    using (MySqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            string clearCandidates = @"
                                UPDATE candidates
                                SET partylist = ''
                                WHERE partylist = @partyListName
                                AND election_id = @electionId";

                            using (MySqlCommand cmd = new MySqlCommand(clearCandidates, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@partyListName", partyListName);
                                cmd.Parameters.AddWithValue("@electionId", electionId);
                                cmd.ExecuteNonQuery();
                            }

                            string deleteQuery = @"
                                DELETE FROM party_lists
                                WHERE partylist_name = @partyListName
                                AND election_id = @electionId";

                            using (MySqlCommand cmd = new MySqlCommand(deleteQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@partyListName", partyListName);
                                cmd.Parameters.AddWithValue("@electionId", electionId);
                                cmd.ExecuteNonQuery();
                            }

                            InsertAuditLogTransaction(conn, transaction, "Deleted party list: " + partyListName);

                            transaction.Commit();

                            MessageBox.Show("Party list deleted successfully.");
                            txtPartyListName.Clear();
                            LoadPartyLists();
                            ClearCandidateTable();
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
                MessageBox.Show("Failed to delete party list:\n\n" + ex.Message);
            }
        }

        private void BtnAddPosition_Click(object sender, EventArgs e)
        {
            string positionName = txtPositionName.Text.Trim();

            if (string.IsNullOrWhiteSpace(positionName))
            {
                MessageBox.Show("Position name is required.");
                return;
            }

            if (positionName == "All Positions")
            {
                MessageBox.Show("This name is reserved. Please use another position name.");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string query = @"
                        INSERT INTO positions (position_name)
                        VALUES (@positionName)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@positionName", positionName);
                        cmd.ExecuteNonQuery();
                    }

                    InsertAuditLog("Registered global position: " + positionName);

                    MessageBox.Show("Position registered successfully.");
                    txtPositionName.Clear();
                    LoadPositions(true);
                    LoadCandidatesForSelectedElection();
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    MessageBox.Show("Position already exists.");
                }
                else
                {
                    MessageBox.Show("Database error:\n\n" + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:\n\n" + ex.Message);
            }
        }

        private void BtnUpdatePosition_Click(object sender, EventArgs e)
        {
            if (cmbPosition.SelectedItem == null)
            {
                MessageBox.Show("Please select a position to update.");
                return;
            }

            string oldName = cmbPosition.SelectedItem.ToString();

            if (oldName == "All Positions")
            {
                MessageBox.Show("Please select a real position to update.");
                return;
            }

            string newName = txtPositionName.Text.Trim();

            if (string.IsNullOrWhiteSpace(newName))
            {
                MessageBox.Show("Position name cannot be empty.");
                return;
            }

            if (newName == "All Positions")
            {
                MessageBox.Show("This name is reserved. Please use another position name.");
                return;
            }

            if (oldName == newName)
            {
                MessageBox.Show("No changes detected.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Update position from:\n\n" + oldName + "\n\nto:\n\n" + newName + "?\n\nThis will update the position name in all elections.",
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    using (MySqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            string updatePosition = @"
                                UPDATE positions
                                SET position_name = @newName
                                WHERE position_name = @oldName";

                            using (MySqlCommand cmd = new MySqlCommand(updatePosition, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@newName", newName);
                                cmd.Parameters.AddWithValue("@oldName", oldName);
                                cmd.ExecuteNonQuery();
                            }

                            string updateCandidates = @"
                                UPDATE candidates
                                SET position = @newName
                                WHERE position = @oldName";

                            using (MySqlCommand cmd = new MySqlCommand(updateCandidates, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@newName", newName);
                                cmd.Parameters.AddWithValue("@oldName", oldName);
                                cmd.ExecuteNonQuery();
                            }

                            InsertAuditLogTransaction(conn, transaction, "Updated global position: " + oldName + " to " + newName);

                            transaction.Commit();

                            MessageBox.Show("Position updated successfully.");
                            LoadPositions(true);
                            LoadCandidatesForSelectedElection();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    MessageBox.Show("Another position with that name already exists.");
                }
                else
                {
                    MessageBox.Show("Database error:\n\n" + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update position:\n\n" + ex.Message);
            }
        }

        private void BtnDeletePosition_Click(object sender, EventArgs e)
        {
            if (cmbPosition.SelectedItem == null)
            {
                MessageBox.Show("Please select a position to delete.");
                return;
            }

            string positionName = cmbPosition.SelectedItem.ToString();

            if (positionName == "All Positions")
            {
                MessageBox.Show("Please select a real position to delete.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Delete this position?\n\n" + positionName + "\n\nCandidates using this position in all elections will keep no position.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    using (MySqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            string clearCandidates = @"
                                UPDATE candidates
                                SET position = ''
                                WHERE position = @positionName";

                            using (MySqlCommand cmd = new MySqlCommand(clearCandidates, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@positionName", positionName);
                                cmd.ExecuteNonQuery();
                            }

                            string deleteQuery = @"
                                DELETE FROM positions
                                WHERE position_name = @positionName";

                            using (MySqlCommand cmd = new MySqlCommand(deleteQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@positionName", positionName);
                                cmd.ExecuteNonQuery();
                            }

                            InsertAuditLogTransaction(conn, transaction, "Deleted global position: " + positionName);

                            transaction.Commit();

                            MessageBox.Show("Position deleted successfully.");
                            txtPositionName.Clear();
                            LoadPositions(true);
                            LoadCandidatesForSelectedElection();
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
                MessageBox.Show("Failed to delete position:\n\n" + ex.Message);
            }
        }

        private void BtnAddCandidate_Click(object sender, EventArgs e)
        {
            int electionId = GetSelectedElectionId();

            if (electionId == 0)
            {
                MessageBox.Show("Please select an election first.");
                return;
            }

            if (cmbPosition == null || cmbPosition.SelectedItem == null)
            {
                MessageBox.Show("Please register and select a position first.");
                return;
            }

            if (cmbCandidatePartyList == null || cmbCandidatePartyList.SelectedItem == null)
            {
                MessageBox.Show("Please register and select a party list first.");
                return;
            }

            string fullName = txtFullName.Text.Trim();
            string position = cmbPosition.Text;
            string partyList = cmbCandidatePartyList.Text;

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Candidate full name is required.");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string query = @"
                        INSERT INTO candidates
                        (election_id, full_name, position, partylist)
                        VALUES
                        (@electionId, @fullName, @position, @partyList)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@electionId", electionId);
                        cmd.Parameters.AddWithValue("@fullName", fullName);
                        cmd.Parameters.AddWithValue("@position", position);
                        cmd.Parameters.AddWithValue("@partyList", partyList);
                        cmd.ExecuteNonQuery();
                    }

                    InsertAuditLog("Added candidate: " + fullName + " for " + position);

                    MessageBox.Show("Candidate added successfully.");
                    ClearFields();
                    LoadCandidatesForSelectedElection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding candidate:\n\n" + ex.Message);
            }
        }

        private void BtnUpdateCandidate_Click(object sender, EventArgs e)
        {
            if (selectedCandidateId == 0)
            {
                MessageBox.Show("Please click/select a candidate from the candidate list first.");
                return;
            }

            int electionId = GetSelectedElectionId();

            if (electionId == 0)
            {
                MessageBox.Show("Please select an election.");
                return;
            }

            if (cmbPosition == null || cmbPosition.SelectedItem == null)
            {
                MessageBox.Show("Please select a position.");
                return;
            }

            if (cmbCandidatePartyList == null || cmbCandidatePartyList.SelectedItem == null)
            {
                MessageBox.Show("Please select a party list.");
                return;
            }

            string fullName = txtFullName.Text.Trim();
            string position = cmbPosition.Text;
            string partyList = cmbCandidatePartyList.Text;

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Candidate full name is required.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Update this candidate?\n\n" +
                "Name: " + fullName + "\n" +
                "Position: " + position + "\n" +
                "Party List: " + partyList,
                "Confirm Candidate Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string query = @"
                        UPDATE candidates
                        SET election_id = @electionId,
                            full_name = @fullName,
                            position = @position,
                            partylist = @partyList
                        WHERE candidate_id = @candidateId";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@electionId", electionId);
                        cmd.Parameters.AddWithValue("@fullName", fullName);
                        cmd.Parameters.AddWithValue("@position", position);
                        cmd.Parameters.AddWithValue("@partyList", partyList);
                        cmd.Parameters.AddWithValue("@candidateId", selectedCandidateId);
                        cmd.ExecuteNonQuery();
                    }

                    InsertAuditLog("Updated candidate ID: " + selectedCandidateId);

                    MessageBox.Show("Candidate updated successfully.");

                    selectedCandidateElectionId = electionId;
                    lastSelectedElectionId = electionId;
                    selectedCandidateId = 0;

                    txtFullName.Clear();

                    LoadCandidatesForSelectedElection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update candidate:\n\n" + ex.Message);
            }
        }

        private void BtnDeleteCandidate_Click(object sender, EventArgs e)
        {
            if (selectedCandidateId == 0)
            {
                MessageBox.Show("Please click/select a candidate from the candidate list first.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this candidate?\n\n" +
                "Note: If this candidate already received votes, deleting may affect result records.",
                "Confirm Delete Candidate",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string countVotesQuery = "SELECT COUNT(*) FROM votes WHERE candidate_id = @candidateId";

                    int voteCount = 0;

                    using (MySqlCommand countCmd = new MySqlCommand(countVotesQuery, conn))
                    {
                        countCmd.Parameters.AddWithValue("@candidateId", selectedCandidateId);
                        voteCount = Convert.ToInt32(countCmd.ExecuteScalar());
                    }

                    if (voteCount > 0)
                    {
                        MessageBox.Show(
                            "This candidate already has vote records and cannot be deleted safely.\n\nYou can edit the candidate instead.",
                            "Delete Blocked",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        return;
                    }

                    string deleteQuery = "DELETE FROM candidates WHERE candidate_id = @candidateId";

                    using (MySqlCommand cmd = new MySqlCommand(deleteQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@candidateId", selectedCandidateId);
                        cmd.ExecuteNonQuery();
                    }

                    InsertAuditLog("Deleted candidate ID: " + selectedCandidateId);

                    MessageBox.Show("Candidate deleted successfully.");

                    int keepElectionId = selectedCandidateElectionId;

                    selectedCandidateId = 0;
                    selectedCandidateElectionId = 0;
                    lastSelectedElectionId = keepElectionId;

                    if (txtFullName != null)
                    {
                        txtFullName.Clear();
                    }

                    LoadCandidatesForSelectedElection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to delete candidate:\n\n" + ex.Message);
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
            }
        }

        private void InsertAuditLogTransaction(MySqlConnection conn, MySqlTransaction transaction, string action)
        {
            string query = "INSERT INTO audit_logs (action) VALUES (@action)";

            using (MySqlCommand cmd = new MySqlCommand(query, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@action", action);
                cmd.ExecuteNonQuery();
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            selectedCandidateId = 0;
            selectedCandidateElectionId = 0;

            if (txtFullName != null)
            {
                txtFullName.Clear();
                txtFullName.Focus();
            }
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