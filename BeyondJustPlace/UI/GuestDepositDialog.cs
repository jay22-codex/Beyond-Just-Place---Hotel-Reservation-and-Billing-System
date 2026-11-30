using System;
using System.Configuration;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace UI
{
    public partial class GuestDepositDialog : Form
    {
        public string ReferenceNumber { get; private set; }
        public bool ReferenceSubmitted { get; private set; }
        private bool qrConfigured;

        public GuestDepositDialog()
        {
            InitializeComponent();
            btnSubmit.Click += Submit_Click;
            btnCancel.DialogResult = DialogResult.Cancel;
            CancelButton = btnCancel;
        }

        public GuestDepositDialog(decimal amount) : this()
        {
            lblAmount.Text = "Reservation fee: " + GuestBookingLook.Money(amount);
            string setting = ConfigurationManager.AppSettings["GCashQrImage"];
            if (string.IsNullOrWhiteSpace(setting)) setting = @"PaymentAssets\GCashQR.png";
            string path = Path.IsPathRooted(setting) ? setting :
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, setting);
            qrConfigured = File.Exists(path);
            if (qrConfigured)
            {
                using (Image img = Image.FromFile(path)) qrImage.Image = new Bitmap(img);
            }
            else
            {
                lblCaution.Text = "No authorized hotel GCash QR is configured. Ask hotel staff before attempting payment.";
                btnSubmit.Enabled = false;
            }
        }

        // Cancel, Escape and the title-bar X must never count as a submission.
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!ReferenceSubmitted || DialogResult != DialogResult.OK)
            {
                ReferenceSubmitted = false;
                ReferenceNumber = null;
                DialogResult = DialogResult.Cancel;
            }
            base.OnFormClosing(e);
        }

        private void Submit_Click(object sender, EventArgs e)
        {
            string reference = txtReference.Text.Trim();
            if (!qrConfigured || reference.Length < 6 || reference.Length > 100 ||
                !Regex.IsMatch(reference, @"^[a-zA-Z0-9-]+$"))
            {
                MessageBox.Show(this, "Enter the 6-100 character reference printed on your GCash receipt.",
                    "Reference required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show(this,
                "Submit this GCash receipt reference? The hotel must independently verify the transfer " +
                "before marking the reservation fee Paid.\n\nReference: " + reference,
                "Submit unverified reference", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            ReferenceNumber = reference;
            ReferenceSubmitted = true;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
