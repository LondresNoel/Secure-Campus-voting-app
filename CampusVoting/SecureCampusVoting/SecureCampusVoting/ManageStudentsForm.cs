using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using SecureCampusVoting.Database;

namespace SecureCampusVoting
{
    public partial class ManageStudentsForm : Form
    {
        private TextBox txtStudentId;
        private TextBox txtFullName;
        private TextBox txtLastName;

        private ComboBox cmbCourse;
        private ComboBox cmbYearLevel;
        private ComboBox cmbSection;

        private DataGridView gridStudents;

        private ComboBox cmbManageType;
        private TextBox txtManageValue;
        private ListBox listManageItems;

        private string selectedOriginalStudentId = "";

        public ManageStudentsForm()
        {
            InitializeComponent();

            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Manage Student Voters";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1250, 780);
            BackColor = Color.FromArgb(245, 247, 251);

            EnsureLookupTables();
            BuildDesign();

            LoadDropdowns();
            LoadManageItems();
            LoadStudents();
        }

        private void EnsureLookupTables()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string query = @"
                        CREATE TABLE IF NOT EXISTS courses (
                            course_id INT AUTO_INCREMENT PRIMARY KEY,
                            course_name VARCHAR(100) NOT NULL UNIQUE
                        );

                        CREATE TABLE IF NOT EXISTS year_levels (
                            year_level_id INT AUTO_INCREMENT PRIMARY KEY,
                            year_level_name VARCHAR(50) NOT NULL UNIQUE
                        );

                        CREATE TABLE IF NOT EXISTS sections (
                            section_id INT AUTO_INCREMENT PRIMARY KEY,
                            section_name VARCHAR(100) NOT NULL UNIQUE
                        );";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to prepare dropdown tables:\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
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
            header.BackColor = Color.FromArgb(15, 38, 71);
            header.Padding = new Padding(40, 25, 40, 20);

            Label title = new Label();
            title.Text = "Manage Student Voters";
            title.Font = new Font("Segoe UI", 26, FontStyle.Bold);
            title.ForeColor = Color.White;
            title.Dock = DockStyle.Top;
            title.Height = 70;
            title.TextAlign = ContentAlignment.MiddleLeft;
            title.AutoSize = false;

            Label subtitle = new Label();
            subtitle.Text = "Add, edit, delete official student voters and manage course, year level, and section choices.";
            subtitle.Font = new Font("Segoe UI", 12);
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
            content.ColumnCount = 2;
            content.RowCount = 1;
            content.Padding = new Padding(35);
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 520));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            mainLayout.Controls.Add(content, 0, 1);

            Panel leftCard = new Panel();
            leftCard.Dock = DockStyle.Fill;
            leftCard.BackColor = Color.White;
            leftCard.Padding = new Padding(25);
            leftCard.AutoScroll = true;
            content.Controls.Add(leftCard, 0, 0);

            TableLayoutPanel leftLayout = new TableLayoutPanel();
            leftLayout.AutoSize = true;
            leftLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            leftLayout.Dock = DockStyle.Top;
            leftLayout.ColumnCount = 1;
            leftLayout.RowCount = 2;
            leftLayout.Width = 440;
            leftLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 705));
            leftLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 455));
            leftCard.Controls.Add(leftLayout);

            BuildStudentForm(leftLayout);
            BuildDropdownManager(leftLayout);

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
            listTitle.Text = "Official Student Voter List";
            listTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            listTitle.ForeColor = Color.FromArgb(15, 38, 71);
            listTitle.Dock = DockStyle.Fill;
            listTitle.TextAlign = ContentAlignment.MiddleLeft;
            listTitle.AutoSize = false;

            gridStudents = new DataGridView();
            gridStudents.Dock = DockStyle.Fill;
            gridStudents.ReadOnly = true;
            gridStudents.AllowUserToAddRows = false;
            gridStudents.AllowUserToDeleteRows = false;
            gridStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridStudents.MultiSelect = false;
            gridStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridStudents.BackgroundColor = Color.White;
            gridStudents.BorderStyle = BorderStyle.None;
            gridStudents.RowHeadersVisible = false;
            gridStudents.Font = new Font("Segoe UI", 10);
            gridStudents.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            gridStudents.RowTemplate.Height = 35;
            gridStudents.CellClick += GridStudents_CellClick;

            FlowLayoutPanel bottomButtons = new FlowLayoutPanel();
            bottomButtons.Dock = DockStyle.Fill;
            bottomButtons.FlowDirection = FlowDirection.LeftToRight;
            bottomButtons.Padding = new Padding(0, 10, 0, 0);

            Button btnRefresh = CreateButton("Refresh", Color.FromArgb(15, 78, 140), Color.White);
            btnRefresh.Width = 140;
            btnRefresh.Height = 45;
            btnRefresh.Dock = DockStyle.None;
            btnRefresh.Click += (s, e) =>
            {
                LoadDropdowns();
                LoadManageItems();
                LoadStudents();
            };

            Button btnBack = CreateButton("Back", Color.FromArgb(180, 45, 45), Color.White);
            btnBack.Width = 140;
            btnBack.Height = 45;
            btnBack.Dock = DockStyle.None;
            btnBack.Click += (s, e) => Close();

            bottomButtons.Controls.Add(btnRefresh);
            bottomButtons.Controls.Add(btnBack);

            tableLayout.Controls.Add(listTitle, 0, 0);
            tableLayout.Controls.Add(gridStudents, 0, 1);
            tableLayout.Controls.Add(bottomButtons, 0, 2);
        }

        private void BuildStudentForm(TableLayoutPanel parent)
        {
            Panel formPanel = new Panel();
            formPanel.Dock = DockStyle.Fill;
            formPanel.Padding = new Padding(0, 0, 0, 20);
            parent.Controls.Add(formPanel, 0, 0);

            TableLayoutPanel formLayout = new TableLayoutPanel();
            formLayout.Dock = DockStyle.Fill;
            formLayout.ColumnCount = 1;
            formLayout.RowCount = 18;

            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            formPanel.Controls.Add(formLayout);

            Label formTitle = new Label();
            formTitle.Text = "Add / Edit Student";
            formTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            formTitle.ForeColor = Color.FromArgb(15, 38, 71);
            formTitle.Dock = DockStyle.Fill;
            formTitle.TextAlign = ContentAlignment.MiddleLeft;
            formTitle.AutoSize = false;

            txtStudentId = CreateTextBox();
            txtFullName = CreateTextBox();
            txtLastName = CreateTextBox();

            cmbCourse = CreateComboBox();
            cmbYearLevel = CreateComboBox();
            cmbSection = CreateComboBox();

            Button btnAdd = CreateButton("Add Student", Color.FromArgb(15, 78, 140), Color.White);
            btnAdd.Height = 45;
            btnAdd.Click += BtnAdd_Click;

            Button btnUpdate = CreateButton("Update Selected Student", Color.FromArgb(35, 125, 80), Color.White);
            btnUpdate.Height = 45;
            btnUpdate.Click += BtnUpdate_Click;

            Button btnDelete = CreateButton("Delete Selected Student", Color.FromArgb(180, 45, 45), Color.White);
            btnDelete.Height = 45;
            btnDelete.Click += BtnDelete_Click;

            Button btnClear = CreateButton("Clear Fields", Color.FromArgb(232, 238, 247), Color.FromArgb(15, 38, 71));
            btnClear.Height = 45;
            btnClear.Click += BtnClear_Click;

            formLayout.Controls.Add(formTitle, 0, 0);
            formLayout.Controls.Add(CreateLabel("Student ID"), 0, 1);
            formLayout.Controls.Add(txtStudentId, 0, 2);
            formLayout.Controls.Add(CreateLabel("First Name"), 0, 3);
            formLayout.Controls.Add(txtFullName, 0, 4);
            formLayout.Controls.Add(CreateLabel("Last Name"), 0, 5);
            formLayout.Controls.Add(txtLastName, 0, 6);
            formLayout.Controls.Add(CreateLabel("Course"), 0, 7);
            formLayout.Controls.Add(cmbCourse, 0, 8);
            formLayout.Controls.Add(CreateLabel("Year Level"), 0, 9);
            formLayout.Controls.Add(cmbYearLevel, 0, 10);
            formLayout.Controls.Add(CreateLabel("Section"), 0, 11);
            formLayout.Controls.Add(cmbSection, 0, 12);
            formLayout.Controls.Add(btnAdd, 0, 13);
            formLayout.Controls.Add(btnUpdate, 0, 14);
            formLayout.Controls.Add(btnDelete, 0, 15);
            formLayout.Controls.Add(btnClear, 0, 16);
        }

        private void BuildDropdownManager(TableLayoutPanel parent)
        {
            Panel managerPanel = new Panel();
            managerPanel.Dock = DockStyle.Fill;
            managerPanel.Padding = new Padding(0, 20, 0, 0);
            parent.Controls.Add(managerPanel, 0, 1);

            TableLayoutPanel managerLayout = new TableLayoutPanel();
            managerLayout.Dock = DockStyle.Fill;
            managerLayout.ColumnCount = 1;
            managerLayout.RowCount = 8;

            managerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
            managerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43));
            managerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            managerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43));
            managerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            managerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            managerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            managerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));

            managerPanel.Controls.Add(managerLayout);

            Label manageTitle = new Label();
            manageTitle.Text = "Manage Dropdown Choices";
            manageTitle.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            manageTitle.ForeColor = Color.FromArgb(15, 38, 71);
            manageTitle.Dock = DockStyle.Fill;
            manageTitle.TextAlign = ContentAlignment.MiddleLeft;
            manageTitle.AutoSize = false;

            cmbManageType = CreateComboBox();
            cmbManageType.Items.Add("Course");
            cmbManageType.Items.Add("Year Level");
            cmbManageType.Items.Add("Section");
            cmbManageType.SelectedIndex = 0;
            cmbManageType.SelectedIndexChanged += (s, e) => LoadManageItems();

            txtManageValue = CreateTextBox();

            listManageItems = new ListBox();
            listManageItems.Dock = DockStyle.Fill;
            listManageItems.Font = new Font("Segoe UI", 10);
            listManageItems.SelectedIndexChanged += ListManageItems_SelectedIndexChanged;

            Button btnAddChoice = CreateButton("Add Choice", Color.FromArgb(35, 125, 80), Color.White);
            btnAddChoice.Click += BtnAddChoice_Click;

            Button btnEditChoice = CreateButton("Edit Selected Choice", Color.FromArgb(15, 78, 140), Color.White);
            btnEditChoice.Click += BtnEditChoice_Click;

            Button btnDeleteChoice = CreateButton("Delete Selected Choice", Color.FromArgb(180, 45, 45), Color.White);
            btnDeleteChoice.Click += BtnDeleteChoice_Click;

            managerLayout.Controls.Add(manageTitle, 0, 0);
            managerLayout.Controls.Add(cmbManageType, 0, 1);
            managerLayout.Controls.Add(CreateLabel("Choice Name"), 0, 2);
            managerLayout.Controls.Add(txtManageValue, 0, 3);
            managerLayout.Controls.Add(listManageItems, 0, 4);
            managerLayout.Controls.Add(btnAddChoice, 0, 5);
            managerLayout.Controls.Add(btnEditChoice, 0, 6);
            managerLayout.Controls.Add(btnDeleteChoice, 0, 7);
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
            label.Padding = new Padding(0, 0, 0, 3);
            return label;
        }

        private TextBox CreateTextBox()
        {
            TextBox textBox = new TextBox();
            textBox.Font = new Font("Segoe UI", 11);
            textBox.Dock = DockStyle.Fill;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.Margin = new Padding(0, 0, 0, 4);
            return textBox;
        }

        private ComboBox CreateComboBox()
        {
            ComboBox comboBox = new ComboBox();
            comboBox.Font = new Font("Segoe UI", 11);
            comboBox.Dock = DockStyle.Fill;
            comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox.Margin = new Padding(0, 0, 0, 4);
            return comboBox;
        }

        private Button CreateButton(string text, Color backColor, Color foreColor)
        {
            Button button = new Button();
            button.Text = text;
            button.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            button.Height = 42;
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(0, 5, 0, 5);
            button.BackColor = backColor;
            button.ForeColor = foreColor;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
            return button;
        }

        private void LoadDropdowns()
        {
            LoadLookupCombo(cmbCourse, "courses", "course_id", "course_name");
            LoadLookupCombo(cmbYearLevel, "year_levels", "year_level_id", "year_level_name");
            LoadLookupCombo(cmbSection, "sections", "section_id", "section_name");
        }

        private void LoadLookupCombo(ComboBox comboBox, string tableName, string idColumn, string nameColumn)
        {
            try
            {
                comboBox.Items.Clear();

                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string query =
                        "SELECT " + idColumn + ", " + nameColumn +
                        " FROM " + tableName +
                        " ORDER BY " + nameColumn + " ASC";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            comboBox.Items.Add(new LookupItem
                            {
                                Id = Convert.ToInt32(reader[idColumn]),
                                Name = reader[nameColumn].ToString()
                            });
                        }
                    }
                }

                if (comboBox.Items.Count > 0)
                {
                    comboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load dropdown choices:\n\n" + ex.Message);
            }
        }

        private void LoadManageItems()
        {
            if (cmbManageType == null || listManageItems == null)
            {
                return;
            }

            listManageItems.Items.Clear();
            txtManageValue.Clear();

            string tableName;
            string idColumn;
            string nameColumn;

            GetSelectedLookupTable(out tableName, out idColumn, out nameColumn);

            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string query =
                        "SELECT " + idColumn + ", " + nameColumn +
                        " FROM " + tableName +
                        " ORDER BY " + nameColumn + " ASC";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            listManageItems.Items.Add(new LookupItem
                            {
                                Id = Convert.ToInt32(reader[idColumn]),
                                Name = reader[nameColumn].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load choices:\n\n" + ex.Message);
            }
        }

        private void GetSelectedLookupTable(out string tableName, out string idColumn, out string nameColumn)
        {
            string selectedType = cmbManageType != null && cmbManageType.SelectedItem != null
                ? cmbManageType.SelectedItem.ToString()
                : "Course";

            if (selectedType == "Course")
            {
                tableName = "courses";
                idColumn = "course_id";
                nameColumn = "course_name";
            }
            else if (selectedType == "Year Level")
            {
                tableName = "year_levels";
                idColumn = "year_level_id";
                nameColumn = "year_level_name";
            }
            else
            {
                tableName = "sections";
                idColumn = "section_id";
                nameColumn = "section_name";
            }
        }

        private void ListManageItems_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listManageItems.SelectedItem is LookupItem selected)
            {
                txtManageValue.Text = selected.Name;
            }
        }

        private void BtnAddChoice_Click(object sender, EventArgs e)
        {
            string value = txtManageValue.Text.Trim();

            if (string.IsNullOrWhiteSpace(value))
            {
                MessageBox.Show("Enter a choice name first.");
                return;
            }

            string tableName;
            string idColumn;
            string nameColumn;

            GetSelectedLookupTable(out tableName, out idColumn, out nameColumn);

            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string query = "INSERT INTO " + tableName + " (" + nameColumn + ") VALUES (@value)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@value", value);
                        cmd.ExecuteNonQuery();
                    }
                }

                InsertAuditLog("Added dropdown choice: " + cmbManageType.SelectedItem + " - " + value);

                txtManageValue.Clear();
                LoadDropdowns();
                LoadManageItems();

                MessageBox.Show("Choice added successfully.");
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    MessageBox.Show("This choice already exists.");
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

        private void BtnEditChoice_Click(object sender, EventArgs e)
        {
            if (!(listManageItems.SelectedItem is LookupItem selected))
            {
                MessageBox.Show("Select a choice to edit.");
                return;
            }

            string newValue = txtManageValue.Text.Trim();

            if (string.IsNullOrWhiteSpace(newValue))
            {
                MessageBox.Show("Enter the new choice name.");
                return;
            }

            string oldValue = selected.Name;

            string tableName;
            string idColumn;
            string nameColumn;

            GetSelectedLookupTable(out tableName, out idColumn, out nameColumn);

            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    using (MySqlTransaction transaction = conn.BeginTransaction())
                    {
                        string updateLookupQuery =
                            "UPDATE " + tableName +
                            " SET " + nameColumn + " = @newValue WHERE " + idColumn + " = @id";

                        using (MySqlCommand cmd = new MySqlCommand(updateLookupQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@newValue", newValue);
                            cmd.Parameters.AddWithValue("@id", selected.Id);
                            cmd.ExecuteNonQuery();
                        }

                        string updateStudentsQuery = "";

                        if (tableName == "courses")
                        {
                            updateStudentsQuery = "UPDATE students SET course = @newValue WHERE course = @oldValue";
                        }
                        else if (tableName == "year_levels")
                        {
                            updateStudentsQuery = "UPDATE students SET year_level = @newValue WHERE year_level = @oldValue";
                        }
                        else
                        {
                            updateStudentsQuery = "UPDATE students SET section = @newValue WHERE section = @oldValue";
                        }

                        using (MySqlCommand cmd = new MySqlCommand(updateStudentsQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@newValue", newValue);
                            cmd.Parameters.AddWithValue("@oldValue", oldValue);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                }

                InsertAuditLog("Edited dropdown choice: " + cmbManageType.SelectedItem + " - " + oldValue + " to " + newValue);

                txtManageValue.Clear();
                LoadDropdowns();
                LoadManageItems();
                LoadStudents();

                MessageBox.Show("Choice updated successfully.");
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    MessageBox.Show("This choice already exists.");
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

        private void BtnDeleteChoice_Click(object sender, EventArgs e)
        {
            if (!(listManageItems.SelectedItem is LookupItem selected))
            {
                MessageBox.Show("Select a choice to delete.");
                return;
            }

            string tableName;
            string idColumn;
            string nameColumn;

            GetSelectedLookupTable(out tableName, out idColumn, out nameColumn);

            string studentColumn;

            if (tableName == "courses")
            {
                studentColumn = "course";
            }
            else if (tableName == "year_levels")
            {
                studentColumn = "year_level";
            }
            else
            {
                studentColumn = "section";
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string checkQuery = "SELECT COUNT(*) FROM students WHERE " + studentColumn + " = @value";

                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@value", selected.Name);

                        int usedCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (usedCount > 0)
                        {
                            MessageBox.Show(
                                "You cannot delete this choice because it is already used by " + usedCount + " student record(s).\n\n" +
                                "Edit the student records first, or edit the choice name instead.",
                                "Cannot Delete",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );

                            return;
                        }
                    }

                    DialogResult confirm = MessageBox.Show(
                        "Delete this " + cmbManageType.SelectedItem + "?\n\n" + selected.Name,
                        "Confirm Delete",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (confirm != DialogResult.Yes)
                    {
                        return;
                    }

                    string deleteQuery =
                        "DELETE FROM " + tableName +
                        " WHERE " + idColumn + " = @id";

                    using (MySqlCommand cmd = new MySqlCommand(deleteQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", selected.Id);
                        cmd.ExecuteNonQuery();
                    }
                }

                InsertAuditLog("Deleted dropdown choice: " + cmbManageType.SelectedItem + " - " + selected.Name);

                txtManageValue.Clear();
                LoadDropdowns();
                LoadManageItems();

                MessageBox.Show("Choice deleted successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:\n\n" + ex.Message);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            string studentId = txtStudentId.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string lastName = txtLastName.Text.Trim();

            string course = cmbCourse.SelectedItem != null ? cmbCourse.SelectedItem.ToString() : "";
            string yearLevel = cmbYearLevel.SelectedItem != null ? cmbYearLevel.SelectedItem.ToString() : "";
            string section = cmbSection.SelectedItem != null ? cmbSection.SelectedItem.ToString() : "";

            if (string.IsNullOrWhiteSpace(studentId) ||
                string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(course))
            {
                MessageBox.Show("Student ID, First Name, Last Name, and Course are required.");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string query = @"
                        INSERT INTO students
                        (student_id, full_name, last_name, course, year_level, section, password_hash, is_registered, is_active)
                        VALUES
                        (@studentId, @fullName, @lastName, @course, @yearLevel, @section, NULL, 0, 1)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@studentId", studentId);
                        cmd.Parameters.AddWithValue("@fullName", fullName);
                        cmd.Parameters.AddWithValue("@lastName", lastName);
                        cmd.Parameters.AddWithValue("@course", course);
                        cmd.Parameters.AddWithValue("@yearLevel", yearLevel);
                        cmd.Parameters.AddWithValue("@section", section);

                        cmd.ExecuteNonQuery();
                    }

                    InsertAuditLog("Added student voter: " + studentId);

                    MessageBox.Show("Student voter added successfully.");
                    ClearFields();
                    LoadStudents();
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    MessageBox.Show("Student ID already exists.");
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

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(selectedOriginalStudentId))
            {
                MessageBox.Show("Select a student from the table first.");
                return;
            }

            string newStudentId = txtStudentId.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string lastName = txtLastName.Text.Trim();

            string course = cmbCourse.SelectedItem != null ? cmbCourse.SelectedItem.ToString() : "";
            string yearLevel = cmbYearLevel.SelectedItem != null ? cmbYearLevel.SelectedItem.ToString() : "";
            string section = cmbSection.SelectedItem != null ? cmbSection.SelectedItem.ToString() : "";

            if (string.IsNullOrWhiteSpace(newStudentId) ||
                string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(course))
            {
                MessageBox.Show("Student ID, First Name, Last Name, and Course are required.");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    using (MySqlTransaction transaction = conn.BeginTransaction())
                    {
                        string updateStudentQuery = @"
                            UPDATE students
                            SET student_id = @newStudentId,
                                full_name = @fullName,
                                last_name = @lastName,
                                course = @course,
                                year_level = @yearLevel,
                                section = @section
                            WHERE student_id = @originalStudentId";

                        using (MySqlCommand cmd = new MySqlCommand(updateStudentQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@newStudentId", newStudentId);
                            cmd.Parameters.AddWithValue("@fullName", fullName);
                            cmd.Parameters.AddWithValue("@lastName", lastName);
                            cmd.Parameters.AddWithValue("@course", course);
                            cmd.Parameters.AddWithValue("@yearLevel", yearLevel);
                            cmd.Parameters.AddWithValue("@section", section);
                            cmd.Parameters.AddWithValue("@originalStudentId", selectedOriginalStudentId);
                            cmd.ExecuteNonQuery();
                        }

                        UpdateStudentReferenceIfTableExists(conn, transaction, "votes", selectedOriginalStudentId, newStudentId);
                        UpdateStudentReferenceIfTableExists(conn, transaction, "voter_ledger", selectedOriginalStudentId, newStudentId);

                        transaction.Commit();
                    }
                }

                InsertAuditLog("Updated student voter: " + selectedOriginalStudentId + " to " + newStudentId);

                MessageBox.Show("Student information updated successfully.");
                ClearFields();
                LoadStudents();
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    MessageBox.Show("Student ID already exists.");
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

        private void UpdateStudentReferenceIfTableExists(MySqlConnection conn, MySqlTransaction transaction, string tableName, string oldStudentId, string newStudentId)
        {
            if (!TableExists(conn, transaction, tableName))
            {
                return;
            }

            if (!ColumnExists(conn, transaction, tableName, "student_id"))
            {
                return;
            }

            string query = "UPDATE " + tableName + " SET student_id = @newStudentId WHERE student_id = @oldStudentId";

            using (MySqlCommand cmd = new MySqlCommand(query, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@newStudentId", newStudentId);
                cmd.Parameters.AddWithValue("@oldStudentId", oldStudentId);
                cmd.ExecuteNonQuery();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(selectedOriginalStudentId))
            {
                MessageBox.Show("Select a student from the table first.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this student?\n\nStudent ID: " + selectedOriginalStudentId,
                "Confirm Delete",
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

                    int voteRecords = CountStudentReferences(conn, "votes", selectedOriginalStudentId);
                    int ledgerRecords = CountStudentReferences(conn, "voter_ledger", selectedOriginalStudentId);

                    if (voteRecords > 0 || ledgerRecords > 0)
                    {
                        DialogResult deactivateConfirm = MessageBox.Show(
                            "This student already has voting records, so deleting may damage election history.\n\n" +
                            "Do you want to deactivate this student instead?",
                            "Student Has Voting Records",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning
                        );

                        if (deactivateConfirm != DialogResult.Yes)
                        {
                            return;
                        }

                        string deactivateQuery = "UPDATE students SET is_active = 0 WHERE student_id = @studentId";

                        using (MySqlCommand cmd = new MySqlCommand(deactivateQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@studentId", selectedOriginalStudentId);
                            cmd.ExecuteNonQuery();
                        }

                        InsertAuditLog("Deactivated student voter: " + selectedOriginalStudentId);

                        MessageBox.Show("Student deactivated successfully.");
                        ClearFields();
                        LoadStudents();
                        return;
                    }

                    string deleteQuery = "DELETE FROM students WHERE student_id = @studentId";

                    using (MySqlCommand cmd = new MySqlCommand(deleteQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@studentId", selectedOriginalStudentId);
                        cmd.ExecuteNonQuery();
                    }
                }

                InsertAuditLog("Deleted student voter: " + selectedOriginalStudentId);

                MessageBox.Show("Student deleted successfully.");
                ClearFields();
                LoadStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:\n\n" + ex.Message);
            }
        }

        private int CountStudentReferences(MySqlConnection conn, string tableName, string studentId)
        {
            if (!TableExists(conn, null, tableName))
            {
                return 0;
            }

            if (!ColumnExists(conn, null, tableName, "student_id"))
            {
                return 0;
            }

            string query = "SELECT COUNT(*) FROM " + tableName + " WHERE student_id = @studentId";

            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@studentId", studentId);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private bool TableExists(MySqlConnection conn, MySqlTransaction transaction, string tableName)
        {
            string query = @"
                SELECT COUNT(*)
                FROM information_schema.tables
                WHERE table_schema = DATABASE()
                AND table_name = @tableName";

            using (MySqlCommand cmd = new MySqlCommand(query, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@tableName", tableName);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private bool ColumnExists(MySqlConnection conn, MySqlTransaction transaction, string tableName, string columnName)
        {
            string query = @"
                SELECT COUNT(*)
                FROM information_schema.columns
                WHERE table_schema = DATABASE()
                AND table_name = @tableName
                AND column_name = @columnName";

            using (MySqlCommand cmd = new MySqlCommand(query, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@tableName", tableName);
                cmd.Parameters.AddWithValue("@columnName", columnName);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private void GridStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = gridStudents.Rows[e.RowIndex];

            selectedOriginalStudentId = row.Cells["Student ID"].Value != null
                ? row.Cells["Student ID"].Value.ToString()
                : "";

            txtStudentId.Text = selectedOriginalStudentId;
            txtFullName.Text = row.Cells["First Name"].Value != null ? row.Cells["First Name"].Value.ToString() : "";
            txtLastName.Text = row.Cells["Last Name"].Value != null ? row.Cells["Last Name"].Value.ToString() : "";

            SelectComboBoxValue(cmbCourse, row.Cells["Course"].Value != null ? row.Cells["Course"].Value.ToString() : "");
            SelectComboBoxValue(cmbYearLevel, row.Cells["Year Level"].Value != null ? row.Cells["Year Level"].Value.ToString() : "");
            SelectComboBoxValue(cmbSection, row.Cells["Section"].Value != null ? row.Cells["Section"].Value.ToString() : "");
        }

        private void SelectComboBoxValue(ComboBox comboBox, string value)
        {
            for (int i = 0; i < comboBox.Items.Count; i++)
            {
                if (comboBox.Items[i].ToString() == value)
                {
                    comboBox.SelectedIndex = i;
                    return;
                }
            }

            if (comboBox.Items.Count > 0)
            {
                comboBox.SelectedIndex = 0;
            }
        }

        private void LoadStudents()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConnection.ConnectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            student_id AS 'Student ID',
                            full_name AS 'First Name',
                            last_name AS 'Last Name',
                            course AS 'Course',
                            year_level AS 'Year Level',
                            section AS 'Section',
                            CASE WHEN is_registered = 1 THEN 'Registered' ELSE 'Not Registered' END AS 'Registration Status',
                            CASE WHEN is_active = 1 THEN 'Active' ELSE 'Inactive' END AS 'Account Status'
                        FROM students
                        ORDER BY student_id DESC";

                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        gridStudents.DataSource = table;
                    }

                    gridStudents.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load students:\n\n" + ex.Message);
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

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            selectedOriginalStudentId = "";

            txtStudentId.Clear();
            txtFullName.Clear();
            txtLastName.Clear();

            if (cmbCourse.Items.Count > 0) cmbCourse.SelectedIndex = 0;
            if (cmbYearLevel.Items.Count > 0) cmbYearLevel.SelectedIndex = 0;
            if (cmbSection.Items.Count > 0) cmbSection.SelectedIndex = 0;

            if (gridStudents != null)
            {
                gridStudents.ClearSelection();
            }

            txtStudentId.Focus();
        }

        private class LookupItem
        {
            public int Id { get; set; }
            public string Name { get; set; }

            public override string ToString()
            {
                return Name;
            }
        }
    }
}