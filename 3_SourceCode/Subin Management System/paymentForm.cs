// paymentForm.cs
using System;
using System.Collections.Generic;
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
    public partial class paymentForm : Form, IEmbeddableView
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
        private readonly string logFilePath = "payment_error_log.txt";
        private bool isLoadingData;
        private int currentPayCode = 0;   // 0 = new payment

        // Stats

        public event Action RequestClose;

        // ═══════════════════════════════════════════════════════════════
        //  CONSTRUCTOR
        // ═══════════════════════════════════════════════════════════════
        public paymentForm()
        {
            InitializeComponent();
            dtpPayDate.Value = DateTime.Today;
            LayoutHeaderRow();

            connStr =
    ConfigurationManager.ConnectionStrings["OOADConnection"]?.ConnectionString
    ?? @"Server=localhost\SQLEXPRESS;Database=M1DB2026;Integrated Security=True;";

            SetupEvents();
            LoadDropdowns();
            LoadPayments();
            UpdateStatistics();
            ClearFields();
        }

        public void RefreshView()
        {
            LoadDropdowns();
            LoadPayments();
            UpdateStatistics();
        }

        // ─────────────────────────────────────────────
        //  Layout handlers (hooked up in paymentForm.Designer.cs)
        // ─────────────────────────────────────────────
        private void headerRow_Resize(object sender, EventArgs e)
        {
            LayoutHeaderRow();
        }

        private void listHeader_Resize(object sender, EventArgs e)
        {
            lblPaymentList.Location = new Point(0, 12);
            btnSearch.Location = new Point(Math.Max(0, listHeader.Width - btnSearch.Width), 4);
            int sw = Math.Max(120, Math.Min(220, listHeader.Width - lblPaymentList.Width - btnSearch.Width - 40));
            searchHost.SetBounds(btnSearch.Left - sw - 10, 4, sw, 38);
            searchHost.Visible = listHeader.Width >= 380;
        }

        private void flow_SizeChanged(object sender, EventArgs e)
        {
            // Grow the card when the buttons wrap onto more rows than expected.
            int needed = flow.PreferredSize.Height + 18 + 18 + 30;
            if (actionsCard.Height < needed) actionsCard.Height = needed;
        }

        private void statusRow_Resize(object sender, EventArgs e)
        {
            statusFieldHost.Width = Math.Max(60, statusRow.Width * 55 / 100);
            statusFieldHost.Location = new Point(statusRow.Width - statusFieldHost.Width, 6);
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
            btnPrint.Click += BtnPrint_Click;
            btnClear.Click += (s, e) => ClearFields();
            btnSearch.Click += (s, e) => LoadPayments(txtSearch.Text.Trim());

            txtSearch.TextChanged += (s, e) =>
            {
                if (isLoadingData) return;
                string q = txtSearch.Text.Trim();
                if (q == "🔍 Search by invoice or staff...") return;
                LoadPayments(q);
            };
            txtSearch.GotFocus += (s, e) =>
            {
                if (txtSearch.Text == "🔍 Search by invoice or staff...")
                { txtSearch.Text = ""; txtSearch.ForeColor = ColorNavy; }
            };
            txtSearch.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                { txtSearch.Text = "🔍 Search by invoice or staff..."; txtSearch.ForeColor = ColorMuted; }
            };

            cmbInvoice.SelectedIndexChanged += (s, e) => RecalcTotals();
            txtAmount.TextChanged += (s, e) => RecalcTotals();

            dgv.SelectionChanged += Dgv_SelectionChanged;
            dgv.DataError += (s, e) => e.ThrowException = false;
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

        private object ExecuteScalarStored(string procName, Action<SqlCommand> p = null)
        {
            using (var con = GetConn())
            using (var cmd = new SqlCommand(procName, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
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

        private void WriteAudit(string action, string payCode, string detail = "")
        {
            try
            {
                using (var con = GetConn())
                using (var cmd = new SqlCommand(
                    "INSERT INTO tbAuditLog (ActionTime,UserID,UserName,Action,ImID,Detail) " +
                    "VALUES(@t,@uid,@uname,@action,@payCode,@detail)", con))
                {
                    cmd.Parameters.AddWithValue("@t", DateTime.Now);
                    cmd.Parameters.AddWithValue("@uid", Session.CurrentUserID);
                    cmd.Parameters.AddWithValue("@uname", Session.CurrentUserName);
                    cmd.Parameters.AddWithValue("@action", action);
                    cmd.Parameters.AddWithValue("@payCode", payCode ?? "");
                    cmd.Parameters.AddWithValue("@detail", detail ?? "");
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }

        // ═══════════════════════════════════════════════════════════════
        //  Amount math — the core of the redesign
        // ═══════════════════════════════════════════════════════════════
        private decimal GetInvoiceTotal(int orderId)
        {
            var dt = GetTable("SELECT ISNULL(Total, 0) FROM tbOrders WHERE OrID=@id",
                cmd => cmd.Parameters.AddWithValue("@id", orderId));
            return dt.Rows.Count > 0 ? Convert.ToDecimal(dt.Rows[0][0]) : 0m;
        }

        /// <summary>Sum of all payments against this invoice, EXCLUDING the current payment
        /// if we're editing one (so the current amount isn't double-counted).</summary>
        private decimal GetInvoicePaidBefore(int orderId, int excludePayCode)
        {
            var dt = GetTable(
                "SELECT ISNULL(SUM(Amount), 0) FROM tbPayments WHERE OrID=@id AND PayCode <> @ex",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@id", orderId);
                    cmd.Parameters.AddWithValue("@ex", excludePayCode);
                });
            return dt.Rows.Count > 0 ? Convert.ToDecimal(dt.Rows[0][0]) : 0m;
        }

        /// <summary>Recomputes total / already-paid / remaining / status label based on
        /// the selected invoice and the amount typed so far.</summary>
        private void RecalcTotals()
        {
            if (isLoadingData) return;

            if (cmbInvoice.SelectedValue == null || cmbInvoice.SelectedValue == DBNull.Value)
            {
                txtTotalAmount.Text = "0.00";
                txtAlreadyPaid.Text = "0.00";
                txtRemaining.Text = "0.00";
                SetStatus(0, 0);
                return;
            }

            try
            {
                int orderId = Convert.ToInt32(cmbInvoice.SelectedValue);
                decimal total = GetInvoiceTotal(orderId);
                decimal paidBefore = GetInvoicePaidBefore(orderId, currentPayCode);

                decimal thisPayment = 0m;
                decimal.TryParse(txtAmount.Text, out thisPayment);
                if (thisPayment < 0) thisPayment = 0;

                decimal remaining = total - paidBefore - thisPayment;

                txtTotalAmount.Text = total.ToString("N2");
                txtAlreadyPaid.Text = paidBefore.ToString("N2");
                txtRemaining.Text = remaining.ToString("N2");

                SetStatus(total, paidBefore + thisPayment);
            }
            catch (Exception ex) { LogError(ex, "RecalcTotals"); }
        }

        private void SetStatus(decimal total, decimal totalPaidAfter)
        {
            if (total <= 0)
            {
                lblStatusValue.Text = "● Unpaid";
                lblStatusValue.ForeColor = ColorDanger;
                return;
            }
            if (totalPaidAfter <= 0)
            {
                lblStatusValue.Text = "● Unpaid";
                lblStatusValue.ForeColor = ColorDanger;
            }
            else if (totalPaidAfter < total - 0.001m)
            {
                lblStatusValue.Text = "● Partial";
                lblStatusValue.ForeColor = ColorGold;
            }
            else if (Math.Abs(totalPaidAfter - total) <= 0.001m)
            {
                lblStatusValue.Text = "● Paid";
                lblStatusValue.ForeColor = ColorGreen;
            }
            else
            {
                lblStatusValue.Text = "● Overpaid";
                lblStatusValue.ForeColor = ColorDanger;
            }
        }

        // ─────────────────────────────────────────────
        //  Loaders
        // ─────────────────────────────────────────────
        private void LoadDropdowns()
        {
            try
            {
                isLoadingData = true;

                var staff = GetTable("SELECT stID, FullName FROM tbStaffs ORDER BY FullName");
                cmbStaff.DataSource = staff;
                cmbStaff.DisplayMember = "FullName";
                cmbStaff.ValueMember = "stID";
                cmbStaff.SelectedIndex = -1;

                var invoices = GetTable(@"
                    SELECT o.OrID,
                           o.OrID AS InvoiceID,
                           o.cusName,
                           o.Total,
                           ISNULL((SELECT SUM(Amount) FROM tbPayments WHERE OrID = o.OrID), 0) AS Paid,
                           '#' + CAST(o.OrID AS VARCHAR) + '   ' +
                             CONVERT(varchar, o.OrdDate, 103) + '   ' +
                             o.cusName + '   ·   $' +
                             CAST(CAST(o.Total AS DECIMAL(18,2)) AS VARCHAR) AS Display
                    FROM tbOrders o
                    ORDER BY o.OrID DESC");
                cmbInvoice.DataSource = invoices;
                cmbInvoice.DisplayMember = "Display";
                cmbInvoice.ValueMember = "OrID";
                cmbInvoice.SelectedIndex = -1;
            }
            catch (Exception ex) { LogError(ex, "LoadDropdowns"); ShowError(ex); }
            finally { isLoadingData = false; }
        }

        private void LoadPayments(string search = "")
        {
            try
            {
                isLoadingData = true;

                string sql = @"
                    SELECT p.PayCode AS [Payment ID],
                           CONVERT(varchar, p.PayDate, 103) AS [Date],
                           p.FullName AS [Staff],
                           p.OrID AS [Invoice],
                           p.Amount AS [Amount]
                    FROM tbPayments p
                    WHERE (@s = ''
                        OR CAST(p.PayCode AS VARCHAR) LIKE '%' + @s + '%'
                        OR p.FullName LIKE '%' + @s + '%'
                        OR CAST(p.OrID AS VARCHAR) LIKE '%' + @s + '%')
                    ORDER BY p.PayCode DESC";

                var dt = GetTable(sql, cmd => cmd.Parameters.AddWithValue("@s", search ?? ""));
                dgv.DataSource = dt;

                if (dgv.Columns["Payment ID"] != null)
                {
                    dgv.Columns["Payment ID"].FillWeight = 60;
                    dgv.Columns["Payment ID"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgv.Columns["Payment ID"].DefaultCellStyle.Padding = new Padding(0);
                }
                if (dgv.Columns["Date"] != null)
                {
                    dgv.Columns["Date"].FillWeight = 70;
                    dgv.Columns["Date"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                if (dgv.Columns["Staff"] != null) dgv.Columns["Staff"].FillWeight = 120;
                if (dgv.Columns["Invoice"] != null)
                {
                    dgv.Columns["Invoice"].FillWeight = 55;
                    dgv.Columns["Invoice"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                if (dgv.Columns["Amount"] != null)
                {
                    dgv.Columns["Amount"].FillWeight = 80;
                    dgv.Columns["Amount"].DefaultCellStyle.Format = "N2";
                    dgv.Columns["Amount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                lblPaymentList.Text = "Payment list  (" + dt.Rows.Count + ")";
                lblUpdated.Text = "Updated " + DateTime.Now.ToString("hh:mm tt");
                LayoutHeaderRow();
            }
            catch (Exception ex) { LogError(ex, "LoadPayments"); ShowError(ex); }
            finally { isLoadingData = false; }
        }

        private void UpdateStatistics()
        {
            try
            {
                var dt = GetTable(@"
                    SELECT 
                        COUNT(*) AS Total,
                        SUM(CASE WHEN MONTH(PayDate) = MONTH(GETDATE()) AND YEAR(PayDate) = YEAR(GETDATE()) THEN 1 ELSE 0 END) AS ThisMonth,
                        ISNULL(SUM(Amount), 0) AS TotalValue,
                        ISNULL(AVG(Amount), 0) AS AvgValue
                    FROM tbPayments");

                if (dt.Rows.Count > 0)
                {
                    cardTotal.Value = Convert.ToInt32(dt.Rows[0]["Total"]).ToString("N0");
                    cardThisMonth.Value = Convert.ToInt32(dt.Rows[0]["ThisMonth"]).ToString("N0");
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
            if (!ValidateInputs(out decimal amount)) return;

            // Overpayment check
            int orderId = Convert.ToInt32(cmbInvoice.SelectedValue);
            decimal total = GetInvoiceTotal(orderId);
            decimal paidBefore = GetInvoicePaidBefore(orderId, 0);

            if (paidBefore + amount > total + 0.001m)
            {
                decimal remaining = Math.Max(0, total - paidBefore);
                MessageBox.Show(
                    $"This payment would overpay the invoice.\n\n" +
                    $"Invoice total : {total:N2}\n" +
                    $"Already paid  : {paidBefore:N2}\n" +
                    $"Remaining     : {remaining:N2}\n" +
                    $"You entered   : {amount:N2}",
                    "Overpayment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAmount.Focus();
                return;
            }

            if (MessageBox.Show($"Save this payment of {amount:N2}?", "Confirm Save",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                object result = ExecuteScalarStored("InPayment", cmd =>
                {
                    cmd.Parameters.AddWithValue("@date", dtpPayDate.Value.Date);
                    cmd.Parameters.AddWithValue("@stid", Convert.ToInt32(cmbStaff.SelectedValue));
                    cmd.Parameters.AddWithValue("@fullname", cmbStaff.Text);
                    cmd.Parameters.AddWithValue("@orid", orderId);
                    cmd.Parameters.AddWithValue("@amount", amount);
                });

                int newPayCode = result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;

                WriteAudit("SAVE_PAYMENT", newPayCode.ToString(), $"Invoice #{orderId}, Amount {amount:N2}");
                MessageBox.Show($"Payment saved.\n\nPayment ID: {newPayCode}", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                LoadDropdowns();
                LoadPayments();
                UpdateStatistics();
            }
            catch (Exception ex) { LogError(ex, "Save payment"); ShowError(ex); }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (currentPayCode == 0)
            {
                MessageBox.Show("Select a payment to update.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateInputs(out decimal amount)) return;

            int orderId = Convert.ToInt32(cmbInvoice.SelectedValue);
            decimal total = GetInvoiceTotal(orderId);
            decimal paidBefore = GetInvoicePaidBefore(orderId, currentPayCode);

            if (paidBefore + amount > total + 0.001m)
            {
                decimal remaining = Math.Max(0, total - paidBefore);
                MessageBox.Show(
                    $"This update would overpay the invoice.\n\n" +
                    $"Invoice total   : {total:N2}\n" +
                    $"Other payments  : {paidBefore:N2}\n" +
                    $"Remaining       : {remaining:N2}\n" +
                    $"You entered     : {amount:N2}",
                    "Overpayment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAmount.Focus();
                return;
            }

            if (MessageBox.Show("Update this payment?", "Confirm Update",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                RunStoredProcedure("UpdatePayment", cmd =>
                {
                    cmd.Parameters.AddWithValue("@paycode", currentPayCode);
                    cmd.Parameters.AddWithValue("@date", dtpPayDate.Value.Date);
                    cmd.Parameters.AddWithValue("@stid", Convert.ToInt32(cmbStaff.SelectedValue));
                    cmd.Parameters.AddWithValue("@fullname", cmbStaff.Text);
                    cmd.Parameters.AddWithValue("@orid", orderId);
                    cmd.Parameters.AddWithValue("@amount", amount);
                });

                WriteAudit("UPDATE_PAYMENT", currentPayCode.ToString(), $"Amount {amount:N2}");
                MessageBox.Show("Payment updated.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                LoadDropdowns();
                LoadPayments();
                UpdateStatistics();
            }
            catch (Exception ex) { LogError(ex, "Update payment"); ShowError(ex); }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (currentPayCode == 0)
            {
                MessageBox.Show("Select a payment to delete.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (Session.CurrentRole != "Admin")
            {
                MessageBox.Show("Only Admins can delete payments.", "Permission Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (MessageBox.Show($"Delete Payment #{currentPayCode}?\n\nThis cannot be undone.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                RunStoredProcedure("DeletePayment",
                    cmd => cmd.Parameters.AddWithValue("@paycode", currentPayCode));

                WriteAudit("DELETE_PAYMENT", currentPayCode.ToString(), "Payment deleted");
                MessageBox.Show("Payment deleted.", "Deleted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                LoadDropdowns();
                LoadPayments();
                UpdateStatistics();
            }
            catch (Exception ex) { LogError(ex, "Delete payment"); ShowError(ex); }
        }

        private void ClearFields()
        {
            isLoadingData = true;
            try
            {
                currentPayCode = 0;
                txtPayCode.Text = "Auto";
                dtpPayDate.Value = DateTime.Today;
                cmbStaff.SelectedIndex = -1;
                cmbInvoice.SelectedIndex = -1;
                txtAmount.Text = "0.00";
                txtTotalAmount.Text = "0.00";
                txtAlreadyPaid.Text = "0.00";
                txtRemaining.Text = "0.00";
                SetStatus(0, 0);
            }
            finally { isLoadingData = false; }

            ApplyButtonState();
        }

        private void Dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (isLoadingData || dgv.SelectedRows.Count == 0) return;

            var row = dgv.SelectedRows[0];
            if (row.Cells["Payment ID"]?.Value == null) return;
            currentPayCode = Convert.ToInt32(row.Cells["Payment ID"].Value);
            if (currentPayCode == 0) return;

            isLoadingData = true;
            try
            {
                txtPayCode.Text = currentPayCode.ToString();

                if (DateTime.TryParse(row.Cells["Date"]?.Value?.ToString(), out DateTime payDate))
                    dtpPayDate.Value = payDate;

                string staffName = row.Cells["Staff"]?.Value?.ToString() ?? "";
                for (int i = 0; i < cmbStaff.Items.Count; i++)
                {
                    if (cmbStaff.GetItemText(cmbStaff.Items[i]) == staffName)
                    { cmbStaff.SelectedIndex = i; break; }
                }

                if (int.TryParse(row.Cells["Invoice"]?.Value?.ToString(), out int invoiceId))
                    cmbInvoice.SelectedValue = invoiceId;

                if (decimal.TryParse(row.Cells["Amount"]?.Value?.ToString(), out decimal amount))
                    txtAmount.Text = amount.ToString("N2");
            }
            catch (Exception ex) { LogError(ex, "Load selection"); }
            finally { isLoadingData = false; }

            // Recompute totals now that we know currentPayCode + invoice + amount
            RecalcTotals();
            ApplyButtonState();
        }

        private void ApplyButtonState()
        {
            bool canEdit = Session.CurrentRole == "Admin" || Session.CurrentRole == "Manager";
            bool isAdmin = Session.CurrentRole == "Admin";
            bool hasSelection = currentPayCode > 0;

            btnSave.Enabled = !hasSelection && canEdit;
            btnUpdate.Enabled = hasSelection && canEdit;
            btnDelete.Enabled = hasSelection && isAdmin;
            btnPrint.Enabled = true;
            btnClear.Enabled = true;
        }

        private bool ValidateInputs(out decimal amount)
        {
            amount = 0;

            if (cmbStaff.SelectedValue == null || cmbStaff.SelectedValue == DBNull.Value)
            {
                MessageBox.Show("Please select a staff member.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbStaff.Focus();
                return false;
            }
            if (cmbInvoice.SelectedValue == null || cmbInvoice.SelectedValue == DBNull.Value)
            {
                MessageBox.Show("Please select an invoice.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbInvoice.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtAmount.Text))
            {
                MessageBox.Show("Please enter an amount.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAmount.Focus();
                return false;
            }
            if (!decimal.TryParse(txtAmount.Text, out amount))
            {
                MessageBox.Show("Please enter a valid amount.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAmount.Focus();
                return false;
            }
            if (amount <= 0)
            {
                MessageBox.Show("Amount must be greater than 0.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAmount.Focus();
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
                var printData = GetTable(@"
                    SELECT p.PayCode, p.PayDate, p.FullName, p.OrID, p.Amount,
                           o.Total AS OrderTotal
                    FROM tbPayments p
                    LEFT JOIN tbOrders o ON p.OrID = o.OrID
                    ORDER BY p.PayCode DESC");

                if (printData.Rows.Count == 0)
                {
                    MessageBox.Show("No payments to print.", "Info",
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
                            g.DrawString("PAYMENT LIST", title, Brushes.Black, x, y); y += 30;
                            g.DrawLine(Pens.Black, x, y, 750, y); y += 15;

                            g.DrawString("ID", bold, Brushes.Black, x, y);
                            g.DrawString("Date", bold, Brushes.Black, 80, y);
                            g.DrawString("Staff", bold, Brushes.Black, 180, y);
                            g.DrawString("Invoice", bold, Brushes.Black, 320, y);
                            g.DrawString("Amount", bold, Brushes.Black, 450, y);
                            y += lh;
                            g.DrawLine(Pens.Gray, x, y, 750, y); y += 8;

                            int rowsPerPage = (int)((pe.MarginBounds.Height - y + pe.MarginBounds.Top) / lh);
                            int start = pageIndex * rowsPerPage;
                            int end = Math.Min(start + rowsPerPage, printData.Rows.Count);

                            for (int i = start; i < end; i++)
                            {
                                var row = printData.Rows[i];
                                g.DrawString(row["PayCode"].ToString(), font, Brushes.Black, x, y);
                                g.DrawString(Convert.ToDateTime(row["PayDate"]).ToString("dd/MM/yyyy"), font, Brushes.Black, 80, y);
                                g.DrawString(row["FullName"].ToString(), font, Brushes.Black, 180, y);
                                g.DrawString("#" + row["OrID"].ToString(), font, Brushes.Black, 320, y);
                                g.DrawString(Convert.ToDecimal(row["Amount"]).ToString("N2"), font, Brushes.Black, 450, y);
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

                WriteAudit("PRINT_LIST", "", "Printed payment list");
            }
            catch (Exception ex) { LogError(ex, "Print"); ShowError(ex); }
        }

    }
}