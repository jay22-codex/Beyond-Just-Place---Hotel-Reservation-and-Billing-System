using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BusinessLogic;

namespace UI
{
    public partial class FrontDesk_ReservationUI : Form
    {
        private readonly ReservationOverviewService overview = new ReservationOverviewService();
        private readonly HotelEnhancementService hotel = new HotelEnhancementService();
        private DataRow selected;
        public FrontDesk_ReservationUI()
        {
            InitializeComponent();
            btnSearch.Click += (s,e) => RefreshReservations();
            btnRefresh.Click += (s,e) => RefreshReservations();
            txtSearch.KeyDown += (s,e) => { if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;RefreshReservations();} };
            dgvReservations.SelectionChanged += (s,e) => DisplaySelection();
            dgvReservations.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
            dgvReservations.RowHeadersVisible=false;
            dgvReservations.RowTemplate.Height=30;
            dgvReservations.ColumnHeadersHeight=38;
            dgvReservations.AlternatingRowsDefaultCellStyle.BackColor=Color.FromArgb(246,245,252);
            btnConfirm.Click += (s,e) => ChangeStatus("Confirmed");
            btnCancelBooking.Click += (s,e) => ChangeStatus("Cancelled");
            UiPolish.Apply(this);
            Shown += (s,e) => RefreshReservations();
        }
        private void RefreshReservations()
        {
            int selectedId=selected==null?0:Convert.ToInt32(selected["ReservationId"]);
            try
            {
                DataTable data=overview.GetReservations(txtSearch.Text);
                dgvReservations.DataSource=data;
                string[] visible={"ReservationId","GuestName","RoomNumbers","CheckInDisplay","CheckOutDisplay",
                    "NumberOfGuests","BedCount","ContactNumber","ReservationStatus"};
                foreach(DataGridViewColumn c in dgvReservations.Columns)
                    c.Visible=Array.IndexOf(visible,c.Name)>=0;
                Rename("ReservationId","Booking #"); Rename("RoomNumbers","Room(s)");
                Rename("NumberOfGuests","Guests");Rename("BedCount","Beds"); Rename("GuestName","Guest");
                Rename("ReservationStatus","Status");
                Rename("ContactNumber","Contact");
                CompactColumns();
                Rename("CheckInDisplay","Check-in"); Rename("CheckOutDisplay","Check-out");
                dgvReservations.ClearSelection();
                if (selectedId != 0)
                {
                    foreach (DataGridViewRow row in dgvReservations.Rows)
                    {
                        DataRowView view = row.DataBoundItem as DataRowView;
                        if (view != null && Convert.ToInt32(view.Row["ReservationId"]) == selectedId)
                        {
                            dgvReservations.CurrentCell = row.Cells["GuestName"];
                            row.Selected = true;
                            break;
                        }
                    }
                }
                DisplaySelection();
                lblCount.Text=data.Rows.Count+" reservation(s) shown • Select a booking to review and confirm";
            }
            catch(Exception ex){MessageBox.Show(ex.Message,"Reservation records",MessageBoxButtons.OK,MessageBoxIcon.Error);}
        }
        private void CompactColumns()
        {
            foreach(DataGridViewColumn column in dgvReservations.Columns)
            {
                if(!column.Visible)continue;
                column.MinimumWidth=58;
                column.FillWeight=75;
            }
            Weight("GuestName",155,130);
            Weight("RoomNumbers",120,95);
            Weight("ContactNumber",115,100);
            Weight("CheckInDisplay",128,120);
            Weight("CheckOutDisplay",128,120);
            Weight("ReservationStatus",92,85);
        }
        private void Weight(string name,float weight,int minWidth)
        {
            if(!dgvReservations.Columns.Contains(name))return;
            dgvReservations.Columns[name].FillWeight=weight;
            dgvReservations.Columns[name].MinimumWidth=minWidth;
        }

        private void Rename(string col,string header)
        {
            if(dgvReservations.Columns.Contains(col)) dgvReservations.Columns[col].HeaderText=header;
        }
        private void DisplaySelection()
        {
            selected = null;
            if (dgvReservations.SelectedRows.Count > 0 &&
                dgvReservations.SelectedRows[0].DataBoundItem is DataRowView)
                selected = ((DataRowView)dgvReservations.SelectedRows[0].DataBoundItem).Row;

            if (selected == null)
            {
                txtDetails.Text = "Select a reservation above to review the guest, room, stay dates, and requests.";
                lblStatus.Text = "No reservation selected";
                btnConfirm.Enabled = false;
                btnCancelBooking.Enabled = false;
                return;
            }

            txtDetails.Text = FormatBookingDetails(selected);
            string status = Convert.ToString(selected["ReservationStatus"]);
            bool pending = string.Equals(status, "Pending", StringComparison.OrdinalIgnoreCase);
            bool editable = pending || string.Equals(status, "Confirmed", StringComparison.OrdinalIgnoreCase);

            // Payment is handled separately from reservation approval. Never use this
            // page to mark money as received, refund a fee, or change deposit status.
            // Protect bookings with recorded payments or references from casual cancellation.
            string depositStatus = Convert.ToString(selected["DepositStatus"]);
            bool paymentNeedsSeparateHandling =
                string.Equals(depositStatus, "Paid", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(depositStatus, "Awaiting Verification", StringComparison.OrdinalIgnoreCase);

            btnConfirm.Enabled = pending;
            btnCancelBooking.Enabled = editable && !paymentNeedsSeparateHandling;

            if (pending)
                lblStatus.Text = "Review the guest's booking details, then confirm or reject the request.";
            else if (status == "Confirmed")
                lblStatus.Text = "Reservation confirmed. The guest can proceed to check-in on the scheduled date.";
            else
                lblStatus.Text = "Reservation status: " + status + ".";

            if (editable && paymentNeedsSeparateHandling)
                lblStatus.Text += " Cancellation requires separate staff review.";
        }

        private static string FormatBookingDetails(DataRow r)
        {
            int id = Convert.ToInt32(r["ReservationId"]);
            return "BOOKING BJP-R" + id.ToString("D6") + "  |  " + r["ReservationStatus"] + "\r\n" +
                "Guest: " + r["GuestName"] + "  •  Contact: " + r["ContactNumber"] + "\r\n" +
                "Email: " + r["Email"] + "  •  Address: " + r["HomeAddress"] + "\r\n" +
                "Room(s): " + r["RoomNumbers"] + "  •  Count: " + r["RoomCount"] + "\r\n" +
                "Stay: " + Convert.ToDateTime(r["CheckInDate"]).Date.Add((TimeSpan)r["CheckInTime"]).ToString("MMM dd, yyyy h:mm tt") + " to " +
                Convert.ToDateTime(r["CheckOutDate"]).Date.Add((TimeSpan)r["CheckOutTime"]).ToString("MMM dd, yyyy h:mm tt") + "\r\n" +
                "Guests: " + r["NumberOfGuests"] + " (Adults " + r["Adults"] +
                ", Children " + r["Children"] + ")\r\n" +
                "Special requests: " + (string.IsNullOrWhiteSpace(Convert.ToString(r["SpecialRequest"]))
                    ? "None" : Convert.ToString(r["SpecialRequest"]));
        }

        private void ChangeStatus(string status)
        {
            if (!CurrentUserSession.RequireFrontDesk(this)) return;
            if (selected == null) return;

            int id = Convert.ToInt32(selected["ReservationId"]);
            try
            {
                // Re-load before the final review dialog, so staff do not confirm
                // details or a status that changed since the screen was opened.
                DataTable latest = overview.GetReservations(id.ToString());
                DataRow booking = null;
                foreach (DataRow row in latest.Rows)
                {
                    if (Convert.ToInt32(row["ReservationId"]) == id)
                    {
                        booking = row;
                        break;
                    }
                }
                if (booking == null)
                    throw new InvalidOperationException("This reservation is no longer available. Refresh the list.");

                string currentStatus = Convert.ToString(booking["ReservationStatus"]);
                if (status == "Confirmed" && currentStatus != "Pending")
                    throw new InvalidOperationException("Only pending reservations can be confirmed. Refresh the list.");
                if (status == "Cancelled" && currentStatus != "Pending" && currentStatus != "Confirmed")
                    throw new InvalidOperationException("This reservation cannot be cancelled from this screen.");
                if (status == "Cancelled")
                {
                    string depositStatus = Convert.ToString(booking["DepositStatus"]);
                    if (depositStatus == "Paid" || depositStatus == "Awaiting Verification")
                        throw new InvalidOperationException("This booking requires separate staff review before cancellation.");
                }

                string heading = status == "Confirmed"
                    ? "Please check the guest and stay details before confirming:"
                    : "Please review this reservation before rejecting/cancelling it:";
                string action = status == "Confirmed" ? "CONFIRM THIS RESERVATION?" : "REJECT / CANCEL THIS RESERVATION?";
                DialogResult answer = MessageBox.Show(this,
                    heading + "\n\n" + FormatBookingDetails(booking) + "\n\n" + action,
                    status == "Confirmed" ? "Review & Confirm Reservation" : "Review & Cancel Reservation",
                    MessageBoxButtons.YesNo,
                    status == "Confirmed" ? MessageBoxIcon.Question : MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);
                if (answer != DialogResult.Yes) return;

                hotel.UpdateReservationStatus(id, status);
                RefreshReservations();
                MessageBox.Show(this,
                    status == "Confirmed"
                        ? "Reservation BJP-R" + id.ToString("D6") + " has been confirmed."
                        : "Reservation BJP-R" + id.ToString("D6") + " has been cancelled.",
                    "Reservation Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Reservation Review",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                RefreshReservations();
            }
        }
    }
}
