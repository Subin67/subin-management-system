// LoginForm.cs
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace OOAD
{
    public partial class LoginForm : Form
    {
        private const string AppName = "Subin Management System";
        private const int LoginHeight = 370;
        private const int RegisterHeight = 568;
        private const int CardMinWidth = 280;
        private const int CardMaxWidth = 400;
        private const int CardMargin = 24;
        private const int WideBreakpoint = 860;

        private static readonly Color Navy = Color.FromArgb(15, 23, 42);
        private static readonly Color NavyHover = Color.FromArgb(30, 41, 59);
        private static readonly Color Gold = Color.FromArgb(234, 179, 8);
        private static readonly Color Muted = Color.FromArgb(100, 116, 139);
        private static readonly Color Line = Color.FromArgb(226, 232, 240);
        private static readonly Color Danger = Color.FromArgb(220, 38, 38);

        [DllImport("user32.dll")]
        private static extern bool DestroyIcon(IntPtr handle);

        private readonly string connStr =
            ConfigurationManager.ConnectionStrings["OOADConnection"]?.ConnectionString
            ?? @"Server=localhost\SQLEXPRESS;Database=M1DB2026;Integrated Security=True;";

        // Convenience references into the LoginInput controls declared in the designer.
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtRegFullName;
        private TextBox txtRegUsername;
        private TextBox txtRegPassword;
        private TextBox txtRegConfirm;
        private RadioButton[] roleButtons;

        private bool busy;
        private bool layingOut;

        public LoginForm()
        {
            InitializeComponent();

            Icon = CreateAppIcon();
            lblFooter.Text = "\u00A9 " + DateTime.Now.Year + " " + AppName;

            txtUsername = pnlUsernameInput.Box;
            txtPassword = pnlPasswordInput.Box;
            txtRegFullName = pnlFullNameInput.Box;
            txtRegUsername = pnlRegUsernameInput.Box;
            txtRegPassword = pnlRegPasswordInput.Box;
            txtRegConfirm = pnlRegConfirmInput.Box;
            roleButtons = new[] { rbRoleStaff, rbRoleManager, rbRoleAdmin };

            pnlLogin.Resize += (s, e) => StretchChildren(pnlLogin);
            pnlRegister.Resize += (s, e) => StretchChildren(pnlRegister);
            brandPanel.Resize += (s, e) => LayoutBrandBody();
            pnlRight.ClientSizeChanged += (s, e) => LayoutCard();
        }

        // ─────────────────────────────────────────────
        //  Window / app icon (matches MainForm)
        // ─────────────────────────────────────────────
        /// <summary>Draws the gold "S" monogram onto a 32×32 bitmap and converts it to a window icon.
        /// Keeps the app self-contained — no .ico resource to manage.</summary>
        private static Icon CreateAppIcon()
        {
            using (var bmp = new Bitmap(32, 32))
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (var path = Theme.RoundedRect(new Rectangle(0, 0, 31, 31), 7))
                using (var br = new SolidBrush(Gold))
                    g.FillPath(br, path);

                using (var f = new Font("Segoe UI", 15f, FontStyle.Bold))
                    TextRenderer.DrawText(g, "S", f, new Rectangle(0, 0, 32, 32), Navy,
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

        private void LoginForm_Load(object sender, EventArgs e)
        {
            ApplyResponsiveLayout();
            LayoutCard();
            txtUsername.Focus();
        }

        private void LoginForm_Resize(object sender, EventArgs e)
        {
            ApplyResponsiveLayout();
        }

        // ─────────────────────────────────────────────
        //  Responsive layout
        // ─────────────────────────────────────────────
        private void ApplyResponsiveLayout()
        {
            if (brandPanel == null || WindowState == FormWindowState.Minimized) return;

            bool wide = ClientSize.Width >= WideBreakpoint;
            brandPanel.Visible = wide;
            topBar.Visible = !wide;

            if (wide)
                brandPanel.Width = Math.Max(320, Math.Min(480, (int)(ClientSize.Width * 0.4)));

            LayoutBrandBody();
        }

        private void LayoutBrandBody()
        {
            if (brandBody == null) return;

            bool tall = brandPanel.Height >= 520;
            brandFeatures.Visible = tall;
            brandBody.Height = tall ? 360 : 250;
            brandBody.Width = Math.Max(200, brandPanel.Width - 96);

            foreach (Control c in brandBody.Controls)
                if ((c.Tag as string) == "stretch") c.Width = brandBody.Width;

            int y = (brandPanel.ClientSize.Height - 56 - brandBody.Height) / 2;
            brandBody.Location = new Point(48, Math.Max(24, y));
        }

        private void LayoutCard()
        {
            if (pnlCard == null || layingOut) return;
            layingOut = true;
            try
            {
                int avail = pnlRight.ClientSize.Width - 2 * CardMargin;
                int w = Math.Max(CardMinWidth, Math.Min(CardMaxWidth, avail));
                int h = pnlRegister.Visible ? RegisterHeight : LoginHeight;
                pnlCard.Size = new Size(w, h);

                pnlRight.AutoScrollMinSize = new Size(w + 2 * CardMargin, h + 2 * CardMargin);

                Size area = pnlRight.ClientSize;
                int x = Math.Max(CardMargin, (area.Width - w) / 2);
                int y = Math.Max(CardMargin, (area.Height - h) / 2);
                Point off = pnlRight.AutoScrollPosition;
                pnlCard.Location = new Point(x + off.X, y + off.Y);
            }
            finally { layingOut = false; }
        }

        private void StretchChildren(Panel pnl)
        {
            foreach (Control c in pnl.Controls)
                if (!(c is RadioButton)) c.Width = pnl.ClientSize.Width;

            if (pnl == pnlRegister) LayoutRoleButtons();
        }

        private void LayoutRoleButtons()
        {
            if (roleButtons == null) return;
            const int gap = 8;
            int w = Math.Max(60, (pnlRegister.ClientSize.Width - 2 * gap) / 3);
            for (int i = 0; i < roleButtons.Length; i++)
                roleButtons[i].SetBounds(i * (w + gap), roleButtons[i].Top, w, 40);
        }

        private string SelectedRole()
        {
            foreach (var rb in roleButtons)
                if (rb.Checked) return (string)rb.Tag;
            return "Staff";
        }

        private void RoleButton_CheckedChanged(object sender, EventArgs e)
        {
            var b = (RadioButton)sender;
            b.ForeColor = b.Checked ? Color.White : Muted;
        }

        private void ShowPanel(bool register)
        {
            pnlRegister.Visible = register;
            pnlLogin.Visible = !register;
            Text = register ? AppName + " - Create account" : AppName;
            AcceptButton = register ? btnRegister : btnLogin;

            pnlRight.AutoScrollPosition = new Point(0, 0);
            LayoutCard();

            if (register) txtRegFullName.Focus(); else txtUsername.Focus();
        }

        private void ClearRegistrationFields()
        {
            txtRegFullName.Clear();
            txtRegUsername.Clear();
            txtRegPassword.Clear();
            txtRegConfirm.Clear();
            roleButtons[0].Checked = true;
            lblRegError.Text = "";
        }

        private void LnkCreateAccount_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ShowPanel(true);
        }

        private void LnkSignIn_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ShowPanel(false);
        }

        // ─────────────────────────────────────────────
        //  Actions
        // ─────────────────────────────────────────────
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (busy) return;

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (username == "")
            {
                lblError.Text = "Enter your username.";
                txtUsername.Focus();
                return;
            }

            if (password == "")
            {
                lblError.Text = "Enter your password.";
                txtPassword.Focus();
                return;
            }

            busy = true;
            btnLogin.Text = "Signing in...";
            lblError.Text = "";

            try
            {
                DataTable dt = AuthenticateUser(username, password);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    Session.CurrentUserID = row["UserID"].ToString();
                    Session.CurrentUserName = row["FullName"].ToString();
                    Session.CurrentRole = row["Role"].ToString();

                    WriteLoginAudit(true, username);

                    Hide();
                    DialogResult result;
                    using (var mainForm = new MainForm())
                        result = mainForm.ShowDialog();

                    if (result == DialogResult.Retry)
                    {
                        txtUsername.Clear();
                        txtPassword.Clear();
                        ShowPanel(false);
                        Show();
                    }
                    else
                    {
                        Close();
                    }
                }
                else
                {
                    lblError.Text = "Incorrect username or password.";
                    WriteLoginAudit(false, username);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Visible) Show();
                lblError.Text = "Can't reach the database. Try again.";
                MessageBox.Show(this, "Error: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                busy = false;
                if (!IsDisposed) btnLogin.Text = "Sign in";
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            if (busy) return;

            string fullName = txtRegFullName.Text.Trim();
            string username = txtRegUsername.Text.Trim();
            string password = txtRegPassword.Text.Trim();
            string confirmPassword = txtRegConfirm.Text.Trim();
            string role = SelectedRole();

            if (fullName == "")
            {
                lblRegError.Text = "Enter your full name.";
                txtRegFullName.Focus();
                return;
            }
            if (username == "")
            {
                lblRegError.Text = "Choose a username.";
                txtRegUsername.Focus();
                return;
            }
            if (password == "")
            {
                lblRegError.Text = "Enter a password.";
                txtRegPassword.Focus();
                return;
            }
            if (password.Length < 4)
            {
                lblRegError.Text = "Password must be at least 4 characters.";
                txtRegPassword.Focus();
                return;
            }
            if (confirmPassword == "")
            {
                lblRegError.Text = "Confirm your password.";
                txtRegConfirm.Focus();
                return;
            }
            if (password != confirmPassword)
            {
                lblRegError.Text = "Passwords don't match.";
                txtRegConfirm.Focus();
                return;
            }

            busy = true;
            btnRegister.Text = "Creating account...";
            lblRegError.Text = "";

            try
            {
                if (UsernameExists(username))
                {
                    lblRegError.Text = "That username is already taken.";
                    txtRegUsername.Focus();
                    return;
                }

                string newUserID = GenerateUserID();

                string sql = @"
                    INSERT INTO tbUsers (UserID, Username, Password, FullName, Role, IsActive, CreatedAt)
                    VALUES (@userID, @username, @password, @fullName, @role, 1, @createdAt)";

                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@userID", newUserID);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.Parameters.AddWithValue("@fullName", fullName);
                    cmd.Parameters.AddWithValue("@role", role);
                    cmd.Parameters.AddWithValue("@createdAt", DateTime.Now);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show(this,
                    $"Account created.\n\nUser ID: {newUserID}\nUsername: {username}\nRole: {role}",
                    "Account created", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearRegistrationFields();
                ShowPanel(false);
                txtUsername.Text = username;
                txtPassword.Focus();
            }
            catch (Exception ex)
            {
                lblRegError.Text = "Couldn't create the account. Try again.";
                MessageBox.Show(this, "Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                busy = false;
                btnRegister.Text = "Create account";
            }
        }

        // ─────────────────────────────────────────────
        //  Data access
        // ─────────────────────────────────────────────
        private DataTable AuthenticateUser(string username, string password)
        {
            string sql = "SELECT UserID, FullName, Role FROM tbUsers WHERE Username = @username AND Password = @password AND IsActive = 1";
            using (var con = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, con))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);
                DataTable dt = new DataTable();
                con.Open();
                da.Fill(dt);
                return dt;
            }
        }

        private bool UsernameExists(string username)
        {
            string sql = "SELECT COUNT(*) FROM tbUsers WHERE Username = @username";
            using (var con = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@username", username);
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private string GenerateUserID()
        {
            string sql = "SELECT MAX(CAST(SUBSTRING(UserID, 2, 10) AS INT)) FROM tbUsers WHERE ISNUMERIC(SUBSTRING(UserID, 2, 10)) = 1";
            using (var con = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, con))
            {
                con.Open();
                object result = cmd.ExecuteScalar();
                if (result == null || result == DBNull.Value) return "U001";
                int num = Convert.ToInt32(result);
                return $"U{(num + 1):D3}";
            }
        }

        private void WriteLoginAudit(bool success, string username)
        {
            try
            {
                string sql = "INSERT INTO tbLoginAudit (LoginTime, Username, Success) VALUES (@time, @username, @success)";
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@time", DateTime.Now);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@success", success);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }
    }

    public static class UserSession
    {
        public static string CurrentUserID { get; set; }
        public static string CurrentUserName { get; set; }
        public static string CurrentRole { get; set; }
    }
}
