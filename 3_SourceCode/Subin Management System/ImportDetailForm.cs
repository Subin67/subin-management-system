// ImportDetailForm.cs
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
    public partial class ImportDetailForm : Form, IEmbeddableView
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
        private readonly string logFilePath = "importdetail_error_log.txt";
        private bool isLoadingData;
        private int currentImID = 0;      // 0 = all imports
        private int selectedProCode = 0;

        // Stats

        public event Action RequestClose;

        // ═══════════════════════════════════════════════════════════════
        //  CONSTRUCTOR
        // ═══════════════════════════════════════════════════════════════
        public ImportDetailForm(int imID = 0)
        {
            InitializeComponent();
            LayoutHeaderRow();

            connStr =
    ConfigurationManager.ConnectionStrings["OOADConnection"]?.ConnectionString
    ?? @"Server=localhost\SQLEXPRESS;Database=M1DB2026;Integrated Security=True;";

            currentImID = imID;

            SetupEvents();
            LoadImportCombo();
            LoadProductCombo();
            LoadImportDetails();
            UpdateStatistics();
            ApplyRoleState();
            ClearEntry();
        }

        public void RefreshView()
        {
            LoadImportCombo();
            LoadProductCombo();
            LoadImportDetails();
            UpdateStatistics();
        }

        // ─────────────────────────────────────────────
        //  Layout handlers (hooked up in ImportDetailForm.Designer.cs)
        // ─────────────────────────────────────────────
        private void headerRow_Resize(object sender, EventArgs e)
        {
            LayoutHeaderRow();
        }

        private void listHeader_Resize(object sender, EventArgs e)
        {
            lblDetailList.Location = new Point(0, 12);
            btnSearch.Location = new Point(Math.Max(0, listHeader.Width - btnSearch.Width), 4);
            int sw = Math.Max(120, Math.Min(220, listHeader.Width - lblDetailList.Width - btnSearch.Width - 40));
            searchHost.SetBounds(btnSearch.Left - sw - 10, 4, sw, 38);
            searchHost.Visible = listHeader.Width >= 380;
        }

        private void flow_SizeChanged(object sender, EventArgs e)
        {
            // Grow the card when the buttons wrap onto more rows than expected.
            int needed = flow.PreferredSize.Height + 18 + 18 + 30;
            if (actionsCard.Height < needed) actionsCard.Height = needed;
        }

        private void totalRow_Resize(object sender, EventArgs e)
        {
            txtTotalAmount.Location = new Point(Math.Max(0, totalRow.Width - txtTotalAmount.Width), 9);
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
            cboImport.SelectedIndexChanged += CboImport_SelectedIndexChanged;
            cboProduct.SelectedIndexChanged += CboProduct_SelectedIndexChanged;
            cboProduct.Leave += CboProduct_Leave;

            txtQty.TextChanged += (s, e) => RecalcAmount();
            txtSupplierPrice.TextChanged += (s, e) => RecalcAmount();

            btnAddLine.Click += BtnAddLine_Click;
            btnClearEntry.Click += (s, e) => ClearEntry();
            btnRefresh.Click += (s, e) => { LoadImportDetails(); UpdateStatistics(); };
            btnPrint.Click += BtnPrint_Click;
            btnSearch.Click += (s, e) => LoadImportDetails(txtSearch.Text.Trim());

            txtSearch.KeyPress += (s, e) =>
            {
                if (e.KeyChar == (char)Keys.Enter) { e.Handled = true; LoadImportDetails(txtSearch.Text.Trim()); }
            };

            dgvDetails.DataError += (s, e) => e.ThrowException = false;
        }

        private void CboImport_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoadingData) return;
            var drv = cboImport.SelectedItem as DataRowView;
            if (drv == null) return;

            currentImID = Convert.ToInt32(drv.Row["ImID"]);
            string status = drv.Row["Status"].ToString();
            string staff = drv.Row["FullName"].ToString();
            string supplier = drv.Row["Supplier"].ToString();
            string date = drv.Row["DateText"].ToString();

            lblImportInfo.Text = $"Status: {status}  ·  {date}  ·  {staff}  ·  {supplier}";

            LoadImportDetails();
            UpdateStatistics();
            ApplyRoleState();
        }

        private void CboProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoadingData) return;
            var drv = cboProduct.SelectedItem as DataRowView;
            if (drv == null) return;

            var row = drv.Row;
            selectedProCode = Convert.ToInt32(row["ProCode"]);

            decimal sup = Convert.ToDecimal(row["SUP"]);
            decimal upis = Convert.ToDecimal(row["UPIS"]);

            // Use supplier price (what we pay), not the selling price
            txtSupplierPrice.Text = sup.ToString("N2");

            int stock = Convert.ToInt32(row["Qty"]);
            lblProductHint.Text =
                $"In stock: {stock}  ·  Cost: ${sup:N2}  ·  Sells for: ${upis:N2}  ·  Code #{selectedProCode}";

            txtQty.Focus();
        }

        private void CboProduct_Leave(object sender, EventArgs e)
        {
            var drv = cboProduct.SelectedItem as DataRowView;
            if (drv == null)
            {
                selectedProCode = 0;
                lblProductHint.Text = "Pick a product — supplier price fills automatically";
            }
        }

        private void RecalcAmount()
        {
            if (isLoadingData) return;
            txtAmount.Text =
                decimal.TryParse(txtQty.Text, out decimal q) &&
                decimal.TryParse(txtSupplierPrice.Text, out decimal p) && q > 0 && p > 0
                ? (q * p).ToString("N2")
                : "";
        }

        // ─────────────────────────────────────────────
        //  DB helpers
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

        private void RunNonQuery(string sql, Action<SqlCommand> p = null,
                                 SqlConnection con = null, SqlTransaction tx = null)
        {
            bool own = con == null;
            if (own) con = GetConn();
            using (var cmd = new SqlCommand(sql, con))
            {
                if (tx != null) cmd.Transaction = tx;
                p?.Invoke(cmd);
                if (own) con.Open();
                cmd.ExecuteNonQuery();
            }
            if (own) con.Dispose();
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

        private void ShowError(Exception ex) =>
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        private void WriteAudit(string action, string imID, string detail = "")
        {
            try
            {
                RunNonQuery(@"INSERT INTO tbAuditLog (ActionTime,UserID,UserName,Action,ImID,Detail)
                              VALUES(@t,@uid,@uname,@action,@imID,@detail)",
                    cmd =>
                    {
                        cmd.Parameters.AddWithValue("@t", DateTime.Now);
                        cmd.Parameters.AddWithValue("@uid", Session.CurrentUserID);
                        cmd.Parameters.AddWithValue("@uname", Session.CurrentUserName);
                        cmd.Parameters.AddWithValue("@action", action);
                        cmd.Parameters.AddWithValue("@imID", imID ?? "");
                        cmd.Parameters.AddWithValue("@detail", detail ?? "");
                    });
            }
            catch { }
        }

        // ─────────────────────────────────────────────
        //  Loaders
        // ─────────────────────────────────────────────
        private void LoadImportCombo()
        {
            try
            {
                isLoadingData = true;

                var dt = GetTable(@"
                    SELECT ImID,
                           CONVERT(varchar, ImpDate, 103) AS DateText,
                           FullName, Supplier, Status,
                           '#' + CAST(ImID AS VARCHAR) + '   ' + CONVERT(varchar, ImpDate, 103)
                             + '   ' + FullName + '   ' + Supplier AS Display
                    FROM tbImports
                    ORDER BY ImID DESC");

                cboImport.DataSource = dt;
                cboImport.DisplayMember = "Display";
                cboImport.ValueMember = "ImID";

                // Pre-select if constructed with a specific imID
                if (currentImID > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        if (Convert.ToInt32(dt.Rows[i]["ImID"]) == currentImID)
                        {
                            cboImport.SelectedIndex = i;
                            break;
                        }
                    }
                }
                else if (dt.Rows.Count > 0)
                {
                    cboImport.SelectedIndex = 0;
                }
                else
                {
                    lblImportInfo.Text = "No imports yet — create one in the Imports module first.";
                }
            }
            catch (Exception ex) { LogError(ex, "LoadImportCombo"); ShowError(ex); }
            finally { isLoadingData = false; }
        }

        private void LoadProductCombo()
        {
            try
            {
                // Include SUP (supplier price) so we can auto-fill it
                var dt = GetTable("SELECT ProCode, ProName, UPIS, SUP, Qty FROM tbProducts ORDER BY ProName");
                cboProduct.DataSource = dt;
                cboProduct.DisplayMember = "ProName";
                cboProduct.ValueMember = "ProCode";
                cboProduct.SelectedIndex = -1;
            }
            catch (Exception ex) { LogError(ex, "LoadProductCombo"); }
        }

        private void LoadImportDetails(string search = "")
        {
            try
            {
                isLoadingData = true;

                string sql;
                if (currentImID > 0)
                {
                    sql = @"
                        SELECT ImID AS [Import ID],
                               ProCode AS [Product Code],
                               ProName AS [Product Name],
                               Qty AS [Qty],
                               Price AS [Cost],
                               Amount AS [Amount]
                        FROM tbImportdetail
                        WHERE ImID = @id
                          AND (@s = '' OR CAST(ProCode AS VARCHAR) LIKE '%'+@s+'%' OR ProName LIKE '%'+@s+'%')
                        ORDER BY ProCode";
                }
                else
                {
                    sql = @"
                        SELECT ImID AS [Import ID],
                               ProCode AS [Product Code],
                               ProName AS [Product Name],
                               Qty AS [Qty],
                               Price AS [Cost],
                               Amount AS [Amount]
                        FROM tbImportdetail
                        WHERE (@s = '' OR CAST(ProCode AS VARCHAR) LIKE '%'+@s+'%' OR ProName LIKE '%'+@s+'%')
                        ORDER BY ImID DESC, ProCode";
                }

                var dt = GetTable(sql, cmd =>
                {
                    if (currentImID > 0) cmd.Parameters.AddWithValue("@id", currentImID);
                    cmd.Parameters.AddWithValue("@s", search ?? "");
                });

                dgvDetails.DataSource = dt;

                if (dgvDetails.Columns["Import ID"] != null)
                {
                    dgvDetails.Columns["Import ID"].FillWeight = 55;
                    dgvDetails.Columns["Import ID"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgvDetails.Columns["Import ID"].DefaultCellStyle.Padding = new Padding(0);
                }
                if (dgvDetails.Columns["Product Code"] != null) dgvDetails.Columns["Product Code"].FillWeight = 60;
                if (dgvDetails.Columns["Product Name"] != null) dgvDetails.Columns["Product Name"].FillWeight = 150;
                if (dgvDetails.Columns["Qty"] != null)
                {
                    dgvDetails.Columns["Qty"].FillWeight = 55;
                    dgvDetails.Columns["Qty"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dgvDetails.Columns["Cost"] != null)
                {
                    dgvDetails.Columns["Cost"].FillWeight = 80;
                    dgvDetails.Columns["Cost"].DefaultCellStyle.Format = "N2";
                    dgvDetails.Columns["Cost"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dgvDetails.Columns["Amount"] != null)
                {
                    dgvDetails.Columns["Amount"].FillWeight = 90;
                    dgvDetails.Columns["Amount"].DefaultCellStyle.Format = "N2";
                    dgvDetails.Columns["Amount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                decimal total = 0;
                foreach (DataRow row in dt.Rows)
                    if (row["Amount"] != DBNull.Value) total += Convert.ToDecimal(row["Amount"]);
                txtTotalAmount.Text = total.ToString("N2");

                lblDetailList.Text = "Import lines  (" + dt.Rows.Count + ")";
                lblUpdated.Text = "Updated " + DateTime.Now.ToString("hh:mm tt");
                LayoutHeaderRow();
            }
            catch (Exception ex) { LogError(ex, "LoadImportDetails"); ShowError(ex); }
            finally { isLoadingData = false; }
        }

        private void UpdateStatistics()
        {
            try
            {
                string where = currentImID > 0 ? "WHERE ImID = @id" : "";
                var dt = GetTable($@"
                    SELECT 
                        COUNT(*) AS Lines,
                        COUNT(DISTINCT ProCode) AS Products,
                        ISNULL(SUM(Qty), 0) AS TotalQty,
                        ISNULL(SUM(Amount), 0) AS TotalValue
                    FROM tbImportdetail
                    {where}",
                    cmd => { if (currentImID > 0) cmd.Parameters.AddWithValue("@id", currentImID); });

                if (dt.Rows.Count > 0)
                {
                    cardLines.Value = Convert.ToInt32(dt.Rows[0]["Lines"]).ToString("N0");
                    cardProducts.Value = Convert.ToInt32(dt.Rows[0]["Products"]).ToString("N0");
                    cardQty.Value = Convert.ToDecimal(dt.Rows[0]["TotalQty"]).ToString("N0");
                    cardValue.Value = "$" + Convert.ToDecimal(dt.Rows[0]["TotalValue"]).ToString("N0");
                }
            }
            catch { }
        }

        private void ApplyRoleState()
        {
            bool canEdit = Session.CurrentRole == "Admin" || Session.CurrentRole == "Manager";
            bool isDraft = false;

            if (currentImID > 0)
            {
                try
                {
                    var dt = GetTable("SELECT Status FROM tbImports WHERE ImID = @id",
                        cmd => cmd.Parameters.AddWithValue("@id", currentImID));
                    if (dt.Rows.Count > 0) isDraft = dt.Rows[0]["Status"].ToString() == "Draft";
                }
                catch { }
            }

            btnAddLine.Enabled = canEdit && currentImID > 0 && isDraft;
            btnClearEntry.Enabled = canEdit && currentImID > 0 && isDraft;
        }

        private void ClearEntry()
        {
            cboProduct.SelectedIndex = -1;
            selectedProCode = 0;
            txtQty.Text = "1";
            txtSupplierPrice.Text = "";
            txtAmount.Text = "";
            lblProductHint.Text = "Pick a product — supplier price fills automatically";
            if (btnAddLine.Enabled) cboProduct.Focus();
        }

        // ═══════════════════════════════════════════════════════════════
        //  ADD LINE
        // ═══════════════════════════════════════════════════════════════
        private void BtnAddLine_Click(object sender, EventArgs e)
        {
            if (currentImID <= 0)
            {
                MessageBox.Show("Pick an import first.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateEntry(out int qty, out decimal price)) return;

            try
            {
                // Double-check the import is a Draft before writing
                var st = GetTable("SELECT Status FROM tbImports WHERE ImID=@id",
                    cmd => cmd.Parameters.AddWithValue("@id", currentImID));
                if (st.Rows.Count == 0 || st.Rows[0]["Status"].ToString() != "Draft")
                {
                    MessageBox.Show("This import is not a Draft and cannot be modified.", "Locked",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Duplicate check
                var dup = GetTable("SELECT COUNT(*) FROM tbImportdetail WHERE ImID=@id AND ProCode=@c",
                    cmd => { cmd.Parameters.AddWithValue("@id", currentImID); cmd.Parameters.AddWithValue("@c", selectedProCode); });
                if (Convert.ToInt32(dup.Rows[0][0]) > 0)
                {
                    MessageBox.Show("This product is already in this import.", "Duplicate",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string codeStr = selectedProCode.ToString();
                string nameStr = cboProduct.Text;
                decimal amount = qty * price;

                using (var con = GetConn())
                {
                    con.Open();
                    using (var tx = con.BeginTransaction())
                    {
                        using (var cmd = new SqlCommand(
                            @"INSERT INTO tbImportdetail (ImID, ProCode, ProName, Qty, Price, Amount)
                              VALUES (@id, @c, @n, @q, @p, @a)", con, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", currentImID);
                            cmd.Parameters.AddWithValue("@c", codeStr);
                            cmd.Parameters.AddWithValue("@n", nameStr);
                            cmd.Parameters.AddWithValue("@q", qty);
                            cmd.Parameters.AddWithValue("@p", price);
                            cmd.Parameters.AddWithValue("@a", amount);
                            cmd.ExecuteNonQuery();
                        }

                        // Increase product stock
                        using (var cmd = new SqlCommand(
                            @"UPDATE tbProducts SET Qty = ISNULL(Qty, 0) + @q WHERE ProCode = @c", con, tx))
                        {
                            cmd.Parameters.AddWithValue("@q", qty);
                            cmd.Parameters.AddWithValue("@c", codeStr);
                            cmd.ExecuteNonQuery();
                        }

                        // Recalculate import total
                        using (var cmd = new SqlCommand(
                            @"UPDATE tbImports
                              SET Total = (SELECT ISNULL(SUM(Amount),0) FROM tbImportdetail WHERE ImID=@id)
                              WHERE ImID=@id", con, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", currentImID);
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                }

                WriteAudit("ADD_IMPORT_DETAIL", currentImID.ToString(), $"Product {nameStr} × {qty}");
                LoadImportDetails();
                LoadProductCombo();
                UpdateStatistics();
                ClearEntry();
            }
            catch (Exception ex) { LogError(ex, "Add import detail"); ShowError(ex); }
        }

        private bool ValidateEntry(out int qty, out decimal price)
        {
            qty = 0;
            price = 0;

            if (selectedProCode <= 0)
            {
                MessageBox.Show("Please pick a product from the dropdown.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboProduct.Focus();
                return false;
            }
            if (!int.TryParse(txtQty.Text, out qty) || qty <= 0)
            {
                MessageBox.Show("Quantity must be a whole number greater than 0.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQty.Focus();
                return false;
            }
            if (!decimal.TryParse(txtSupplierPrice.Text, out price) || price <= 0)
            {
                MessageBox.Show("Supplier price must be greater than 0.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSupplierPrice.Focus();
                return false;
            }
            return true;
        }

        // ═══════════════════════════════════════════════════════════════
        //  PRINT
        // ═══════════════════════════════════════════════════════════════
        private void BtnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable printData;

                if (currentImID > 0)
                {
                    printData = GetTable(@"
                        SELECT ImID AS ImID, ProCode, ProName, Qty, Price, Amount
                        FROM tbImportdetail WHERE ImID=@id ORDER BY ProCode",
                        cmd => cmd.Parameters.AddWithValue("@id", currentImID));
                }
                else
                {
                    printData = GetTable(@"
                        SELECT ImID AS ImID, ProCode, ProName, Qty, Price, Amount
                        FROM tbImportdetail ORDER BY ImID DESC, ProCode");
                }

                if (printData.Rows.Count == 0)
                {
                    MessageBox.Show("No data to print.", "Info",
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
                            string heading = currentImID > 0
                                ? $"IMPORT DETAILS  ·  Import #{currentImID}"
                                : "ALL IMPORT DETAILS";
                            g.DrawString(heading, title, Brushes.Black, x, y); y += 30;
                            g.DrawLine(Pens.Black, x, y, 750, y); y += 15;

                            g.DrawString("ImID", bold, Brushes.Black, x, y);
                            g.DrawString("Code", bold, Brushes.Black, 80, y);
                            g.DrawString("Product", bold, Brushes.Black, 160, y);
                            g.DrawString("Qty", bold, Brushes.Black, 350, y);
                            g.DrawString("Cost", bold, Brushes.Black, 450, y);
                            g.DrawString("Amount", bold, Brushes.Black, 560, y);
                            y += lh;
                            g.DrawLine(Pens.Gray, x, y, 750, y); y += 8;

                            int rowsPerPage = (int)((pe.MarginBounds.Height - y + pe.MarginBounds.Top) / lh);
                            int start = pageIndex * rowsPerPage;
                            int end = Math.Min(start + rowsPerPage, printData.Rows.Count);

                            for (int i = start; i < end; i++)
                            {
                                var row = printData.Rows[i];
                                g.DrawString(row["ImID"].ToString(), font, Brushes.Black, x, y);
                                g.DrawString(row["ProCode"].ToString(), font, Brushes.Black, 80, y);
                                g.DrawString(row["ProName"].ToString(), font, Brushes.Black, 160, y);
                                g.DrawString(Convert.ToInt32(row["Qty"]).ToString("N0"), font, Brushes.Black, 350, y);
                                g.DrawString(Convert.ToDecimal(row["Price"]).ToString("N2"), font, Brushes.Black, 450, y);
                                g.DrawString(Convert.ToDecimal(row["Amount"]).ToString("N2"), font, Brushes.Black, 560, y);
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

                WriteAudit("PRINT", currentImID.ToString(), "Printed import details");
            }
            catch (Exception ex) { LogError(ex, "Print"); ShowError(ex); }
        }

    }
}