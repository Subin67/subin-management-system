// AddSupplierForm.cs
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OOAD
{
    /// <summary>
    /// Modal dialog for adding a new supplier. Opened from supplierForm's "Add new" button.
    /// </summary>
    public partial class AddSupplierForm : Form
    {
        private readonly string connStr;

        /// <summary>Exposed so the caller can write an audit entry with the new ID if desired.</summary>
        public int NewSupplierID { get; private set; } = 0;

        public AddSupplierForm()
        {
            InitializeComponent();

            connStr = ConfigurationManager.ConnectionStrings["OOADConnection"]?.ConnectionString
                ?? @"Server=DESKTOP-MI06FAH\SQLEXPRESS;Database=M1DB2026;Integrated Security=True;";
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        // ═══════════════════════════════════════════════════════════════
        //  Save
        // ═══════════════════════════════════════════════════════════════
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("InSupplier", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Supplier", txtCompanyName.Text.Trim());
                    cmd.Parameters.AddWithValue("@SupAdd", txtAddress.Text.Trim());
                    cmd.Parameters.AddWithValue("@SupCon", txtContact.Text.Trim());

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Error saving supplier: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtCompanyName.Text))
            {
                MessageBox.Show(this, "Please enter the company name.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCompanyName.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show(this, "Please enter the address.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAddress.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtContact.Text))
            {
                MessageBox.Show(this, "Please enter contact information.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContact.Focus();
                return false;
            }
            return true;
        }
    }
}
