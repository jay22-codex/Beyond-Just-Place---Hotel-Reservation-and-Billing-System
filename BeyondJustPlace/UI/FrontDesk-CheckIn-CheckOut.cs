
using System;
using System.Data;
using System.Windows.Forms;
using BusinessLogic;
using Model;

namespace UI
{
    public partial class FrontDesk_CheckIn_CheckOut : Form
    {
        private readonly FrontDeskOperationsService operations =
            new FrontDeskOperationsService();

        private BillingInfo selectedBilling;
        private int lastSelectedCheckInId;
        private readonly HotelEnhancementService enhancements=new HotelEnhancementService();

        public FrontDesk_CheckIn_CheckOut()
        {
            InitializeComponent();
            UiPolish.Apply(this);

            btnSearchCheckIn.Click += btnSearch_Click;
            button1.Click += btnConfirmCheckIn_Click;
            btnVerifySelectedId.Click += VerifySelectedGuestId;
            button3.Click += btnSearchCheckout_Click;
            textBox1.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    btnSearchCheckout_Click(this, EventArgs.Empty);
                }
            };
            textBox1.TextChanged += (s, e) =>
            {
                selectedBilling = null;
                ClearBill();
            };
            btnCheckOut.Click += btnCheckOut_Click;
            btnExtendStay.Click += ExtendStay_Click;
            btnWalkIn.Click += (s,e) =>
            {
                if(!CurrentUserSession.RequireFrontDesk(this))return;
                using (WalkInCheckInForm form = new WalkInCheckInForm())
                    if (form.ShowDialog(this) == DialogResult.OK)
                        btnSearch_Click(this, EventArgs.Empty);
            };
            dgvCheckInReservations.SelectionChanged += (s,e) => ShowSelectionInDetailsPanel();
            Shown += (s,e) => btnSearch_Click(this,EventArgs.Empty);

            dgvCheckInReservations.AllowUserToAddRows = false;
            dgvCheckInReservations.ReadOnly = true;
            dgvCheckInReservations.MultiSelect = false;

            dgvCheckInReservations.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvCheckInReservations.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvCheckInReservations.RowHeadersVisible=false;
            dgvCheckInReservations.ColumnHeadersHeight=38;
            dgvCheckInReservations.RowTemplate.Height=30;
            dgvCheckInReservations.AlternatingRowsDefaultCellStyle.BackColor=
                System.Drawing.Color.FromArgb(246,245,252);
            ClearBill();
        }

        private int SelectedReservationId()
        {
            if (dgvCheckInReservations.CurrentRow == null ||
                dgvCheckInReservations.CurrentRow.DataBoundItem == null)
                return 0;
            DataRowView item = dgvCheckInReservations.CurrentRow.DataBoundItem as DataRowView;
            if (item == null) return 0;
            return Convert.ToInt32(item.Row["ReservationId"]);
        }

        private void ShowSelectionInDetailsPanel()
        {
            int id = SelectedReservationId();
            if (id!=lastSelectedCheckInId)
            {
                lastSelectedCheckInId=id;
                txtPhysicalId.Clear();
                chkPhysicalIdChecked.Checked=false;
                chkKeysIssued.Checked=false;
            }
            btnVerifySelectedId.Enabled=id>0;
            button1.Enabled=id>0;
            if (id == 0)
            {
                btnVerifySelectedId.Enabled=false;
                button1.Enabled=false;
                txtSelectedGuestDetails.Text =
                    "Select a reservation above. Guest details will appear automatically here.";
                return;
            }
            try
            {
                DataTable table = enhancements.GetReservationDetails(id);
                if (table.Rows.Count > 0)
                {
                    DataRow info=table.Rows[0];
                    txtSelectedGuestDetails.Text=Describe(info);
                    bool alreadyChecked=Convert.ToBoolean(info["IdentityChecked"]);
                    btnVerifySelectedId.Enabled=!alreadyChecked;
                    button1.Enabled=Convert.ToString(info["ReservationStatus"])=="Confirmed";
                    if(alreadyChecked)
                        txtSelectedGuestDetails.Text+="\nID verified by Front Desk - room-key handover still required.";
                }
                else
                {
                    txtSelectedGuestDetails.Text = "Reservation no longer exists.";
                    btnVerifySelectedId.Enabled=false;
                    button1.Enabled=false;
                }
            }
            catch (Exception ex)
            { txtSelectedGuestDetails.Text = "Cannot load selected guest details: " + ex.Message; }
        }

        private static string Describe(DataRow r)
        {
            return "Reservation #"+r["ReservationId"]+" - "+r["ReservationStatus"]+"\n"+
                "Guest: "+r["GuestName"]+" | Contact: "+r["ContactNumber"]+"\n"+
                "Email: "+r["Email"]+" | Address: "+r["HomeAddress"]+"\n"+
                "ID Type: "+r["IdType"]+" | Verified for THIS reservation: "+
                (Convert.ToBoolean(r["IdentityChecked"])?"YES":"NO")+"\n"+
                "Rooms ("+r["RoomCount"]+"): "+r["Rooms"]+"\n"+
                "Guests: "+r["NumberOfGuests"]+" | Adults: "+r["Adults"]+" | Children: "+r["Children"]+"\n"+
                "Check-in: "+Convert.ToDateTime(r["CheckInDate"]).Date.Add((TimeSpan)r["CheckInTime"]).ToString("MMM dd, yyyy h:mm tt")+"\n"+
                "Check-out: "+Convert.ToDateTime(r["CheckOutDate"]).Date.Add((TimeSpan)r["CheckOutTime"]).ToString("MMM dd, yyyy h:mm tt")+"\n"+
                "Special requests: "+r["SpecialRequest"]+"\n"+
                "Deposit status: "+r["ReservationFeeStatus"]+"\n"+
                "Keys issued: "+(Convert.ToBoolean(r["KeysIssued"])?"YES":"NO");
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                ReservationOverviewService overview = new ReservationOverviewService();
                DataTable matches = overview.GetReservations(txtCheckInGuest.Text.Trim(), true);
                dgvCheckInReservations.AutoGenerateColumns = true;
                dgvCheckInReservations.Columns.Clear();
                dgvCheckInReservations.DataSource = matches;
                string[] visible={"ReservationId","GuestName","RoomNumbers","NumberOfGuests",
                    "BedCount","CheckInDisplay","CheckOutDisplay","ContactNumber","IdVerified","ReservationStatus"};
                foreach(DataGridViewColumn c in dgvCheckInReservations.Columns)
                    c.Visible=Array.IndexOf(visible,c.Name)>=0;
                string[,] headers = {
                    {"ReservationId","Booking #"},{"GuestName","Guest"},{"RoomNumbers","Rooms"},
                    {"NumberOfGuests","Guests"},{"BedCount","Beds"},{"CheckInDisplay","Check-in"},{"CheckOutDisplay","Check-out"},
                    {"ContactNumber","Contact"},{"IdVerified","ID checked"},{"ReservationStatus","Status"}};
                for(int i=0;i<headers.GetLength(0);i++)
                    if(dgvCheckInReservations.Columns.Contains(headers[i,0]))
                        dgvCheckInReservations.Columns[headers[i,0]].HeaderText=headers[i,1];
                FitCheckInColumns();
                ShowSelectionInDetailsPanel();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void FitCheckInColumns()
        {
            foreach(DataGridViewColumn c in dgvCheckInReservations.Columns)
            {
                if(!c.Visible)continue;
                c.MinimumWidth=62;
                c.FillWeight=75;
            }
            SetCheckInWeight("GuestName",155,135);
            SetCheckInWeight("RoomNumbers",125,95);
            SetCheckInWeight("ContactNumber",125,103);
            SetCheckInWeight("ReservationStatus",100,90);
            SetCheckInWeight("CheckInDisplay",125,122);
            SetCheckInWeight("CheckOutDisplay",125,122);
        }
        private void SetCheckInWeight(string name,float weight,int minWidth)
        {
            if(!dgvCheckInReservations.Columns.Contains(name))return;
            dgvCheckInReservations.Columns[name].FillWeight=weight;
            dgvCheckInReservations.Columns[name].MinimumWidth=minWidth;
        }

        private void VerifySelectedGuestId(object sender,EventArgs e)
        {
            if(!CurrentUserSession.RequireFrontDesk(this))return;
            int reservationId=SelectedReservationId();
            if(reservationId<=0)
            {
                MessageBox.Show("Select a guest row first.","ID Verification");
                return;
            }
            if(!chkPhysicalIdChecked.Checked)
            {
                MessageBox.Show("Check the guest's physical ID, then tick Physical ID checked.",
                    "ID Verification",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }
            try
            {
                DataTable details=enhancements.GetReservationDetails(reservationId);
                if(details.Rows.Count==0)throw new InvalidOperationException("Reservation no longer exists.");
                DataRow row=details.Rows[0];
                string recorded=Convert.ToString(row["IdNumber"]).Trim();
                if(recorded.Length<3 ||
                    !string.Equals(recorded,txtPhysicalId.Text.Trim(),StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("The entered number does not match the booking record. " +
                        "Compare the original physical ID and try again.",
                        "ID Mismatch",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                    return;
                }
                if(MessageBox.Show("Confirm the guest's physical ID and recorded ID number match?",
                    "Verify Guest ID",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)
                    return;
                enhancements.VerifyReservationIdentity(reservationId,recorded,CurrentUserSession.Username);
                ShowSelectionInDetailsPanel();
                MessageBox.Show("Guest ID verified. You may now complete check-in after " +
                    "the reservation is confirmed and the room keys are handed over.",
                    "ID Verified",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            catch(Exception ex){ShowError(ex);}
        }

        private void btnConfirmCheckIn_Click(
            object sender, EventArgs e)
        {
            if(!CurrentUserSession.RequireFrontDesk(this))return;
            int id = SelectedReservationId();
            if (id <= 0)
            {
                MessageBox.Show("Select a guest reservation first.", "Check-In");
                return;
            }

            DataTable details;
            try{details=enhancements.GetReservationDetails(id);}
            catch(Exception ex){ShowError(ex);return;}
            if(details.Rows.Count==0){MessageBox.Show("Reservation not found.","Check-In");return;}
            DataRow row=details.Rows[0];
            if(!Convert.ToBoolean(row["IdentityChecked"]))
            {MessageBox.Show("The guest ID is not verified. Enter the physical ID number and click Verify Selected ID above.",
                "ID Checker",MessageBoxButtons.OK,MessageBoxIcon.Warning);return;}
            string reservationStatus = Convert.ToString(row["ReservationStatus"]);
            if (reservationStatus != "Confirmed")
            {
                MessageBox.Show(this,
                    "This reservation is " + reservationStatus + ". " +
                    "Only confirmed reservations can be checked in. " +
                    "Review its status in Front Desk Reservations first.",
                    "Reservation Status", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Match the date rule already enforced by FrontDeskOperationsService.CheckIn.
            // A future booking cannot check in early. A stay whose checkout date
            // has passed can no longer be checked in under the original SQL rule.
            DateTime today = DateTime.Now;
            DateTime scheduledCheckIn = Convert.ToDateTime(row["CheckInDate"]).Date.Add((TimeSpan)row["CheckInTime"]);
            DateTime scheduledCheckOut = Convert.ToDateTime(row["CheckOutDate"]).Date.Add((TimeSpan)row["CheckOutTime"]);
            if (today < scheduledCheckIn)
            {
                MessageBox.Show(this,
                    "Check-in is not allowed today because this reservation's scheduled check-in date/time has not arrived.\n\n" +
                    "Scheduled check-in: " + scheduledCheckIn.ToString("MMMM dd, yyyy h:mm tt") + "\n" +
                    "Today: " + today.ToString("MMMM dd, yyyy h:mm tt") + "\n\n" +
                    "Please return on or after the scheduled check-in date.",
                    "Check-in Date Not Yet Reached", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (today >= scheduledCheckOut)
            {
                MessageBox.Show(this,
                    "This booking's scheduled stay has ended. Check-in is no longer available.\n\n" +
                    "Scheduled check-out: " + scheduledCheckOut.ToString("MMMM dd, yyyy h:mm tt") + "\n" +
                    "Today: " + today.ToString("MMMM dd, yyyy h:mm tt") + "\n\n" +
                    "Please review the booking dates before continuing.",
                    "Scheduled Stay Has Ended", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if(!chkPhysicalIdChecked.Checked || !chkKeysIssued.Checked)
            {
                MessageBox.Show("Tick both Physical ID checked and Room key(s) handed over " +
                    "before confirming check-in.","Check-In Checklist",
                    MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }
            DialogResult answer = MessageBox.Show(
                Describe(row)+"\n\nHave you checked the physical ID and handed over all room keys?",
                "Confirm ID and Key Issuance",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return;

            try
            {
                bool updated = operations.CheckIn(id);

                MessageBox.Show(updated
                    ? "Guest checked in successfully. Room key(s) handed over and recorded."
                    : "Check-in could not be completed. The reservation status, ID verification, " +
                      "or scheduled stay dates may have changed. Refresh the list and try again.",
                    "Check-In and Key Issuance");

                btnSearch_Click(sender, e);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }


        private void ExtendStay_Click(object sender, EventArgs e)
        {
            if (!CurrentUserSession.RequireFrontDesk(this)) return;
            if (selectedBilling == null)
            {
                MessageBox.Show(this, "Search a checked-in guest in Check-Out first.", "Extend Stay");
                return;
            }
            using(Form dialog = new Form())
            {
                dialog.Text="Beyond Just Place - Authorized Stay Extension";
                dialog.ClientSize=new System.Drawing.Size(520,275);
                dialog.FormBorderStyle=FormBorderStyle.FixedDialog;
                dialog.StartPosition=FormStartPosition.CenterParent;
                dialog.MaximizeBox=false;
                dialog.BackColor=System.Drawing.Color.FromArgb(241,239,249);
                Label lbl=new Label{Text="Extend booking BJP-R"+selectedBilling.ReservationId.ToString("D6")+
                    "\nExisting checkout: "+selectedBilling.CheckOutDate.Value.ToString("MMM dd, yyyy"),
                    Location=new System.Drawing.Point(20,16),Size=new System.Drawing.Size(480,49)};
                DateTimePicker newDate=new DateTimePicker{Location=new System.Drawing.Point(180,87),Width=295,
                    Format=DateTimePickerFormat.Short,MinDate=DateTime.Today,
                    Value=DateTime.Today>selectedBilling.CheckOutDate.Value.Date
                        ?DateTime.Today:selectedBilling.CheckOutDate.Value.Date.AddDays(1)};
                TextBox reason=new TextBox{Location=new System.Drawing.Point(180,134),Width=295};
                Button save=new Button{Text="Save Extension",Location=new System.Drawing.Point(180,199),
                    Size=new System.Drawing.Size(155,40),DialogResult=DialogResult.OK};
                Button cancel=new Button{Text="Cancel",Location=new System.Drawing.Point(353,199),
                    Size=new System.Drawing.Size(123,40),DialogResult=DialogResult.Cancel};
                dialog.Controls.AddRange(new Control[]{lbl,new Label{Text="New checkout",Location=new System.Drawing.Point(22,90),Width=148},
                    new Label{Text="Reason (required)",Location=new System.Drawing.Point(22,137),Width=148},
                    newDate,reason,save,cancel});
                dialog.AcceptButton=save;dialog.CancelButton=cancel;
                if(dialog.ShowDialog(this)!=DialogResult.OK)return;
                try
                {
                    if(MessageBox.Show(this,"Extend checkout to "+newDate.Value.ToString("MMM dd, yyyy")+
                        "? Room charges will be recalculated.","Confirm Extension",MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question)!=DialogResult.Yes)return;
                    new StayAdjustmentService().ExtendCheckoutDate(selectedBilling.ReservationId,
                        newDate.Value.Date,reason.Text,CurrentUserSession.Username);
                    selectedBilling=operations.GetCheckedInBillingByReservationId(selectedBilling.ReservationId);
                    lblStayOutput.Text=selectedBilling.StayDays+" night(s)";
                    lblRoomCharges.Text="PHP "+selectedBilling.RoomCharges.ToString("N2");
                    lblOtherCharges.Text="PHP "+selectedBilling.OtherCharges.ToString("N2");
                    lblTotalBill.Text="PHP "+selectedBilling.TotalBill.ToString("N2");
                    MessageBox.Show(this,"Stay extended. The new checkout date and reason are saved in SQL.",
                        "Extension Saved",MessageBoxButtons.OK,MessageBoxIcon.Information);
                }
                catch(Exception ex){ShowError(ex);}
            }
        }

        private void btnSearchCheckout_Click(
            object sender, EventArgs e)
        {
            selectedBilling = null;
            ClearBill();

            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show(
                    "Enter a guest name or booking ID (e.g. #10003) in the Check-Out section.", "Beyond Just Place");
                return;
            }

            try
            {
                selectedBilling =
                    operations.GetCheckedInBilling(
                        textBox1.Text.Trim());

                if (selectedBilling == null)
                {
                    MessageBox.Show(
                        "No checked-in reservation found for that name or booking ID.", "Beyond Just Place");
                    return;
                }

                lblGuestnameOutput.Text =
                    "#" + selectedBilling.ReservationId + " - " + selectedBilling.GuestName;

                lblRoomOutput.Text =
                    selectedBilling.RoomNumber;

                lblStayOutput.Text =
                    selectedBilling.StayDays + " night(s)";

                lblRoomCharges.Text =
                    "PHP " +
                    selectedBilling.RoomCharges.ToString("N2");

                lblOtherCharges.Text =
                    "PHP " +
                    selectedBilling.OtherCharges.ToString("N2");

                lblTotalBill.Text =
                    "PHP " +
                    selectedBilling.TotalBill.ToString("N2");

                // Checkout details remain visible in the form's existing billing labels.
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }


        private void btnCheckOut_Click(
            object sender, EventArgs e)
        {
            if(!CurrentUserSession.RequireFrontDesk(this))return;
            if (selectedBilling == null)
            {
                MessageBox.Show(
                    "Search a checked-in guest in the Check-Out section first.", "Beyond Just Place");
                return;
            }

            try
            {
                if (!selectedBilling.CheckOutDate.HasValue)
                    throw new InvalidOperationException("Checkout date is not saved on this booking. Reload the reservation.");
                FrontDeskOperationsService.RequireScheduledCheckoutDate(
                    selectedBilling.CheckOutDate.Value, DateTime.Today);

                FrontDeskDashboard parent =
                    MdiParent as FrontDeskDashboard;

                if (parent != null)
                {
                    parent.OpenBilling(selectedBilling);
                }
                else
                {
                    using (FrontDesk_Billing_PaymentUI form =
                        new FrontDesk_Billing_PaymentUI(
                            selectedBilling))
                    {
                        form.ShowDialog(this);

                        if (form.PaymentCompleted)
                        {
                            textBox1.Clear();
                            selectedBilling = null;
                            ClearBill();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }


        private void ClearBill()
        {
            lblGuestnameOutput.Text = "Output";
            lblRoomOutput.Text = "Output";
            lblStayOutput.Text = "Output";

            lblRoomCharges.Text = "PHP 0.00";
            lblOtherCharges.Text = "PHP 0.00";
            lblTotalBill.Text = "PHP 0.00";
        }

        private void btnBackReservation_Click(
            object sender, EventArgs e)
        {
            FrontDeskDashboard parent =
                MdiParent as FrontDeskDashboard;

            if (parent != null)
                parent.ShowDashboard();
            else
                Close();
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Check-In / Check-Out Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
