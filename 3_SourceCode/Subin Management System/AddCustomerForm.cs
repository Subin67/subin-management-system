// AddCustomerForm.cs
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OOAD
{
    /// <summary>
    /// Modal dialog for adding a new customer. cusID is an IDENTITY column, so SQL Server
    /// assigns it on INSERT — this dialog just confirms connectivity on load.
    /// </summary>
    public partial class AddCustomerForm : Form
    {
        private readonly string connStr;

        public int NewCustomerID { get; private set; } = 0;

        public AddCustomerForm()
        {
            InitializeComponent();

            connStr = ConfigurationManager.ConnectionStrings["OOADConnection"]?.ConnectionString
                ?? @"Server=DESKTOP-MI06FAH\SQLEXPRESS;Database=M1DB2026;Integrated Security=True;";
        }

        private void AddCustomerForm_Load(object sender, EventArgs e)
        {
            LoadNextID();
        }

        private void LoadNextID()
        {
            try
            {
                using (var con = new SqlConnection(connStr)) { con.Open(); }
                lblNextCode.Text = "Auto (assigned by database)";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not connect: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblNextCode.Text = "?";
            }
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
            if (!ValidateInputs(out string name, out string contact)) return;

            try
            {
                int newID;
                using (var con = new SqlConnection(connStr))
                {
                    con.Open();

                    // Duplicate name check
                    using (var dup = new SqlCommand(
                        "SELECT COUNT(*) FROM tbCustomers WHERE cusName = @n", con))
                    {
                        dup.Parameters.AddWithValue("@n", name);
                        if (Convert.ToInt32(dup.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show(this,
                                "A customer with this name already exists.",
                                "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtName.Focus();
                            return;
                        }
                    }

                    // INSERT without cusID — SQL Server assigns it via IDENTITY.
                    using (var cmd = new SqlCommand(
                        @"INSERT INTO tbCustomers (cusName, cusContact)
                  VALUES (@n, @c);
                  SELECT CAST(SCOPE_IDENTITY() AS INT);", con))
                    {
                        cmd.Parameters.AddWithValue("@n", name);
                        cmd.Parameters.AddWithValue("@c", contact);

                        var result = cmd.ExecuteScalar();
                        newID = result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                    }
                }

                NewCustomerID = newID;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Error saving customer: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInputs(out string name, out string contact)
        {
            name = txtName.Text.Trim();
            contact = txtContact.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(this, "Please enter the customer name.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(contact))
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
