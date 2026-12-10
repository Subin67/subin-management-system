namespace OOAD
{
    partial class customerForm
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
            this.btnAdd = new OOAD.IconButton();
            this.btnSave = new OOAD.IconButton();
            this.btnUpdate = new OOAD.IconButton();
            this.btnDelete = new OOAD.IconButton();
            this.btnClear = new OOAD.IconButton();
            this.btnPrint = new OOAD.IconButton();
            this.leftGap = new System.Windows.Forms.Panel();
            this.detailsCard = new OOAD.Card();
            this.detailsLayout = new System.Windows.Forms.TableLayoutPanel();
            this.txtIDCaption = new System.Windows.Forms.Label();
            this.txtIDHost = new OOAD.FieldHost();
            this.txtID = new System.Windows.Forms.TextBox();
            this.txtNameCaption = new System.Windows.Forms.Label();
            this.txtNameHost = new OOAD.FieldHost();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtContactCaption = new System.Windows.Forms.Label();
            this.txtContactHost = new OOAD.FieldHost();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.rightPanel = new System.Windows.Forms.Panel();
            this.listCard = new OOAD.Card();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.listHeader = new System.Windows.Forms.Panel();
            this.lblCustomerList = new System.Windows.Forms.Label();
            this.searchHost = new OOAD.FieldHost();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new OOAD.IconButton();
            this.rightGap = new System.Windows.Forms.Panel();
            this.statsGrid = new OOAD.CardGrid();
            this.cardTotal = new OOAD.StatCard();
            this.cardWithContact = new OOAD.StatCard();
            this.headerRow = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.lblUpdated = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.root.SuspendLayout();
            this.mainLayout.SuspendLayout();
            this.leftPanel.SuspendLayout();
            this.actionsCard.SuspendLayout();
            this.flow.SuspendLayout();
            this.detailsCard.SuspendLayout();
            this.detailsLayout.SuspendLayout();
            this.txtIDHost.SuspendLayout();
            this.txtNameHost.SuspendLayout();
            this.txtContactHost.SuspendLayout();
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
            this.root.TabIndex = 0;
            //
            // mainLayout
            //
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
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
            this.leftPanel.Controls.Add(this.detailsCard);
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
            this.actionsCard.Size = new System.Drawing.Size(400, 240);
            this.actionsCard.Name = "actionsCard";
            this.actionsCard.TabIndex = 0;
            //
            // flow
            //
            this.flow.Controls.Add(this.btnAdd);
            this.flow.Controls.Add(this.btnSave);
            this.flow.Controls.Add(this.btnUpdate);
            this.flow.Controls.Add(this.btnDelete);
            this.flow.Controls.Add(this.btnClear);
            this.flow.Controls.Add(this.btnPrint);
            this.flow.BackColor = System.Drawing.Color.Transparent;
            this.flow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flow.Size = new System.Drawing.Size(360, 150);
            this.flow.Name = "flow";
            this.flow.TabIndex = 0;
            this.flow.SizeChanged += new System.EventHandler(this.flow_SizeChanged);
            //
            // btnAdd
            //
            this.btnAdd.FallbackGlyph = "+";
            this.btnAdd.Margin = new System.Windows.Forms.Padding(0, 0, 8, 10);
            this.btnAdd.MdlGlyph = "\uE74E";
            this.btnAdd.Primary = true;
            this.btnAdd.Size = new System.Drawing.Size(120, 42);
            this.btnAdd.Text = "Add new";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.TabIndex = 0;
            //
            // btnSave
            //
            this.btnSave.FallbackGlyph = "+";
            this.btnSave.Margin = new System.Windows.Forms.Padding(0, 0, 8, 10);
            this.btnSave.MdlGlyph = "\uE74E";
            this.btnSave.Primary = true;
            this.btnSave.Size = new System.Drawing.Size(120, 42);
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Name = "btnSave";
            this.btnSave.TabIndex = 1;
            //
            // btnUpdate
            //
            this.btnUpdate.FallbackGlyph = "\u270E";
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(0, 0, 8, 10);
            this.btnUpdate.MdlGlyph = "\uE70F";
            this.btnUpdate.Size = new System.Drawing.Size(120, 42);
            this.btnUpdate.Text = "Update";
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
            this.btnDelete.Size = new System.Drawing.Size(120, 42);
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.TabIndex = 3;
            //
            // btnClear
            //
            this.btnClear.FallbackGlyph = "\u21BA";
            this.btnClear.Margin = new System.Windows.Forms.Padding(0, 0, 8, 10);
            this.btnClear.MdlGlyph = "\uE894";
            this.btnClear.Size = new System.Drawing.Size(120, 42);
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Name = "btnClear";
            this.btnClear.TabIndex = 4;
            //
            // btnPrint
            //
            this.btnPrint.FallbackGlyph = "\u2399";
            this.btnPrint.Margin = new System.Windows.Forms.Padding(0, 0, 8, 10);
            this.btnPrint.MdlGlyph = "\uE749";
            this.btnPrint.Size = new System.Drawing.Size(120, 42);
            this.btnPrint.Text = "Print list";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.TabIndex = 5;
            //
            // leftGap
            //
            this.leftGap.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.leftGap.Dock = System.Windows.Forms.DockStyle.Top;
            this.leftGap.Size = new System.Drawing.Size(400, 20);
            this.leftGap.Name = "leftGap";
            this.leftGap.TabIndex = 1;
            //
            // detailsCard
            //
            this.detailsCard.Controls.Add(this.detailsLayout);
            this.detailsCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.detailsCard.Heading = "Customer details";
            this.detailsCard.Size = new System.Drawing.Size(400, 250);
            this.detailsCard.Name = "detailsCard";
            this.detailsCard.TabIndex = 2;
            //
            // detailsLayout
            //
            this.detailsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.detailsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.detailsLayout.Controls.Add(this.txtIDCaption, 0, 0);
            this.detailsLayout.Controls.Add(this.txtIDHost, 1, 0);
            this.detailsLayout.Controls.Add(this.txtNameCaption, 0, 1);
            this.detailsLayout.Controls.Add(this.txtNameHost, 1, 1);
            this.detailsLayout.Controls.Add(this.txtContactCaption, 0, 2);
            this.detailsLayout.Controls.Add(this.txtContactHost, 1, 2);
            this.detailsLayout.BackColor = System.Drawing.Color.Transparent;
            this.detailsLayout.ColumnCount = 2;
            this.detailsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.detailsLayout.Size = new System.Drawing.Size(400, 162);
            this.detailsLayout.Name = "detailsLayout";
            this.detailsLayout.RowCount = 3;
            this.detailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.detailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.detailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.detailsLayout.TabIndex = 0;
            //
            // txtIDCaption
            //
            this.txtIDCaption.BackColor = System.Drawing.Color.Transparent;
            this.txtIDCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtIDCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.txtIDCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtIDCaption.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.txtIDCaption.Text = "Customer ID";
            this.txtIDCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtIDCaption.Name = "txtIDCaption";
            this.txtIDCaption.TabIndex = 0;
            //
            // txtIDHost
            //
            this.txtIDHost.Controls.Add(this.txtID);
            this.txtIDHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtIDHost.Size = new System.Drawing.Size(200, 40);
            this.txtIDHost.Name = "txtIDHost";
            this.txtIDHost.TabIndex = 1;
            //
            // txtID
            //
            this.txtID.BackColor = System.Drawing.Color.White;
            this.txtID.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtID.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtID.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.txtID.Location = new System.Drawing.Point(12, 10);
            this.txtID.ReadOnly = true;
            this.txtID.Size = new System.Drawing.Size(150, 20);
            this.txtID.Name = "txtID";
            this.txtID.TabIndex = 0;
            //
            // txtNameCaption
            //
            this.txtNameCaption.BackColor = System.Drawing.Color.Transparent;
            this.txtNameCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNameCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.txtNameCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtNameCaption.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.txtNameCaption.Text = "Customer name";
            this.txtNameCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtNameCaption.Name = "txtNameCaption";
            this.txtNameCaption.TabIndex = 2;
            //
            // txtNameHost
            //
            this.txtNameHost.Controls.Add(this.txtName);
            this.txtNameHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNameHost.Size = new System.Drawing.Size(200, 40);
            this.txtNameHost.Name = "txtNameHost";
            this.txtNameHost.TabIndex = 3;
            //
            // txtName
            //
            this.txtName.BackColor = System.Drawing.Color.White;
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtName.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtName.Location = new System.Drawing.Point(12, 10);
            this.txtName.Size = new System.Drawing.Size(150, 20);
            this.txtName.Name = "txtName";
            this.txtName.TabIndex = 0;
            //
            // txtContactCaption
            //
            this.txtContactCaption.BackColor = System.Drawing.Color.Transparent;
            this.txtContactCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtContactCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.txtContactCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtContactCaption.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.txtContactCaption.Text = "Contact";
            this.txtContactCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtContactCaption.Name = "txtContactCaption";
            this.txtContactCaption.TabIndex = 4;
            //
            // txtContactHost
            //
            this.txtContactHost.Controls.Add(this.txtContact);
            this.txtContactHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtContactHost.Size = new System.Drawing.Size(200, 40);
            this.txtContactHost.Name = "txtContactHost";
            this.txtContactHost.TabIndex = 5;
            //
            // txtContact
            //
            this.txtContact.BackColor = System.Drawing.Color.White;
            this.txtContact.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtContact.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtContact.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtContact.Location = new System.Drawing.Point(12, 10);
            this.txtContact.Size = new System.Drawing.Size(150, 20);
            this.txtContact.Name = "txtContact";
            this.txtContact.TabIndex = 0;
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
            this.listCard.Controls.Add(this.dgv);
            this.listCard.Controls.Add(this.listHeader);
            this.listCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listCard.Size = new System.Drawing.Size(600, 400);
            this.listCard.Name = "listCard";
            this.listCard.TabIndex = 0;
            //
            // dgv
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
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.AllowUserToResizeRows = false;
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.BackgroundColor = System.Drawing.Color.White;
            this.dgv.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgv.ColumnHeadersHeight = 42;
            this.dgv.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv.EnableHeadersVisualStyles = false;
            this.dgv.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgv.MultiSelect = false;
            this.dgv.ReadOnly = true;
            this.dgv.RowHeadersVisible = false;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Size = new System.Drawing.Size(600, 400);
            this.dgv.Name = "dgv";
            this.dgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv.RowTemplate.Height = 40;
            this.dgv.TabIndex = 0;
            //
            // listHeader
            //
            this.listHeader.Controls.Add(this.lblCustomerList);
            this.listHeader.Controls.Add(this.searchHost);
            this.listHeader.Controls.Add(this.btnSearch);
            this.listHeader.BackColor = System.Drawing.Color.Transparent;
            this.listHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.listHeader.Size = new System.Drawing.Size(400, 48);
            this.listHeader.Name = "listHeader";
            this.listHeader.TabIndex = 1;
            this.listHeader.Resize += new System.EventHandler(this.listHeader_Resize);
            //
            // lblCustomerList
            //
            this.lblCustomerList.AutoSize = true;
            this.lblCustomerList.BackColor = System.Drawing.Color.Transparent;
            this.lblCustomerList.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblCustomerList.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblCustomerList.Location = new System.Drawing.Point(0, 12);
            this.lblCustomerList.Text = "Customer list";
            this.lblCustomerList.Name = "lblCustomerList";
            this.lblCustomerList.TabIndex = 0;
            //
            // searchHost
            //
            this.searchHost.Controls.Add(this.txtSearch);
            this.searchHost.Location = new System.Drawing.Point(370, 4);
            this.searchHost.Size = new System.Drawing.Size(220, 38);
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
            this.statsGrid.Controls.Add(this.cardWithContact);
            this.statsGrid.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.statsGrid.CardHeight = 92;
            this.statsGrid.Dock = System.Windows.Forms.DockStyle.Top;
            this.statsGrid.MaxColumns = 4;
            this.statsGrid.MinCardWidth = 170;
            this.statsGrid.Size = new System.Drawing.Size(600, 92);
            this.statsGrid.Name = "statsGrid";
            this.statsGrid.TabIndex = 2;
            //
            // cardTotal
            //
            this.cardTotal.Featured = true;
            this.cardTotal.Size = new System.Drawing.Size(180, 92);
            this.cardTotal.Title = "Total customers";
            this.cardTotal.Name = "cardTotal";
            this.cardTotal.TabIndex = 0;
            //
            // cardWithContact
            //
            this.cardWithContact.Accent = System.Drawing.Color.FromArgb(234, 179, 8);
            this.cardWithContact.Size = new System.Drawing.Size(180, 92);
            this.cardWithContact.Title = "With contact";
            this.cardWithContact.Name = "cardWithContact";
            this.cardWithContact.TabIndex = 1;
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
            this.lblTitle.Text = "Customers";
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
            this.lblSub.Text = "Manage your customer list";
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
            // customerForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(1284, 761);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(1000, 620);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Customers - Subin Management System";
            this.Controls.Add(this.root);
            this.Name = "customerForm";
            this.headerRow.ResumeLayout(false);
            this.statsGrid.ResumeLayout(false);
            this.searchHost.ResumeLayout(false);
            this.listHeader.ResumeLayout(false);
            this.listCard.ResumeLayout(false);
            this.rightPanel.ResumeLayout(false);
            this.txtContactHost.ResumeLayout(false);
            this.txtNameHost.ResumeLayout(false);
            this.txtIDHost.ResumeLayout(false);
            this.detailsLayout.ResumeLayout(false);
            this.detailsCard.ResumeLayout(false);
            this.flow.ResumeLayout(false);
            this.actionsCard.ResumeLayout(false);
            this.leftPanel.ResumeLayout(false);
            this.mainLayout.ResumeLayout(false);
            this.root.ResumeLayout(false);
            this.detailsLayout.PerformLayout();
            this.flow.PerformLayout();
            this.mainLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel root;
        private System.Windows.Forms.TableLayoutPanel mainLayout;
        private System.Windows.Forms.Panel leftPanel;
        private OOAD.Card actionsCard;
        private System.Windows.Forms.FlowLayoutPanel flow;
        private OOAD.IconButton btnAdd;
        private OOAD.IconButton btnSave;
        private OOAD.IconButton btnUpdate;
        private OOAD.IconButton btnDelete;
        private OOAD.IconButton btnClear;
        private OOAD.IconButton btnPrint;
        private System.Windows.Forms.Panel leftGap;
        private OOAD.Card detailsCard;
        private System.Windows.Forms.TableLayoutPanel detailsLayout;
        private System.Windows.Forms.Label txtIDCaption;
        private OOAD.FieldHost txtIDHost;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label txtNameCaption;
        private OOAD.FieldHost txtNameHost;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label txtContactCaption;
        private OOAD.FieldHost txtContactHost;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.Panel rightPanel;
        private OOAD.Card listCard;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Panel listHeader;
        private System.Windows.Forms.Label lblCustomerList;
        private OOAD.FieldHost searchHost;
        private System.Windows.Forms.TextBox txtSearch;
        private OOAD.IconButton btnSearch;
        private System.Windows.Forms.Panel rightGap;
        private OOAD.CardGrid statsGrid;
        private OOAD.StatCard cardTotal;
        private OOAD.StatCard cardWithContact;
        private System.Windows.Forms.Panel headerRow;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Label lblUpdated;
    }
}
