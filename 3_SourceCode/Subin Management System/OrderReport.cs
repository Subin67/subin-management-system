// frmOrderReport.cs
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
    public partial class frmOrderReport : Form, IEmbeddableView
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
        private int _printRow = 0;

        // Stats

        public event Action RequestClose;

        // ═══════════════════════════════════════════════════════════════
        //  CONSTRUCTOR
        // ═══════════════════════════════════════════════════════════════
        public frmOrderReport()
        {
            InitializeComponent();
            LayoutHeaderRow();

            connStr =
    ConfigurationManager.ConnectionStrings["OOADConnection"]?.ConnectionString
    ?? @"Server=localhost\SQLEXPRESS;Database=M1DB2026;Integrated Security=True;";
            SetupEvents();
            LoadStaffCombo();
            LoadCustomerCombo();
            SetDefaultDates();
            UpdateFilterSummary();
        }

        public void RefreshView()
        {
            LoadStaffCombo();
            LoadCustomerCombo();
            UpdateFilterSummary();
        }

        // ─────────────────────────────────────────────
        //  Layout handlers (hooked up in OrderReport.Designer.cs)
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
            cboCustomer.SelectedIndexChanged += (s, e) => UpdateFilterSummary();
            dtpFrom.ValueChanged += (s, e) => UpdateFilterSummary();
            dtpTo.ValueChanged += (s, e) => UpdateFilterSummary();

            dgvReport.DataError += (s, e) => e.ThrowException = false;
        }

        private void UpdateFilterSummary()
        {
            string staff = cboStaff.Text;
            string customer = cboCustomer.Text;
            string range = $"{dtpFrom.Value:dd/MM/yyyy} → {dtpTo.Value:dd/MM/yyyy}";
            lblFilterSummary.Text = $"Showing: {range}  ·  {staff}  ·  {customer}";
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

        private void LoadCustomerCombo()
        {
            try
            {
                var dt = GetTable("SELECT cusID, cusName FROM tbCustomers ORDER BY cusName");
                var combo = new DataTable();
                combo.Columns.Add("cusID", typeof(object));
                combo.Columns.Add("cusName", typeof(string));
                combo.Rows.Add(DBNull.Value, "(All Customers)");
                foreach (DataRow r in dt.Rows)
                    combo.Rows.Add(r["cusID"], r["cusName"]);

                cboCustomer.DataSource = combo;
                cboCustomer.DisplayMember = "cusName";
                cboCustomer.ValueMember = "cusID";
                cboCustomer.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load customer list:\n" + ex.Message, "Error",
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
            if (cboCustomer.Items.Count > 0) cboCustomer.SelectedIndex = 0;
            SetDefaultDates();
            dgvReport.DataSource = null;
            currentResults = null;
            lblRecordCount.Text = "Records: 0";
            ResetStats();
            UpdateFilterSummary();
        }

        private void ResetStats()
        {
            cardOrders.Value = "0";
            cardCustomers.Value = "0";
            cardItems.Value = "0";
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

                object cusIDVal = cboCustomer.SelectedValue;
                bool customerFilter = !(cusIDVal == DBNull.Value || cusIDVal == null);

                // Subquery adds a per-order line-item count without needing GROUP BY in the outer query.
                string sql = @"
                    SELECT 
                        o.OrID AS [Order ID],
                        o.OrdDate AS [Date],
                        ISNULL(s.FullName, '') AS [Staff],
                        ISNULL(c.cusName, '') AS [Customer],
                        ISNULL((SELECT COUNT(*) FROM tbOrderDetail WHERE OrID = o.OrID), 0) AS [Items],
                        o.Total AS [Total]
                    FROM tbOrders o
                    LEFT JOIN tbStaffs s ON o.stID = s.stID
                    LEFT JOIN tbCustomers c ON o.cusID = c.cusID
                    WHERE o.OrdDate BETWEEN @from AND @to";

                if (staffFilter) sql += " AND o.stID = @stID";
                if (customerFilter) sql += " AND o.cusID = @cusID";
                sql += " ORDER BY o.OrID DESC";

                var dt = GetTable(sql, cmd =>
                {
                    cmd.Parameters.AddWithValue("@from", fromDate);
                    cmd.Parameters.AddWithValue("@to", toDate);
                    if (staffFilter) cmd.Parameters.AddWithValue("@stID", Convert.ToInt32(stIDVal));
                    if (customerFilter) cmd.Parameters.AddWithValue("@cusID", Convert.ToInt32(cusIDVal));
                });

                currentResults = dt;
                dgvReport.DataSource = dt;

                // Column formatting
                if (dgvReport.Columns["Order ID"] != null)
                {
                    dgvReport.Columns["Order ID"].FillWeight = 60;
                    dgvReport.Columns["Order ID"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgvReport.Columns["Order ID"].DefaultCellStyle.Padding = new Padding(0);
                }
                if (dgvReport.Columns["Date"] != null)
                {
                    dgvReport.Columns["Date"].FillWeight = 70;
                    dgvReport.Columns["Date"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    dgvReport.Columns["Date"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                if (dgvReport.Columns["Staff"] != null) dgvReport.Columns["Staff"].FillWeight = 120;
                if (dgvReport.Columns["Customer"] != null) dgvReport.Columns["Customer"].FillWeight = 130;
                if (dgvReport.Columns["Items"] != null)
                {
                    dgvReport.Columns["Items"].FillWeight = 50;
                    dgvReport.Columns["Items"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dgvReport.Columns["Total"] != null)
                {
                    dgvReport.Columns["Total"].FillWeight = 85;
                    dgvReport.Columns["Total"].DefaultCellStyle.Format = "N2";
                    dgvReport.Columns["Total"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                // Stats
                decimal totalValue = 0;
                int totalItems = 0;
                var distinctCustomers = new System.Collections.Generic.HashSet<string>();
                foreach (DataRow r in dt.Rows)
                {
                    totalValue += Convert.ToDecimal(r["Total"]);
                    totalItems += Convert.ToInt32(r["Items"]);
                    string cn = r["Customer"].ToString();
                    if (!string.IsNullOrWhiteSpace(cn)) distinctCustomers.Add(cn);
                }

                cardOrders.Value = dt.Rows.Count.ToString("N0");
                cardCustomers.Value = distinctCustomers.Count.ToString("N0");
                cardItems.Value = totalItems.ToString("N0");
                cardValue.Value = "$" + totalValue.ToString("N0");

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

            int[] colW = { 80, 90, 150, 180, 60, 100 };
            int[] colX = new int[colW.Length];
            colX[0] = (int)x;
            for (int i = 1; i < colW.Length; i++)
                colX[i] = colX[i - 1] + colW[i - 1];

            using (var titleFont = new Font("Segoe UI", 14, FontStyle.Bold))
            using (var bold = new Font("Arial", 9, FontStyle.Bold))
            using (var norm = new Font("Arial", 9))
            {
                g.DrawString("Order Report", titleFont, Brushes.Black, 300, y);
                y += 30;
                g.DrawString($"{dtpFrom.Value:dd/MM/yyyy}  →  {dtpTo.Value:dd/MM/yyyy}   ·   {cboStaff.Text}   ·   {cboCustomer.Text}",
                    norm, Brushes.Gray, 40, y);
                y += 20;
                g.DrawLine(Pens.Black, x, y, 780, y); y += 8;

                string[] headers = { "Order ID", "Date", "Staff", "Customer", "Items", "Total" };
                for (int i = 0; i < headers.Length; i++)
                    g.DrawString(headers[i], bold, Brushes.Black, colX[i], y);
                y += lh;
                g.DrawLine(Pens.Gray, x, y, 780, y); y += 6;

                int rowsPerPage = (int)((e.MarginBounds.Bottom - y) / lh);
                int end = Math.Min(_printRow + rowsPerPage, currentResults.Rows.Count);

                for (int i = _printRow; i < end; i++)
                {
                    var row = currentResults.Rows[i];
                    g.DrawString(row["Order ID"].ToString(), norm, Brushes.Black, colX[0], y);
                    g.DrawString(Convert.ToDateTime(row["Date"]).ToString("dd/MM/yyyy"), norm, Brushes.Black, colX[1], y);
                    g.DrawString(row["Staff"].ToString(), norm, Brushes.Black, colX[2], y);
                    g.DrawString(row["Customer"].ToString(), norm, Brushes.Black, colX[3], y);
                    g.DrawString(row["Items"].ToString(), norm, Brushes.Black, colX[4], y);
                    g.DrawString(Convert.ToDecimal(row["Total"]).ToString("N2"), norm, Brushes.Black, colX[5], y);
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
                sfd.FileName = $"OrderReport_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("OrderID,Date,Staff,Customer,Items,Total");
                    foreach (DataRow r in currentResults.Rows)
                    {
                        sb.AppendLine(
                            $"{r["Order ID"]}," +
                            $"{Convert.ToDateTime(r["Date"]):yyyy-MM-dd}," +
                            $"\"{r["Staff"]}\"," +
                            $"\"{r["Customer"]}\"," +
                            $"{r["Items"]}," +
                            $"{r["Total"]}");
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