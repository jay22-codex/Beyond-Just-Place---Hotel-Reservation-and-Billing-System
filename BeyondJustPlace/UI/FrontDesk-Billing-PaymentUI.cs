using System;
using System.Globalization;
using System.Windows.Forms;
using BusinessLogic;
using Model;

namespace UI
{
    public partial class FrontDesk_Billing_PaymentUI : Form
    {
        // Create the SQL service only when the user actually searches or pays.
        // This keeps the WinForms Designer from needing a live database.
        private FrontDeskOperationsService operations;

        private FrontDeskOperationsService Operations
        {
            get
            {
                if (operations == null)
                    operations = new FrontDeskOperationsService();

                return operations;
            }
        }

        private BillingInfo selectedBilling;
        private readonly HotelEnhancementService enhancements = new HotelEnhancementService();
        private Button btnAddService,btnViewServices;
        private Label lblDepositCredit;

        // Used by Check-In / Check-Out after the Billing form closes.
        public bool PaymentCompleted { get; private set; }

        // Required by Visual Studio WinForms Designer.
        public FrontDesk_Billing_PaymentUI() : this(null)
        {
        }

        // Called from FrontDeskDashboard.OpenBilling(selectedBilling).
        public FrontDesk_Billing_PaymentUI(BillingInfo billing)
        {
            InitializeComponent();
            UiPolish.Apply(this);

            selectedBilling = billing;
            AddChargeControls();
            btnVerifyFee.Click += (s, e) => VerifyReservationFee();

            // Wire the runtime events once.
            this.Load -= BillingForm_Load;
            this.Load += BillingForm_Load;

            btnSearchGuest.Click -= BtnSearchGuest_Click;
            btnSearchGuest.Click += BtnSearchGuest_Click;

            btnConfirmPayment.Click -= BtnConfirmPayment_Click;
            btnConfirmPayment.Click += BtnConfirmPayment_Click;

            btnCancel.Click -= BtnCancel_Click;
            btnCancel.Click += BtnCancel_Click;

            cmbPaymentMethod.SelectedIndexChanged -= PaymentMethod_Changed;
            cmbPaymentMethod.SelectedIndexChanged += PaymentMethod_Changed;

            txtAmountReceived.TextChanged -= AmountReceived_Changed;
            txtAmountReceived.TextChanged += AmountReceived_Changed;

            textBox1.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    SearchCheckedInGuest();
                }
            };
        }

        private void AddChargeControls()
        {
            // Placed inside the existing Charges section; no old control names changed.
            btnAddService = new Button{Text="+ Food / Laundry",Location=new System.Drawing.Point(30,308),
                Size=new System.Drawing.Size(175,34),Font=new System.Drawing.Font("Arial",10F,System.Drawing.FontStyle.Bold),
                BackColor=System.Drawing.Color.FromArgb(224,224,224),UseVisualStyleBackColor=false};
            btnViewServices = new Button{Text="View Add-ons",Location=new System.Drawing.Point(220,308),
                Size=new System.Drawing.Size(155,34),BackColor=System.Drawing.Color.FromArgb(224,224,224),UseVisualStyleBackColor=false};
            lblDepositCredit=new Label{Text="Reservation deposit credited: PHP 0.00",Location=new System.Drawing.Point(410,310),
                Size=new System.Drawing.Size(710,34),Font=new System.Drawing.Font("Arial",11F,System.Drawing.FontStyle.Bold)};
            groupBox1.Controls.AddRange(new Control[]{btnAddService,btnViewServices,lblDepositCredit});
            btnAddService.Click+=(s,e)=>AddServiceCharge();
            btnViewServices.Click+=(s,e)=>ViewServiceCharges();
        }

        private void VerifyReservationFee()
        {
            if (!CurrentUserSession.RequireFrontDesk(this) || selectedBilling == null || PaymentCompleted) return;
            BillingInfo booking = selectedBilling;
            if (booking.ReservationFeeAmount <= 0m ||
                (booking.ReservationFeeStatus != "Unpaid" && booking.ReservationFeeStatus != "Awaiting Verification")) return;
            string method = booking.ReservationFeeMethod;
            string reference = booking.ReservationFeeReference;
            string amount = "PHP " + Money(booking.ReservationFeeAmount);
            if (booking.ReservationFeeStatus == "Awaiting Verification")
            {
                if (MessageBox.Show(this, "Booking #" + booking.ReservationId + "\nReservation fee: " + amount +
                    "\nGCash reference: " + reference + "\n\nVerify the reference, recipient and exact amount in the hotel's GCash account. Mark as paid only if received.",
                    "Verify Existing GCash Transfer", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            }
            else
            {
                using (Form dialog = new Form { Text = "Record Reservation Fee", ClientSize = new System.Drawing.Size(420, 180),
                    StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false, MinimizeBox = false })
                {
                    Label prompt = new Label { Text = "Reservation fee for #" + booking.ReservationId + ": " + amount,
                        Location = new System.Drawing.Point(20, 18), Size = new System.Drawing.Size(380, 35) };
                    ComboBox choices = new ComboBox { Location = new System.Drawing.Point(20, 65), Width = 380,
                        DropDownStyle = ComboBoxStyle.DropDownList };
                    choices.Items.AddRange(new object[] { "Cash", "GCash", "Card" });
                    choices.SelectedIndex = 0;
                    Button ok = new Button { Text = "Continue", DialogResult = DialogResult.OK, Location = new System.Drawing.Point(180, 125), Width = 100 };
                    Button cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new System.Drawing.Point(295, 125), Width = 100 };
                    dialog.Controls.AddRange(new Control[] { prompt, choices, ok, cancel });
                    dialog.AcceptButton = ok; dialog.CancelButton = cancel;
                    if (dialog.ShowDialog(this) != DialogResult.OK) return;
                    method = choices.Text;
                }
                reference = null;
                if (method == "GCash")
                {
                    reference = PaymentUiDialogs.RequestGcCashReference(this, booking.ReservationFeeAmount, "Reservation fee");
                    if (reference == null) return;
                }
                else if (MessageBox.Show(this, "Have you received and verified " + amount + " by " + method + " for this reservation fee?",
                    "Verify Reservation Fee", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            }
            try
            {
                enhancements.VerifyCheckedInReservationFee(booking.ReservationId, booking.ReservationFeeAmount,
                    booking.ReservationFeeStatus, method, reference, CurrentUserSession.Username);
                selectedBilling = Operations.GetCheckedInBillingByReservationId(booking.ReservationId);
                DisplayBilling();
                MessageBox.Show(this, "Reservation fee recorded. Checkout balance has been recalculated.", "Reservation Fee");
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Reservation Fee Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void AddServiceCharge()
        {
            if(selectedBilling==null){MessageBox.Show("Select a checked-in guest first.","Service Add-ons");return;}
            using(Form dialog=new Form{Text="Beyond Just Place - Food / Laundry",ClientSize=new System.Drawing.Size(500,290),
                BackColor=System.Drawing.Color.FromArgb(241,239,249),StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog})
            {
                ComboBox service=new ComboBox{Location=new System.Drawing.Point(155,30),Width=300,DropDownStyle=ComboBoxStyle.DropDownList};
                service.Items.AddRange(new object[]{"Food","Laundry"});service.SelectedIndex=0;
                NumericUpDown quantity=new NumericUpDown{Location=new System.Drawing.Point(155,88),Width=300,Minimum=1,Maximum=100,Value=1};
                NumericUpDown price=new NumericUpDown{Location=new System.Drawing.Point(155,146),Width=300,Minimum=0,Maximum=100000,DecimalPlaces=2,ThousandsSeparator=true};
                Button save=new Button{Text="Add Charge",Location=new System.Drawing.Point(155,210),Size=new System.Drawing.Size(135,40),DialogResult=DialogResult.OK};
                Button cancel=new Button{Text="Cancel",Location=new System.Drawing.Point(320,210),Size=new System.Drawing.Size(130,40),DialogResult=DialogResult.Cancel};
                dialog.Controls.AddRange(new Control[]{
                    new Label{Text="Service",Location=new System.Drawing.Point(22,30),Size=new System.Drawing.Size(110,26)},
                    new Label{Text="Quantity",Location=new System.Drawing.Point(22,88),Size=new System.Drawing.Size(110,26)},
                    new Label{Text="Unit Price (PHP)",Location=new System.Drawing.Point(22,146),Size=new System.Drawing.Size(130,26)},
                    service,quantity,price,save,cancel});
                dialog.AcceptButton=save;dialog.CancelButton=cancel;
                if(dialog.ShowDialog(this)!=DialogResult.OK)return;
                try
                {
                    enhancements.AddServiceCharge(selectedBilling.ReservationId,service.Text,(int)quantity.Value,price.Value);
                    int id=selectedBilling.ReservationId;
                    selectedBilling=Operations.GetCheckedInBillingByReservationId(id);
                    DisplayBilling();
                    MessageBox.Show("Add-on saved. Grand total has been recalculated.","Service Charges",MessageBoxButtons.OK,MessageBoxIcon.Information);
                }
                catch(Exception ex){MessageBox.Show(ex.Message,"Service Charges",MessageBoxButtons.OK,MessageBoxIcon.Error);}
            }
        }

        private void ViewServiceCharges()
        {
            if(selectedBilling==null)return;
            using(Form dialog=new Form{Text="Beyond Just Place - Itemized Add-ons",Width=870,Height=430,StartPosition=FormStartPosition.CenterParent})
            {
                DataGridView table=new DataGridView{Dock=DockStyle.Fill,ReadOnly=true,AllowUserToAddRows=false,
                    AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,DataSource=enhancements.GetServiceCharges(selectedBilling.ReservationId)};
                dialog.Controls.Add(table);dialog.ShowDialog(this);
            }
        }

        private void BillingForm_Load(object sender, EventArgs e)
        {
            cmbPaymentMethod.Items.Clear();
            cmbPaymentMethod.Items.AddRange(
                new object[] { "Cash", "GCash", "Card" });

            cmbPaymentMethod.SelectedIndex = -1;

            if (selectedBilling != null)
                textBox1.Text = "#" + selectedBilling.ReservationId;

            DisplayBilling();
        }

        private void BtnSearchGuest_Click(object sender, EventArgs e)
        {
            SearchCheckedInGuest();
        }

        private void SearchCheckedInGuest()
        {
            string keyword = textBox1.Text.Trim();
            selectedBilling = null;
            PaymentCompleted = false;
            DisplayBilling();

            if (keyword.Length == 0)
            {
                MessageBox.Show(
                    "Enter a guest name or reservation ID.",
                    "Search Guest",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            try
            {
                BillingInfo result = Operations.GetCheckedInBilling(keyword);

                if (result == null)
                {
                    selectedBilling = null;
                    PaymentCompleted = false;

                    DisplayBilling();

                    MessageBox.Show(
                        "No checked-in reservation found for that search.",
                        "Search Guest",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                selectedBilling = result;
                PaymentCompleted = false;

                cmbPaymentMethod.SelectedIndex = -1;

                DisplayBilling();
                if (selectedBilling.CheckOutDate.HasValue &&
                    selectedBilling.CheckOutDate.Value.Date != DateTime.Today)
                {
                    MessageBox.Show(this,
                        "Checkout is available only on the scheduled date: " +
                        selectedBilling.CheckOutDate.Value.ToString("MMM dd, yyyy h:mm tt") +
                        ". Today is " + DateTime.Today.ToString("MMM dd, yyyy h:mm tt") + ".",
                        "Checkout Date Restriction", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Guest Search Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DisplayBilling()
        {
            bool hasGuest = selectedBilling != null;

            btnConfirmPayment.Enabled =
                hasGuest && !PaymentCompleted && selectedBilling.CheckOutDate.HasValue &&
                selectedBilling.CheckOutDate.Value.Date == DateTime.Today &&
                selectedBilling.ReservationFeeStatus != "Awaiting Verification";
            btnVerifyFee.Enabled = hasGuest && !PaymentCompleted && selectedBilling.ReservationFeeAmount > 0m &&
                (selectedBilling.ReservationFeeStatus == "Unpaid" || selectedBilling.ReservationFeeStatus == "Awaiting Verification");

            lblReservationIDOutput.Text =
                hasGuest
                    ? selectedBilling.ReservationId.ToString()
                    : "Output";

            lblGuestNameOutput.Text =
                hasGuest
                    ? selectedBilling.GuestName
                    : "Output";

            lblRoomOutput.Text =
                hasGuest
                    ? selectedBilling.RoomNumber
                    : "Output";

            lblStayOutput.Text =
                hasGuest
                    ? selectedBilling.StayDays + " night(s)"
                    : "Output";

            // Existing Designer names are kept.
            label3.Text =
                hasGuest && selectedBilling.CheckInDate.HasValue
                    ? selectedBilling.CheckInDate.Value
                        .ToString("MMM dd, yyyy h:mm tt")
                    : "Output";

            lblCheckOutOutput.Text =
                hasGuest && selectedBilling.CheckOutDate.HasValue
                    ? selectedBilling.CheckOutDate.Value
                        .ToString("MMM dd, yyyy h:mm tt")
                    : "Output";

            label5.Text =
                hasGuest
                    ? selectedBilling.ReservationStatus
                    : "Output";

            lblRoomChargesRate.Text =
                hasGuest
                    ? Money(selectedBilling.RoomRate)
                    : "0.00";

            lblRoomChargesQty.Text =
                hasGuest
                    ? selectedBilling.StayDays.ToString()
                    : "0";

            lblRoomChargesAmount.Text =
                hasGuest
                    ? Money(selectedBilling.RoomCharges)
                    : "0.00";

            lblOtherChargesRate.Text =
                hasGuest
                    ? Money(selectedBilling.OtherCharges)
                    : "0.00";

            lblOtherChargesQty.Text =
                hasGuest && selectedBilling.OtherCharges > 0m
                    ? "1"
                    : "0";

            lblOtherChargesAmount.Text =
                hasGuest
                    ? Money(selectedBilling.OtherCharges)
                    : "0.00";

            lblTotalBill.Text =
                hasGuest
                    ? "PHP " + Money(selectedBilling.TotalBill)
                    : "PHP 0.00";

            lblPaymentAmountOutput.Text = lblTotalBill.Text;
            if(lblDepositCredit!=null)
                lblDepositCredit.Text = hasGuest
                    ? "Fee: PHP " + Money(selectedBilling.ReservationFeeAmount) + " | Paid: PHP " + Money(selectedBilling.DepositPaid) +
                        " | " + selectedBilling.ReservationFeeStatus
                    : "Reservation fee paid: PHP 0.00";
            if(btnAddService!=null)btnAddService.Enabled=hasGuest && !PaymentCompleted;
            if(btnViewServices!=null)btnViewServices.Enabled=hasGuest;

            cmbPaymentMethod.Enabled = hasGuest;
            txtAmountReceived.Enabled = hasGuest;

            if (!hasGuest)
            {
                cmbPaymentMethod.SelectedIndex = -1;
                txtAmountReceived.Text = "0.00";
                txtAmountReceived.ReadOnly = false;
                lblChangeOutput.Text = "PHP 0.00";
                return;
            }

            PaymentMethod_Changed(this, EventArgs.Empty);
        }

        private static string Money(decimal value)
        {
            return value.ToString(
                "N2",
                CultureInfo.CurrentCulture);
        }

        private void PaymentMethod_Changed(
            object sender,
            EventArgs e)
        {
            if (selectedBilling == null)
                return;

            bool isCash =
                cmbPaymentMethod.Text == "Cash";

            txtAmountReceived.ReadOnly = !isCash;

            if (!isCash &&
                cmbPaymentMethod.SelectedIndex >= 0)
            {
                txtAmountReceived.Text =
                    Money(selectedBilling.TotalBill);
            }
            else
            {
                txtAmountReceived.Text = "0.00";
            }

            UpdateChange();
        }

        private void AmountReceived_Changed(
            object sender,
            EventArgs e)
        {
            UpdateChange();
        }

        private bool TryGetAmountReceived(
            out decimal amount)
        {
            return decimal.TryParse(
                txtAmountReceived.Text.Trim(),
                NumberStyles.Currency,
                CultureInfo.CurrentCulture,
                out amount);
        }

        private void UpdateChange()
        {
            decimal received;

            if (selectedBilling == null ||
                !TryGetAmountReceived(out received) ||
                received < 0m)
            {
                lblChangeOutput.Text = "PHP 0.00";
                return;
            }

            decimal change =
                cmbPaymentMethod.Text == "Cash"
                    ? Math.Max(
                        0m,
                        received - selectedBilling.TotalBill)
                    : 0m;

            lblChangeOutput.Text =
                "PHP " + Money(change);
        }

        private async void BtnConfirmPayment_Click(
            object sender,
            EventArgs e)
        {
            if (!CurrentUserSession.RequireFrontDesk(this)) return;
            if (PaymentCompleted)
                return;

            if (selectedBilling == null)
            {
                MessageBox.Show(
                    "Search for a checked-in guest first.",
                    "Payment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            try
            {
                if (!selectedBilling.CheckOutDate.HasValue)
                    throw new InvalidOperationException("Scheduled checkout date is missing. Reload the reservation.");
                FrontDeskOperationsService.RequireScheduledCheckoutDate(
                    selectedBilling.CheckOutDate.Value, DateTime.Today);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "Checkout Date Restriction",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedBilling.ReservationFeeStatus == "Awaiting Verification")
            {
                MessageBox.Show(this, "Verify the submitted reservation fee first to avoid collecting it twice.", "Reservation Fee");
                return;
            }
            if (cmbPaymentMethod.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Choose Cash, GCash, or Card.",
                    "Payment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            if (selectedBilling.TotalBill == 0m && cmbPaymentMethod.Text != "Cash")
            {
                MessageBox.Show(this, "No remaining balance. Select Cash with PHP 0.00 to complete checkout without another transfer.", "No Balance Due");
                return;
            }

            decimal received;

            if (!TryGetAmountReceived(out received) ||
                received < 0m)
            {
                MessageBox.Show(
                    "Enter a valid payment amount.",
                    "Payment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            if (cmbPaymentMethod.Text == "Cash" &&
                received < selectedBilling.TotalBill)
            {
                MessageBox.Show(
                    "Cash received must cover the total bill.",
                    "Payment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            if (cmbPaymentMethod.Text != "Cash" &&
                received != selectedBilling.TotalBill)
            {
                MessageBox.Show(
                    "GCash or Card must be confirmed for the full bill amount.",
                    "Payment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            string warning =
                cmbPaymentMethod.Text == "Cash"
                    ? "Confirm that you received the cash?"
                    : "Confirm that the GCash/Card payment was received " +
                      "and verified outside this application?";

            DialogResult response =
                MessageBox.Show(
                    warning +
                    "\n\nGuest: " +
                    selectedBilling.GuestName +
                    "\nReservation ID: " +
                    selectedBilling.ReservationId +
                    "\nReservation fee paid: PHP " + Money(selectedBilling.DepositPaid) +
                    "\nCheckout balance: PHP " +
                    Money(selectedBilling.TotalBill) +
                    "\nMethod: " +
                    cmbPaymentMethod.Text,
                    "Confirm Payment and Check-Out",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (response != DialogResult.Yes)
                return;

            string gcashReference=null;
            if(cmbPaymentMethod.Text=="GCash")
            {
                gcashReference=PaymentUiDialogs.RequestGcCashReference(this,selectedBilling.TotalBill,"Checkout balance (after reservation fee credit)");
                if(gcashReference==null)return;
            }

            btnConfirmPayment.Enabled = false;

            PaymentReceiptInfo paymentReceipt;

            try
            {
                string processedBy =
                    string.IsNullOrWhiteSpace(
                        CurrentUserSession.Username)
                        ? "Front Desk"
                        : CurrentUserSession.Username;

                paymentReceipt =
                    Operations.CompleteCheckout(
                        selectedBilling,
                        cmbPaymentMethod.Text,
                        received,
                        processedBy,
                        gcashReference);

                PaymentCompleted = true;
                selectedBilling.ReservationStatus =
                    "Checked Out";
            }
            catch (Exception ex)
            {
                btnConfirmPayment.Enabled = true;

                MessageBox.Show(
                    ex.Message,
                    "Payment Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            // Payment is already committed at this point.
            // Receipt/email failures must not undo checkout.
            string receiptPath = null;
            string receiptHtml = null;
            string receiptMessage = "";
            string emailMessage = "";

            try
            {
                HotelReceiptService receiptService =
                    new HotelReceiptService();

                receiptHtml =
                    receiptService.BuildReceiptHtml(
                        selectedBilling,
                        paymentReceipt);

                receiptPath =
                    receiptService.SaveReceiptFile(
                        selectedBilling,
                        paymentReceipt);

                receiptMessage =
                    "Receipt saved:\n" + receiptPath;
            }
            catch (Exception ex)
            {
                receiptMessage =
                    "Receipt file could not be created: " +
                    ex.Message;
            }

            if (string.IsNullOrWhiteSpace(
                selectedBilling.GuestEmail))
            {
                emailMessage =
                    "No email was sent because this guest " +
                    "has no email address saved.";
            }
            else if (string.IsNullOrWhiteSpace(
                receiptHtml))
            {
                emailMessage =
                    "Email was skipped because the receipt " +
                    "could not be generated.";
            }
            else
            {
                try
                {
                    EmailJsReceiptService emailService =
                        new EmailJsReceiptService();

                    await emailService.SendReceiptAsync(
                        selectedBilling.GuestEmail,
                        selectedBilling.GuestName,
                        paymentReceipt.ReceiptNumber,
                        receiptHtml);

                    emailMessage =
                        "Receipt emailed to: " +
                        selectedBilling.GuestEmail;
                }
                catch (Exception ex)
                {
                    emailMessage =
                        "Checkout succeeded, but the receipt email " +
                        "was not sent.\n" +
                        ex.Message;
                }
            }

            MessageBox.Show(
                "Payment saved and guest checked out successfully.\n\n" +
                "Receipt No.: " +
                paymentReceipt.ReceiptNumber +
                "\n" +
                receiptMessage +
                "\n\n" +
                emailMessage,
                "Payment Completed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            if (!string.IsNullOrWhiteSpace(receiptPath))
            {
                DialogResult printNow =
                    MessageBox.Show(
                        "Open the hotel receipt now?\n\n" +
                        "It will open in your browser. " +
                        "Use Ctrl+P to print it or choose " +
                        "Microsoft Print to PDF.",
                        "Print Receipt",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                if (printNow == DialogResult.Yes)
                {
                    try
                    {
                        new HotelReceiptService()
                            .OpenReceiptForPrinting(
                                receiptPath);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Receipt was saved, but could not be opened:\n" +
                            ex.Message,
                            "Receipt",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                }
            }

            FrontDeskDashboard dashboard =
                MdiParent as FrontDeskDashboard;

            if (dashboard != null)
            {
                dashboard.ShowDashboard();
            }
            else
            {
                Close();
            }
        }

        private void BtnCancel_Click(
            object sender,
            EventArgs e)
        {
            FrontDeskDashboard dashboard =
                MdiParent as FrontDeskDashboard;

            if (dashboard != null)
            {
                dashboard.ShowDashboard();
            }
            else
            {
                Close();
            }
        }
    }
}
