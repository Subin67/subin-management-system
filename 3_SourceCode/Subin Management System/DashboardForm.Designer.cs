namespace OOAD
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.scrollPanel = new System.Windows.Forms.Panel();
            this.headerRow = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.lblUpdated = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.sales = new OOAD.CardGrid();
            this.cardRevenue = new OOAD.StatCardDetailed();
            this.cardOrders = new OOAD.StatCardDetailed();
            this.headingSales = new System.Windows.Forms.Label();
            this.inventory = new OOAD.CardGrid();
            this.cardProducts = new OOAD.StatCardDetailed();
            this.cardStock = new OOAD.StatCardDetailed();
            this.cardSuppliers = new OOAD.StatCardDetailed();
            this.headingInventory = new System.Windows.Forms.Label();
            this.people = new OOAD.CardGrid();
            this.cardCustomers = new OOAD.StatCardDetailed();
            this.cardStaff = new OOAD.StatCardDetailed();
            this.cardPayroll = new OOAD.StatCardDetailed();
            this.headingPeople = new System.Windows.Forms.Label();
            this.actions = new OOAD.CardGrid();
            this.btnMgStaff = new System.Windows.Forms.Button();
            this.btnMgSuppliers = new System.Windows.Forms.Button();
            this.btnMgProducts = new System.Windows.Forms.Button();
            this.btnMgCustomers = new System.Windows.Forms.Button();
            this.btnMgOrders = new System.Windows.Forms.Button();
            this.btnMgPayments = new System.Windows.Forms.Button();
            this.headingActions = new System.Windows.Forms.Label();
            this.scrollPanel.SuspendLayout();
            this.headerRow.SuspendLayout();
            this.sales.SuspendLayout();
            this.inventory.SuspendLayout();
            this.people.SuspendLayout();
            this.actions.SuspendLayout();
            this.SuspendLayout();
            //
            // scrollPanel
            //
            this.scrollPanel.AutoScroll = true;
            this.scrollPanel.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.scrollPanel.Controls.Add(this.actions);
            this.scrollPanel.Controls.Add(this.headingActions);
            this.scrollPanel.Controls.Add(this.people);
            this.scrollPanel.Controls.Add(this.headingPeople);
            this.scrollPanel.Controls.Add(this.inventory);
            this.scrollPanel.Controls.Add(this.headingInventory);
            this.scrollPanel.Controls.Add(this.sales);
            this.scrollPanel.Controls.Add(this.headingSales);
            this.scrollPanel.Controls.Add(this.headerRow);
            this.scrollPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.scrollPanel.Location = new System.Drawing.Point(0, 0);
            this.scrollPanel.Name = "scrollPanel";
            this.scrollPanel.Padding = new System.Windows.Forms.Padding(28, 20, 28, 24);
            this.scrollPanel.Size = new System.Drawing.Size(1100, 720);
            this.scrollPanel.TabIndex = 0;
            //
            // headerRow
            //
            this.headerRow.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.headerRow.Controls.Add(this.lblTitle);
            this.headerRow.Controls.Add(this.lblSub);
            this.headerRow.Controls.Add(this.lblUpdated);
            this.headerRow.Controls.Add(this.btnRefresh);
            this.headerRow.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerRow.Height = 64;
            this.headerRow.Location = new System.Drawing.Point(28, 20);
            this.headerRow.Name = "headerRow";
            this.headerRow.Size = new System.Drawing.Size(1044, 64);
            this.headerRow.TabIndex = 0;
            this.headerRow.Resize += new System.EventHandler(this.HeaderRow_Resize);
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 20F);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(120, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Dashboard";
            //
            // lblSub
            //
            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSub.Location = new System.Drawing.Point(2, 40);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(160, 17);
            this.lblSub.TabIndex = 1;
            this.lblSub.Text = "A snapshot of your business";
            //
            // lblUpdated
            //
            this.lblUpdated.AutoSize = true;
            this.lblUpdated.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUpdated.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblUpdated.Location = new System.Drawing.Point(848, 4);
            this.lblUpdated.Name = "lblUpdated";
            this.lblUpdated.Size = new System.Drawing.Size(100, 15);
            this.lblUpdated.TabIndex = 2;
            //
            // btnRefresh
            //
            this.btnRefresh.BackColor = System.Drawing.Color.White;
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnRefresh.FlatAppearance.BorderSize = 1;
            this.btnRefresh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 251, 235);
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnRefresh.Location = new System.Drawing.Point(948, 4);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(96, 36);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);
            //
            // sales
            //
            this.sales.CardHeight = 104;
            this.sales.Controls.Add(this.cardRevenue);
            this.sales.Controls.Add(this.cardOrders);
            this.sales.Dock = System.Windows.Forms.DockStyle.Top;
            this.sales.Location = new System.Drawing.Point(28, 128);
            this.sales.MaxColumns = 4;
            this.sales.MinCardWidth = 250;
            this.sales.Name = "sales";
            this.sales.Size = new System.Drawing.Size(1044, 104);
            this.sales.TabIndex = 2;
            //
            // cardRevenue
            //
            this.cardRevenue.Description = "From all orders";
            this.cardRevenue.Featured = true;
            this.cardRevenue.Location = new System.Drawing.Point(0, 0);
            this.cardRevenue.Name = "cardRevenue";
            this.cardRevenue.Size = new System.Drawing.Size(514, 104);
            this.cardRevenue.TabIndex = 0;
            this.cardRevenue.Title = "Total revenue";
            this.cardRevenue.Value = "-";
            //
            // cardOrders
            //
            this.cardOrders.Description = "Orders placed";
            this.cardOrders.Location = new System.Drawing.Point(530, 0);
            this.cardOrders.Name = "cardOrders";
            this.cardOrders.Size = new System.Drawing.Size(514, 104);
            this.cardOrders.TabIndex = 1;
            this.cardOrders.Title = "Orders";
            this.cardOrders.Value = "-";
            //
            // headingSales
            //
            this.headingSales.Dock = System.Windows.Forms.DockStyle.Top;
            this.headingSales.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.headingSales.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.headingSales.Height = 44;
            this.headingSales.Location = new System.Drawing.Point(28, 84);
            this.headingSales.Name = "headingSales";
            this.headingSales.Padding = new System.Windows.Forms.Padding(2, 0, 0, 8);
            this.headingSales.Size = new System.Drawing.Size(1044, 44);
            this.headingSales.TabIndex = 1;
            this.headingSales.Text = "Sales";
            this.headingSales.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // inventory
            //
            this.inventory.CardHeight = 104;
            this.inventory.Controls.Add(this.cardProducts);
            this.inventory.Controls.Add(this.cardStock);
            this.inventory.Controls.Add(this.cardSuppliers);
            this.inventory.Dock = System.Windows.Forms.DockStyle.Top;
            this.inventory.Location = new System.Drawing.Point(28, 276);
            this.inventory.MaxColumns = 4;
            this.inventory.MinCardWidth = 250;
            this.inventory.Name = "inventory";
            this.inventory.Size = new System.Drawing.Size(1044, 104);
            this.inventory.TabIndex = 4;
            //
            // cardProducts
            //
            this.cardProducts.Description = "In inventory";
            this.cardProducts.Location = new System.Drawing.Point(0, 0);
            this.cardProducts.Name = "cardProducts";
            this.cardProducts.Size = new System.Drawing.Size(338, 104);
            this.cardProducts.TabIndex = 0;
            this.cardProducts.Title = "Products";
            this.cardProducts.Value = "-";
            //
            // cardStock
            //
            this.cardStock.Description = "Total items in stock";
            this.cardStock.Location = new System.Drawing.Point(354, 0);
            this.cardStock.Name = "cardStock";
            this.cardStock.Size = new System.Drawing.Size(338, 104);
            this.cardStock.TabIndex = 1;
            this.cardStock.Title = "Stock quantity";
            this.cardStock.Value = "-";
            //
            // cardSuppliers
            //
            this.cardSuppliers.Description = "Registered suppliers";
            this.cardSuppliers.Location = new System.Drawing.Point(708, 0);
            this.cardSuppliers.Name = "cardSuppliers";
            this.cardSuppliers.Size = new System.Drawing.Size(336, 104);
            this.cardSuppliers.TabIndex = 2;
            this.cardSuppliers.Title = "Suppliers";
            this.cardSuppliers.Value = "-";
            //
            // headingInventory
            //
            this.headingInventory.Dock = System.Windows.Forms.DockStyle.Top;
            this.headingInventory.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.headingInventory.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.headingInventory.Height = 44;
            this.headingInventory.Location = new System.Drawing.Point(28, 232);
            this.headingInventory.Name = "headingInventory";
            this.headingInventory.Padding = new System.Windows.Forms.Padding(2, 0, 0, 8);
            this.headingInventory.Size = new System.Drawing.Size(1044, 44);
            this.headingInventory.TabIndex = 3;
            this.headingInventory.Text = "Inventory";
            this.headingInventory.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // people
            //
            this.people.CardHeight = 104;
            this.people.Controls.Add(this.cardCustomers);
            this.people.Controls.Add(this.cardStaff);
            this.people.Controls.Add(this.cardPayroll);
            this.people.Dock = System.Windows.Forms.DockStyle.Top;
            this.people.Location = new System.Drawing.Point(28, 424);
            this.people.MaxColumns = 4;
            this.people.MinCardWidth = 250;
            this.people.Name = "people";
            this.people.Size = new System.Drawing.Size(1044, 104);
            this.people.TabIndex = 6;
            //
            // cardCustomers
            //
            this.cardCustomers.Description = "Registered customers";
            this.cardCustomers.Location = new System.Drawing.Point(0, 0);
            this.cardCustomers.Name = "cardCustomers";
            this.cardCustomers.Size = new System.Drawing.Size(338, 104);
            this.cardCustomers.TabIndex = 0;
            this.cardCustomers.Title = "Customers";
            this.cardCustomers.Value = "-";
            //
            // cardStaff
            //
            this.cardStaff.Description = "Active employees";
            this.cardStaff.Location = new System.Drawing.Point(354, 0);
            this.cardStaff.Name = "cardStaff";
            this.cardStaff.Size = new System.Drawing.Size(338, 104);
            this.cardStaff.TabIndex = 1;
            this.cardStaff.Title = "Staff";
            this.cardStaff.Value = "-";
            //
            // cardPayroll
            //
            this.cardPayroll.Description = "Total staff salary";
            this.cardPayroll.Location = new System.Drawing.Point(708, 0);
            this.cardPayroll.Name = "cardPayroll";
            this.cardPayroll.Size = new System.Drawing.Size(336, 104);
            this.cardPayroll.TabIndex = 2;
            this.cardPayroll.Title = "Monthly payroll";
            this.cardPayroll.Value = "-";
            //
            // headingPeople
            //
            this.headingPeople.Dock = System.Windows.Forms.DockStyle.Top;
            this.headingPeople.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.headingPeople.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.headingPeople.Height = 44;
            this.headingPeople.Location = new System.Drawing.Point(28, 380);
            this.headingPeople.Name = "headingPeople";
            this.headingPeople.Padding = new System.Windows.Forms.Padding(2, 0, 0, 8);
            this.headingPeople.Size = new System.Drawing.Size(1044, 44);
            this.headingPeople.TabIndex = 5;
            this.headingPeople.Text = "People";
            this.headingPeople.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // actions
            //
            this.actions.CardHeight = 44;
            this.actions.Controls.Add(this.btnMgStaff);
            this.actions.Controls.Add(this.btnMgSuppliers);
            this.actions.Controls.Add(this.btnMgProducts);
            this.actions.Controls.Add(this.btnMgCustomers);
            this.actions.Controls.Add(this.btnMgOrders);
            this.actions.Controls.Add(this.btnMgPayments);
            this.actions.Dock = System.Windows.Forms.DockStyle.Top;
            this.actions.Location = new System.Drawing.Point(28, 572);
            this.actions.MaxColumns = 6;
            this.actions.MinCardWidth = 190;
            this.actions.Name = "actions";
            this.actions.Size = new System.Drawing.Size(1044, 44);
            this.actions.TabIndex = 8;
            //
            // btnMgStaff
            //
            this.btnMgStaff.BackColor = System.Drawing.Color.White;
            this.btnMgStaff.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMgStaff.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnMgStaff.FlatAppearance.BorderSize = 1;
            this.btnMgStaff.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 251, 235);
            this.btnMgStaff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMgStaff.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnMgStaff.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnMgStaff.Location = new System.Drawing.Point(0, 0);
            this.btnMgStaff.Name = "btnMgStaff";
            this.btnMgStaff.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnMgStaff.Size = new System.Drawing.Size(164, 44);
            this.btnMgStaff.TabIndex = 0;
            this.btnMgStaff.Text = "Manage staff";
            this.btnMgStaff.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMgStaff.UseVisualStyleBackColor = false;
            this.btnMgStaff.Click += new System.EventHandler(this.BtnMgStaff_Click);
            //
            // btnMgSuppliers
            //
            this.btnMgSuppliers.BackColor = System.Drawing.Color.White;
            this.btnMgSuppliers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMgSuppliers.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnMgSuppliers.FlatAppearance.BorderSize = 1;
            this.btnMgSuppliers.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 251, 235);
            this.btnMgSuppliers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMgSuppliers.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnMgSuppliers.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnMgSuppliers.Location = new System.Drawing.Point(180, 0);
            this.btnMgSuppliers.Name = "btnMgSuppliers";
            this.btnMgSuppliers.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnMgSuppliers.Size = new System.Drawing.Size(164, 44);
            this.btnMgSuppliers.TabIndex = 1;
            this.btnMgSuppliers.Text = "Manage suppliers";
            this.btnMgSuppliers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMgSuppliers.UseVisualStyleBackColor = false;
            this.btnMgSuppliers.Click += new System.EventHandler(this.BtnMgSuppliers_Click);
            //
            // btnMgProducts
            //
            this.btnMgProducts.BackColor = System.Drawing.Color.White;
            this.btnMgProducts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMgProducts.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnMgProducts.FlatAppearance.BorderSize = 1;
            this.btnMgProducts.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 251, 235);
            this.btnMgProducts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMgProducts.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnMgProducts.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnMgProducts.Location = new System.Drawing.Point(360, 0);
            this.btnMgProducts.Name = "btnMgProducts";
            this.btnMgProducts.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnMgProducts.Size = new System.Drawing.Size(164, 44);
            this.btnMgProducts.TabIndex = 2;
            this.btnMgProducts.Text = "Manage products";
            this.btnMgProducts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMgProducts.UseVisualStyleBackColor = false;
            this.btnMgProducts.Click += new System.EventHandler(this.BtnMgProducts_Click);
            //
            // btnMgCustomers
            //
            this.btnMgCustomers.BackColor = System.Drawing.Color.White;
            this.btnMgCustomers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMgCustomers.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnMgCustomers.FlatAppearance.BorderSize = 1;
            this.btnMgCustomers.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 251, 235);
            this.btnMgCustomers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMgCustomers.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnMgCustomers.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnMgCustomers.Location = new System.Drawing.Point(540, 0);
            this.btnMgCustomers.Name = "btnMgCustomers";
            this.btnMgCustomers.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnMgCustomers.Size = new System.Drawing.Size(164, 44);
            this.btnMgCustomers.TabIndex = 3;
            this.btnMgCustomers.Text = "Manage customers";
            this.btnMgCustomers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMgCustomers.UseVisualStyleBackColor = false;
            this.btnMgCustomers.Click += new System.EventHandler(this.BtnMgCustomers_Click);
            //
            // btnMgOrders
            //
            this.btnMgOrders.BackColor = System.Drawing.Color.White;
            this.btnMgOrders.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMgOrders.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnMgOrders.FlatAppearance.BorderSize = 1;
            this.btnMgOrders.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 251, 235);
            this.btnMgOrders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMgOrders.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnMgOrders.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnMgOrders.Location = new System.Drawing.Point(720, 0);
            this.btnMgOrders.Name = "btnMgOrders";
            this.btnMgOrders.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnMgOrders.Size = new System.Drawing.Size(164, 44);
            this.btnMgOrders.TabIndex = 4;
            this.btnMgOrders.Text = "Manage orders";
            this.btnMgOrders.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMgOrders.UseVisualStyleBackColor = false;
            this.btnMgOrders.Click += new System.EventHandler(this.BtnMgOrders_Click);
            //
            // btnMgPayments
            //
            this.btnMgPayments.BackColor = System.Drawing.Color.White;
            this.btnMgPayments.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMgPayments.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnMgPayments.FlatAppearance.BorderSize = 1;
            this.btnMgPayments.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 251, 235);
            this.btnMgPayments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMgPayments.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnMgPayments.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnMgPayments.Location = new System.Drawing.Point(900, 0);
            this.btnMgPayments.Name = "btnMgPayments";
            this.btnMgPayments.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnMgPayments.Size = new System.Drawing.Size(144, 44);
            this.btnMgPayments.TabIndex = 5;
            this.btnMgPayments.Text = "Manage payments";
            this.btnMgPayments.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMgPayments.UseVisualStyleBackColor = false;
            this.btnMgPayments.Click += new System.EventHandler(this.BtnMgPayments_Click);
            //
            // headingActions
            //
            this.headingActions.Dock = System.Windows.Forms.DockStyle.Top;
            this.headingActions.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.headingActions.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.headingActions.Height = 44;
            this.headingActions.Location = new System.Drawing.Point(28, 528);
            this.headingActions.Name = "headingActions";
            this.headingActions.Padding = new System.Windows.Forms.Padding(2, 0, 0, 8);
            this.headingActions.Size = new System.Drawing.Size(1044, 44);
            this.headingActions.TabIndex = 7;
            this.headingActions.Text = "Quick actions";
            this.headingActions.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // DashboardForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(1100, 720);
            this.Controls.Add(this.scrollPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.Name = "DashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Dashboard - Subin Management System";
            this.scrollPanel.ResumeLayout(false);
            this.headerRow.ResumeLayout(false);
            this.headerRow.PerformLayout();
            this.sales.ResumeLayout(false);
            this.inventory.ResumeLayout(false);
            this.people.ResumeLayout(false);
            this.actions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel scrollPanel;
        private System.Windows.Forms.Panel headerRow;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Label lblUpdated;
        private System.Windows.Forms.Button btnRefresh;
        private OOAD.CardGrid sales;
        private OOAD.StatCardDetailed cardRevenue;
        private OOAD.StatCardDetailed cardOrders;
        private System.Windows.Forms.Label headingSales;
        private OOAD.CardGrid inventory;
        private OOAD.StatCardDetailed cardProducts;
        private OOAD.StatCardDetailed cardStock;
        private OOAD.StatCardDetailed cardSuppliers;
        private System.Windows.Forms.Label headingInventory;
        private OOAD.CardGrid people;
        private OOAD.StatCardDetailed cardCustomers;
        private OOAD.StatCardDetailed cardStaff;
        private OOAD.StatCardDetailed cardPayroll;
        private System.Windows.Forms.Label headingPeople;
        private OOAD.CardGrid actions;
        private System.Windows.Forms.Button btnMgStaff;
        private System.Windows.Forms.Button btnMgSuppliers;
        private System.Windows.Forms.Button btnMgProducts;
        private System.Windows.Forms.Button btnMgCustomers;
        private System.Windows.Forms.Button btnMgOrders;
        private System.Windows.Forms.Button btnMgPayments;
        private System.Windows.Forms.Label headingActions;
    }
}
