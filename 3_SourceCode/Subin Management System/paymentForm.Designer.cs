namespace OOAD
{
    partial class paymentForm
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
            this.btnSave = new OOAD.IconButton();
            this.btnUpdate = new OOAD.IconButton();
            this.btnDelete = new OOAD.IconButton();
            this.btnPrint = new OOAD.IconButton();
            this.btnClear = new OOAD.IconButton();
            this.leftGap2 = new System.Windows.Forms.Panel();
            this.amountCard = new OOAD.Card();
            this.amountGrid = new System.Windows.Forms.TableLayoutPanel();
            this.txtTotalAmountCaption = new System.Windows.Forms.Label();
            this.txtTotalAmountHost = new OOAD.FieldHost();
            this.txtTotalAmount = new System.Windows.Forms.TextBox();
            this.txtAlreadyPaidCaption = new System.Windows.Forms.Label();
            this.txtAlreadyPaidHost = new OOAD.FieldHost();
            this.txtAlreadyPaid = new System.Windows.Forms.TextBox();
            this.txtAmountCaption = new System.Windows.Forms.Label();
            this.txtAmountHost = new OOAD.FieldHost();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.txtRemainingCaption = new System.Windows.Forms.Label();
            this.txtRemainingHost = new OOAD.FieldHost();
            this.txtRemaining = new System.Windows.Forms.TextBox();
            this.statusRow = new System.Windows.Forms.Panel();
            this.lblStatusCaption = new System.Windows.Forms.Label();
            this.statusFieldHost = new OOAD.FieldHost();
            this.statusHost = new System.Windows.Forms.Panel();
            this.lblStatusValue = new System.Windows.Forms.Label();
            this.leftGap1 = new System.Windows.Forms.Panel();
            this.headerCard = new OOAD.Card();
            this.headerGrid = new System.Windows.Forms.TableLayoutPanel();
            this.lblPayCode = new System.Windows.Forms.Label();
            this.txtPayCodeHost = new OOAD.FieldHost();
            this.txtPayCode = new System.Windows.Forms.TextBox();
            this.lblPayDate = new System.Windows.Forms.Label();
            this.dtpPayDateHost = new OOAD.FieldHost();
            this.dtpPayDate = new System.Windows.Forms.DateTimePicker();
            this.lblStaff = new System.Windows.Forms.Label();
            this.cmbStaffHost = new OOAD.FieldHost();
            this.cmbStaff = new System.Windows.Forms.ComboBox();
            this.lblInvoice = new System.Windows.Forms.Label();
            this.cmbInvoiceHost = new OOAD.FieldHost();
            this.cmbInvoice = new System.Windows.Forms.ComboBox();
            this.rightPanel = new System.Windows.Forms.Panel();
            this.listCard = new OOAD.Card();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.listHeader = new System.Windows.Forms.Panel();
            this.lblPaymentList = new System.Windows.Forms.Label();
            this.searchHost = new OOAD.FieldHost();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new OOAD.IconButton();
            this.rightGap = new System.Windows.Forms.Panel();
            this.statsGrid = new OOAD.CardGrid();
            this.cardTotal = new OOAD.StatCard();
            this.cardThisMonth = new OOAD.StatCard();
            this.cardValue = new OOAD.StatCard();
            this.cardAvg = new OOAD.StatCard();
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
            this.amountCard.SuspendLayout();
            this.amountGrid.SuspendLayout();
            this.txtTotalAmountHost.SuspendLayout();
            this.txtAlreadyPaidHost.SuspendLayout();
            this.txtAmountHost.SuspendLayout();
            this.txtRemainingHost.SuspendLayout();
            this.statusRow.SuspendLayout();
            this.statusFieldHost.SuspendLayout();
            this.statusHost.SuspendLayout();
            this.headerCard.SuspendLayout();
            this.headerGrid.SuspendLayout();
            this.txtPayCodeHost.SuspendLayout();
            this.dtpPayDateHost.SuspendLayout();
            this.cmbStaffHost.SuspendLayout();
            this.cmbInvoiceHost.SuspendLayout();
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
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48F));
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 52F));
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
            this.leftPanel.Controls.Add(this.amountCard);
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
            // btnUpdate
            //
            this.btnUpdate.FallbackGlyph = "\u270E";
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(0, 0, 8, 10);
            this.btnUpdate.MdlGlyph = "\uE70F";
            this.btnUpdate.Size = new System.Drawing.Size(130, 42);
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.TabIndex = 1;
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
            this.btnDelete.TabIndex = 2;
            //
            // btnPrint
            //
            this.btnPrint.FallbackGlyph = "\u2399";
            this.btnPrint.Margin = new System.Windows.Forms.Padding(0, 0, 8, 10);
            this.btnPrint.MdlGlyph = "\uE749";
            this.btnPrint.Size = new System.Drawing.Size(130, 42);
            this.btnPrint.Text = "Print list";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.TabIndex = 3;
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
            this.btnClear.TabIndex = 4;
            //
            // leftGap2
            //
            this.leftGap2.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.leftGap2.Dock = System.Windows.Forms.DockStyle.Top;
            this.leftGap2.Size = new System.Drawing.Size(400, 20);
            this.leftGap2.Name = "leftGap2";
            this.leftGap2.TabIndex = 1;
            //
            // amountCard
            //
            this.amountCard.Controls.Add(this.amountGrid);
            this.amountCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.amountCard.Heading = "Invoice summary";
            this.amountCard.Size = new System.Drawing.Size(400, 340);
            this.amountCard.Name = "amountCard";
            this.amountCard.TabIndex = 2;
            //
            // amountGrid
            //
            this.amountGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.amountGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.amountGrid.Controls.Add(this.txtTotalAmountCaption, 0, 0);
            this.amountGrid.Controls.Add(this.txtTotalAmountHost, 1, 0);
            this.amountGrid.Controls.Add(this.txtAlreadyPaidCaption, 0, 1);
            this.amountGrid.Controls.Add(this.txtAlreadyPaidHost, 1, 1);
            this.amountGrid.Controls.Add(this.txtAmountCaption, 0, 2);
            this.amountGrid.Controls.Add(this.txtAmountHost, 1, 2);
            this.amountGrid.Controls.Add(this.txtRemainingCaption, 0, 3);
            this.amountGrid.Controls.Add(this.txtRemainingHost, 1, 3);
            this.amountGrid.Controls.Add(this.statusRow, 0, 4);
            this.amountGrid.BackColor = System.Drawing.Color.Transparent;
            this.amountGrid.ColumnCount = 2;
            this.amountGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.amountGrid.Size = new System.Drawing.Size(400, 300);
            this.amountGrid.Name = "amountGrid";
            this.amountGrid.RowCount = 5;
            this.amountGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.amountGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.amountGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.amountGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.amountGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.amountGrid.TabIndex = 0;
            this.amountGrid.SetColumnSpan(this.statusRow, 2);
            //
            // txtTotalAmountCaption
            //
            this.txtTotalAmountCaption.BackColor = System.Drawing.Color.Transparent;
            this.txtTotalAmountCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTotalAmountCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.txtTotalAmountCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtTotalAmountCaption.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.txtTotalAmountCaption.Text = "Invoice total:";
            this.txtTotalAmountCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtTotalAmountCaption.Name = "txtTotalAmountCaption";
            this.txtTotalAmountCaption.TabIndex = 0;
            //
            // txtTotalAmountHost
            //
            this.txtTotalAmountHost.Controls.Add(this.txtTotalAmount);
            this.txtTotalAmountHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTotalAmountHost.Size = new System.Drawing.Size(200, 40);
            this.txtTotalAmountHost.Name = "txtTotalAmountHost";
            this.txtTotalAmountHost.TabIndex = 1;
            //
            // txtTotalAmount
            //
            this.txtTotalAmount.BackColor = System.Drawing.Color.White;
            this.txtTotalAmount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTotalAmount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTotalAmount.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.txtTotalAmount.Location = new System.Drawing.Point(12, 10);
            this.txtTotalAmount.ReadOnly = true;
            this.txtTotalAmount.Size = new System.Drawing.Size(150, 20);
            this.txtTotalAmount.Text = "0.00";
            this.txtTotalAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtTotalAmount.Name = "txtTotalAmount";
            this.txtTotalAmount.TabIndex = 0;
            //
            // txtAlreadyPaidCaption
            //
            this.txtAlreadyPaidCaption.BackColor = System.Drawing.Color.Transparent;
            this.txtAlreadyPaidCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAlreadyPaidCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.txtAlreadyPaidCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtAlreadyPaidCaption.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.txtAlreadyPaidCaption.Text = "Already paid:";
            this.txtAlreadyPaidCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtAlreadyPaidCaption.Name = "txtAlreadyPaidCaption";
            this.txtAlreadyPaidCaption.TabIndex = 2;
            //
            // txtAlreadyPaidHost
            //
            this.txtAlreadyPaidHost.Controls.Add(this.txtAlreadyPaid);
            this.txtAlreadyPaidHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAlreadyPaidHost.Size = new System.Drawing.Size(200, 40);
            this.txtAlreadyPaidHost.Name = "txtAlreadyPaidHost";
            this.txtAlreadyPaidHost.TabIndex = 3;
            //
            // txtAlreadyPaid
            //
            this.txtAlreadyPaid.BackColor = System.Drawing.Color.White;
            this.txtAlreadyPaid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAlreadyPaid.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAlreadyPaid.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.txtAlreadyPaid.Location = new System.Drawing.Point(12, 10);
            this.txtAlreadyPaid.ReadOnly = true;
            this.txtAlreadyPaid.Size = new System.Drawing.Size(150, 20);
            this.txtAlreadyPaid.Text = "0.00";
            this.txtAlreadyPaid.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtAlreadyPaid.Name = "txtAlreadyPaid";
            this.txtAlreadyPaid.TabIndex = 0;
            //
            // txtAmountCaption
            //
            this.txtAmountCaption.BackColor = System.Drawing.Color.Transparent;
            this.txtAmountCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAmountCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.txtAmountCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtAmountCaption.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.txtAmountCaption.Text = "This payment:";
            this.txtAmountCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtAmountCaption.Name = "txtAmountCaption";
            this.txtAmountCaption.TabIndex = 4;
            //
            // txtAmountHost
            //
            this.txtAmountHost.Controls.Add(this.txtAmount);
            this.txtAmountHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAmountHost.Size = new System.Drawing.Size(200, 40);
            this.txtAmountHost.Name = "txtAmountHost";
            this.txtAmountHost.TabIndex = 5;
            //
            // txtAmount
            //
            this.txtAmount.BackColor = System.Drawing.Color.White;
            this.txtAmount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAmount.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.txtAmount.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtAmount.Location = new System.Drawing.Point(12, 10);
            this.txtAmount.Size = new System.Drawing.Size(150, 24);
            this.txtAmount.Text = "0.00";
            this.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.TabIndex = 0;
            //
            // txtRemainingCaption
            //
            this.txtRemainingCaption.BackColor = System.Drawing.Color.Transparent;
            this.txtRemainingCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRemainingCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.txtRemainingCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtRemainingCaption.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.txtRemainingCaption.Text = "Remaining:";
            this.txtRemainingCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtRemainingCaption.Name = "txtRemainingCaption";
            this.txtRemainingCaption.TabIndex = 6;
            //
            // txtRemainingHost
            //
            this.txtRemainingHost.Controls.Add(this.txtRemaining);
            this.txtRemainingHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRemainingHost.Size = new System.Drawing.Size(200, 40);
            this.txtRemainingHost.Name = "txtRemainingHost";
            this.txtRemainingHost.TabIndex = 7;
            //
            // txtRemaining
            //
            this.txtRemaining.BackColor = System.Drawing.Color.White;
            this.txtRemaining.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRemaining.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.txtRemaining.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtRemaining.Location = new System.Drawing.Point(12, 10);
            this.txtRemaining.ReadOnly = true;
            this.txtRemaining.Size = new System.Drawing.Size(150, 24);
            this.txtRemaining.Text = "0.00";
            this.txtRemaining.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtRemaining.Name = "txtRemaining";
            this.txtRemaining.TabIndex = 0;
            //
            // statusRow
            //
            this.statusRow.Controls.Add(this.lblStatusCaption);
            this.statusRow.Controls.Add(this.statusFieldHost);
            this.statusRow.BackColor = System.Drawing.Color.Transparent;
            this.statusRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusRow.Name = "statusRow";
            this.statusRow.TabIndex = 8;
            this.statusRow.Resize += new System.EventHandler(this.statusRow_Resize);
            //
            // lblStatusCaption
            //
            this.lblStatusCaption.AutoSize = true;
            this.lblStatusCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblStatusCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblStatusCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblStatusCaption.Location = new System.Drawing.Point(0, 10);
            this.lblStatusCaption.Text = "Status:";
            this.lblStatusCaption.Name = "lblStatusCaption";
            this.lblStatusCaption.TabIndex = 0;
            //
            // statusFieldHost
            //
            this.statusFieldHost.Controls.Add(this.statusHost);
            this.statusFieldHost.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.statusFieldHost.Location = new System.Drawing.Point(150, 6);
            this.statusFieldHost.Size = new System.Drawing.Size(180, 40);
            this.statusFieldHost.Name = "statusFieldHost";
            this.statusFieldHost.TabIndex = 1;
            //
            // statusHost
            //
            this.statusHost.Controls.Add(this.lblStatusValue);
            this.statusHost.BackColor = System.Drawing.Color.Transparent;
            this.statusHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusHost.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.statusHost.Name = "statusHost";
            this.statusHost.TabIndex = 0;
            //
            // lblStatusValue
            //
            this.lblStatusValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatusValue.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblStatusValue.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblStatusValue.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblStatusValue.AutoSize = false;
            this.lblStatusValue.Text = "● Unpaid";
            this.lblStatusValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatusValue.Name = "lblStatusValue";
            this.lblStatusValue.TabIndex = 0;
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
            this.headerCard.Heading = "Payment header";
            this.headerCard.Size = new System.Drawing.Size(400, 240);
            this.headerCard.Name = "headerCard";
            this.headerCard.TabIndex = 4;
            //
            // headerGrid
            //
            this.headerGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.headerGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.headerGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.headerGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.headerGrid.Controls.Add(this.lblPayCode, 0, 0);
            this.headerGrid.Controls.Add(this.txtPayCodeHost, 1, 0);
            this.headerGrid.Controls.Add(this.lblPayDate, 2, 0);
            this.headerGrid.Controls.Add(this.dtpPayDateHost, 3, 0);
            this.headerGrid.Controls.Add(this.lblStaff, 0, 1);
            this.headerGrid.Controls.Add(this.cmbStaffHost, 1, 1);
            this.headerGrid.Controls.Add(this.lblInvoice, 2, 1);
            this.headerGrid.Controls.Add(this.cmbInvoiceHost, 3, 1);
            this.headerGrid.BackColor = System.Drawing.Color.Transparent;
            this.headerGrid.ColumnCount = 4;
            this.headerGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.headerGrid.Size = new System.Drawing.Size(400, 116);
            this.headerGrid.Name = "headerGrid";
            this.headerGrid.RowCount = 2;
            this.headerGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.headerGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.headerGrid.TabIndex = 0;
            //
            // lblPayCode
            //
            this.lblPayCode.BackColor = System.Drawing.Color.Transparent;
            this.lblPayCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPayCode.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblPayCode.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblPayCode.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblPayCode.Text = "Payment ID:";
            this.lblPayCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPayCode.Name = "lblPayCode";
            this.lblPayCode.TabIndex = 0;
            //
            // txtPayCodeHost
            //
            this.txtPayCodeHost.Controls.Add(this.txtPayCode);
            this.txtPayCodeHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPayCodeHost.Size = new System.Drawing.Size(200, 40);
            this.txtPayCodeHost.Name = "txtPayCodeHost";
            this.txtPayCodeHost.TabIndex = 1;
            //
            // txtPayCode
            //
            this.txtPayCode.BackColor = System.Drawing.Color.White;
            this.txtPayCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPayCode.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPayCode.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.txtPayCode.Location = new System.Drawing.Point(12, 10);
            this.txtPayCode.ReadOnly = true;
            this.txtPayCode.Size = new System.Drawing.Size(150, 20);
            this.txtPayCode.Text = "Auto";
            this.txtPayCode.Name = "txtPayCode";
            this.txtPayCode.TabIndex = 0;
            //
            // lblPayDate
            //
            this.lblPayDate.BackColor = System.Drawing.Color.Transparent;
            this.lblPayDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPayDate.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblPayDate.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblPayDate.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblPayDate.Text = "Date:";
            this.lblPayDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPayDate.Name = "lblPayDate";
            this.lblPayDate.TabIndex = 2;
            //
            // dtpPayDateHost
            //
            this.dtpPayDateHost.Controls.Add(this.dtpPayDate);
            this.dtpPayDateHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpPayDateHost.Size = new System.Drawing.Size(200, 40);
            this.dtpPayDateHost.Name = "dtpPayDateHost";
            this.dtpPayDateHost.TabIndex = 3;
            //
            // dtpPayDate
            //
            this.dtpPayDate.CalendarForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.dtpPayDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.dtpPayDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpPayDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpPayDate.Location = new System.Drawing.Point(6, 8);
            this.dtpPayDate.Size = new System.Drawing.Size(200, 25);
            this.dtpPayDate.Name = "dtpPayDate";
            this.dtpPayDate.TabIndex = 0;
            //
            // lblStaff
            //
            this.lblStaff.BackColor = System.Drawing.Color.Transparent;
            this.lblStaff.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStaff.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblStaff.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblStaff.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblStaff.Text = "Staff:";
            this.lblStaff.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStaff.Name = "lblStaff";
            this.lblStaff.TabIndex = 4;
            //
            // cmbStaffHost
            //
            this.cmbStaffHost.Controls.Add(this.cmbStaff);
            this.cmbStaffHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbStaffHost.Size = new System.Drawing.Size(200, 40);
            this.cmbStaffHost.Name = "cmbStaffHost";
            this.cmbStaffHost.TabIndex = 5;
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
            // lblInvoice
            //
            this.lblInvoice.BackColor = System.Drawing.Color.Transparent;
            this.lblInvoice.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInvoice.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblInvoice.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblInvoice.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblInvoice.Text = "Invoice:";
            this.lblInvoice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblInvoice.Name = "lblInvoice";
            this.lblInvoice.TabIndex = 6;
            //
            // cmbInvoiceHost
            //
            this.cmbInvoiceHost.Controls.Add(this.cmbInvoice);
            this.cmbInvoiceHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbInvoiceHost.Size = new System.Drawing.Size(200, 40);
            this.cmbInvoiceHost.Name = "cmbInvoiceHost";
            this.cmbInvoiceHost.TabIndex = 7;
            //
            // cmbInvoice
            //
            this.cmbInvoice.BackColor = System.Drawing.Color.White;
            this.cmbInvoice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInvoice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbInvoice.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbInvoice.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.cmbInvoice.FormattingEnabled = true;
            this.cmbInvoice.IntegralHeight = false;
            this.cmbInvoice.Location = new System.Drawing.Point(6, 8);
            this.cmbInvoice.MaxDropDownItems = 15;
            this.cmbInvoice.Size = new System.Drawing.Size(200, 25);
            this.cmbInvoice.Name = "cmbInvoice";
            this.cmbInvoice.TabIndex = 0;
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
            this.listHeader.Controls.Add(this.lblPaymentList);
            this.listHeader.Controls.Add(this.searchHost);
            this.listHeader.Controls.Add(this.btnSearch);
            this.listHeader.BackColor = System.Drawing.Color.Transparent;
            this.listHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.listHeader.Size = new System.Drawing.Size(400, 48);
            this.listHeader.Name = "listHeader";
            this.listHeader.TabIndex = 1;
            this.listHeader.Resize += new System.EventHandler(this.listHeader_Resize);
            //
            // lblPaymentList
            //
            this.lblPaymentList.AutoSize = true;
            this.lblPaymentList.BackColor = System.Drawing.Color.Transparent;
            this.lblPaymentList.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblPaymentList.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblPaymentList.Location = new System.Drawing.Point(0, 12);
            this.lblPaymentList.Text = "Payment list";
            this.lblPaymentList.Name = "lblPaymentList";
            this.lblPaymentList.TabIndex = 0;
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
            this.statsGrid.Controls.Add(this.cardThisMonth);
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
            this.cardTotal.Title = "Total payments";
            this.cardTotal.Name = "cardTotal";
            this.cardTotal.TabIndex = 0;
            //
            // cardThisMonth
            //
            this.cardThisMonth.Accent = System.Drawing.Color.FromArgb(234, 179, 8);
            this.cardThisMonth.Size = new System.Drawing.Size(180, 92);
            this.cardThisMonth.Title = "This month";
            this.cardThisMonth.Name = "cardThisMonth";
            this.cardThisMonth.TabIndex = 1;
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
            this.cardAvg.Title = "Avg payment";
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
            this.lblTitle.Text = "Payments";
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
            this.lblSub.Text = "Record customer payments against invoices";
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
            // paymentForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(1284, 761);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(1000, 620);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Payments - Subin Management System";
            this.Controls.Add(this.root);
            this.Name = "paymentForm";
            this.headerRow.ResumeLayout(false);
            this.statsGrid.ResumeLayout(false);
            this.searchHost.ResumeLayout(false);
            this.listHeader.ResumeLayout(false);
            this.listCard.ResumeLayout(false);
            this.rightPanel.ResumeLayout(false);
            this.cmbInvoiceHost.ResumeLayout(false);
            this.cmbStaffHost.ResumeLayout(false);
            this.dtpPayDateHost.ResumeLayout(false);
            this.txtPayCodeHost.ResumeLayout(false);
            this.headerGrid.ResumeLayout(false);
            this.headerCard.ResumeLayout(false);
            this.statusHost.ResumeLayout(false);
            this.statusFieldHost.ResumeLayout(false);
            this.statusRow.ResumeLayout(false);
            this.txtRemainingHost.ResumeLayout(false);
            this.txtAmountHost.ResumeLayout(false);
            this.txtAlreadyPaidHost.ResumeLayout(false);
            this.txtTotalAmountHost.ResumeLayout(false);
            this.amountGrid.ResumeLayout(false);
            this.amountCard.ResumeLayout(false);
            this.flow.ResumeLayout(false);
            this.actionsCard.ResumeLayout(false);
            this.leftPanel.ResumeLayout(false);
            this.mainLayout.ResumeLayout(false);
            this.root.ResumeLayout(false);
            this.headerGrid.PerformLayout();
            this.amountGrid.PerformLayout();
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
        private OOAD.IconButton btnSave;
        private OOAD.IconButton btnUpdate;
        private OOAD.IconButton btnDelete;
        private OOAD.IconButton btnPrint;
        private OOAD.IconButton btnClear;
        private System.Windows.Forms.Panel leftGap2;
        private OOAD.Card amountCard;
        private System.Windows.Forms.TableLayoutPanel amountGrid;
        private System.Windows.Forms.Label txtTotalAmountCaption;
        private OOAD.FieldHost txtTotalAmountHost;
        private System.Windows.Forms.TextBox txtTotalAmount;
        private System.Windows.Forms.Label txtAlreadyPaidCaption;
        private OOAD.FieldHost txtAlreadyPaidHost;
        private System.Windows.Forms.TextBox txtAlreadyPaid;
        private System.Windows.Forms.Label txtAmountCaption;
        private OOAD.FieldHost txtAmountHost;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Label txtRemainingCaption;
        private OOAD.FieldHost txtRemainingHost;
        private System.Windows.Forms.TextBox txtRemaining;
        private System.Windows.Forms.Panel statusRow;
        private System.Windows.Forms.Label lblStatusCaption;
        private OOAD.FieldHost statusFieldHost;
        private System.Windows.Forms.Panel statusHost;
        private System.Windows.Forms.Label lblStatusValue;
        private System.Windows.Forms.Panel leftGap1;
        private OOAD.Card headerCard;
        private System.Windows.Forms.TableLayoutPanel headerGrid;
        private System.Windows.Forms.Label lblPayCode;
        private OOAD.FieldHost txtPayCodeHost;
        private System.Windows.Forms.TextBox txtPayCode;
        private System.Windows.Forms.Label lblPayDate;
        private OOAD.FieldHost dtpPayDateHost;
        private System.Windows.Forms.DateTimePicker dtpPayDate;
        private System.Windows.Forms.Label lblStaff;
        private OOAD.FieldHost cmbStaffHost;
        private System.Windows.Forms.ComboBox cmbStaff;
        private System.Windows.Forms.Label lblInvoice;
        private OOAD.FieldHost cmbInvoiceHost;
        private System.Windows.Forms.ComboBox cmbInvoice;
        private System.Windows.Forms.Panel rightPanel;
        private OOAD.Card listCard;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Panel listHeader;
        private System.Windows.Forms.Label lblPaymentList;
        private OOAD.FieldHost searchHost;
        private System.Windows.Forms.TextBox txtSearch;
        private OOAD.IconButton btnSearch;
        private System.Windows.Forms.Panel rightGap;
        private OOAD.CardGrid statsGrid;
        private OOAD.StatCard cardTotal;
        private OOAD.StatCard cardThisMonth;
        private OOAD.StatCard cardValue;
        private OOAD.StatCard cardAvg;
        private System.Windows.Forms.Panel headerRow;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Label lblUpdated;
    }
}
