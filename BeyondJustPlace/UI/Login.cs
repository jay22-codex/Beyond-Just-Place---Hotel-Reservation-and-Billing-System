
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Security.Principal;
using System.Windows.Forms;
using BusinessLogic.Repository;

namespace UI
{
    public partial class Login : Form
    {
        // The Designer controls and labels define the UI; at runtime only geometry
        // scales to fit smaller screens. No duplicate navigation controls are created.
        private readonly bool launchedFromGuestPortal;
        private readonly Dictionary<Control, Rectangle> baseBounds =
            new Dictionary<Control, Rectangle>();
        private readonly Dictionary<Control, Font> baseFonts =
            new Dictionary<Control, Font>();

        // The parameterless constructor remains for the WinForms Designer.
        public Login() : this(false) { }

        public Login(bool launchedFromGuestPortal)
        {
            this.launchedFromGuestPortal = launchedFromGuestPortal;
            InitializeComponent();

            txtPassword.UseSystemPasswordChar = true;
            chkShowPassword.CheckedChanged += (s,e)=>txtPassword.UseSystemPasswordChar=!chkShowPassword.Checked;
            try
            {
                this.Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                pictureLogo.Image=this.Icon.ToBitmap();
            }
            catch { }

            foreach (Control control in Controls)
            {
                baseBounds[control] = control.Bounds;
                baseFonts[control] = control.Font;
            }
            Resize += (s, e) => ApplyResponsiveLayout();
            ApplyResponsiveLayout();
        }

        private void ApplyResponsiveLayout()
        {
            if (ClientSize.Width < 1 || ClientSize.Height < 1) return;

            float sx = ClientSize.Width / 1920f;
            float sy = ClientSize.Height / 1040f;
            float textScale = Math.Min(sx, sy);

            SuspendLayout();
            try
            {
                foreach (Control control in Controls)
                {
                    Rectangle original = baseBounds[control];
                    control.SetBounds(
                        (int)Math.Round(original.X * sx),
                        (int)Math.Round(original.Y * sy),
                        Math.Max(12, (int)Math.Round(original.Width * sx)),
                        Math.Max(12, (int)Math.Round(original.Height * sy)));

                    Font originalFont = baseFonts[control];
                    if (originalFont != null)
                    {
                        float newSize = Math.Max(8f, originalFont.Size * textScale);
                        if (Math.Abs(control.Font.Size - newSize) > 0.25f)
                            control.Font = new Font(originalFont.FontFamily, newSize,
                                originalFont.Style, originalFont.Unit);
                    }
                }
            }
            finally { ResumeLayout(true); }
        }

        private void btnBrowseGuestRooms_Click(object sender, EventArgs e)
        {
            if (launchedFromGuestPortal)
            {
                // Guest catalogue remains the running application's main form.
                // Its FormClosed handler restores the existing window.
                Close();
                return;
            }

            // Designer/legacy standalone access: allow browsing without exiting.
            using (GuestRoomAvailabilityForm booking = new GuestRoomAvailabilityForm())
                booking.ShowDialog(this);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show(
                    "Please enter your username and password.","Login Validation");
                return;
            }

            try
            {
                btnLogin.Enabled = false;

                UserRepository repository = new UserRepository();
                string role = repository.Login(username, password);

                role = (role ?? "")
                    .Replace(" ", "")
                    .Trim();

                Form dashboard;

                if (string.IsNullOrEmpty(role) && new BusinessLogic.AccountSecurityService().NeedsInitialSetup())
                {
                    WindowsPrincipal principal = new WindowsPrincipal(WindowsIdentity.GetCurrent());
                    if (!principal.IsInRole(WindowsBuiltInRole.Administrator))
                    {
                        MessageBox.Show("Staff accounts require authorized first-time setup. " +
                            "Ask the hotel administrator to run the application with Windows administrator privileges.",
                            "Staff login not configured",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                        return;
                    }
                    DialogResult configured = MessageBox.Show(
                        "Staff accounts have not been activated on this new installation. " +
                        "An authorized manager must configure secure credentials once. Open staff setup now?",
                        "First-time staff account activation", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (configured == DialogResult.Yes)
                    {
                        using (InitialSecuritySetupForm setup = new InitialSecuritySetupForm())
                            setup.ShowDialog(this);
                    }
                    return;
                }

                if (role.Equals("Admin",
                    StringComparison.OrdinalIgnoreCase))
                {
                    dashboard = new AdminDashboard();
                }
                else if (role.Equals("FrontDesk",
                    StringComparison.OrdinalIgnoreCase))
                {
                    dashboard = new FrontDeskDashboard();
                }
                else
                {
                    MessageBox.Show(
                        "Invalid username, password, or inactive account.","Login Denied");
                    return;
                }

                CurrentUserSession.Username = username;
                CurrentUserSession.Role = role;

                dashboard.FormClosed += Dashboard_FormClosed;

                dashboard.Show();
                Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to log in:\n" + ex.Message,
                    "Login Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }

        private void Dashboard_FormClosed(
            object sender,
            FormClosedEventArgs e)
        {
            CurrentUserSession.Clear();

            if (launchedFromGuestPortal)
            {
                // Closing staff login triggers the guest portal's FormClosed handler,
                // which reveals the original catalogue instead of exiting the app.
                Close();
                return;
            }

            txtUsername.Clear();
            txtPassword.Clear();

            Show();
            Activate();
            txtUsername.Focus();
        }
    }
}
