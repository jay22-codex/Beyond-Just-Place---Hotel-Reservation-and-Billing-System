using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class DeactivatedRecordsForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel heading;
        private Label lblTitle;
        private Label lblHint;
        private TabControl tabs;
        private TabPage tabGuests;
        private TabPage tabAccounts;
        private TabPage tabRooms;
        private DataGridView dgvGuests;
        private DataGridView dgvUsers;
        private DataGridView dgvRooms;
        private TextBox txtGuestDetails;
        private Panel bottom;
        private Button btnActivate;
        private Button btnRefresh;
        private Button btnClose;
        private TextBox txtSearch;
        private Label lblSearch;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.heading = new Panel();
            this.lblTitle = new Label();
            this.lblHint = new Label();
            this.tabs = new TabControl();
            this.tabGuests = new TabPage();
            this.tabAccounts = new TabPage();
            this.tabRooms = new TabPage();
            this.dgvGuests = new DataGridView();
            this.dgvUsers = new DataGridView();
            this.dgvRooms = new DataGridView();
            this.txtGuestDetails = new TextBox();
            this.bottom = new Panel();
            this.btnActivate = new Button();
            this.btnRefresh = new Button();
            this.btnClose = new Button();
            this.txtSearch = new TextBox();
            this.lblSearch = new Label();
            this.SuspendLayout();

            this.heading.Dock = DockStyle.Top;
            this.heading.Height = 105;
            this.heading.BackColor = Color.FromArgb(76, 61, 135);
            this.heading.Name = "heading";

            this.lblTitle.Text = "DEACTIVATED ACCOUNTS / GUEST RECORDS";
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Location = new Point(22, 13);
            this.lblTitle.Size = new Size(850, 43);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Font = new Font("Arial", 18F, FontStyle.Bold);
            this.lblTitle.TextAlign = ContentAlignment.MiddleLeft;

            this.lblHint.Text = "Admin only  |  Records remain saved in LocalDB  |  Select a record to restore it";
            this.lblHint.Name = "lblHint";
            this.lblHint.Location = new Point(23, 59);
            this.lblHint.Size = new Size(1000, 30);
            this.lblHint.ForeColor = Color.White;
            this.lblHint.Font = new Font("Arial", 10F);
            this.heading.Controls.Add(this.lblTitle);
            this.heading.Controls.Add(this.lblHint);

            this.bottom.Dock = DockStyle.Bottom;
            this.bottom.Height = 81;
            this.bottom.Name = "bottom";
            this.bottom.BackColor = Color.FromArgb(236, 233, 249);

            this.lblSearch.Text = "Search deactivated guest:";
            this.lblSearch.Location = new Point(17, 27);
            this.lblSearch.Size = new Size(192, 24);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.txtSearch.Location = new Point(205, 23);
            this.txtSearch.Size = new Size(270, 28);
            this.txtSearch.Name = "txtSearch";

            this.btnActivate.Text = "Activate Selected";
            this.btnActivate.Name = "btnActivate";
            this.btnActivate.Location = new Point(523, 18);
            this.btnActivate.Size = new Size(202, 43);
            this.btnActivate.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnActivate.BackColor = Color.FromArgb(128, 128, 255);
            this.btnActivate.UseVisualStyleBackColor = false;

            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Location = new Point(737, 18);
            this.btnRefresh.Size = new Size(123, 43);
            this.btnRefresh.BackColor = Color.Gainsboro;
            this.btnRefresh.UseVisualStyleBackColor = false;

            this.btnClose.Text = "Close";
            this.btnClose.Name = "btnClose";
            this.btnClose.Location = new Point(872, 18);
            this.btnClose.Size = new Size(123, 43);
            this.btnClose.BackColor = Color.Gainsboro;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnActivate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            this.bottom.Controls.Add(this.lblSearch);
            this.bottom.Controls.Add(this.txtSearch);
            this.bottom.Controls.Add(this.btnActivate);
            this.bottom.Controls.Add(this.btnRefresh);
            this.bottom.Controls.Add(this.btnClose);

            this.tabs.Dock = DockStyle.Fill;
            this.tabs.Name = "tabs";
            this.tabs.Font = new Font("Arial", 11F, FontStyle.Bold);
            this.tabs.Padding = new Point(14, 8);
            this.tabs.TabPages.Add(this.tabGuests);
            this.tabs.TabPages.Add(this.tabAccounts);
            this.tabs.TabPages.Add(this.tabRooms);
            this.tabGuests.Name = "tabGuests";
            this.tabGuests.Text = "Deactivated Guests (full information)";
            this.tabGuests.BackColor = Color.White;
            this.tabAccounts.Name = "tabAccounts";
            this.tabAccounts.Text = "Deactivated User Accounts";
            this.tabAccounts.BackColor = Color.White;
            this.tabRooms.Name = "tabRooms";
            this.tabRooms.Text = "Deactivated Rooms";
            this.tabRooms.BackColor = Color.White;

            this.dgvGuests.Name = "dgvGuests";
            this.dgvGuests.Dock = DockStyle.Fill;
            this.dgvGuests.BackgroundColor = Color.White;
            this.dgvGuests.ReadOnly = true;
            this.dgvGuests.AllowUserToAddRows = false;
            this.dgvGuests.AllowUserToDeleteRows = false;
            this.dgvGuests.MultiSelect = false;
            this.dgvGuests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvGuests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.dgvGuests.RowHeadersVisible = false;
            this.dgvGuests.ColumnHeadersHeight = 40;
            this.dgvGuests.RowTemplate.Height = 30;

            this.txtGuestDetails.Name = "txtGuestDetails";
            this.txtGuestDetails.Dock = DockStyle.Bottom;
            this.txtGuestDetails.Height = 170;
            this.txtGuestDetails.Multiline = true;
            this.txtGuestDetails.ScrollBars = ScrollBars.Vertical;
            this.txtGuestDetails.ReadOnly = true;
            this.txtGuestDetails.BackColor = Color.FromArgb(246, 245, 252);
            this.txtGuestDetails.Font = new Font("Arial", 10.5F);
            this.txtGuestDetails.Text = "Select a deactivated guest to see the complete saved record.";
            this.tabGuests.Controls.Add(this.dgvGuests);
            this.tabGuests.Controls.Add(this.txtGuestDetails);

            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.Dock = DockStyle.Fill;
            this.dgvUsers.BackgroundColor = Color.White;
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AllowUserToDeleteRows = false;
            this.dgvUsers.MultiSelect = false;
            this.dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsers.RowHeadersVisible = false;
            this.dgvUsers.ColumnHeadersHeight = 40;
            this.dgvUsers.RowTemplate.Height = 30;
            this.tabAccounts.Controls.Add(this.dgvUsers);

            this.dgvRooms.Name = "dgvRooms";
            this.dgvRooms.Dock = DockStyle.Fill;
            this.dgvRooms.BackgroundColor = Color.White;
            this.dgvRooms.ReadOnly = true;
            this.dgvRooms.AllowUserToAddRows = false;
            this.dgvRooms.AllowUserToDeleteRows = false;
            this.dgvRooms.MultiSelect = false;
            this.dgvRooms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvRooms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.dgvRooms.RowHeadersVisible = false;
            this.dgvRooms.ColumnHeadersHeight = 40;
            this.dgvRooms.RowTemplate.Height = 30;
            this.tabRooms.Controls.Add(this.dgvRooms);

            this.BackColor = Color.FromArgb(241, 239, 249);
            this.Font = new Font("Arial", 10F);
            this.ClientSize = new Size(1300, 790);
            this.MinimumSize = new Size(970, 620);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Beyond Just Place - Deactivated Records";
            this.Name = "DeactivatedRecordsForm";
            this.Controls.Add(this.tabs);
            this.Controls.Add(this.bottom);
            this.Controls.Add(this.heading);
            this.ResumeLayout(false);
        }
    }
}
