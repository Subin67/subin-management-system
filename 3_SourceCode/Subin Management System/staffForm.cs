// StaffForm.cs
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace OOAD
{
    public partial class StaffForm : Form, IEmbeddableView
    {
        // ── Palette ──────
        private static readonly Color ColorBg = Color.FromArgb(248, 250, 252);
        private static readonly Color ColorNavy = Color.FromArgb(15, 23, 42);
        private static readonly Color ColorNavyHover = Color.FromArgb(30, 41, 59);
        private static readonly Color ColorGold = Color.FromArgb(234, 179, 8);
        private static readonly Color ColorMuted = Color.FromArgb(100, 116, 139);
        private static readonly Color ColorLine = Color.FromArgb(226, 232, 240);
        private static readonly Color ColorDanger = Color.FromArgb(220, 38, 38);
        private static readonly Color ColorGreen = Color.FromArgb(22, 163, 74);
        private static readonly Color ColorHoverFill = Color.FromArgb(255, 251, 235);

        private readonly string connStr;
        private bool isLoadingData;

        // Statistics

        public event Action RequestClose;

        public StaffForm()
        {
            InitializeComponent();
            dtpDob.Value = DateTime.Now.AddYears(-25);
            LayoutHeaderRow();

            connStr =
     ConfigurationManager.ConnectionStrings["OOADConnection"]?.ConnectionString
     ?? @"Server=localhost\SQLEXPRESS;Database=M1DB2026;Integrated Security=True;";

            SetupEvents();
            LoadStaffList();
            UpdateStatistics();
        }

        public void RefreshView()
        {
            LoadStaffList();
            UpdateStatistics();
        }

        // ─────────────────────────────────────────────
        //  Layout handlers (hooked up in staffForm.Designer.cs)
        // ─────────────────────────────────────────────
        private void headerRow_Resize(object sender, EventArgs e)
        {
            LayoutHeaderRow();
        }

        private void listHeader_Resize(object sender, EventArgs e)
        {
            lblStaffList.Location = new Point(0, 12);
            btnSearch.Location = new Point(Math.Max(0, listHeader.Width - btnSearch.Width), 4);
            int sw = Math.Max(140, Math.Min(240, listHeader.Width - lblStaffList.Width - btnSearch.Width - 40));
            searchHost.SetBounds(btnSearch.Left - sw - 10, 4, sw, 38);
            searchHost.Visible = listHeader.Width >= 420;
        }

        private void flow_SizeChanged(object sender, EventArgs e)
        {
            // Grow the card when the buttons wrap onto more rows than expected.
            int needed = flow.PreferredSize.Height + 18 + 18 + 30;
            if (actionsCard.Height < needed) actionsCard.Height = needed;
        }

        private void statusPanel_Resize(object sender, EventArgs e)
        {
            int gap = 8;
            int w = Math.Max(70, (statusPanel.ClientSize.Width - gap) / 2);
            rbActive.SetBounds(0, 0, w, 40);
            rbStopped.SetBounds(w + gap, 0, w, 40);
        }

        private void rbToggle_CheckedChanged(object sender, EventArgs e)
        {
            var b = (RadioButton)sender;
            b.ForeColor = b.Checked ? Color.White : ColorMuted;
        }

        private void LayoutHeaderRow()
        {
            if (headerRow == null || lblUpdated == null) return;
            lblUpdated.Location = new Point(Math.Max(0, headerRow.Width - lblUpdated.Width), 14);
            lblUpdated.Visible = headerRow.Width >= 520;
        }

        private static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // ─────────────────────────────────────────────
        //  Events
        // ─────────────────────────────────────────────
        private void SetupEvents()
        {
            btnAdd.Click += BtnAdd_Click;
            btnSave.Click += BtnSave_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += BtnClear_Click;
            btnImport.Click += BtnImport_Click;
            btnExport.Click += BtnExport_Click;
            btnSearch.Click += BtnSearch_Click;
            txtSearch.KeyPress += (s, e) =>
            {
                if (e.KeyChar == (char)Keys.Enter) { e.Handled = true; BtnSearch_Click(s, e); }
            };
            dgvStaff.SelectionChanged += DgvStaff_SelectionChanged;
            dtpDob.ValueChanged += (s, e) => CalculateAge();
            dgvStaff.DataError += (s, e) => e.ThrowException = false;
        }

        // ─────────────────────────────────────────────
        //  Add-new dialog
        // ─────────────────────────────────────────────
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (var dialog = new AddStaffForm())
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    LoadStaffList();
                    UpdateStatistics();
                }
            }
        }

        // ─────────────────────────────────────────────
        //  Data access
        // ─────────────────────────────────────────────
        private SqlConnection GetConn() => new SqlConnection(connStr);

        private DataTable GetTable(string sql, Action<SqlCommand> p = null)
        {
            var dt = new DataTable();
            using (var con = GetConn())
            using (var cmd = new SqlCommand(sql, con))
            {
                p?.Invoke(cmd);
                con.Open();
                dt.Load(cmd.ExecuteReader());
            }
            return dt;
        }

        private void RunNonQuery(string sql, Action<SqlCommand> p = null)
        {
            using (var con = GetConn())
            using (var cmd = new SqlCommand(sql, con))
            {
                p?.Invoke(cmd);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void LoadStaffList(string search = "")
        {
            try
            {
                isLoadingData = true;
                string sql = @"
                    SELECT stID AS ID, FullName AS Name, Gen AS Gender, 
                           Position, Salary
                    FROM tbStaffs
                    WHERE (@search = '' OR CAST(stID AS VARCHAR) LIKE '%' + @search + '%'
                        OR FullName LIKE '%' + @search + '%' OR Position LIKE '%' + @search + '%')
                    ORDER BY stID";

                var dt = GetTable(sql, cmd => cmd.Parameters.AddWithValue("@search", search));
                dgvStaff.DataSource = dt;

                if (dgvStaff.Columns["Salary"] != null)
                {
                    dgvStaff.Columns["Salary"].DefaultCellStyle.Format = "N2";
                    dgvStaff.Columns["Salary"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvStaff.Columns["Salary"].DefaultCellStyle.Padding = new Padding(0, 0, 14, 0);
                }
                if (dgvStaff.Columns["ID"] != null) dgvStaff.Columns["ID"].FillWeight = 50;

                lblStaffList.Text = "Staff list  (" + dt.Rows.Count + ")";
                lblUpdated.Text = "Updated " + DateTime.Now.ToString("hh:mm tt");
                LayoutHeaderRow();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isLoadingData = false;
            }
        }

        private void LoadStaffDetails(string staffID)
        {
            try
            {
                var dt = GetTable("SELECT * FROM tbStaffs WHERE stID = @id",
                    cmd => cmd.Parameters.AddWithValue("@id", Convert.ToInt32(staffID)));

                if (dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];
                    txtStaffID.Text = row["stID"].ToString();
                    txtFullName.Text = row["FullName"].ToString();
                    dtpDob.Value = Convert.ToDateTime(row["Dob"]);
                    cmbPosition.Text = row["Position"].ToString();
                    txtSalary.Text = Convert.ToDecimal(row["Salary"]).ToString("N2");

                    string gender = row["Gen"].ToString();
                    cmbGender.SelectedIndex = gender == "M" ? 0 : gender == "F" ? 1 : 2;

                    bool stopped = row["Stopwork"] != DBNull.Value && Convert.ToBoolean(row["Stopwork"]);
                    rbActive.Checked = !stopped;
                    rbStopped.Checked = stopped;

                    CalculateAge();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateStatistics()
        {
            try
            {
                var dt = GetTable(@"
                    SELECT 
                        COUNT(*) AS Total,
                        SUM(CASE WHEN ISNULL(Stopwork, 0) = 0 THEN 1 ELSE 0 END) AS Active,
                        SUM(CASE WHEN ISNULL(Stopwork, 0) = 1 THEN 1 ELSE 0 END) AS Stopped,
                        ISNULL(AVG(Salary), 0) AS AvgSalary
                    FROM tbStaffs");

                if (dt.Rows.Count > 0)
                {
                    cardTotal.Value = Convert.ToInt32(dt.Rows[0]["Total"]).ToString("N0");
                    cardActive.Value = Convert.ToInt32(dt.Rows[0]["Active"]).ToString("N0");
                    cardStopped.Value = Convert.ToInt32(dt.Rows[0]["Stopped"]).ToString("N0");
                    cardAvgSalary.Value = "$" + Convert.ToDecimal(dt.Rows[0]["AvgSalary"]).ToString("N0");
                }
            }
            catch (Exception) { }
        }

        private void CalculateAge()
        {
            try
            {
                txtAge.Text = CalculateAgeAsOf(dtpDob.Value, DateTime.Today).ToString();
            }
            catch { txtAge.Text = ""; }
        }

        private static int CalculateAgeAsOf(DateTime dob, DateTime asOf)
        {
            int age = asOf.Year - dob.Year;
            if (dob.Date > asOf.AddYears(-age)) age--;
            return age;
        }

        private void ClearForm()
        {
            txtStaffID.Clear();
            txtFullName.Clear();
            txtSalary.Clear();
            dtpDob.Value = DateTime.Now.AddYears(-25);
            cmbGender.SelectedIndex = 0;
            cmbPosition.SelectedIndex = 0;
            rbActive.Checked = true;
            txtFullName.Focus();
            CalculateAge();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Please enter the staff name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return false;
            }

            if (!decimal.TryParse(txtSalary.Text, out decimal salary) || salary <= 0)
            {
                MessageBox.Show("Please enter a valid salary amount.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSalary.Focus();
                return false;
            }

            if (dtpDob.Value > DateTime.Now.AddYears(-15))
            {
                MessageBox.Show("Staff must be at least 15 years old.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpDob.Focus();
                return false;
            }

            return true;
        }

        private string GetGenderCode() => cmbGender.SelectedIndex == 0 ? "M" : cmbGender.SelectedIndex == 1 ? "F" : "O";
        private bool GetWorkStatus() => rbStopped.Checked;

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            if (MessageBox.Show($"Add new staff?\n\nName: {txtFullName.Text}", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            RunNonQuery(@"INSERT INTO tbStaffs (FullName, Gen, Dob, Position, Salary, Stopwork)
                          VALUES (@name, @gen, @dob, @pos, @sal, @stop)",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@name", txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@gen", GetGenderCode());
                    cmd.Parameters.AddWithValue("@dob", dtpDob.Value.Date);
                    cmd.Parameters.AddWithValue("@pos", cmbPosition.Text);
                    cmd.Parameters.AddWithValue("@sal", decimal.Parse(txtSalary.Text));
                    cmd.Parameters.AddWithValue("@stop", GetWorkStatus());
                });

            MessageBox.Show("Staff added.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadStaffList();
            ClearForm();
            UpdateStatistics();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtStaffID.Text))
            {
                MessageBox.Show("Select a staff member to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateInput()) return;

            if (MessageBox.Show($"Update {txtFullName.Text}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            RunNonQuery(@"UPDATE tbStaffs SET FullName=@name, Gen=@gen, Dob=@dob, Position=@pos, Salary=@sal, Stopwork=@stop WHERE stID=@id",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtStaffID.Text));
                    cmd.Parameters.AddWithValue("@name", txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@gen", GetGenderCode());
                    cmd.Parameters.AddWithValue("@dob", dtpDob.Value.Date);
                    cmd.Parameters.AddWithValue("@pos", cmbPosition.Text);
                    cmd.Parameters.AddWithValue("@sal", decimal.Parse(txtSalary.Text));
                    cmd.Parameters.AddWithValue("@stop", GetWorkStatus());
                });

            MessageBox.Show("Staff updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadStaffList();
            ClearForm();
            UpdateStatistics();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtStaffID.Text))
            {
                MessageBox.Show("Select a staff member to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Delete {txtFullName.Text}?\nThis cannot be undone.", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            RunNonQuery("DELETE FROM tbStaffs WHERE stID = @id",
                cmd => cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtStaffID.Text)));

            MessageBox.Show("Staff deleted.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadStaffList();
            ClearForm();
            UpdateStatistics();
        }

        private void BtnClear_Click(object sender, EventArgs e) => ClearForm();
        private void BtnSearch_Click(object sender, EventArgs e) => LoadStaffList(txtSearch.Text.Trim());

        private void DgvStaff_SelectionChanged(object sender, EventArgs e)
        {
            if (isLoadingData || dgvStaff.SelectedRows.Count == 0) return;
            string staffID = dgvStaff.SelectedRows[0].Cells["ID"]?.Value?.ToString() ?? "";
            if (!string.IsNullOrEmpty(staffID)) LoadStaffDetails(staffID);
        }

        private void BtnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "CSV Files|*.csv";
                if (ofd.ShowDialog() == DialogResult.OK)
                    ImportStaffFromCSV(ofd.FileName);
            }
        }

        private void ImportStaffFromCSV(string filePath)
        {
            try
            {
                progressBar.Visible = lblImportStatus.Visible = true;
                progressBar.Value = 10;
                lblImportStatus.Text = "Reading CSV...";

                var lines = File.ReadAllLines(filePath);
                if (lines.Length == 0) throw new Exception("File empty");

                progressBar.Value = 30;
                int imported = 0, skipped = 0, underage = 0;

                for (int i = 1; i < lines.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(lines[i])) continue;
                    var parts = lines[i].Split(',');
                    if (parts.Length < 5) { skipped++; continue; }

                    try
                    {
                        string name = parts[0].Trim('"').Trim();
                        string gender = parts[1].Trim('"').Trim().ToUpper();
                        gender = gender.Length == 0 ? "O" : gender.Substring(0, 1);
                        if (gender != "M" && gender != "F") gender = "O";
                        DateTime dob = DateTime.Parse(parts[2].Trim('"').Trim());
                        string position = parts[3].Trim('"').Trim();
                        decimal salary = decimal.Parse(parts[4].Trim('"').Trim());

                        if (CalculateAgeAsOf(dob, DateTime.Today) < 15)
                        {
                            underage++;
                            continue;
                        }

                        RunNonQuery(@"INSERT INTO tbStaffs (FullName, Gen, Dob, Position, Salary, Stopwork)
                                      VALUES (@name, @gen, @dob, @pos, @sal, 0)",
                            cmd =>
                            {
                                cmd.Parameters.AddWithValue("@name", name);
                                cmd.Parameters.AddWithValue("@gen", gender);
                                cmd.Parameters.AddWithValue("@dob", dob);
                                cmd.Parameters.AddWithValue("@pos", position);
                                cmd.Parameters.AddWithValue("@sal", salary);
                            });
                        imported++;
                    }
                    catch { skipped++; }

                    progressBar.Value = 30 + (int)((double)i / lines.Length * 60);
                }

                progressBar.Value = 100;
                lblImportStatus.Text = $"Added {imported}  ·  Skipped {skipped}  ·  Under 15: {underage}";
                MessageBox.Show($"Import complete.\n\nAdded: {imported}\nSkipped (bad row): {skipped}\nSkipped (under 15): {underage}",
                    "Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadStaffList();
                UpdateStatistics();
            }
            catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally
            {
                var timer = new Timer { Interval = 3000 };
                timer.Tick += (s, args) => { progressBar.Visible = lblImportStatus.Visible = false; timer.Stop(); };
                timer.Start();
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (dgvStaff.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV Files|*.csv";
                sfd.FileName = $"Staff_Export_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                    ExportToCSV(sfd.FileName);
            }
        }

        private void ExportToCSV(string filePath)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    writer.WriteLine("Name,Gender,DOB,Position,Salary");
                    foreach (DataGridViewRow row in dgvStaff.Rows)
                    {
                        if (!row.IsNewRow && row.Cells.Count >= 5)
                        {
                            string name = row.Cells["Name"]?.Value?.ToString()?.Replace(",", " ") ?? "";
                            string gender = row.Cells["Gender"]?.Value?.ToString() ?? "";
                            string position = row.Cells["Position"]?.Value?.ToString()?.Replace(",", " ") ?? "";
                            string salary = row.Cells["Salary"]?.Value?.ToString() ?? "";
                            writer.WriteLine($"\"{name}\",\"{gender}\",\"\",\"{position}\",\"{salary}\"");
                        }
                    }
                }
                MessageBox.Show($"Exported to:\n{filePath}", "Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

    }
}