// importForm.cs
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
    public partial class importForm : Form, IEmbeddableView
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
        private readonly string logFilePath = "import_error_log.txt";
        private bool isLoadingData;
        private string selectedImIDStr = "";
        private DataTable _detailTable;
        private int selectedProCode = 0;

        // Print state
        private DataTable _printData;
        private string _printImID;
        private int _printPageIndex;

        // Stats

        public event Action RequestClose;

        // ═══════════════════════════════════════════════════════════════
        //  CONSTRUCTOR
        // ═══════════════════════════════════════════════════════════════
        public importForm()
        {
            InitializeComponent();
            dtpImportDate.Value = DateTime.Today;
            LayoutHeaderRow();

            connStr =
    ConfigurationManager.ConnectionStrings["OOADConnection"]?.ConnectionString
    ?? @"Server=localhost\SQLEXPRESS;Database=M1DB2026;Integrated Security=True;";

            InitDetailTable();
            SetupEvents();
            LoadStaffCombo();
            LoadSupplierCombo();
            LoadProductCombo();
            LoadImportList();
            UpdateStatistics();
            ClearAll();
        }

        public void RefreshView()
        {
            LoadStaffCombo();
            LoadSupplierCombo();
            LoadProductCombo();
            LoadImportList();
            UpdateStatistics();
        }

        // ─────────────────────────────────────────────
        //  Layout handlers (hooked up in importForm.Designer.cs)
        // ─────────────────────────────────────────────
        private void headerRow_Resize(object sender, EventArgs e)
        {
            LayoutHeaderRow();
        }

        private void listHeader_Resize(object sender, EventArgs e)
        {
            lblImportList.Location = new Point(0, 12);
            btnSearch.Location = new Point(Math.Max(0, listHeader.Width - btnSearch.Width), 4);
            int sw = Math.Max(120, Math.Min(220, listHeader.Width - lblImportList.Width - btnSearch.Width - 40));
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
            txtTotal.Location = new Point(Math.Max(0, btnRemoveLine.Left - txtTotal.Width - 12), 9);
        }

        private void InitDetailTable()
        {
            _detailTable = new DataTable();
            _detailTable.Columns.Add("ProductCode", typeof(string));
            _detailTable.Columns.Add("ProductName", typeof(string));
            _detailTable.Columns.Add("Quantity", typeof(decimal));
            _detailTable.Columns.Add("SupplierPrice", typeof(decimal));
            _detailTable.Columns.Add("Amount", typeof(decimal));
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
            btnAddLine.Click += BtnAddLine_Click;
            btnRemoveLine.Click += BtnRemoveLine_Click;
            btnSave.Click += BtnSave_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnChangeStatus.Click += BtnChangeStatus_Click;
            btnPrint.Click += BtnPrint_Click;
            btnClear.Click += (s, e) => ClearAll();
            btnSearch.Click += (s, e) => LoadImportList(txtSearch.Text.Trim());

            txtSearch.KeyPress += (s, e) =>
            {
                if (e.KeyChar == (char)Keys.Enter) { e.Handled = true; LoadImportList(txtSearch.Text.Trim()); }
            };

            cboProduct.SelectedIndexChanged += CboProduct_SelectedIndexChanged;
            cboProduct.Leave += CboProduct_Leave;

            txtQty.TextChanged += (s, e) => RecalcAmount();
            txtSupplierPrice.TextChanged += (s, e) => RecalcAmount();

            dgvImports.SelectionChanged += DgvImports_SelectionChanged;
            dgvImports.DataError += (s, e) => e.ThrowException = false;
            dgvImportDetails.DataError += (s, e) => e.ThrowException = false;
            dgvImportDetails.SelectionChanged += (s, e) => UpdateRemoveButtonState();
        }

        // ─────────────────────────────────────────────
        //  Combo loaders
        // ─────────────────────────────────────────────
        private void LoadStaffCombo()
        {
            try
            {
                var dt = GetTable("SELECT stID, FullName FROM tbStaffs ORDER BY stID");
                cboStaff.DataSource = dt;
                cboStaff.DisplayMember = "FullName";
                cboStaff.ValueMember = "stID";
                cboStaff.SelectedIndex = -1;
            }
            catch (Exception ex) { LogError(ex, "LoadStaffCombo"); }
        }

        private void LoadSupplierCombo()
        {
            try
            {
                var dt = GetTable("SELECT supID, Supplier FROM tbSuppliers ORDER BY supID");
                cboSupplier.DataSource = dt;
                cboSupplier.DisplayMember = "Supplier";
                cboSupplier.ValueMember = "supID";
                cboSupplier.SelectedIndex = -1;
            }
            catch (Exception ex) { LogError(ex, "LoadSupplierCombo"); }
        }

        private void LoadProductCombo()
        {
            try
            {
                var dt = GetTable("SELECT ProCode, ProName, UPIS, SUP, Qty FROM tbProducts ORDER BY ProName");
                cboProduct.DataSource = dt;
                cboProduct.DisplayMember = "ProName";
                cboProduct.ValueMember = "ProCode";
                cboProduct.SelectedIndex = -1;
            }
            catch (Exception ex) { LogError(ex, "LoadProductCombo"); }
        }

        private void CboProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoadingData) return;
            if (cboProduct.SelectedValue == null || cboProduct.SelectedValue == DBNull.Value)
                return;

            var drv = cboProduct.SelectedItem as DataRowView;
            if (drv == null) return;

            var row = drv.Row;
            selectedProCode = Convert.ToInt32(row["ProCode"]);

            decimal sup = Convert.ToDecimal(row["SUP"]);
            decimal upis = Convert.ToDecimal(row["UPIS"]);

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
                lblProductHint.Text = "Pick a product above — supplier price fills automatically";
            }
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
        //  Amount / total helpers
        // ─────────────────────────────────────────────
        private void RecalcAmount()
        {
            if (isLoadingData) return;
            txtAmount.Text =
                decimal.TryParse(txtQty.Text, out decimal q) &&
                decimal.TryParse(txtSupplierPrice.Text, out decimal p) && q > 0 && p > 0
                ? (q * p).ToString("N2")
                : "";
        }

        private void RecalcTotal()
        {
            decimal total = 0;
            foreach (DataRow row in _detailTable.Rows)
                total += row.Field<decimal>("Amount");
            txtTotal.Text = total.ToString("N2");
        }

        private void UpdateRemoveButtonState()
        {
            bool canRemove = dgvImportDetails.SelectedRows.Count > 0;
            if (dgvImportDetails.DataSource == _detailTable) canRemove = canRemove && _detailTable.Rows.Count > 0;
            else canRemove = canRemove && IsCurrentImportEditable();
            btnRemoveLine.Enabled = canRemove;
        }

        private bool IsCurrentImportEditable()
        {
            if (string.IsNullOrEmpty(selectedImIDStr)) return false;
            var dt = GetTable("SELECT Status FROM tbImports WHERE ImID = @id",
                cmd => cmd.Parameters.AddWithValue("@id", Convert.ToInt32(selectedImIDStr)));
            return dt.Rows.Count > 0 && dt.Rows[0]["Status"].ToString() == "Draft";
        }

        // ═══════════════════════════════════════════════════════════════
        //  ADD LINE
        // ═══════════════════════════════════════════════════════════════
        private void BtnAddLine_Click(object sender, EventArgs e)
        {
            if (!ValidateProductEntry()) return;

            if (string.IsNullOrEmpty(selectedImIDStr))
                AddLineToMemory();
            else
                AddLineToExistingDraft();
        }

        private void AddLineToMemory()
        {
            string code = selectedProCode.ToString();
            string name = cboProduct.Text;

            foreach (DataRow r in _detailTable.Rows)
            {
                if (string.Equals(r["ProductCode"].ToString(), code, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("This product is already in the import list.", "Duplicate",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboProduct.Focus();
                    return;
                }
            }

            _detailTable.Rows.Add(
                code,
                name,
                decimal.Parse(txtQty.Text),
                decimal.Parse(txtSupplierPrice.Text),
                decimal.Parse(txtAmount.Text));

            dgvImportDetails.DataSource = _detailTable;
            RecalcTotal();
            ClearProductEntry();
            UpdateRemoveButtonState();
        }

        private void AddLineToExistingDraft()
        {
            if (!IsImportEditable(selectedImIDStr)) return;

            int imIDInt = int.Parse(selectedImIDStr);
            string code = selectedProCode.ToString();
            string name = cboProduct.Text;

            try
            {
                var dup = GetTable(
                    "SELECT COUNT(*) FROM tbImportdetail WHERE ImID=@id AND ProCode=@c",
                    cmd => { cmd.Parameters.AddWithValue("@id", imIDInt); cmd.Parameters.AddWithValue("@c", code); });
                if (Convert.ToInt32(dup.Rows[0][0]) > 0)
                {
                    MessageBox.Show("This product is already in this import.", "Duplicate",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var con = GetConn())
                {
                    con.Open();
                    using (var tx = con.BeginTransaction())
                    {
                        using (var cmd = new SqlCommand(
                            @"INSERT INTO tbImportdetail (ImID, ProCode, ProName, Qty, Price, Amount)
                              VALUES (@id, @c, @n, @q, @p, @a)", con, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", imIDInt);
                            cmd.Parameters.AddWithValue("@c", code);
                            cmd.Parameters.AddWithValue("@n", name);
                            cmd.Parameters.AddWithValue("@q", decimal.Parse(txtQty.Text));
                            cmd.Parameters.AddWithValue("@p", decimal.Parse(txtSupplierPrice.Text));
                            cmd.Parameters.AddWithValue("@a", decimal.Parse(txtAmount.Text));
                            cmd.ExecuteNonQuery();
                        }

                        using (var cmd = new SqlCommand(
                            @"UPDATE tbProducts SET Qty = ISNULL(Qty, 0) + @q WHERE ProCode = @c", con, tx))
                        {
                            cmd.Parameters.AddWithValue("@q", decimal.Parse(txtQty.Text));
                            cmd.Parameters.AddWithValue("@c", code);
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                }

                UpdateImportTotal(selectedImIDStr);
                LoadDetailGridByImID(selectedImIDStr);
                LoadImportList();
                UpdateStatistics();
                ClearProductEntry();
                WriteAudit("ADD_LINE", selectedImIDStr, $"Product {code}");
            }
            catch (Exception ex) { LogError(ex, "Add line"); ShowError(ex); }
        }

        // ═══════════════════════════════════════════════════════════════
        //  REMOVE LINE
        // ═══════════════════════════════════════════════════════════════
        private void BtnRemoveLine_Click(object sender, EventArgs e)
        {
            if (dgvImportDetails.SelectedRows.Count == 0) return;

            if (dgvImportDetails.DataSource == _detailTable)
            {
                var row = (dgvImportDetails.SelectedRows[0].DataBoundItem as DataRowView)?.Row;
                if (row != null) { _detailTable.Rows.Remove(row); RecalcTotal(); }
            }
            else
            {
                if (!IsImportEditable(selectedImIDStr)) return;
                if (MessageBox.Show("Remove this line? Stock will be decreased.", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                try
                {
                    int imIDInt = int.Parse(selectedImIDStr);
                    string proCode = dgvImportDetails.SelectedRows[0].Cells["Code"]?.Value?.ToString() ?? "";
                    decimal qty = Convert.ToDecimal(dgvImportDetails.SelectedRows[0].Cells["Qty"]?.Value ?? 0m);

                    using (var con = GetConn())
                    {
                        con.Open();
                        using (var tx = con.BeginTransaction())
                        {
                            using (var cmd = new SqlCommand(
                                "DELETE FROM tbImportdetail WHERE ImID=@id AND ProCode=@c", con, tx))
                            {
                                cmd.Parameters.AddWithValue("@id", imIDInt);
                                cmd.Parameters.AddWithValue("@c", proCode);
                                cmd.ExecuteNonQuery();
                            }
                            using (var cmd = new SqlCommand(
                                @"UPDATE tbProducts SET Qty = ISNULL(Qty, 0) - @q WHERE ProCode = @c", con, tx))
                            {
                                cmd.Parameters.AddWithValue("@q", qty);
                                cmd.Parameters.AddWithValue("@c", proCode);
                                cmd.ExecuteNonQuery();
                            }
                            tx.Commit();
                        }
                    }

                    UpdateImportTotal(selectedImIDStr);
                    LoadDetailGridByImID(selectedImIDStr);
                    LoadImportList();
                    UpdateStatistics();
                    WriteAudit("REMOVE_LINE", selectedImIDStr, $"Removed {proCode}");
                }
                catch (Exception ex) { LogError(ex, "Remove line"); ShowError(ex); }
            }

            UpdateRemoveButtonState();
        }

        // ═══════════════════════════════════════════════════════════════
        //  SAVE
        // ═══════════════════════════════════════════════════════════════
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateHeader()) return;
            if (_detailTable.Rows.Count == 0)
            {
                MessageBox.Show("Please add at least one product before saving.", "Empty",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Save this import?", "Confirm Save",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                int newImID;
                using (var con = GetConn())
                {
                    con.Open();
                    using (var tx = con.BeginTransaction())
                    {
                        decimal total = decimal.Parse(txtTotal.Text.Replace(",", ""));
                        int stIDv = Convert.ToInt32(cboStaff.SelectedValue);
                        int supIDv = Convert.ToInt32(cboSupplier.SelectedValue);

                        var hdr = new SqlCommand(@"
                            INSERT INTO tbImports
                                (ImpDate, stID, FullName, supID, Supplier, Total, Status, CreatedBy, CreatedAt)
                            VALUES
                                (@date, @stID, @fullName, @supID, @supplier, @total, 'Draft', @by, @now);
                            SELECT CAST(SCOPE_IDENTITY() AS INT);",
                            con, tx);
                        hdr.Parameters.AddWithValue("@date", dtpImportDate.Value.Date);
                        hdr.Parameters.AddWithValue("@stID", stIDv);
                        hdr.Parameters.AddWithValue("@fullName", cboStaff.Text);
                        hdr.Parameters.AddWithValue("@supID", supIDv);
                        hdr.Parameters.AddWithValue("@supplier", cboSupplier.Text);
                        hdr.Parameters.AddWithValue("@total", total);
                        hdr.Parameters.AddWithValue("@by", Session.CurrentUserID);
                        hdr.Parameters.AddWithValue("@now", DateTime.Now);

                        newImID = Convert.ToInt32(hdr.ExecuteScalar());

                        foreach (DataRow row in _detailTable.Rows)
                        {
                            var det = new SqlCommand(@"
                                INSERT INTO tbImportdetail (ImID, ProCode, ProName, Qty, Price, Amount)
                                VALUES (@id, @c, @n, @q, @p, @a)", con, tx);
                            det.Parameters.AddWithValue("@id", newImID);
                            det.Parameters.AddWithValue("@c", row["ProductCode"]);
                            det.Parameters.AddWithValue("@n", row["ProductName"]);
                            det.Parameters.AddWithValue("@q", row["Quantity"]);
                            det.Parameters.AddWithValue("@p", row["SupplierPrice"]);
                            det.Parameters.AddWithValue("@a", row["Amount"]);
                            det.ExecuteNonQuery();

                            var stk = new SqlCommand(
                                @"UPDATE tbProducts SET Qty = ISNULL(Qty, 0) + @q WHERE ProCode = @c", con, tx);
                            stk.Parameters.AddWithValue("@q", row["Quantity"]);
                            stk.Parameters.AddWithValue("@c", row["ProductCode"]);
                            stk.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                }

                WriteAudit("SAVE_IMPORT", newImID.ToString(), $"Total cost={txtTotal.Text}");
                MessageBox.Show($"Import saved.\n\nImport ID: {newImID}\nStatus: Draft\n\nClick the row in the list, then use 'Change status' to Confirm.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadImportList();
                LoadProductCombo();
                UpdateStatistics();
                ClearAll();

                // Auto-select the newly created import so the user can immediately
                // click Change status without hunting for the row.
                SelectImportInGrid(newImID);
            }
            catch (Exception ex) { LogError(ex, "Save import"); ShowError(ex); }
        }

        /// <summary>Highlights the given import row in the list grid.</summary>
        private void SelectImportInGrid(int imID)
        {
            try
            {
                isLoadingData = true;
                foreach (DataGridViewRow r in dgvImports.Rows)
                {
                    if (r.Cells["Import ID"]?.Value?.ToString() == imID.ToString())
                    {
                        r.Selected = true;
                        if (r.Index >= 0 && r.Index < dgvImports.Rows.Count)
                            dgvImports.FirstDisplayedScrollingRowIndex = r.Index;
                        break;
                    }
                }
            }
            catch { }
            finally { isLoadingData = false; }

            // Load the selected row into the header fields + detail grid
            if (dgvImports.SelectedRows.Count > 0)
            {
                var row = dgvImports.SelectedRows[0];
                selectedImIDStr = row.Cells["Import ID"]?.Value?.ToString() ?? "";

                isLoadingData = true;
                try
                {
                    txtImID.Text = selectedImIDStr;
                    if (DateTime.TryParse(row.Cells["Date"]?.Value?.ToString(), out DateTime dt))
                        dtpImportDate.Value = dt;

                    string status = row.Cells["Status"]?.Value?.ToString() ?? "";
                    lblStatusValue.Text = "● " + status;
                    lblStatusValue.ForeColor = status == "Confirmed" ? ColorGreen
                                             : status == "Cancelled" ? ColorDanger
                                             : ColorGold;

                    var hdr = GetTable("SELECT stID, supID FROM tbImports WHERE ImID=@id",
                        cmd => cmd.Parameters.AddWithValue("@id", Convert.ToInt32(selectedImIDStr)));
                    if (hdr.Rows.Count > 0)
                    {
                        cboStaff.SelectedValue = Convert.ToInt32(hdr.Rows[0]["stID"]);
                        cboSupplier.SelectedValue = Convert.ToInt32(hdr.Rows[0]["supID"]);
                    }

                    LoadDetailGridByImID(selectedImIDStr);
                }
                catch { }
                finally { isLoadingData = false; }
            }

            ApplyButtonState();
        }

        // ═══════════════════════════════════════════════════════════════
        //  UPDATE HEADER
        // ═══════════════════════════════════════════════════════════════
        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedImIDStr))
            {
                MessageBox.Show("Select an import to update.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!IsImportEditable(selectedImIDStr)) return;
            if (!ValidateHeader()) return;

            if (MessageBox.Show("Update this import header?", "Confirm Update",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                int imIDInt = int.Parse(selectedImIDStr);
                int stIDv = Convert.ToInt32(cboStaff.SelectedValue);
                int supIDv = Convert.ToInt32(cboSupplier.SelectedValue);

                RunNonQuery(@"UPDATE tbImports
                              SET ImpDate=@date, stID=@stID, FullName=@fn,
                                  supID=@supID, Supplier=@sn, UpdatedBy=@by, UpdatedAt=@now
                              WHERE ImID=@id",
                    cmd =>
                    {
                        cmd.Parameters.AddWithValue("@date", dtpImportDate.Value.Date);
                        cmd.Parameters.AddWithValue("@stID", stIDv);
                        cmd.Parameters.AddWithValue("@fn", cboStaff.Text);
                        cmd.Parameters.AddWithValue("@supID", supIDv);
                        cmd.Parameters.AddWithValue("@sn", cboSupplier.Text);
                        cmd.Parameters.AddWithValue("@by", Session.CurrentUserID);
                        cmd.Parameters.AddWithValue("@now", DateTime.Now);
                        cmd.Parameters.AddWithValue("@id", imIDInt);
                    });

                WriteAudit("UPDATE_IMPORT", selectedImIDStr, "Header updated");
                MessageBox.Show("Import header updated.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadImportList();
            }
            catch (Exception ex) { LogError(ex, "Update import"); ShowError(ex); }
        }

        // ═══════════════════════════════════════════════════════════════
        //  DELETE
        // ═══════════════════════════════════════════════════════════════
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedImIDStr))
            {
                MessageBox.Show("Select an import to delete.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (Session.CurrentRole != "Admin")
            {
                MessageBox.Show("Only Admins can delete imports.", "Permission Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            if (!IsImportEditable(selectedImIDStr)) return;

            if (MessageBox.Show(
                "Delete this import AND reverse the stock it added?\n\nThis cannot be undone.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                int imIDInt = int.Parse(selectedImIDStr);
                using (var con = GetConn())
                {
                    con.Open();
                    using (var tx = con.BeginTransaction())
                    {
                        var details = new SqlCommand("SELECT ProCode, Qty FROM tbImportdetail WHERE ImID=@id", con, tx);
                        details.Parameters.AddWithValue("@id", imIDInt);
                        var dr = details.ExecuteReader();
                        var rows = new List<(string code, decimal qty)>();
                        while (dr.Read()) rows.Add((dr["ProCode"].ToString(), Convert.ToDecimal(dr["Qty"])));
                        dr.Close();

                        foreach (var row in rows)
                        {
                            var rev = new SqlCommand(
                                "UPDATE tbProducts SET Qty = ISNULL(Qty, 0) - @q WHERE ProCode = @c", con, tx);
                            rev.Parameters.AddWithValue("@q", row.qty);
                            rev.Parameters.AddWithValue("@c", row.code);
                            rev.ExecuteNonQuery();
                        }

                        new SqlCommand("DELETE FROM tbImportdetail WHERE ImID=@id", con, tx)
                        { Parameters = { new SqlParameter("@id", imIDInt) } }.ExecuteNonQuery();
                        new SqlCommand("DELETE FROM tbImports WHERE ImID=@id", con, tx)
                        { Parameters = { new SqlParameter("@id", imIDInt) } }.ExecuteNonQuery();

                        tx.Commit();
                    }
                }

                WriteAudit("DELETE_IMPORT", selectedImIDStr, "Import and stock reversal");
                MessageBox.Show("Import deleted and stock reversed.", "Deleted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadImportList();
                LoadProductCombo();
                UpdateStatistics();
                ClearAll();
            }
            catch (Exception ex) { LogError(ex, "Delete import"); ShowError(ex); }
        }

        // ═══════════════════════════════════════════════════════════════
        //  CHANGE STATUS
        // ═══════════════════════════════════════════════════════════════
        private void BtnChangeStatus_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedImIDStr))
            {
                MessageBox.Show("Please click a row in the import list first, then click 'Change status'.",
                    "Select an import", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (Session.CurrentRole == "Staff")
            {
                MessageBox.Show("Staff cannot change import status.", "Permission Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            try
            {
                int imIDInt = int.Parse(selectedImIDStr);
                var dt = GetTable("SELECT Status FROM tbImports WHERE ImID=@id",
                    cmd => cmd.Parameters.AddWithValue("@id", imIDInt));
                if (dt.Rows.Count == 0) return;

                string current = dt.Rows[0]["Status"].ToString();
                string next = null;

                if (current == "Draft")
                {
                    if (MessageBox.Show(
                        "Confirm this import?\n\nStock has already been added, so this step just locks the document.",
                        "Confirm Import", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                    next = "Confirmed";
                }
                else if (current == "Confirmed")
                {
                    if (Session.CurrentRole != "Admin")
                    {
                        MessageBox.Show("Only Admin can cancel a confirmed import.", "Permission Denied",
                            MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }
                    if (MessageBox.Show(
                        "Cancel this import?\n\nStock will be reversed.",
                        "Cancel Import", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
                    next = "Cancelled";
                }
                else
                {
                    MessageBox.Show($"Cannot change status from '{current}'.\n\n" +
                                    "Cancelled is a terminal state. If you need to un-cancel for testing, " +
                                    "run: UPDATE tbImports SET Status = 'Draft' WHERE ImID = " + imIDInt,
                        "Cannot change status", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (var con = GetConn())
                {
                    con.Open();
                    using (var tx = con.BeginTransaction())
                    {
                        if (next == "Cancelled")
                        {
                            var details = new SqlCommand("SELECT ProCode, Qty FROM tbImportdetail WHERE ImID=@id", con, tx);
                            details.Parameters.AddWithValue("@id", imIDInt);
                            var dr = details.ExecuteReader();
                            var rows = new List<(string code, decimal qty)>();
                            while (dr.Read()) rows.Add((dr["ProCode"].ToString(), Convert.ToDecimal(dr["Qty"])));
                            dr.Close();

                            foreach (var row in rows)
                            {
                                var rev = new SqlCommand(
                                    "UPDATE tbProducts SET Qty = ISNULL(Qty, 0) - @q WHERE ProCode = @c", con, tx);
                                rev.Parameters.AddWithValue("@q", row.qty);
                                rev.Parameters.AddWithValue("@c", row.code);
                                rev.ExecuteNonQuery();
                            }
                        }

                        using (var upd = new SqlCommand(
                            "UPDATE tbImports SET Status=@s, UpdatedBy=@by, UpdatedAt=@now WHERE ImID=@id", con, tx))
                        {
                            upd.Parameters.AddWithValue("@s", next);
                            upd.Parameters.AddWithValue("@by", Session.CurrentUserID);
                            upd.Parameters.AddWithValue("@now", DateTime.Now);
                            upd.Parameters.AddWithValue("@id", imIDInt);
                            upd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                }

                WriteAudit("STATUS_CHANGE", selectedImIDStr, $"{current} → {next}");
                MessageBox.Show($"Status changed to: {next}", "Updated",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadImportList();
                LoadProductCombo();
                UpdateStatistics();
                LoadDetailGridByImID(selectedImIDStr);

                // Keep the same row selected in the grid after reload
                SelectImportInGrid(imIDInt);
            }
            catch (Exception ex) { LogError(ex, "Change status"); ShowError(ex); }
        }

        // ═══════════════════════════════════════════════════════════════
        //  PRINT
        // ═══════════════════════════════════════════════════════════════
        private void BtnPrint_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedImIDStr))
            {
                MessageBox.Show("Click a row in the import list first, then click Print.",
                    "Select an import", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int imIDInt = int.Parse(selectedImIDStr);
                _printImID = selectedImIDStr;
                _printData = GetTable(@"
                    SELECT d.ProCode, d.ProName, d.Qty, d.Price, d.Amount,
                           h.ImpDate, h.FullName, h.Supplier, h.Total, h.Status
                    FROM tbImportdetail d
                    INNER JOIN tbImports h ON h.ImID = d.ImID
                    WHERE d.ImID = @id
                    ORDER BY d.ProCode",
                    cmd => cmd.Parameters.AddWithValue("@id", imIDInt));

                _printPageIndex = 0;
                using (var pd = new PrintDocument())
                {
                    pd.PrintPage += PrintDocument_PrintPage;
                    using (var preview = new PrintPreviewDialog())
                    {
                        preview.Document = pd;
                        preview.WindowState = FormWindowState.Maximized;
                        preview.ShowDialog();
                    }
                }
                WriteAudit("PRINT", selectedImIDStr, "Print preview opened");
            }
            catch (Exception ex) { LogError(ex, "Print"); ShowError(ex); }
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            var g = e.Graphics;
            using (var font = new Font("Arial", 10))
            using (var bold = new Font("Arial", 10, FontStyle.Bold))
            using (var title = new Font("Arial", 14, FontStyle.Bold))
            {
                var brush = Brushes.Black;
                float x = 40, y = 40, lh = 22;
                if (_printData == null || _printData.Rows.Count == 0) return;
                var first = _printData.Rows[0];

                g.DrawString("IMPORT RECEIPT", title, brush, x, y); y += 30;
                g.DrawLine(Pens.Black, x, y, 750, y); y += 10;
                g.DrawString($"Import ID : {_printImID}", bold, brush, x, y); y += lh;
                g.DrawString($"Date      : {Convert.ToDateTime(first["ImpDate"]):dd/MM/yyyy}", font, brush, x, y); y += lh;
                g.DrawString($"Staff     : {first["FullName"]}", font, brush, x, y); y += lh;
                g.DrawString($"Supplier  : {first["Supplier"]}", font, brush, x, y); y += lh;
                g.DrawString($"Status    : {first["Status"]}", font, brush, x, y); y += lh + 10;
                g.DrawLine(Pens.Black, x, y, 750, y); y += 10;

                g.DrawString("Code", bold, brush, x, y);
                g.DrawString("Name", bold, brush, 120, y);
                g.DrawString("Qty", bold, brush, 360, y);
                g.DrawString("Cost", bold, brush, 440, y);
                g.DrawString("Amount", bold, brush, 560, y);
                y += lh;
                g.DrawLine(Pens.Gray, x, y, 750, y); y += 8;

                int rowsPerPage = (int)((e.MarginBounds.Height - y + e.MarginBounds.Top) / lh);
                int start = _printPageIndex * rowsPerPage;
                int end = Math.Min(start + rowsPerPage, _printData.Rows.Count);

                for (int i = start; i < end; i++)
                {
                    var row = _printData.Rows[i];
                    g.DrawString(row["ProCode"].ToString(), font, brush, x, y);
                    g.DrawString(row["ProName"].ToString(), font, brush, 120, y);
                    g.DrawString(Convert.ToDecimal(row["Qty"]).ToString("N0"), font, brush, 360, y);
                    g.DrawString(Convert.ToDecimal(row["Price"]).ToString("N2"), font, brush, 440, y);
                    g.DrawString(Convert.ToDecimal(row["Amount"]).ToString("N2"), font, brush, 560, y);
                    y += lh;
                }

                if (end >= _printData.Rows.Count)
                {
                    g.DrawLine(Pens.Black, x, y, 750, y); y += 8;
                    g.DrawString($"TOTAL COST: {Convert.ToDecimal(first["Total"]):N2}", bold, brush, 400, y);
                    e.HasMorePages = false;
                }
                else
                {
                    _printPageIndex++;
                    e.HasMorePages = true;
                }
            }
        }

        // ═══════════════════════════════════════════════════════════════
        //  CLEAR / LOAD
        // ═══════════════════════════════════════════════════════════════
        private void ClearAll()
        {
            isLoadingData = true;
            try
            {
                selectedImIDStr = "";
                txtImID.Text = "Auto";
                dtpImportDate.Value = DateTime.Today;
                cboStaff.SelectedIndex = -1;
                cboSupplier.SelectedIndex = -1;
                lblStatusValue.Text = "● Draft";
                lblStatusValue.ForeColor = ColorGold;

                _detailTable.Rows.Clear();
                dgvImportDetails.DataSource = _detailTable;
                txtTotal.Text = "0.00";
                ClearProductEntry();
            }
            finally { isLoadingData = false; }

            ApplyButtonState();
        }

        private void ClearProductEntry()
        {
            cboProduct.SelectedIndex = -1;
            selectedProCode = 0;
            txtQty.Text = "";
            txtSupplierPrice.Text = "";
            txtAmount.Text = "";
            lblProductHint.Text = "Pick a product above — supplier price fills automatically";
            cboProduct.Focus();
        }

        private void LoadImportList(string search = "")
        {
            try
            {
                isLoadingData = true;
                string sql = @"
                    SELECT ImID AS [Import ID], CONVERT(varchar, ImpDate, 103) AS [Date],
                           FullName AS [Staff], Supplier, Total, Status
                    FROM tbImports
                    WHERE (@s = '' OR CAST(ImID AS VARCHAR) LIKE '%'+@s+'%'
                        OR FullName LIKE '%'+@s+'%' OR Supplier LIKE '%'+@s+'%'
                        OR Status LIKE '%'+@s+'%')
                    ORDER BY ImID DESC";

                var dt = GetTable(sql, cmd => cmd.Parameters.AddWithValue("@s", search ?? ""));
                dgvImports.DataSource = dt;
                if (dgvImports.Columns["Total"] != null)
                    dgvImports.Columns["Total"].DefaultCellStyle.Format = "N2";

                foreach (DataGridViewRow r in dgvImports.Rows)
                {
                    string s = r.Cells["Status"]?.Value?.ToString() ?? "";
                    if (s == "Confirmed") r.DefaultCellStyle.BackColor = Color.FromArgb(236, 253, 245);
                    else if (s == "Cancelled") r.DefaultCellStyle.BackColor = Color.FromArgb(254, 242, 242);
                    else r.DefaultCellStyle.BackColor = Color.White;
                }

                lblUpdated.Text = "Updated " + DateTime.Now.ToString("hh:mm tt");
                LayoutHeaderRow();
            }
            catch (Exception ex) { LogError(ex, "LoadImportList"); ShowError(ex); }
            finally { isLoadingData = false; }
        }

        private void LoadDetailGridByImID(string imID)
        {
            try
            {
                isLoadingData = true;
                int imIDInt = int.Parse(imID);
                var dt = GetTable(@"
                    SELECT ProCode AS [Code], ProName AS [Name], Qty, Price AS [Cost], Amount
                    FROM tbImportdetail WHERE ImID=@id ORDER BY ProCode",
                    cmd => cmd.Parameters.AddWithValue("@id", imIDInt));
                dgvImportDetails.DataSource = dt;

                decimal total = 0;
                foreach (DataRow row in dt.Rows) total += row.Field<decimal>("Amount");
                txtTotal.Text = total.ToString("N2");
            }
            catch (Exception ex) { LogError(ex, "LoadDetailGrid"); ShowError(ex); }
            finally { isLoadingData = false; }
        }

        private void DgvImports_SelectionChanged(object sender, EventArgs e)
        {
            if (isLoadingData || dgvImports.SelectedRows.Count == 0) return;

            var row = dgvImports.SelectedRows[0];
            string imID = row.Cells["Import ID"]?.Value?.ToString() ?? "";
            if (string.IsNullOrEmpty(imID)) return;

            isLoadingData = true;
            try
            {
                selectedImIDStr = imID;
                txtImID.Text = imID;

                if (DateTime.TryParse(row.Cells["Date"]?.Value?.ToString(), out DateTime dt))
                    dtpImportDate.Value = dt;

                string status = row.Cells["Status"]?.Value?.ToString() ?? "";
                lblStatusValue.Text = "● " + status;
                lblStatusValue.ForeColor = status == "Confirmed" ? ColorGreen
                                         : status == "Cancelled" ? ColorDanger
                                         : ColorGold;

                var hdr = GetTable("SELECT stID, supID FROM tbImports WHERE ImID=@id",
                    cmd => cmd.Parameters.AddWithValue("@id", Convert.ToInt32(imID)));
                if (hdr.Rows.Count > 0)
                {
                    cboStaff.SelectedValue = Convert.ToInt32(hdr.Rows[0]["stID"]);
                    cboSupplier.SelectedValue = Convert.ToInt32(hdr.Rows[0]["supID"]);
                }

                LoadDetailGridByImID(imID);
            }
            catch (Exception ex) { LogError(ex, "Load selection"); }
            finally { isLoadingData = false; }

            ApplyButtonState();
        }

        private void UpdateImportTotal(string imID)
        {
            int imIDInt = int.Parse(imID);
            RunNonQuery(@"UPDATE tbImports SET Total =
                          (SELECT ISNULL(SUM(Amount),0) FROM tbImportdetail WHERE ImID=@id)
                          WHERE ImID=@id",
                cmd => cmd.Parameters.AddWithValue("@id", imIDInt));
        }

        private void UpdateStatistics()
        {
            try
            {
                var dt = GetTable(@"
                    SELECT 
                        COUNT(*) AS Total,
                        SUM(CASE WHEN Status='Draft' THEN 1 ELSE 0 END) AS Drafts,
                        SUM(CASE WHEN Status='Confirmed' THEN 1 ELSE 0 END) AS Confirmed,
                        ISNULL(SUM(Total), 0) AS TotalValue
                    FROM tbImports");
                if (dt.Rows.Count > 0)
                {
                    cardTotal.Value = Convert.ToInt32(dt.Rows[0]["Total"]).ToString("N0");
                    cardDraft.Value = Convert.ToInt32(dt.Rows[0]["Drafts"]).ToString("N0");
                    cardConfirmed.Value = Convert.ToInt32(dt.Rows[0]["Confirmed"]).ToString("N0");
                    cardValue.Value = "$" + Convert.ToDecimal(dt.Rows[0]["TotalValue"]).ToString("N0");
                }
            }
            catch { }
        }

        /// <summary>
        /// Buttons stay enabled for the correct role. If nothing is selected, the
        /// click handler shows a friendly "select a row first" message instead of
        /// silently doing nothing.
        /// </summary>
        private void ApplyButtonState()
        {
            bool canEdit = Session.CurrentRole == "Admin" || Session.CurrentRole == "Manager";
            bool isAdmin = Session.CurrentRole == "Admin";
            bool hasSelection = !string.IsNullOrEmpty(selectedImIDStr);

            // Save only makes sense when no import is selected (creating a new one).
            btnSave.Enabled = !hasSelection && canEdit;

            // Everything else stays enabled for the role. The click handlers
            // themselves check `selectedImIDStr` and prompt if it's empty.
            btnUpdate.Enabled = canEdit;
            btnDelete.Enabled = isAdmin;
            btnChangeStatus.Enabled = canEdit;
            btnPrint.Enabled = true;
            btnClear.Enabled = true;
            btnAddLine.Enabled = canEdit;
            UpdateRemoveButtonState();
        }

        private bool ValidateHeader()
        {
            if (cboStaff.SelectedValue == null || cboStaff.SelectedValue == DBNull.Value)
            {
                MessageBox.Show("Please select a staff member.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboStaff.Focus();
                return false;
            }
            if (cboSupplier.SelectedValue == null || cboSupplier.SelectedValue == DBNull.Value)
            {
                MessageBox.Show("Please select a supplier.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboSupplier.Focus();
                return false;
            }
            return true;
        }

        private bool ValidateProductEntry()
        {
            if (selectedProCode <= 0)
            {
                MessageBox.Show("Please pick a product from the dropdown.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboProduct.Focus();
                return false;
            }
            if (!decimal.TryParse(txtQty.Text, out decimal q) || q <= 0)
            {
                MessageBox.Show("Enter a valid quantity (> 0).", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQty.Focus();
                return false;
            }
            if (!decimal.TryParse(txtSupplierPrice.Text, out decimal p) || p <= 0)
            {
                MessageBox.Show("Enter a valid supplier price (> 0).", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSupplierPrice.Focus();
                return false;
            }
            return true;
        }

        private bool IsImportEditable(string imID)
        {
            if (!int.TryParse(imID, out int imIDInt)) return false;
            var dt = GetTable("SELECT Status FROM tbImports WHERE ImID=@id",
                cmd => cmd.Parameters.AddWithValue("@id", imIDInt));
            if (dt.Rows.Count == 0) return false;
            string status = dt.Rows[0]["Status"].ToString();
            if (status != "Draft")
            {
                MessageBox.Show($"This import is '{status}' and cannot be modified.", "Locked",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

    }
}