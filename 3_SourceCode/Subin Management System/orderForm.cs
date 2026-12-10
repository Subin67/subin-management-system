// orderForm.cs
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
    public partial class orderForm : Form, IEmbeddableView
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
        private readonly string logFilePath = "order_error_log.txt";
        private bool isLoadingData;
        private int currentOrderID = 0;

        // ── Embedded OrderDetailForm host ──
        private Panel embedHost;   // created in code so it never covers the form in the designer
        private OrderDetailForm embeddedDetailForm;

        // Stats

        public event Action RequestClose;

        // ═══════════════════════════════════════════════════════════════
        //  CONSTRUCTOR
        // ═══════════════════════════════════════════════════════════════
        public orderForm()
        {
            InitializeComponent();

            // Host for the embedded OrderDetailForm. Built here (not in the designer) because it fills the
            // whole form and would hide the real layout while designing.
            embedHost = new Panel { Dock = DockStyle.Fill, BackColor = ColorBg, Visible = false };
            Controls.Add(embedHost);
            Controls.SetChildIndex(embedHost, 0);
            dtpOrderDate.Value = DateTime.Today;
            LayoutHeaderRow();

            connStr =
    ConfigurationManager.ConnectionStrings["OOADConnection"]?.ConnectionString
    ?? @"Server=localhost\SQLEXPRESS;Database=M1DB2026;Integrated Security=True;";

            SetupEvents();
            LoadDropdowns();
            LoadOrders();
            UpdateStatistics();
            ClearFields();
        }

        public void RefreshView()
        {
            LoadDropdowns();
            LoadOrders();
            UpdateStatistics();
        }

        // ─────────────────────────────────────────────
        //  Layout handlers (hooked up in orderForm.Designer.cs)
        // ─────────────────────────────────────────────
        private void headerRow_Resize(object sender, EventArgs e)
        {
            LayoutHeaderRow();
        }

        private void listHeader_Resize(object sender, EventArgs e)
        {
            lblOrderList.Location = new Point(0, 12);
            btnSearch.Location = new Point(Math.Max(0, listHeader.Width - btnSearch.Width), 4);
            int sw = Math.Max(120, Math.Min(220, listHeader.Width - lblOrderList.Width - btnSearch.Width - 40));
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
            txtTotal.Location = new Point(Math.Max(0, totalRow.Width - txtTotal.Width), 9);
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
            btnSave.Click += BtnSave_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnAddDetail.Click += BtnAddDetail_Click;
            btnPrint.Click += BtnPrint_Click;
            btnClear.Click += (s, e) => ClearFields();
            btnSearch.Click += (s, e) => LoadOrders(txtSearch.Text.Trim());

            txtSearch.TextChanged += (s, e) =>
            {
                if (isLoadingData) return;
                LoadOrders(txtSearch.Text.Trim());
            };
            txtSearch.KeyPress += (s, e) =>
            {
                if (e.KeyChar == (char)Keys.Enter) { e.Handled = true; LoadOrders(txtSearch.Text.Trim()); }
            };

            dgvOrders.SelectionChanged += DgvOrders_SelectionChanged;
            dgvOrders.DataError += (s, e) => e.ThrowException = false;
            dgvOrderDetails.DataError += (s, e) => e.ThrowException = false;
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
        private void LoadDropdowns()
        {
            try
            {
                var customers = GetTable("SELECT cusID, cusName FROM tbCustomers ORDER BY cusName");
                cmbCustomer.DataSource = customers;
                cmbCustomer.DisplayMember = "cusName";
                cmbCustomer.ValueMember = "cusID";
                cmbCustomer.SelectedIndex = -1;

                var staff = GetTable("SELECT stID, FullName FROM tbStaffs ORDER BY FullName");
                cmbStaff.DataSource = staff;
                cmbStaff.DisplayMember = "FullName";
                cmbStaff.ValueMember = "stID";
                cmbStaff.SelectedIndex = -1;
            }
            catch (Exception ex) { LogError(ex, "LoadDropdowns"); }
        }

        private void LoadOrders(string search = "")
        {
            try
            {
                isLoadingData = true;

                string sql = @"
                    SELECT o.OrID AS [Order ID],
                           CONVERT(varchar, o.OrdDate, 103) AS [Date],
                           o.FullName AS [Staff],
                           o.cusName AS [Customer],
                           o.Total AS [Total]
                    FROM tbOrders o
                    WHERE (@s = '' OR CAST(o.OrID AS VARCHAR) LIKE '%' + @s + '%'
                        OR o.FullName LIKE '%' + @s + '%'
                        OR o.cusName  LIKE '%' + @s + '%')
                    ORDER BY o.OrID DESC";

                var dt = GetTable(sql, cmd => cmd.Parameters.AddWithValue("@s", search ?? ""));
                dgvOrders.DataSource = dt;

                if (dgvOrders.Columns["Order ID"] != null)
                {
                    dgvOrders.Columns["Order ID"].FillWeight = 55;
                    dgvOrders.Columns["Order ID"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgvOrders.Columns["Order ID"].DefaultCellStyle.Padding = new Padding(0);
                }
                if (dgvOrders.Columns["Date"] != null) dgvOrders.Columns["Date"].FillWeight = 80;
                if (dgvOrders.Columns["Staff"] != null) dgvOrders.Columns["Staff"].FillWeight = 100;
                if (dgvOrders.Columns["Customer"] != null) dgvOrders.Columns["Customer"].FillWeight = 120;
                if (dgvOrders.Columns["Total"] != null)
                {
                    dgvOrders.Columns["Total"].FillWeight = 90;
                    dgvOrders.Columns["Total"].DefaultCellStyle.Format = "N2";
                    dgvOrders.Columns["Total"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                lblOrderList.Text = "Order list  (" + dt.Rows.Count + ")";
                lblUpdated.Text = "Updated " + DateTime.Now.ToString("hh:mm tt");
                LayoutHeaderRow();
            }
            catch (Exception ex) { LogError(ex, "LoadOrders"); ShowError(ex); }
            finally { isLoadingData = false; }
        }

        private void LoadOrderDetails(int orderID)
        {
            try
            {
                isLoadingData = true;

                string sql = @"
                    SELECT ProCode AS [Code], ProName AS [Product],
                           Qty AS [Qty], Price AS [Unit Price], Amount AS [Amount]
                    FROM tbOrderDetail
                    WHERE OrID = @id
                    ORDER BY ProCode";

                var dt = GetTable(sql, cmd => cmd.Parameters.AddWithValue("@id", orderID));
                dgvOrderDetails.DataSource = dt;

                if (dgvOrderDetails.Columns["Code"] != null) dgvOrderDetails.Columns["Code"].FillWeight = 60;
                if (dgvOrderDetails.Columns["Product"] != null) dgvOrderDetails.Columns["Product"].FillWeight = 150;
                if (dgvOrderDetails.Columns["Qty"] != null)
                {
                    dgvOrderDetails.Columns["Qty"].FillWeight = 55;
                    dgvOrderDetails.Columns["Qty"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dgvOrderDetails.Columns["Unit Price"] != null)
                {
                    dgvOrderDetails.Columns["Unit Price"].FillWeight = 80;
                    dgvOrderDetails.Columns["Unit Price"].DefaultCellStyle.Format = "N2";
                    dgvOrderDetails.Columns["Unit Price"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dgvOrderDetails.Columns["Amount"] != null)
                {
                    dgvOrderDetails.Columns["Amount"].FillWeight = 90;
                    dgvOrderDetails.Columns["Amount"].DefaultCellStyle.Format = "N2";
                    dgvOrderDetails.Columns["Amount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                decimal total = 0;
                foreach (DataRow row in dt.Rows)
                    if (row["Amount"] != DBNull.Value) total += Convert.ToDecimal(row["Amount"]);
                txtTotal.Text = total.ToString("N2");
            }
            catch (Exception ex) { LogError(ex, "LoadOrderDetails"); ShowError(ex); }
            finally { isLoadingData = false; }
        }

        private void CalculateAndUpdateTotal(int orderID)
        {
            try
            {
                object result = ExecuteScalar(
                    "SELECT ISNULL(SUM(Amount), 0) FROM tbOrderDetail WHERE OrID = @id",
                    cmd => cmd.Parameters.AddWithValue("@id", orderID));

                decimal total = result != null && result != DBNull.Value ? Convert.ToDecimal(result) : 0;
                txtTotal.Text = total.ToString("N2");

                RunNonQuery("UPDATE tbOrders SET Total = @t WHERE OrID = @id",
                    cmd =>
                    {
                        cmd.Parameters.AddWithValue("@t", total);
                        cmd.Parameters.AddWithValue("@id", orderID);
                    });
            }
            catch (Exception ex) { LogError(ex, "CalculateAndUpdateTotal"); }
        }

        private void UpdateStatistics()
        {
            try
            {
                var dt = GetTable(@"
                    SELECT 
                        COUNT(*) AS Total,
                        SUM(CASE WHEN CAST(OrdDate AS DATE) = CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END) AS Today,
                        ISNULL(SUM(Total), 0) AS TotalValue,
                        ISNULL(AVG(Total), 0) AS AvgValue
                    FROM tbOrders");

                if (dt.Rows.Count > 0)
                {
                    cardTotal.Value = Convert.ToInt32(dt.Rows[0]["Total"]).ToString("N0");
                    cardToday.Value = Convert.ToInt32(dt.Rows[0]["Today"]).ToString("N0");
                    cardValue.Value = "$" + Convert.ToDecimal(dt.Rows[0]["TotalValue"]).ToString("N0");
                    cardAvg.Value = "$" + Convert.ToDecimal(dt.Rows[0]["AvgValue"]).ToString("N2");
                }
            }
            catch { }
        }

        // ═══════════════════════════════════════════════════════════════
        //  CRUD
        // ═══════════════════════════════════════════════════════════════
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateHeader()) return;

            if (MessageBox.Show("Create new order?", "Confirm Create",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                object result = ExecuteScalar(@"
                    INSERT INTO tbOrders (OrdDate, stID, FullName, cusID, cusName, Total)
                    VALUES (@OrdDate, @stID, @FullName, @cusID, @cusName, 0);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    cmd =>
                    {
                        cmd.Parameters.AddWithValue("@OrdDate", dtpOrderDate.Value.Date);
                        cmd.Parameters.AddWithValue("@stID", Convert.ToInt32(cmbStaff.SelectedValue));
                        cmd.Parameters.AddWithValue("@FullName", cmbStaff.Text);
                        cmd.Parameters.AddWithValue("@cusID", Convert.ToInt32(cmbCustomer.SelectedValue));
                        cmd.Parameters.AddWithValue("@cusName", cmbCustomer.Text);
                    });

                if (result == null || result == DBNull.Value)
                {
                    MessageBox.Show("Order could not be created.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                currentOrderID = Convert.ToInt32(result);
                txtOrderID.Text = currentOrderID.ToString();

                WriteAudit("CREATE_ORDER", currentOrderID.ToString(), $"Customer: {cmbCustomer.Text}");
                MessageBox.Show($"Order created.\n\nOrder ID: {currentOrderID}", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadOrders();
                UpdateStatistics();
                ApplyButtonState();

                // Prompt to add items right away
                if (MessageBox.Show("Add items to this order now?", "Next step",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    OpenEmbeddedOrderDetail();
            }
            catch (Exception ex) { LogError(ex, "Create order"); ShowError(ex); }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (currentOrderID == 0)
            {
                MessageBox.Show("Select an order to update.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateHeader()) return;

            if (MessageBox.Show("Update this order header?", "Confirm Update",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                RunNonQuery(@"UPDATE tbOrders
                              SET OrdDate = @d, stID = @st, FullName = @fn,
                                  cusID = @cid, cusName = @cn
                              WHERE OrID = @id",
                    cmd =>
                    {
                        cmd.Parameters.AddWithValue("@id", currentOrderID);
                        cmd.Parameters.AddWithValue("@d", dtpOrderDate.Value.Date);
                        cmd.Parameters.AddWithValue("@st", Convert.ToInt32(cmbStaff.SelectedValue));
                        cmd.Parameters.AddWithValue("@fn", cmbStaff.Text);
                        cmd.Parameters.AddWithValue("@cid", Convert.ToInt32(cmbCustomer.SelectedValue));
                        cmd.Parameters.AddWithValue("@cn", cmbCustomer.Text);
                    });

                WriteAudit("UPDATE_ORDER", currentOrderID.ToString(), "Header updated");
                MessageBox.Show("Order updated.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadOrders();
            }
            catch (Exception ex) { LogError(ex, "Update order"); ShowError(ex); }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (currentOrderID == 0)
            {
                MessageBox.Show("Select an order to delete.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (Session.CurrentRole != "Admin")
            {
                MessageBox.Show("Only Admins can delete orders.", "Permission Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (MessageBox.Show(
                $"Delete Order #{currentOrderID}?\n\nThis will also delete all its line items.\nThis cannot be undone!",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                using (var con = GetConn())
                {
                    con.Open();
                    using (var tx = con.BeginTransaction())
                    {
                        new SqlCommand("DELETE FROM tbOrderDetail WHERE OrID=@id", con, tx)
                        { Parameters = { new SqlParameter("@id", currentOrderID) } }.ExecuteNonQuery();
                        new SqlCommand("DELETE FROM tbOrders WHERE OrID=@id", con, tx)
                        { Parameters = { new SqlParameter("@id", currentOrderID) } }.ExecuteNonQuery();
                        tx.Commit();
                    }
                }

                WriteAudit("DELETE_ORDER", currentOrderID.ToString(), "Order and details deleted");
                MessageBox.Show("Order deleted.", "Deleted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                LoadOrders();
                UpdateStatistics();
            }
            catch (Exception ex) { LogError(ex, "Delete order"); ShowError(ex); }
        }

        private void BtnAddDetail_Click(object sender, EventArgs e)
        {
            if (currentOrderID == 0)
            {
                MessageBox.Show("Save the order first before adding items.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            OpenEmbeddedOrderDetail();
        }

        // ═══════════════════════════════════════════════════════════════
        //  EMBEDDED ORDER DETAIL — shows inside this form, not as a popup
        // ═══════════════════════════════════════════════════════════════
        private void OpenEmbeddedOrderDetail()
        {
            // Dispose any previous instance (different order might be selected now)
            if (embeddedDetailForm != null && !embeddedDetailForm.IsDisposed)
            {
                try
                {
                    embedHost.Controls.Remove(embeddedDetailForm);
                    embeddedDetailForm.RequestClose -= CloseEmbeddedOrderDetail;
                    embeddedDetailForm.Dispose();
                }
                catch { }
            }

            // Create as a child control, not a window
            embeddedDetailForm = new OrderDetailForm(currentOrderID)
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };
            embeddedDetailForm.RequestClose += CloseEmbeddedOrderDetail;
            embedHost.Controls.Add(embeddedDetailForm);

            // Swap views: hide the order form, show the embedded detail
            SuspendLayout();
            root.Visible = false;
            embedHost.Visible = true;
            embeddedDetailForm.Visible = true;
            embeddedDetailForm.BringToFront();
            ResumeLayout();
        }

        private void CloseEmbeddedOrderDetail()
        {
            // Refresh parent views with whatever the detail form changed
            if (currentOrderID > 0)
            {
                LoadOrderDetails(currentOrderID);
                CalculateAndUpdateTotal(currentOrderID);
            }
            LoadOrders();
            UpdateStatistics();
            ApplyButtonState();

            // Swap back
            SuspendLayout();
            embedHost.Visible = false;
            root.Visible = true;
            ResumeLayout();

            if (embeddedDetailForm != null && !embeddedDetailForm.IsDisposed)
                embeddedDetailForm.Visible = false;
        }

        private void ClearFields()
        {
            isLoadingData = true;
            try
            {
                currentOrderID = 0;
                txtOrderID.Text = "Auto";
                dtpOrderDate.Value = DateTime.Today;
                cmbCustomer.SelectedIndex = -1;
                cmbStaff.SelectedIndex = -1;
                txtTotal.Text = "0.00";
                lblStatusValue.Text = "● New";
                lblStatusValue.ForeColor = ColorGold;
                dgvOrderDetails.DataSource = null;
            }
            finally { isLoadingData = false; }

            ApplyButtonState();
        }

        private void DgvOrders_SelectionChanged(object sender, EventArgs e)
        {
            if (isLoadingData || dgvOrders.SelectedRows.Count == 0) return;

            var row = dgvOrders.SelectedRows[0];
            if (row.Cells["Order ID"]?.Value == null) return;

            currentOrderID = Convert.ToInt32(row.Cells["Order ID"].Value);
            if (currentOrderID == 0) return;

            isLoadingData = true;
            try
            {
                txtOrderID.Text = currentOrderID.ToString();

                if (row.Cells["Date"]?.Value != null &&
                    DateTime.TryParse(row.Cells["Date"].Value.ToString(), out DateTime dt))
                    dtpOrderDate.Value = dt;

                // Select the right items in the combos by name
                string customerName = row.Cells["Customer"]?.Value?.ToString() ?? "";
                for (int i = 0; i < cmbCustomer.Items.Count; i++)
                {
                    if (cmbCustomer.GetItemText(cmbCustomer.Items[i]) == customerName)
                    { cmbCustomer.SelectedIndex = i; break; }
                }

                string staffName = row.Cells["Staff"]?.Value?.ToString() ?? "";
                for (int i = 0; i < cmbStaff.Items.Count; i++)
                {
                    if (cmbStaff.GetItemText(cmbStaff.Items[i]) == staffName)
                    { cmbStaff.SelectedIndex = i; break; }
                }

                lblStatusValue.Text = "● Selected";
                lblStatusValue.ForeColor = ColorGreen;

                // Load line items into the embedded grid (display only, no DB write)
                LoadOrderDetails(currentOrderID);
            }
            catch (Exception ex) { LogError(ex, "Load selection"); }
            finally { isLoadingData = false; }

            ApplyButtonState();
        }

        private void ApplyButtonState()
        {
            bool canEdit = Session.CurrentRole == "Admin" || Session.CurrentRole == "Manager";
            bool isAdmin = Session.CurrentRole == "Admin";
            bool hasOrder = currentOrderID > 0;

            btnSave.Enabled = !hasOrder && canEdit;
            btnAddDetail.Enabled = hasOrder && canEdit;
            btnUpdate.Enabled = hasOrder && canEdit;
            btnDelete.Enabled = hasOrder && isAdmin;
            btnPrint.Enabled = hasOrder;
            btnClear.Enabled = true;
        }

        private bool ValidateHeader()
        {
            if (cmbCustomer.SelectedValue == null || cmbCustomer.SelectedValue == DBNull.Value)
            {
                MessageBox.Show("Please select a customer.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCustomer.Focus();
                return false;
            }
            if (cmbStaff.SelectedValue == null || cmbStaff.SelectedValue == DBNull.Value)
            {
                MessageBox.Show("Please select a staff member.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbStaff.Focus();
                return false;
            }
            return true;
        }

        // ═══════════════════════════════════════════════════════════════
        //  PRINT
        // ═══════════════════════════════════════════════════════════════
        private void BtnPrint_Click(object sender, EventArgs e)
        {
            if (currentOrderID == 0)
            {
                MessageBox.Show("Select an order to print.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var orderInfo = GetTable(@"
                    SELECT o.OrID, o.OrdDate, o.FullName, o.cusName, o.Total,
                           d.ProCode, d.ProName, d.Qty, d.Price, d.Amount
                    FROM tbOrders o
                    LEFT JOIN tbOrderDetail d ON o.OrID = d.OrID
                    WHERE o.OrID = @id",
                    cmd => cmd.Parameters.AddWithValue("@id", currentOrderID));

                if (orderInfo.Rows.Count == 0)
                {
                    MessageBox.Show("No order data to print.", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (var pd = new PrintDocument())
                {
                    pd.PrintPage += (s, pe) =>
                    {
                        var g = pe.Graphics;
                        using (var font = new Font("Arial", 9))
                        using (var bold = new Font("Arial", 9, FontStyle.Bold))
                        using (var title = new Font("Arial", 14, FontStyle.Bold))
                        {
                            float x = 40, y = 40, lh = 22;
                            var firstRow = orderInfo.Rows[0];

                            g.DrawString("ORDER RECEIPT", title, Brushes.Black, x, y); y += 30;
                            g.DrawLine(Pens.Black, x, y, 750, y); y += 15;

                            g.DrawString($"Order ID : {firstRow["OrID"]}", bold, Brushes.Black, x, y); y += lh;
                            g.DrawString($"Date     : {Convert.ToDateTime(firstRow["OrdDate"]):dd/MM/yyyy}", font, Brushes.Black, x, y); y += lh;
                            g.DrawString($"Staff    : {firstRow["FullName"]}", font, Brushes.Black, x, y); y += lh;
                            g.DrawString($"Customer : {firstRow["cusName"]}", font, Brushes.Black, x, y); y += lh + 10;

                            g.DrawLine(Pens.Black, x, y, 750, y); y += 10;

                            g.DrawString("Code", bold, Brushes.Black, x, y);
                            g.DrawString("Product", bold, Brushes.Black, 100, y);
                            g.DrawString("Qty", bold, Brushes.Black, 350, y);
                            g.DrawString("Price", bold, Brushes.Black, 450, y);
                            g.DrawString("Amount", bold, Brushes.Black, 560, y);
                            y += lh;
                            g.DrawLine(Pens.Gray, x, y, 750, y); y += 8;

                            bool hasItems = false;
                            foreach (DataRow row in orderInfo.Rows)
                            {
                                if (row["ProCode"] == DBNull.Value) continue;
                                hasItems = true;
                                g.DrawString(row["ProCode"].ToString(), font, Brushes.Black, x, y);
                                g.DrawString(row["ProName"].ToString(), font, Brushes.Black, 100, y);
                                g.DrawString(Convert.ToDecimal(row["Qty"]).ToString("N0"), font, Brushes.Black, 350, y);
                                g.DrawString(Convert.ToDecimal(row["Price"]).ToString("N2"), font, Brushes.Black, 450, y);
                                g.DrawString(Convert.ToDecimal(row["Amount"]).ToString("N2"), font, Brushes.Black, 560, y);
                                y += lh;
                            }

                            if (!hasItems)
                            {
                                g.DrawString("No items in this order.", font, Brushes.Gray, x, y);
                                y += lh;
                            }

                            g.DrawLine(Pens.Black, x, y, 750, y); y += 8;
                            g.DrawString($"TOTAL: {Convert.ToDecimal(firstRow["Total"]):N2}", bold, Brushes.Black, 450, y);
                        }
                    };

                    using (var preview = new PrintPreviewDialog())
                    {
                        preview.Document = pd;
                        preview.WindowState = FormWindowState.Maximized;
                        preview.ShowDialog();
                    }
                }

                WriteAudit("PRINT_ORDER", currentOrderID.ToString(), "Printed order receipt");
            }
            catch (Exception ex) { LogError(ex, "Print"); ShowError(ex); }
        }

    }
}