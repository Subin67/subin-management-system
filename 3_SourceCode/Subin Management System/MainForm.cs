using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace OOAD
{
    public partial class MainForm : Form
    {
        private const string AppName = "Subin Management System";
        private const int NarrowBreakpoint = 900;   // below this the sidebar hides (toggle with the menu button)

        // Palette: deep navy + gold accent on a light workspace
        private static readonly Color ColorSidebar = Color.FromArgb(15, 23, 42);
        private static readonly Color ColorSidebarHover = Color.FromArgb(30, 41, 59);
        private static readonly Color ColorSidebarText = Color.FromArgb(148, 163, 184);
        private static readonly Color ColorAccent = Color.FromArgb(234, 179, 8);
        private static readonly Color ColorBg = Color.FromArgb(248, 250, 252);
        private static readonly Color ColorText = Color.FromArgb(15, 23, 42);
        private static readonly Color ColorMuted = Color.FromArgb(100, 116, 139);
        private static readonly Color ColorLine = Color.FromArgb(226, 232, 240);

        private static readonly Font NavFont = new Font("Segoe UI", 10f);
        private static readonly Font NavFontActive = new Font("Segoe UI Semibold", 10f);

        // Segoe MDL2 Assets ships with Windows and gives us free vector icons with no
        // image assets to manage. If it's missing on a machine, Windows silently falls
        // back to the default UI font and just shows a blank glyph box, so this stays optional.
        private const string IconFontFamily = "Segoe MDL2 Assets";

        [DllImport("user32.dll")]
        private static extern bool DestroyIcon(IntPtr handle);

        private DashboardForm dashboardView; // embedded dashboard view
        private Button activeButton;
        private string avatarInitial = "?";
        private bool wasNarrow;
        private readonly Dictionary<string, Button> navButtons = new Dictionary<string, Button>();

        // Every non-Dashboard module lives here instead of being opened with ShowDialog.
        private readonly Dictionary<string, Form> embeddedViews = new Dictionary<string, Form>();

        public MainForm()
        {
            InitializeComponent();
            Icon = CreateAppIcon();

            var modules = CreateModules();
            PopulateSidebarNav(modules);
            PopulateHomeCards(modules);

            UpdateUserInfo();
            LayoutHeader();
        }

        // ─────────────────────────────────────────────
        //  Modules (single source for sidebar + cards)
        // ─────────────────────────────────────────────
        private sealed class ModuleItem
        {
            public readonly string Group, Title, Subtitle, Icon;
            public readonly Action Open;
            public readonly bool IsView;   // swaps the content area (stays highlighted) instead of opening a dialog
            public readonly bool InGrid;   // shown as a card on the Home view

            public ModuleItem(string group, string title, string subtitle, Action open,
                string icon, bool isView = true, bool inGrid = true)
            {
                Group = group; Title = title; Subtitle = subtitle; Open = open;
                Icon = icon; IsView = isView; InGrid = inGrid;
            }
        }

        // Segoe MDL2 Assets glyph codepoints used below:
        //  Home \uE80F  Dashboard \uE9D9  Staff \uE77B  Suppliers \uE8D4  Products \uE7BF
        //  Customers \uE716  Imports \uE896  Details \uE8A5  Orders \uE7BB  Payments \uE8C7
        //  Reports \uE9D2
        private List<ModuleItem> CreateModules()
        {
            return new List<ModuleItem>
            {
                new ModuleItem("Main menu", "Home", "Module shortcuts", ShowHome, "\uE80F", true, false),
                new ModuleItem("Main menu", "Dashboard", "Live business overview", ShowDashboard, "\uE9D9"),
                new ModuleItem("Main menu", "Staff", "Manage your team",
                    () => ShowEmbedded("Staff", () => new StaffForm()), "\uE77B"),
                new ModuleItem("Main menu", "Suppliers", "Manage suppliers",
                    () => ShowEmbedded("Suppliers", () => new supplierForm()), "\uE8D4"),
                new ModuleItem("Main menu", "Products", "Track your inventory",
                    () => ShowEmbedded("Products", () => new ProductForm()), "\uE7BF"),
                new ModuleItem("Main menu", "Customers", "Manage customers",
                    () => ShowEmbedded("Customers", () => new customerForm()), "\uE716"),

                new ModuleItem("Operations", "Imports", "Manage incoming stock",
                    () => ShowEmbedded("Imports", () => new importForm()), "\uE896"),
                new ModuleItem("Operations", "Import Details", "Items on each import",
                    () => ShowEmbedded("Import Details", () => new ImportDetailForm(0)), "\uE8A5"),
                new ModuleItem("Operations", "Orders", "Customer transactions",
                    () => ShowEmbedded("Orders", () => new orderForm()), "\uE7BB"),
                new ModuleItem("Operations", "Order Details", "Items on each order",
                    () => ShowEmbedded("Order Details", () => new OrderDetailForm(0)), "\uE8A5"),
                new ModuleItem("Operations", "Payments", "Track payments",
                    () => ShowEmbedded("Payments", () => new paymentForm()), "\uE8C7"),

                new ModuleItem("Reports", "Import Report", "View import reports",
                    () => ShowEmbedded("Import Report", () => new frmImportReport()), "\uE9D2"),
                new ModuleItem("Reports", "Order Report", "View order reports",
                    () => ShowEmbedded("Order Report", () => new frmOrderReport()), "\uE9D2")
            };
        }

        private void Launch(ModuleItem m)
        {
            Button btn;
            if (navButtons.TryGetValue(m.Title, out btn)) SetActiveButton(btn);
            try { m.Open(); }
            catch (Exception ex) { ShowError(m.Title, ex); }
        }

        // ─────────────────────────────────────────────
        //  Views inside the content area
        // ─────────────────────────────────────────────
        private void HideAllEmbeddedViews()
        {
            homePanel.Visible = false;
            if (dashboardView != null && !dashboardView.IsDisposed) dashboardView.Visible = false;
            foreach (var view in embeddedViews.Values)
                if (!view.IsDisposed) view.Visible = false;
        }

        private void ShowHome()
        {
            HideAllEmbeddedViews();
            homePanel.Visible = true;

            Button home;
            if (navButtons.TryGetValue("Home", out home)) SetActiveButton(home);
        }

        private void ShowDashboard()
        {
            try
            {
                if (dashboardView == null || dashboardView.IsDisposed)
                {
                    // Host the form as a child control instead of opening a separate window.
                    dashboardView = new DashboardForm
                    {
                        TopLevel = false,
                        FormBorderStyle = FormBorderStyle.None,
                        Dock = DockStyle.Fill
                    };
                    contentPanel.Controls.Add(dashboardView);
                }
                else
                {
                    dashboardView.RefreshData();
                }

                HideAllEmbeddedViews();
                dashboardView.Visible = true;
                dashboardView.BringToFront();
            }
            catch (Exception ex) { ShowError("Dashboard", ex); }
        }

        /// <summary>
        /// Generic replacement for the old "Opener" dialog pattern: builds the form once
        /// (via <paramref name="factory"/>), docks it inside the content area, and simply
        /// shows/hides it on repeat visits instead of recreating it every time.
        /// </summary>
        private void ShowEmbedded(string key, Func<Form> factory)
        {
            Form view;
            if (!embeddedViews.TryGetValue(key, out view) || view.IsDisposed)
            {
                view = factory();
                view.TopLevel = false;
                view.FormBorderStyle = FormBorderStyle.None;
                view.Dock = DockStyle.Fill;

                var embeddable = view as IEmbeddableView;
                if (embeddable != null)
                    embeddable.RequestClose += ShowHome;

                contentPanel.Controls.Add(view);
                embeddedViews[key] = view;
            }
            else
            {
                var embeddable = view as IEmbeddableView;
                if (embeddable != null) embeddable.RefreshView();
            }

            HideAllEmbeddedViews();
            view.Visible = true;
            view.BringToFront();
        }

        // ─────────────────────────────────────────────
        //  Dynamic (data-driven) layout — the sidebar nav list and the home
        //  screen's module cards are generated from CreateModules(), so they
        //  stay in code rather than the designer surface.
        // ─────────────────────────────────────────────
        private static Icon CreateAppIcon()
        {
            using (var bmp = new Bitmap(32, 32))
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (var path = Theme.RoundedRect(new Rectangle(0, 0, 31, 31), 7))
                using (var br = new SolidBrush(ColorAccent))
                    g.FillPath(br, path);

                using (var f = new Font("Segoe UI", 15f, FontStyle.Bold))
                    TextRenderer.DrawText(g, "S", f, new Rectangle(0, 0, 32, 32), ColorSidebar,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

                IntPtr hIcon = bmp.GetHicon();
                try
                {
                    using (var temp = Icon.FromHandle(hIcon))
                        return (Icon)temp.Clone();
                }
                finally
                {
                    DestroyIcon(hIcon);
                }
            }
        }

        /// <summary>Hides the sidebar on narrow windows; the menu button in the header brings it back.</summary>
        private void ApplyResponsiveLayout()
        {
            if (sidebarPanel == null || WindowState == FormWindowState.Minimized) return;

            bool narrow = ClientSize.Width < NarrowBreakpoint;
            if (narrow != wasNarrow)
            {
                wasNarrow = narrow;
                sidebarPanel.Visible = !narrow;
            }
        }

        private void PopulateSidebarNav(List<ModuleItem> modules)
        {
            string group = null;
            foreach (var m in modules)
            {
                if (m.Group != group)
                {
                    navPanel.Controls.Add(MakeSectionLabel(m.Group));
                    group = m.Group;
                }
                navPanel.Controls.Add(MakeNavButton(m));
            }
        }

        private void NavPanel_Resize(object sender, EventArgs e)
        {
            // Keep items full-width when a scrollbar appears on short windows.
            foreach (Control c in navPanel.Controls)
                c.Width = navPanel.ClientSize.Width;
        }

        private void SidebarBrandPanel_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(ColorSidebarHover))
                e.Graphics.DrawLine(pen, 0, sidebarBrandPanel.Height - 1, sidebarBrandPanel.Width, sidebarBrandPanel.Height - 1);
        }

        private void HeaderPanel_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(ColorLine))
                e.Graphics.DrawLine(pen, 0, headerPanel.Height - 1, headerPanel.Width, headerPanel.Height - 1);
        }

        private void BtnMenu_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(ColorText, 2f))
                for (int i = 0; i < 3; i++)
                    e.Graphics.DrawLine(pen, 11, 13 + i * 7, 29, 13 + i * 7);
        }

        private void BtnMenu_Click(object sender, EventArgs e)
        {
            sidebarPanel.Visible = !sidebarPanel.Visible;
        }

        private void AvatarPanel_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var br = new SolidBrush(ColorSidebar))
                e.Graphics.FillEllipse(br, 0, 0, 39, 39);
            using (var f = new Font("Segoe UI Semibold", 11f))
                TextRenderer.DrawText(e.Graphics, avatarInitial, f, new Rectangle(0, 0, 40, 40), ColorAccent,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private void HeaderPanel_Resize(object sender, EventArgs e)
        {
            LayoutHeader();
        }

        private void LayoutHeader()
        {
            if (headerPanel == null || userPanel == null || lblDBStatus == null) return;

            int w = headerPanel.Width;

            // User block: avatar only on narrow windows
            bool compactUser = w < 620;
            lblUserName.Visible = !compactUser;
            lblUserRole.Visible = !compactUser;
            userPanel.Width = compactUser ? 40 : 190;
            userPanel.Location = new Point(w - userPanel.Width - 20, (headerPanel.Height - userPanel.Height) / 2);

            int right = userPanel.Left - 20;

            // DB status only when there is room
            bool showDb = w >= 800;
            lblDBStatus.Visible = showDb;
            if (showDb)
            {
                lblDBStatus.Location = new Point(right - lblDBStatus.Width, (headerPanel.Height - lblDBStatus.Height) / 2);
                right = lblDBStatus.Left - 20;
            }

            // Welcome text takes the remaining space and ellipsizes
            int textWidth = Math.Max(60, right - lblWelcome.Left);
            lblWelcome.Width = textWidth;
            lblDateTime.Width = textWidth;
            lblDateTime.Visible = w >= 480;
        }

        private void PopulateHomeCards(List<ModuleItem> modules)
        {
            var groups = new List<string>();
            foreach (var m in modules)
                if (m.InGrid && !groups.Contains(m.Group)) groups.Add(m.Group);

            // Docked-top controls stack in reverse add order, so build from the last group upwards.
            for (int g = groups.Count - 1; g >= 0; g--)
            {
                var grid = new CardGrid { CardHeight = 84, MinCardWidth = 240, MaxColumns = 4 };
                foreach (var m in modules)
                {
                    if (!m.InGrid || m.Group != groups[g]) continue;
                    var item = m;
                    var card = new ModuleCard(item.Title, item.Subtitle, item.Icon);
                    card.Click += (s, e) => Launch(item);
                    grid.Controls.Add(card);
                }
                homePanel.Controls.Add(grid);
                homePanel.Controls.Add(MakeGroupHeading(groups[g]));
            }
        }

        private static Label MakeGroupHeading(string text)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 44,
                Font = new Font("Segoe UI Semibold", 10.5f),
                ForeColor = ColorMuted,
                TextAlign = ContentAlignment.BottomLeft,
                Padding = new Padding(2, 0, 0, 8),
                BackColor = ColorBg
            };
        }

        private Button MakeNavButton(ModuleItem m)
        {
            var btn = new Button
            {
                Text = "",                 // drawn manually below so we can add an icon glyph
                Tag = m.Title,
                Size = new Size(240, 36),
                Margin = new Padding(0),
                Padding = new Padding(0),
                TextAlign = ContentAlignment.MiddleLeft,
                FlatStyle = FlatStyle.Flat,
                BackColor = ColorSidebar,
                ForeColor = ColorSidebarText,
                Font = NavFont,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = ColorSidebarHover;
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(51, 65, 85);

            btn.MouseEnter += (s, e) => { if (btn != activeButton) { btn.ForeColor = Color.White; btn.Invalidate(); } };
            btn.MouseLeave += (s, e) => { if (btn != activeButton) { btn.ForeColor = ColorSidebarText; btn.Invalidate(); } };

            btn.Paint += (s, e) =>
            {
                var g = e.Graphics;

                if (btn == activeButton)
                {
                    using (var br = new SolidBrush(ColorAccent))
                        g.FillRectangle(br, 0, 6, 3, btn.Height - 12);
                }

                Color fg = (btn == activeButton) ? ColorAccent : btn.ForeColor;
                Font textFont = (btn == activeButton) ? NavFontActive : NavFont;

                using (var iconFont = new Font(IconFontFamily, 13f))
                    TextRenderer.DrawText(g, m.Icon, iconFont, new Rectangle(20, 0, 24, btn.Height), fg,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

                TextRenderer.DrawText(g, m.Title, textFont, new Rectangle(48, 0, btn.Width - 56, btn.Height), fg,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            };
            btn.Click += (s, e) => Launch(m);

            navButtons[m.Title] = btn;
            return btn;
        }

        private void SetActiveButton(Button btn)
        {
            if (activeButton != null)
            {
                var old = activeButton;
                activeButton = null;
                old.BackColor = ColorSidebar;
                old.ForeColor = ColorSidebarText;
                old.Invalidate();
            }

            activeButton = btn;
            btn.BackColor = ColorSidebarHover;
            btn.ForeColor = ColorAccent;
            btn.Invalidate();
        }

        private static Label MakeSectionLabel(string text)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI Semibold", 8.5f),
                ForeColor = Color.FromArgb(100, 116, 139),
                AutoSize = false,
                Size = new Size(240, 34),
                Margin = new Padding(0),
                Padding = new Padding(24, 8, 0, 0),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };
        }

        /// <summary>Clean white module card with an icon badge and a gold accent that lights up on hover.</summary>
        private sealed class ModuleCard : Control
        {
            private static readonly Font TitleFont = new Font("Segoe UI Semibold", 11f);
            private static readonly Font SubFont = new Font("Segoe UI", 9f);
            private static readonly Font IconFont = new Font(IconFontFamily, 17f);

            private readonly string title;
            private readonly string subtitle;
            private readonly string icon;
            private bool hover;

            public ModuleCard(string title, string subtitle, string icon)
            {
                this.title = title;
                this.subtitle = subtitle;
                this.icon = icon;
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                         ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
                Size = new Size(260, 84);
                BackColor = ColorBg;
                Cursor = Cursors.Hand;
            }

            protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hover = true; Invalidate(); }
            protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hover = false; Invalidate(); }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (var path = Theme.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 10))
                {
                    using (var br = new SolidBrush(hover ? Color.FromArgb(255, 251, 235) : Color.White))
                        g.FillPath(br, path);
                    using (var pen = new Pen(hover ? ColorAccent : ColorLine))
                        g.DrawPath(pen, path);
                }

                var badgeRect = new Rectangle(18, 20, 40, 40);
                using (var badgePath = Theme.RoundedRect(badgeRect, 8))
                using (var br = new SolidBrush(hover ? ColorAccent : Color.FromArgb(241, 245, 249)))
                    g.FillPath(br, badgePath);
                TextRenderer.DrawText(g, icon, IconFont, badgeRect, hover ? Color.White : ColorSidebar,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

                var flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                            TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;
                TextRenderer.DrawText(g, title, TitleFont, new Rectangle(70, 20, Width - 86, 26), ColorText, flags);
                TextRenderer.DrawText(g, subtitle, SubFont, new Rectangle(70, 46, Width - 86, 20), ColorMuted, flags);
            }
        }

        // ─────────────────────────────────────────────
        //  Header info, clock, DB status
        // ─────────────────────────────────────────────
        private void UpdateUserInfo()
        {
            string name = string.IsNullOrEmpty(Session.CurrentUserName) ? "Guest" : Session.CurrentUserName;
            string role = string.IsNullOrEmpty(Session.CurrentRole) ? "Unknown" : Session.CurrentRole;

            lblWelcome.Text = "Welcome back, " + name;
            lblUserName.Text = name;
            lblUserRole.Text = role;

            if (role == "Admin") lblUserRole.ForeColor = Color.FromArgb(202, 138, 4);
            else if (role == "Manager") lblUserRole.ForeColor = Color.FromArgb(59, 130, 246);
            else lblUserRole.ForeColor = ColorMuted;

            avatarInitial = name.Substring(0, 1).ToUpper();
            avatarPanel.Invalidate();
        }

        private void ClockTimer_Tick(object sender, EventArgs e)
        {
            UpdateClock();
        }

        private void UpdateClock()
        {
            if (lblDateTime != null && !IsDisposed)
                lblDateTime.Text = DateTime.Now.ToString("dddd, MMMM dd yyyy  |  hh:mm:ss tt");
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            ApplyResponsiveLayout();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            ApplyResponsiveLayout();
            LayoutHeader();
            UpdateClock();
            clockTimer.Start();

            Button home;
            if (navButtons.TryGetValue("Home", out home)) SetActiveButton(home);

            TestDatabaseConnection();
        }

        private void TestDatabaseConnection()
        {
            try
            {
                M1 obj = new M1();
                obj.M1Connection();
                obj.CloseConnection();
                lblDBStatus.Text = "\u25CF Connected";
                lblDBStatus.ForeColor = Color.FromArgb(22, 163, 74);
            }
            catch
            {
                lblDBStatus.Text = "\u25CF Disconnected";
                lblDBStatus.ForeColor = Color.FromArgb(220, 38, 38);
            }
            LayoutHeader();
        }

        // ─────────────────────────────────────────────
        //  Session actions
        // ─────────────────────────────────────────────
        private void BtnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(this, "Are you sure you want to log out?", "Confirm Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            Session.CurrentUserID = "";
            Session.CurrentUserName = "";
            Session.CurrentRole = "";

            // LoginForm shows this form as a dialog; Retry tells it to show the sign-in screen again.
            DialogResult = DialogResult.Retry;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "Are you sure you want to exit?", "Confirm Exit",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DialogResult = DialogResult.Cancel;
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (clockTimer != null)
                clockTimer.Stop();
        }

        private void ShowError(string module, Exception ex)
        {
            MessageBox.Show(this, $"Error opening {module}: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
