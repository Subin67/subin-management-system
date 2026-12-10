// customerForm.cs
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;

namespace OOAD
{
    public partial class customerForm : Form, IEmbeddableView
    {
        private static readonly Color ColorBg = Color.FromArgb(248, 250, 252);
        private static readonly Color ColorNavy = Color.FromArgb(15, 23, 42);
        private static readonly Color ColorNavyHover = Color.FromArgb(30, 41, 59);
        private static readonly Color ColorGold = Color.FromArgb(234, 179, 8);
        private static readonly Color ColorMuted = Color.FromArgb(100, 116, 139);
        private static readonly Color ColorLine = Color.FromArgb(226, 232, 240);
        private static readonly Color ColorDanger = Color.FromArgb(220, 38, 38);
        private static readonly Color ColorHoverFill = Color.FromArgb(255, 251, 235);

        private readonly string connStr;
        private readonly string logFilePath = "customer_error_log.txt";
        private bool isLoadingData;
        private string selectedCusID = "";

        // Stats

        public event Action RequestClose;

        public customerForm()
        {
            InitializeComponent();
            LayoutHeaderRow();

            connStr =
    ConfigurationManager.ConnectionStrings["OOADConnection"]?.ConnectionString
    ?? @"Server=localhost\SQLEXPRESS;Database=M1DB2026;Integrated Security=True;";

            SetupEvents();
            LoadData();
            UpdateStatistics();
            ClearFields();
        }

        public void RefreshView()
        {
            LoadData();
            UpdateStatistics();
        }

        // ─────────────────────────────────────────────
        //  Layout handlers (hooked up in customerForm.Designer.cs)
        // ─────────────────────────────────────────────
        private void headerRow_Resize(object sender, EventArgs e)
        {
            LayoutHeaderRow();
        }

        private void listHeader_Resize(object sender, EventArgs e)
        {
            lblCustomerList.Location = new Point(0, 12);
            btnSearch.Location = new Point(Math.Max(0, listHeader.Width - btnSearch.Width), 4);
            int sw = Math.Max(140, Math.Min(240, listHeader.Width - lblCustomerList.Width - btnSearch.Width - 40));
            searchHost.SetBounds(btnSearch.Left - sw - 10, 4, sw, 38);
            searchHost.Visible = listHeader.Width >= 420;
        }

        private void flow_SizeChanged(object sender, EventArgs e)
        {
            // Grow the card when the buttons wrap onto more rows than expected.
            int needed = flow.PreferredSize.Height + 18 + 18 + 30;
            if (actionsCard.Height < needed) actionsCard.Height = needed;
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
            btnClear.Click += (s, e) => ClearFields();
            btnPrint.Click += BtnPrint_Click;
            btnSearch.Click += (s, e) => LoadData(txtSearch.Text.Trim());

            txtSearch.KeyPress += (s, e) =>
            {
                if (e.KeyChar == (char)Keys.Enter) { e.Handled = true; LoadData(txtSearch.Text.Trim()); }
            };

            dgv.SelectionChanged += Dgv_SelectionChanged;
            dgv.DataError += (s, e) => e.ThrowException = false;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (var dialog = new AddCustomerForm())
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    LoadData();
                    UpdateStatistics();
                    WriteAudit("SAVE_CUSTOMER", dialog.NewCustomerID.ToString(), "Added via Add new dialog");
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

        private void RunStoredProcedure(string procName, Action<SqlCommand> p = null)
        {
            using (var con = GetConn())
            using (var cmd = new SqlCommand(procName, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                p?.Invoke(cmd);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void LogError(Exception ex, string context)
        {
            try
            {
                File.AppendAllText(logFilePath,
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{Session.CurrentUserID}] {context}: {ex.Message}\r\n");
            }
            catch { }
        }

        private void WriteAudit(string action, string cusID, string detail = "")
        {
            try
            {
                using (var con = GetConn())
                using (var cmd = new SqlCommand(
                    "INSERT INTO tbAuditLog (ActionTime,UserID,UserName,Action,ImID,Detail) " +
                    "VALUES(@t,@uid,@uname,@action,@cusID,@detail)", con))
                {
                    cmd.Parameters.AddWithValue("@t", DateTime.Now);
                    cmd.Parameters.AddWithValue("@uid", Session.CurrentUserID);
                    cmd.Parameters.AddWithValue("@uname", Session.CurrentUserName);
                    cmd.Parameters.AddWithValue("@action", action);
                    cmd.Parameters.AddWithValue("@cusID", cusID ?? "");
                    cmd.Parameters.AddWithValue("@detail", detail ?? "");
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }

        private int GetNextCustomerID()
        {
            var dt = GetTable("SELECT ISNULL(MAX(cusID), 0) + 1 FROM tbCustomers");
            return Convert.ToInt32(dt.Rows[0][0]);
        }

        // ─────────────────────────────────────────────
        //  Load / search
        // ─────────────────────────────────────────────
        private void LoadData(string search = "")
        {
            try
            {
                isLoadingData = true;

                string sql = @"
                    SELECT cusID      AS [Customer ID],
                           cusName    AS [Customer Name],
                           cusContact AS [Contact]
                    FROM tbCustomers
                    WHERE (@search = ''
                        OR CAST(cusID AS VARCHAR) LIKE '%' + @search + '%'
                        OR cusName    LIKE '%' + @search + '%'
                        OR cusContact LIKE '%' + @search + '%')
                    ORDER BY cusID DESC";

                var dt = GetTable(sql, cmd => cmd.Parameters.AddWithValue("@search", search ?? ""));
                dgv.DataSource = dt;

                if (dgv.Columns["Customer ID"] != null)
                {
                    dgv.Columns["Customer ID"].FillWeight = 60;
                    dgv.Columns["Customer ID"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgv.Columns["Customer ID"].DefaultCellStyle.Padding = new Padding(0);
                }
                if (dgv.Columns["Customer Name"] != null) dgv.Columns["Customer Name"].FillWeight = 150;
                if (dgv.Columns["Contact"] != null) dgv.Columns["Contact"].FillWeight = 110;

                lblCustomerList.Text = "Customer list  (" + dt.Rows.Count + ")";
                lblUpdated.Text = "Updated " + DateTime.Now.ToString("hh:mm tt");
                LayoutHeaderRow();
            }
            catch (Exception ex)
            {
                LogError(ex, "LoadData");
                MessageBox.Show("Error loading customers: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isLoadingData = false;
            }
        }

        private void UpdateStatistics()
        {
            try
            {
                var dt = GetTable(@"
                    SELECT 
                        COUNT(*) AS Total,
                        SUM(CASE WHEN cusContact IS NOT NULL AND LTRIM(RTRIM(cusContact)) <> '' THEN 1 ELSE 0 END) AS WithContact
                    FROM tbCustomers");

                if (dt.Rows.Count > 0)
                {
                    cardTotal.Value = Convert.ToInt32(dt.Rows[0]["Total"]).ToString("N0");
                    cardWithContact.Value = Convert.ToInt32(dt.Rows[0]["WithContact"]).ToString("N0");
                }
            }
            catch { }
        }

        private void Dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (isLoadingData || dgv.SelectedRows.Count == 0) return;

            var row = dgv.SelectedRows[0];
            selectedCusID = row.Cells["Customer ID"]?.Value?.ToString() ?? "";
            if (string.IsNullOrEmpty(selectedCusID)) return;

            isLoadingData = true;
            try
            {
                txtID.Text = selectedCusID;
                txtName.Text = row.Cells["Customer Name"]?.Value?.ToString() ?? "";
                txtContact.Text = row.Cells["Contact"]?.Value?.ToString() ?? "";

                btnSave.Enabled = false;
                btnUpdate.Enabled = true;
                btnDelete.Enabled = (Session.CurrentRole == "Admin");
            }
            catch (Exception ex)
            {
                LogError(ex, "Load selection");
            }
            finally
            {
                isLoadingData = false;
            }
        }

        private bool ValidateForSave(out string name, out string contact)
        {
            name = txtName.Text.Trim();
            contact = txtContact.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter Customer Name.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(contact))
            {
                MessageBox.Show("Please enter Contact Information.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContact.Focus();
                return false;
            }
            return true;
        }

        // ─────────────────────────────────────────────
        //  CRUD
        // ─────────────────────────────────────────────
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForSave(out string name, out string contact)) return;

            if (MessageBox.Show($"Save this customer to database?\n\nName: {name}", "Confirm Save",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                int newID;
                using (var con = GetConn())
                using (var cmd = new SqlCommand(
                    @"INSERT INTO tbCustomers (cusName, cusContact)
              VALUES (@n, @c);
              SELECT CAST(SCOPE_IDENTITY() AS INT);", con))
                {
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@c", contact);

                    con.Open();
                    var result = cmd.ExecuteScalar();
                    newID = result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                }

                WriteAudit("SAVE_CUSTOMER", newID.ToString(), $"Name={name}");
                MessageBox.Show($"Customer saved.\n\nCustomer ID: {newID}", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                LoadData();
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                LogError(ex, "Save customer");
                MessageBox.Show("Error saving customer: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedCusID))
            {
                MessageBox.Show("Please select a customer to update from the list.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateForSave(out string name, out string contact)) return;

            if (MessageBox.Show("Update this customer?", "Confirm Update",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                RunStoredProcedure("UpdateCustomer", cmd =>
                {
                    cmd.Parameters.AddWithValue("@cid", Convert.ToInt32(selectedCusID));
                    cmd.Parameters.AddWithValue("@cn", name);
                    cmd.Parameters.AddWithValue("@cc", contact);
                });

                WriteAudit("UPDATE_CUSTOMER", selectedCusID, $"Updated: {name}");
                MessageBox.Show("Customer updated successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                LoadData();
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                LogError(ex, "Update customer");
                MessageBox.Show("Error updating customer: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedCusID))
            {
                MessageBox.Show("Please select a customer to delete from the list.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Session.CurrentRole != "Admin")
            {
                MessageBox.Show("Only Admins can delete customers.", "Permission Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (MessageBox.Show($"Delete customer '{txtName.Text}' (ID: {selectedCusID})?\n\nThis action cannot be undone!",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                RunStoredProcedure("DeleteCustomer",
                    cmd => cmd.Parameters.AddWithValue("@cid", Convert.ToInt32(selectedCusID)));

                WriteAudit("DELETE_CUSTOMER", selectedCusID, $"Deleted: {txtName.Text}");
                MessageBox.Show("Customer deleted successfully.", "Deleted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                LoadData();
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                LogError(ex, "Delete customer");
                MessageBox.Show("Error deleting customer: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            selectedCusID = "";
            txtID.ReadOnly = true;
            txtID.Text = "Auto";       
            txtName.Clear();
            txtContact.Clear();
            txtName.Focus();

            btnSave.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
        }

        private bool ValidateInputs(out int cusID)
        {
            cusID = 0;

            if (!int.TryParse(txtID.Text, out cusID))
            {
                MessageBox.Show("Could not determine a Customer ID. Click Clear and try again.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter Customer Name.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtContact.Text))
            {
                MessageBox.Show("Please enter Contact Information.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContact.Focus();
                return false;
            }
            return true;
        }

        // ─────────────────────────────────────────────
        //  Print
        // ─────────────────────────────────────────────
        private void BtnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                var printData = GetTable("SELECT cusID, cusName, cusContact FROM tbCustomers ORDER BY cusName");
                if (printData.Rows.Count == 0)
                {
                    MessageBox.Show("No customers to print.", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (var pd = new PrintDocument())
                {
                    int pageIndex = 0;
                    pd.PrintPage += (s, pe) =>
                    {
                        var g = pe.Graphics;
                        using (var font = new Font("Arial", 9))
                        using (var bold = new Font("Arial", 9, FontStyle.Bold))
                        using (var title = new Font("Arial", 14, FontStyle.Bold))
                        {
                            float x = 40, y = 40, lh = 22;
                            g.DrawString("CUSTOMER LIST", title, Brushes.Black, x, y); y += 30;
                            g.DrawLine(Pens.Black, x, y, 750, y); y += 15;

                            g.DrawString("ID", bold, Brushes.Black, x, y);
                            g.DrawString("Customer Name", bold, Brushes.Black, 100, y);
                            g.DrawString("Contact", bold, Brushes.Black, 400, y);
                            y += lh;
                            g.DrawLine(Pens.Gray, x, y, 750, y); y += 8;

                            int rowsPerPage = (int)((pe.MarginBounds.Height - y + pe.MarginBounds.Top) / lh);
                            int start = pageIndex * rowsPerPage;
                            int end = Math.Min(start + rowsPerPage, printData.Rows.Count);

                            for (int i = start; i < end; i++)
                            {
                                var row = printData.Rows[i];
                                g.DrawString(row["cusID"].ToString(), font, Brushes.Black, x, y);
                                g.DrawString(row["cusName"].ToString(), font, Brushes.Black, 100, y);
                                g.DrawString(row["cusContact"].ToString(), font, Brushes.Black, 400, y);
                                y += lh;
                            }

                            pe.HasMorePages = end < printData.Rows.Count;
                            if (pe.HasMorePages) pageIndex++;
                        }
                    };

                    using (var preview = new PrintPreviewDialog())
                    {
                        preview.Document = pd;
                        preview.WindowState = FormWindowState.Maximized;
                        preview.ShowDialog();
                    }
                }

                WriteAudit("PRINT_LIST", "", "Printed customer list");
            }
            catch (Exception ex)
            {
                LogError(ex, "Print");
                MessageBox.Show("Error printing: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}