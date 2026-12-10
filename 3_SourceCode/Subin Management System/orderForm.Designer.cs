namespace OOAD
{
    partial class orderForm
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>Required method for Designer support - do not modify the contents with the code editor.</summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.root = new System.Windows.Forms.Panel();
            this.mainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.leftPanel = new System.Windows.Forms.Panel();
            this.actionsCard = new OOAD.Card();
            this.flow = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSave = new OOAD.IconButton();
            this.btnAddDetail = new OOAD.IconButton();
            this.btnUpdate = new OOAD.IconButton();
            this.btnDelete = new OOAD.IconButton();
            this.btnPrint = new OOAD.IconButton();
            this.btnClear = new OOAD.IconButton();
            this.leftGap2 = new System.Windows.Forms.Panel();
            this.itemsCard = new OOAD.Card();
            this.dgvOrderDetails = new System.Windows.Forms.DataGridView();
            this.totalRow = new System.Windows.Forms.Panel();
            this.lblTotalCaption = new System.Windows.Forms.Label();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.leftGap1 = new System.Windows.Forms.Panel();
            this.headerCard = new OOAD.Card();
            this.headerGrid = new System.Windows.Forms.TableLayoutPanel();
            this.lblOrderIDCaption = new System.Windows.Forms.Label();
            this.txtOrderIDHost = new OOAD.FieldHost();
            this.txtOrderID = new System.Windows.Forms.TextBox();
            this.lblOrderDateCaption = new System.Windows.Forms.Label();
            this.dtpOrderDateHost = new OOAD.FieldHost();
            this.dtpOrderDate = new System.Windows.Forms.DateTimePicker();
            this.lblCustomerCaption = new System.Windows.Forms.Label();
            this.cmbCustomerHost = new OOAD.FieldHost();
            this.cmbCustomer = new System.Windows.Forms.ComboBox();
            this.lblStaffCaption = new System.Windows.Forms.Label();
            this.cmbStaffHost = new OOAD.FieldHost();
            this.cmbStaff = new System.Windows.Forms.ComboBox();
            this.lblStatusCaption = new System.Windows.Forms.Label();
            this.statusHost = new System.Windows.Forms.Panel();
            this.lblStatusValue = new System.Windows.Forms.Label();
            this.rightPanel = new System.Windows.Forms.Panel();
            this.listCard = new OOAD.Card();
            this.dgvOrders = new System.Windows.Forms.DataGridView();
            this.listHeader = new System.Windows.Forms.Panel();
            this.lblOrderList = new System.Windows.Forms.Label();
            this.searchHost = new OOAD.FieldHost();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new OOAD.IconButton();
            this.rightGap = new System.Windows.Forms.Panel();
            this.statsGrid = new OOAD.CardGrid();
            this.cardTotal = new OOAD.StatCard();
            this.cardToday = new OOAD.StatCard();
            this.cardValue = new OOAD.StatCard();
            this.cardAvg = new OOAD.StatCard();
            this.headerRow = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.lblUpdated = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            this.root.SuspendLayout();
            this.mainLayout.SuspendLayout();
            this.leftPanel.SuspendLayout();
            this.actionsCard.SuspendLayout();
            this.flow.SuspendLayout();
            this.itemsCard.SuspendLayout();
            this.totalRow.SuspendLayout();
            this.headerCard.SuspendLayout();
            this.headerGrid.SuspendLayout();
            this.txtOrderIDHost.SuspendLayout();
            this.dtpOrderDateHost.SuspendLayout();
            this.cmbCustomerHost.SuspendLayout();
            this.cmbStaffHost.SuspendLayout();
            this.statusHost.SuspendLayout();
            this.rightPanel.SuspendLayout();
            this.listCard.SuspendLayout();
            this.listHeader.SuspendLayout();
            this.searchHost.SuspendLayout();
            this.statsGrid.SuspendLayout();
            this.headerRow.SuspendLayout();
            this.SuspendLayout();
            //
            // root
            //
            this.root.Controls.Add(this.mainLayout);
            this.root.Controls.Add(this.headerRow);
            this.root.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.root.Dock = System.Windows.Forms.DockStyle.Fill;
            this.root.Padding = new System.Windows.Forms.Padding(28, 20, 28, 24);
            this.root.Name = "root";
            this.root.TabIndex = 1;
            //
            // mainLayout
            //
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.mainLayout.Controls.Add(this.leftPanel, 0, 0);
            this.mainLayout.Controls.Add(this.rightPanel, 1, 0);
            this.mainLayout.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.mainLayout.ColumnCount = 2;
            this.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainLayout.Size = new System.Drawing.Size(1228, 653);
            this.mainLayout.Name = "mainLayout";
            this.mainLayout.RowCount = 1;
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.TabIndex = 0;
            //
            // leftPanel
            //
            this.leftPanel.Controls.Add(this.actionsCard);
            this.leftPanel.Controls.Add(this.leftGap2);
            this.leftPanel.Controls.Add(this.itemsCard);
            this.leftPanel.Controls.Add(this.leftGap1);
            this.leftPanel.Controls.Add(this.headerCard);
            this.leftPanel.AutoScroll = true;
            this.leftPanel.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.leftPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.leftPanel.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.leftPanel.Name = "leftPanel";
            this.leftPanel.TabIndex = 0;
            //
            // actionsCard
            //
            this.actionsCard.Controls.Add(this.flow);
            this.actionsCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.actionsCard.Heading = "Actions";
            this.actionsCard.Size = new System.Drawing.Size(400, 200);
            this.actionsCard.Name = "actionsCard";
            this.actionsCard.TabIndex = 0;
            //
            // flow
            //
            this.flow.Controls.Add(this.btnSave);
            this.flow.Controls.Add(this.btnAddDetail);
            this.flow.Controls.Add(this.btnUpdate);
            this.flow.Controls.Add(this.btnDelete);
            this.flow.Controls.Add(this.btnPrint);
            this.flow.Controls.Add(this.btnClear);
            this.flow.BackColor = System.Drawing.Color.Transparent;
            this.flow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flow.Size = new System.Drawing.Size(360, 150);
            this.flow.Name = "flow";
            this.flow.TabIndex = 0;
            this.flow.SizeChanged += new System.EventHandler(this.flow_SizeChanged);
            //
            // btnSave
            //
            this.btnSave.FallbackGlyph = "+";
            this.btnSave.Margin = new System.Windows.Forms.Padding(0, 0, 8, 10);
            this.btnSave.MdlGlyph = "\uE74E";
            this.btnSave.Primary = true;
            this.btnSave.Size = new System.Drawing.Size(130, 42);
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Name = "btnSave";
            this.btnSave.TabIndex = 0;
            //
            // btnAddDetail
            //
            this.btnAddDetail.FallbackGlyph = "+";
            this.btnAddDetail.Margin = new System.Windows.Forms.Padding(0, 0, 8, 10);
            this.btnAddDetail.MdlGlyph = "\uE74E";
            this.btnAddDetail.Size = new System.Drawing.Size(130, 42);
            this.btnAddDetail.Text = "Add items";
            this.btnAddDetail.UseVisualStyleBackColor = false;
            this.btnAddDetail.Name = "btnAddDetail";
            this.btnAddDetail.TabIndex = 1;
            //
            // btnUpdate
            //
            this.btnUpdate.FallbackGlyph = "\u270E";
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(0, 0, 8, 10);
            this.btnUpdate.MdlGlyph = "\uE70F";
            this.btnUpdate.Size = new System.Drawing.Size(130, 42);
            this.btnUpdate.Text = "Update header";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.TabIndex = 2;
            //
            // btnDelete
            //
            this.btnDelete.Danger = true;
            this.btnDelete.FallbackGlyph = "\u2715";
            this.btnDelete.Margin = new System.Windows.Forms.Padding(0, 0, 8, 10);
            this.btnDelete.MdlGlyph = "\uE74D";
            this.btnDelete.Size = new System.Drawing.Size(130, 42);
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.TabIndex = 3;
            //
            // btnPrint
            //
            this.btnPrint.FallbackGlyph = "\u2399";
            this.btnPrint.Margin = new System.Windows.Forms.Padding(0, 0, 8, 10);
            this.btnPrint.MdlGlyph = "\uE749";
            this.btnPrint.Size = new System.Drawing.Size(130, 42);
            this.btnPrint.Text = "Print";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.TabIndex = 4;
            //
            // btnClear
            //
            this.btnClear.FallbackGlyph = "\u21BA";
            this.btnClear.Margin = new System.Windows.Forms.Padding(0, 0, 8, 10);
            this.btnClear.MdlGlyph = "\uE894";
            this.btnClear.Size = new System.Drawing.Size(130, 42);
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Name = "btnClear";
            this.btnClear.TabIndex = 5;
            //
            // leftGap2
            //
            this.leftGap2.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.leftGap2.Dock = System.Windows.Forms.DockStyle.Top;
            this.leftGap2.Size = new System.Drawing.Size(400, 20);
            this.leftGap2.Name = "leftGap2";
            this.leftGap2.TabIndex = 1;
            //
            // itemsCard
            //
            this.itemsCard.Controls.Add(this.dgvOrderDetails);
            this.itemsCard.Controls.Add(this.totalRow);
            this.itemsCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.itemsCard.Heading = "Items in this order";
            this.itemsCard.Size = new System.Drawing.Size(400, 360);
            this.itemsCard.Name = "itemsCard";
            this.itemsCard.TabIndex = 2;
            //
            // dgvOrderDetails
            //
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(252, 253, 254);
            this.dgvOrderDetails.AllowUserToAddRows = false;
            this.dgvOrderDetails.AllowUserToDeleteRows = false;
            this.dgvOrderDetails.AllowUserToResizeRows = false;
            this.dgvOrderDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrderDetails.BackgroundColor = System.Drawing.Color.White;
            this.dgvOrderDetails.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvOrderDetails.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvOrderDetails.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvOrderDetails.ColumnHeadersHeight = 38;
            this.dgvOrderDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOrderDetails.EnableHeadersVisualStyles = false;
            this.dgvOrderDetails.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvOrderDetails.MultiSelect = false;
            this.dgvOrderDetails.ReadOnly = true;
            this.dgvOrderDetails.RowHeadersVisible = false;
            this.dgvOrderDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrderDetails.Size = new System.Drawing.Size(600, 400);
            this.dgvOrderDetails.Name = "dgvOrderDetails";
            this.dgvOrderDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvOrderDetails.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvOrderDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvOrderDetails.RowTemplate.Height = 36;
            this.dgvOrderDetails.TabIndex = 0;
            //
            // totalRow
            //
            this.totalRow.Controls.Add(this.lblTotalCaption);
            this.totalRow.Controls.Add(this.txtTotal);
            this.totalRow.BackColor = System.Drawing.Color.Transparent;
            this.totalRow.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.totalRow.Size = new System.Drawing.Size(400, 44);
            this.totalRow.Name = "totalRow";
            this.totalRow.TabIndex = 1;
            this.totalRow.Resize += new System.EventHandler(this.totalRow_Resize);
            //
            // lblTotalCaption
            //
            this.lblTotalCaption.AutoSize = true;
            this.lblTotalCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblTotalCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTotalCaption.Location = new System.Drawing.Point(0, 12);
            this.lblTotalCaption.Text = "Order total:";
            this.lblTotalCaption.Name = "lblTotalCaption";
            this.lblTotalCaption.TabIndex = 0;
            //
            // txtTotal
            //
            this.txtTotal.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.txtTotal.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTotal.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.txtTotal.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtTotal.Location = new System.Drawing.Point(350, 9);
            this.txtTotal.ReadOnly = true;
            this.txtTotal.Size = new System.Drawing.Size(180, 24);
            this.txtTotal.Text = "0.00";
            this.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.TabIndex = 1;
            //
            // leftGap1
            //
            this.leftGap1.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.leftGap1.Dock = System.Windows.Forms.DockStyle.Top;
            this.leftGap1.Size = new System.Drawing.Size(400, 20);
            this.leftGap1.Name = "leftGap1";
            this.leftGap1.TabIndex = 3;
            //
            // headerCard
            //
            this.headerCard.Controls.Add(this.headerGrid);
            this.headerCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerCard.Heading = "Order header";
            this.headerCard.Size = new System.Drawing.Size(400, 240);
            this.headerCard.Name = "headerCard";
            this.headerCard.TabIndex = 4;
            //
            // headerGrid
            //
            this.headerGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.headerGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.headerGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.headerGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.headerGrid.Controls.Add(this.lblOrderIDCaption, 0, 0);
            this.headerGrid.Controls.Add(this.txtOrderIDHost, 1, 0);
            this.headerGrid.Controls.Add(this.lblOrderDateCaption, 2, 0);
            this.headerGrid.Controls.Add(this.dtpOrderDateHost, 3, 0);
            this.headerGrid.Controls.Add(this.lblCustomerCaption, 0, 1);
            this.headerGrid.Controls.Add(this.cmbCustomerHost, 1, 1);
            this.headerGrid.Controls.Add(this.lblStaffCaption, 2, 1);
            this.headerGrid.Controls.Add(this.cmbStaffHost, 3, 1);
            this.headerGrid.Controls.Add(this.lblStatusCaption, 0, 2);
            this.headerGrid.Controls.Add(this.statusHost, 1, 2);
            this.headerGrid.BackColor = System.Drawing.Color.Transparent;
            this.headerGrid.ColumnCount = 4;
            this.headerGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.headerGrid.Size = new System.Drawing.Size(400, 174);
            this.headerGrid.Name = "headerGrid";
            this.headerGrid.RowCount = 3;
            this.headerGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.headerGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.headerGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.headerGrid.TabIndex = 0;
            this.headerGrid.SetColumnSpan(this.statusHost, 3);
            //
            // lblOrderIDCaption
            //
            this.lblOrderIDCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblOrderIDCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOrderIDCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblOrderIDCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblOrderIDCaption.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblOrderIDCaption.Text = "Order ID:";
            this.lblOrderIDCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblOrderIDCaption.Name = "lblOrderIDCaption";
            this.lblOrderIDCaption.TabIndex = 0;
            //
            // txtOrderIDHost
            //
            this.txtOrderIDHost.Controls.Add(this.txtOrderID);
            this.txtOrderIDHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtOrderIDHost.Size = new System.Drawing.Size(200, 40);
            this.txtOrderIDHost.Name = "txtOrderIDHost";
            this.txtOrderIDHost.TabIndex = 1;
            //
            // txtOrderID
            //
            this.txtOrderID.BackColor = System.Drawing.Color.White;
            this.txtOrderID.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtOrderID.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtOrderID.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.txtOrderID.Location = new System.Drawing.Point(12, 10);
            this.txtOrderID.ReadOnly = true;
            this.txtOrderID.Size = new System.Drawing.Size(150, 20);
            this.txtOrderID.Text = "Auto";
            this.txtOrderID.Name = "txtOrderID";
            this.txtOrderID.TabIndex = 0;
            //
            // lblOrderDateCaption
            //
            this.lblOrderDateCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblOrderDateCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOrderDateCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblOrderDateCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblOrderDateCaption.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblOrderDateCaption.Text = "Date:";
            this.lblOrderDateCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblOrderDateCaption.Name = "lblOrderDateCaption";
            this.lblOrderDateCaption.TabIndex = 2;
            //
            // dtpOrderDateHost
            //
            this.dtpOrderDateHost.Controls.Add(this.dtpOrderDate);
            this.dtpOrderDateHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpOrderDateHost.Size = new System.Drawing.Size(200, 40);
            this.dtpOrderDateHost.Name = "dtpOrderDateHost";
            this.dtpOrderDateHost.TabIndex = 3;
            //
            // dtpOrderDate
            //
            this.dtpOrderDate.CalendarForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.dtpOrderDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.dtpOrderDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpOrderDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpOrderDate.Location = new System.Drawing.Point(6, 8);
            this.dtpOrderDate.Size = new System.Drawing.Size(200, 25);
            this.dtpOrderDate.Name = "dtpOrderDate";
            this.dtpOrderDate.TabIndex = 0;
            //
            // lblCustomerCaption
            //
            this.lblCustomerCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblCustomerCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCustomerCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblCustomerCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblCustomerCaption.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblCustomerCaption.Text = "Customer:";
            this.lblCustomerCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCustomerCaption.Name = "lblCustomerCaption";
            this.lblCustomerCaption.TabIndex = 4;
            //
            // cmbCustomerHost
            //
            this.cmbCustomerHost.Controls.Add(this.cmbCustomer);
            this.cmbCustomerHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbCustomerHost.Size = new System.Drawing.Size(200, 40);
            this.cmbCustomerHost.Name = "cmbCustomerHost";
            this.cmbCustomerHost.TabIndex = 5;
            //
            // cmbCustomer
            //
            this.cmbCustomer.BackColor = System.Drawing.Color.White;
            this.cmbCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCustomer.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbCustomer.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.cmbCustomer.FormattingEnabled = true;
            this.cmbCustomer.Location = new System.Drawing.Point(6, 8);
            this.cmbCustomer.Size = new System.Drawing.Size(200, 25);
            this.cmbCustomer.Name = "cmbCustomer";
            this.cmbCustomer.TabIndex = 0;
            //
            // lblStaffCaption
            //
            this.lblStaffCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblStaffCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStaffCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblStaffCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblStaffCaption.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblStaffCaption.Text = "Staff:";
            this.lblStaffCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStaffCaption.Name = "lblStaffCaption";
            this.lblStaffCaption.TabIndex = 6;
            //
            // cmbStaffHost
            //
            this.cmbStaffHost.Controls.Add(this.cmbStaff);
            this.cmbStaffHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbStaffHost.Size = new System.Drawing.Size(200, 40);
            this.cmbStaffHost.Name = "cmbStaffHost";
            this.cmbStaffHost.TabIndex = 7;
            //
            // cmbStaff
            //
            this.cmbStaff.BackColor = System.Drawing.Color.White;
            this.cmbStaff.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStaff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbStaff.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbStaff.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.cmbStaff.FormattingEnabled = true;
            this.cmbStaff.Location = new System.Drawing.Point(6, 8);
            this.cmbStaff.Size = new System.Drawing.Size(200, 25);
            this.cmbStaff.Name = "cmbStaff";
            this.cmbStaff.TabIndex = 0;
            //
            // lblStatusCaption
            //
            this.lblStatusCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblStatusCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatusCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblStatusCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblStatusCaption.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblStatusCaption.Text = "Status:";
            this.lblStatusCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatusCaption.Name = "lblStatusCaption";
            this.lblStatusCaption.TabIndex = 8;
            //
            // statusHost
            //
            this.statusHost.Controls.Add(this.lblStatusValue);
            this.statusHost.BackColor = System.Drawing.Color.Transparent;
            this.statusHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusHost.Name = "statusHost";
            this.statusHost.TabIndex = 9;
            //
            // lblStatusValue
            //
            this.lblStatusValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatusValue.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblStatusValue.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.lblStatusValue.AutoSize = false;
            this.lblStatusValue.Text = "● Active";
            this.lblStatusValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatusValue.Name = "lblStatusValue";
            this.lblStatusValue.TabIndex = 0;
            //
            // rightPanel
            //
            this.rightPanel.Controls.Add(this.listCard);
            this.rightPanel.Controls.Add(this.rightGap);
            this.rightPanel.Controls.Add(this.statsGrid);
            this.rightPanel.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.rightPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightPanel.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.rightPanel.Name = "rightPanel";
            this.rightPanel.TabIndex = 1;
            //
            // listCard
            //
            this.listCard.Controls.Add(this.dgvOrders);
            this.listCard.Controls.Add(this.listHeader);
            this.listCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listCard.Size = new System.Drawing.Size(600, 400);
            this.listCard.Name = "listCard";
            this.listCard.TabIndex = 0;
            //
            // dgvOrders
            //
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            dataGridViewCellStyle4.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle5.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(252, 253, 254);
            this.dgvOrders.AllowUserToAddRows = false;
            this.dgvOrders.AllowUserToDeleteRows = false;
            this.dgvOrders.AllowUserToResizeRows = false;
            this.dgvOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrders.BackgroundColor = System.Drawing.Color.White;
            this.dgvOrders.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvOrders.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvOrders.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvOrders.ColumnHeadersHeight = 42;
            this.dgvOrders.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dgvOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOrders.EnableHeadersVisualStyles = false;
            this.dgvOrders.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvOrders.MultiSelect = false;
            this.dgvOrders.ReadOnly = true;
            this.dgvOrders.RowHeadersVisible = false;
            this.dgvOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrders.Size = new System.Drawing.Size(600, 400);
            this.dgvOrders.Name = "dgvOrders";
            this.dgvOrders.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvOrders.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgvOrders.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvOrders.RowTemplate.Height = 40;
            this.dgvOrders.TabIndex = 0;
            //
            // listHeader
            //
            this.listHeader.Controls.Add(this.lblOrderList);
            this.listHeader.Controls.Add(this.searchHost);
            this.listHeader.Controls.Add(this.btnSearch);
            this.listHeader.BackColor = System.Drawing.Color.Transparent;
            this.listHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.listHeader.Size = new System.Drawing.Size(400, 48);
            this.listHeader.Name = "listHeader";
            this.listHeader.TabIndex = 1;
            this.listHeader.Resize += new System.EventHandler(this.listHeader_Resize);
            //
            // lblOrderList
            //
            this.lblOrderList.AutoSize = true;
            this.lblOrderList.BackColor = System.Drawing.Color.Transparent;
            this.lblOrderList.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblOrderList.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblOrderList.Location = new System.Drawing.Point(0, 12);
            this.lblOrderList.Text = "Order list";
            this.lblOrderList.Name = "lblOrderList";
            this.lblOrderList.TabIndex = 0;
            //
            // searchHost
            //
            this.searchHost.Controls.Add(this.txtSearch);
            this.searchHost.Location = new System.Drawing.Point(370, 4);
            this.searchHost.Size = new System.Drawing.Size(200, 38);
            this.searchHost.Name = "searchHost";
            this.searchHost.TabIndex = 1;
            //
            // txtSearch
            //
            this.txtSearch.BackColor = System.Drawing.Color.White;
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtSearch.Location = new System.Drawing.Point(12, 10);
            this.txtSearch.Size = new System.Drawing.Size(150, 20);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.TabIndex = 0;
            //
            // btnSearch
            //
            this.btnSearch.FallbackGlyph = "\u2315";
            this.btnSearch.MdlGlyph = "\uE721";
            this.btnSearch.Size = new System.Drawing.Size(112, 38);
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Location = new System.Drawing.Point(590, 4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.TabIndex = 2;
            //
            // rightGap
            //
            this.rightGap.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.rightGap.Dock = System.Windows.Forms.DockStyle.Top;
            this.rightGap.Size = new System.Drawing.Size(400, 24);
            this.rightGap.Name = "rightGap";
            this.rightGap.TabIndex = 1;
            //
            // statsGrid
            //
            this.statsGrid.Controls.Add(this.cardTotal);
            this.statsGrid.Controls.Add(this.cardToday);
            this.statsGrid.Controls.Add(this.cardValue);
            this.statsGrid.Controls.Add(this.cardAvg);
            this.statsGrid.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.statsGrid.CardHeight = 92;
            this.statsGrid.Dock = System.Windows.Forms.DockStyle.Top;
            this.statsGrid.MaxColumns = 4;
            this.statsGrid.MinCardWidth = 140;
            this.statsGrid.Size = new System.Drawing.Size(600, 92);
            this.statsGrid.Name = "statsGrid";
            this.statsGrid.TabIndex = 2;
            //
            // cardTotal
            //
            this.cardTotal.Featured = true;
            this.cardTotal.Size = new System.Drawing.Size(180, 92);
            this.cardTotal.Title = "Total orders";
            this.cardTotal.Name = "cardTotal";
            this.cardTotal.TabIndex = 0;
            //
            // cardToday
            //
            this.cardToday.Accent = System.Drawing.Color.FromArgb(234, 179, 8);
            this.cardToday.Size = new System.Drawing.Size(180, 92);
            this.cardToday.Title = "Today";
            this.cardToday.Name = "cardToday";
            this.cardToday.TabIndex = 1;
            //
            // cardValue
            //
            this.cardValue.Accent = System.Drawing.Color.FromArgb(22, 163, 74);
            this.cardValue.Size = new System.Drawing.Size(180, 92);
            this.cardValue.Title = "Total value";
            this.cardValue.Name = "cardValue";
            this.cardValue.TabIndex = 2;
            //
            // cardAvg
            //
            this.cardAvg.Accent = System.Drawing.Color.FromArgb(234, 179, 8);
            this.cardAvg.Size = new System.Drawing.Size(180, 92);
            this.cardAvg.Title = "Avg order";
            this.cardAvg.Name = "cardAvg";
            this.cardAvg.TabIndex = 3;
            //
            // headerRow
            //
            this.headerRow.Controls.Add(this.lblTitle);
            this.headerRow.Controls.Add(this.lblSub);
            this.headerRow.Controls.Add(this.lblUpdated);
            this.headerRow.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.headerRow.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerRow.Size = new System.Drawing.Size(400, 64);
            this.headerRow.Name = "headerRow";
            this.headerRow.TabIndex = 1;
            this.headerRow.Resize += new System.EventHandler(this.headerRow_Resize);
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 20F);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Text = "Orders";
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;
            //
            // lblSub
            //
            this.lblSub.AutoSize = true;
            this.lblSub.BackColor = System.Drawing.Color.Transparent;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSub.Location = new System.Drawing.Point(2, 40);
            this.lblSub.Text = "Customer transactions";
            this.lblSub.Name = "lblSub";
            this.lblSub.TabIndex = 1;
            //
            // lblUpdated
            //
            this.lblUpdated.AutoSize = true;
            this.lblUpdated.BackColor = System.Drawing.Color.Transparent;
            this.lblUpdated.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUpdated.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblUpdated.Location = new System.Drawing.Point(560, 14);
            this.lblUpdated.Text = "Updated 12:00 AM";
            this.lblUpdated.Name = "lblUpdated";
            this.lblUpdated.TabIndex = 2;
            //
            // orderForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(1284, 761);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(1000, 620);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Orders - Subin Management System";
            this.Controls.Add(this.root);
            this.Name = "orderForm";
            this.headerRow.ResumeLayout(false);
            this.statsGrid.ResumeLayout(false);
            this.searchHost.ResumeLayout(false);
            this.listHeader.ResumeLayout(false);
            this.listCard.ResumeLayout(false);
            this.rightPanel.ResumeLayout(false);
            this.statusHost.ResumeLayout(false);
            this.cmbStaffHost.ResumeLayout(false);
            this.cmbCustomerHost.ResumeLayout(false);
            this.dtpOrderDateHost.ResumeLayout(false);
            this.txtOrderIDHost.ResumeLayout(false);
            this.headerGrid.ResumeLayout(false);
            this.headerCard.ResumeLayout(false);
            this.totalRow.ResumeLayout(false);
            this.itemsCard.ResumeLayout(false);
            this.flow.ResumeLayout(false);
            this.actionsCard.ResumeLayout(false);
            this.leftPanel.ResumeLayout(false);
            this.mainLayout.ResumeLayout(false);
            this.root.ResumeLayout(false);
            this.headerGrid.PerformLayout();
            this.flow.PerformLayout();
            this.mainLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel root;
        private System.Windows.Forms.TableLayoutPanel mainLayout;
        private System.Windows.Forms.Panel leftPanel;
        private OOAD.Card actionsCard;
        private System.Windows.Forms.FlowLayoutPanel flow;
        private OOAD.IconButton btnSave;
        private OOAD.IconButton btnAddDetail;
        private OOAD.IconButton btnUpdate;
        private OOAD.IconButton btnDelete;
        private OOAD.IconButton btnPrint;
        private OOAD.IconButton btnClear;
        private System.Windows.Forms.Panel leftGap2;
        private OOAD.Card itemsCard;
        private System.Windows.Forms.DataGridView dgvOrderDetails;
        private System.Windows.Forms.Panel totalRow;
        private System.Windows.Forms.Label lblTotalCaption;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.Panel leftGap1;
        private OOAD.Card headerCard;
        private System.Windows.Forms.TableLayoutPanel headerGrid;
        private System.Windows.Forms.Label lblOrderIDCaption;
        private OOAD.FieldHost txtOrderIDHost;
        private System.Windows.Forms.TextBox txtOrderID;
        private System.Windows.Forms.Label lblOrderDateCaption;
        private OOAD.FieldHost dtpOrderDateHost;
        private System.Windows.Forms.DateTimePicker dtpOrderDate;
        private System.Windows.Forms.Label lblCustomerCaption;
        private OOAD.FieldHost cmbCustomerHost;
        private System.Windows.Forms.ComboBox cmbCustomer;
        private System.Windows.Forms.Label lblStaffCaption;
        private OOAD.FieldHost cmbStaffHost;
        private System.Windows.Forms.ComboBox cmbStaff;
        private System.Windows.Forms.Label lblStatusCaption;
        private System.Windows.Forms.Panel statusHost;
        private System.Windows.Forms.Label lblStatusValue;
        private System.Windows.Forms.Panel rightPanel;
        private OOAD.Card listCard;
        private System.Windows.Forms.DataGridView dgvOrders;
        private System.Windows.Forms.Panel listHeader;
        private System.Windows.Forms.Label lblOrderList;
        private OOAD.FieldHost searchHost;
        private System.Windows.Forms.TextBox txtSearch;
        private OOAD.IconButton btnSearch;
        private System.Windows.Forms.Panel rightGap;
        private OOAD.CardGrid statsGrid;
        private OOAD.StatCard cardTotal;
        private OOAD.StatCard cardToday;
        private OOAD.StatCard cardValue;
        private OOAD.StatCard cardAvg;
        private System.Windows.Forms.Panel headerRow;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Label lblUpdated;
    }
}
