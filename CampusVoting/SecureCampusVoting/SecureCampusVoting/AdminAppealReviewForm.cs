using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SecureCampusVoting.Database;

namespace SecureCampusVoting
{
    public partial class AdminAppealReviewForm : Form
    {
        private DataGridView gridAppeals;
        private TextBox txtReviewerNote;
        private Label lblStatus;

        private int selectedAppealId = 0;
        private int selectedUserId = 0;
        private string selectedUsername = "";

        private readonly Color DarkBlue = Color.FromArgb(15, 38, 71);
        private readonly Color MainBlue = Color.FromArgb(15, 78, 140);
        private readonly Color PageBg = Color.FromArgb(242, 246, 252);
        private readonly Color White = Color.White;
        private readonly Color Green = Color.FromArgb(35, 125, 80);
        private readonly Color Red = Color.FromArgb(185, 45, 45);
        private readonly Color Orange = Color.FromArgb(210, 130, 35);
        private readonly Color GrayText = Color.FromArgb(70, 80, 95);

        public AdminAppealReviewForm()
        {
            InitializeComponent();

            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Admin Account Appeals";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1200, 780);
            BackColor = PageBg;

            BuildDesign();
            LoadAppeals();
        }

        private void BuildDesign()
        {
            Controls.Clear();

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.RowCount = 3;
            root.ColumnCount = 1;
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 130));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 150));
            Controls.Add(root);

            Panel header = new Panel();
            header.Dock = DockStyle.Fill;
            header.BackColor = DarkBlue;
            header.Padding = new Padding(40, 24, 40, 20);

            Label title = new Label();
            title.Text = "Admin Account Appeals";
            title.Font = new Font("Segoe UI", 26, FontStyle.Bold);
            title.ForeColor = White;
            title.Dock = DockStyle.Top;
            title.Height = 60;
            title.TextAlign = ContentAlignment.MiddleLeft;

            Label subtitle = new Label();
            subtitle.Text = "Review disabled admin accounts and approve reactivation requests.";
            subtitle.Font = new Font("Segoe UI", 12);
            subtitle.ForeColor = Color.FromArgb(210, 225, 245);
            subtitle.Dock = DockStyle.Top;
            subtitle.Height = 35;
            subtitle.TextAlign = ContentAlignment.MiddleLeft;

            header.Controls.Add(subtitle);
            header.Controls.Add(title);
            root.Controls.Add(header, 0, 0);

            Panel content = new Panel();
            content.Dock = DockStyle.Fill;
            content.Padding = new Padding(40, 25, 40, 10);
            content.BackColor = PageBg;
            root.Controls.Add(content, 0, 1);

            gridAppeals = new DataGridView();
            gridAppeals.Dock = DockStyle.Fill;
            gridAppeals.ReadOnly = true;
            gridAppeals.AllowUserToAddRows = false;
            gridAppeals.AllowUserToDeleteRows = false;
            gridAppeals.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridAppeals.MultiSelect = false;
            gridAppeals.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridAppeals.BackgroundColor = White;
            gridAppeals.BorderStyle = BorderStyle.None;
            gridAppeals.RowHeadersVisible = false;
            gridAppeals.EnableHeadersVisualStyles = false;
            gridAppeals.ColumnHeadersDefaultCellStyle.BackColor = DarkBlue;
            gridAppeals.ColumnHeadersDefaultCellStyle.ForeColor = White;
            gridAppeals.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            gridAppeals.ColumnHeadersHeight = 42;
            gridAppeals.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            gridAppeals.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            gridAppeals.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            gridAppeals.CellClick += GridAppeals_CellClick;

            content.Controls.Add(gridAppeals);

            Panel footer = new Panel();
            footer.Dock = DockStyle.Fill;
            footer.Padding = new Padding(40, 10, 40, 25);
            footer.BackColor = PageBg;
            root.Controls.Add(footer, 0, 2);

            TableLayoutPanel footerLayout = new TableLayoutPanel();
            footerLayout.Dock = DockStyle.Fill;
            footerLayout.RowCount = 2;
            footerLayout.ColumnCount = 5;

            footerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            footerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));

            footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
            footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
            footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
            footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));

            footer.Controls.Add(footerLayout);

            txtReviewerNote = new TextBox();
            txtReviewerNote.Font = new Font("Segoe UI", 10);
            txtReviewerNote.Multiline = true;
            txtReviewerNote.Dock = DockStyle.Fill;
            txtReviewerNote.BorderStyle = BorderStyle.FixedSingle;
            txtReviewerNote.PlaceholderText = "Reviewer note / reason";

            Button btnApprove = CreateButton("Approve", Green, White);
            btnApprove.Click += BtnApprove_Click;

            Button btnReject = CreateButton("Reject", Red, White);
            btnReject.Click += BtnReject_Click;

            Button btnRefresh = CreateButton("Refresh", Orange, White);
            btnRefresh.Click += BtnRefresh_Click;

            Button btnBack = CreateButton("Back", Color.FromArgb(90, 105, 130), White);
            btnBack.Click += BtnBack_Click;

            lblStatus = new Label();
            lblStatus.Text = "Select a pending appeal.";
            lblStatus.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblStatus.ForeColor = MainBlue;
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;

            footerLayout.Controls.Add(txtReviewerNote, 0, 0);
            footerLayout.SetColumnSpan(txtReviewerNote, 5);

            footerLayout.Controls.Add(lblStatus, 0, 1);
            footerLayout.Controls.Add(btnApprove, 1, 1);
            footerLayout.Controls.Add(btnReject, 2, 1);
            footerLayout.Controls.Add(btnRefresh, 3, 1);
            footerLayout.Controls.Add(btnBack, 4, 1);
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

        private void LoadAppeals()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT
                            appeal_id AS 'Appeal ID',
                            user_id AS 'User ID',
                            username AS 'Username',
                            full_name AS 'Full Name',
                            role AS 'Role',
                            appeal_reason AS 'Appeal Reason',
                            status AS 'Status',
                            submitted_at AS 'Submitted At',
                            reviewed_at AS 'Reviewed At',
                            reviewed_by AS 'Reviewed By',
                            reviewer_note AS 'Reviewer Note'
                        FROM admin_account_appeals
                        ORDER BY
                            CASE WHEN status = 'Pending' THEN 0 ELSE 1 END,
                            submitted_at DESC";

                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        gridAppeals.DataSource = table;
                    }

                    if (gridAppeals.Columns.Contains("Appeal ID"))
                    {
                        gridAppeals.Columns["Appeal ID"].Visible = false;
                    }

                    if (gridAppeals.Columns.Contains("User ID"))
                    {
                        gridAppeals.Columns["User ID"].Visible = false;
                    }

                    lblStatus.Text = "Appeals loaded.";
                    lblStatus.ForeColor = MainBlue;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to load appeals:\n\n" + ex.Message,
                    "Appeal Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void GridAppeals_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = gridAppeals.Rows[e.RowIndex];

            selectedAppealId = Convert.ToInt32(row.Cells["Appeal ID"].Value);
            selectedUserId = Convert.ToInt32(row.Cells["User ID"].Value);
            selectedUsername = row.Cells["Username"].Value?.ToString() ?? "";

            lblStatus.Text = "Selected appeal from " + selectedUsername + ".";
            lblStatus.ForeColor = MainBlue;
        }

        private void BtnApprove_Click(object sender, EventArgs e)
        {
            if (selectedAppealId == 0 || selectedUserId == 0)
            {
                MessageBox.Show("Please select an appeal first.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Approve this appeal and reactivate the account?",
                "Confirm Approval",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes) return;

            ReviewAppeal("Approved");
        }

        private void BtnReject_Click(object sender, EventArgs e)
        {
            if (selectedAppealId == 0 || selectedUserId == 0)
            {
                MessageBox.Show("Please select an appeal first.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Reject this appeal?",
                "Confirm Rejection",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes) return;

            ReviewAppeal("Rejected");
        }

        private void ReviewAppeal(string status)
        {
            string note = txtReviewerNote.Text.Trim();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    using (MySqlTransaction tx = conn.BeginTransaction())
                    {
                        string updateAppealQuery = @"
                            UPDATE admin_account_appeals
                            SET status = @status,
                                reviewed_at = NOW(),
                                reviewed_by = 'SuperAdmin',
                                reviewer_note = @note
                            WHERE appeal_id = @appealId
                            AND status = 'Pending'";

                        using (MySqlCommand cmd = new MySqlCommand(updateAppealQuery, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@status", status);
                            cmd.Parameters.AddWithValue("@note", note);
                            cmd.Parameters.AddWithValue("@appealId", selectedAppealId);
                            cmd.ExecuteNonQuery();
                        }

                        if (status == "Approved")
                        {
                            string activateQuery = @"
                                UPDATE users
                                SET is_active = 1,
                                    failed_login_attempts = 0,
                                    lockout_until = NULL
                                WHERE user_id = @userId
                                AND role IN ('Admin', 'SuperAdmin')";

                            using (MySqlCommand activateCmd = new MySqlCommand(activateQuery, conn, tx))
                            {
                                activateCmd.Parameters.AddWithValue("@userId", selectedUserId);
                                activateCmd.ExecuteNonQuery();
                            }
                        }

                        string auditQuery = "INSERT INTO audit_logs (action) VALUES (@action)";

                        using (MySqlCommand auditCmd = new MySqlCommand(auditQuery, conn, tx))
                        {
                            auditCmd.Parameters.AddWithValue(
                                "@action",
                                "ADMIN_APPEAL_" + status.ToUpper() + ": " + selectedUsername
                            );
                            auditCmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }

                    MessageBox.Show(
                        status == "Approved"
                            ? "Appeal approved. The admin account has been automatically reactivated."
                            : "Appeal rejected. The admin account remains disabled.",
                        "Appeal Reviewed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    selectedAppealId = 0;
                    selectedUserId = 0;
                    selectedUsername = "";
                    txtReviewerNote.Clear();

                    LoadAppeals();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to review appeal:\n\n" + ex.Message,
                    "Review Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadAppeals();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}