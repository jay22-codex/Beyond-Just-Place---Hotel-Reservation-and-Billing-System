using System;
using System.Data;
using System.Windows.Forms;
using BusinessLogic;
using Model;

namespace UI
{
    public sealed partial class GuestMaintenanceForm : Form
    {
        private readonly HotelEnhancementService service = new HotelEnhancementService();
        private readonly ReservationDetailsService details = new ReservationDetailsService();
        private int selectedId;

        public GuestMaintenanceForm()
        {
            InitializeComponent();
            UiPolish.Apply(this);
            grid.SelectionChanged += (s, e) => LoadSelection();
            btnSearch.Click += (s, e) => TryAction(RefreshGrid);
            btnRefresh.Click += (s, e) => { search.Clear(); TryAction(RefreshGrid); };
            btnNew.Click += (s, e) => ClearEditor();
            btnSave.Click += (s, e) => TryAction(() =>
            {
                Guest guest = new Guest
                {
                    GuestId = selectedId,
                    GuestName = name.Text,
                    ContactNumber = contact.Text,
                    Email = email.Text,
                    HomeAddress = address.Text,
                    IdType = idType.Text,
                    IdNumber = idNumber.Text
                };
                details.SaveGuest(guest);
                RefreshGrid();
                MessageBox.Show("Guest record saved.", "Guest Maintenance", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
            btnToggle.Click += (s, e) => TryAction(() =>
            {
                if (selectedId <= 0)
                    throw new InvalidOperationException("Select a guest first.");
                DataRowView row = grid.CurrentRow == null ? null : grid.CurrentRow.DataBoundItem as DataRowView;
                if (row == null)
                    throw new InvalidOperationException("Select a record.");
                bool isActive = Convert.ToBoolean(row["IsActive"]);
                string action = isActive ? "Deactivate" : "Activate";
                if (MessageBox.Show(action + " " + row["GuestName"] + "?\n\n" +
                    (isActive ? "The guest will disappear from Front Desk operational lists, " +
                                "but their information and completed bookings remain in SQL."
                              : "The guest will be visible to Front Desk again."),
                    action + " Guest", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
                service.SetGuestActive(selectedId, !isActive, CurrentUserSession.Username);
                RefreshGrid();
                ClearEditor();
            });
            btnDemo.Click += (s, e) =>
            {
                if (MessageBox.Show("Create 50 clearly marked DEMO records for testing?\nThese are NOT real guests.",
                    "School Demo Records", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
                TryAction(() =>
                {
                    int n = service.CreateDemoGuestsForSchool();
                    RefreshGrid();
                    MessageBox.Show(n + " demo records created.", "Demo Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                });
            };
            btnClose.Click += (s, e) => Close();
            Shown += (s, e) => TryAction(RefreshGrid);
            ClearEditor();
        }

        private void ClearEditor()
        {selectedId=0;name.Clear();contact.Clear();email.Clear();address.Clear();idNumber.Clear();idType.SelectedIndex=-1;idVerified.Text="Not verified - Front Desk only";
            btnToggle.Text="Deactivate / Activate";grid.ClearSelection();}
        private void RefreshGrid()
        {
            grid.DataSource=service.GetGuests(search.Text,true);
            if(grid.Columns.Contains("GuestId"))grid.Columns["GuestId"].Visible=false;
            if(grid.Columns.Contains("HomeAddress"))grid.Columns["HomeAddress"].Visible=false;
            if(grid.Columns.Contains("IdNumber"))grid.Columns["IdNumber"].Visible=false;
            if(grid.Columns.Contains("CreatedAt"))grid.Columns["CreatedAt"].Visible=false;
            grid.ClearSelection();
        }
        private void LoadSelection()
        {
            if(grid.SelectedRows.Count==0 || grid.CurrentRow==null)return;
            DataRowView r=grid.CurrentRow.DataBoundItem as DataRowView;
            if(r==null)return;
            selectedId=Convert.ToInt32(r["GuestId"]);
            name.Text=Convert.ToString(r["GuestName"]);
            contact.Text=Convert.ToString(r["ContactNumber"]);
            email.Text=Convert.ToString(r["Email"]);
            address.Text=Convert.ToString(r["HomeAddress"]);
            idType.SelectedItem=Convert.ToString(r["IdType"]);
            idNumber.Text=Convert.ToString(r["IdNumber"]);
            idVerified.Text=Convert.ToBoolean(r["IdVerified"]) ? "Verified by Front Desk" : "Awaiting Front Desk verification";
            btnToggle.Text=Convert.ToBoolean(r["IsActive"]) ? "Deactivate Selected" : "Activate Selected";
        }
        private void TryAction(Action action)
        {try{action();}catch(Exception ex){MessageBox.Show(ex.Message,"Guest Maintenance",MessageBoxButtons.OK,MessageBoxIcon.Error);}}
    }
}
