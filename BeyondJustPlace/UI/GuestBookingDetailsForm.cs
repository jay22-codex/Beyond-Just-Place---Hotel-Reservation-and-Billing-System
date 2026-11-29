using System;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Windows.Forms;
using BusinessLogic;
using Model;

namespace UI
{
    public partial class GuestBookingDetailsForm : Form
    {
        private readonly GuestBookingSelection selection;
        private readonly ReservationDetailsService reservations = new ReservationDetailsService();

        // The parameterless constructor allows Visual Studio to display this Form in the Designer.
        public GuestBookingDetailsForm()
        {
            InitializeComponent();
            AttachLayoutHandlers();
        }

        internal GuestBookingDetailsForm(GuestBookingSelection selection) : this()
        {
            if (selection == null || selection.Rooms == null || selection.Rooms.Count == 0)
                throw new ArgumentException("A room selection is required.", "selection");
            this.selection = selection;
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            btnBack.Click += (s, e) => Close();
            btnSubmit.Click += Submit_Click;
            Load += (s, e) =>
            {
                ShowSummary();
                if (GuestCustomerSession.IsSignedIn)
                {
                    txtName.Text = GuestCustomerSession.Current.FullName;
                    txtContact.Text = GuestCustomerSession.Current.ContactNumber;
                    txtEmail.Text = GuestCustomerSession.Current.Email;
                    txtEmail.ReadOnly = true;
                    lblGuestHelper.Text = "Booking as " + GuestCustomerSession.Current.Email +
                        "  •  Your ID will be verified at check-in.";
                }
            };
        }


        private void AttachLayoutHandlers()
        {
            header.Resize += (s, e) =>
                btnBack.Left = Math.Max(12, header.ClientSize.Width - btnBack.Width - 35);
            footer.Resize += (s, e) =>
            {
                btnSubmit.Left = Math.Max(12, footer.ClientSize.Width - btnSubmit.Width - 32);
                lblFooterNote.Width = Math.Max(200, btnSubmit.Left - lblFooterNote.Left - 16);
            };
            split.SizeChanged += (s, e) =>
            {
                if (split.Width < 940) return;
                int target = (int)(split.Width * .48);
                try { if (split.SplitterDistance != target) split.SplitterDistance = target; }
                catch (InvalidOperationException) { }
            };
            guestPanel.Resize += (s, e) =>
            {
                int w = Math.Max(290, guestPanel.ClientSize.Width - 63);
                txtName.Width = txtContact.Width = txtEmail.Width = w;
                txtAddress.Width = txtIdNumber.Width = txtRequest.Width = w;
                cmbIdType.Width = w;
                cmbPaymentMethod.Width = w;
                chkConsent.Width = w;
            };
            roomSummary.Resize += (s, e) =>
            {
                int w = Math.Max(280, roomSummary.ClientSize.Width - 45);
                photo.Width = lbRooms.Width = lblRoomTitle.Width = lblSpecs.Width = w;
                lblDescription.Width = lblDates.Width = lblCost.Width = w;
                lblDeposit.Width = lblBeds.Width = w;
            };
        }

        private void ShowSummary()
        {
            string[] types = selection.Rooms.Select(r => r.RoomType).Distinct().ToArray();
            lblRoomTitle.Text = types.Length == 1 ? types[0] + " Room" : "Your selected rooms";
            photo.Image = GuestBookingLook.Photo(selection.Rooms[0].RoomType);
            lblSpecs.Text = selection.Rooms.Count + " room(s)  •  " +
                selection.Capacity + " guest capacity  •  " +
                selection.Guests + " guest(s)";
            string desc = string.Join("  /  ",
                selection.Rooms.Select(r => r.Description).Where(t => !string.IsNullOrWhiteSpace(t))
                    .Distinct().ToArray());
            lblDescription.Text = desc.Length == 0 ? "Room details are managed by the hotel." : desc;
            lblDates.Text = selection.CheckIn.ToString("MMM dd, yyyy h:mm tt") + "  →  " +
                selection.CheckOut.ToString("MMM dd, yyyy h:mm tt") +
                "  •  " + selection.Nights + " night(s)";
            lbRooms.Items.Clear();
            foreach (AvailableRoomInfo room in selection.Rooms)
            {
                lbRooms.Items.Add("Room " + room.RoomNumber + "  •  " + room.RoomType +
                    "  •  " + GuestBookingLook.Money(room.RoomRate) + "/night");
            }
            lblCost.Text = "Estimated room total: " + GuestBookingLook.Money(selection.Total);
            lblDeposit.Text = "Reservation fee (per booking, credited when paid): " +
                GuestBookingLook.Money(selection.DepositEstimate);
            lblBeds.Text = "Beds across rooms: " +
                selection.Rooms.Sum(r => r.BedCount) + "  •  Beds and room size as configured by Admin";
        }

        private void Submit_Click(object sender, EventArgs e)
        {
            if (!GuestCustomerSession.IsSignedIn)
            {
                MessageBox.Show("Please sign in with a guest account before reserving.", "Login required");
                return;
            }
            try
            {
                CustomerAccountProfile current = new CustomerAccountService()
                    .GetActiveAccount(GuestCustomerSession.Current.CustomerAccountId);
                if (current == null)
                {
                    GuestCustomerSession.SignOut();
                    MessageBox.Show("Your guest session is no longer active. Return to Browse Rooms and sign in again.");
                    return;
                }
                GuestCustomerSession.SignIn(current);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,"Account validation",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }
            string guestName = txtName.Text.Trim();
            string contact = txtContact.Text.Trim();
            string email = GuestCustomerSession.Current.Email;
            txtEmail.Text = email;
            string idNumber = txtIdNumber.Text.Trim();
            if (guestName.Length < 2 || contact.Length < 5)
            {
                MessageBox.Show("Enter the guest's full name and valid contact number.",
                    "Guest information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                MailAddress address = new MailAddress(email);
                if (!string.Equals(address.Address, email, StringComparison.OrdinalIgnoreCase))
                    throw new FormatException();
            }
            catch
            {
                MessageBox.Show("Enter a valid email address.", "Guest information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbIdType.SelectedIndex < 0 || idNumber.Length < 3)
            {
                MessageBox.Show("Choose an ID type and enter the ID number. Hotel staff will verify it at check-in.",
                    "Guest identification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!chkConsent.Checked)
            {
                MessageBox.Show("Please acknowledge the Pending reservation status.",
                    "Reservation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            bool wantsGcCash = cmbPaymentMethod.SelectedIndex == 1 && selection.DepositEstimate > 0m;
            // Reserve first. The room inventory is rechecked in the SQL transaction.
            // Do not ask a customer to transfer money before we have a booking reference.
            try
            {
                btnSubmit.Enabled = false;
                Cursor = Cursors.WaitCursor;
                int number = reservations.CreateReservationWithGuest(new Guest
                {
                    GuestName = guestName,
                    ContactNumber = contact,
                    Email = email,
                    HomeAddress = txtAddress.Text.Trim(),
                    IdType = cmbIdType.Text,
                    IdNumber = idNumber
                }, selection.Rooms, selection.CheckIn, selection.CheckOut,
                    selection.Guests, selection.Adults, selection.Children,
                    selection.Rooms.Count, txtRequest.Text.Trim(), null,
                    GuestCustomerSession.Current.CustomerAccountId);
                string paymentNote = "Pay the reservation fee at the hotel. No payment was collected in this app.";
                if (wantsGcCash)
                {
                    try
                    {
                        using (GuestDepositDialog payment = new GuestDepositDialog(selection.DepositEstimate))
                        {
                            if (payment.ShowDialog(this) == DialogResult.OK)
                            {
                                reservations.SubmitGuestDepositReference(
                                    GuestCustomerSession.Current.CustomerAccountId, number, payment.ReferenceNumber);
                                paymentNote = "GCash reference submitted. AWAITING STAFF VERIFICATION. Not yet marked Paid.";
                            }
                            else
                                paymentNote = "GCash step not completed. Reservation remains Pending; contact the hotel to arrange payment.";
                        }
                    }
                    catch(Exception paymentError)
                    {
                        paymentNote = "Booking saved, but the GCash reference was not saved: " +
                            paymentError.Message + ". Contact the hotel with your payment receipt.";
                    }
                }
                MessageBox.Show(
                    "Reservation request submitted successfully!\n\n" +
                    "Reference: BJP-R" + number.ToString("D6") + "\n" +
                    "Guest: " + guestName + "\n" +
                    "Dates: " + selection.CheckIn.ToString("MMM dd, yyyy h:mm tt") + " - " +
                        selection.CheckOut.ToString("MMM dd, yyyy h:mm tt") + "\n" +
                    "Rooms: " + selection.Rooms.Count + "\n" +
                    "Estimated room total: " + GuestBookingLook.Money(selection.Total) + "\n\n" +
                    "Status: PENDING\n" + paymentNote,
                    "Beyond Just Place - Booking reference",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Reservation was not completed:\n" + ex.Message +
                    "\n\nRoom inventory may have changed; go back and check availability again.",
                    "Reservation error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                if (!IsDisposed) btnSubmit.Enabled = true;
            }
        }
    }
}
