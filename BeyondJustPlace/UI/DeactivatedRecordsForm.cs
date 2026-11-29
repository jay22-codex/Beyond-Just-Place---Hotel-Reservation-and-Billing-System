using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BusinessLogic;

namespace UI
{
    public partial class DeactivatedRecordsForm : Form
    {
        private readonly HotelEnhancementService records = new HotelEnhancementService();

        public DeactivatedRecordsForm()
        {
            InitializeComponent();
            UiPolish.Apply(this);
            Shown += (s, e) =>
            {
                if (!CurrentUserSession.RequireAdmin(this)) { Close(); return; }
                PositionButtons();
                RefreshRecords();
            };
            bottom.Resize += (s, e) => PositionButtons();
            tabs.SelectedIndexChanged += (s, e) => { UpdateSelectedDetails(); UpdateButtonLabel(); };
            dgvGuests.SelectionChanged += (s, e) => UpdateSelectedDetails();
            txtSearch.TextChanged += (s, e) => LoadGuests();
            btnRefresh.Click += (s, e) => RefreshRecords();
            btnActivate.Click += (s, e) => ActivateSelected();
            btnClose.Click += (s, e) => Close();
            UpdateButtonLabel();
        }

        private void PositionButtons()
        {
            int width = bottom.ClientSize.Width;
            btnClose.Left = width - btnClose.Width - 18;
            btnRefresh.Left = btnClose.Left - btnRefresh.Width - 10;
            btnActivate.Left = btnRefresh.Left - btnActivate.Width - 10;
        }

        private void RefreshRecords()
        {
            if (!CurrentUserSession.RequireAdmin(this)) return;
            try
            {
                LoadGuests();
                dgvUsers.DataSource = records.GetDeactivatedUsers();
                dgvRooms.DataSource = records.GetDeactivatedRooms();
                StyleGrid(dgvUsers);
                StyleGrid(dgvRooms);
                UpdateButtonLabel();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void LoadGuests()
        {
            if (DesignMode) return;
            try
            {
                dgvGuests.DataSource = records.GetDeactivatedGuests(txtSearch.Text);
                StyleGrid(dgvGuests);
                UpdateSelectedDetails();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private static void StyleGrid(DataGridView grid)
        {
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 245, 252);
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(76, 61, 135);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ClearSelection();
        }

        private void UpdateButtonLabel()
        {
            btnActivate.Text = tabs.SelectedTab == tabGuests ? "Activate Guest" :
                tabs.SelectedTab == tabAccounts ? "Activate Account" : "Activate Room";
            lblSearch.Visible = txtSearch.Visible = tabs.SelectedTab == tabGuests;
        }

        private static DataRowView CurrentRecord(DataGridView grid)
        {
            return grid.SelectedRows.Count > 0 && grid.CurrentRow != null
                ? grid.CurrentRow.DataBoundItem as DataRowView : null;
        }

        private void UpdateSelectedDetails()
        {
            DataRowView r = CurrentRecord(dgvGuests);
            if (r == null)
            {
                txtGuestDetails.Text = "Select a deactivated guest to view all saved details.";
                return;
            }
            txtGuestDetails.Text =
                "Guest ID: " + r["GuestId"] + "     Full Name: " + r["GuestName"] +
                "     Contact: " + r["ContactNumber"] + Environment.NewLine +
                "Email: " + r["Email"] + "     Address: " + r["HomeAddress"] + Environment.NewLine +
                "ID Type: " + r["IdType"] + "     ID Number: " + r["IdNumber"] +
                "     ID Verified: " + (Convert.ToBoolean(r["IdVerified"]) ? "Yes" : "No") + Environment.NewLine +
                "Created: " + (r["CreatedAt"] == DBNull.Value
                    ? "Not recorded (older record)"
                    : Convert.ToDateTime(r["CreatedAt"]).ToString("MMM dd, yyyy h:mm tt")) +
                "     Reservations: " + r["BookingCount"] + Environment.NewLine +
                "Last Deactivated: " + r["DeactivatedAt"] + "     By: " + r["DeactivatedBy"] +
                "     Status: INACTIVE";
        }

        private void ActivateSelected()
        {
            if (!CurrentUserSession.RequireAdmin(this)) return;
            DataGridView grid = tabs.SelectedTab == tabGuests ? dgvGuests :
                tabs.SelectedTab == tabAccounts ? dgvUsers : dgvRooms;
            DataRowView row = CurrentRecord(grid);
            if (row == null)
            {
                MessageBox.Show("Select one deactivated record first.", "Activate Record",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            bool guest = tabs.SelectedTab == tabGuests;
            bool user = tabs.SelectedTab == tabAccounts;
            int id = Convert.ToInt32(row[guest ? "GuestId" : user ? "UserId" : "RoomId"]);
            string name = Convert.ToString(row[guest ? "GuestName" : user ? "Username" : "RoomNumber"]);
            if (MessageBox.Show("Reactivate " + name + "? This record will become available again.",
                    "Confirm Reactivation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                if (guest) records.SetGuestActive(id, true, CurrentUserSession.Username);
                else if (user) records.SetUserActive(id, true, CurrentUserSession.Username);
                else records.SetRoomActive(id, true, CurrentUserSession.Username);
                RefreshRecords();
                MessageBox.Show(name + " has been reactivated and saved in the local database.",
                    "Record Activated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show(ex.Message, "Deactivated Records", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
