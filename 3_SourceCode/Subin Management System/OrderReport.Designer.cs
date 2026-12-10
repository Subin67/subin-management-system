namespace OOAD
{
    partial class frmOrderReport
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
            this.root = new System.Windows.Forms.Panel();
            this.mainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.leftPanel = new System.Windows.Forms.Panel();
            this.actionsCard = new OOAD.Card();
            this.flow = new System.Windows.Forms.FlowLayoutPanel();
            this.btnNew = new OOAD.IconButton();
            this.btnPreview = new OOAD.IconButton();
            this.btnExport = new OOAD.IconButton();
            this.leftGap = new System.Windows.Forms.Panel();
            this.filtersCard = new OOAD.Card();
            this.filterGrid = new System.Windows.Forms.TableLayoutPanel();
            this.filterRow0 = new System.Windows.Forms.TableLayoutPanel();
            this.lblFilter0 = new System.Windows.Forms.Label();
            this.dtpFromHost = new OOAD.FieldHost();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.filterRow1 = new System.Windows.Forms.TableLayoutPanel();
            this.lblFilter1 = new System.Windows.Forms.Label();
            this.dtpToHost = new OOAD.FieldHost();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.filterRow2 = new System.Windows.Forms.TableLayoutPanel();
            this.lblFilter2 = new System.Windows.Forms.Label();
            this.cboStaffHost = new OOAD.FieldHost();
            this.cboStaff = new System.Windows.Forms.ComboBox();
            this.filterRow3 = new System.Windows.Forms.TableLayoutPanel();
            this.lblFilter3 = new System.Windows.Forms.Label();
            this.cboCustomerHost = new OOAD.FieldHost();
            this.cboCustomer = new System.Windows.Forms.ComboBox();
            this.btnShow = new OOAD.IconButton();
            this.hintWrap = new System.Windows.Forms.Panel();
            this.lblFilterSummary = new System.Windows.Forms.Label();
            this.rightPanel = new System.Windows.Forms.Panel();
            this.listCard = new OOAD.Card();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.listHeader = new System.Windows.Forms.Panel();
            this.lblRecordCount = new System.Windows.Forms.Label();
            this.rightGap = new System.Windows.Forms.Panel();
            this.statsGrid = new OOAD.CardGrid();
            this.cardOrders = new OOAD.StatCard();
            this.cardCustomers = new OOAD.StatCard();
            this.cardItems = new OOAD.StatCard();
            this.cardValue = new OOAD.StatCard();
            this.headerRow = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.lblUpdated = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.root.SuspendLayout();
            this.mainLayout.SuspendLayout();
            this.leftPanel.SuspendLayout();
            this.actionsCard.SuspendLayout();
            this.flow.SuspendLayout();
            this.filtersCard.SuspendLayout();
            this.filterGrid.SuspendLayout();
            this.filterRow0.SuspendLayout();
            this.dtpFromHost.SuspendLayout();
            this.filterRow1.SuspendLayout();
            this.dtpToHost.SuspendLayout();
            this.filterRow2.SuspendLayout();
            this.cboStaffHost.SuspendLayout();
            this.filterRow3.SuspendLayout();
            this.cboCustomerHost.SuspendLayout();
            this.hintWrap.SuspendLayout();
            this.rightPanel.SuspendLayout();
            this.listCard.SuspendLayout();
            this.listHeader.SuspendLayout();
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
            this.root.TabIndex = 0;
            //
            // mainLayout
            //
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 72F));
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
            this.leftPanel.Controls.Add(this.leftGap);
            this.leftPanel.Controls.Add(this.filtersCard);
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
            this.flow.Controls.Add(this.btnNew);
            this.flow.Controls.Add(this.btnPreview);
            this.flow.Controls.Add(this.btnExport);
            this.flow.BackColor = System.Drawing.Color.Transparent;
            this.flow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flow.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flow.WrapContents = false;
            this.flow.Size = new System.Drawing.Size(360, 150);
            this.flow.Name = "flow";
            this.flow.TabIndex = 0;
            this.flow.SizeChanged += new System.EventHandler(this.flow_SizeChanged);
            //
            // btnNew
            //
            this.btnNew.FallbackGlyph = "\u21BA";
            this.btnNew.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.btnNew.MdlGlyph = "\uE894";
            this.btnNew.Size = new System.Drawing.Size(200, 42);
            this.btnNew.Text = "Reset";
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Name = "btnNew";
            this.btnNew.TabIndex = 0;
            //
            // btnPreview
            //
            this.btnPreview.FallbackGlyph = "\u2399";
            this.btnPreview.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.btnPreview.MdlGlyph = "\uE749";
            this.btnPreview.Size = new System.Drawing.Size(200, 42);
            this.btnPreview.Text = "Print preview";
            this.btnPreview.UseVisualStyleBackColor = false;
            this.btnPreview.Name = "btnPreview";
            this.btnPreview.TabIndex = 1;
            //
            // btnExport
            //
            this.btnExport.FallbackGlyph = "\u2191";
            this.btnExport.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.btnExport.MdlGlyph = "\uE898";
            this.btnExport.Size = new System.Drawing.Size(200, 42);
            this.btnExport.Text = "Export CSV";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Name = "btnExport";
            this.btnExport.TabIndex = 2;
            //
            // leftGap
            //
            this.leftGap.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.leftGap.Dock = System.Windows.Forms.DockStyle.Top;
            this.leftGap.Size = new System.Drawing.Size(400, 20);
            this.leftGap.Name = "leftGap";
            this.leftGap.TabIndex = 1;
            //
            // filtersCard
            //
            this.filtersCard.Controls.Add(this.filterGrid);
            this.filtersCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.filtersCard.Heading = "Filters";
            this.filtersCard.Size = new System.Drawing.Size(400, 380);
            this.filtersCard.Name = "filtersCard";
            this.filtersCard.TabIndex = 2;
            //
            // filterGrid
            //
            this.filterGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.filterGrid.Controls.Add(this.filterRow0, 0, 0);
            this.filterGrid.Controls.Add(this.filterRow1, 0, 1);
            this.filterGrid.Controls.Add(this.filterRow2, 0, 2);
            this.filterGrid.Controls.Add(this.filterRow3, 0, 3);
            this.filterGrid.Controls.Add(this.btnShow, 0, 4);
            this.filterGrid.Controls.Add(this.hintWrap, 0, 5);
            this.filterGrid.BackColor = System.Drawing.Color.Transparent;
            this.filterGrid.ColumnCount = 1;
            this.filterGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.filterGrid.Size = new System.Drawing.Size(400, 330);
            this.filterGrid.Name = "filterGrid";
            this.filterGrid.RowCount = 6;
            this.filterGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.filterGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.filterGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.filterGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.filterGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.filterGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.filterGrid.TabIndex = 0;
            //
            // filterRow0
            //
            this.filterRow0.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 82F));
            this.filterRow0.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.filterRow0.Controls.Add(this.lblFilter0, 0, 0);
            this.filterRow0.Controls.Add(this.dtpFromHost, 1, 0);
            this.filterRow0.BackColor = System.Drawing.Color.Transparent;
            this.filterRow0.ColumnCount = 2;
            this.filterRow0.Dock = System.Windows.Forms.DockStyle.Fill;
            this.filterRow0.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.filterRow0.Size = new System.Drawing.Size(400, 60);
            this.filterRow0.Name = "filterRow0";
            this.filterRow0.RowCount = 1;
            this.filterRow0.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.filterRow0.TabIndex = 0;
            //
            // lblFilter0
            //
            this.lblFilter0.BackColor = System.Drawing.Color.Transparent;
            this.lblFilter0.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFilter0.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblFilter0.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblFilter0.Text = "From:";
            this.lblFilter0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFilter0.Name = "lblFilter0";
            this.lblFilter0.TabIndex = 0;
            //
            // dtpFromHost
            //
            this.dtpFromHost.Controls.Add(this.dtpFrom);
            this.dtpFromHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpFromHost.Size = new System.Drawing.Size(200, 40);
            this.dtpFromHost.Name = "dtpFromHost";
            this.dtpFromHost.TabIndex = 1;
            //
            // dtpFrom
            //
            this.dtpFrom.CalendarForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.dtpFrom.CalendarTitleBackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.dtpFrom.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(6, 8);
            this.dtpFrom.Size = new System.Drawing.Size(200, 25);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.TabIndex = 0;
            //
            // filterRow1
            //
            this.filterRow1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 82F));
            this.filterRow1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.filterRow1.Controls.Add(this.lblFilter1, 0, 0);
            this.filterRow1.Controls.Add(this.dtpToHost, 1, 0);
            this.filterRow1.BackColor = System.Drawing.Color.Transparent;
            this.filterRow1.ColumnCount = 2;
            this.filterRow1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.filterRow1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.filterRow1.Size = new System.Drawing.Size(400, 60);
            this.filterRow1.Name = "filterRow1";
            this.filterRow1.RowCount = 1;
            this.filterRow1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.filterRow1.TabIndex = 1;
            //
            // lblFilter1
            //
            this.lblFilter1.BackColor = System.Drawing.Color.Transparent;
            this.lblFilter1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFilter1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblFilter1.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblFilter1.Text = "To:";
            this.lblFilter1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFilter1.Name = "lblFilter1";
            this.lblFilter1.TabIndex = 0;
            //
            // dtpToHost
            //
            this.dtpToHost.Controls.Add(this.dtpTo);
            this.dtpToHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpToHost.Size = new System.Drawing.Size(200, 40);
            this.dtpToHost.Name = "dtpToHost";
            this.dtpToHost.TabIndex = 1;
            //
            // dtpTo
            //
            this.dtpTo.CalendarForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.dtpTo.CalendarTitleBackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.dtpTo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(6, 8);
            this.dtpTo.Size = new System.Drawing.Size(200, 25);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.TabIndex = 0;
            //
            // filterRow2
            //
            this.filterRow2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 82F));
            this.filterRow2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.filterRow2.Controls.Add(this.lblFilter2, 0, 0);
            this.filterRow2.Controls.Add(this.cboStaffHost, 1, 0);
            this.filterRow2.BackColor = System.Drawing.Color.Transparent;
            this.filterRow2.ColumnCount = 2;
            this.filterRow2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.filterRow2.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.filterRow2.Size = new System.Drawing.Size(400, 60);
            this.filterRow2.Name = "filterRow2";
            this.filterRow2.RowCount = 1;
            this.filterRow2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.filterRow2.TabIndex = 2;
            //
            // lblFilter2
            //
            this.lblFilter2.BackColor = System.Drawing.Color.Transparent;
            this.lblFilter2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFilter2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblFilter2.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblFilter2.Text = "Staff:";
            this.lblFilter2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFilter2.Name = "lblFilter2";
            this.lblFilter2.TabIndex = 0;
            //
            // cboStaffHost
            //
            this.cboStaffHost.Controls.Add(this.cboStaff);
            this.cboStaffHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboStaffHost.Size = new System.Drawing.Size(200, 40);
            this.cboStaffHost.Name = "cboStaffHost";
            this.cboStaffHost.TabIndex = 1;
            //
            // cboStaff
            //
            this.cboStaff.BackColor = System.Drawing.Color.White;
            this.cboStaff.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStaff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboStaff.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboStaff.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.cboStaff.FormattingEnabled = true;
            this.cboStaff.IntegralHeight = false;
            this.cboStaff.Location = new System.Drawing.Point(6, 8);
            this.cboStaff.MaxDropDownItems = 15;
            this.cboStaff.Size = new System.Drawing.Size(200, 25);
            this.cboStaff.Name = "cboStaff";
            this.cboStaff.TabIndex = 0;
            //
            // filterRow3
            //
            this.filterRow3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 82F));
            this.filterRow3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.filterRow3.Controls.Add(this.lblFilter3, 0, 0);
            this.filterRow3.Controls.Add(this.cboCustomerHost, 1, 0);
            this.filterRow3.BackColor = System.Drawing.Color.Transparent;
            this.filterRow3.ColumnCount = 2;
            this.filterRow3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.filterRow3.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.filterRow3.Size = new System.Drawing.Size(400, 60);
            this.filterRow3.Name = "filterRow3";
            this.filterRow3.RowCount = 1;
            this.filterRow3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.filterRow3.TabIndex = 3;
            //
            // lblFilter3
            //
            this.lblFilter3.BackColor = System.Drawing.Color.Transparent;
            this.lblFilter3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFilter3.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblFilter3.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblFilter3.Text = "Customer:";
            this.lblFilter3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFilter3.Name = "lblFilter3";
            this.lblFilter3.TabIndex = 0;
            //
            // cboCustomerHost
            //
            this.cboCustomerHost.Controls.Add(this.cboCustomer);
            this.cboCustomerHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboCustomerHost.Size = new System.Drawing.Size(200, 40);
            this.cboCustomerHost.Name = "cboCustomerHost";
            this.cboCustomerHost.TabIndex = 1;
            //
            // cboCustomer
            //
            this.cboCustomer.BackColor = System.Drawing.Color.White;
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboCustomer.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboCustomer.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.IntegralHeight = false;
            this.cboCustomer.Location = new System.Drawing.Point(6, 8);
            this.cboCustomer.MaxDropDownItems = 15;
            this.cboCustomer.Size = new System.Drawing.Size(200, 25);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.TabIndex = 0;
            //
            // btnShow
            //
            this.btnShow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnShow.FallbackGlyph = "\u2315";
            this.btnShow.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
            this.btnShow.MdlGlyph = "\uE721";
            this.btnShow.Primary = true;
            this.btnShow.Size = new System.Drawing.Size(200, 40);
            this.btnShow.Text = "Show report";
            this.btnShow.UseVisualStyleBackColor = false;
            this.btnShow.Name = "btnShow";
            this.btnShow.TabIndex = 4;
            //
            // hintWrap
            //
            this.hintWrap.Controls.Add(this.lblFilterSummary);
            this.hintWrap.BackColor = System.Drawing.Color.Transparent;
            this.hintWrap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hintWrap.Name = "hintWrap";
            this.hintWrap.TabIndex = 5;
            //
            // lblFilterSummary
            //
            this.lblFilterSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFilterSummary.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFilterSummary.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblFilterSummary.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblFilterSummary.AutoSize = false;
            this.lblFilterSummary.Text = "";
            this.lblFilterSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFilterSummary.Name = "lblFilterSummary";
            this.lblFilterSummary.TabIndex = 0;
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
            this.listCard.Controls.Add(this.dgvReport);
            this.listCard.Controls.Add(this.listHeader);
            this.listCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listCard.Size = new System.Drawing.Size(600, 400);
            this.listCard.Name = "listCard";
            this.listCard.TabIndex = 0;
            //
            // dgvReport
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
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AllowUserToDeleteRows = false;
            this.dgvReport.AllowUserToResizeRows = false;
            this.dgvReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReport.BackgroundColor = System.Drawing.Color.White;
            this.dgvReport.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvReport.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvReport.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvReport.ColumnHeadersHeight = 42;
            this.dgvReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dgvReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReport.EnableHeadersVisualStyles = false;
            this.dgvReport.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvReport.MultiSelect = false;
            this.dgvReport.ReadOnly = true;
            this.dgvReport.RowHeadersVisible = false;
            this.dgvReport.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReport.Size = new System.Drawing.Size(600, 400);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvReport.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvReport.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvReport.RowTemplate.Height = 38;
            this.dgvReport.TabIndex = 0;
            //
            // listHeader
            //
            this.listHeader.Controls.Add(this.lblRecordCount);
            this.listHeader.BackColor = System.Drawing.Color.Transparent;
            this.listHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.listHeader.Size = new System.Drawing.Size(400, 48);
            this.listHeader.Name = "listHeader";
            this.listHeader.TabIndex = 1;
            this.listHeader.Resize += new System.EventHandler(this.listHeader_Resize);
            //
            // lblRecordCount
            //
            this.lblRecordCount.AutoSize = true;
            this.lblRecordCount.BackColor = System.Drawing.Color.Transparent;
            this.lblRecordCount.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblRecordCount.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblRecordCount.Location = new System.Drawing.Point(0, 12);
            this.lblRecordCount.Text = "Records: 0";
            this.lblRecordCount.Name = "lblRecordCount";
            this.lblRecordCount.TabIndex = 0;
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
            this.statsGrid.Controls.Add(this.cardOrders);
            this.statsGrid.Controls.Add(this.cardCustomers);
            this.statsGrid.Controls.Add(this.cardItems);
            this.statsGrid.Controls.Add(this.cardValue);
            this.statsGrid.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.statsGrid.CardHeight = 92;
            this.statsGrid.Dock = System.Windows.Forms.DockStyle.Top;
            this.statsGrid.MaxColumns = 4;
            this.statsGrid.MinCardWidth = 150;
            this.statsGrid.Size = new System.Drawing.Size(600, 92);
            this.statsGrid.Name = "statsGrid";
            this.statsGrid.TabIndex = 2;
            //
            // cardOrders
            //
            this.cardOrders.Featured = true;
            this.cardOrders.Size = new System.Drawing.Size(180, 92);
            this.cardOrders.Title = "Orders";
            this.cardOrders.Name = "cardOrders";
            this.cardOrders.TabIndex = 0;
            //
            // cardCustomers
            //
            this.cardCustomers.Accent = System.Drawing.Color.FromArgb(234, 179, 8);
            this.cardCustomers.Size = new System.Drawing.Size(180, 92);
            this.cardCustomers.Title = "Distinct customers";
            this.cardCustomers.Name = "cardCustomers";
            this.cardCustomers.TabIndex = 1;
            //
            // cardItems
            //
            this.cardItems.Accent = System.Drawing.Color.FromArgb(234, 179, 8);
            this.cardItems.Size = new System.Drawing.Size(180, 92);
            this.cardItems.Title = "Total items";
            this.cardItems.Name = "cardItems";
            this.cardItems.TabIndex = 2;
            //
            // cardValue
            //
            this.cardValue.Accent = System.Drawing.Color.FromArgb(22, 163, 74);
            this.cardValue.Size = new System.Drawing.Size(180, 92);
            this.cardValue.Title = "Total value";
            this.cardValue.Name = "cardValue";
            this.cardValue.TabIndex = 3;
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
            this.lblTitle.Text = "Order report";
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
            this.lblSub.Text = "Analyze customer orders by date, staff, or customer";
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
            // frmOrderReport
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(1284, 761);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(1000, 620);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Order Report - Subin Management System";
            this.Controls.Add(this.root);
            this.Name = "frmOrderReport";
            this.headerRow.ResumeLayout(false);
            this.statsGrid.ResumeLayout(false);
            this.listHeader.ResumeLayout(false);
            this.listCard.ResumeLayout(false);
            this.rightPanel.ResumeLayout(false);
            this.hintWrap.ResumeLayout(false);
            this.cboCustomerHost.ResumeLayout(false);
            this.filterRow3.ResumeLayout(false);
            this.cboStaffHost.ResumeLayout(false);
            this.filterRow2.ResumeLayout(false);
            this.dtpToHost.ResumeLayout(false);
            this.filterRow1.ResumeLayout(false);
            this.dtpFromHost.ResumeLayout(false);
            this.filterRow0.ResumeLayout(false);
            this.filterGrid.ResumeLayout(false);
            this.filtersCard.ResumeLayout(false);
            this.flow.ResumeLayout(false);
            this.actionsCard.ResumeLayout(false);
            this.leftPanel.ResumeLayout(false);
            this.mainLayout.ResumeLayout(false);
            this.root.ResumeLayout(false);
            this.filterRow3.PerformLayout();
            this.filterRow2.PerformLayout();
            this.filterRow1.PerformLayout();
            this.filterRow0.PerformLayout();
            this.filterGrid.PerformLayout();
            this.flow.PerformLayout();
            this.mainLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel root;
        private System.Windows.Forms.TableLayoutPanel mainLayout;
        private System.Windows.Forms.Panel leftPanel;
        private OOAD.Card actionsCard;
        private System.Windows.Forms.FlowLayoutPanel flow;
        private OOAD.IconButton btnNew;
        private OOAD.IconButton btnPreview;
        private OOAD.IconButton btnExport;
        private System.Windows.Forms.Panel leftGap;
        private OOAD.Card filtersCard;
        private System.Windows.Forms.TableLayoutPanel filterGrid;
        private System.Windows.Forms.TableLayoutPanel filterRow0;
        private System.Windows.Forms.Label lblFilter0;
        private OOAD.FieldHost dtpFromHost;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.TableLayoutPanel filterRow1;
        private System.Windows.Forms.Label lblFilter1;
        private OOAD.FieldHost dtpToHost;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.TableLayoutPanel filterRow2;
        private System.Windows.Forms.Label lblFilter2;
        private OOAD.FieldHost cboStaffHost;
        private System.Windows.Forms.ComboBox cboStaff;
        private System.Windows.Forms.TableLayoutPanel filterRow3;
        private System.Windows.Forms.Label lblFilter3;
        private OOAD.FieldHost cboCustomerHost;
        private System.Windows.Forms.ComboBox cboCustomer;
        private OOAD.IconButton btnShow;
        private System.Windows.Forms.Panel hintWrap;
        private System.Windows.Forms.Label lblFilterSummary;
        private System.Windows.Forms.Panel rightPanel;
        private OOAD.Card listCard;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Panel listHeader;
        private System.Windows.Forms.Label lblRecordCount;
        private System.Windows.Forms.Panel rightGap;
        private OOAD.CardGrid statsGrid;
        private OOAD.StatCard cardOrders;
        private OOAD.StatCard cardCustomers;
        private OOAD.StatCard cardItems;
        private OOAD.StatCard cardValue;
        private System.Windows.Forms.Panel headerRow;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Label lblUpdated;
    }
}
