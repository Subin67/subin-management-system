// AddStaffForm.cs
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace OOAD
{
    /// <summary>
    /// Modal dialog for adding a new staff member. Opened from StaffForm's "Add new" button.
    /// </summary>
    public partial class AddStaffForm : Form
    {
        private static readonly Color ColorNavy = Color.FromArgb(15, 23, 42);
        private static readonly Color ColorMuted = Color.FromArgb(100, 116, 139);

        private readonly string connStr;

        /// <summary>ID of the newly inserted staff member, or 0 if not available.</summary>
        public int NewStaffID { get; private set; } = 0;

        public AddStaffForm()
        {
            InitializeComponent();

            connStr = ConfigurationManager.ConnectionStrings["OOADConnection"]?.ConnectionString
                ?? @"Server=DESKTOP-MI06FAH\SQLEXPRESS;Database=M1DB2026;Integrated Security=True;";
        }

        private void AddStaffForm_Load(object sender, EventArgs e)
        {
            cmbGender.SelectedIndex = 0;
            cmbPosition.SelectedIndex = 0;
            dtpDob.Value = DateTime.Now.AddYears(-25);
        }

        private void StatusPanel_Resize(object sender, EventArgs e)
        {
            int gap = 8;
            int w = Math.Max(70, (statusPanel.ClientSize.Width - gap) / 2);
            rbActive.SetBounds(0, 0, w, 40);
            rbStopped.SetBounds(w + gap, 0, w, 40);
        }

        private void StatusToggle_CheckedChanged(object sender, EventArgs e)
        {
            var b = (RadioButton)sender;
            b.ForeColor = b.Checked ? Color.White : ColorMuted;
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
                int newID;
                using (var con = new SqlConnection(connStr))
                {
                    con.Open();

                    using (var cmd = new SqlCommand(
                        @"INSERT INTO tbStaffs (FullName, Gen, Dob, Position, Salary, Stopwork)
                          OUTPUT INSERTED.stID
                          VALUES (@name, @gen, @dob, @pos, @sal, @stop)", con))
                    {
                        cmd.Parameters.AddWithValue("@name", txtFullName.Text.Trim());
                        cmd.Parameters.AddWithValue("@gen", GetGenderCode());
                        cmd.Parameters.AddWithValue("@dob", dtpDob.Value.Date);
                        cmd.Parameters.AddWithValue("@pos", cmbPosition.Text);
                        cmd.Parameters.AddWithValue("@sal", decimal.Parse(txtSalary.Text));
                        cmd.Parameters.AddWithValue("@stop", rbStopped.Checked);
                        newID = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }

                NewStaffID = newID;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Error saving staff: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetGenderCode() =>
            cmbGender.SelectedIndex == 0 ? "M" : cmbGender.SelectedIndex == 1 ? "F" : "O";

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show(this, "Please enter the staff name.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return false;
            }

            if (!decimal.TryParse(txtSalary.Text, out decimal salary) || salary <= 0)
            {
                MessageBox.Show(this, "Please enter a valid salary amount.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSalary.Focus();
                return false;
            }

            if (dtpDob.Value > DateTime.Now.AddYears(-15))
            {
                MessageBox.Show(this, "Staff must be at least 15 years old.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpDob.Focus();
                return false;
            }

            return true;
        }
    }
}
