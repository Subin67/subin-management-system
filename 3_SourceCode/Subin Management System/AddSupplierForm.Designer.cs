namespace OOAD
{
    partial class AddSupplierForm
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
            this.lblCompanyName = new System.Windows.Forms.Label();
            this.hostCompanyName = new OOAD.FieldHost();
            this.txtCompanyName = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.hostAddress = new OOAD.FieldHost();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblContact = new System.Windows.Forms.Label();
            this.hostContact = new OOAD.FieldHost();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.flow = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCancel = new OOAD.IconButton();
            this.btnSave = new OOAD.IconButton();
            this.form.SuspendLayout();
            this.hostCompanyName.SuspendLayout();
            this.hostAddress.SuspendLayout();
            this.hostContact.SuspendLayout();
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
            this.lblTitle.Size = new System.Drawing.Size(210, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Add new supplier";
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
            this.lblSub.Text = "Enter the supplier\'s details below.";
            //
            // form
            //
            this.form.BackColor = System.Drawing.Color.Transparent;
            this.form.ColumnCount = 2;
            this.form.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.form.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.form.Controls.Add(this.lblCompanyName, 0, 0);
            this.form.Controls.Add(this.hostCompanyName, 1, 0);
            this.form.Controls.Add(this.lblAddress, 0, 1);
            this.form.Controls.Add(this.hostAddress, 1, 1);
            this.form.Controls.Add(this.lblContact, 0, 2);
            this.form.Controls.Add(this.hostContact, 1, 2);
            this.form.Location = new System.Drawing.Point(24, 90);
            this.form.Name = "form";
            this.form.RowCount = 3;
            this.form.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.form.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.form.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.form.Size = new System.Drawing.Size(472, 200);
            this.form.TabIndex = 2;
            //
            // lblCompanyName
            //
            this.lblCompanyName.BackColor = System.Drawing.Color.Transparent;
            this.lblCompanyName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCompanyName.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblCompanyName.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblCompanyName.Location = new System.Drawing.Point(3, 3);
            this.lblCompanyName.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblCompanyName.Name = "lblCompanyName";
            this.lblCompanyName.Size = new System.Drawing.Size(120, 58);
            this.lblCompanyName.TabIndex = 0;
            this.lblCompanyName.Text = "Company name *";
            this.lblCompanyName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // hostCompanyName
            //
            this.hostCompanyName.Controls.Add(this.txtCompanyName);
            this.hostCompanyName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hostCompanyName.Location = new System.Drawing.Point(133, 3);
            this.hostCompanyName.Name = "hostCompanyName";
            this.hostCompanyName.Size = new System.Drawing.Size(336, 40);
            this.hostCompanyName.TabIndex = 0;
            //
            // txtCompanyName
            //
            this.txtCompanyName.BackColor = System.Drawing.Color.White;
            this.txtCompanyName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCompanyName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCompanyName.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtCompanyName.Location = new System.Drawing.Point(12, 10);
            this.txtCompanyName.Name = "txtCompanyName";
            this.txtCompanyName.Size = new System.Drawing.Size(312, 20);
            this.txtCompanyName.TabIndex = 0;
            //
            // lblAddress
            //
            this.lblAddress.BackColor = System.Drawing.Color.Transparent;
            this.lblAddress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblAddress.Location = new System.Drawing.Point(3, 67);
            this.lblAddress.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(120, 58);
            this.lblAddress.TabIndex = 0;
            this.lblAddress.Text = "Address *";
            this.lblAddress.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // hostAddress
            //
            this.hostAddress.Controls.Add(this.txtAddress);
            this.hostAddress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hostAddress.Location = new System.Drawing.Point(133, 67);
            this.hostAddress.Name = "hostAddress";
            this.hostAddress.Size = new System.Drawing.Size(336, 40);
            this.hostAddress.TabIndex = 1;
            //
            // txtAddress
            //
            this.txtAddress.BackColor = System.Drawing.Color.White;
            this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAddress.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtAddress.Location = new System.Drawing.Point(12, 10);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(312, 20);
            this.txtAddress.TabIndex = 0;
            //
            // lblContact
            //
            this.lblContact.BackColor = System.Drawing.Color.Transparent;
            this.lblContact.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblContact.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblContact.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblContact.Location = new System.Drawing.Point(3, 131);
            this.lblContact.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblContact.Name = "lblContact";
            this.lblContact.Size = new System.Drawing.Size(120, 64);
            this.lblContact.TabIndex = 0;
            this.lblContact.Text = "Contact *";
            this.lblContact.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // hostContact
            //
            this.hostContact.Controls.Add(this.txtContact);
            this.hostContact.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hostContact.Location = new System.Drawing.Point(133, 131);
            this.hostContact.Name = "hostContact";
            this.hostContact.Size = new System.Drawing.Size(336, 40);
            this.hostContact.TabIndex = 2;
            //
            // txtContact
            //
            this.txtContact.BackColor = System.Drawing.Color.White;
            this.txtContact.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtContact.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtContact.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtContact.Location = new System.Drawing.Point(12, 10);
            this.txtContact.Name = "txtContact";
            this.txtContact.Size = new System.Drawing.Size(312, 20);
            this.txtContact.TabIndex = 0;
            //
            // flow
            //
            this.flow.BackColor = System.Drawing.Color.Transparent;
            this.flow.Controls.Add(this.btnCancel);
            this.flow.Controls.Add(this.btnSave);
            this.flow.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flow.Location = new System.Drawing.Point(24, 310);
            this.flow.Name = "flow";
            this.flow.Size = new System.Drawing.Size(472, 48);
            this.flow.TabIndex = 3;
            this.flow.WrapContents = false;
            //
            // btnCancel
            //
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Location = new System.Drawing.Point(362, 3);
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
            this.btnSave.Location = new System.Drawing.Point(226, 3);
            this.btnSave.Name = "btnSave";
            this.btnSave.Primary = true;
            this.btnSave.Size = new System.Drawing.Size(130, 42);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            //
            // AddSupplierForm
            //
            this.AcceptButton = this.btnSave;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(520, 380);
            this.Controls.Add(this.form);
            this.Controls.Add(this.flow);
            this.Controls.Add(this.lblSub);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddSupplierForm";
            this.Padding = new System.Windows.Forms.Padding(24);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add new supplier";
            this.form.ResumeLayout(false);
            this.hostCompanyName.ResumeLayout(false);
            this.hostCompanyName.PerformLayout();
            this.hostAddress.ResumeLayout(false);
            this.hostAddress.PerformLayout();
            this.hostContact.ResumeLayout(false);
            this.hostContact.PerformLayout();
            this.flow.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.TableLayoutPanel form;
        private System.Windows.Forms.Label lblCompanyName;
        private OOAD.FieldHost hostCompanyName;
        private System.Windows.Forms.TextBox txtCompanyName;
        private System.Windows.Forms.Label lblAddress;
        private OOAD.FieldHost hostAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblContact;
        private OOAD.FieldHost hostContact;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.FlowLayoutPanel flow;
        private OOAD.IconButton btnCancel;
        private OOAD.IconButton btnSave;
    }
}
