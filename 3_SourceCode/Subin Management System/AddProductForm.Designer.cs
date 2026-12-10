namespace OOAD
{
    partial class AddProductForm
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
            this.txtProName = new System.Windows.Forms.TextBox();
            this.lblQty = new System.Windows.Forms.Label();
            this.hostQty = new OOAD.FieldHost();
            this.txtQty = new System.Windows.Forms.TextBox();
            this.lblUPIS = new System.Windows.Forms.Label();
            this.hostUPIS = new OOAD.FieldHost();
            this.txtUPIS = new System.Windows.Forms.TextBox();
            this.lblSUP = new System.Windows.Forms.Label();
            this.hostSUP = new OOAD.FieldHost();
            this.txtSUP = new System.Windows.Forms.TextBox();
            this.lblStockValueCaption = new System.Windows.Forms.Label();
            this.lblStockValue = new System.Windows.Forms.Label();
            this.flow = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCancel = new OOAD.IconButton();
            this.btnSave = new OOAD.IconButton();
            this.form.SuspendLayout();
            this.hostName.SuspendLayout();
            this.hostQty.SuspendLayout();
            this.hostUPIS.SuspendLayout();
            this.hostSUP.SuspendLayout();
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
            this.lblTitle.Text = "Add new product";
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
            this.lblSub.Text = "The product code will be assigned automatically.";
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
            this.form.Controls.Add(this.lblQty, 0, 2);
            this.form.Controls.Add(this.hostQty, 1, 2);
            this.form.Controls.Add(this.lblUPIS, 0, 3);
            this.form.Controls.Add(this.hostUPIS, 1, 3);
            this.form.Controls.Add(this.lblSUP, 0, 4);
            this.form.Controls.Add(this.hostSUP, 1, 4);
            this.form.Controls.Add(this.lblStockValueCaption, 0, 5);
            this.form.Controls.Add(this.lblStockValue, 1, 5);
            this.form.Location = new System.Drawing.Point(24, 90);
            this.form.Name = "form";
            this.form.RowCount = 6;
            this.form.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.form.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.form.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.form.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.form.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.form.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.form.Size = new System.Drawing.Size(512, 340);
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
            this.lblCodeCaption.Text = "Product code";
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
            this.lblName.Text = "Name *";
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // hostName
            //
            this.hostName.Controls.Add(this.txtProName);
            this.hostName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hostName.Location = new System.Drawing.Point(153, 59);
            this.hostName.Name = "hostName";
            this.hostName.Size = new System.Drawing.Size(356, 40);
            this.hostName.TabIndex = 1;
            //
            // txtProName
            //
            this.txtProName.BackColor = System.Drawing.Color.White;
            this.txtProName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtProName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtProName.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtProName.Location = new System.Drawing.Point(12, 10);
            this.txtProName.Name = "txtProName";
            this.txtProName.Size = new System.Drawing.Size(332, 20);
            this.txtProName.TabIndex = 0;
            //
            // lblQty
            //
            this.lblQty.BackColor = System.Drawing.Color.Transparent;
            this.lblQty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblQty.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblQty.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblQty.Location = new System.Drawing.Point(3, 115);
            this.lblQty.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblQty.Name = "lblQty";
            this.lblQty.Size = new System.Drawing.Size(140, 50);
            this.lblQty.TabIndex = 0;
            this.lblQty.Text = "Quantity *";
            this.lblQty.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // hostQty
            //
            this.hostQty.Controls.Add(this.txtQty);
            this.hostQty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hostQty.Location = new System.Drawing.Point(153, 115);
            this.hostQty.Name = "hostQty";
            this.hostQty.Size = new System.Drawing.Size(356, 40);
            this.hostQty.TabIndex = 2;
            //
            // txtQty
            //
            this.txtQty.BackColor = System.Drawing.Color.White;
            this.txtQty.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtQty.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtQty.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtQty.Location = new System.Drawing.Point(12, 10);
            this.txtQty.Name = "txtQty";
            this.txtQty.Size = new System.Drawing.Size(332, 20);
            this.txtQty.TabIndex = 0;
            this.txtQty.Text = "0";
            this.txtQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtQty.TextChanged += new System.EventHandler(this.QtyOrPrice_TextChanged);
            //
            // lblUPIS
            //
            this.lblUPIS.BackColor = System.Drawing.Color.Transparent;
            this.lblUPIS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblUPIS.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblUPIS.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblUPIS.Location = new System.Drawing.Point(3, 171);
            this.lblUPIS.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblUPIS.Name = "lblUPIS";
            this.lblUPIS.Size = new System.Drawing.Size(140, 50);
            this.lblUPIS.TabIndex = 0;
            this.lblUPIS.Text = "Unit price ($) *";
            this.lblUPIS.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // hostUPIS
            //
            this.hostUPIS.Controls.Add(this.txtUPIS);
            this.hostUPIS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hostUPIS.Location = new System.Drawing.Point(153, 171);
            this.hostUPIS.Name = "hostUPIS";
            this.hostUPIS.Size = new System.Drawing.Size(356, 40);
            this.hostUPIS.TabIndex = 3;
            //
            // txtUPIS
            //
            this.txtUPIS.BackColor = System.Drawing.Color.White;
            this.txtUPIS.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUPIS.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtUPIS.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtUPIS.Location = new System.Drawing.Point(12, 10);
            this.txtUPIS.Name = "txtUPIS";
            this.txtUPIS.Size = new System.Drawing.Size(332, 20);
            this.txtUPIS.TabIndex = 0;
            this.txtUPIS.Text = "0.00";
            this.txtUPIS.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtUPIS.TextChanged += new System.EventHandler(this.QtyOrPrice_TextChanged);
            //
            // lblSUP
            //
            this.lblSUP.BackColor = System.Drawing.Color.Transparent;
            this.lblSUP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSUP.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblSUP.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblSUP.Location = new System.Drawing.Point(3, 227);
            this.lblSUP.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblSUP.Name = "lblSUP";
            this.lblSUP.Size = new System.Drawing.Size(140, 50);
            this.lblSUP.TabIndex = 0;
            this.lblSUP.Text = "Supplier price ($)";
            this.lblSUP.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // hostSUP
            //
            this.hostSUP.Controls.Add(this.txtSUP);
            this.hostSUP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hostSUP.Location = new System.Drawing.Point(153, 227);
            this.hostSUP.Name = "hostSUP";
            this.hostSUP.Size = new System.Drawing.Size(356, 40);
            this.hostSUP.TabIndex = 4;
            //
            // txtSUP
            //
            this.txtSUP.BackColor = System.Drawing.Color.White;
            this.txtSUP.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSUP.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSUP.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtSUP.Location = new System.Drawing.Point(12, 10);
            this.txtSUP.Name = "txtSUP";
            this.txtSUP.Size = new System.Drawing.Size(332, 20);
            this.txtSUP.TabIndex = 0;
            this.txtSUP.Text = "0.00";
            this.txtSUP.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // lblStockValueCaption
            //
            this.lblStockValueCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblStockValueCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStockValueCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblStockValueCaption.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblStockValueCaption.Location = new System.Drawing.Point(3, 283);
            this.lblStockValueCaption.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblStockValueCaption.Name = "lblStockValueCaption";
            this.lblStockValueCaption.Size = new System.Drawing.Size(140, 54);
            this.lblStockValueCaption.TabIndex = 0;
            this.lblStockValueCaption.Text = "Stock value ($)";
            this.lblStockValueCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblStockValue
            //
            this.lblStockValue.AutoSize = true;
            this.lblStockValue.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblStockValue.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblStockValue.Location = new System.Drawing.Point(153, 300);
            this.lblStockValue.Name = "lblStockValue";
            this.lblStockValue.Size = new System.Drawing.Size(40, 19);
            this.lblStockValue.TabIndex = 0;
            this.lblStockValue.Text = "0.00";
            this.lblStockValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // flow
            //
            this.flow.BackColor = System.Drawing.Color.Transparent;
            this.flow.Controls.Add(this.btnCancel);
            this.flow.Controls.Add(this.btnSave);
            this.flow.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flow.Location = new System.Drawing.Point(24, 450);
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
            // AddProductForm
            //
            this.AcceptButton = this.btnSave;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(560, 520);
            this.Controls.Add(this.form);
            this.Controls.Add(this.flow);
            this.Controls.Add(this.lblSub);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddProductForm";
            this.Padding = new System.Windows.Forms.Padding(24);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add new product";
            this.Load += new System.EventHandler(this.AddProductForm_Load);
            this.form.ResumeLayout(false);
            this.form.PerformLayout();
            this.hostName.ResumeLayout(false);
            this.hostName.PerformLayout();
            this.hostQty.ResumeLayout(false);
            this.hostQty.PerformLayout();
            this.hostUPIS.ResumeLayout(false);
            this.hostUPIS.PerformLayout();
            this.hostSUP.ResumeLayout(false);
            this.hostSUP.PerformLayout();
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
        private System.Windows.Forms.TextBox txtProName;
        private System.Windows.Forms.Label lblQty;
        private OOAD.FieldHost hostQty;
        private System.Windows.Forms.TextBox txtQty;
        private System.Windows.Forms.Label lblUPIS;
        private OOAD.FieldHost hostUPIS;
        private System.Windows.Forms.TextBox txtUPIS;
        private System.Windows.Forms.Label lblSUP;
        private OOAD.FieldHost hostSUP;
        private System.Windows.Forms.TextBox txtSUP;
        private System.Windows.Forms.Label lblStockValueCaption;
        private System.Windows.Forms.Label lblStockValue;
        private System.Windows.Forms.FlowLayoutPanel flow;
        private OOAD.IconButton btnCancel;
        private OOAD.IconButton btnSave;
    }
}
