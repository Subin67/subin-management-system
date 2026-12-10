namespace OOAD
{
    partial class StaffForm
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
            this.txtStaffIDCaption = new System.Windows.Forms.Label();
            this.txtStaffIDHost = new OOAD.FieldHost();
            this.txtStaffID = new System.Windows.Forms.TextBox();
            this.txtFullNameCaption = new System.Windows.Forms.Label();
            this.txtFullNameHost = new OOAD.FieldHost();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.cmbGenderCaption = new System.Windows.Forms.Label();
            this.cmbGenderHost = new OOAD.FieldHost();
            this.cmbGender = new System.Windows.Forms.ComboBox();
            this.dtpDobCaption = new System.Windows.Forms.Label();
            this.dtpDobHost = new OOAD.FieldHost();
            this.dtpDob = new System.Windows.Forms.DateTimePicker();
            this.txtAgeCaption = new System.Windows.Forms.Label();
            this.txtAgeHost = new OOAD.FieldHost();
            this.txtAge = new System.Windows.Forms.TextBox();
            this.cmbPositionCaption = new System.Windows.Forms.Label();
            this.cmbPositionHost = new OOAD.FieldHost();
            this.cmbPosition = new System.Windows.Forms.ComboBox();
            this.txtSalaryCaption = new System.Windows.Forms.Label();
            this.txtSalaryHost = new OOAD.FieldHost();
            this.txtSalary = new System.Windows.Forms.TextBox();
            this.statusPanelCaption = new System.Windows.Forms.Label();
            this.statusPanel = new System.Windows.Forms.Panel();
            this.rbActive = new System.Windows.Forms.RadioButton();
            this.rbStopped = new System.Windows.Forms.RadioButton();
            this.rightPanel = new System.Windows.Forms.Panel();
            this.listCard = new OOAD.Card();
            this.dgvStaff = new System.Windows.Forms.DataGridView();
            this.listHeader = new System.Windows.Forms.Panel();
            this.lblStaffList = new System.Windows.Forms.Label();
            this.searchHost = new OOAD.FieldHost();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new OOAD.IconButton();
            this.rightGap = new System.Windows.Forms.Panel();
            this.statsGrid = new OOAD.CardGrid();
            this.cardTotal = new OOAD.StatCard();
            this.cardActive = new OOAD.StatCard();
            this.cardStopped = new OOAD.StatCard();
            this.cardAvgSalary = new OOAD.StatCard();
            this.headerRow = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.lblUpdated = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStaff)).BeginInit();
            this.root.SuspendLayout();
            this.mainLayout.SuspendLayout();
            this.leftPanel.SuspendLayout();
            this.actionsCard.SuspendLayout();
            this.flow.SuspendLayout();
            this.detailsCard.SuspendLayout();
            this.detailsLayout.SuspendLayout();
            this.txtStaffIDHost.SuspendLayout();
            this.txtFullNameHost.SuspendLayout();
            this.cmbGenderHost.SuspendLayout();
            this.dtpDobHost.SuspendLayout();
            this.txtAgeHost.SuspendLayout();
            this.cmbPositionHost.SuspendLayout();
            this.txtSalaryHost.SuspendLayout();
            this.statusPanel.SuspendLayout();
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
            this.detailsCard.Heading = "Staff details";
            this.detailsCard.Size = new System.Drawing.Size(400, 516);
            this.detailsCard.Name = "detailsCard";
            this.detailsCard.TabIndex = 2;
            //
            // detailsLayout
            //
            this.detailsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.detailsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 66F));
            this.detailsLayout.Controls.Add(this.txtStaffIDCaption, 0, 0);
            this.detailsLayout.Controls.Add(this.txtStaffIDHost, 1, 0);
            this.detailsLayout.Controls.Add(this.txtFullNameCaption, 0, 1);
            this.detailsLayout.Controls.Add(this.txtFullNameHost, 1, 1);
            this.detailsLayout.Controls.Add(this.cmbGenderCaption, 0, 2);
            this.detailsLayout.Controls.Add(this.cmbGenderHost, 1, 2);
            this.detailsLayout.Controls.Add(this.dtpDobCaption, 0, 3);
            this.detailsLayout.Controls.Add(this.dtpDobHost, 1, 3);
            this.detailsLayout.Controls.Add(this.txtAgeCaption, 0, 4);
            this.detailsLayout.Controls.Add(this.txtAgeHost, 1, 4);
            this.detailsLayout.Controls.Add(this.cmbPositionCaption, 0, 5);
            this.detailsLayout.Controls.Add(this.cmbPositionHost, 1, 5);
            this.detailsLayout.Controls.Add(this.txtSalaryCaption, 0, 6);
            this.detailsLayout.Controls.Add(this.txtSalaryHost, 1, 6);
            this.detailsLayout.Controls.Add(this.statusPanelCaption, 0, 7);
            this.detailsLayout.Controls.Add(this.statusPanel, 1, 7);
            this.detailsLayout.BackColor = System.Drawing.Color.Transparent;
            this.detailsLayout.ColumnCount = 2;
            this.detailsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.detailsLayout.Size = new System.Drawing.Size(400, 378);
            this.detailsLayout.Name = "detailsLayout";
            this.detailsLayout.RowCount = 8;
            this.detailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.detailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.detailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.detailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.detailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.detailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.detailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.detailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.detailsLayout.TabIndex = 0;
            //
            // txtStaffIDCaption
            //
            this.txtStaffIDCaption.BackColor = System.Drawing.Color.Transparent;
            this.txtStaffIDCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtStaffIDCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.txtStaffIDCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtStaffIDCaption.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.txtStaffIDCaption.Text = "Staff ID";
            this.txtStaffIDCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtStaffIDCaption.Name = "txtStaffIDCaption";
            this.txtStaffIDCaption.TabIndex = 0;
            //
            // txtStaffIDHost
            //
            this.txtStaffIDHost.Controls.Add(this.txtStaffID);
            this.txtStaffIDHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtStaffIDHost.Size = new System.Drawing.Size(200, 40);
            this.txtStaffIDHost.Name = "txtStaffIDHost";
            this.txtStaffIDHost.TabIndex = 1;
            //
            // txtStaffID
            //
            this.txtStaffID.BackColor = System.Drawing.Color.White;
            this.txtStaffID.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtStaffID.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtStaffID.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.txtStaffID.Location = new System.Drawing.Point(12, 10);
            this.txtStaffID.ReadOnly = true;
            this.txtStaffID.Size = new System.Drawing.Size(150, 20);
            this.txtStaffID.Name = "txtStaffID";
            this.txtStaffID.TabIndex = 0;
            //
            // txtFullNameCaption
            //
            this.txtFullNameCaption.BackColor = System.Drawing.Color.Transparent;
            this.txtFullNameCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtFullNameCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.txtFullNameCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtFullNameCaption.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.txtFullNameCaption.Text = "Full name";
            this.txtFullNameCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtFullNameCaption.Name = "txtFullNameCaption";
            this.txtFullNameCaption.TabIndex = 2;
            //
            // txtFullNameHost
            //
            this.txtFullNameHost.Controls.Add(this.txtFullName);
            this.txtFullNameHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtFullNameHost.Size = new System.Drawing.Size(200, 40);
            this.txtFullNameHost.Name = "txtFullNameHost";
            this.txtFullNameHost.TabIndex = 3;
            //
            // txtFullName
            //
            this.txtFullName.BackColor = System.Drawing.Color.White;
            this.txtFullName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFullName.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtFullName.Location = new System.Drawing.Point(12, 10);
            this.txtFullName.Size = new System.Drawing.Size(150, 20);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.TabIndex = 0;
            //
            // cmbGenderCaption
            //
            this.cmbGenderCaption.BackColor = System.Drawing.Color.Transparent;
            this.cmbGenderCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbGenderCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.cmbGenderCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.cmbGenderCaption.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.cmbGenderCaption.Text = "Gender";
            this.cmbGenderCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cmbGenderCaption.Name = "cmbGenderCaption";
            this.cmbGenderCaption.TabIndex = 4;
            //
            // cmbGenderHost
            //
            this.cmbGenderHost.Controls.Add(this.cmbGender);
            this.cmbGenderHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbGenderHost.Size = new System.Drawing.Size(200, 40);
            this.cmbGenderHost.Name = "cmbGenderHost";
            this.cmbGenderHost.TabIndex = 5;
            //
            // cmbGender
            //
            this.cmbGender.Items.AddRange(new object[] {
            "Male",
            "Female",
            "Other"});
            this.cmbGender.BackColor = System.Drawing.Color.White;
            this.cmbGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGender.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbGender.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbGender.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.cmbGender.FormattingEnabled = true;
            this.cmbGender.Location = new System.Drawing.Point(6, 8);
            this.cmbGender.Size = new System.Drawing.Size(200, 25);
            this.cmbGender.SelectedIndex = 0;
            this.cmbGender.Name = "cmbGender";
            this.cmbGender.TabIndex = 0;
            //
            // dtpDobCaption
            //
            this.dtpDobCaption.BackColor = System.Drawing.Color.Transparent;
            this.dtpDobCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpDobCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.dtpDobCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.dtpDobCaption.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.dtpDobCaption.Text = "Date of birth";
            this.dtpDobCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.dtpDobCaption.Name = "dtpDobCaption";
            this.dtpDobCaption.TabIndex = 6;
            //
            // dtpDobHost
            //
            this.dtpDobHost.Controls.Add(this.dtpDob);
            this.dtpDobHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpDobHost.Size = new System.Drawing.Size(200, 40);
            this.dtpDobHost.Name = "dtpDobHost";
            this.dtpDobHost.TabIndex = 7;
            //
            // dtpDob
            //
            this.dtpDob.CalendarForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.dtpDob.CalendarTitleBackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.dtpDob.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpDob.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDob.Location = new System.Drawing.Point(6, 8);
            this.dtpDob.Size = new System.Drawing.Size(200, 25);
            this.dtpDob.Name = "dtpDob";
            this.dtpDob.TabIndex = 0;
            //
            // txtAgeCaption
            //
            this.txtAgeCaption.BackColor = System.Drawing.Color.Transparent;
            this.txtAgeCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAgeCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.txtAgeCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtAgeCaption.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.txtAgeCaption.Text = "Age";
            this.txtAgeCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtAgeCaption.Name = "txtAgeCaption";
            this.txtAgeCaption.TabIndex = 8;
            //
            // txtAgeHost
            //
            this.txtAgeHost.Controls.Add(this.txtAge);
            this.txtAgeHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAgeHost.Size = new System.Drawing.Size(200, 40);
            this.txtAgeHost.Name = "txtAgeHost";
            this.txtAgeHost.TabIndex = 9;
            //
            // txtAge
            //
            this.txtAge.BackColor = System.Drawing.Color.White;
            this.txtAge.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAge.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAge.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.txtAge.Location = new System.Drawing.Point(12, 10);
            this.txtAge.ReadOnly = true;
            this.txtAge.Size = new System.Drawing.Size(150, 20);
            this.txtAge.Name = "txtAge";
            this.txtAge.TabIndex = 0;
            //
            // cmbPositionCaption
            //
            this.cmbPositionCaption.BackColor = System.Drawing.Color.Transparent;
            this.cmbPositionCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbPositionCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.cmbPositionCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.cmbPositionCaption.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.cmbPositionCaption.Text = "Position";
            this.cmbPositionCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cmbPositionCaption.Name = "cmbPositionCaption";
            this.cmbPositionCaption.TabIndex = 10;
            //
            // cmbPositionHost
            //
            this.cmbPositionHost.Controls.Add(this.cmbPosition);
            this.cmbPositionHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbPositionHost.Size = new System.Drawing.Size(200, 40);
            this.cmbPositionHost.Name = "cmbPositionHost";
            this.cmbPositionHost.TabIndex = 11;
            //
            // cmbPosition
            //
            this.cmbPosition.Items.AddRange(new object[] {
            "Manager",
            "Supervisor",
            "Programmer",
            "Developer",
            "Accountant",
            "Staff",
            "Intern",
            "Cashier"});
            this.cmbPosition.BackColor = System.Drawing.Color.White;
            this.cmbPosition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPosition.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbPosition.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbPosition.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.cmbPosition.FormattingEnabled = true;
            this.cmbPosition.Location = new System.Drawing.Point(6, 8);
            this.cmbPosition.Size = new System.Drawing.Size(200, 25);
            this.cmbPosition.SelectedIndex = 0;
            this.cmbPosition.Name = "cmbPosition";
            this.cmbPosition.TabIndex = 0;
            //
            // txtSalaryCaption
            //
            this.txtSalaryCaption.BackColor = System.Drawing.Color.Transparent;
            this.txtSalaryCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSalaryCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.txtSalaryCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtSalaryCaption.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.txtSalaryCaption.Text = "Salary ($)";
            this.txtSalaryCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtSalaryCaption.Name = "txtSalaryCaption";
            this.txtSalaryCaption.TabIndex = 12;
            //
            // txtSalaryHost
            //
            this.txtSalaryHost.Controls.Add(this.txtSalary);
            this.txtSalaryHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSalaryHost.Size = new System.Drawing.Size(200, 40);
            this.txtSalaryHost.Name = "txtSalaryHost";
            this.txtSalaryHost.TabIndex = 13;
            //
            // txtSalary
            //
            this.txtSalary.BackColor = System.Drawing.Color.White;
            this.txtSalary.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSalary.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSalary.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtSalary.Location = new System.Drawing.Point(12, 10);
            this.txtSalary.Size = new System.Drawing.Size(150, 20);
            this.txtSalary.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtSalary.Name = "txtSalary";
            this.txtSalary.TabIndex = 0;
            //
            // statusPanelCaption
            //
            this.statusPanelCaption.BackColor = System.Drawing.Color.Transparent;
            this.statusPanelCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusPanelCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.statusPanelCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.statusPanelCaption.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.statusPanelCaption.Text = "Work status";
            this.statusPanelCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.statusPanelCaption.Name = "statusPanelCaption";
            this.statusPanelCaption.TabIndex = 14;
            //
            // statusPanel
            //
            this.statusPanel.Controls.Add(this.rbActive);
            this.statusPanel.Controls.Add(this.rbStopped);
            this.statusPanel.BackColor = System.Drawing.Color.Transparent;
            this.statusPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusPanel.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
            this.statusPanel.Name = "statusPanel";
            this.statusPanel.TabIndex = 15;
            this.statusPanel.Resize += new System.EventHandler(this.statusPanel_Resize);
            //
            // rbActive
            //
            this.rbActive.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbActive.BackColor = System.Drawing.Color.White;
            this.rbActive.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbActive.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.rbActive.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.rbActive.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.rbActive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbActive.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.rbActive.ForeColor = System.Drawing.Color.White;
            this.rbActive.Location = new System.Drawing.Point(0, 0);
            this.rbActive.Size = new System.Drawing.Size(110, 40);
            this.rbActive.Text = "Active";
            this.rbActive.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbActive.UseVisualStyleBackColor = false;
            this.rbActive.Checked = true;
            this.rbActive.Name = "rbActive";
            this.rbActive.TabIndex = 0;
            this.rbActive.CheckedChanged += new System.EventHandler(this.rbToggle_CheckedChanged);
            //
            // rbStopped
            //
            this.rbStopped.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbStopped.BackColor = System.Drawing.Color.White;
            this.rbStopped.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbStopped.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.rbStopped.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.rbStopped.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.rbStopped.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbStopped.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.rbStopped.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.rbStopped.Location = new System.Drawing.Point(0, 0);
            this.rbStopped.Size = new System.Drawing.Size(110, 40);
            this.rbStopped.Text = "Stopped";
            this.rbStopped.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbStopped.UseVisualStyleBackColor = false;
            this.rbStopped.Name = "rbStopped";
            this.rbStopped.TabIndex = 1;
            this.rbStopped.CheckedChanged += new System.EventHandler(this.rbToggle_CheckedChanged);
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
            this.listCard.Controls.Add(this.dgvStaff);
            this.listCard.Controls.Add(this.listHeader);
            this.listCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listCard.Size = new System.Drawing.Size(600, 400);
            this.listCard.Name = "listCard";
            this.listCard.TabIndex = 0;
            //
            // dgvStaff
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
            this.dgvStaff.AllowUserToAddRows = false;
            this.dgvStaff.AllowUserToDeleteRows = false;
            this.dgvStaff.AllowUserToResizeRows = false;
            this.dgvStaff.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStaff.BackgroundColor = System.Drawing.Color.White;
            this.dgvStaff.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvStaff.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvStaff.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvStaff.ColumnHeadersHeight = 42;
            this.dgvStaff.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dgvStaff.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvStaff.EnableHeadersVisualStyles = false;
            this.dgvStaff.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvStaff.MultiSelect = false;
            this.dgvStaff.ReadOnly = true;
            this.dgvStaff.RowHeadersVisible = false;
            this.dgvStaff.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStaff.Size = new System.Drawing.Size(600, 400);
            this.dgvStaff.Name = "dgvStaff";
            this.dgvStaff.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvStaff.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvStaff.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvStaff.RowTemplate.Height = 40;
            this.dgvStaff.TabIndex = 0;
            //
            // listHeader
            //
            this.listHeader.Controls.Add(this.lblStaffList);
            this.listHeader.Controls.Add(this.searchHost);
            this.listHeader.Controls.Add(this.btnSearch);
            this.listHeader.BackColor = System.Drawing.Color.Transparent;
            this.listHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.listHeader.Size = new System.Drawing.Size(400, 48);
            this.listHeader.Name = "listHeader";
            this.listHeader.TabIndex = 1;
            this.listHeader.Resize += new System.EventHandler(this.listHeader_Resize);
            //
            // lblStaffList
            //
            this.lblStaffList.AutoSize = true;
            this.lblStaffList.BackColor = System.Drawing.Color.Transparent;
            this.lblStaffList.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblStaffList.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblStaffList.Location = new System.Drawing.Point(0, 12);
            this.lblStaffList.Text = "Staff list";
            this.lblStaffList.Name = "lblStaffList";
            this.lblStaffList.TabIndex = 0;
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
            this.statsGrid.Controls.Add(this.cardActive);
            this.statsGrid.Controls.Add(this.cardStopped);
            this.statsGrid.Controls.Add(this.cardAvgSalary);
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
            this.cardTotal.Title = "Total staff";
            this.cardTotal.Name = "cardTotal";
            this.cardTotal.TabIndex = 0;
            //
            // cardActive
            //
            this.cardActive.Accent = System.Drawing.Color.FromArgb(22, 163, 74);
            this.cardActive.Size = new System.Drawing.Size(180, 92);
            this.cardActive.Title = "Active";
            this.cardActive.Name = "cardActive";
            this.cardActive.TabIndex = 1;
            //
            // cardStopped
            //
            this.cardStopped.Accent = System.Drawing.Color.FromArgb(220, 38, 38);
            this.cardStopped.Size = new System.Drawing.Size(180, 92);
            this.cardStopped.Title = "Stopped";
            this.cardStopped.Name = "cardStopped";
            this.cardStopped.TabIndex = 2;
            //
            // cardAvgSalary
            //
            this.cardAvgSalary.Size = new System.Drawing.Size(180, 92);
            this.cardAvgSalary.Title = "Average salary";
            this.cardAvgSalary.Name = "cardAvgSalary";
            this.cardAvgSalary.TabIndex = 3;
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
            this.lblTitle.Text = "Staff";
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
            this.lblSub.Text = "Add, update and review your team";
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
            // StaffForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(1284, 761);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(1000, 620);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Staff - Subin Management System";
            this.Controls.Add(this.root);
            this.Name = "StaffForm";
            this.headerRow.ResumeLayout(false);
            this.statsGrid.ResumeLayout(false);
            this.searchHost.ResumeLayout(false);
            this.listHeader.ResumeLayout(false);
            this.listCard.ResumeLayout(false);
            this.rightPanel.ResumeLayout(false);
            this.statusPanel.ResumeLayout(false);
            this.txtSalaryHost.ResumeLayout(false);
            this.cmbPositionHost.ResumeLayout(false);
            this.txtAgeHost.ResumeLayout(false);
            this.dtpDobHost.ResumeLayout(false);
            this.cmbGenderHost.ResumeLayout(false);
            this.txtFullNameHost.ResumeLayout(false);
            this.txtStaffIDHost.ResumeLayout(false);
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
            ((System.ComponentModel.ISupportInitialize)(this.dgvStaff)).EndInit();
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
        private System.Windows.Forms.Label txtStaffIDCaption;
        private OOAD.FieldHost txtStaffIDHost;
        private System.Windows.Forms.TextBox txtStaffID;
        private System.Windows.Forms.Label txtFullNameCaption;
        private OOAD.FieldHost txtFullNameHost;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label cmbGenderCaption;
        private OOAD.FieldHost cmbGenderHost;
        private System.Windows.Forms.ComboBox cmbGender;
        private System.Windows.Forms.Label dtpDobCaption;
        private OOAD.FieldHost dtpDobHost;
        private System.Windows.Forms.DateTimePicker dtpDob;
        private System.Windows.Forms.Label txtAgeCaption;
        private OOAD.FieldHost txtAgeHost;
        private System.Windows.Forms.TextBox txtAge;
        private System.Windows.Forms.Label cmbPositionCaption;
        private OOAD.FieldHost cmbPositionHost;
        private System.Windows.Forms.ComboBox cmbPosition;
        private System.Windows.Forms.Label txtSalaryCaption;
        private OOAD.FieldHost txtSalaryHost;
        private System.Windows.Forms.TextBox txtSalary;
        private System.Windows.Forms.Label statusPanelCaption;
        private System.Windows.Forms.Panel statusPanel;
        private System.Windows.Forms.RadioButton rbActive;
        private System.Windows.Forms.RadioButton rbStopped;
        private System.Windows.Forms.Panel rightPanel;
        private OOAD.Card listCard;
        private System.Windows.Forms.DataGridView dgvStaff;
        private System.Windows.Forms.Panel listHeader;
        private System.Windows.Forms.Label lblStaffList;
        private OOAD.FieldHost searchHost;
        private System.Windows.Forms.TextBox txtSearch;
        private OOAD.IconButton btnSearch;
        private System.Windows.Forms.Panel rightGap;
        private OOAD.CardGrid statsGrid;
        private OOAD.StatCard cardTotal;
        private OOAD.StatCard cardActive;
        private OOAD.StatCard cardStopped;
        private OOAD.StatCard cardAvgSalary;
        private System.Windows.Forms.Panel headerRow;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Label lblUpdated;
    }
}
