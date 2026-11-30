using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Windows.Forms;
using BusinessLogic;
using Model;

namespace UI
{
    public partial class WalkInCheckInForm : Form
    {
        private readonly ReservationDetailsService reservations = new ReservationDetailsService();
        private readonly HotelEnhancementService enhancements = new HotelEnhancementService();
        private readonly FrontDeskOperationsService checkin = new FrontDeskOperationsService();
        private readonly List<AvailableRoomInfo> availability = new List<AvailableRoomInfo>();
        private const string AllRoomTypes = "All room types";
        private readonly List<AvailableRoomInfo> allAvailable = new List<AvailableRoomInfo>();
        private readonly List<AvailableRoomInfo> filteredPool = new List<AvailableRoomInfo>();
        private readonly Timer availabilityDebounce = new Timer { Interval = 300 };
        private bool loaded;
        private bool searchValid;
        private string availabilityWarning = "";
        private bool loading;
        public WalkInCheckInForm()
        {
            InitializeComponent();
            // Layout handlers are outside InitializeComponent for Designer compatibility.
            bottom.Resize += (s, e) =>
            {
                btnCheckIn.Left = Math.Max(20, bottom.ClientSize.Width - btnCheckIn.Width - 32);
                btnClose.Left = Math.Max(20, btnCheckIn.Left - btnClose.Width - 16);
            };
            UiPolish.Apply(this);
            dtpIn.Value = DateTime.Today;
            dtpOut.Value = DateTime.Today.AddDays(1);
            cmbIdType.Items.AddRange(new object[]{"National ID","Passport","Driver's License","Student ID","Other"});
            cmbPayment.Items.AddRange(new object[]{"Cash","GCash","Card"});
            btnCheck.Click += (s,e) => LoadAvailable(true);
            btnRecommended.Click += (s,e) => SelectRecommendedRooms();
            btnRecommended.Enabled = false;
            btnCheckIn.Click += CheckInWalkIn;
            btnClose.Click += (s,e) => Close();
            dgvRooms.SelectionChanged += (s,e) => { if (!loading) UpdateSelectionSummary(); };
            dtpIn.ValueChanged += (s,e) => QueueAvailabilityRefresh();
            dtpOut.ValueChanged += (s,e) => QueueAvailabilityRefresh();
            cmbRoomType.SelectedIndexChanged += (s,e) => QueueAvailabilityRefresh();
            numAdults.ValueChanged += (s,e) => QueueAvailabilityRefresh();
            numChildren.ValueChanged += (s,e) => QueueAvailabilityRefresh();
            numRoomCount.ValueChanged += (s,e) => QueueAvailabilityRefresh();
            availabilityDebounce.Tick += (s,e) =>
            {
                availabilityDebounce.Stop();
                if (!IsDisposed && loaded) LoadAvailable(false);
            };
            Disposed += (s,e) => availabilityDebounce.Dispose();
            Shown += (s,e) =>
            {
                if (loaded) return;
                loaded = true;
                LoadAvailable(false);
            };
        }
        private DateTime ArrivalAt { get { return dtpIn.Value.Date.AddHours(14); } }
        private DateTime DepartureAt { get { return dtpOut.Value.Date.AddHours(12); } }

        private string ScheduleIssue(bool completingCheckIn)
        {
            DateTime now = DateTime.Now;
            if (ArrivalAt.Date != now.Date)
                return "Walk-in check-in is only for arrivals today. For a future stay, use Browse Rooms to make a reservation.";
            if (DepartureAt <= ArrivalAt || DepartureAt <= now)
                return "Check-out must be on a later date than check-in. Check-in is fixed at 2:00 PM and check-out at 12:00 PM.";
            if (completingCheckIn && ArrivalAt > now)
                return "Walk-in check-in starts at 2:00 PM. Please complete check-in at or after 2:00 PM today.";
            return "";
        }

        private bool ValidateSchedule(bool completingCheckIn)
        {
            string issue = ScheduleIssue(completingCheckIn);
            if (issue.Length == 0) return true;
            MessageBox.Show(this, issue, "Walk-In Schedule", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private int GuestCount { get { return (int)numAdults.Value + (int)numChildren.Value; } }
        private int RequestedRoomCount { get { return (int)numRoomCount.Value; } }

        private static int Capacity(AvailableRoomInfo room)
        {
            return room.RoomCapacity.GetValueOrDefault();
        }

        private static List<AvailableRoomInfo> LargestRooms(IEnumerable<AvailableRoomInfo> rooms, int count)
        {
            return rooms.OrderByDescending(Capacity).ThenBy(r => r.RoomRate)
                .ThenBy(r => r.RoomNumber).Take(Math.Max(0, count)).ToList();
        }

        private static bool CanFit(List<AvailableRoomInfo> rooms, int count, int guests)
        {
            return count > 0 && rooms.Count >= count && LargestRooms(rooms, count).Sum(Capacity) >= guests;
        }

        // Actual free rooms, not just the nominal capacity of a room type.
        private static int MinimumRooms(IEnumerable<AvailableRoomInfo> rooms, int guests)
        {
            int count = 0, capacity = 0;
            if (guests <= 0) return 0;
            foreach (AvailableRoomInfo room in rooms.OrderByDescending(Capacity))
            {
                if (Capacity(room) <= 0) continue;
                count++;
                capacity += Capacity(room);
                if (capacity >= guests) return count;
            }
            return -1;
        }

        private void QueueAvailabilityRefresh()
        {
            if (!loaded || loading || IsDisposed) return;
            availabilityDebounce.Stop();
            loading = true;
            try
            {
                searchValid = false;
                availabilityWarning = "";
                availability.Clear();
                allAvailable.Clear();
                filteredPool.Clear();
                dgvRooms.Rows.Clear();
                btnRecommended.Enabled = false;
                lblSelection.ForeColor = Color.FromArgb(48,45,83);
                lblSelection.Text = "Checking rooms for " + GuestCount + " guest(s) in " + RequestedRoomCount + " room(s)...";
            }
            finally { loading = false; }
            availabilityDebounce.Start();
        }

        private void LoadAvailable(bool showWarning)
        {
            if (loading || IsDisposed) return;
            availabilityDebounce.Stop();
            loading = true;
            try
            {
                searchValid = false;
                availabilityWarning = "";
                availability.Clear();
                allAvailable.Clear();
                filteredPool.Clear();
                dgvRooms.Rows.Clear();
                btnRecommended.Enabled = false;
                string issue = ScheduleIssue(false);
                if (issue.Length > 0)
                {
                    availabilityWarning = issue;
                }
                else
                {
                    btnCheck.Enabled = false;
                    Cursor = Cursors.WaitCursor;
                    int guests = GuestCount, count = RequestedRoomCount;
                    string selectedType = Convert.ToString(cmbRoomType.SelectedItem);
                    DataTable types = enhancements.GetRoomTypes(false);
                    List<string> activeTypes = new List<string>();
                    foreach (DataRow row in types.Rows)
                    {
                        string type = Convert.ToString(row["TypeName"]);
                        activeTypes.Add(type);
                        allAvailable.AddRange(reservations.GetAvailableRooms(ArrivalAt, DepartureAt, type)
                            .Where(room => Capacity(room) > 0));
                    }
                    if (!activeTypes.Contains(selectedType, StringComparer.OrdinalIgnoreCase)) selectedType = AllRoomTypes;

                    // A specific filter means all requested rooms must be of that type.
                    // All room types permits combinations of different types.
                    // Keep an unsuitable current filter visible so staff can see its warning.
                    cmbRoomType.BeginUpdate();
                    try
                    {
                        cmbRoomType.Items.Clear();
                        cmbRoomType.Items.Add(AllRoomTypes);
                        foreach (string type in activeTypes)
                        {
                            List<AvailableRoomInfo> typeRooms = allAvailable.Where(r =>
                                string.Equals(r.RoomType, type, StringComparison.OrdinalIgnoreCase)).ToList();
                            if (CanFit(typeRooms, count, guests) || string.Equals(type, selectedType, StringComparison.OrdinalIgnoreCase))
                                cmbRoomType.Items.Add(type);
                        }
                        int selectedIndex = cmbRoomType.FindStringExact(selectedType);
                        cmbRoomType.SelectedIndex = selectedIndex >= 0 ? selectedIndex : 0;
                    }
                    finally { cmbRoomType.EndUpdate(); }

                    selectedType = Convert.ToString(cmbRoomType.SelectedItem);
                    bool anyType = selectedType == AllRoomTypes;
                    filteredPool.AddRange(anyType ? allAvailable : allAvailable.Where(r =>
                        string.Equals(r.RoomType, selectedType, StringComparison.OrdinalIgnoreCase)));
                    searchValid = CanFit(filteredPool, count, guests);
                    if (!searchValid)
                    {
                        availabilityWarning = BuildCapacityWarning(filteredPool, count, guests, anyType);
                    }
                    else
                    {
                        // Only show rooms that could be part of a valid combination of the requested size.
                        availability.AddRange(filteredPool.Where(room => Capacity(room) +
                            LargestRooms(filteredPool.Where(other => other.RoomId != room.RoomId), count - 1)
                                .Sum(Capacity) >= guests)
                            .OrderBy(r => r.RoomType).ThenBy(r => r.RoomNumber));
                        foreach (AvailableRoomInfo room in availability)
                        {
                            int i = dgvRooms.Rows.Add(room.RoomNumber, room.RoomType, Capacity(room),
                                room.BedCount, room.RoomRate.ToString("N2"), room.Description);
                            dgvRooms.Rows[i].Tag = room;
                        }
                        dgvRooms.ClearSelection();
                        btnRecommended.Enabled = availability.Count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                searchValid = false;
                availability.Clear();
                allAvailable.Clear();
                filteredPool.Clear();
                dgvRooms.Rows.Clear();
                btnRecommended.Enabled = false;
                availabilityWarning = "Unable to load room availability: " + ex.Message;
            }
            finally
            {
                loading = false;
                Cursor = Cursors.Default;
                btnCheck.Enabled = true;
                UpdateSelectionSummary();
            }
            if (showWarning && !searchValid && availabilityWarning.Length > 0)
                MessageBox.Show(this, availabilityWarning, "Room availability warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private string BuildCapacityWarning(List<AvailableRoomInfo> pool, int count, int guests, bool anyType)
        {
            int maximum = LargestRooms(pool, count).Sum(Capacity);
            int minimum = MinimumRooms(pool, guests);
            string scope = anyType ? "available rooms" : cmbRoomType.Text + " rooms";
            string text = pool.Count < count
                ? "Only " + pool.Count + " " + scope + " are free for these dates."
                : "The best " + count + " " + scope + " can accommodate only " + maximum + " of " + guests + " guest(s).";
            if (minimum > count && minimum <= (int)numRoomCount.Maximum)
                text += " Add " + (minimum - count) + " room(s) (set Room count to at least " + minimum + ").";
            else if (minimum > 0 && minimum <= (int)numRoomCount.Maximum && pool.Count < count)
                text += " Choose between " + minimum + " and " + Math.Min(pool.Count, (int)numRoomCount.Maximum) + " room(s).";
            else if (minimum > (int)numRoomCount.Maximum)
                text += " The group needs at least " + minimum + " rooms, beyond the booking limit of " + numRoomCount.Maximum + ".";
            else if (minimum < 0)
                text += " These rooms cannot accommodate all guests for the selected dates.";
            if (!anyType)
            {
                int allMinimum = MinimumRooms(allAvailable, guests);
                if (CanFit(allAvailable, count, guests))
                    text += " Or choose All room types to find a suitable combination.";
                else if (allMinimum > count && allMinimum <= (int)numRoomCount.Maximum && (minimum < 0 || allMinimum < minimum))
                    text += " Or choose All room types and " + allMinimum + " room(s).";
                else if (minimum < 0 || minimum > (int)numRoomCount.Maximum)
                    text += " Try All room types or different dates.";
            }
            else if (minimum < 0 || minimum > (int)numRoomCount.Maximum)
                text += " Try different dates or arrange separate bookings if suitable.";
            return text;
        }

        private List<AvailableRoomInfo> SelectedRooms()
        {
            List<AvailableRoomInfo> chosen = new List<AvailableRoomInfo>();
            foreach (DataGridViewRow row in dgvRooms.SelectedRows)
                if (row.Tag is AvailableRoomInfo) chosen.Add((AvailableRoomInfo)row.Tag);
            return chosen.OrderBy(r => r.RoomNumber).ToList();
        }

        private void SelectRecommendedRooms()
        {
            if (!searchValid || loading) return;
            // Choose a fitting set; staff can still change the physical room selection.
            HashSet<int> ids = new HashSet<int>(LargestRooms(filteredPool, RequestedRoomCount).Select(r => r.RoomId));
            loading = true;
            try
            {
                dgvRooms.ClearSelection();
                foreach (DataGridViewRow row in dgvRooms.Rows)
                {
                    AvailableRoomInfo room = row.Tag as AvailableRoomInfo;
                    if (room != null && ids.Contains(room.RoomId)) row.Selected = true;
                }
            }
            finally { loading = false; }
            UpdateSelectionSummary();
        }

        private string SelectionWarning(List<AvailableRoomInfo> rooms)
        {
            int count = RequestedRoomCount, guests = GuestCount;
            if (rooms.Count > count)
                return "Select only " + count + " room(s), or increase Room count.";
            if (rooms.Count == 0) return "";
            int capacity = rooms.Sum(Capacity);
            List<AvailableRoomInfo> remaining = filteredPool.Where(r => !rooms.Any(chosen => chosen.RoomId == r.RoomId)).ToList();
            int slots = count - rooms.Count;
            if (capacity + LargestRooms(remaining, slots).Sum(Capacity) >= guests) return "";
            int extra = MinimumRooms(remaining, guests - capacity);
            string warning = "Selected rooms cannot accommodate all " + guests + " guest(s) within the requested room count. Choose larger rooms";
            if (extra > slots && rooms.Count + extra <= (int)numRoomCount.Maximum)
                warning += " or add " + (extra - slots) + " room(s) (set Room count to " + (rooms.Count + extra) + ")";
            return warning + ". Use Select recommended rooms for a fitting selection.";
        }

        private void UpdateSelectionSummary()
        {
            if (loading) return;
            List<AvailableRoomInfo> rooms = SelectedRooms();
            int guests = GuestCount;
            int capacity = rooms.Sum(Capacity);
            decimal nightly = rooms.Sum(r => r.RoomRate);
            int nights = Math.Max(1, (dtpOut.Value.Date - dtpIn.Value.Date).Days);
            string warning = !searchValid ? availabilityWarning : SelectionWarning(rooms);
            lblSelection.Text = "Selected: " + rooms.Count + " / " + RequestedRoomCount + " room(s)  •  Guest capacity: " + capacity + " / " + guests +
                "  •  Total: PHP " + (nightly * nights).ToString("N2") +
                "\r\n" + ArrivalAt.ToString("MMM dd h:mm tt") + " to " + DepartureAt.ToString("MMM dd h:mm tt") +
                (warning.Length > 0 ? "\r\nWARNING: " + warning : searchValid ?
                    "\r\n" + availability.Count + " suitable room(s). " + (rooms.Count == RequestedRoomCount && capacity >= guests
                        ? "Capacity is sufficient." : "Hold Ctrl to select rooms, or use Select recommended rooms.") : "");
            lblSelection.ForeColor = warning.Length > 0 ? Color.Firebrick : Color.FromArgb(48,45,83);
        }
        private void CheckInWalkIn(object sender,EventArgs e)
        {
            if(!CurrentUserSession.RequireFrontDesk(this))return;
            if (!ValidateSchedule(true)) return;
            if (!searchValid || loading)
            {
                MessageBox.Show(this, availabilityWarning.Length > 0 ? availabilityWarning :
                    "Wait for room availability to refresh, or click Check Available Rooms.",
                    "Room availability warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            List<AvailableRoomInfo> rooms=SelectedRooms();
            int count=(int)numRoomCount.Value;
            int adults=(int)numAdults.Value, children=(int)numChildren.Value, guests=adults+children;
            if(rooms.Count!=count)
            {MessageBox.Show("Select exactly "+count+" available room(s) from the table (hold Ctrl for multiple).","Rooms");return;}
            if(rooms.Any(r=>r.RoomCapacity.GetValueOrDefault()<1) || rooms.Sum(r=>r.RoomCapacity.GetValueOrDefault())<guests)
            {MessageBox.Show(this, SelectionWarning(rooms), "Guest capacity", MessageBoxButtons.OK, MessageBoxIcon.Warning);return;}
            if(txtName.Text.Trim().Length<2 || txtContact.Text.Trim().Length<5)
            {MessageBox.Show("Enter a full name and valid contact number.","Guest details");return;}
            try { MailAddress parsed=new MailAddress(txtEmail.Text.Trim());if(parsed.Address!=txtEmail.Text.Trim())throw new FormatException(); }
            catch {MessageBox.Show("Enter a valid email address.","Guest email");return;}
            if(cmbIdType.SelectedIndex<0 || txtIdNumber.Text.Trim().Length<3 || !chkPhysicalId.Checked)
            {MessageBox.Show("Compare the physical ID with the entered ID number and tick the verification checkbox.","ID checker");return;}
            decimal fee=ReservationDetailsService.FixedReservationFee;
            string method=null,reference=null;
            if(fee>0m)
            {
                if(cmbPayment.SelectedIndex<0)
                {MessageBox.Show("Choose the deposit payment method before checking in.","Reservation fee");return;}
                method=cmbPayment.Text;
                if(method=="GCash")
                {
                    reference=PaymentUiDialogs.RequestGcCashReference(this,fee,"Walk-in reservation fee");
                    if(string.IsNullOrWhiteSpace(reference))return;
                }
                else if(MessageBox.Show("Have you physically received and verified the PHP "+fee.ToString("N2")+
                    " reservation fee using "+method+"?", "Staff payment verification",
                    MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;
            }
            if(MessageBox.Show("Confirm the walk-in guest's ID was checked and you are ready to hand over the keys?\n"+
                "Room(s): "+string.Join(", ",rooms.Select(r=>r.RoomNumber).ToArray())+
                "\nGuests: "+guests+"\nCheck-in: "+ArrivalAt.ToString("MMM dd, yyyy h:mm tt")+
                "\nCheck-out: "+DepartureAt.ToString("MMM dd, yyyy h:mm tt"),
                "Walk-In Check-In",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;
            if (!ValidateSchedule(true)) return;
            int bookingId=0;
            try
            {
                btnCheckIn.Enabled=false;
                Cursor=Cursors.WaitCursor;
                bookingId=reservations.CreateReservationWithGuest(new Guest
                {
                    GuestName=txtName.Text.Trim(),ContactNumber=txtContact.Text.Trim(),Email=txtEmail.Text.Trim(),
                    HomeAddress=txtAddress.Text.Trim(),IdType=cmbIdType.Text,IdNumber=txtIdNumber.Text.Trim()
                },rooms,ArrivalAt,DepartureAt,
                    guests,adults,children,count,txtNotes.Text.Trim(),null);
                if(fee>0m)enhancements.ConfirmReservationFee(bookingId,method,reference,true);
                else enhancements.UpdateReservationStatus(bookingId,"Confirmed");
                enhancements.VerifyReservationIdentity(bookingId,txtIdNumber.Text.Trim(),CurrentUserSession.Username);
                if(!checkin.CheckIn(bookingId))
                    throw new InvalidOperationException("The booking was created but could not be checked in automatically.");
                MessageBox.Show("Walk-in checked in. Keys issued to verified guest.\n"+
                    "Booking reference: BJP-R"+bookingId.ToString("D6")+"\nRooms: "+
                    string.Join(", ",rooms.Select(r=>r.RoomNumber).ToArray()),
                    "Walk-In Check-In Complete",MessageBoxButtons.OK,MessageBoxIcon.Information);
                DialogResult=DialogResult.OK;
                Close();
            }
            catch(Exception ex)
            {
                MessageBox.Show("Walk-In could not be fully completed:\n"+ex.Message+
                    (bookingId>0?"\n\nBooking BJP-R"+bookingId.ToString("D6")+
                        " was already saved. Find it in Reservations and complete it there; do not create a duplicate.":""),
                    "Walk-In Check-In Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            finally {Cursor=Cursors.Default;if(!IsDisposed)btnCheckIn.Enabled=true;}
        }
    }
}
