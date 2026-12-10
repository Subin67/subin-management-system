// frmImportReport.cs
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace OOAD
{
    public partial class frmImportReport : Form, IEmbeddableView
    {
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
        private DataTable currentResults;

        // Stats

        public event Action RequestClose;

        // ═══════════════════════════════════════════════════════════════
        //  CONSTRUCTOR
        // ═══════════════════════════════════════════════════════════════
        public frmImportReport()
        {
            InitializeComponent();
            LayoutHeaderRow();

            connStr =
    ConfigurationManager.ConnectionStrings["OOADConnection"]?.ConnectionString
    ?? @"Server=localhost\SQLEXPRESS;Database=M1DB2026;Integrated Security=True;";
            SetupEvents();
            LoadStaffCombo();
            LoadSupplierCombo();
            SetDefaultDates();
            UpdateFilterSummary();
        }

        public void RefreshView()
        {
            LoadStaffCombo();
            LoadSupplierCombo();
            UpdateFilterSummary();
        }

        // ─────────────────────────────────────────────
        //  Layout handlers (hooked up in ImportReport.Designer.cs)
        // ─────────────────────────────────────────────
        private void headerRow_Resize(object sender, EventArgs e)
        {
            LayoutHeaderRow();
        }

        private void listHeader_Resize(object sender, EventArgs e)
        {
            lblRecordCount.Location = new Point(0, 12);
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
            btnShow.Click += (s, e) => RunReport();
            btnNew.Click += (s, e) => ResetFilters();
            btnPreview.Click += BtnPreview_Click;
            btnExport.Click += BtnExport_Click;

            cboStaff.SelectedIndexChanged += (s, e) => UpdateFilterSummary();
            cboSupplier.SelectedIndexChanged += (s, e) => UpdateFilterSummary();
            dtpFrom.ValueChanged += (s, e) => UpdateFilterSummary();
            dtpTo.ValueChanged += (s, e) => UpdateFilterSummary();

            dgvReport.DataError += (s, e) => e.ThrowException = false;
        }

        private void UpdateFilterSummary()
        {
            string staff = cboStaff.Text;
            string supplier = cboSupplier.Text;
            string range = $"{dtpFrom.Value:dd/MM/yyyy} → {dtpTo.Value:dd/MM/yyyy}";
            lblFilterSummary.Text = $"Showing: {range}  ·  {staff}  ·  {supplier}";
        }

        // ─────────────────────────────────────────────
        //  DB helpers
        // ─────────────────────────────────────────────
        private DataTable GetTable(string sql, Action<SqlCommand> p = null)
        {
            var dt = new DataTable();
            using (var con = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                p?.Invoke(cmd);
                con.Open();
                dt.Load(cmd.ExecuteReader());
            }
            return dt;
        }

        // ─────────────────────────────────────────────
        //  Combo loaders
        // ─────────────────────────────────────────────
        private void LoadStaffCombo()
        {
            try
            {
                var dt = GetTable("SELECT stID, FullName FROM tbStaffs ORDER BY FullName");
                var combo = new DataTable();
                combo.Columns.Add("stID", typeof(object));
                combo.Columns.Add("FullName", typeof(string));
                combo.Rows.Add(DBNull.Value, "(All Staff)");
                foreach (DataRow r in dt.Rows)
                    combo.Rows.Add(r["stID"], r["FullName"]);

                cboStaff.DataSource = combo;
                cboStaff.DisplayMember = "FullName";
                cboStaff.ValueMember = "stID";
                cboStaff.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load staff list:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSupplierCombo()
        {
            try
            {
                var dt = GetTable("SELECT DISTINCT Supplier FROM tbSuppliers ORDER BY Supplier");
                var combo = new DataTable();
                combo.Columns.Add("SupplierName", typeof(string));
                combo.Rows.Add("(All Suppliers)");
                foreach (DataRow r in dt.Rows)
                    combo.Rows.Add(r["Supplier"].ToString());

                cboSupplier.DataSource = combo;
                cboSupplier.DisplayMember = "SupplierName";
                cboSupplier.ValueMember = "SupplierName";
                cboSupplier.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load supplier list:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetDefaultDates()
        {
            var today = DateTime.Today;
            dtpFrom.Value = new DateTime(today.Year, today.Month, 1);
            dtpTo.Value = new DateTime(today.Year, today.Month,
                DateTime.DaysInMonth(today.Year, today.Month));
        }

        private void ResetFilters()
        {
            if (cboStaff.Items.Count > 0) cboStaff.SelectedIndex = 0;
            if (cboSupplier.Items.Count > 0) cboSupplier.SelectedIndex = 0;
            SetDefaultDates();
            dgvReport.DataSource = null;
            currentResults = null;
            lblRecordCount.Text = "Records: 0";
            ResetStats();
            UpdateFilterSummary();
        }

        private void ResetStats()
        {
            cardRecords.Value = "0";
            cardQty.Value = "0";
            cardProducts.Value = "0";
            cardValue.Value = "$0";
        }

        // ═══════════════════════════════════════════════════════════════
        //  RUN REPORT
        // ═══════════════════════════════════════════════════════════════
        private void RunReport()
        {
            try
            {
                isLoadingData = true;

                DateTime fromDate = dtpFrom.Value.Date;
                DateTime toDate = dtpTo.Value.Date.AddDays(1).AddSeconds(-1);

                object stIDVal = cboStaff.SelectedValue;
                bool staffFilter = !(stIDVal == DBNull.Value || stIDVal == null);

                string supplier = cboSupplier.SelectedValue?.ToString();
                bool supplierFilter = !string.IsNullOrEmpty(supplier) && supplier != "(All Suppliers)";

                string sql = @"
                    SELECT 
                        h.ImID       AS [Import ID],
                        h.ImpDate    AS [Date],
                        h.Supplier   AS [Supplier],
                        s.FullName   AS [Staff],
                        d.ProCode    AS [Product Code],
                        d.ProName    AS [Product Name],
                        d.Qty        AS [Qty],
                        d.Price      AS [Unit Price],
                        d.Amount     AS [Amount],
                        h.Status     AS [Status]
                    FROM tbImports h
                    INNER JOIN tbImportdetail d ON d.ImID = h.ImID
                    INNER JOIN tbStaffs s ON h.stID = s.stID
                    WHERE h.ImpDate BETWEEN @from AND @to";

                if (staffFilter) sql += " AND h.stID = @stID";
                if (supplierFilter) sql += " AND h.Supplier = @supplier";
                sql += " ORDER BY h.ImID, d.ProCode";

                var dt = GetTable(sql, cmd =>
                {
                    cmd.Parameters.AddWithValue("@from", fromDate);
                    cmd.Parameters.AddWithValue("@to", toDate);
                    if (staffFilter) cmd.Parameters.AddWithValue("@stID", Convert.ToInt32(stIDVal));
                    if (supplierFilter) cmd.Parameters.AddWithValue("@supplier", supplier);
                });

                currentResults = dt;
                dgvReport.DataSource = dt;

                // Format columns
                if (dgvReport.Columns["Import ID"] != null)
                {
                    dgvReport.Columns["Import ID"].FillWeight = 60;
                    dgvReport.Columns["Import ID"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgvReport.Columns["Import ID"].DefaultCellStyle.Padding = new Padding(0);
                }
                if (dgvReport.Columns["Date"] != null)
                {
                    dgvReport.Columns["Date"].FillWeight = 70;
                    dgvReport.Columns["Date"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    dgvReport.Columns["Date"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                if (dgvReport.Columns["Supplier"] != null) dgvReport.Columns["Supplier"].FillWeight = 100;
                if (dgvReport.Columns["Staff"] != null) dgvReport.Columns["Staff"].FillWeight = 100;
                if (dgvReport.Columns["Product Code"] != null)
                {
                    dgvReport.Columns["Product Code"].FillWeight = 55;
                    dgvReport.Columns["Product Code"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                if (dgvReport.Columns["Product Name"] != null) dgvReport.Columns["Product Name"].FillWeight = 120;
                if (dgvReport.Columns["Qty"] != null)
                {
                    dgvReport.Columns["Qty"].FillWeight = 50;
                    dgvReport.Columns["Qty"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dgvReport.Columns["Unit Price"] != null)
                {
                    dgvReport.Columns["Unit Price"].FillWeight = 70;
                    dgvReport.Columns["Unit Price"].DefaultCellStyle.Format = "N2";
                    dgvReport.Columns["Unit Price"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dgvReport.Columns["Amount"] != null)
                {
                    dgvReport.Columns["Amount"].FillWeight = 80;
                    dgvReport.Columns["Amount"].DefaultCellStyle.Format = "N2";
                    dgvReport.Columns["Amount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dgvReport.Columns["Status"] != null)
                {
                    dgvReport.Columns["Status"].FillWeight = 65;
                    dgvReport.Columns["Status"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                // Stats
                decimal totalQty = 0, totalAmount = 0;
                var distinctProducts = new System.Collections.Generic.HashSet<int>();
                foreach (DataRow r in dt.Rows)
                {
                    totalQty += Convert.ToDecimal(r["Qty"]);
                    totalAmount += Convert.ToDecimal(r["Amount"]);
                    distinctProducts.Add(Convert.ToInt32(r["Product Code"]));
                }

                cardRecords.Value = dt.Rows.Count.ToString("N0");
                cardQty.Value = totalQty.ToString("N0");
                cardProducts.Value = distinctProducts.Count.ToString("N0");
                cardValue.Value = "$" + totalAmount.ToString("N0");

                lblRecordCount.Text = $"Records: {dt.Rows.Count}";
                lblUpdated.Text = "Updated " + DateTime.Now.ToString("hh:mm tt");
                LayoutHeaderRow();

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No records found for the selected criteria.", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading report:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { isLoadingData = false; }
        }

        // ═══════════════════════════════════════════════════════════════
        //  PRINT
        // ═══════════════════════════════════════════════════════════════
        private int _printRow = 0;

        private void BtnPreview_Click(object sender, EventArgs e)
        {
            if (currentResults == null || currentResults.Rows.Count == 0)
            {
                MessageBox.Show("No data to preview. Click 'Show report' first.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _printRow = 0;
            using (var pd = new PrintDocument())
            {
                pd.PrintPage += PrintPage;
                using (var prev = new PrintPreviewDialog())
                {
                    prev.Document = pd;
                    prev.WindowState = FormWindowState.Maximized;
                    prev.ShowDialog();
                }
            }
        }

        private void PrintPage(object sender, PrintPageEventArgs e)
        {
            var g = e.Graphics;
            float x = 40, y = 40, lh = 22;

            int[] colW = { 60, 75, 110, 110, 55, 130, 55, 70, 80, 70 };
            int[] colX = new int[colW.Length];
            colX[0] = (int)x;
            for (int i = 1; i < colW.Length; i++)
                colX[i] = colX[i - 1] + colW[i - 1];

            using (var titleFont = new Font("Segoe UI", 14, FontStyle.Bold))
            using (var bold = new Font("Arial", 9, FontStyle.Bold))
            using (var norm = new Font("Arial", 9))
            {
                g.DrawString("Import Report", titleFont, Brushes.Black, 300, y);
                y += 30;
                g.DrawString($"{dtpFrom.Value:dd/MM/yyyy}  →  {dtpTo.Value:dd/MM/yyyy}   ·   {cboStaff.Text}   ·   {cboSupplier.Text}",
                    norm, Brushes.Gray, 40, y);
                y += 20;
                g.DrawLine(Pens.Black, x, y, 780, y); y += 8;

                string[] headers = { "Imp ID", "Date", "Supplier", "Staff", "Code", "Product", "Qty", "Price", "Amount", "Status" };
                for (int i = 0; i < headers.Length; i++)
                    g.DrawString(headers[i], bold, Brushes.Black, colX[i], y);
                y += lh;
                g.DrawLine(Pens.Gray, x, y, 780, y); y += 6;

                int rowsPerPage = (int)((e.MarginBounds.Bottom - y) / lh);
                int end = Math.Min(_printRow + rowsPerPage, currentResults.Rows.Count);

                for (int i = _printRow; i < end; i++)
                {
                    var row = currentResults.Rows[i];
                    g.DrawString(row["Import ID"].ToString(), norm, Brushes.Black, colX[0], y);
                    g.DrawString(Convert.ToDateTime(row["Date"]).ToString("dd/MM/yyyy"), norm, Brushes.Black, colX[1], y);
                    g.DrawString(row["Supplier"].ToString(), norm, Brushes.Black, colX[2], y);
                    g.DrawString(row["Staff"].ToString(), norm, Brushes.Black, colX[3], y);
                    g.DrawString(row["Product Code"].ToString(), norm, Brushes.Black, colX[4], y);

                    string prod = row["Product Name"].ToString();
                    if (prod.Length > 18) prod = prod.Substring(0, 15) + "...";
                    g.DrawString(prod, norm, Brushes.Black, colX[5], y);

                    g.DrawString(Convert.ToDecimal(row["Qty"]).ToString("N0"), norm, Brushes.Black, colX[6], y);
                    g.DrawString(Convert.ToDecimal(row["Unit Price"]).ToString("N2"), norm, Brushes.Black, colX[7], y);
                    g.DrawString(Convert.ToDecimal(row["Amount"]).ToString("N2"), norm, Brushes.Black, colX[8], y);
                    g.DrawString(row["Status"].ToString(), norm, Brushes.Black, colX[9], y);
                    y += lh;
                }

                _printRow = end;
                e.HasMorePages = _printRow < currentResults.Rows.Count;
                if (!e.HasMorePages) _printRow = 0;
            }
        }

        // ═══════════════════════════════════════════════════════════════
        //  EXPORT
        // ═══════════════════════════════════════════════════════════════
        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (currentResults == null || currentResults.Rows.Count == 0)
            {
                MessageBox.Show("No data to export. Click 'Show report' first.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV Files|*.csv";
                sfd.FileName = $"ImportReport_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("ImportID,Date,Supplier,Staff,ProductCode,ProductName,Qty,UnitPrice,Amount,Status");
                    foreach (DataRow r in currentResults.Rows)
                    {
                        sb.AppendLine(
                            $"{r["Import ID"]}," +
                            $"{Convert.ToDateTime(r["Date"]):yyyy-MM-dd}," +
                            $"\"{r["Supplier"]}\"," +
                            $"\"{r["Staff"]}\"," +
                            $"{r["Product Code"]}," +
                            $"\"{r["Product Name"]}\"," +
                            $"{r["Qty"]}," +
                            $"{r["Unit Price"]}," +
                            $"{r["Amount"]}," +
                            $"{r["Status"]}");
                    }
                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Exported to:\n" + sfd.FileName, "Complete",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error exporting: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

    }
}