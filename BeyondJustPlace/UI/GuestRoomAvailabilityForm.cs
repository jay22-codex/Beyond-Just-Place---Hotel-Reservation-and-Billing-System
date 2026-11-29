using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic;

namespace UI
{
    public partial class GuestRoomAvailabilityForm : Form
    {
        private readonly ReservationDetailsService reservations = new ReservationDetailsService();
        private readonly HotelEnhancementService hotel = new HotelEnhancementService();
        private readonly Dictionary<string, List<AvailableRoomInfo>> available =
            new Dictionary<string, List<AvailableRoomInfo>>(StringComparer.OrdinalIgnoreCase);
        private readonly List<AvailableRoomInfo> chosen = new List<AvailableRoomInfo>();
        private readonly List<Panel> cards = new List<Panel>();
        private readonly Dictionary<Panel, RoomCardLayout> cardLayouts = new Dictionary<Panel, RoomCardLayout>();
        private readonly List<RoomOption> matchingOptions = new List<RoomOption>();
        private bool settingFilterOptions;
        private Login staffLoginWindow;

        private sealed class RoomCardLayout
        {
            public PictureBox Photo;
            public Label Title, Specs, Description, Amenities, Price, Status, Ribbon;
            public Button Details, Add;
        }

        private sealed class RoomOption
        {
            public string Type;
            public DataRow Definition;
            public List<AvailableRoomInfo> AvailableRooms;
        }
        private bool searchValid;
        private bool loaded;
        private bool searching;
        private string lastCapacityWarning = "";
        private readonly Timer availabilityDebounce = new Timer { Interval = 350 };

        public GuestRoomAvailabilityForm()
        {
            InitializeComponent();
            // At design time, show the real layout without querying LocalDB or clearing preview panels.
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            dtpArrival.Value = DateTime.Today;
            dtpDeparture.Value = DateTime.Today.AddDays(1);
            dtpArrivalTime.Value = DateTime.Today.AddHours(14);
            dtpDepartureTime.Value = DateTime.Today.AddHours(12);
            // For arrivals after 2 PM, start one hour ahead. If it crosses midnight,
            // advance the date too so the suggested arrival is never in the past.
            if (DateTime.Now >= DateTime.Today.AddHours(14))
            {
                DateTime nextArrival = DateTime.Now.AddHours(1);
                dtpArrival.Value = nextArrival.Date;
                dtpArrivalTime.Value = nextArrival;
                if (dtpDeparture.Value.Date <= nextArrival.Date)
                    dtpDeparture.Value = nextArrival.Date.AddDays(1);
            }
            // The guest catalogue is the application's main form.
            // Staff access must never close it or the WinForms message loop ends.
            btnClose.Click += StaffLogin_Click;
            btnGuestAccount.Click += GuestAccount_Click;
            cmbFilterRoomType.Items.Add("All room types");
            cmbFilterRoomType.SelectedIndex = 0;
            cmbFilterAmenity.Items.Add("All amenities");
            cmbFilterAmenity.SelectedIndex = 0;
            cmbSort.Items.AddRange(new object[] { "Recommended", "Price: low to high", "Price: high to low", "Most beds", "Largest room" });
            cmbSort.SelectedIndex = 0;
            cmbFilterRoomType.SelectedIndexChanged += FiltersChanged;
            cmbFilterAmenity.SelectedIndexChanged += FiltersChanged;
            cmbSort.SelectedIndexChanged += FiltersChanged;
            numMinBeds.ValueChanged += FiltersChanged;
            numMaxRate.ValueChanged += FiltersChanged;
            btnResetFilters.Click += (s, e) => ResetFilters();
            filterPanel.Resize += (s, e) => LayoutFilters();
            searchPanel.Resize += (s, e) => LayoutSearchPanel();
            UpdateGuestAccountButton();
            btnSearch.Click += (s, e) => CheckAvailability(true);
            availabilityDebounce.Tick += (s, e) =>
            {
                availabilityDebounce.Stop();
                if (!IsDisposed && loaded) CheckAvailability(true);
            };
            FormClosed += (s, e) => availabilityDebounce.Dispose();
            btnContinue.Click += Continue_Click;
            dtpArrival.ValueChanged += InputsChanged;
            dtpDeparture.ValueChanged += InputsChanged;
            dtpArrivalTime.ValueChanged += InputsChanged;
            dtpDepartureTime.ValueChanged += InputsChanged;
            numAdults.ValueChanged += InputsChanged;
            numChildren.ValueChanged += InputsChanged;
            numRooms.ValueChanged += InputsChanged;
            availableList.Resize += (s, e) => ResizeCards();
            selectedList.Resize += (s, e) => ResizeSelectedRows();
            mainSplit.SizeChanged += (s, e) => AdjustSplit();
            header.Resize += (s, e) =>
            {
                btnClose.Left = header.ClientSize.Width - btnClose.Width - 35;
                btnGuestAccount.Left = btnClose.Left - btnGuestAccount.Width - 15;
            };
            Shown += (s, e) => { if (!loaded) { loaded = true; AdjustSplit(); CheckAvailability(false); } };
            LayoutSearchPanel();
            LayoutFilters();
            UpdateSelected();
        }

        private void AdjustSplit()
        {
            if (mainSplit.Width < 940) return;
            int desired = mainSplit.Width - Math.Max(360, (int)(mainSplit.Width * 0.30));
            desired = Math.Max(570, Math.Min(mainSplit.Width - 340, desired));
            if (desired != mainSplit.SplitterDistance)
            {
                try { mainSplit.SplitterDistance = desired; }
                catch (InvalidOperationException) { }
            }
            ResizeCards();
        }

        private DateTime ArrivalAt { get { return dtpArrival.Value.Date.Add(dtpArrivalTime.Value.TimeOfDay); } }
        private DateTime DepartureAt { get { return dtpDeparture.Value.Date.Add(dtpDepartureTime.Value.TimeOfDay); } }

        private void InputsChanged(object sender, EventArgs e)
        {
            if (!loaded) return;
            searchValid = false;
            chosen.Clear();
            available.Clear();
            matchingOptions.Clear();
            availableList.Controls.Clear();
            cards.Clear();
            cardLayouts.Clear();
            lblResults.Text = "Checking rooms for " +
                ((int)numAdults.Value + (int)numChildren.Value) + " guest(s)...";
            UpdateSelected();
            availabilityDebounce.Stop();
            availabilityDebounce.Start();
        }

        private void CheckAvailability(bool showWarning)
        {
            if (searching || IsDisposed) return;
            if (ArrivalAt < DateTime.Now || DepartureAt <= ArrivalAt)
            {
                searchValid = false;
                chosen.Clear();
                available.Clear();
                matchingOptions.Clear();
                availableList.Controls.Clear();
                cards.Clear();
                cardLayouts.Clear();
                lblResults.Text = "Choose valid dates and times for your stay.";
                ShowEmpty("Check-in cannot be in the past; check-out must be later, even for same-day stays.");
                UpdateSelected();
                return;
            }
            searching = true;
            try
            {
                btnSearch.Enabled = false;
                Cursor = Cursors.WaitCursor;
                chosen.Clear();
                available.Clear();
                cards.Clear();
                cardLayouts.Clear();
                matchingOptions.Clear();
                availableList.Controls.Clear();

                int guests = (int)numAdults.Value + (int)numChildren.Value;
                int requestedRooms = (int)numRooms.Value;
                DataTable types = hotel.GetRoomTypes(false);
                Dictionary<string, DataRow> definitions = new Dictionary<string, DataRow>(StringComparer.OrdinalIgnoreCase);
                List<AvailableRoomInfo> allRooms = new List<AvailableRoomInfo>();
                foreach (DataRow row in types.Rows)
                {
                    string type = Convert.ToString(row["TypeName"]);
                    List<AvailableRoomInfo> rooms = reservations.GetAvailableRooms(
                        ArrivalAt, DepartureAt, type)
                        .Where(r => r.RoomCapacity.GetValueOrDefault() > 0).ToList();
                    available[type] = rooms;
                    definitions[type] = row;
                    allRooms.AddRange(rooms);
                }

                // The largest N available rooms give an upper bound on capacity.
                // This supports bookings containing a mixture of room types.
                int maxCapacity = allRooms.OrderByDescending(r => r.RoomCapacity.GetValueOrDefault())
                    .Take(requestedRooms).Sum(r => r.RoomCapacity.GetValueOrDefault());
                bool enoughRooms = allRooms.Count >= requestedRooms;
                bool canFit = enoughRooms && maxCapacity >= guests;

                if (canFit)
                {
                    foreach (DataRow row in types.Rows)
                    {
                        string type = Convert.ToString(row["TypeName"]);
                        List<AvailableRoomInfo> candidates;
                        if (!available.TryGetValue(type, out candidates) || candidates.Count == 0)
                            continue;
                        // Show a room type only if at least one of its available rooms can
                        // be combined with the remaining requested rooms to fit the group.
                        bool fitsInCombination = candidates.Any(candidate =>
                            candidate.RoomCapacity.GetValueOrDefault() +
                            allRooms.Where(r => r.RoomId != candidate.RoomId)
                                .OrderByDescending(r => r.RoomCapacity.GetValueOrDefault())
                                .Take(requestedRooms - 1)
                                .Sum(r => r.RoomCapacity.GetValueOrDefault()) >= guests);
                        if (fitsInCombination)
                            matchingOptions.Add(new RoomOption { Type=type,Definition=row,AvailableRooms=candidates });
                    }
                }
                PopulateFilterOptions(types);
                RenderFilteredCards();
                searchValid = canFit;
                if (types.Rows.Count == 0)
                    { availableList.Controls.Clear(); ShowEmpty("No active room types have been set up by Admin."); }
                else if (!canFit)
                    { availableList.Controls.Clear(); ShowEmpty("No available room combination can fit " + guests +
                        " guest(s) in " + requestedRooms + " room(s) on those dates. " +
                        "Please increase Rooms wanted or choose different dates."); }
                else if (cards.Count == 0)
                    { availableList.Controls.Clear(); ShowEmpty("No rooms match your filters. Change a filter or your dates."); }
                UpdateSelected();
                ResizeCards();
                if (!canFit && showWarning)
                {
                    string signature = dtpArrival.Value.Date.ToString("yyyyMMdd") + "-" +
                        dtpDeparture.Value.Date.ToString("yyyyMMdd") + ":" + guests + ":" + requestedRooms;
                    if (signature != lastCapacityWarning)
                    {
                        lastCapacityWarning = signature;
                        string explanation = !enoughRooms
                            ? "Only " + allRooms.Count + " room(s) are free for the selected dates."
                            : "The largest " + requestedRooms + " room(s) only fit " +
                                maxCapacity + " guest(s), but your group has " + guests + ".";
                        MessageBox.Show(this,
                            "No available rooms can accommodate your group.\r\n\r\n" +
                            explanation +
                            "\r\n\r\nIncrease Rooms wanted or change the dates.",
                            "Guest capacity warning",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                }
                else if (canFit)
                    lastCapacityWarning = "";
            }
            catch (Exception ex)
            {
                searchValid = false;
                availableList.Controls.Clear();
                cards.Clear();
                cardLayouts.Clear();
                ShowEmpty("Room availability could not be loaded. Check LocalDB and try again.");
                MessageBox.Show(this, ex.Message, "Room availability error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                searching = false;
                btnSearch.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void StaffLogin_Click(object sender, EventArgs e)
        {
            if (staffLoginWindow != null && !staffLoginWindow.IsDisposed)
            {
                staffLoginWindow.Activate();
                return;
            }

            try
            {
                // Keep this main form alive (hidden) while staff login/dashboard runs.
                // The login form will close on staff logout, returning to browsing.
                Login login = new Login(true);
                staffLoginWindow = login;
                login.FormClosed += StaffLogin_FormClosed;
                Hide();
                login.Show();
                login.Activate();
            }
            catch (Exception ex)
            {
                if (staffLoginWindow != null)
                {
                    staffLoginWindow.FormClosed -= StaffLogin_FormClosed;
                    staffLoginWindow.Dispose();
                    staffLoginWindow = null;
                }
                Show();
                Activate();
                MessageBox.Show(this, "Unable to open the staff login:\n" + ex.Message,
                    "Staff login error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StaffLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            Login closed = sender as Login;
            if (closed != null) closed.FormClosed -= StaffLogin_FormClosed;
            staffLoginWindow = null;

            if (IsDisposed || Disposing) return;
            Show();
            Activate();
            // Staff can update room inventory: reload it upon returning to guests.
            if (loaded) CheckAvailability(false);
        }

        private void GuestAccount_Click(object sender, EventArgs e)
        {
            if (GuestCustomerSession.IsSignedIn)
            {
                ContextMenuStrip menu = new ContextMenuStrip();
                menu.Items.Add("Signed in as " + GuestCustomerSession.Current.Email).Enabled = false;
                menu.Items.Add("Sign out", null, (s, args) =>
                {
                    GuestCustomerSession.SignOut();
                    UpdateGuestAccountButton();
                });
                menu.Show(btnGuestAccount, new Point(0, btnGuestAccount.Height));
                return;
            }
            using (GuestAccountForm login = new GuestAccountForm())
                login.ShowDialog(this);
            UpdateGuestAccountButton();
        }

        private bool EnsureGuestAccount()
        {
            if (!GuestCustomerSession.IsSignedIn)
            {
                MessageBox.Show(this, "Please sign in or create a guest account to continue your reservation.",
                    "Guest account required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                using (GuestAccountForm login = new GuestAccountForm())
                    if (login.ShowDialog(this) != DialogResult.OK) return false;
            }
            try
            {
                CustomerAccountProfile current = new CustomerAccountService()
                    .GetActiveAccount(GuestCustomerSession.Current.CustomerAccountId);
                if (current == null)
                {
                    GuestCustomerSession.SignOut();
                    MessageBox.Show(this, "This guest account is no longer active. Please sign in again.");
                    UpdateGuestAccountButton();
                    return false;
                }
                GuestCustomerSession.SignIn(current);
                UpdateGuestAccountButton();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Guest login check", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void UpdateGuestAccountButton()
        {
            btnGuestAccount.Text = GuestCustomerSession.IsSignedIn
                ? "Hi, " + GuestCustomerSession.Current.FullName.Split(' ')[0] + "  ▾"
                : "Log in / Sign up";
            if (btnContinue != null) UpdateSelectedButtonLabel();
        }

        private void UpdateSelectedButtonLabel()
        {
            btnContinue.Text = GuestCustomerSession.IsSignedIn
                ? "Continue to booking details  →" : "Log in & continue  →";
        }

        private void FiltersChanged(object sender, EventArgs e)
        {
            if (!settingFilterOptions && loaded) RenderFilteredCards();
        }

        private void PopulateFilterOptions(DataTable roomTypes)
        {
            string currentType = Convert.ToString(cmbFilterRoomType.SelectedItem);
            string currentAmenity = Convert.ToString(cmbFilterAmenity.SelectedItem);
            settingFilterOptions = true;
            try
            {
                cmbFilterRoomType.Items.Clear();
                cmbFilterRoomType.Items.Add("All room types");
                foreach(DataRow row in roomTypes.Rows)
                    cmbFilterRoomType.Items.Add(Convert.ToString(row["TypeName"]));
                cmbFilterRoomType.SelectedItem = cmbFilterRoomType.Items.Contains(currentType)
                    ? currentType : "All room types";
                cmbFilterAmenity.Items.Clear();
                cmbFilterAmenity.Items.Add("All amenities");
                foreach(string amenity in roomTypes.AsEnumerable()
                    .SelectMany(row => SplitAmenities(Convert.ToString(row["Amenities"])))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(v => v))
                    cmbFilterAmenity.Items.Add(amenity);
                cmbFilterAmenity.SelectedItem = cmbFilterAmenity.Items.Contains(currentAmenity)
                    ? currentAmenity : "All amenities";
            }
            finally { settingFilterOptions = false; }
        }

        private static string[] SplitAmenities(string amenities)
        {
            return (amenities ?? "").Split(new[]{',',';'},StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim()).Where(x => x.Length > 0).ToArray();
        }

        private void ResetFilters()
        {
            settingFilterOptions = true;
            try
            {
                if (cmbFilterRoomType.Items.Count > 0) cmbFilterRoomType.SelectedIndex = 0;
                if (cmbFilterAmenity.Items.Count > 0) cmbFilterAmenity.SelectedIndex = 0;
                if (cmbSort.Items.Count > 0) cmbSort.SelectedIndex = 0;
                numMinBeds.Value = 0;
                numMaxRate.Value = 0;
            }
            finally { settingFilterOptions = false; }
            if (loaded) RenderFilteredCards();
        }

        private void LayoutSearchPanel()
        {
            if (searchPanel == null || searchPanel.IsDisposed) return;
            bool compact = searchPanel.ClientSize.Width < 1300;
            searchPanel.SuspendLayout();
            try
            {
                if (compact)
                {
                    searchPanel.Height = 219;
                    lblSearchTitle.SetBounds(26, 10, Math.Max(450, searchPanel.ClientSize.Width - 48), 37);
                    Label[] labels = { lblCheckIn, lblCheckOut, lblAdults, lblChildren, lblRoomsWanted };
                    Control[] fields = { dtpArrival, dtpDeparture, numAdults, numChildren, numRooms };
                    int[] x = { 26, 252, 477, 603, 731 };
                    int[] w = { 201, 201, 103, 103, 118 };
                    for (int i = 0; i < fields.Length; i++)
                    {
                        labels[i].SetBounds(x[i], 57, w[i], 23);
                        fields[i].SetBounds(x[i], 83, w[i], 33);
                    }
                    btnSearch.SetBounds(26, 143, Math.Min(280, searchPanel.ClientSize.Width - 52), 43);
                    lblArrivalTime.SetBounds(344, 128, 190, 22);
                    lblDepartureTime.SetBounds(566, 128, 190, 22);
                    dtpArrivalTime.SetBounds(344, 152, 190, 34);
                    dtpDepartureTime.SetBounds(566, 152, 190, 34);
                }
                else
                {
                    searchPanel.Height = 195;
                    lblSearchTitle.SetBounds(34, 9, 760, 37);
                    Label[] labels = { lblCheckIn, lblCheckOut, lblAdults, lblChildren, lblRoomsWanted };
                    Control[] fields = { dtpArrival, dtpDeparture, numAdults, numChildren, numRooms };
                    int[] x = { 34, 258, 482, 620, 758 };
                    int[] w = { 203, 203, 114, 114, 114 };
                    for (int i = 0; i < fields.Length; i++)
                    {
                        labels[i].SetBounds(x[i], 54, w[i], 24);
                        fields[i].SetBounds(x[i], 82, w[i], 35);
                    }
                    btnSearch.SetBounds(942, 80, 236, 43);
                    lblArrivalTime.SetBounds(34, 125, 203, 22);
                    lblDepartureTime.SetBounds(258, 125, 203, 22);
                    dtpArrivalTime.SetBounds(34, 148, 203, 34);
                    dtpDepartureTime.SetBounds(258, 148, 203, 34);
                }
            }
            finally { searchPanel.ResumeLayout(); }
        }

        private void LayoutFilters()
        {
            if (filterPanel == null || filterPanel.IsDisposed) return;
            bool compact = filterPanel.ClientSize.Width < 1050;
            filterPanel.SuspendLayout();
            try
            {
                lblFilterHeading.SetBounds(16, 7, 255, 26);
                if (compact)
                {
                    filterPanel.Height = 171;
                    lblFilterRoomType.SetBounds(16, 37, 190, 24);
                    lblFilterAmenity.SetBounds(219, 37, 190, 24);
                    lblFilterSort.SetBounds(422, 37, 190, 24);
                    cmbFilterRoomType.SetBounds(16, 61, 190, 31);
                    cmbFilterAmenity.SetBounds(219, 61, 190, 31);
                    cmbSort.SetBounds(422, 61, Math.Max(180, filterPanel.ClientSize.Width - 438), 31);
                    lblFilterBeds.SetBounds(16, 103, 120, 24);
                    numMinBeds.SetBounds(16, 128, 130, 30);
                    lblFilterRate.SetBounds(161, 103, 215, 24);
                    numMaxRate.SetBounds(161, 128, 195, 30);
                    btnResetFilters.SetBounds(Math.Max(382, filterPanel.ClientSize.Width - 154), 125, 136, 34);
                }
                else
                {
                    filterPanel.Height = 114;
                    int[] x = { 16, 196, 387, 580, 690 };
                    int[] w = { 169, 179, 181, 98, 188 };
                    Label[] labels = { lblFilterRoomType, lblFilterAmenity, lblFilterSort, lblFilterBeds, lblFilterRate };
                    Control[] fields = { cmbFilterRoomType, cmbFilterAmenity, cmbSort, numMinBeds, numMaxRate };
                    for (int i = 0; i < fields.Length; i++)
                    {
                        labels[i].SetBounds(x[i], 39, w[i], 24);
                        fields[i].SetBounds(x[i], 66, w[i], 31);
                    }
                    btnResetFilters.SetBounds(Math.Max(888, filterPanel.ClientSize.Width - 144), 64, 128, 33);
                }
            }
            finally { filterPanel.ResumeLayout(); }
        }

        private void RenderFilteredCards()
        {
            if (availableList == null) return;
            cards.Clear();
            cardLayouts.Clear();
            availableList.SuspendLayout();
            availableList.Controls.Clear();
            try
            {
                string roomFilter = Convert.ToString(cmbFilterRoomType.SelectedItem);
                string amenityFilter = Convert.ToString(cmbFilterAmenity.SelectedItem);
                decimal limit = numMaxRate.Value;
                IEnumerable<RoomOption> filtered = matchingOptions.Select(item => new RoomOption
                {
                    Type = item.Type,
                    Definition = item.Definition,
                    AvailableRooms = item.AvailableRooms
                        .Where(r => limit == 0 || r.RoomRate <= limit)
                        .OrderBy(r => r.RoomRate).ToList()
                }).Where(item => item.AvailableRooms.Count > 0 &&
                    (string.IsNullOrEmpty(roomFilter) || roomFilter == "All room types" ||
                     string.Equals(item.Type, roomFilter, StringComparison.OrdinalIgnoreCase)) &&
                    (string.IsNullOrEmpty(amenityFilter) || amenityFilter == "All amenities" ||
                     SplitAmenities(Convert.ToString(item.Definition["Amenities"]))
                        .Any(a => string.Equals(a, amenityFilter, StringComparison.OrdinalIgnoreCase))) &&
                    Convert.ToInt32(item.Definition["BedCount"]) >= (int)numMinBeds.Value);

                switch (Convert.ToString(cmbSort.SelectedItem))
                {
                    case "Price: low to high": filtered = filtered.OrderBy(i => i.AvailableRooms.Min(r => r.RoomRate)); break;
                    case "Price: high to low": filtered = filtered.OrderByDescending(i => i.AvailableRooms.Min(r => r.RoomRate)); break;
                    case "Most beds": filtered = filtered.OrderByDescending(i => Convert.ToInt32(i.Definition["BedCount"])); break;
                    case "Largest room": filtered = filtered.OrderByDescending(i => Convert.ToInt32(i.Definition["SizeSqm"])); break;
                }
                int count = 0;
                foreach (RoomOption option in filtered)
                {
                    AddRoomCard(option.Type, option.Definition, option.AvailableRooms);
                    count++;
                }
                lblResults.Text = count + (count == 1 ? " room option" : " room options") +
                    "  ·  " + Math.Max(1, (dtpDeparture.Value.Date - dtpArrival.Value.Date).Days) + " night(s)" +
                    "  ·  " + ((int)numAdults.Value + (int)numChildren.Value) + " guest(s)";
                if (count == 0)
                    ShowEmpty("No rooms match these filters. Try clearing a filter or choosing different dates.");
                ResizeCards();
            }
            finally { availableList.ResumeLayout(); }
        }

        private void ShowEmpty(string text)
        {
            if (availableList == null) return;
            Label label = GuestBookingLook.Label(text, 11);
            label.Size = new Size(Math.Max(520, availableList.ClientSize.Width - 40), 100);
            label.ForeColor = GuestBookingLook.Muted;
            label.Padding = new Padding(20);
            label.BackColor = Color.White;
            availableList.Controls.Add(label);
        }

        private void AddRoomCard(string type, DataRow row, List<AvailableRoomInfo> rooms)
        {
            if (rooms.Count == 0) return;
            Panel card = new Panel
            {
                Name = "roomCard_" + type.Replace(" ", ""),
                BackColor = Color.White,
                Size = new Size(850, 246),
                Margin = new Padding(0, 0, 9, 16),
                BorderStyle = BorderStyle.FixedSingle
            };
            RoomCardLayout ui = new RoomCardLayout();
            ui.Photo = new PictureBox
            {
                Name = "roomPhoto_" + type.Replace(" ", ""),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(243, 246, 249),
                Image = GuestBookingLook.Photo(type)
            };
            ui.Title = GuestBookingLook.Label(GuestBookingLook.RoomTitle(type), 15, true);
            int beds = Convert.ToInt32(row["BedCount"]);
            int capacity = Convert.ToInt32(row["Capacity"]);
            int sqm = Convert.ToInt32(row["SizeSqm"]);
            ui.Specs = GuestBookingLook.Label(
                beds + " bed(s)  •  Up to " + capacity + " guests  •  " + sqm + " m²", 9.5f);
            ui.Specs.ForeColor = GuestBookingLook.Muted;
            ui.Description = GuestBookingLook.Label(Convert.ToString(row["Description"]), 9.3f);
            ui.Description.ForeColor = GuestBookingLook.Muted;
            string amenities = Convert.ToString(row["Amenities"]);
            string[] shortAmenities = SplitAmenities(amenities);
            ui.Amenities = GuestBookingLook.Label(shortAmenities.Length == 0
                ? "Ask the hotel about included amenities"
                : "✓ " + string.Join("    ✓ ", shortAmenities.Take(4).ToArray()), 9.2f);
            ui.Amenities.ForeColor = Color.FromArgb(34, 112, 83);
            ui.Amenities.AutoEllipsis = true;
            if (shortAmenities.Length > 0)
            {
                ToolTip amenitiesTip = new ToolTip();
                amenitiesTip.SetToolTip(ui.Amenities, string.Join(" · ", shortAmenities));
                card.Disposed += (s, e) => amenitiesTip.Dispose();
            }
            decimal rate = rooms.Min(r => r.RoomRate);
            ui.Price = GuestBookingLook.Label(GuestBookingLook.Money(rate) + " / night", 14, true);
            ui.Price.ForeColor = GuestBookingLook.Navy;
            ui.Status = GuestBookingLook.Label(rooms.Count + " rooms available for your dates", 8.8f, true);
            ui.Status.ForeColor = Color.FromArgb(34, 132, 84);
            ui.Ribbon = GuestBookingLook.Label("AVAILABLE NOW", 8, true);
            ui.Ribbon.ForeColor = Color.FromArgb(24, 123, 79);
            ui.Ribbon.BackColor = Color.FromArgb(232, 248, 239);
            ui.Ribbon.TextAlign = ContentAlignment.MiddleCenter;
            ui.Add = GuestBookingLook.Button("Add to booking  +", true);
            ui.Add.Name = "btnAdd" + type.Replace(" ", "");
            ui.Add.Enabled = capacity > 0;
            ui.Add.Click += (s, e) => AddOne(type, rooms);
            ui.Details = GuestBookingLook.Button("Room details & amenities");
            ui.Details.Name = "btnDetails" + type.Replace(" ", "");
            ui.Details.Click += (s, e) =>
            {
                using (RoomInfoDialog dialog = new RoomInfoDialog(type, row, rooms))
                    dialog.ShowDialog(this);
            };
            card.Controls.AddRange(new Control[] { ui.Photo, ui.Title, ui.Specs,
                ui.Description, ui.Amenities, ui.Price, ui.Status, ui.Ribbon, ui.Details, ui.Add });
            ui.Ribbon.BringToFront();
            cards.Add(card);
            cardLayouts[card] = ui;
            availableList.Controls.Add(card);
        }

        private void ResizeCards()
        {
            if (availableList == null || availableList.IsDisposed) return;
            int width = Math.Max(605, availableList.ClientSize.Width - 23);
            bool compact = width < 825;
            foreach (Panel panel in cards)
            {
                RoomCardLayout ui = cardLayouts[panel];
                panel.SuspendLayout();
                panel.Width = width;
                if (!compact)
                {
                    panel.Height = 250;
                    ui.Photo.SetBounds(11, 11, 265, 226);
                    ui.Ribbon.SetBounds(17, 18, 123, 27);
                    int contentX = 294;
                    int contentWidth = width - contentX - 15;
                    ui.Title.SetBounds(contentX, 11, contentWidth, 33);
                    ui.Specs.SetBounds(contentX, 47, contentWidth, 24);
                    ui.Description.SetBounds(contentX, 78, contentWidth, 48);
                    ui.Amenities.SetBounds(contentX, 132, contentWidth, 31);
                    ui.Price.SetBounds(contentX, 168, Math.Max(175, contentWidth - 230), 29);
                    ui.Status.SetBounds(contentX, 199, Math.Max(175, contentWidth - 230), 27);
                    ui.Details.SetBounds(width - 227, 164, 210, 31);
                    ui.Add.SetBounds(width - 227, 202, 210, 39);
                }
                else
                {
                    panel.Height = 295;
                    ui.Photo.SetBounds(11, 11, 191, 195);
                    ui.Ribbon.SetBounds(17, 17, 122, 25);
                    int contentX = 217;
                    int contentWidth = width - contentX - 14;
                    ui.Title.SetBounds(contentX, 11, contentWidth, 34);
                    ui.Specs.SetBounds(contentX, 49, contentWidth, 27);
                    ui.Description.SetBounds(contentX, 82, contentWidth, 57);
                    ui.Amenities.SetBounds(contentX, 146, contentWidth, 32);
                    ui.Price.SetBounds(contentX, 183, contentWidth, 31);
                    ui.Status.SetBounds(14, 216, width - 29, 24);
                    int buttonWidth = (width - 41) / 2;
                    ui.Details.SetBounds(13, 246, buttonWidth, 39);
                    ui.Add.SetBounds(27 + buttonWidth, 246, buttonWidth, 39);
                }
                panel.ResumeLayout();
            }
        }

        private void AddOne(string type, List<AvailableRoomInfo> displayedRooms)
        {
            if (!searchValid) return;
            int target = (int)numRooms.Value;
            if (chosen.Count >= target)
            {
                MessageBox.Show("You requested " + target + " room(s). Remove a room or increase the Rooms wanted field.",
                    "Room limit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int slotsLeft = target - chosen.Count;
            int guestsUncovered = (int)numAdults.Value + (int)numChildren.Value -
                chosen.Sum(r => r.RoomCapacity.GetValueOrDefault());
            IEnumerable<AvailableRoomInfo> selectable = displayedRooms.Where(r =>
                !chosen.Any(c => c.RoomId == r.RoomId) && r.RoomCapacity.GetValueOrDefault() > 0);
            // If this is the final room, prefer one that can accommodate the remaining guests.
            AvailableRoomInfo room = slotsLeft == 1
                ? selectable.Where(r => r.RoomCapacity.GetValueOrDefault() >= guestsUncovered)
                    .OrderBy(r => r.RoomRate).FirstOrDefault() ?? selectable.FirstOrDefault()
                : selectable.FirstOrDefault();
            if (room == null)
            {
                MessageBox.Show("No additional " + type + " rooms are available for these dates.",
                    "Rooms unavailable", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            chosen.Add(room);
            UpdateSelected();
            if (chosen.Count == target && chosen.Sum(r => r.RoomCapacity.GetValueOrDefault()) <
                (int)numAdults.Value + (int)numChildren.Value)
            {
                MessageBox.Show("The selected rooms cannot accommodate everyone. " +
                    "Choose larger rooms or increase Rooms wanted, then check availability again.",
                    "Room capacity warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void UpdateSelected()
        {
            selectedList.SuspendLayout();
            selectedList.Controls.Clear();
            foreach (AvailableRoomInfo item in chosen)
            {
                Panel row = new Panel
                {
                    BackColor = GuestBookingLook.LightPurple,
                    Size = new Size(355, 85),
                    Margin = new Padding(0, 0, 0, 10)
                };
                Label title = GuestBookingLook.Label(item.RoomType + "  •  Room " + item.RoomNumber, 10.5f, true);
                title.SetBounds(9, 8, 295, 28);
                Label price = GuestBookingLook.Label(
                    GuestBookingLook.Money(item.RoomRate) + " / night   •   " +
                    item.RoomCapacity.GetValueOrDefault() + " guests", 9);
                price.SetBounds(9, 42, 290, 24);
                Button remove = GuestBookingLook.Button("×");
                remove.Size = new Size(33, 33);
                remove.Location = new Point(305, 8);
                remove.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                remove.Click += (s, e) => { chosen.Remove(item); UpdateSelected(); };
                row.Controls.AddRange(new Control[] { title, price, remove });
                selectedList.Controls.Add(row);
            }
            selectedList.ResumeLayout();
            ResizeSelectedRows();
            int request = (int)numRooms.Value;
            int guests = (int)numAdults.Value + (int)numChildren.Value;
            int capacity = chosen.Sum(r => r.RoomCapacity.GetValueOrDefault());
            lblSelectionStatus.Text = "Your booking  •  " + chosen.Count + " / " + request + " room(s)";
            int nights = Math.Max(1, (dtpDeparture.Value.Date - dtpArrival.Value.Date).Days);
            decimal amount = chosen.Sum(r => r.RoomRate) * nights;
            lblTotal.Text = "Room total: " + GuestBookingLook.Money(amount);
            lblCapacity.Text = chosen.Count == 0 ? "Choose available rooms on the left." :
                "Capacity: " + capacity + " guests  •  Your group: " + guests +
                (capacity < guests ? "  (not enough)" : "  (fits)");
            lblCapacity.ForeColor = capacity < guests && chosen.Count > 0
                ? Color.Firebrick : GuestBookingLook.Muted;
            btnContinue.Enabled = searchValid && chosen.Count == request && capacity >= guests;
            UpdateSelectedButtonLabel();
        }

        private void ResizeSelectedRows()
        {
            if (selectedList == null || selectedList.IsDisposed) return;
            foreach (Control c in selectedList.Controls)
                c.Width = Math.Max(315, selectedList.ClientSize.Width - 23);
        }

        private void Continue_Click(object sender, EventArgs e)
        {
            if (!btnContinue.Enabled) return;
            if (!EnsureGuestAccount()) return;
            GuestBookingSelection selection = new GuestBookingSelection
            {
                CheckIn = ArrivalAt,
                CheckOut = DepartureAt,
                Adults = (int)numAdults.Value,
                Children = (int)numChildren.Value,
                Rooms = chosen.ToList()
            };
            using (GuestBookingDetailsForm booking = new GuestBookingDetailsForm(selection))
            {
                if (booking.ShowDialog(this) == DialogResult.OK)
                {
                    // Originally this was shown as a modal child of Login, which
                    // closed after booking. As the startup form it must stay open.
                    if (Modal)
                    {
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                    else
                    {
                        // Refresh inventory and clear selected rooms after booking.
                        CheckAvailability(false);
                    }
                }
            }
        }
    }
}
