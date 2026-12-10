namespace OOAD
{
    partial class AddStaffForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.form = new System.Windows.Forms.TableLayoutPanel();
            this.lblFullName = new System.Windows.Forms.Label();
            this.lblGender = new System.Windows.Forms.Label();
            this.lblDob = new System.Windows.Forms.Label();
            this.lblPosition = new System.Windows.Forms.Label();
            this.lblSalary = new System.Windows.Forms.Label();
            this.lblWorkStatus = new System.Windows.Forms.Label();
            this.hostFullName = new OOAD.FieldHost();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.hostGender = new OOAD.FieldHost();
            this.cmbGender = new System.Windows.Forms.ComboBox();
            this.hostDob = new OOAD.FieldHost();
            this.dtpDob = new System.Windows.Forms.DateTimePicker();
            this.hostPosition = new OOAD.FieldHost();
            this.cmbPosition = new System.Windows.Forms.ComboBox();
            this.hostSalary = new OOAD.FieldHost();
            this.txtSalary = new System.Windows.Forms.TextBox();
            this.statusPanel = new System.Windows.Forms.Panel();
            this.rbActive = new System.Windows.Forms.RadioButton();
            this.rbStopped = new System.Windows.Forms.RadioButton();
            this.flow = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCancel = new OOAD.IconButton();
            this.btnSave = new OOAD.IconButton();
            this.form.SuspendLayout();
            this.hostFullName.SuspendLayout();
            this.hostGender.SuspendLayout();
            this.hostDob.SuspendLayout();
            this.hostPosition.SuspendLayout();
            this.hostSalary.SuspendLayout();
            this.statusPanel.SuspendLayout();
            this.flow.SuspendLayout();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 16F);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTitle.Location = new System.Drawing.Point(24, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(180, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Add new staff";
            //
            // lblSub
            //
            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSub.Location = new System.Drawing.Point(26, 54);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(220, 15);
            this.lblSub.TabIndex = 1;
            this.lblSub.Text = "Enter the staff member\'s details below.";
            //
            // form
            //
            this.form.BackColor = System.Drawing.Color.Transparent;
            this.form.ColumnCount = 2;
            this.form.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.form.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.form.Controls.Add(this.lblFullName, 0, 0);
            this.form.Controls.Add(this.hostFullName, 1, 0);
            this.form.Controls.Add(this.lblGender, 0, 1);
            this.form.Controls.Add(this.hostGender, 1, 1);
            this.form.Controls.Add(this.lblDob, 0, 2);
            this.form.Controls.Add(this.hostDob, 1, 2);
            this.form.Controls.Add(this.lblPosition, 0, 3);
            this.form.Controls.Add(this.hostPosition, 1, 3);
            this.form.Controls.Add(this.lblSalary, 0, 4);
            this.form.Controls.Add(this.hostSalary, 1, 4);
            this.form.Controls.Add(this.lblWorkStatus, 0, 5);
            this.form.Controls.Add(this.statusPanel, 1, 5);
            this.form.Location = new System.Drawing.Point(24, 90);
            this.form.Name = "form";
            this.form.RowCount = 6;
            this.form.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.form.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.form.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.form.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.form.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.form.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.form.Size = new System.Drawing.Size(512, 380);
            this.form.TabIndex = 2;
            //
            // lblFullName
            //
            this.lblFullName.BackColor = System.Drawing.Color.Transparent;
            this.lblFullName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblFullName.Location = new System.Drawing.Point(3, 3);
            this.lblFullName.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(120, 56);
            this.lblFullName.TabIndex = 0;
            this.lblFullName.Text = "Full name *";
            this.lblFullName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblGender
            //
            this.lblGender.BackColor = System.Drawing.Color.Transparent;
            this.lblGender.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblGender.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblGender.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblGender.Location = new System.Drawing.Point(3, 65);
            this.lblGender.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(120, 56);
            this.lblGender.TabIndex = 0;
            this.lblGender.Text = "Gender";
            this.lblGender.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblDob
            //
            this.lblDob.BackColor = System.Drawing.Color.Transparent;
            this.lblDob.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDob.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblDob.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblDob.Location = new System.Drawing.Point(3, 127);
            this.lblDob.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblDob.Name = "lblDob";
            this.lblDob.Size = new System.Drawing.Size(120, 56);
            this.lblDob.TabIndex = 0;
            this.lblDob.Text = "Date of birth";
            this.lblDob.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPosition
            //
            this.lblPosition.BackColor = System.Drawing.Color.Transparent;
            this.lblPosition.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPosition.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblPosition.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblPosition.Location = new System.Drawing.Point(3, 189);
            this.lblPosition.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblPosition.Name = "lblPosition";
            this.lblPosition.Size = new System.Drawing.Size(120, 56);
            this.lblPosition.TabIndex = 0;
            this.lblPosition.Text = "Position";
            this.lblPosition.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblSalary
            //
            this.lblSalary.BackColor = System.Drawing.Color.Transparent;
            this.lblSalary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSalary.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblSalary.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblSalary.Location = new System.Drawing.Point(3, 251);
            this.lblSalary.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblSalary.Name = "lblSalary";
            this.lblSalary.Size = new System.Drawing.Size(120, 56);
            this.lblSalary.TabIndex = 0;
            this.lblSalary.Text = "Salary ($) *";
            this.lblSalary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblWorkStatus
            //
            this.lblWorkStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblWorkStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblWorkStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblWorkStatus.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblWorkStatus.Location = new System.Drawing.Point(3, 313);
            this.lblWorkStatus.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblWorkStatus.Name = "lblWorkStatus";
            this.lblWorkStatus.Size = new System.Drawing.Size(120, 62);
            this.lblWorkStatus.TabIndex = 0;
            this.lblWorkStatus.Text = "Work status";
            this.lblWorkStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // hostFullName
            //
            this.hostFullName.Controls.Add(this.txtFullName);
            this.hostFullName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hostFullName.Location = new System.Drawing.Point(133, 3);
            this.hostFullName.Name = "hostFullName";
            this.hostFullName.Size = new System.Drawing.Size(376, 40);
            this.hostFullName.TabIndex = 0;
            //
            // txtFullName
            //
            this.txtFullName.BackColor = System.Drawing.Color.White;
            this.txtFullName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFullName.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtFullName.Location = new System.Drawing.Point(12, 10);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(352, 20);
            this.txtFullName.TabIndex = 0;
            //
            // hostGender
            //
            this.hostGender.Controls.Add(this.cmbGender);
            this.hostGender.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hostGender.Location = new System.Drawing.Point(133, 65);
            this.hostGender.Name = "hostGender";
            this.hostGender.Size = new System.Drawing.Size(376, 40);
            this.hostGender.TabIndex = 1;
            //
            // cmbGender
            //
            this.cmbGender.BackColor = System.Drawing.Color.White;
            this.cmbGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGender.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbGender.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbGender.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.cmbGender.Items.AddRange(new object[] {
            "Male",
            "Female",
            "Other"});
            this.cmbGender.Location = new System.Drawing.Point(6, 6);
            this.cmbGender.Name = "cmbGender";
            this.cmbGender.Size = new System.Drawing.Size(364, 23);
            this.cmbGender.TabIndex = 0;
            //
            // hostDob
            //
            this.hostDob.Controls.Add(this.dtpDob);
            this.hostDob.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hostDob.Location = new System.Drawing.Point(133, 127);
            this.hostDob.Name = "hostDob";
            this.hostDob.Size = new System.Drawing.Size(376, 40);
            this.hostDob.TabIndex = 2;
            //
            // dtpDob
            //
            this.dtpDob.CalendarForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.dtpDob.CalendarTitleBackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.dtpDob.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpDob.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDob.Location = new System.Drawing.Point(6, 8);
            this.dtpDob.Name = "dtpDob";
            this.dtpDob.Size = new System.Drawing.Size(364, 24);
            this.dtpDob.TabIndex = 0;
            //
            // hostPosition
            //
            this.hostPosition.Controls.Add(this.cmbPosition);
            this.hostPosition.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hostPosition.Location = new System.Drawing.Point(133, 189);
            this.hostPosition.Name = "hostPosition";
            this.hostPosition.Size = new System.Drawing.Size(376, 40);
            this.hostPosition.TabIndex = 3;
            //
            // cmbPosition
            //
            this.cmbPosition.BackColor = System.Drawing.Color.White;
            this.cmbPosition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPosition.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbPosition.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbPosition.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.cmbPosition.Items.AddRange(new object[] {
            "Manager",
            "Supervisor",
            "Programmer",
            "Developer",
            "Accountant",
            "Staff",
            "Intern",
            "Cashier"});
            this.cmbPosition.Location = new System.Drawing.Point(6, 6);
            this.cmbPosition.Name = "cmbPosition";
            this.cmbPosition.Size = new System.Drawing.Size(364, 23);
            this.cmbPosition.TabIndex = 0;
            //
            // hostSalary
            //
            this.hostSalary.Controls.Add(this.txtSalary);
            this.hostSalary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hostSalary.Location = new System.Drawing.Point(133, 251);
            this.hostSalary.Name = "hostSalary";
            this.hostSalary.Size = new System.Drawing.Size(376, 40);
            this.hostSalary.TabIndex = 4;
            //
            // txtSalary
            //
            this.txtSalary.BackColor = System.Drawing.Color.White;
            this.txtSalary.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSalary.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSalary.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtSalary.Location = new System.Drawing.Point(12, 10);
            this.txtSalary.Name = "txtSalary";
            this.txtSalary.Size = new System.Drawing.Size(352, 20);
            this.txtSalary.TabIndex = 0;
            this.txtSalary.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // statusPanel
            //
            this.statusPanel.BackColor = System.Drawing.Color.Transparent;
            this.statusPanel.Controls.Add(this.rbActive);
            this.statusPanel.Controls.Add(this.rbStopped);
            this.statusPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusPanel.Location = new System.Drawing.Point(133, 319);
            this.statusPanel.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
            this.statusPanel.Name = "statusPanel";
            this.statusPanel.Size = new System.Drawing.Size(376, 50);
            this.statusPanel.TabIndex = 5;
            this.statusPanel.Resize += new System.EventHandler(this.StatusPanel_Resize);
            //
            // rbActive
            //
            this.rbActive.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbActive.BackColor = System.Drawing.Color.White;
            this.rbActive.Checked = true;
            this.rbActive.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbActive.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.rbActive.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.rbActive.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.rbActive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbActive.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.rbActive.ForeColor = System.Drawing.Color.White;
            this.rbActive.Location = new System.Drawing.Point(0, 0);
            this.rbActive.Name = "rbActive";
            this.rbActive.Size = new System.Drawing.Size(180, 40);
            this.rbActive.TabIndex = 0;
            this.rbActive.TabStop = true;
            this.rbActive.Text = "Active";
            this.rbActive.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbActive.UseVisualStyleBackColor = false;
            this.rbActive.CheckedChanged += new System.EventHandler(this.StatusToggle_CheckedChanged);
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
            this.rbStopped.Location = new System.Drawing.Point(188, 0);
            this.rbStopped.Name = "rbStopped";
            this.rbStopped.Size = new System.Drawing.Size(180, 40);
            this.rbStopped.TabIndex = 1;
            this.rbStopped.Text = "Stopped";
            this.rbStopped.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbStopped.UseVisualStyleBackColor = false;
            this.rbStopped.CheckedChanged += new System.EventHandler(this.StatusToggle_CheckedChanged);
            //
            // flow
            //
            this.flow.BackColor = System.Drawing.Color.Transparent;
            this.flow.Controls.Add(this.btnCancel);
            this.flow.Controls.Add(this.btnSave);
            this.flow.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flow.Location = new System.Drawing.Point(24, 490);
            this.flow.Name = "flow";
            this.flow.Size = new System.Drawing.Size(512, 48);
            this.flow.TabIndex = 3;
            this.flow.WrapContents = false;
            //
            // btnCancel
            //
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Location = new System.Drawing.Point(402, 3);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Primary = false;
            this.btnCancel.Size = new System.Drawing.Size(110, 42);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.BtnCancel_Click);
            //
            // btnSave
            //
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Location = new System.Drawing.Point(266, 3);
            this.btnSave.Name = "btnSave";
            this.btnSave.Primary = true;
            this.btnSave.Size = new System.Drawing.Size(130, 42);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            //
            // AddStaffForm
            //
            this.AcceptButton = this.btnSave;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(560, 560);
            this.Controls.Add(this.form);
            this.Controls.Add(this.flow);
            this.Controls.Add(this.lblSub);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddStaffForm";
            this.Padding = new System.Windows.Forms.Padding(24);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add new staff";
            this.Load += new System.EventHandler(this.AddStaffForm_Load);
            this.form.ResumeLayout(false);
            this.hostFullName.ResumeLayout(false);
            this.hostFullName.PerformLayout();
            this.hostGender.ResumeLayout(false);
            this.hostDob.ResumeLayout(false);
            this.hostPosition.ResumeLayout(false);
            this.hostSalary.ResumeLayout(false);
            this.hostSalary.PerformLayout();
            this.statusPanel.ResumeLayout(false);
            this.flow.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.TableLayoutPanel form;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.Label lblDob;
        private System.Windows.Forms.Label lblPosition;
        private System.Windows.Forms.Label lblSalary;
        private System.Windows.Forms.Label lblWorkStatus;
        private OOAD.FieldHost hostFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private OOAD.FieldHost hostGender;
        private System.Windows.Forms.ComboBox cmbGender;
        private OOAD.FieldHost hostDob;
        private System.Windows.Forms.DateTimePicker dtpDob;
        private OOAD.FieldHost hostPosition;
        private System.Windows.Forms.ComboBox cmbPosition;
        private OOAD.FieldHost hostSalary;
        private System.Windows.Forms.TextBox txtSalary;
        private System.Windows.Forms.Panel statusPanel;
        private System.Windows.Forms.RadioButton rbActive;
        private System.Windows.Forms.RadioButton rbStopped;
        private System.Windows.Forms.FlowLayoutPanel flow;
        private OOAD.IconButton btnCancel;
        private OOAD.IconButton btnSave;
    }
}
