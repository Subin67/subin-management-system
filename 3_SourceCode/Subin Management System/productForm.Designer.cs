namespace OOAD
{
    partial class ProductForm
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
            this.btnImport = new OOAD.IconButton();
            this.btnExport = new OOAD.IconButton();
            this.lblImportStatus = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.leftGap = new System.Windows.Forms.Panel();
            this.detailsCard = new OOAD.Card();
            this.detailsLayout = new System.Windows.Forms.TableLayoutPanel();
            this.txtProCodeCaption = new System.Windows.Forms.Label();
            this.txtProCodeHost = new OOAD.FieldHost();
            this.txtProCode = new System.Windows.Forms.TextBox();
            this.txtProNameCaption = new System.Windows.Forms.Label();
            this.txtProNameHost = new OOAD.FieldHost();
            this.txtProName = new System.Windows.Forms.TextBox();
            this.txtQtyCaption = new System.Windows.Forms.Label();
            this.txtQtyHost = new OOAD.FieldHost();
            this.txtQty = new System.Windows.Forms.TextBox();
            this.txtUPISCaption = new System.Windows.Forms.Label();
            this.txtUPISHost = new OOAD.FieldHost();
            this.txtUPIS = new System.Windows.Forms.TextBox();
            this.txtSUPCaption = new System.Windows.Forms.Label();
            this.txtSUPHost = new OOAD.FieldHost();
            this.txtSUP = new System.Windows.Forms.TextBox();
            this.txtStockValueCaption = new System.Windows.Forms.Label();
            this.txtStockValueHost = new OOAD.FieldHost();
            this.txtStockValue = new System.Windows.Forms.TextBox();
            this.rightPanel = new System.Windows.Forms.Panel();
            this.listCard = new OOAD.Card();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.listHeader = new System.Windows.Forms.Panel();
            this.lblProductList = new System.Windows.Forms.Label();
            this.searchHost = new OOAD.FieldHost();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new OOAD.IconButton();
            this.rightGap = new System.Windows.Forms.Panel();
            this.statsGrid = new OOAD.CardGrid();
            this.cardTotal = new OOAD.StatCard();
            this.cardStockValue = new OOAD.StatCard();
            this.cardAvgPrice = new OOAD.StatCard();
            this.cardOutOfStock = new OOAD.StatCard();
            this.headerRow = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.lblUpdated = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.root.SuspendLayout();
            this.mainLayout.SuspendLayout();
            this.leftPanel.SuspendLayout();
            this.actionsCard.SuspendLayout();
            this.flow.SuspendLayout();
            this.detailsCard.SuspendLayout();
            this.detailsLayout.SuspendLayout();
            this.txtProCodeHost.SuspendLayout();
            this.txtProNameHost.SuspendLayout();
            this.txtQtyHost.SuspendLayout();
            this.txtUPISHost.SuspendLayout();
            this.txtSUPHost.SuspendLayout();
            this.txtStockValueHost.SuspendLayout();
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
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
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
            this.actionsCard.Controls.Add(this.lblImportStatus);
            this.actionsCard.Controls.Add(this.progressBar);
            this.actionsCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.actionsCard.Heading = "Actions";
            this.actionsCard.Size = new System.Drawing.Size(400, 290);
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
            this.flow.Controls.Add(this.btnImport);
            this.flow.Controls.Add(this.btnExport);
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
            // btnImport
            //
            this.btnImport.FallbackGlyph = "\u2193";
            this.btnImport.Margin = new System.Windows.Forms.Padding(0, 0, 8, 10);
            this.btnImport.MdlGlyph = "\uE896";
            this.btnImport.Size = new System.Drawing.Size(120, 42);
            this.btnImport.Text = "Import CSV";
            this.btnImport.UseVisualStyleBackColor = false;
            this.btnImport.Name = "btnImport";
            this.btnImport.TabIndex = 5;
            //
            // btnExport
            //
            this.btnExport.FallbackGlyph = "\u2191";
            this.btnExport.Margin = new System.Windows.Forms.Padding(0, 0, 8, 10);
            this.btnExport.MdlGlyph = "\uE898";
            this.btnExport.Size = new System.Drawing.Size(120, 42);
            this.btnExport.Text = "Export CSV";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Name = "btnExport";
            this.btnExport.TabIndex = 6;
            //
            // lblImportStatus
            //
            this.lblImportStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblImportStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblImportStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblImportStatus.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblImportStatus.AutoSize = false;
            this.lblImportStatus.Size = new System.Drawing.Size(360, 24);
            this.lblImportStatus.Text = "";
            this.lblImportStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblImportStatus.Name = "lblImportStatus";
            this.lblImportStatus.TabIndex = 1;
            //
            // progressBar
            //
            this.progressBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.progressBar.Size = new System.Drawing.Size(360, 6);
            this.progressBar.Visible = false;
            this.progressBar.Name = "progressBar";
            this.progressBar.TabIndex = 2;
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
            this.detailsCard.Heading = "Product details";
            this.detailsCard.Size = new System.Drawing.Size(400, 400);
            this.detailsCard.Name = "detailsCard";
            this.detailsCard.TabIndex = 2;
            //
            // detailsLayout
            //
            this.detailsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.detailsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.detailsLayout.Controls.Add(this.txtProCodeCaption, 0, 0);
            this.detailsLayout.Controls.Add(this.txtProCodeHost, 1, 0);
            this.detailsLayout.Controls.Add(this.txtProNameCaption, 0, 1);
            this.detailsLayout.Controls.Add(this.txtProNameHost, 1, 1);
            this.detailsLayout.Controls.Add(this.txtQtyCaption, 0, 2);
            this.detailsLayout.Controls.Add(this.txtQtyHost, 1, 2);
            this.detailsLayout.Controls.Add(this.txtUPISCaption, 0, 3);
            this.detailsLayout.Controls.Add(this.txtUPISHost, 1, 3);
            this.detailsLayout.Controls.Add(this.txtSUPCaption, 0, 4);
            this.detailsLayout.Controls.Add(this.txtSUPHost, 1, 4);
            this.detailsLayout.Controls.Add(this.txtStockValueCaption, 0, 5);
            this.detailsLayout.Controls.Add(this.txtStockValueHost, 1, 5);
            this.detailsLayout.BackColor = System.Drawing.Color.Transparent;
            this.detailsLayout.ColumnCount = 2;
            this.detailsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.detailsLayout.Size = new System.Drawing.Size(400, 324);
            this.detailsLayout.Name = "detailsLayout";
            this.detailsLayout.RowCount = 6;
            this.detailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.detailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.detailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.detailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.detailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.detailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.detailsLayout.TabIndex = 0;
            //
            // txtProCodeCaption
            //
            this.txtProCodeCaption.BackColor = System.Drawing.Color.Transparent;
            this.txtProCodeCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtProCodeCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.txtProCodeCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtProCodeCaption.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.txtProCodeCaption.Text = "Product code";
            this.txtProCodeCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtProCodeCaption.Name = "txtProCodeCaption";
            this.txtProCodeCaption.TabIndex = 0;
            //
            // txtProCodeHost
            //
            this.txtProCodeHost.Controls.Add(this.txtProCode);
            this.txtProCodeHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtProCodeHost.Size = new System.Drawing.Size(200, 40);
            this.txtProCodeHost.Name = "txtProCodeHost";
            this.txtProCodeHost.TabIndex = 1;
            //
            // txtProCode
            //
            this.txtProCode.BackColor = System.Drawing.Color.White;
            this.txtProCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtProCode.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtProCode.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.txtProCode.Location = new System.Drawing.Point(12, 10);
            this.txtProCode.ReadOnly = true;
            this.txtProCode.Size = new System.Drawing.Size(150, 20);
            this.txtProCode.Name = "txtProCode";
            this.txtProCode.TabIndex = 0;
            //
            // txtProNameCaption
            //
            this.txtProNameCaption.BackColor = System.Drawing.Color.Transparent;
            this.txtProNameCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtProNameCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.txtProNameCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtProNameCaption.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.txtProNameCaption.Text = "Name";
            this.txtProNameCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtProNameCaption.Name = "txtProNameCaption";
            this.txtProNameCaption.TabIndex = 2;
            //
            // txtProNameHost
            //
            this.txtProNameHost.Controls.Add(this.txtProName);
            this.txtProNameHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtProNameHost.Size = new System.Drawing.Size(200, 40);
            this.txtProNameHost.Name = "txtProNameHost";
            this.txtProNameHost.TabIndex = 3;
            //
            // txtProName
            //
            this.txtProName.BackColor = System.Drawing.Color.White;
            this.txtProName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtProName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtProName.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtProName.Location = new System.Drawing.Point(12, 10);
            this.txtProName.Size = new System.Drawing.Size(150, 20);
            this.txtProName.Name = "txtProName";
            this.txtProName.TabIndex = 0;
            //
            // txtQtyCaption
            //
            this.txtQtyCaption.BackColor = System.Drawing.Color.Transparent;
            this.txtQtyCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtQtyCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.txtQtyCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtQtyCaption.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.txtQtyCaption.Text = "Quantity";
            this.txtQtyCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtQtyCaption.Name = "txtQtyCaption";
            this.txtQtyCaption.TabIndex = 4;
            //
            // txtQtyHost
            //
            this.txtQtyHost.Controls.Add(this.txtQty);
            this.txtQtyHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtQtyHost.Size = new System.Drawing.Size(200, 40);
            this.txtQtyHost.Name = "txtQtyHost";
            this.txtQtyHost.TabIndex = 5;
            //
            // txtQty
            //
            this.txtQty.BackColor = System.Drawing.Color.White;
            this.txtQty.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtQty.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtQty.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtQty.Location = new System.Drawing.Point(12, 10);
            this.txtQty.Size = new System.Drawing.Size(150, 20);
            this.txtQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtQty.Name = "txtQty";
            this.txtQty.TabIndex = 0;
            //
            // txtUPISCaption
            //
            this.txtUPISCaption.BackColor = System.Drawing.Color.Transparent;
            this.txtUPISCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtUPISCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.txtUPISCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtUPISCaption.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.txtUPISCaption.Text = "Unit price ($)";
            this.txtUPISCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtUPISCaption.Name = "txtUPISCaption";
            this.txtUPISCaption.TabIndex = 6;
            //
            // txtUPISHost
            //
            this.txtUPISHost.Controls.Add(this.txtUPIS);
            this.txtUPISHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtUPISHost.Size = new System.Drawing.Size(200, 40);
            this.txtUPISHost.Name = "txtUPISHost";
            this.txtUPISHost.TabIndex = 7;
            //
            // txtUPIS
            //
            this.txtUPIS.BackColor = System.Drawing.Color.White;
            this.txtUPIS.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUPIS.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtUPIS.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtUPIS.Location = new System.Drawing.Point(12, 10);
            this.txtUPIS.Size = new System.Drawing.Size(150, 20);
            this.txtUPIS.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtUPIS.Name = "txtUPIS";
            this.txtUPIS.TabIndex = 0;
            //
            // txtSUPCaption
            //
            this.txtSUPCaption.BackColor = System.Drawing.Color.Transparent;
            this.txtSUPCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSUPCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.txtSUPCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtSUPCaption.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.txtSUPCaption.Text = "Supplier price ($)";
            this.txtSUPCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtSUPCaption.Name = "txtSUPCaption";
            this.txtSUPCaption.TabIndex = 8;
            //
            // txtSUPHost
            //
            this.txtSUPHost.Controls.Add(this.txtSUP);
            this.txtSUPHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSUPHost.Size = new System.Drawing.Size(200, 40);
            this.txtSUPHost.Name = "txtSUPHost";
            this.txtSUPHost.TabIndex = 9;
            //
            // txtSUP
            //
            this.txtSUP.BackColor = System.Drawing.Color.White;
            this.txtSUP.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSUP.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSUP.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtSUP.Location = new System.Drawing.Point(12, 10);
            this.txtSUP.Size = new System.Drawing.Size(150, 20);
            this.txtSUP.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtSUP.Name = "txtSUP";
            this.txtSUP.TabIndex = 0;
            //
            // txtStockValueCaption
            //
            this.txtStockValueCaption.BackColor = System.Drawing.Color.Transparent;
            this.txtStockValueCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtStockValueCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.txtStockValueCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtStockValueCaption.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.txtStockValueCaption.Text = "Stock value ($)";
            this.txtStockValueCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtStockValueCaption.Name = "txtStockValueCaption";
            this.txtStockValueCaption.TabIndex = 10;
            //
            // txtStockValueHost
            //
            this.txtStockValueHost.Controls.Add(this.txtStockValue);
            this.txtStockValueHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtStockValueHost.Size = new System.Drawing.Size(200, 40);
            this.txtStockValueHost.Name = "txtStockValueHost";
            this.txtStockValueHost.TabIndex = 11;
            //
            // txtStockValue
            //
            this.txtStockValue.BackColor = System.Drawing.Color.White;
            this.txtStockValue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtStockValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtStockValue.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.txtStockValue.Location = new System.Drawing.Point(12, 10);
            this.txtStockValue.ReadOnly = true;
            this.txtStockValue.Size = new System.Drawing.Size(150, 20);
            this.txtStockValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtStockValue.Name = "txtStockValue";
            this.txtStockValue.TabIndex = 0;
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
            this.listCard.Controls.Add(this.dgvProducts);
            this.listCard.Controls.Add(this.listHeader);
            this.listCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listCard.Size = new System.Drawing.Size(600, 400);
            this.listCard.Name = "listCard";
            this.listCard.TabIndex = 0;
            //
            // dgvProducts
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
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AllowUserToDeleteRows = false;
            this.dgvProducts.AllowUserToResizeRows = false;
            this.dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.BackgroundColor = System.Drawing.Color.White;
            this.dgvProducts.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvProducts.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvProducts.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvProducts.ColumnHeadersHeight = 42;
            this.dgvProducts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dgvProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProducts.EnableHeadersVisualStyles = false;
            this.dgvProducts.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvProducts.MultiSelect = false;
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.RowHeadersVisible = false;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Size = new System.Drawing.Size(600, 400);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvProducts.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvProducts.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvProducts.RowTemplate.Height = 40;
            this.dgvProducts.TabIndex = 0;
            //
            // listHeader
            //
            this.listHeader.Controls.Add(this.lblProductList);
            this.listHeader.Controls.Add(this.searchHost);
            this.listHeader.Controls.Add(this.btnSearch);
            this.listHeader.BackColor = System.Drawing.Color.Transparent;
            this.listHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.listHeader.Size = new System.Drawing.Size(400, 48);
            this.listHeader.Name = "listHeader";
            this.listHeader.TabIndex = 1;
            this.listHeader.Resize += new System.EventHandler(this.listHeader_Resize);
            //
            // lblProductList
            //
            this.lblProductList.AutoSize = true;
            this.lblProductList.BackColor = System.Drawing.Color.Transparent;
            this.lblProductList.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblProductList.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblProductList.Location = new System.Drawing.Point(0, 12);
            this.lblProductList.Text = "Product list";
            this.lblProductList.Name = "lblProductList";
            this.lblProductList.TabIndex = 0;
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
            this.statsGrid.Controls.Add(this.cardStockValue);
            this.statsGrid.Controls.Add(this.cardAvgPrice);
            this.statsGrid.Controls.Add(this.cardOutOfStock);
            this.statsGrid.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.statsGrid.CardHeight = 92;
            this.statsGrid.Dock = System.Windows.Forms.DockStyle.Top;
            this.statsGrid.MaxColumns = 4;
            this.statsGrid.MinCardWidth = 160;
            this.statsGrid.Size = new System.Drawing.Size(600, 92);
            this.statsGrid.Name = "statsGrid";
            this.statsGrid.TabIndex = 2;
            //
            // cardTotal
            //
            this.cardTotal.Featured = true;
            this.cardTotal.Size = new System.Drawing.Size(180, 92);
            this.cardTotal.Title = "Total products";
            this.cardTotal.Name = "cardTotal";
            this.cardTotal.TabIndex = 0;
            //
            // cardStockValue
            //
            this.cardStockValue.Accent = System.Drawing.Color.FromArgb(234, 179, 8);
            this.cardStockValue.Size = new System.Drawing.Size(180, 92);
            this.cardStockValue.Title = "Stock value";
            this.cardStockValue.Name = "cardStockValue";
            this.cardStockValue.TabIndex = 1;
            //
            // cardAvgPrice
            //
            this.cardAvgPrice.Accent = System.Drawing.Color.FromArgb(234, 179, 8);
            this.cardAvgPrice.Size = new System.Drawing.Size(180, 92);
            this.cardAvgPrice.Title = "Avg unit price";
            this.cardAvgPrice.Name = "cardAvgPrice";
            this.cardAvgPrice.TabIndex = 2;
            //
            // cardOutOfStock
            //
            this.cardOutOfStock.Accent = System.Drawing.Color.FromArgb(220, 38, 38);
            this.cardOutOfStock.Size = new System.Drawing.Size(180, 92);
            this.cardOutOfStock.Title = "Out of stock";
            this.cardOutOfStock.Name = "cardOutOfStock";
            this.cardOutOfStock.TabIndex = 3;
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
            this.lblTitle.Text = "Products";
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
            this.lblSub.Text = "Track your inventory and pricing";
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
            // ProductForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(1284, 761);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(1000, 620);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Products - Subin Management System";
            this.Controls.Add(this.root);
            this.Name = "ProductForm";
            this.headerRow.ResumeLayout(false);
            this.statsGrid.ResumeLayout(false);
            this.searchHost.ResumeLayout(false);
            this.listHeader.ResumeLayout(false);
            this.listCard.ResumeLayout(false);
            this.rightPanel.ResumeLayout(false);
            this.txtStockValueHost.ResumeLayout(false);
            this.txtSUPHost.ResumeLayout(false);
            this.txtUPISHost.ResumeLayout(false);
            this.txtQtyHost.ResumeLayout(false);
            this.txtProNameHost.ResumeLayout(false);
            this.txtProCodeHost.ResumeLayout(false);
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
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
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
        private OOAD.IconButton btnImport;
        private OOAD.IconButton btnExport;
        private System.Windows.Forms.Label lblImportStatus;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Panel leftGap;
        private OOAD.Card detailsCard;
        private System.Windows.Forms.TableLayoutPanel detailsLayout;
        private System.Windows.Forms.Label txtProCodeCaption;
        private OOAD.FieldHost txtProCodeHost;
        private System.Windows.Forms.TextBox txtProCode;
        private System.Windows.Forms.Label txtProNameCaption;
        private OOAD.FieldHost txtProNameHost;
        private System.Windows.Forms.TextBox txtProName;
        private System.Windows.Forms.Label txtQtyCaption;
        private OOAD.FieldHost txtQtyHost;
        private System.Windows.Forms.TextBox txtQty;
        private System.Windows.Forms.Label txtUPISCaption;
        private OOAD.FieldHost txtUPISHost;
        private System.Windows.Forms.TextBox txtUPIS;
        private System.Windows.Forms.Label txtSUPCaption;
        private OOAD.FieldHost txtSUPHost;
        private System.Windows.Forms.TextBox txtSUP;
        private System.Windows.Forms.Label txtStockValueCaption;
        private OOAD.FieldHost txtStockValueHost;
        private System.Windows.Forms.TextBox txtStockValue;
        private System.Windows.Forms.Panel rightPanel;
        private OOAD.Card listCard;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.Panel listHeader;
        private System.Windows.Forms.Label lblProductList;
        private OOAD.FieldHost searchHost;
        private System.Windows.Forms.TextBox txtSearch;
        private OOAD.IconButton btnSearch;
        private System.Windows.Forms.Panel rightGap;
        private OOAD.CardGrid statsGrid;
        private OOAD.StatCard cardTotal;
        private OOAD.StatCard cardStockValue;
        private OOAD.StatCard cardAvgPrice;
        private OOAD.StatCard cardOutOfStock;
        private System.Windows.Forms.Panel headerRow;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Label lblUpdated;
    }
}
