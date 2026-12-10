namespace OOAD
{
    partial class OrderDetailForm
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
            this.btnRefresh = new OOAD.IconButton();
            this.btnPrint = new OOAD.IconButton();
            this.btnClose = new OOAD.IconButton();
            this.leftGap2 = new System.Windows.Forms.Panel();
            this.entryCard = new OOAD.Card();
            this.btnRow = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAddLine = new OOAD.IconButton();
            this.btnClearEntry = new OOAD.IconButton();
            this.amountRow = new System.Windows.Forms.TableLayoutPanel();
            this.lblAmount = new System.Windows.Forms.Label();
            this.txtAmountHost = new OOAD.FieldHost();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.productHintWrap = new System.Windows.Forms.Panel();
            this.lblProductHint = new System.Windows.Forms.Label();
            this.entry1 = new System.Windows.Forms.TableLayoutPanel();
            this.cboProductHost = new OOAD.FieldHost();
            this.cboProduct = new System.Windows.Forms.ComboBox();
            this.txtQtyHost = new OOAD.FieldHost();
            this.txtQty = new System.Windows.Forms.TextBox();
            this.txtPriceHost = new OOAD.FieldHost();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.colHeaders = new System.Windows.Forms.TableLayoutPanel();
            this.lblHdrProduct = new System.Windows.Forms.Label();
            this.lblHdrQty = new System.Windows.Forms.Label();
            this.lblHdrPrice = new System.Windows.Forms.Label();
            this.leftGap1 = new System.Windows.Forms.Panel();
            this.filterCard = new OOAD.Card();
            this.filterWrap = new System.Windows.Forms.Panel();
            this.hintWrap = new System.Windows.Forms.Panel();
            this.lblOrderInfo = new System.Windows.Forms.Label();
            this.cboOrderHost = new OOAD.FieldHost();
            this.cboOrder = new System.Windows.Forms.ComboBox();
            this.rightPanel = new System.Windows.Forms.Panel();
            this.listCard = new OOAD.Card();
            this.dgvDetails = new System.Windows.Forms.DataGridView();
            this.totalRow = new System.Windows.Forms.Panel();
            this.lblTotalCaption = new System.Windows.Forms.Label();
            this.btnRemoveLine = new OOAD.IconButton();
            this.txtTotalAmount = new System.Windows.Forms.TextBox();
            this.listHeader = new System.Windows.Forms.Panel();
            this.lblDetailList = new System.Windows.Forms.Label();
            this.searchHost = new OOAD.FieldHost();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new OOAD.IconButton();
            this.rightGap = new System.Windows.Forms.Panel();
            this.statsGrid = new OOAD.CardGrid();
            this.cardLines = new OOAD.StatCard();
            this.cardProducts = new OOAD.StatCard();
            this.cardQty = new OOAD.StatCard();
            this.cardValue = new OOAD.StatCard();
            this.headerRow = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.lblUpdated = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).BeginInit();
            this.root.SuspendLayout();
            this.mainLayout.SuspendLayout();
            this.leftPanel.SuspendLayout();
            this.actionsCard.SuspendLayout();
            this.flow.SuspendLayout();
            this.entryCard.SuspendLayout();
            this.btnRow.SuspendLayout();
            this.amountRow.SuspendLayout();
            this.txtAmountHost.SuspendLayout();
            this.productHintWrap.SuspendLayout();
            this.entry1.SuspendLayout();
            this.cboProductHost.SuspendLayout();
            this.txtQtyHost.SuspendLayout();
            this.txtPriceHost.SuspendLayout();
            this.colHeaders.SuspendLayout();
            this.filterCard.SuspendLayout();
            this.filterWrap.SuspendLayout();
            this.hintWrap.SuspendLayout();
            this.cboOrderHost.SuspendLayout();
            this.rightPanel.SuspendLayout();
            this.listCard.SuspendLayout();
            this.totalRow.SuspendLayout();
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
            this.leftPanel.Controls.Add(this.leftGap2);
            this.leftPanel.Controls.Add(this.entryCard);
            this.leftPanel.Controls.Add(this.leftGap1);
            this.leftPanel.Controls.Add(this.filterCard);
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
            this.actionsCard.Size = new System.Drawing.Size(400, 130);
            this.actionsCard.Name = "actionsCard";
            this.actionsCard.TabIndex = 0;
            //
            // flow
            //
            this.flow.Controls.Add(this.btnRefresh);
            this.flow.Controls.Add(this.btnPrint);
            this.flow.Controls.Add(this.btnClose);
            this.flow.BackColor = System.Drawing.Color.Transparent;
            this.flow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flow.Size = new System.Drawing.Size(360, 150);
            this.flow.Name = "flow";
            this.flow.TabIndex = 0;
            this.flow.SizeChanged += new System.EventHandler(this.flow_SizeChanged);
            //
            // btnRefresh
            //
            this.btnRefresh.FallbackGlyph = "\u21BB";
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(0, 0, 8, 10);
            this.btnRefresh.MdlGlyph = "\uE895";
            this.btnRefresh.Size = new System.Drawing.Size(130, 42);
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.TabIndex = 0;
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
            this.btnPrint.TabIndex = 1;
            //
            // btnClose
            //
            this.btnClose.FallbackGlyph = "\u2715";
            this.btnClose.Margin = new System.Windows.Forms.Padding(0, 0, 8, 10);
            this.btnClose.MdlGlyph = "\uE894";
            this.btnClose.Size = new System.Drawing.Size(130, 42);
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Name = "btnClose";
            this.btnClose.TabIndex = 2;
            //
            // leftGap2
            //
            this.leftGap2.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.leftGap2.Dock = System.Windows.Forms.DockStyle.Top;
            this.leftGap2.Size = new System.Drawing.Size(400, 20);
            this.leftGap2.Name = "leftGap2";
            this.leftGap2.TabIndex = 1;
            //
            // entryCard
            //
            this.entryCard.Controls.Add(this.btnRow);
            this.entryCard.Controls.Add(this.amountRow);
            this.entryCard.Controls.Add(this.productHintWrap);
            this.entryCard.Controls.Add(this.entry1);
            this.entryCard.Controls.Add(this.colHeaders);
            this.entryCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.entryCard.Heading = "Add a line";
            this.entryCard.Size = new System.Drawing.Size(400, 340);
            this.entryCard.Name = "entryCard";
            this.entryCard.TabIndex = 2;
            //
            // btnRow
            //
            this.btnRow.Controls.Add(this.btnAddLine);
            this.btnRow.Controls.Add(this.btnClearEntry);
            this.btnRow.BackColor = System.Drawing.Color.Transparent;
            this.btnRow.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnRow.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.btnRow.Size = new System.Drawing.Size(400, 56);
            this.btnRow.Name = "btnRow";
            this.btnRow.TabIndex = 0;
            //
            // btnAddLine
            //
            this.btnAddLine.FallbackGlyph = "+";
            this.btnAddLine.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnAddLine.MdlGlyph = "\uE74E";
            this.btnAddLine.Primary = true;
            this.btnAddLine.Size = new System.Drawing.Size(130, 42);
            this.btnAddLine.Text = "Add line";
            this.btnAddLine.UseVisualStyleBackColor = false;
            this.btnAddLine.Name = "btnAddLine";
            this.btnAddLine.TabIndex = 0;
            //
            // btnClearEntry
            //
            this.btnClearEntry.FallbackGlyph = "\u21BA";
            this.btnClearEntry.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.btnClearEntry.MdlGlyph = "\uE894";
            this.btnClearEntry.Size = new System.Drawing.Size(110, 42);
            this.btnClearEntry.Text = "Clear";
            this.btnClearEntry.UseVisualStyleBackColor = false;
            this.btnClearEntry.Name = "btnClearEntry";
            this.btnClearEntry.TabIndex = 1;
            //
            // amountRow
            //
            this.amountRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.amountRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.amountRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.amountRow.Controls.Add(this.lblAmount, 0, 0);
            this.amountRow.Controls.Add(this.txtAmountHost, 1, 0);
            this.amountRow.BackColor = System.Drawing.Color.Transparent;
            this.amountRow.ColumnCount = 3;
            this.amountRow.Dock = System.Windows.Forms.DockStyle.Top;
            this.amountRow.Size = new System.Drawing.Size(400, 54);
            this.amountRow.Name = "amountRow";
            this.amountRow.RowCount = 1;
            this.amountRow.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.amountRow.TabIndex = 1;
            //
            // lblAmount
            //
            this.lblAmount.BackColor = System.Drawing.Color.Transparent;
            this.lblAmount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAmount.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblAmount.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblAmount.Text = "Amount:";
            this.lblAmount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.TabIndex = 0;
            //
            // txtAmountHost
            //
            this.txtAmountHost.Controls.Add(this.txtAmount);
            this.txtAmountHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAmountHost.Margin = new System.Windows.Forms.Padding(0, 6, 6, 6);
            this.txtAmountHost.Name = "txtAmountHost";
            this.txtAmountHost.TabIndex = 1;
            //
            // txtAmount
            //
            this.txtAmount.BackColor = System.Drawing.Color.White;
            this.txtAmount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAmount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAmount.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.txtAmount.Location = new System.Drawing.Point(12, 10);
            this.txtAmount.ReadOnly = true;
            this.txtAmount.Size = new System.Drawing.Size(150, 20);
            this.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.TabIndex = 0;
            //
            // productHintWrap
            //
            this.productHintWrap.Controls.Add(this.lblProductHint);
            this.productHintWrap.BackColor = System.Drawing.Color.Transparent;
            this.productHintWrap.Dock = System.Windows.Forms.DockStyle.Top;
            this.productHintWrap.Size = new System.Drawing.Size(400, 22);
            this.productHintWrap.Name = "productHintWrap";
            this.productHintWrap.TabIndex = 2;
            //
            // lblProductHint
            //
            this.lblProductHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblProductHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblProductHint.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblProductHint.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblProductHint.AutoSize = false;
            this.lblProductHint.Text = "Pick a product — price fills automatically";
            this.lblProductHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblProductHint.Name = "lblProductHint";
            this.lblProductHint.TabIndex = 0;
            //
            // entry1
            //
            this.entry1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.entry1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.entry1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.entry1.Controls.Add(this.cboProductHost, 0, 0);
            this.entry1.Controls.Add(this.txtQtyHost, 1, 0);
            this.entry1.Controls.Add(this.txtPriceHost, 2, 0);
            this.entry1.BackColor = System.Drawing.Color.Transparent;
            this.entry1.ColumnCount = 3;
            this.entry1.Dock = System.Windows.Forms.DockStyle.Top;
            this.entry1.Size = new System.Drawing.Size(400, 54);
            this.entry1.Name = "entry1";
            this.entry1.RowCount = 1;
            this.entry1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.entry1.TabIndex = 3;
            //
            // cboProductHost
            //
            this.cboProductHost.Controls.Add(this.cboProduct);
            this.cboProductHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboProductHost.Margin = new System.Windows.Forms.Padding(0, 6, 6, 6);
            this.cboProductHost.Name = "cboProductHost";
            this.cboProductHost.TabIndex = 0;
            //
            // cboProduct
            //
            this.cboProduct.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cboProduct.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cboProduct.BackColor = System.Drawing.Color.White;
            this.cboProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cboProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboProduct.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboProduct.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.cboProduct.FormattingEnabled = true;
            this.cboProduct.IntegralHeight = false;
            this.cboProduct.Location = new System.Drawing.Point(6, 8);
            this.cboProduct.MaxDropDownItems = 12;
            this.cboProduct.Size = new System.Drawing.Size(200, 25);
            this.cboProduct.Name = "cboProduct";
            this.cboProduct.TabIndex = 0;
            //
            // txtQtyHost
            //
            this.txtQtyHost.Controls.Add(this.txtQty);
            this.txtQtyHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtQtyHost.Margin = new System.Windows.Forms.Padding(0, 6, 6, 6);
            this.txtQtyHost.Name = "txtQtyHost";
            this.txtQtyHost.TabIndex = 1;
            //
            // txtQty
            //
            this.txtQty.BackColor = System.Drawing.Color.White;
            this.txtQty.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtQty.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtQty.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtQty.Location = new System.Drawing.Point(12, 10);
            this.txtQty.Size = new System.Drawing.Size(150, 20);
            this.txtQty.Text = "1";
            this.txtQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtQty.Name = "txtQty";
            this.txtQty.TabIndex = 0;
            //
            // txtPriceHost
            //
            this.txtPriceHost.Controls.Add(this.txtPrice);
            this.txtPriceHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPriceHost.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
            this.txtPriceHost.Name = "txtPriceHost";
            this.txtPriceHost.TabIndex = 2;
            //
            // txtPrice
            //
            this.txtPrice.BackColor = System.Drawing.Color.White;
            this.txtPrice.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPrice.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPrice.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtPrice.Location = new System.Drawing.Point(12, 10);
            this.txtPrice.Size = new System.Drawing.Size(150, 20);
            this.txtPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.TabIndex = 0;
            //
            // colHeaders
            //
            this.colHeaders.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.colHeaders.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.colHeaders.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.colHeaders.Controls.Add(this.lblHdrProduct, 0, 0);
            this.colHeaders.Controls.Add(this.lblHdrQty, 1, 0);
            this.colHeaders.Controls.Add(this.lblHdrPrice, 2, 0);
            this.colHeaders.BackColor = System.Drawing.Color.Transparent;
            this.colHeaders.ColumnCount = 3;
            this.colHeaders.Dock = System.Windows.Forms.DockStyle.Top;
            this.colHeaders.Size = new System.Drawing.Size(400, 22);
            this.colHeaders.Name = "colHeaders";
            this.colHeaders.RowCount = 1;
            this.colHeaders.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.colHeaders.TabIndex = 4;
            //
            // lblHdrProduct
            //
            this.lblHdrProduct.BackColor = System.Drawing.Color.Transparent;
            this.lblHdrProduct.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHdrProduct.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F);
            this.lblHdrProduct.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblHdrProduct.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblHdrProduct.Text = "Product";
            this.lblHdrProduct.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHdrProduct.Name = "lblHdrProduct";
            this.lblHdrProduct.TabIndex = 0;
            //
            // lblHdrQty
            //
            this.lblHdrQty.BackColor = System.Drawing.Color.Transparent;
            this.lblHdrQty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHdrQty.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F);
            this.lblHdrQty.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblHdrQty.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblHdrQty.Text = "Qty";
            this.lblHdrQty.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHdrQty.Name = "lblHdrQty";
            this.lblHdrQty.TabIndex = 1;
            //
            // lblHdrPrice
            //
            this.lblHdrPrice.BackColor = System.Drawing.Color.Transparent;
            this.lblHdrPrice.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHdrPrice.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F);
            this.lblHdrPrice.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblHdrPrice.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblHdrPrice.Text = "Price";
            this.lblHdrPrice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHdrPrice.Name = "lblHdrPrice";
            this.lblHdrPrice.TabIndex = 2;
            //
            // leftGap1
            //
            this.leftGap1.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.leftGap1.Dock = System.Windows.Forms.DockStyle.Top;
            this.leftGap1.Size = new System.Drawing.Size(400, 20);
            this.leftGap1.Name = "leftGap1";
            this.leftGap1.TabIndex = 3;
            //
            // filterCard
            //
            this.filterCard.Controls.Add(this.filterWrap);
            this.filterCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.filterCard.Heading = "Which order?";
            this.filterCard.Size = new System.Drawing.Size(400, 140);
            this.filterCard.Name = "filterCard";
            this.filterCard.TabIndex = 4;
            //
            // filterWrap
            //
            this.filterWrap.Controls.Add(this.hintWrap);
            this.filterWrap.Controls.Add(this.cboOrderHost);
            this.filterWrap.BackColor = System.Drawing.Color.Transparent;
            this.filterWrap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.filterWrap.Name = "filterWrap";
            this.filterWrap.TabIndex = 0;
            //
            // hintWrap
            //
            this.hintWrap.Controls.Add(this.lblOrderInfo);
            this.hintWrap.BackColor = System.Drawing.Color.Transparent;
            this.hintWrap.Dock = System.Windows.Forms.DockStyle.Top;
            this.hintWrap.Size = new System.Drawing.Size(400, 24);
            this.hintWrap.Name = "hintWrap";
            this.hintWrap.TabIndex = 0;
            //
            // lblOrderInfo
            //
            this.lblOrderInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOrderInfo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblOrderInfo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblOrderInfo.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblOrderInfo.AutoSize = false;
            this.lblOrderInfo.Text = "Select an order above to add or view line items";
            this.lblOrderInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblOrderInfo.Name = "lblOrderInfo";
            this.lblOrderInfo.TabIndex = 0;
            //
            // cboOrderHost
            //
            this.cboOrderHost.Controls.Add(this.cboOrder);
            this.cboOrderHost.Dock = System.Windows.Forms.DockStyle.Top;
            this.cboOrderHost.Size = new System.Drawing.Size(300, 44);
            this.cboOrderHost.Name = "cboOrderHost";
            this.cboOrderHost.TabIndex = 1;
            //
            // cboOrder
            //
            this.cboOrder.BackColor = System.Drawing.Color.White;
            this.cboOrder.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboOrder.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboOrder.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.cboOrder.FormattingEnabled = true;
            this.cboOrder.IntegralHeight = false;
            this.cboOrder.Location = new System.Drawing.Point(6, 8);
            this.cboOrder.MaxDropDownItems = 15;
            this.cboOrder.Size = new System.Drawing.Size(200, 25);
            this.cboOrder.Name = "cboOrder";
            this.cboOrder.TabIndex = 0;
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
            this.listCard.Controls.Add(this.dgvDetails);
            this.listCard.Controls.Add(this.totalRow);
            this.listCard.Controls.Add(this.listHeader);
            this.listCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listCard.Size = new System.Drawing.Size(600, 400);
            this.listCard.Name = "listCard";
            this.listCard.TabIndex = 0;
            //
            // dgvDetails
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
            this.dgvDetails.AllowUserToAddRows = false;
            this.dgvDetails.AllowUserToDeleteRows = false;
            this.dgvDetails.AllowUserToResizeRows = false;
            this.dgvDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetails.BackgroundColor = System.Drawing.Color.White;
            this.dgvDetails.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDetails.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDetails.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvDetails.ColumnHeadersHeight = 42;
            this.dgvDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dgvDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDetails.EnableHeadersVisualStyles = false;
            this.dgvDetails.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvDetails.MultiSelect = false;
            this.dgvDetails.ReadOnly = true;
            this.dgvDetails.RowHeadersVisible = false;
            this.dgvDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetails.Size = new System.Drawing.Size(600, 400);
            this.dgvDetails.Name = "dgvDetails";
            this.dgvDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvDetails.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvDetails.RowTemplate.Height = 40;
            this.dgvDetails.TabIndex = 0;
            //
            // totalRow
            //
            this.totalRow.Controls.Add(this.lblTotalCaption);
            this.totalRow.Controls.Add(this.btnRemoveLine);
            this.totalRow.Controls.Add(this.txtTotalAmount);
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
            // btnRemoveLine
            //
            this.btnRemoveLine.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnRemoveLine.Danger = true;
            this.btnRemoveLine.FallbackGlyph = "\u2715";
            this.btnRemoveLine.MdlGlyph = "\uE74D";
            this.btnRemoveLine.Size = new System.Drawing.Size(140, 38);
            this.btnRemoveLine.Text = "Remove line";
            this.btnRemoveLine.UseVisualStyleBackColor = false;
            this.btnRemoveLine.Location = new System.Drawing.Point(330, 3);
            this.btnRemoveLine.Name = "btnRemoveLine";
            this.btnRemoveLine.TabIndex = 1;
            //
            // txtTotalAmount
            //
            this.txtTotalAmount.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.txtTotalAmount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTotalAmount.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.txtTotalAmount.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtTotalAmount.Location = new System.Drawing.Point(190, 9);
            this.txtTotalAmount.ReadOnly = true;
            this.txtTotalAmount.Size = new System.Drawing.Size(160, 24);
            this.txtTotalAmount.Text = "0.00";
            this.txtTotalAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtTotalAmount.Name = "txtTotalAmount";
            this.txtTotalAmount.TabIndex = 2;
            //
            // listHeader
            //
            this.listHeader.Controls.Add(this.lblDetailList);
            this.listHeader.Controls.Add(this.searchHost);
            this.listHeader.Controls.Add(this.btnSearch);
            this.listHeader.BackColor = System.Drawing.Color.Transparent;
            this.listHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.listHeader.Size = new System.Drawing.Size(400, 48);
            this.listHeader.Name = "listHeader";
            this.listHeader.TabIndex = 2;
            this.listHeader.Resize += new System.EventHandler(this.listHeader_Resize);
            //
            // lblDetailList
            //
            this.lblDetailList.AutoSize = true;
            this.lblDetailList.BackColor = System.Drawing.Color.Transparent;
            this.lblDetailList.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblDetailList.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblDetailList.Location = new System.Drawing.Point(0, 12);
            this.lblDetailList.Text = "Order lines";
            this.lblDetailList.Name = "lblDetailList";
            this.lblDetailList.TabIndex = 0;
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
            this.statsGrid.Controls.Add(this.cardLines);
            this.statsGrid.Controls.Add(this.cardProducts);
            this.statsGrid.Controls.Add(this.cardQty);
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
            // cardLines
            //
            this.cardLines.Featured = true;
            this.cardLines.Size = new System.Drawing.Size(180, 92);
            this.cardLines.Title = "Lines";
            this.cardLines.Name = "cardLines";
            this.cardLines.TabIndex = 0;
            //
            // cardProducts
            //
            this.cardProducts.Accent = System.Drawing.Color.FromArgb(234, 179, 8);
            this.cardProducts.Size = new System.Drawing.Size(180, 92);
            this.cardProducts.Title = "Distinct products";
            this.cardProducts.Name = "cardProducts";
            this.cardProducts.TabIndex = 1;
            //
            // cardQty
            //
            this.cardQty.Accent = System.Drawing.Color.FromArgb(234, 179, 8);
            this.cardQty.Size = new System.Drawing.Size(180, 92);
            this.cardQty.Title = "Total quantity";
            this.cardQty.Name = "cardQty";
            this.cardQty.TabIndex = 2;
            //
            // cardValue
            //
            this.cardValue.Accent = System.Drawing.Color.FromArgb(22, 163, 74);
            this.cardValue.Size = new System.Drawing.Size(180, 92);
            this.cardValue.Title = "Order value";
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
            this.lblTitle.Text = "Order details";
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
            this.lblSub.Text = "Add, review, or remove items from an order";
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
            // OrderDetailForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(1284, 761);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(1000, 620);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Order Details - Subin Management System";
            this.Controls.Add(this.root);
            this.Name = "OrderDetailForm";
            this.headerRow.ResumeLayout(false);
            this.statsGrid.ResumeLayout(false);
            this.searchHost.ResumeLayout(false);
            this.listHeader.ResumeLayout(false);
            this.totalRow.ResumeLayout(false);
            this.listCard.ResumeLayout(false);
            this.rightPanel.ResumeLayout(false);
            this.cboOrderHost.ResumeLayout(false);
            this.hintWrap.ResumeLayout(false);
            this.filterWrap.ResumeLayout(false);
            this.filterCard.ResumeLayout(false);
            this.colHeaders.ResumeLayout(false);
            this.txtPriceHost.ResumeLayout(false);
            this.txtQtyHost.ResumeLayout(false);
            this.cboProductHost.ResumeLayout(false);
            this.entry1.ResumeLayout(false);
            this.productHintWrap.ResumeLayout(false);
            this.txtAmountHost.ResumeLayout(false);
            this.amountRow.ResumeLayout(false);
            this.btnRow.ResumeLayout(false);
            this.entryCard.ResumeLayout(false);
            this.flow.ResumeLayout(false);
            this.actionsCard.ResumeLayout(false);
            this.leftPanel.ResumeLayout(false);
            this.mainLayout.ResumeLayout(false);
            this.root.ResumeLayout(false);
            this.colHeaders.PerformLayout();
            this.entry1.PerformLayout();
            this.amountRow.PerformLayout();
            this.btnRow.PerformLayout();
            this.flow.PerformLayout();
            this.mainLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel root;
        private System.Windows.Forms.TableLayoutPanel mainLayout;
        private System.Windows.Forms.Panel leftPanel;
        private OOAD.Card actionsCard;
        private System.Windows.Forms.FlowLayoutPanel flow;
        private OOAD.IconButton btnRefresh;
        private OOAD.IconButton btnPrint;
        private OOAD.IconButton btnClose;
        private System.Windows.Forms.Panel leftGap2;
        private OOAD.Card entryCard;
        private System.Windows.Forms.FlowLayoutPanel btnRow;
        private OOAD.IconButton btnAddLine;
        private OOAD.IconButton btnClearEntry;
        private System.Windows.Forms.TableLayoutPanel amountRow;
        private System.Windows.Forms.Label lblAmount;
        private OOAD.FieldHost txtAmountHost;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Panel productHintWrap;
        private System.Windows.Forms.Label lblProductHint;
        private System.Windows.Forms.TableLayoutPanel entry1;
        private OOAD.FieldHost cboProductHost;
        private System.Windows.Forms.ComboBox cboProduct;
        private OOAD.FieldHost txtQtyHost;
        private System.Windows.Forms.TextBox txtQty;
        private OOAD.FieldHost txtPriceHost;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.TableLayoutPanel colHeaders;
        private System.Windows.Forms.Label lblHdrProduct;
        private System.Windows.Forms.Label lblHdrQty;
        private System.Windows.Forms.Label lblHdrPrice;
        private System.Windows.Forms.Panel leftGap1;
        private OOAD.Card filterCard;
        private System.Windows.Forms.Panel filterWrap;
        private System.Windows.Forms.Panel hintWrap;
        private System.Windows.Forms.Label lblOrderInfo;
        private OOAD.FieldHost cboOrderHost;
        private System.Windows.Forms.ComboBox cboOrder;
        private System.Windows.Forms.Panel rightPanel;
        private OOAD.Card listCard;
        private System.Windows.Forms.DataGridView dgvDetails;
        private System.Windows.Forms.Panel totalRow;
        private System.Windows.Forms.Label lblTotalCaption;
        private OOAD.IconButton btnRemoveLine;
        private System.Windows.Forms.TextBox txtTotalAmount;
        private System.Windows.Forms.Panel listHeader;
        private System.Windows.Forms.Label lblDetailList;
        private OOAD.FieldHost searchHost;
        private System.Windows.Forms.TextBox txtSearch;
        private OOAD.IconButton btnSearch;
        private System.Windows.Forms.Panel rightGap;
        private OOAD.CardGrid statsGrid;
        private OOAD.StatCard cardLines;
        private OOAD.StatCard cardProducts;
        private OOAD.StatCard cardQty;
        private OOAD.StatCard cardValue;
        private System.Windows.Forms.Panel headerRow;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Label lblUpdated;
    }
}
