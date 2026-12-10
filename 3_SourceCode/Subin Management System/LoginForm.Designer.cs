namespace OOAD
{
    partial class LoginForm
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
            this.topBar = new System.Windows.Forms.Panel();
            this.topBarMark = new OOAD.BrandMark();
            this.lblTopBarTitle = new System.Windows.Forms.Label();
            this.brandPanel = new System.Windows.Forms.Panel();
            this.brandBody = new System.Windows.Forms.Panel();
            this.brandMark = new OOAD.BrandMark();
            this.lblBrandTitle = new System.Windows.Forms.Label();
            this.lblBrandSubtitle = new System.Windows.Forms.Label();
            this.lblBrandDesc = new System.Windows.Forms.Label();
            this.brandFeatures = new System.Windows.Forms.Panel();
            this.lblFeatureDot1 = new System.Windows.Forms.Label();
            this.lblFeatureText1 = new System.Windows.Forms.Label();
            this.lblFeatureDot2 = new System.Windows.Forms.Label();
            this.lblFeatureText2 = new System.Windows.Forms.Label();
            this.lblFeatureDot3 = new System.Windows.Forms.Label();
            this.lblFeatureText3 = new System.Windows.Forms.Label();
            this.lblFooter = new System.Windows.Forms.Label();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.pnlLogin = new System.Windows.Forms.Panel();
            this.lblSignInTitle = new System.Windows.Forms.Label();
            this.lblSignInSubtitle = new System.Windows.Forms.Label();
            this.lblUsernameCaption = new System.Windows.Forms.Label();
            this.pnlUsernameInput = new OOAD.LoginInput();
            this.lblPasswordCaption = new System.Windows.Forms.Label();
            this.pnlPasswordInput = new OOAD.LoginInput();
            this.lblError = new System.Windows.Forms.Label();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lnkCreateAccount = new System.Windows.Forms.LinkLabel();
            this.pnlRegister = new System.Windows.Forms.Panel();
            this.lblCreateTitle = new System.Windows.Forms.Label();
            this.lblCreateSubtitle = new System.Windows.Forms.Label();
            this.lblFullNameCaption = new System.Windows.Forms.Label();
            this.pnlFullNameInput = new OOAD.LoginInput();
            this.lblRegUsernameCaption = new System.Windows.Forms.Label();
            this.pnlRegUsernameInput = new OOAD.LoginInput();
            this.lblRegPasswordCaption = new System.Windows.Forms.Label();
            this.pnlRegPasswordInput = new OOAD.LoginInput();
            this.lblRegConfirmCaption = new System.Windows.Forms.Label();
            this.pnlRegConfirmInput = new OOAD.LoginInput();
            this.lblRoleCaption = new System.Windows.Forms.Label();
            this.rbRoleStaff = new System.Windows.Forms.RadioButton();
            this.rbRoleManager = new System.Windows.Forms.RadioButton();
            this.rbRoleAdmin = new System.Windows.Forms.RadioButton();
            this.lblRegError = new System.Windows.Forms.Label();
            this.btnRegister = new System.Windows.Forms.Button();
            this.lnkSignIn = new System.Windows.Forms.LinkLabel();
            this.topBar.SuspendLayout();
            this.brandPanel.SuspendLayout();
            this.brandBody.SuspendLayout();
            this.brandFeatures.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.pnlLogin.SuspendLayout();
            this.pnlRegister.SuspendLayout();
            this.SuspendLayout();
            //
            // topBar
            //
            this.topBar.BackColor = LoginForm.Navy;
            this.topBar.Controls.Add(this.topBarMark);
            this.topBar.Controls.Add(this.lblTopBarTitle);
            this.topBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.topBar.Location = new System.Drawing.Point(0, 0);
            this.topBar.Name = "topBar";
            this.topBar.Size = new System.Drawing.Size(1000, 60);
            this.topBar.TabIndex = 1;
            this.topBar.Visible = false;
            //
            // topBarMark
            //
            this.topBarMark.BackColor = LoginForm.Navy;
            this.topBarMark.Letter = "S";
            this.topBarMark.Location = new System.Drawing.Point(20, 13);
            this.topBarMark.Name = "topBarMark";
            this.topBarMark.Size = new System.Drawing.Size(34, 34);
            this.topBarMark.TabIndex = 0;
            //
            // lblTopBarTitle
            //
            this.lblTopBarTitle.AutoEllipsis = true;
            this.lblTopBarTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTopBarTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTopBarTitle.ForeColor = System.Drawing.Color.White;
            this.lblTopBarTitle.Location = new System.Drawing.Point(64, 0);
            this.lblTopBarTitle.Name = "lblTopBarTitle";
            this.lblTopBarTitle.Size = new System.Drawing.Size(300, 60);
            this.lblTopBarTitle.TabIndex = 1;
            this.lblTopBarTitle.Text = "Subin Management System";
            this.lblTopBarTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // brandPanel
            //
            this.brandPanel.BackColor = LoginForm.Navy;
            this.brandPanel.Controls.Add(this.brandBody);
            this.brandPanel.Controls.Add(this.lblFooter);
            this.brandPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.brandPanel.Location = new System.Drawing.Point(0, 60);
            this.brandPanel.Name = "brandPanel";
            this.brandPanel.Size = new System.Drawing.Size(400, 580);
            this.brandPanel.TabIndex = 2;
            //
            // brandBody
            //
            this.brandBody.BackColor = LoginForm.Navy;
            this.brandBody.Controls.Add(this.brandMark);
            this.brandBody.Controls.Add(this.lblBrandTitle);
            this.brandBody.Controls.Add(this.lblBrandSubtitle);
            this.brandBody.Controls.Add(this.lblBrandDesc);
            this.brandBody.Controls.Add(this.brandFeatures);
            this.brandBody.Location = new System.Drawing.Point(48, 24);
            this.brandBody.Name = "brandBody";
            this.brandBody.Size = new System.Drawing.Size(304, 360);
            this.brandBody.TabIndex = 0;
            //
            // brandMark
            //
            this.brandMark.BackColor = LoginForm.Navy;
            this.brandMark.Letter = "S";
            this.brandMark.Location = new System.Drawing.Point(0, 0);
            this.brandMark.Name = "brandMark";
            this.brandMark.Size = new System.Drawing.Size(52, 52);
            this.brandMark.TabIndex = 0;
            //
            // lblBrandTitle
            //
            this.lblBrandTitle.AutoEllipsis = true;
            this.lblBrandTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblBrandTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 30F);
            this.lblBrandTitle.ForeColor = System.Drawing.Color.White;
            this.lblBrandTitle.Location = new System.Drawing.Point(0, 68);
            this.lblBrandTitle.Name = "lblBrandTitle";
            this.lblBrandTitle.Size = new System.Drawing.Size(304, 52);
            this.lblBrandTitle.TabIndex = 1;
            this.lblBrandTitle.Tag = "stretch";
            this.lblBrandTitle.Text = "Subin";
            this.lblBrandTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblBrandSubtitle
            //
            this.lblBrandSubtitle.AutoEllipsis = true;
            this.lblBrandSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblBrandSubtitle.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.lblBrandSubtitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblBrandSubtitle.Location = new System.Drawing.Point(2, 120);
            this.lblBrandSubtitle.Name = "lblBrandSubtitle";
            this.lblBrandSubtitle.Size = new System.Drawing.Size(302, 28);
            this.lblBrandSubtitle.TabIndex = 2;
            this.lblBrandSubtitle.Tag = "stretch";
            this.lblBrandSubtitle.Text = "Management System";
            this.lblBrandSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblBrandDesc
            //
            this.lblBrandDesc.AutoEllipsis = true;
            this.lblBrandDesc.BackColor = System.Drawing.Color.Transparent;
            this.lblBrandDesc.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblBrandDesc.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblBrandDesc.Location = new System.Drawing.Point(2, 178);
            this.lblBrandDesc.Name = "lblBrandDesc";
            this.lblBrandDesc.Size = new System.Drawing.Size(300, 54);
            this.lblBrandDesc.TabIndex = 3;
            this.lblBrandDesc.Tag = "stretch";
            this.lblBrandDesc.Text = "Inventory, orders, suppliers and payments, organised in one place.";
            this.lblBrandDesc.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            //
            // brandFeatures
            //
            this.brandFeatures.BackColor = LoginForm.Navy;
            this.brandFeatures.Controls.Add(this.lblFeatureDot1);
            this.brandFeatures.Controls.Add(this.lblFeatureText1);
            this.brandFeatures.Controls.Add(this.lblFeatureDot2);
            this.brandFeatures.Controls.Add(this.lblFeatureText2);
            this.brandFeatures.Controls.Add(this.lblFeatureDot3);
            this.brandFeatures.Controls.Add(this.lblFeatureText3);
            this.brandFeatures.Location = new System.Drawing.Point(0, 258);
            this.brandFeatures.Name = "brandFeatures";
            this.brandFeatures.Size = new System.Drawing.Size(304, 100);
            this.brandFeatures.TabIndex = 4;
            //
            // lblFeatureDot1
            //
            this.lblFeatureDot1.BackColor = System.Drawing.Color.Transparent;
            this.lblFeatureDot1.Font = new System.Drawing.Font("Segoe UI", 7F);
            this.lblFeatureDot1.ForeColor = LoginForm.Gold;
            this.lblFeatureDot1.Location = new System.Drawing.Point(0, 0);
            this.lblFeatureDot1.Name = "lblFeatureDot1";
            this.lblFeatureDot1.Size = new System.Drawing.Size(16, 24);
            this.lblFeatureDot1.TabIndex = 0;
            this.lblFeatureDot1.Text = "\u25CF";
            this.lblFeatureDot1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblFeatureText1
            //
            this.lblFeatureText1.BackColor = System.Drawing.Color.Transparent;
            this.lblFeatureText1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFeatureText1.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblFeatureText1.Location = new System.Drawing.Point(20, 0);
            this.lblFeatureText1.Name = "lblFeatureText1";
            this.lblFeatureText1.Size = new System.Drawing.Size(284, 24);
            this.lblFeatureText1.TabIndex = 1;
            this.lblFeatureText1.Text = "Inventory and product tracking";
            this.lblFeatureText1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblFeatureDot2
            //
            this.lblFeatureDot2.BackColor = System.Drawing.Color.Transparent;
            this.lblFeatureDot2.Font = new System.Drawing.Font("Segoe UI", 7F);
            this.lblFeatureDot2.ForeColor = LoginForm.Gold;
            this.lblFeatureDot2.Location = new System.Drawing.Point(0, 32);
            this.lblFeatureDot2.Name = "lblFeatureDot2";
            this.lblFeatureDot2.Size = new System.Drawing.Size(16, 24);
            this.lblFeatureDot2.TabIndex = 2;
            this.lblFeatureDot2.Text = "\u25CF";
            this.lblFeatureDot2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblFeatureText2
            //
            this.lblFeatureText2.BackColor = System.Drawing.Color.Transparent;
            this.lblFeatureText2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFeatureText2.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblFeatureText2.Location = new System.Drawing.Point(20, 32);
            this.lblFeatureText2.Name = "lblFeatureText2";
            this.lblFeatureText2.Size = new System.Drawing.Size(284, 24);
            this.lblFeatureText2.TabIndex = 3;
            this.lblFeatureText2.Text = "Orders, imports and payments";
            this.lblFeatureText2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblFeatureDot3
            //
            this.lblFeatureDot3.BackColor = System.Drawing.Color.Transparent;
            this.lblFeatureDot3.Font = new System.Drawing.Font("Segoe UI", 7F);
            this.lblFeatureDot3.ForeColor = LoginForm.Gold;
            this.lblFeatureDot3.Location = new System.Drawing.Point(0, 64);
            this.lblFeatureDot3.Name = "lblFeatureDot3";
            this.lblFeatureDot3.Size = new System.Drawing.Size(16, 24);
            this.lblFeatureDot3.TabIndex = 4;
            this.lblFeatureDot3.Text = "\u25CF";
            this.lblFeatureDot3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblFeatureText3
            //
            this.lblFeatureText3.BackColor = System.Drawing.Color.Transparent;
            this.lblFeatureText3.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFeatureText3.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblFeatureText3.Location = new System.Drawing.Point(20, 64);
            this.lblFeatureText3.Name = "lblFeatureText3";
            this.lblFeatureText3.Size = new System.Drawing.Size(284, 24);
            this.lblFeatureText3.TabIndex = 5;
            this.lblFeatureText3.Text = "Reports and a live dashboard";
            this.lblFeatureText3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblFooter
            //
            this.lblFooter.BackColor = System.Drawing.Color.Transparent;
            this.lblFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblFooter.Height = 56;
            this.lblFooter.Location = new System.Drawing.Point(0, 524);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Padding = new System.Windows.Forms.Padding(48, 0, 0, 0);
            this.lblFooter.Size = new System.Drawing.Size(400, 56);
            this.lblFooter.TabIndex = 1;
            this.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlRight
            //
            this.pnlRight.AutoScroll = true;
            this.pnlRight.BackColor = System.Drawing.Color.White;
            this.pnlRight.Controls.Add(this.pnlCard);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(400, 60);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(600, 580);
            this.pnlRight.TabIndex = 0;
            //
            // pnlCard
            //
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.Controls.Add(this.pnlLogin);
            this.pnlCard.Controls.Add(this.pnlRegister);
            this.pnlCard.Location = new System.Drawing.Point(120, 105);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(360, 370);
            this.pnlCard.TabIndex = 0;
            //
            // pnlLogin
            //
            this.pnlLogin.BackColor = System.Drawing.Color.White;
            this.pnlLogin.Controls.Add(this.lblSignInTitle);
            this.pnlLogin.Controls.Add(this.lblSignInSubtitle);
            this.pnlLogin.Controls.Add(this.lblUsernameCaption);
            this.pnlLogin.Controls.Add(this.pnlUsernameInput);
            this.pnlLogin.Controls.Add(this.lblPasswordCaption);
            this.pnlLogin.Controls.Add(this.pnlPasswordInput);
            this.pnlLogin.Controls.Add(this.lblError);
            this.pnlLogin.Controls.Add(this.btnLogin);
            this.pnlLogin.Controls.Add(this.lnkCreateAccount);
            this.pnlLogin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLogin.Location = new System.Drawing.Point(0, 0);
            this.pnlLogin.Name = "pnlLogin";
            this.pnlLogin.Size = new System.Drawing.Size(360, 370);
            this.pnlLogin.TabIndex = 0;
            //
            // lblSignInTitle
            //
            this.lblSignInTitle.AutoEllipsis = true;
            this.lblSignInTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSignInTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 24F);
            this.lblSignInTitle.ForeColor = LoginForm.Navy;
            this.lblSignInTitle.Location = new System.Drawing.Point(0, 0);
            this.lblSignInTitle.Name = "lblSignInTitle";
            this.lblSignInTitle.Size = new System.Drawing.Size(360, 44);
            this.lblSignInTitle.TabIndex = 0;
            this.lblSignInTitle.Tag = "stretch";
            this.lblSignInTitle.Text = "Sign in";
            this.lblSignInTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblSignInSubtitle
            //
            this.lblSignInSubtitle.AutoEllipsis = true;
            this.lblSignInSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSignInSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSignInSubtitle.ForeColor = LoginForm.Muted;
            this.lblSignInSubtitle.Location = new System.Drawing.Point(0, 46);
            this.lblSignInSubtitle.Name = "lblSignInSubtitle";
            this.lblSignInSubtitle.Size = new System.Drawing.Size(360, 22);
            this.lblSignInSubtitle.TabIndex = 1;
            this.lblSignInSubtitle.Tag = "stretch";
            this.lblSignInSubtitle.Text = "Welcome back. Sign in to continue.";
            this.lblSignInSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblUsernameCaption
            //
            this.lblUsernameCaption.AutoEllipsis = true;
            this.lblUsernameCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblUsernameCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblUsernameCaption.ForeColor = LoginForm.Navy;
            this.lblUsernameCaption.Location = new System.Drawing.Point(0, 96);
            this.lblUsernameCaption.Name = "lblUsernameCaption";
            this.lblUsernameCaption.Size = new System.Drawing.Size(360, 20);
            this.lblUsernameCaption.TabIndex = 2;
            this.lblUsernameCaption.Tag = "stretch";
            this.lblUsernameCaption.Text = "Username";
            this.lblUsernameCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlUsernameInput
            //
            this.pnlUsernameInput.BackColor = System.Drawing.Color.White;
            this.pnlUsernameInput.Location = new System.Drawing.Point(0, 118);
            this.pnlUsernameInput.Name = "pnlUsernameInput";
            this.pnlUsernameInput.Placeholder = "Enter your username";
            this.pnlUsernameInput.Size = new System.Drawing.Size(360, 42);
            this.pnlUsernameInput.TabIndex = 3;
            this.pnlUsernameInput.Tag = "stretch";
            //
            // lblPasswordCaption
            //
            this.lblPasswordCaption.AutoEllipsis = true;
            this.lblPasswordCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblPasswordCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblPasswordCaption.ForeColor = LoginForm.Navy;
            this.lblPasswordCaption.Location = new System.Drawing.Point(0, 172);
            this.lblPasswordCaption.Name = "lblPasswordCaption";
            this.lblPasswordCaption.Size = new System.Drawing.Size(360, 20);
            this.lblPasswordCaption.TabIndex = 4;
            this.lblPasswordCaption.Tag = "stretch";
            this.lblPasswordCaption.Text = "Password";
            this.lblPasswordCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlPasswordInput
            //
            this.pnlPasswordInput.BackColor = System.Drawing.Color.White;
            this.pnlPasswordInput.IsPassword = true;
            this.pnlPasswordInput.Location = new System.Drawing.Point(0, 194);
            this.pnlPasswordInput.Name = "pnlPasswordInput";
            this.pnlPasswordInput.Placeholder = "Enter your password";
            this.pnlPasswordInput.Size = new System.Drawing.Size(360, 42);
            this.pnlPasswordInput.TabIndex = 5;
            this.pnlPasswordInput.Tag = "stretch";
            //
            // lblError
            //
            this.lblError.AutoEllipsis = true;
            this.lblError.BackColor = System.Drawing.Color.Transparent;
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblError.ForeColor = LoginForm.Danger;
            this.lblError.Location = new System.Drawing.Point(0, 248);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(360, 22);
            this.lblError.TabIndex = 6;
            this.lblError.Tag = "stretch";
            this.lblError.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnLogin
            //
            this.btnLogin.BackColor = LoginForm.Navy;
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnLogin.FlatAppearance.MouseOverBackColor = LoginForm.NavyHover;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(0, 274);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(360, 46);
            this.btnLogin.TabIndex = 7;
            this.btnLogin.Tag = "stretch";
            this.btnLogin.Text = "Sign in";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.BtnLogin_Click);
            //
            // lnkCreateAccount
            //
            this.lnkCreateAccount.ActiveLinkColor = LoginForm.Gold;
            this.lnkCreateAccount.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lnkCreateAccount.ForeColor = LoginForm.Muted;
            this.lnkCreateAccount.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lnkCreateAccount.LinkColor = LoginForm.Navy;
            this.lnkCreateAccount.Location = new System.Drawing.Point(0, 334);
            this.lnkCreateAccount.Name = "lnkCreateAccount";
            this.lnkCreateAccount.Size = new System.Drawing.Size(360, 24);
            this.lnkCreateAccount.TabIndex = 8;
            this.lnkCreateAccount.TabStop = true;
            this.lnkCreateAccount.Tag = "stretch";
            this.lnkCreateAccount.Text = "Don\'t have an account?  Create one";
            this.lnkCreateAccount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lnkCreateAccount.VisitedLinkColor = LoginForm.Navy;
            this.lnkCreateAccount.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LnkCreateAccount_LinkClicked);
            //
            // pnlRegister
            //
            this.pnlRegister.BackColor = System.Drawing.Color.White;
            this.pnlRegister.Controls.Add(this.lblCreateTitle);
            this.pnlRegister.Controls.Add(this.lblCreateSubtitle);
            this.pnlRegister.Controls.Add(this.lblFullNameCaption);
            this.pnlRegister.Controls.Add(this.pnlFullNameInput);
            this.pnlRegister.Controls.Add(this.lblRegUsernameCaption);
            this.pnlRegister.Controls.Add(this.pnlRegUsernameInput);
            this.pnlRegister.Controls.Add(this.lblRegPasswordCaption);
            this.pnlRegister.Controls.Add(this.pnlRegPasswordInput);
            this.pnlRegister.Controls.Add(this.lblRegConfirmCaption);
            this.pnlRegister.Controls.Add(this.pnlRegConfirmInput);
            this.pnlRegister.Controls.Add(this.lblRoleCaption);
            this.pnlRegister.Controls.Add(this.rbRoleStaff);
            this.pnlRegister.Controls.Add(this.rbRoleManager);
            this.pnlRegister.Controls.Add(this.rbRoleAdmin);
            this.pnlRegister.Controls.Add(this.lblRegError);
            this.pnlRegister.Controls.Add(this.btnRegister);
            this.pnlRegister.Controls.Add(this.lnkSignIn);
            this.pnlRegister.Location = new System.Drawing.Point(0, 0);
            this.pnlRegister.Name = "pnlRegister";
            this.pnlRegister.Size = new System.Drawing.Size(360, 568);
            this.pnlRegister.TabIndex = 1;
            this.pnlRegister.Visible = false;
            //
            // lblCreateTitle
            //
            this.lblCreateTitle.AutoEllipsis = true;
            this.lblCreateTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblCreateTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 24F);
            this.lblCreateTitle.ForeColor = LoginForm.Navy;
            this.lblCreateTitle.Location = new System.Drawing.Point(0, 0);
            this.lblCreateTitle.Name = "lblCreateTitle";
            this.lblCreateTitle.Size = new System.Drawing.Size(360, 44);
            this.lblCreateTitle.TabIndex = 0;
            this.lblCreateTitle.Tag = "stretch";
            this.lblCreateTitle.Text = "Create account";
            this.lblCreateTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblCreateSubtitle
            //
            this.lblCreateSubtitle.AutoEllipsis = true;
            this.lblCreateSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblCreateSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCreateSubtitle.ForeColor = LoginForm.Muted;
            this.lblCreateSubtitle.Location = new System.Drawing.Point(0, 46);
            this.lblCreateSubtitle.Name = "lblCreateSubtitle";
            this.lblCreateSubtitle.Size = new System.Drawing.Size(360, 22);
            this.lblCreateSubtitle.TabIndex = 1;
            this.lblCreateSubtitle.Tag = "stretch";
            this.lblCreateSubtitle.Text = "Fill in the details to get started.";
            this.lblCreateSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblFullNameCaption
            //
            this.lblFullNameCaption.AutoEllipsis = true;
            this.lblFullNameCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblFullNameCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblFullNameCaption.ForeColor = LoginForm.Navy;
            this.lblFullNameCaption.Location = new System.Drawing.Point(0, 84);
            this.lblFullNameCaption.Name = "lblFullNameCaption";
            this.lblFullNameCaption.Size = new System.Drawing.Size(360, 20);
            this.lblFullNameCaption.TabIndex = 2;
            this.lblFullNameCaption.Tag = "stretch";
            this.lblFullNameCaption.Text = "Full name";
            this.lblFullNameCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlFullNameInput
            //
            this.pnlFullNameInput.BackColor = System.Drawing.Color.White;
            this.pnlFullNameInput.Location = new System.Drawing.Point(0, 106);
            this.pnlFullNameInput.Name = "pnlFullNameInput";
            this.pnlFullNameInput.Placeholder = "Your full name";
            this.pnlFullNameInput.Size = new System.Drawing.Size(360, 42);
            this.pnlFullNameInput.TabIndex = 3;
            this.pnlFullNameInput.Tag = "stretch";
            //
            // lblRegUsernameCaption
            //
            this.lblRegUsernameCaption.AutoEllipsis = true;
            this.lblRegUsernameCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblRegUsernameCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblRegUsernameCaption.ForeColor = LoginForm.Navy;
            this.lblRegUsernameCaption.Location = new System.Drawing.Point(0, 160);
            this.lblRegUsernameCaption.Name = "lblRegUsernameCaption";
            this.lblRegUsernameCaption.Size = new System.Drawing.Size(360, 20);
            this.lblRegUsernameCaption.TabIndex = 4;
            this.lblRegUsernameCaption.Tag = "stretch";
            this.lblRegUsernameCaption.Text = "Username";
            this.lblRegUsernameCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlRegUsernameInput
            //
            this.pnlRegUsernameInput.BackColor = System.Drawing.Color.White;
            this.pnlRegUsernameInput.Location = new System.Drawing.Point(0, 182);
            this.pnlRegUsernameInput.Name = "pnlRegUsernameInput";
            this.pnlRegUsernameInput.Placeholder = "Choose a username";
            this.pnlRegUsernameInput.Size = new System.Drawing.Size(360, 42);
            this.pnlRegUsernameInput.TabIndex = 5;
            this.pnlRegUsernameInput.Tag = "stretch";
            //
            // lblRegPasswordCaption
            //
            this.lblRegPasswordCaption.AutoEllipsis = true;
            this.lblRegPasswordCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblRegPasswordCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblRegPasswordCaption.ForeColor = LoginForm.Navy;
            this.lblRegPasswordCaption.Location = new System.Drawing.Point(0, 236);
            this.lblRegPasswordCaption.Name = "lblRegPasswordCaption";
            this.lblRegPasswordCaption.Size = new System.Drawing.Size(360, 20);
            this.lblRegPasswordCaption.TabIndex = 6;
            this.lblRegPasswordCaption.Tag = "stretch";
            this.lblRegPasswordCaption.Text = "Password";
            this.lblRegPasswordCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlRegPasswordInput
            //
            this.pnlRegPasswordInput.BackColor = System.Drawing.Color.White;
            this.pnlRegPasswordInput.IsPassword = true;
            this.pnlRegPasswordInput.Location = new System.Drawing.Point(0, 258);
            this.pnlRegPasswordInput.Name = "pnlRegPasswordInput";
            this.pnlRegPasswordInput.Placeholder = "At least 4 characters";
            this.pnlRegPasswordInput.Size = new System.Drawing.Size(360, 42);
            this.pnlRegPasswordInput.TabIndex = 7;
            this.pnlRegPasswordInput.Tag = "stretch";
            //
            // lblRegConfirmCaption
            //
            this.lblRegConfirmCaption.AutoEllipsis = true;
            this.lblRegConfirmCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblRegConfirmCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblRegConfirmCaption.ForeColor = LoginForm.Navy;
            this.lblRegConfirmCaption.Location = new System.Drawing.Point(0, 312);
            this.lblRegConfirmCaption.Name = "lblRegConfirmCaption";
            this.lblRegConfirmCaption.Size = new System.Drawing.Size(360, 20);
            this.lblRegConfirmCaption.TabIndex = 8;
            this.lblRegConfirmCaption.Tag = "stretch";
            this.lblRegConfirmCaption.Text = "Confirm password";
            this.lblRegConfirmCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlRegConfirmInput
            //
            this.pnlRegConfirmInput.BackColor = System.Drawing.Color.White;
            this.pnlRegConfirmInput.IsPassword = true;
            this.pnlRegConfirmInput.Location = new System.Drawing.Point(0, 334);
            this.pnlRegConfirmInput.Name = "pnlRegConfirmInput";
            this.pnlRegConfirmInput.Placeholder = "Re-enter your password";
            this.pnlRegConfirmInput.Size = new System.Drawing.Size(360, 42);
            this.pnlRegConfirmInput.TabIndex = 9;
            this.pnlRegConfirmInput.Tag = "stretch";
            //
            // lblRoleCaption
            //
            this.lblRoleCaption.AutoEllipsis = true;
            this.lblRoleCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblRoleCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblRoleCaption.ForeColor = LoginForm.Navy;
            this.lblRoleCaption.Location = new System.Drawing.Point(0, 388);
            this.lblRoleCaption.Name = "lblRoleCaption";
            this.lblRoleCaption.Size = new System.Drawing.Size(360, 20);
            this.lblRoleCaption.TabIndex = 10;
            this.lblRoleCaption.Tag = "stretch";
            this.lblRoleCaption.Text = "Role";
            this.lblRoleCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // rbRoleStaff
            //
            this.rbRoleStaff.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbRoleStaff.BackColor = System.Drawing.Color.White;
            this.rbRoleStaff.Checked = true;
            this.rbRoleStaff.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbRoleStaff.FlatAppearance.BorderColor = LoginForm.Line;
            this.rbRoleStaff.FlatAppearance.CheckedBackColor = LoginForm.Navy;
            this.rbRoleStaff.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.rbRoleStaff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbRoleStaff.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.rbRoleStaff.ForeColor = System.Drawing.Color.White;
            this.rbRoleStaff.Location = new System.Drawing.Point(0, 410);
            this.rbRoleStaff.Name = "rbRoleStaff";
            this.rbRoleStaff.Size = new System.Drawing.Size(114, 40);
            this.rbRoleStaff.TabIndex = 11;
            this.rbRoleStaff.TabStop = true;
            this.rbRoleStaff.Tag = "Staff";
            this.rbRoleStaff.Text = "Staff";
            this.rbRoleStaff.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbRoleStaff.UseVisualStyleBackColor = false;
            this.rbRoleStaff.CheckedChanged += new System.EventHandler(this.RoleButton_CheckedChanged);
            //
            // rbRoleManager
            //
            this.rbRoleManager.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbRoleManager.BackColor = System.Drawing.Color.White;
            this.rbRoleManager.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbRoleManager.FlatAppearance.BorderColor = LoginForm.Line;
            this.rbRoleManager.FlatAppearance.CheckedBackColor = LoginForm.Navy;
            this.rbRoleManager.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.rbRoleManager.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbRoleManager.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.rbRoleManager.ForeColor = LoginForm.Muted;
            this.rbRoleManager.Location = new System.Drawing.Point(122, 410);
            this.rbRoleManager.Name = "rbRoleManager";
            this.rbRoleManager.Size = new System.Drawing.Size(114, 40);
            this.rbRoleManager.TabIndex = 12;
            this.rbRoleManager.Tag = "Manager";
            this.rbRoleManager.Text = "Manager";
            this.rbRoleManager.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbRoleManager.UseVisualStyleBackColor = false;
            this.rbRoleManager.CheckedChanged += new System.EventHandler(this.RoleButton_CheckedChanged);
            //
            // rbRoleAdmin
            //
            this.rbRoleAdmin.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbRoleAdmin.BackColor = System.Drawing.Color.White;
            this.rbRoleAdmin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbRoleAdmin.FlatAppearance.BorderColor = LoginForm.Line;
            this.rbRoleAdmin.FlatAppearance.CheckedBackColor = LoginForm.Navy;
            this.rbRoleAdmin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.rbRoleAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbRoleAdmin.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.rbRoleAdmin.ForeColor = LoginForm.Muted;
            this.rbRoleAdmin.Location = new System.Drawing.Point(244, 410);
            this.rbRoleAdmin.Name = "rbRoleAdmin";
            this.rbRoleAdmin.Size = new System.Drawing.Size(114, 40);
            this.rbRoleAdmin.TabIndex = 13;
            this.rbRoleAdmin.Tag = "Admin";
            this.rbRoleAdmin.Text = "Admin";
            this.rbRoleAdmin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbRoleAdmin.UseVisualStyleBackColor = false;
            this.rbRoleAdmin.CheckedChanged += new System.EventHandler(this.RoleButton_CheckedChanged);
            //
            // lblRegError
            //
            this.lblRegError.AutoEllipsis = true;
            this.lblRegError.BackColor = System.Drawing.Color.Transparent;
            this.lblRegError.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRegError.ForeColor = LoginForm.Danger;
            this.lblRegError.Location = new System.Drawing.Point(0, 456);
            this.lblRegError.Name = "lblRegError";
            this.lblRegError.Size = new System.Drawing.Size(360, 20);
            this.lblRegError.TabIndex = 14;
            this.lblRegError.Tag = "stretch";
            this.lblRegError.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnRegister
            //
            this.btnRegister.BackColor = LoginForm.Navy;
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnRegister.FlatAppearance.MouseOverBackColor = LoginForm.NavyHover;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.Location = new System.Drawing.Point(0, 478);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(360, 46);
            this.btnRegister.TabIndex = 15;
            this.btnRegister.Tag = "stretch";
            this.btnRegister.Text = "Create account";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.BtnRegister_Click);
            //
            // lnkSignIn
            //
            this.lnkSignIn.ActiveLinkColor = LoginForm.Gold;
            this.lnkSignIn.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lnkSignIn.ForeColor = LoginForm.Muted;
            this.lnkSignIn.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lnkSignIn.LinkColor = LoginForm.Navy;
            this.lnkSignIn.Location = new System.Drawing.Point(0, 536);
            this.lnkSignIn.Name = "lnkSignIn";
            this.lnkSignIn.Size = new System.Drawing.Size(360, 24);
            this.lnkSignIn.TabIndex = 16;
            this.lnkSignIn.TabStop = true;
            this.lnkSignIn.Tag = "stretch";
            this.lnkSignIn.Text = "Already have an account?  Sign in";
            this.lnkSignIn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lnkSignIn.VisitedLinkColor = LoginForm.Navy;
            this.lnkSignIn.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LnkSignIn_LinkClicked);
            //
            // LoginForm
            //
            this.AcceptButton = this.btnLogin;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.topBar);
            this.Controls.Add(this.brandPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MinimumSize = new System.Drawing.Size(380, 520);
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Subin Management System";
            this.Load += new System.EventHandler(this.LoginForm_Load);
            this.Resize += new System.EventHandler(this.LoginForm_Resize);
            this.topBar.ResumeLayout(false);
            this.brandPanel.ResumeLayout(false);
            this.brandBody.ResumeLayout(false);
            this.brandFeatures.ResumeLayout(false);
            this.pnlRight.ResumeLayout(false);
            this.pnlCard.ResumeLayout(false);
            this.pnlLogin.ResumeLayout(false);
            this.pnlRegister.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel topBar;
        private OOAD.BrandMark topBarMark;
        private System.Windows.Forms.Label lblTopBarTitle;
        private System.Windows.Forms.Panel brandPanel;
        private System.Windows.Forms.Panel brandBody;
        private OOAD.BrandMark brandMark;
        private System.Windows.Forms.Label lblBrandTitle;
        private System.Windows.Forms.Label lblBrandSubtitle;
        private System.Windows.Forms.Label lblBrandDesc;
        private System.Windows.Forms.Panel brandFeatures;
        private System.Windows.Forms.Label lblFeatureDot1;
        private System.Windows.Forms.Label lblFeatureText1;
        private System.Windows.Forms.Label lblFeatureDot2;
        private System.Windows.Forms.Label lblFeatureText2;
        private System.Windows.Forms.Label lblFeatureDot3;
        private System.Windows.Forms.Label lblFeatureText3;
        private System.Windows.Forms.Label lblFooter;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Panel pnlLogin;
        private System.Windows.Forms.Label lblSignInTitle;
        private System.Windows.Forms.Label lblSignInSubtitle;
        private System.Windows.Forms.Label lblUsernameCaption;
        private OOAD.LoginInput pnlUsernameInput;
        private System.Windows.Forms.Label lblPasswordCaption;
        private OOAD.LoginInput pnlPasswordInput;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.LinkLabel lnkCreateAccount;
        private System.Windows.Forms.Panel pnlRegister;
        private System.Windows.Forms.Label lblCreateTitle;
        private System.Windows.Forms.Label lblCreateSubtitle;
        private System.Windows.Forms.Label lblFullNameCaption;
        private OOAD.LoginInput pnlFullNameInput;
        private System.Windows.Forms.Label lblRegUsernameCaption;
        private OOAD.LoginInput pnlRegUsernameInput;
        private System.Windows.Forms.Label lblRegPasswordCaption;
        private OOAD.LoginInput pnlRegPasswordInput;
        private System.Windows.Forms.Label lblRegConfirmCaption;
        private OOAD.LoginInput pnlRegConfirmInput;
        private System.Windows.Forms.Label lblRoleCaption;
        private System.Windows.Forms.RadioButton rbRoleStaff;
        private System.Windows.Forms.RadioButton rbRoleManager;
        private System.Windows.Forms.RadioButton rbRoleAdmin;
        private System.Windows.Forms.Label lblRegError;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.LinkLabel lnkSignIn;
    }
}
