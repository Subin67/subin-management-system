// AddProductForm.cs
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OOAD
{
    /// <summary>
    /// Modal dialog for adding a new product. ProCode is an IDENTITY column, so SQL Server
    /// assigns it on INSERT — this dialog just confirms connectivity on load.
    /// </summary>
    public partial class AddProductForm : Form
    {
        private readonly string connStr;

        public int NewProductCode { get; private set; } = 0;

        public AddProductForm()
        {
            InitializeComponent();

            connStr = ConfigurationManager.ConnectionStrings["OOADConnection"]?.ConnectionString
                ?? @"Server=DESKTOP-MI06FAH\SQLEXPRESS;Database=M1DB2026;Integrated Security=True;";
        }

        private void AddProductForm_Load(object sender, EventArgs e)
        {
            LoadNextCode();
        }

        private void LoadNextCode()
        {
            try
            {
                using (var con = new SqlConnection(connStr))
                {
                    con.Open();
                }
                lblNextCode.Text = "Auto (assigned by database)";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not connect: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblNextCode.Text = "?";
            }
        }

        private void QtyOrPrice_TextChanged(object sender, EventArgs e)
        {
            RecomputeStockValue();
        }

        private void RecomputeStockValue()
        {
            if (int.TryParse(txtQty.Text, out int qty) &&
                decimal.TryParse(txtUPIS.Text, out decimal price))
                lblStockValue.Text = (qty * price).ToString("N2");
            else
                lblStockValue.Text = "0.00";
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        // ═══════════════════════════════════════════════════════════════
        //  Save — validates business rules
        // ═══════════════════════════════════════════════════════════════
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(out string name, out int qty, out decimal upis, out decimal sup))
                return;

            try
            {
                int newCode;
                using (var con = new SqlConnection(connStr))
                {
                    con.Open();

                    // Duplicate name check
                    using (var dup = new SqlCommand(
                        "SELECT COUNT(*) FROM tbProducts WHERE ProName = @n", con))
                    {
                        dup.Parameters.AddWithValue("@n", name);
                        if (Convert.ToInt32(dup.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show(this,
                                "A product with this name already exists.",
                                "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtProName.Focus();
                            return;
                        }
                    }

                    // INSERT without ProCode (SQL Server assigns it), then read the new ID back.
                    using (var cmd = new SqlCommand(
                        @"INSERT INTO tbProducts (ProName, Qty, UPIS, SUP)
                  VALUES (@n, @q, @u, @s);
                  SELECT CAST(SCOPE_IDENTITY() AS INT);", con))
                    {
                        cmd.Parameters.AddWithValue("@n", name);
                        cmd.Parameters.AddWithValue("@q", qty);
                        cmd.Parameters.AddWithValue("@u", upis);
                        cmd.Parameters.AddWithValue("@s", sup);

                        var result = cmd.ExecuteScalar();
                        newCode = result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                    }
                }

                NewProductCode = newCode;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Error saving product: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInputs(out string name, out int qty, out decimal upis, out decimal sup)
        {
            name = txtProName.Text.Trim();
            qty = 0;
            upis = 0;
            sup = 0;

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(this, "Please enter the product name.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProName.Focus();
                return false;
            }

            if (!int.TryParse(txtQty.Text.Trim(), out qty) || qty < 0)
            {
                MessageBox.Show(this, "Quantity must be a whole number, 0 or greater.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQty.Focus();
                return false;
            }

            if (!decimal.TryParse(txtUPIS.Text.Trim(), out upis) || upis <= 0)
            {
                MessageBox.Show(this, "Unit price must be greater than 0.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUPIS.Focus();
                return false;
            }

            if (!decimal.TryParse(txtSUP.Text.Trim(), out sup) || sup < 0)
            {
                MessageBox.Show(this, "Supplier price cannot be negative.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSUP.Focus();
                return false;
            }

            if (sup > upis)
            {
                MessageBox.Show(this,
                    "Supplier price cannot be higher than the unit price - you'd be selling at a loss.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSUP.Focus();
                return false;
            }

            return true;
        }
    }
}
