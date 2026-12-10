using System;
using System.Data;
using System.Windows.Forms;

namespace OOAD
{
    public partial class DashboardForm : Form
    {
        private M1 dbConnection;

        public DashboardForm()
        {
            InitializeComponent();
            LoadDashboardData();
        }

        /// <summary>Reloads every figure. Called by MainForm whenever the dashboard is shown again.</summary>
        public void RefreshData()
        {
            LoadDashboardData();
        }

        private void HeaderRow_Resize(object sender, EventArgs e)
        {
            LayoutHeaderRow();
        }

        private void LayoutHeaderRow()
        {
            if (headerRow == null || btnRefresh == null) return;

            btnRefresh.Location = new System.Drawing.Point(headerRow.Width - btnRefresh.Width, 4);
            lblUpdated.Location = new System.Drawing.Point(btnRefresh.Left - lblUpdated.Width - 16, 4 + (btnRefresh.Height - lblUpdated.Height) / 2);
            lblUpdated.Visible = headerRow.Width >= 520;
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void BtnMgStaff_Click(object sender, EventArgs e) { OpenModule(() => new StaffForm()); }
        private void BtnMgSuppliers_Click(object sender, EventArgs e) { OpenModule(() => new supplierForm()); }
        private void BtnMgProducts_Click(object sender, EventArgs e) { OpenModule(() => new ProductForm()); }
        private void BtnMgCustomers_Click(object sender, EventArgs e) { OpenModule(() => new customerForm()); }
        private void BtnMgOrders_Click(object sender, EventArgs e) { OpenModule(() => new orderForm()); }
        private void BtnMgPayments_Click(object sender, EventArgs e) { OpenModule(() => new paymentForm()); }

        private void OpenModule(Func<Form> create)
        {
            try
            {
                using (Form f = create())
                {
                    Form owner = ParentForm;   // the main form when hosted inside it
                    if (owner != null) f.ShowDialog(owner); else f.ShowDialog();
                }
                LoadDashboardData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening module: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─────────────────────────────────────────────
        //  Data
        // ─────────────────────────────────────────────
        private void LoadDashboardData()
        {
            try
            {
                dbConnection = new M1();
                dbConnection.M1Connection();

                cardRevenue.Value = "$" + Scalar("SELECT ISNULL(SUM(Total), 0) FROM tbOrders").ToString("N2");
                cardOrders.Value = Scalar("SELECT COUNT(*) FROM tbOrders").ToString("N0");
                cardProducts.Value = Scalar("SELECT COUNT(*) FROM tbProducts").ToString("N0");
                cardStock.Value = Scalar("SELECT ISNULL(SUM(Qty), 0) FROM tbProducts").ToString("N0");
                cardSuppliers.Value = Scalar("SELECT COUNT(*) FROM tbSuppliers").ToString("N0");
                cardCustomers.Value = Scalar("SELECT COUNT(*) FROM tbCustomers").ToString("N0");
                cardStaff.Value = Scalar("SELECT COUNT(*) FROM tbStaffs").ToString("N0");
                cardPayroll.Value = "$" + Scalar("SELECT ISNULL(SUM(Salary), 0) FROM tbStaffs").ToString("N0");

                lblUpdated.Text = "Updated " + DateTime.Now.ToString("hh:mm tt");
                LayoutHeaderRow();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                if (dbConnection != null && dbConnection.con != null && dbConnection.con.State == ConnectionState.Open)
                    dbConnection.CloseConnection();
            }
        }

        private decimal Scalar(string sql)
        {
            DataTable dt = dbConnection.GetData(sql);
            if (dt.Rows.Count == 0 || dt.Rows[0][0] == DBNull.Value) return 0;
            return Convert.ToDecimal(dt.Rows[0][0]);
        }
    }
}
