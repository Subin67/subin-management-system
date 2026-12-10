// OrderDetailForm.cs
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
    public partial class OrderDetailForm : Form, IEmbeddableView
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
        private readonly string logFilePath = "orderdetail_error_log.txt";
        private bool isLoadingData;
        private int currentOrderID = 0;
        private int selectedProCode = 0;

        // Stats

        public event Action RequestClose;

        // ═══════════════════════════════════════════════════════════════
        //  CONSTRUCTOR
        // ═══════════════════════════════════════════════════════════════
        public OrderDetailForm(int orderID = 0)
        {
            InitializeComponent();
            LayoutHeaderRow();

            connStr =
    ConfigurationManager.ConnectionStrings["OOADConnection"]?.ConnectionString
    ?? @"Server=localhost\SQLEXPRESS;Database=M1DB2026;Integrated Security=True;";

            currentOrderID = orderID;

            SetupEvents();
            LoadOrderCombo();
            LoadProductCombo();
            LoadOrderDetails();
            UpdateStatistics();
            ApplyRoleState();
            ClearEntry();
        }

        public void RefreshView()
        {
            LoadOrderCombo();
            LoadProductCombo();
            LoadOrderDetails();
            UpdateStatistics();
        }

        // ─────────────────────────────────────────────
        //  Layout handlers (hooked up in OrderDetailForm.Designer.cs)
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
            btnRemoveLine.Location = new Point(Math.Max(0, totalRow.Width - btnRemoveLine.Width), 3);
            txtTotalAmount.Location = new Point(Math.Max(0, btnRemoveLine.Left - txtTotalAmount.Width - 12), 9);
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
            cboOrder.SelectedIndexChanged += CboOrder_SelectedIndexChanged;
            cboProduct.SelectedIndexChanged += CboProduct_SelectedIndexChanged;
            cboProduct.Leave += CboProduct_Leave;

            txtQty.TextChanged += (s, e) => RecalcAmount();
            txtPrice.TextChanged += (s, e) => RecalcAmount();

            btnAddLine.Click += BtnAddLine_Click;
            btnClearEntry.Click += (s, e) => ClearEntry();
            btnRemoveLine.Click += BtnRemoveLine_Click;
            btnRefresh.Click += (s, e) => { LoadOrderDetails(); UpdateStatistics(); };
            btnPrint.Click += BtnPrint_Click;
            btnSearch.Click += (s, e) => LoadOrderDetails(txtSearch.Text.Trim());

            btnClose.Click += (s, e) =>
            {
                // If we're a modal dialog (TopLevel == true), just Close.
                // If we're embedded inside MainForm, raise RequestClose.
                if (TopLevel) { DialogResult = DialogResult.OK; Close(); }
                else RequestClose?.Invoke();
            };

            txtSearch.KeyPress += (s, e) =>
            {
                if (e.KeyChar == (char)Keys.Enter) { e.Handled = true; LoadOrderDetails(txtSearch.Text.Trim()); }
            };

            dgvDetails.DataError += (s, e) => e.ThrowException = false;
            dgvDetails.SelectionChanged += (s, e) => UpdateRemoveButtonState();
        }

        private void CboOrder_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoadingData) return;
            var drv = cboOrder.SelectedItem as DataRowView;
            if (drv == null) return;

            currentOrderID = Convert.ToInt32(drv.Row["OrID"]);
            string date = drv.Row["DateText"].ToString();
            string customer = drv.Row["cusName"].ToString();
            string staff = drv.Row["FullName"].ToString();

            lblOrderInfo.Text = $"{date}  ·  {customer}  ·  {staff}";

            LoadOrderDetails();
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
            txtPrice.Text = Convert.ToDecimal(row["UPIS"]).ToString("N2");

            int stock = Convert.ToInt32(row["Qty"]);
            if (stock <= 0)
                lblProductHint.Text = $"⚠ OUT OF STOCK  ·  Unit price: ${Convert.ToDecimal(row["UPIS"]):N2}  ·  Code #{selectedProCode}";
            else
                lblProductHint.Text = $"In stock: {stock}  ·  Unit price: ${Convert.ToDecimal(row["UPIS"]):N2}  ·  Code #{selectedProCode}";

            txtQty.Focus();
        }

        private void CboProduct_Leave(object sender, EventArgs e)
        {
            var drv = cboProduct.SelectedItem as DataRowView;
            if (drv == null)
            {
                selectedProCode = 0;
                lblProductHint.Text = "Pick a product — price fills automatically";
            }
        }

        private void RecalcAmount()
        {
            if (isLoadingData) return;
            txtAmount.Text =
                decimal.TryParse(txtQty.Text, out decimal q) &&
                decimal.TryParse(txtPrice.Text, out decimal p) && q > 0 && p > 0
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

        private object ExecuteScalar(string sql, Action<SqlCommand> p = null)
        {
            using (var con = GetConn())
            using (var cmd = new SqlCommand(sql, con))
            {
                p?.Invoke(cmd);
                con.Open();
                return cmd.ExecuteScalar();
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

        private void ShowError(Exception ex) =>
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        private void WriteAudit(string action, string orderID, string detail = "")
        {
            try
            {
                RunNonQuery(@"INSERT INTO tbAuditLog (ActionTime,UserID,UserName,Action,ImID,Detail)
                              VALUES(@t,@uid,@uname,@action,@orderID,@detail)",
                    cmd =>
                    {
                        cmd.Parameters.AddWithValue("@t", DateTime.Now);
                        cmd.Parameters.AddWithValue("@uid", Session.CurrentUserID);
                        cmd.Parameters.AddWithValue("@uname", Session.CurrentUserName);
                        cmd.Parameters.AddWithValue("@action", action);
                        cmd.Parameters.AddWithValue("@orderID", orderID ?? "");
                        cmd.Parameters.AddWithValue("@detail", detail ?? "");
                    });
            }
            catch { }
        }

        // ─────────────────────────────────────────────
        //  Loaders
        // ─────────────────────────────────────────────
        private void LoadOrderCombo()
        {
            try
            {
                isLoadingData = true;

                var dt = GetTable(@"
                    SELECT o.OrID,
                           CONVERT(varchar, o.OrdDate, 103) AS DateText,
                           o.cusName,
                           o.FullName,
                           o.Total,
                           '#' + CAST(o.OrID AS VARCHAR) + '   ' +
                             CONVERT(varchar, o.OrdDate, 103) + '   ' +
                             o.cusName AS Display
                    FROM tbOrders o
                    ORDER BY o.OrID DESC");

                cboOrder.DataSource = dt;
                cboOrder.DisplayMember = "Display";
                cboOrder.ValueMember = "OrID";

                if (currentOrderID > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        if (Convert.ToInt32(dt.Rows[i]["OrID"]) == currentOrderID)
                        {
                            cboOrder.SelectedIndex = i;
                            break;
                        }
                    }
                }
                else if (dt.Rows.Count > 0)
                {
                    cboOrder.SelectedIndex = 0;
                }
                else
                {
                    lblOrderInfo.Text = "No orders yet — create one in the Orders module first.";
                }
            }
            catch (Exception ex) { LogError(ex, "LoadOrderCombo"); ShowError(ex); }
            finally { isLoadingData = false; }
        }

        private void LoadProductCombo()
        {
            try
            {
                var dt = GetTable("SELECT ProCode, ProName, UPIS, Qty FROM tbProducts ORDER BY ProName");
                cboProduct.DataSource = dt;
                cboProduct.DisplayMember = "ProName";
                cboProduct.ValueMember = "ProCode";
                cboProduct.SelectedIndex = -1;
            }
            catch (Exception ex) { LogError(ex, "LoadProductCombo"); }
        }

        private void LoadOrderDetails(string search = "")
        {
            try
            {
                isLoadingData = true;

                string sql;
                if (currentOrderID > 0)
                {
                    sql = @"
                        SELECT od.OrID AS [Order ID],
                               od.ProCode AS [Product Code],
                               od.ProName AS [Product Name],
                               od.Qty AS [Qty],
                               od.Price AS [Unit Price],
                               od.Amount AS [Amount]
                        FROM tbOrderDetail od
                        WHERE od.OrID = @id
                          AND (@s = '' OR CAST(od.ProCode AS VARCHAR) LIKE '%'+@s+'%' OR od.ProName LIKE '%'+@s+'%')
                        ORDER BY od.ProCode";
                }
                else
                {
                    sql = @"
                        SELECT od.OrID AS [Order ID],
                               od.ProCode AS [Product Code],
                               od.ProName AS [Product Name],
                               od.Qty AS [Qty],
                               od.Price AS [Unit Price],
                               od.Amount AS [Amount]
                        FROM tbOrderDetail od
                        WHERE (@s = '' OR CAST(od.ProCode AS VARCHAR) LIKE '%'+@s+'%' OR od.ProName LIKE '%'+@s+'%')
                        ORDER BY od.OrID DESC, od.ProCode";
                }

                var dt = GetTable(sql, cmd =>
                {
                    if (currentOrderID > 0) cmd.Parameters.AddWithValue("@id", currentOrderID);
                    cmd.Parameters.AddWithValue("@s", search ?? "");
                });

                dgvDetails.DataSource = dt;

                if (dgvDetails.Columns["Order ID"] != null)
                {
                    dgvDetails.Columns["Order ID"].FillWeight = 55;
                    dgvDetails.Columns["Order ID"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgvDetails.Columns["Order ID"].DefaultCellStyle.Padding = new Padding(0);
                }
                if (dgvDetails.Columns["Product Code"] != null) dgvDetails.Columns["Product Code"].FillWeight = 60;
                if (dgvDetails.Columns["Product Name"] != null) dgvDetails.Columns["Product Name"].FillWeight = 150;
                if (dgvDetails.Columns["Qty"] != null)
                {
                    dgvDetails.Columns["Qty"].FillWeight = 55;
                    dgvDetails.Columns["Qty"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dgvDetails.Columns["Unit Price"] != null)
                {
                    dgvDetails.Columns["Unit Price"].FillWeight = 80;
                    dgvDetails.Columns["Unit Price"].DefaultCellStyle.Format = "N2";
                    dgvDetails.Columns["Unit Price"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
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

                lblDetailList.Text = "Order lines  (" + dt.Rows.Count + ")";
                lblUpdated.Text = "Updated " + DateTime.Now.ToString("hh:mm tt");
                LayoutHeaderRow();
            }
            catch (Exception ex) { LogError(ex, "LoadOrderDetails"); ShowError(ex); }
            finally { isLoadingData = false; }
        }

        private void UpdateStatistics()
        {
            try
            {
                string where = currentOrderID > 0 ? "WHERE OrID = @id" : "";
                var dt = GetTable($@"
                    SELECT 
                        COUNT(*) AS Lines,
                        COUNT(DISTINCT ProCode) AS Products,
                        ISNULL(SUM(Qty), 0) AS TotalQty,
                        ISNULL(SUM(Amount), 0) AS TotalValue
                    FROM tbOrderDetail
                    {where}",
                    cmd => { if (currentOrderID > 0) cmd.Parameters.AddWithValue("@id", currentOrderID); });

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
            btnAddLine.Enabled = canEdit && currentOrderID > 0;
            btnClearEntry.Enabled = canEdit && currentOrderID > 0;
            UpdateRemoveButtonState();
        }

        private void UpdateRemoveButtonState()
        {
            bool canEdit = Session.CurrentRole == "Admin" || Session.CurrentRole == "Manager";
            btnRemoveLine.Enabled = canEdit && currentOrderID > 0 && dgvDetails.SelectedRows.Count > 0;
        }

        private void ClearEntry()
        {
            cboProduct.SelectedIndex = -1;
            selectedProCode = 0;
            txtQty.Text = "1";
            txtPrice.Text = "";
            txtAmount.Text = "";
            lblProductHint.Text = "Pick a product — price fills automatically";
            if (btnAddLine.Enabled) cboProduct.Focus();
        }

        // ═══════════════════════════════════════════════════════════════
        //  ADD LINE — decrements stock
        // ═══════════════════════════════════════════════════════════════
        private void BtnAddLine_Click(object sender, EventArgs e)
        {
            if (currentOrderID <= 0)
            {
                MessageBox.Show("Pick an order first.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateEntry(out int qty, out decimal price)) return;

            try
            {
                // Duplicate check
                var dup = GetTable("SELECT COUNT(*) FROM tbOrderDetail WHERE OrID=@id AND ProCode=@c",
                    cmd => { cmd.Parameters.AddWithValue("@id", currentOrderID); cmd.Parameters.AddWithValue("@c", selectedProCode); });
                if (Convert.ToInt32(dup.Rows[0][0]) > 0)
                {
                    MessageBox.Show("This product is already in this order. Remove the existing line first if you want to change the quantity.",
                        "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Stock check
                var stockRow = GetTable("SELECT Qty FROM tbProducts WHERE ProCode=@c",
                    cmd => cmd.Parameters.AddWithValue("@c", selectedProCode));
                if (stockRow.Rows.Count == 0)
                {
                    MessageBox.Show("Product not found.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                int available = Convert.ToInt32(stockRow.Rows[0]["Qty"]);
                if (available < qty)
                {
                    MessageBox.Show(
                        $"Not enough stock.\n\nAvailable: {available}\nRequested: {qty}\n\n" +
                        "Import more of this product before selling.",
                        "Insufficient stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtQty.Focus();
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
                        // 1. Insert order line
                        using (var cmd = new SqlCommand(
                            @"INSERT INTO tbOrderDetail (OrID, ProCode, ProName, Qty, Price, Amount)
                              VALUES (@id, @c, @n, @q, @p, @a)", con, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", currentOrderID);
                            cmd.Parameters.AddWithValue("@c", codeStr);
                            cmd.Parameters.AddWithValue("@n", nameStr);
                            cmd.Parameters.AddWithValue("@q", qty);
                            cmd.Parameters.AddWithValue("@p", price);
                            cmd.Parameters.AddWithValue("@a", amount);
                            cmd.ExecuteNonQuery();
                        }

                        // 2. DECREMENT product stock (the fix)
                        using (var cmd = new SqlCommand(
                            @"UPDATE tbProducts SET Qty = ISNULL(Qty, 0) - @q WHERE ProCode = @c", con, tx))
                        {
                            cmd.Parameters.AddWithValue("@q", qty);
                            cmd.Parameters.AddWithValue("@c", codeStr);
                            cmd.ExecuteNonQuery();
                        }

                        // 3. Recalc order total
                        using (var cmd = new SqlCommand(
                            @"UPDATE tbOrders
                              SET Total = (SELECT ISNULL(SUM(Amount),0) FROM tbOrderDetail WHERE OrID=@id)
                              WHERE OrID=@id", con, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", currentOrderID);
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                }

                WriteAudit("ADD_ORDER_DETAIL", currentOrderID.ToString(), $"Product {nameStr} × {qty}");
                LoadOrderDetails();
                LoadProductCombo();
                UpdateStatistics();
                ClearEntry();
            }
            catch (Exception ex) { LogError(ex, "Add order detail"); ShowError(ex); }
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
            if (!decimal.TryParse(txtPrice.Text, out price) || price <= 0)
            {
                MessageBox.Show("Price must be greater than 0.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                return false;
            }
            return true;
        }

        // ═══════════════════════════════════════════════════════════════
        //  REMOVE LINE — reverses stock
        // ═══════════════════════════════════════════════════════════════
        private void BtnRemoveLine_Click(object sender, EventArgs e)
        {
            if (currentOrderID <= 0) return;
            if (dgvDetails.SelectedRows.Count == 0) return;

            if (Session.CurrentRole != "Admin" && Session.CurrentRole != "Manager")
            {
                MessageBox.Show("Only Admin or Manager can remove order lines.", "Permission Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            var cell = dgvDetails.SelectedRows[0];
            string codeStr = cell.Cells["Product Code"]?.Value?.ToString() ?? "";
            string nameStr = cell.Cells["Product Name"]?.Value?.ToString() ?? "";
            decimal qty = Convert.ToDecimal(cell.Cells["Qty"]?.Value ?? 0m);
            if (string.IsNullOrEmpty(codeStr)) return;

            if (MessageBox.Show(
                $"Remove '{nameStr}' × {qty} from this order?\n\nStock will be restored.",
                "Confirm Remove", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (var con = GetConn())
                {
                    con.Open();
                    using (var tx = con.BeginTransaction())
                    {
                        // 1. Delete the line
                        using (var cmd = new SqlCommand(
                            "DELETE FROM tbOrderDetail WHERE OrID=@id AND ProCode=@c", con, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", currentOrderID);
                            cmd.Parameters.AddWithValue("@c", codeStr);
                            cmd.ExecuteNonQuery();
                        }

                        // 2. REVERSE stock
                        using (var cmd = new SqlCommand(
                            @"UPDATE tbProducts SET Qty = ISNULL(Qty, 0) + @q WHERE ProCode = @c", con, tx))
                        {
                            cmd.Parameters.AddWithValue("@q", qty);
                            cmd.Parameters.AddWithValue("@c", codeStr);
                            cmd.ExecuteNonQuery();
                        }

                        // 3. Recalc total
                        using (var cmd = new SqlCommand(
                            @"UPDATE tbOrders
                              SET Total = (SELECT ISNULL(SUM(Amount),0) FROM tbOrderDetail WHERE OrID=@id)
                              WHERE OrID=@id", con, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", currentOrderID);
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                }

                WriteAudit("REMOVE_ORDER_DETAIL", currentOrderID.ToString(), $"Removed {nameStr} × {qty}");
                LoadOrderDetails();
                LoadProductCombo();
                UpdateStatistics();
            }
            catch (Exception ex) { LogError(ex, "Remove order detail"); ShowError(ex); }
        }

        // ═══════════════════════════════════════════════════════════════
        //  PRINT
        // ═══════════════════════════════════════════════════════════════
        private void BtnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable printData;

                if (currentOrderID > 0)
                {
                    printData = GetTable(@"
                        SELECT OrID AS ImID, ProCode, ProName, Qty, Price, Amount
                        FROM tbOrderDetail WHERE OrID=@id ORDER BY ProCode",
                        cmd => cmd.Parameters.AddWithValue("@id", currentOrderID));
                }
                else
                {
                    printData = GetTable(@"
                        SELECT OrID AS ImID, ProCode, ProName, Qty, Price, Amount
                        FROM tbOrderDetail ORDER BY OrID DESC, ProCode");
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
                            string heading = currentOrderID > 0
                                ? $"ORDER DETAILS  ·  Order #{currentOrderID}"
                                : "ALL ORDER DETAILS";
                            g.DrawString(heading, title, Brushes.Black, x, y); y += 30;
                            g.DrawLine(Pens.Black, x, y, 750, y); y += 15;

                            g.DrawString("OrID", bold, Brushes.Black, x, y);
                            g.DrawString("Code", bold, Brushes.Black, 80, y);
                            g.DrawString("Product", bold, Brushes.Black, 160, y);
                            g.DrawString("Qty", bold, Brushes.Black, 350, y);
                            g.DrawString("Price", bold, Brushes.Black, 450, y);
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

                WriteAudit("PRINT", currentOrderID.ToString(), "Printed order details");
            }
            catch (Exception ex) { LogError(ex, "Print"); ShowError(ex); }
        }

    }
}