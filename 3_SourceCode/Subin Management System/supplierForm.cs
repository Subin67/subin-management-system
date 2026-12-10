// supplierForm.cs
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
    public partial class supplierForm : Form, IEmbeddableView
    {
        // ── Palette (matches StaffForm / MainForm) ──────
        private static readonly Color ColorBg = Color.FromArgb(248, 250, 252);
        private static readonly Color ColorNavy = Color.FromArgb(15, 23, 42);
        private static readonly Color ColorNavyHover = Color.FromArgb(30, 41, 59);
        private static readonly Color ColorGold = Color.FromArgb(234, 179, 8);
        private static readonly Color ColorMuted = Color.FromArgb(100, 116, 139);
        private static readonly Color ColorLine = Color.FromArgb(226, 232, 240);
        private static readonly Color ColorDanger = Color.FromArgb(220, 38, 38);
        private static readonly Color ColorHoverFill = Color.FromArgb(255, 251, 235);

        private readonly string connStr;
        private readonly string logFilePath = "supplier_error_log.txt";
        private bool isLoadingData;

        // ── State ─────────────────────────────────────
        private string selectedSupID = "";

        // IEmbeddableView
        public event Action RequestClose;

        // ═══════════════════════════════════════════════════════════════
        //  CONSTRUCTOR
        // ═══════════════════════════════════════════════════════════════
        public supplierForm()
        {
            InitializeComponent();
            LayoutHeaderRow();

            connStr =
    ConfigurationManager.ConnectionStrings["OOADConnection"]?.ConnectionString
    ?? @"Server=localhost\SQLEXPRESS;Database=M1DB2026;Integrated Security=True;";

            SetupEvents();
            LoadData();
            UpdateStatistics();
        }

        public void RefreshView()
        {
            LoadData();
            UpdateStatistics();
        }

        // ─────────────────────────────────────────────
        //  Layout handlers (hooked up in supplierForm.Designer.cs)
        // ─────────────────────────────────────────────
        private void headerRow_Resize(object sender, EventArgs e)
        {
            LayoutHeaderRow();
        }

        private void listHeader_Resize(object sender, EventArgs e)
        {
            lblSupplierList.Location = new Point(0, 12);
            btnSearch.Location = new Point(Math.Max(0, listHeader.Width - btnSearch.Width), 4);
            int sw = Math.Max(140, Math.Min(240, listHeader.Width - lblSupplierList.Width - btnSearch.Width - 40));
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
            btnSearch.Click += BtnSearch_Click;

            txtSearch.KeyPress += (s, e) =>
            {
                if (e.KeyChar == (char)Keys.Enter) { e.Handled = true; BtnSearch_Click(s, e); }
            };

            dgv.SelectionChanged += Dgv_SelectionChanged;
            dgv.DataError += (s, e) => e.ThrowException = false;
        }

        private void BtnSearch_Click(object sender, EventArgs e) => LoadData(txtSearch.Text.Trim());

        // ─────────────────────────────────────────────
        //  Add-new dialog
        // ─────────────────────────────────────────────
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (var dialog = new AddSupplierForm())
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    // Refresh list + stats, and log the action.
                    LoadData();
                    UpdateStatistics();
                    WriteAudit("SAVE_SUPPLIER", dialog.NewSupplierID.ToString(), "Added via Add new dialog");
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

        private void WriteAudit(string action, string supID, string detail = "")
        {
            try
            {
                using (var con = GetConn())
                using (var cmd = new SqlCommand(
                    "INSERT INTO tbAuditLog (ActionTime,UserID,UserName,Action,ImID,Detail) VALUES(@t,@uid,@uname,@action,@supID,@detail)", con))
                {
                    cmd.Parameters.AddWithValue("@t", DateTime.Now);
                    cmd.Parameters.AddWithValue("@uid", Session.CurrentUserID);
                    cmd.Parameters.AddWithValue("@uname", Session.CurrentUserName);
                    cmd.Parameters.AddWithValue("@action", action);
                    cmd.Parameters.AddWithValue("@supID", supID ?? "");
                    cmd.Parameters.AddWithValue("@detail", detail ?? "");
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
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
                    SELECT supID       AS [Supplier ID],
                           Supplier    AS [Company Name],
                           SupAdd      AS [Address],
                           SupCon      AS [Contact]
                    FROM tbSuppliers
                    WHERE (@search = ''
                           OR Supplier LIKE '%' + @search + '%'
                           OR SupCon   LIKE '%' + @search + '%')
                    ORDER BY supID DESC";

                var dt = GetTable(sql, cmd => cmd.Parameters.AddWithValue("@search", search ?? ""));
                dgv.DataSource = dt;

                if (dgv.Columns["Supplier ID"] != null)
                {
                    dgv.Columns["Supplier ID"].FillWeight = 55;
                    dgv.Columns["Supplier ID"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgv.Columns["Supplier ID"].DefaultCellStyle.Padding = new Padding(0);
                }
                if (dgv.Columns["Company Name"] != null) dgv.Columns["Company Name"].FillWeight = 130;
                if (dgv.Columns["Address"] != null) dgv.Columns["Address"].FillWeight = 160;
                if (dgv.Columns["Contact"] != null) dgv.Columns["Contact"].FillWeight = 90;

                lblSupplierList.Text = "Supplier list  (" + dt.Rows.Count + ")";
                lblUpdated.Text = "Updated " + DateTime.Now.ToString("hh:mm tt");
                LayoutHeaderRow();
            }
            catch (Exception ex)
            {
                LogError(ex, "LoadData");
                MessageBox.Show("Error loading suppliers: " + ex.Message, "Error",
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
                        SUM(CASE WHEN SupCon IS NOT NULL AND LTRIM(RTRIM(SupCon)) <> '' THEN 1 ELSE 0 END) AS WithContact
                    FROM tbSuppliers");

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
            selectedSupID = row.Cells["Supplier ID"]?.Value?.ToString() ?? "";
            if (string.IsNullOrEmpty(selectedSupID)) return;

            isLoadingData = true;
            try
            {
                txtSupID.Text = selectedSupID;
                txtCompanyName.Text = row.Cells["Company Name"]?.Value?.ToString() ?? "";
                txtAddress.Text = row.Cells["Address"]?.Value?.ToString() ?? "";
                txtContact.Text = row.Cells["Contact"]?.Value?.ToString() ?? "";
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

        // ─────────────────────────────────────────────
        //  CRUD (inline path — still available)
        // ─────────────────────────────────────────────
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;
            if (MessageBox.Show("Save this supplier to database?", "Confirm Save",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                RunStoredProcedure("InSupplier", cmd =>
                {
                    cmd.Parameters.AddWithValue("@Supplier", txtCompanyName.Text.Trim());
                    cmd.Parameters.AddWithValue("@SupAdd", txtAddress.Text.Trim());
                    cmd.Parameters.AddWithValue("@SupCon", txtContact.Text.Trim());
                });

                WriteAudit("SAVE_SUPPLIER", "", $"Name={txtCompanyName.Text.Trim()}");
                MessageBox.Show("Supplier saved successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                LoadData();
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                LogError(ex, "Save supplier");
                MessageBox.Show("Error saving supplier: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedSupID))
            {
                MessageBox.Show("Please select a supplier to update from the list.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateInputs()) return;

            if (MessageBox.Show("Update this supplier?", "Confirm Update",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                RunStoredProcedure("UpdateSupplier", cmd =>
                {
                    cmd.Parameters.AddWithValue("@SupID", Convert.ToInt32(selectedSupID));
                    cmd.Parameters.AddWithValue("@Supplier", txtCompanyName.Text.Trim());
                    cmd.Parameters.AddWithValue("@SupAdd", txtAddress.Text.Trim());
                    cmd.Parameters.AddWithValue("@SupCon", txtContact.Text.Trim());
                });

                WriteAudit("UPDATE_SUPPLIER", selectedSupID, $"Updated: {txtCompanyName.Text.Trim()}");
                MessageBox.Show("Supplier updated successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                LoadData();
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                LogError(ex, "Update supplier");
                MessageBox.Show("Error updating supplier: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedSupID))
            {
                MessageBox.Show("Please select a supplier to delete from the list.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Session.CurrentRole != "Admin")
            {
                MessageBox.Show("Only Admins can delete suppliers.", "Permission Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (MessageBox.Show($"Delete supplier '{txtCompanyName.Text}'?\n\nThis action cannot be undone!",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                RunStoredProcedure("DeleteSupplier",
                    cmd => cmd.Parameters.AddWithValue("@SupID", Convert.ToInt32(selectedSupID)));

                WriteAudit("DELETE_SUPPLIER", selectedSupID, $"Deleted: {txtCompanyName.Text}");
                MessageBox.Show("Supplier deleted successfully.", "Deleted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                LoadData();
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                LogError(ex, "Delete supplier");
                MessageBox.Show("Error deleting supplier: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            selectedSupID = "";
            txtSupID.Clear();
            txtCompanyName.Clear();
            txtAddress.Clear();
            txtContact.Clear();
            txtCompanyName.Focus();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtCompanyName.Text))
            {
                MessageBox.Show("Please enter Company Name.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCompanyName.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Please enter Address.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAddress.Focus();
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
                var printData = GetTable("SELECT supID, Supplier, SupAdd, SupCon FROM tbSuppliers ORDER BY Supplier");
                if (printData.Rows.Count == 0)
                {
                    MessageBox.Show("No suppliers to print.", "Info",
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
                            g.DrawString("SUPPLIER LIST", title, Brushes.Black, x, y); y += 30;
                            g.DrawLine(Pens.Black, x, y, 750, y); y += 15;

                            g.DrawString("ID", bold, Brushes.Black, x, y);
                            g.DrawString("Company Name", bold, Brushes.Black, 80, y);
                            g.DrawString("Address", bold, Brushes.Black, 280, y);
                            g.DrawString("Contact", bold, Brushes.Black, 530, y);
                            y += lh;
                            g.DrawLine(Pens.Gray, x, y, 750, y); y += 8;

                            int rowsPerPage = (int)((pe.MarginBounds.Height - y + pe.MarginBounds.Top) / lh);
                            int start = pageIndex * rowsPerPage;
                            int end = Math.Min(start + rowsPerPage, printData.Rows.Count);

                            for (int i = start; i < end; i++)
                            {
                                var row = printData.Rows[i];
                                g.DrawString(row["supID"].ToString(), font, Brushes.Black, x, y);
                                g.DrawString(row["Supplier"].ToString(), font, Brushes.Black, 80, y);
                                g.DrawString(row["SupAdd"].ToString(), font, Brushes.Black, 280, y);
                                g.DrawString(row["SupCon"].ToString(), font, Brushes.Black, 530, y);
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

                WriteAudit("PRINT_LIST", "", "Printed supplier list");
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