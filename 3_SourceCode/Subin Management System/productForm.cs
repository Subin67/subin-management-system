// ProductForm.cs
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
    public partial class ProductForm : Form, IEmbeddableView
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
        private bool isLoadingData;
        private int currentProCode = 0;

        // Stats

        public event Action RequestClose;

        public ProductForm()
        {
            InitializeComponent();
            LayoutHeaderRow();

            connStr =
    ConfigurationManager.ConnectionStrings["OOADConnection"]?.ConnectionString
    ?? @"Server=localhost\SQLEXPRESS;Database=M1DB2026;Integrated Security=True;";

            SetupEvents();
            LoadProductList();
            UpdateStatistics();
            ClearForm();
        }

        public void RefreshView()
        {
            LoadProductList();
            UpdateStatistics();
        }

        // ─────────────────────────────────────────────
        //  Layout handlers (hooked up in productForm.Designer.cs)
        // ─────────────────────────────────────────────
        private void headerRow_Resize(object sender, EventArgs e)
        {
            LayoutHeaderRow();
        }

        private void listHeader_Resize(object sender, EventArgs e)
        {
            lblProductList.Location = new Point(0, 12);
            btnSearch.Location = new Point(Math.Max(0, listHeader.Width - btnSearch.Width), 4);
            int sw = Math.Max(140, Math.Min(240, listHeader.Width - lblProductList.Width - btnSearch.Width - 40));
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
            btnClear.Click += (s, e) => ClearForm();
            btnImport.Click += BtnImport_Click;
            btnExport.Click += BtnExport_Click;
            btnSearch.Click += (s, e) => LoadProductList(txtSearch.Text.Trim());

            txtSearch.KeyPress += (s, e) =>
            {
                if (e.KeyChar == (char)Keys.Enter) { e.Handled = true; LoadProductList(txtSearch.Text.Trim()); }
            };
            dgvProducts.SelectionChanged += DgvProducts_SelectionChanged;
            dgvProducts.DataError += (s, e) => e.ThrowException = false;

            txtQty.TextChanged += (s, e) => UpdateStockValue();
            txtUPIS.TextChanged += (s, e) => UpdateStockValue();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (var dialog = new AddProductForm())
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    LoadProductList();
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

        private void LoadProductList(string search = "")
        {
            try
            {
                isLoadingData = true;
                string sql = @"
                    SELECT ProCode AS Code, ProName AS Name, Qty AS Quantity,
                           UPIS AS [Unit Price], SUP AS [Supplier Price]
                    FROM tbProducts
                    WHERE (@search = ''
                        OR CAST(ProCode AS VARCHAR) LIKE '%' + @search + '%'
                        OR ProName LIKE '%' + @search + '%')
                    ORDER BY ProCode";

                var dt = GetTable(sql, cmd => cmd.Parameters.AddWithValue("@search", search ?? ""));
                dgvProducts.DataSource = dt;

                if (dgvProducts.Columns["Unit Price"] != null)
                {
                    dgvProducts.Columns["Unit Price"].DefaultCellStyle.Format = "N2";
                    dgvProducts.Columns["Unit Price"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dgvProducts.Columns["Supplier Price"] != null)
                {
                    dgvProducts.Columns["Supplier Price"].DefaultCellStyle.Format = "N2";
                    dgvProducts.Columns["Supplier Price"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dgvProducts.Columns["Quantity"] != null)
                    dgvProducts.Columns["Quantity"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                if (dgvProducts.Columns["Code"] != null) dgvProducts.Columns["Code"].FillWeight = 60;

                lblProductList.Text = "Product list  (" + dt.Rows.Count + ")";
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

        private void LoadProductDetails(string proCode)
        {
            try
            {
                var dt = GetTable("SELECT * FROM tbProducts WHERE ProCode = @code",
                    cmd => cmd.Parameters.AddWithValue("@code", Convert.ToInt32(proCode)));

                if (dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];
                    currentProCode = Convert.ToInt32(row["ProCode"]);
                    txtProCode.Text = row["ProCode"].ToString();
                    txtProName.Text = row["ProName"].ToString();
                    txtQty.Text = Convert.ToInt32(row["Qty"]).ToString();
                    txtUPIS.Text = Convert.ToDecimal(row["UPIS"]).ToString("N2");
                    txtSUP.Text = Convert.ToDecimal(row["SUP"]).ToString("N2");
                    UpdateStockValue();

                    btnSave.Enabled = false;
                    btnUpdate.Enabled = true;
                    btnDelete.Enabled = true;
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
                        ISNULL(SUM(Qty * UPIS), 0) AS TotalValue,
                        ISNULL(AVG(UPIS), 0) AS AvgPrice,
                        SUM(CASE WHEN ISNULL(Qty, 0) = 0 THEN 1 ELSE 0 END) AS OutOfStock
                    FROM tbProducts");

                if (dt.Rows.Count > 0)
                {
                    cardTotal.Value = Convert.ToInt32(dt.Rows[0]["Total"]).ToString("N0");
                    cardStockValue.Value = "$" + Convert.ToDecimal(dt.Rows[0]["TotalValue"]).ToString("N0");
                    cardAvgPrice.Value = "$" + Convert.ToDecimal(dt.Rows[0]["AvgPrice"]).ToString("N2");
                    cardOutOfStock.Value = Convert.ToInt32(dt.Rows[0]["OutOfStock"]).ToString("N0");
                }
            }
            catch { }
        }

        private void UpdateStockValue()
        {
            if (int.TryParse(txtQty.Text, out int qty) &&
                decimal.TryParse(txtUPIS.Text, out decimal price) && qty >= 0 && price >= 0)
                txtStockValue.Text = (qty * price).ToString("N2");
            else
                txtStockValue.Text = "0.00";
        }

        private void ClearForm()
        {
            currentProCode = 0;
            txtProCode.Clear();
            txtProName.Clear();
            txtQty.Text = "0";
            txtUPIS.Text = "0.00";
            txtSUP.Text = "0.00";
            txtStockValue.Text = "0.00";
            txtProName.Focus();

            btnSave.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
        }

        // ─────────────────────────────────────────────
        //  Validation
        // ─────────────────────────────────────────────
        private bool ValidateInput(out string name, out int qty, out decimal upis, out decimal sup)
        {
            name = txtProName.Text.Trim();
            qty = 0; upis = 0; sup = 0;

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter a product name.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProName.Focus();
                return false;
            }
            if (!int.TryParse(txtQty.Text, out qty) || qty < 0)
            {
                MessageBox.Show("Quantity must be a whole number, 0 or greater.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQty.Focus();
                return false;
            }
            if (!decimal.TryParse(txtUPIS.Text, out upis) || upis <= 0)
            {
                MessageBox.Show("Unit price must be greater than 0.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUPIS.Focus();
                return false;
            }
            if (!decimal.TryParse(txtSUP.Text, out sup) || sup < 0)
            {
                MessageBox.Show("Supplier price cannot be negative.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSUP.Focus();
                return false;
            }
            if (sup > upis)
            {
                MessageBox.Show("Supplier price cannot be higher than the unit price — you'd sell at a loss.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSUP.Focus();
                return false;
            }
            return true;
        }

        private int GetNextProductID()
        {
            var dt = GetTable("SELECT ISNULL(MAX(ProCode), 0) + 1 FROM tbProducts");
            return Convert.ToInt32(dt.Rows[0][0]);
        }

        // ─────────────────────────────────────────────
        //  CRUD
        // ─────────────────────────────────────────────
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out string name, out int qty, out decimal upis, out decimal sup)) return;

            if (MessageBox.Show($"Add new product?\n\nName: {name}", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                int newCode;
                using (var con = GetConn())
                using (var cmd = new SqlCommand(
                    @"INSERT INTO tbProducts (ProName, Qty, UPIS, SUP)
              VALUES (@n, @q, @u, @s);
              SELECT CAST(SCOPE_IDENTITY() AS INT);", con))
                {
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@q", qty);
                    cmd.Parameters.AddWithValue("@u", upis);
                    cmd.Parameters.AddWithValue("@s", sup);

                    con.Open();
                    var result = cmd.ExecuteScalar();
                    newCode = result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                }

                MessageBox.Show($"Product added.\n\nCode: {newCode}", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadProductList();
                ClearForm();
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (currentProCode == 0)
            {
                MessageBox.Show("Select a product to update.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateInput(out string name, out int qty, out decimal upis, out decimal sup)) return;

            var dup = GetTable("SELECT COUNT(*) FROM tbProducts WHERE ProName = @n AND ProCode <> @c",
                cmd => { cmd.Parameters.AddWithValue("@n", name); cmd.Parameters.AddWithValue("@c", currentProCode); });
            if (Convert.ToInt32(dup.Rows[0][0]) > 0 &&
                MessageBox.Show($"Another product is already named '{name}'. Continue?",
                    "Duplicate name", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            if (MessageBox.Show($"Update {name}?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                RunNonQuery(@"UPDATE tbProducts
                              SET ProName=@n, Qty=@q, UPIS=@u, SUP=@s
                              WHERE ProCode=@c",
                    cmd =>
                    {
                        cmd.Parameters.AddWithValue("@c", currentProCode);
                        cmd.Parameters.AddWithValue("@n", name);
                        cmd.Parameters.AddWithValue("@q", qty);
                        cmd.Parameters.AddWithValue("@u", upis);
                        cmd.Parameters.AddWithValue("@s", sup);
                    });

                MessageBox.Show("Product updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProductList();
                ClearForm();
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (currentProCode == 0)
            {
                MessageBox.Show("Select a product to delete.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var refs = GetTable(@"
                    SELECT 
                        (SELECT COUNT(*) FROM tbImportDetail WHERE ProCode = @c) +
                        (SELECT COUNT(*) FROM tbOrderDetail  WHERE ProCode = @c) AS RefCount",
                    cmd => cmd.Parameters.AddWithValue("@c", currentProCode));

                int count = Convert.ToInt32(refs.Rows[0]["RefCount"]);
                if (count > 0 &&
                    MessageBox.Show(
                        $"This product is referenced in {count} import/order line(s).\n" +
                        "Deleting it may break those records. Continue anyway?",
                        "Referenced product", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;
            }
            catch { /* If the tables don't exist yet, skip the check. */ }

            if (MessageBox.Show($"Delete {txtProName.Text}?\nThis cannot be undone.",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                RunNonQuery("DELETE FROM tbProducts WHERE ProCode = @c",
                    cmd => cmd.Parameters.AddWithValue("@c", currentProCode));

                MessageBox.Show("Product deleted.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProductList();
                ClearForm();
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (isLoadingData || dgvProducts.SelectedRows.Count == 0) return;
            string proCode = dgvProducts.SelectedRows[0].Cells["Code"]?.Value?.ToString() ?? "";
            if (!string.IsNullOrEmpty(proCode)) LoadProductDetails(proCode);
        }

        // ─────────────────────────────────────────────
        //  Import / Export
        // ─────────────────────────────────────────────
        private void BtnImport_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "CSV Files|*.csv";
                if (ofd.ShowDialog() == DialogResult.OK)
                    ImportProductsFromCSV(ofd.FileName);
            }
        }

        private void ImportProductsFromCSV(string filePath)
        {
            try
            {
                progressBar.Visible = lblImportStatus.Visible = true;
                progressBar.Value = 5;
                lblImportStatus.Text = "Reading CSV...";

                var lines = File.ReadAllLines(filePath);
                if (lines.Length == 0) throw new Exception("File empty");

                progressBar.Value = 20;
                int imported = 0, skipped = 0, duplicates = 0;

                for (int i = 1; i < lines.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(lines[i])) continue;

                    var parts = lines[i].Split(',');
                    if (parts.Length < 4) { skipped++; continue; }

                    try
                    {
                        string codeText = parts[0].Trim('"').Trim();
                        string name = parts[1].Trim('"').Trim();
                        int qty = int.Parse(parts[2].Trim('"').Trim());
                        decimal price = decimal.Parse(parts[3].Trim('"').Trim());
                        decimal sup = parts.Length >= 5 ? decimal.Parse(parts[4].Trim('"').Trim()) : 0m;

                        if (qty < 0 || price <= 0 || sup < 0 || sup > price) { skipped++; continue; }

                        var dup = GetTable("SELECT COUNT(*) FROM tbProducts WHERE ProName = @n",
                            cmd => cmd.Parameters.AddWithValue("@n", name));
                        if (Convert.ToInt32(dup.Rows[0][0]) > 0) { duplicates++; continue; }

                        RunNonQuery(@"INSERT INTO tbProducts (ProName, Qty, UPIS, SUP)
              VALUES (@n, @q, @u, @s)",
    cmd =>
    {
        cmd.Parameters.AddWithValue("@n", name);
        cmd.Parameters.AddWithValue("@q", qty);
        cmd.Parameters.AddWithValue("@u", price);
        cmd.Parameters.AddWithValue("@s", sup);
    });
                        imported++;
                    }
                    catch { skipped++; }

                    progressBar.Value = 20 + (int)((double)i / lines.Length * 70);
                }

                progressBar.Value = 100;
                lblImportStatus.Text = $"Added {imported}  ·  Skipped {skipped}  ·  Duplicates {duplicates}";
                MessageBox.Show(
                    $"Import complete.\n\nAdded: {imported}\nSkipped (bad row): {skipped}\nDuplicates: {duplicates}",
                    "Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProductList();
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                var timer = new Timer { Interval = 3000 };
                timer.Tick += (s, args) => { progressBar.Visible = lblImportStatus.Visible = false; timer.Stop(); };
                timer.Start();
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (dgvProducts.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV Files|*.csv";
                sfd.FileName = $"Products_Export_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                    ExportToCSV(sfd.FileName);
            }
        }

        private void ExportToCSV(string filePath)
        {
            try
            {
                using (var writer = new StreamWriter(filePath))
                {
                    writer.WriteLine("Code,Name,Quantity,UnitPrice,SupplierPrice");
                    foreach (DataGridViewRow row in dgvProducts.Rows)
                    {
                        if (row.IsNewRow) continue;
                        writer.WriteLine(
                            $"{row.Cells["Code"]?.Value}," +
                            $"\"{row.Cells["Name"]?.Value?.ToString()?.Replace("\"", "\"\"")}\"," +
                            $"{row.Cells["Quantity"]?.Value}," +
                            $"{row.Cells["Unit Price"]?.Value}," +
                            $"{row.Cells["Supplier Price"]?.Value}");
                    }
                }
                MessageBox.Show($"Exported to:\n{filePath}", "Complete",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}