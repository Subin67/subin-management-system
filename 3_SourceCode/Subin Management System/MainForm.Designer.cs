namespace OOAD
{
    partial class MainForm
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
            this.components = new System.ComponentModel.Container();
            this.clockTimer = new System.Windows.Forms.Timer(this.components);
            this.sidebarPanel = new System.Windows.Forms.Panel();
            this.navPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.sidebarBrandPanel = new System.Windows.Forms.Panel();
            this.brandMonogram = new OOAD.BrandMark();
            this.lblSidebarBrandTitle = new System.Windows.Forms.Label();
            this.lblSidebarBrandSubtitle = new System.Windows.Forms.Label();
            this.sidebarBottomPanel = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.btnMenu = new System.Windows.Forms.Button();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblDateTime = new System.Windows.Forms.Label();
            this.lblDBStatus = new System.Windows.Forms.Label();
            this.userPanel = new System.Windows.Forms.Panel();
            this.avatarPanel = new System.Windows.Forms.Panel();
            this.lblUserName = new System.Windows.Forms.Label();
            this.lblUserRole = new System.Windows.Forms.Label();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.homePanel = new System.Windows.Forms.Panel();
            this.sidebarPanel.SuspendLayout();
            this.sidebarBrandPanel.SuspendLayout();
            this.sidebarBottomPanel.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.userPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // clockTimer
            //
            this.clockTimer.Interval = 1000;
            this.clockTimer.Tick += new System.EventHandler(this.ClockTimer_Tick);
            //
            // sidebarPanel
            //
            this.sidebarPanel.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.sidebarPanel.Controls.Add(this.navPanel);
            this.sidebarPanel.Controls.Add(this.sidebarBrandPanel);
            this.sidebarPanel.Controls.Add(this.sidebarBottomPanel);
            this.sidebarPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebarPanel.Location = new System.Drawing.Point(0, 0);
            this.sidebarPanel.Name = "sidebarPanel";
            this.sidebarPanel.Size = new System.Drawing.Size(240, 760);
            this.sidebarPanel.TabIndex = 2;
            this.sidebarPanel.Width = 240;
            //
            // navPanel
            //
            this.navPanel.AutoScroll = true;
            this.navPanel.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.navPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.navPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.navPanel.Location = new System.Drawing.Point(0, 80);
            this.navPanel.Name = "navPanel";
            this.navPanel.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.navPanel.Size = new System.Drawing.Size(240, 612);
            this.navPanel.TabIndex = 0;
            this.navPanel.WrapContents = false;
            this.navPanel.Resize += new System.EventHandler(this.NavPanel_Resize);
            //
            // sidebarBrandPanel
            //
            this.sidebarBrandPanel.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.sidebarBrandPanel.Controls.Add(this.brandMonogram);
            this.sidebarBrandPanel.Controls.Add(this.lblSidebarBrandTitle);
            this.sidebarBrandPanel.Controls.Add(this.lblSidebarBrandSubtitle);
            this.sidebarBrandPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.sidebarBrandPanel.Height = 80;
            this.sidebarBrandPanel.Location = new System.Drawing.Point(0, 0);
            this.sidebarBrandPanel.Name = "sidebarBrandPanel";
            this.sidebarBrandPanel.Size = new System.Drawing.Size(240, 80);
            this.sidebarBrandPanel.TabIndex = 1;
            this.sidebarBrandPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.SidebarBrandPanel_Paint);
            //
            // brandMonogram
            //
            this.brandMonogram.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.brandMonogram.Letter = "S";
            this.brandMonogram.Location = new System.Drawing.Point(24, 21);
            this.brandMonogram.Name = "brandMonogram";
            this.brandMonogram.Size = new System.Drawing.Size(38, 38);
            this.brandMonogram.TabIndex = 0;
            //
            // lblSidebarBrandTitle
            //
            this.lblSidebarBrandTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.lblSidebarBrandTitle.ForeColor = System.Drawing.Color.White;
            this.lblSidebarBrandTitle.Location = new System.Drawing.Point(72, 17);
            this.lblSidebarBrandTitle.Name = "lblSidebarBrandTitle";
            this.lblSidebarBrandTitle.Size = new System.Drawing.Size(150, 26);
            this.lblSidebarBrandTitle.TabIndex = 1;
            this.lblSidebarBrandTitle.Text = "Subin";
            this.lblSidebarBrandTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblSidebarBrandSubtitle
            //
            this.lblSidebarBrandSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSidebarBrandSubtitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblSidebarBrandSubtitle.Location = new System.Drawing.Point(73, 42);
            this.lblSidebarBrandSubtitle.Name = "lblSidebarBrandSubtitle";
            this.lblSidebarBrandSubtitle.Size = new System.Drawing.Size(150, 18);
            this.lblSidebarBrandSubtitle.TabIndex = 2;
            this.lblSidebarBrandSubtitle.Text = "Management System";
            this.lblSidebarBrandSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // sidebarBottomPanel
            //
            this.sidebarBottomPanel.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.sidebarBottomPanel.Controls.Add(this.btnLogout);
            this.sidebarBottomPanel.Controls.Add(this.btnExit);
            this.sidebarBottomPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.sidebarBottomPanel.Height = 68;
            this.sidebarBottomPanel.Location = new System.Drawing.Point(0, 692);
            this.sidebarBottomPanel.Name = "sidebarBottomPanel";
            this.sidebarBottomPanel.Size = new System.Drawing.Size(240, 68);
            this.sidebarBottomPanel.TabIndex = 2;
            //
            // btnLogout
            //
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(127, 29, 29);
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnLogout.Location = new System.Drawing.Point(24, 16);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(100, 36);
            this.btnLogout.TabIndex = 0;
            this.btnLogout.Text = "Log out";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.BtnLogout_Click);
            //
            // btnExit
            //
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnExit.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnExit.Location = new System.Drawing.Point(132, 16);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(84, 36);
            this.btnExit.TabIndex = 1;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            //
            // headerPanel
            //
            this.headerPanel.BackColor = System.Drawing.Color.White;
            this.headerPanel.Controls.Add(this.btnMenu);
            this.headerPanel.Controls.Add(this.lblWelcome);
            this.headerPanel.Controls.Add(this.lblDateTime);
            this.headerPanel.Controls.Add(this.lblDBStatus);
            this.headerPanel.Controls.Add(this.userPanel);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Height = 76;
            this.headerPanel.Location = new System.Drawing.Point(240, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(960, 76);
            this.headerPanel.TabIndex = 1;
            this.headerPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.HeaderPanel_Paint);
            this.headerPanel.Resize += new System.EventHandler(this.HeaderPanel_Resize);
            //
            // btnMenu
            //
            this.btnMenu.BackColor = System.Drawing.Color.White;
            this.btnMenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenu.FlatAppearance.BorderSize = 0;
            this.btnMenu.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.btnMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenu.Location = new System.Drawing.Point(16, 18);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Size = new System.Drawing.Size(40, 40);
            this.btnMenu.TabIndex = 0;
            this.btnMenu.TabStop = false;
            this.btnMenu.UseVisualStyleBackColor = false;
            this.btnMenu.Paint += new System.Windows.Forms.PaintEventHandler(this.BtnMenu_Paint);
            this.btnMenu.Click += new System.EventHandler(this.BtnMenu_Click);
            //
            // lblWelcome
            //
            this.lblWelcome.AutoEllipsis = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblWelcome.Location = new System.Drawing.Point(68, 14);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(300, 28);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblDateTime
            //
            this.lblDateTime.AutoEllipsis = true;
            this.lblDateTime.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDateTime.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblDateTime.Location = new System.Drawing.Point(69, 44);
            this.lblDateTime.Name = "lblDateTime";
            this.lblDateTime.Size = new System.Drawing.Size(300, 18);
            this.lblDateTime.TabIndex = 2;
            this.lblDateTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblDBStatus
            //
            this.lblDBStatus.AutoSize = true;
            this.lblDBStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblDBStatus.ForeColor = System.Drawing.Color.FromArgb(202, 138, 4);
            this.lblDBStatus.Location = new System.Drawing.Point(600, 28);
            this.lblDBStatus.Name = "lblDBStatus";
            this.lblDBStatus.Size = new System.Drawing.Size(100, 20);
            this.lblDBStatus.TabIndex = 3;
            this.lblDBStatus.Text = "\u25CF Connecting...";
            //
            // userPanel
            //
            this.userPanel.BackColor = System.Drawing.Color.White;
            this.userPanel.Controls.Add(this.avatarPanel);
            this.userPanel.Controls.Add(this.lblUserName);
            this.userPanel.Controls.Add(this.lblUserRole);
            this.userPanel.Location = new System.Drawing.Point(750, 16);
            this.userPanel.Name = "userPanel";
            this.userPanel.Size = new System.Drawing.Size(190, 44);
            this.userPanel.TabIndex = 4;
            //
            // avatarPanel
            //
            this.avatarPanel.BackColor = System.Drawing.Color.White;
            this.avatarPanel.Location = new System.Drawing.Point(0, 2);
            this.avatarPanel.Name = "avatarPanel";
            this.avatarPanel.Size = new System.Drawing.Size(40, 40);
            this.avatarPanel.TabIndex = 0;
            this.avatarPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.AvatarPanel_Paint);
            //
            // lblUserName
            //
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblUserName.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblUserName.Location = new System.Drawing.Point(50, 3);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(140, 20);
            this.lblUserName.TabIndex = 1;
            this.lblUserName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblUserRole
            //
            this.lblUserRole.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblUserRole.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblUserRole.Location = new System.Drawing.Point(50, 23);
            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.Size = new System.Drawing.Size(140, 18);
            this.lblUserRole.TabIndex = 2;
            this.lblUserRole.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // contentPanel
            //
            this.contentPanel.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.contentPanel.Controls.Add(this.homePanel);
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(240, 76);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(960, 684);
            this.contentPanel.TabIndex = 0;
            //
            // homePanel
            //
            this.homePanel.AutoScroll = true;
            this.homePanel.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.homePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.homePanel.Location = new System.Drawing.Point(0, 0);
            this.homePanel.Name = "homePanel";
            this.homePanel.Padding = new System.Windows.Forms.Padding(28, 4, 28, 24);
            this.homePanel.Size = new System.Drawing.Size(960, 684);
            this.homePanel.TabIndex = 0;
            //
            // MainForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(1200, 760);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.headerPanel);
            this.Controls.Add(this.sidebarPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MinimumSize = new System.Drawing.Size(520, 440);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Subin Management System";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.Resize += new System.EventHandler(this.MainForm_Resize);
            this.sidebarPanel.ResumeLayout(false);
            this.sidebarBrandPanel.ResumeLayout(false);
            this.sidebarBottomPanel.ResumeLayout(false);
            this.headerPanel.ResumeLayout(false);
            this.userPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Timer clockTimer;
        private System.Windows.Forms.Panel sidebarPanel;
        private System.Windows.Forms.FlowLayoutPanel navPanel;
        private System.Windows.Forms.Panel sidebarBrandPanel;
        private OOAD.BrandMark brandMonogram;
        private System.Windows.Forms.Label lblSidebarBrandTitle;
        private System.Windows.Forms.Label lblSidebarBrandSubtitle;
        private System.Windows.Forms.Panel sidebarBottomPanel;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Button btnMenu;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblDateTime;
        private System.Windows.Forms.Label lblDBStatus;
        private System.Windows.Forms.Panel userPanel;
        private System.Windows.Forms.Panel avatarPanel;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblUserRole;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.Panel homePanel;
    }
}
