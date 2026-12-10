namespace OOAD
{
    partial class AddCustomerForm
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
            this.lblCodeCaption = new System.Windows.Forms.Label();
            this.lblNextCode = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.hostName = new OOAD.FieldHost();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblContact = new System.Windows.Forms.Label();
            this.hostContact = new OOAD.FieldHost();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.flow = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCancel = new OOAD.IconButton();
            this.btnSave = new OOAD.IconButton();
            this.form.SuspendLayout();
            this.hostName.SuspendLayout();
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
            this.lblTitle.Size = new System.Drawing.Size(220, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Add new customer";
            //
            // lblSub
            //
            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSub.Location = new System.Drawing.Point(26, 54);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(300, 15);
            this.lblSub.TabIndex = 1;
            this.lblSub.Text = "The customer ID will be assigned automatically.";
            //
            // form
            //
            this.form.BackColor = System.Drawing.Color.Transparent;
            this.form.ColumnCount = 2;
            this.form.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.form.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.form.Controls.Add(this.lblCodeCaption, 0, 0);
            this.form.Controls.Add(this.lblNextCode, 1, 0);
            this.form.Controls.Add(this.lblName, 0, 1);
            this.form.Controls.Add(this.hostName, 1, 1);
            this.form.Controls.Add(this.lblContact, 0, 2);
            this.form.Controls.Add(this.hostContact, 1, 2);
            this.form.Location = new System.Drawing.Point(24, 90);
            this.form.Name = "form";
            this.form.RowCount = 3;
            this.form.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.form.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.form.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.form.Size = new System.Drawing.Size(492, 180);
            this.form.TabIndex = 2;
            //
            // lblCodeCaption
            //
            this.lblCodeCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblCodeCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCodeCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblCodeCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblCodeCaption.Location = new System.Drawing.Point(3, 3);
            this.lblCodeCaption.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblCodeCaption.Name = "lblCodeCaption";
            this.lblCodeCaption.Size = new System.Drawing.Size(140, 50);
            this.lblCodeCaption.TabIndex = 0;
            this.lblCodeCaption.Text = "Customer ID";
            this.lblCodeCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblNextCode
            //
            this.lblNextCode.AutoSize = true;
            this.lblNextCode.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblNextCode.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblNextCode.Location = new System.Drawing.Point(153, 18);
            this.lblNextCode.Name = "lblNextCode";
            this.lblNextCode.Size = new System.Drawing.Size(20, 19);
            this.lblNextCode.TabIndex = 0;
            this.lblNextCode.Text = "\u2014";
            this.lblNextCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblName
            //
            this.lblName.BackColor = System.Drawing.Color.Transparent;
            this.lblName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblName.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblName.Location = new System.Drawing.Point(3, 59);
            this.lblName.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(140, 50);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Customer name *";
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // hostName
            //
            this.hostName.Controls.Add(this.txtName);
            this.hostName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hostName.Location = new System.Drawing.Point(153, 59);
            this.hostName.Name = "hostName";
            this.hostName.Size = new System.Drawing.Size(336, 40);
            this.hostName.TabIndex = 1;
            //
            // txtName
            //
            this.txtName.BackColor = System.Drawing.Color.White;
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtName.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtName.Location = new System.Drawing.Point(12, 10);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(312, 20);
            this.txtName.TabIndex = 0;
            //
            // lblContact
            //
            this.lblContact.BackColor = System.Drawing.Color.Transparent;
            this.lblContact.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblContact.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblContact.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblContact.Location = new System.Drawing.Point(3, 115);
            this.lblContact.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblContact.Name = "lblContact";
            this.lblContact.Size = new System.Drawing.Size(140, 56);
            this.lblContact.TabIndex = 0;
            this.lblContact.Text = "Contact *";
            this.lblContact.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // hostContact
            //
            this.hostContact.Controls.Add(this.txtContact);
            this.hostContact.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hostContact.Location = new System.Drawing.Point(153, 115);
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
            this.flow.Location = new System.Drawing.Point(24, 330);
            this.flow.Name = "flow";
            this.flow.Size = new System.Drawing.Size(492, 48);
            this.flow.TabIndex = 3;
            this.flow.WrapContents = false;
            //
            // btnCancel
            //
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Location = new System.Drawing.Point(382, 3);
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
            this.btnSave.Location = new System.Drawing.Point(246, 3);
            this.btnSave.Name = "btnSave";
            this.btnSave.Primary = true;
            this.btnSave.Size = new System.Drawing.Size(130, 42);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            //
            // AddCustomerForm
            //
            this.AcceptButton = this.btnSave;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(540, 400);
            this.Controls.Add(this.form);
            this.Controls.Add(this.flow);
            this.Controls.Add(this.lblSub);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddCustomerForm";
            this.Padding = new System.Windows.Forms.Padding(24);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add new customer";
            this.Load += new System.EventHandler(this.AddCustomerForm_Load);
            this.form.ResumeLayout(false);
            this.form.PerformLayout();
            this.hostName.ResumeLayout(false);
            this.hostName.PerformLayout();
            this.hostContact.ResumeLayout(false);
            this.hostContact.PerformLayout();
            this.flow.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.TableLayoutPanel form;
        private System.Windows.Forms.Label lblCodeCaption;
        private System.Windows.Forms.Label lblNextCode;
        private System.Windows.Forms.Label lblName;
        private OOAD.FieldHost hostName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblContact;
        private OOAD.FieldHost hostContact;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.FlowLayoutPanel flow;
        private OOAD.IconButton btnCancel;
        private OOAD.IconButton btnSave;
    }
}
