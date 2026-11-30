using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class GuestBookingDetailsForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel header;
        private Label lblBrand;
        private Label lblHeaderSubtitle;
        private Button btnBack;
        private Panel footer;
        private Label lblFooterNote;
        private Button btnSubmit;
        private SplitContainer split;
        private Panel roomSummary;
        private Panel guestPanel;
        private Label lblRoomTitle;
        private PictureBox photo;
        private Label lblSpecs;
        private Label lblDescription;
        private Label lblDates;
        private Label lblRoomsHeading;
        private ListBox lbRooms;
        private Label lblCost;
        private Label lblDeposit;
        private Label lblBeds;
        private Label lblGuestHeading;
        private Label lblGuestHelper;
        private Label lblTxtName;
        private TextBox txtName;
        private Label lblTxtContact;
        private TextBox txtContact;
        private Label lblTxtEmail;
        private TextBox txtEmail;
        private Label lblTxtAddress;
        private TextBox txtAddress;
        private Label lblCmbIdType;
        private ComboBox cmbIdType;
        private Label lblTxtIdNumber;
        private TextBox txtIdNumber;
        private Label lblTxtRequest;
        private TextBox txtRequest;
        private CheckBox chkConsent;
        private Label lblPaymentMethod;
        private ComboBox cmbPaymentMethod;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.header = new Panel();
            this.lblBrand = new Label();
            this.lblHeaderSubtitle = new Label();
            this.btnBack = new Button();
            this.footer = new Panel();
            this.lblFooterNote = new Label();
            this.btnSubmit = new Button();
            this.split = new SplitContainer();
            this.roomSummary = new Panel();
            this.guestPanel = new Panel();
            this.lblRoomTitle = new Label();
            this.photo = new PictureBox();
            this.lblSpecs = new Label();
            this.lblDescription = new Label();
            this.lblDates = new Label();
            this.lblRoomsHeading = new Label();
            this.lbRooms = new ListBox();
            this.lblCost = new Label();
            this.lblDeposit = new Label();
            this.lblBeds = new Label();
            this.lblGuestHeading = new Label();
            this.lblGuestHelper = new Label();
            this.lblTxtName = new Label();
            this.txtName = new TextBox();
            this.lblTxtContact = new Label();
            this.txtContact = new TextBox();
            this.lblTxtEmail = new Label();
            this.txtEmail = new TextBox();
            this.lblTxtAddress = new Label();
            this.txtAddress = new TextBox();
            this.lblCmbIdType = new Label();
            this.cmbIdType = new ComboBox();
            this.lblTxtIdNumber = new Label();
            this.txtIdNumber = new TextBox();
            this.lblTxtRequest = new Label();
            this.txtRequest = new TextBox();
            this.chkConsent = new CheckBox();
            this.lblPaymentMethod = new Label();
            this.cmbPaymentMethod = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.split)).BeginInit();
            this.split.Panel1.SuspendLayout();
            this.split.Panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.photo)).BeginInit();
            this.SuspendLayout();

            // header
            this.header.Name = "header";
            this.header.Dock = DockStyle.Top;
            this.header.Size = new Size(1460, 92);
            this.header.BackColor = Color.FromArgb(255, 90, 77);

            // lblBrand
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Text = "BEYOND JUST PLACE";
            this.lblBrand.ForeColor = Color.White;
            this.lblBrand.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            this.lblBrand.Location = new Point(36, 10);
            this.lblBrand.Size = new Size(660, 45);
            this.lblBrand.AutoSize = false;

            // lblHeaderSubtitle
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Text = "STEP 2 OF 2  •  RESERVATION DETAILS";
            this.lblHeaderSubtitle.ForeColor = Color.FromArgb(255,238,235);
            this.lblHeaderSubtitle.Font = new Font("Segoe UI", 10F);
            this.lblHeaderSubtitle.Location = new Point(39, 56);
            this.lblHeaderSubtitle.Size = new Size(660, 26);
            this.lblHeaderSubtitle.AutoSize = false;

            // btnBack
            this.btnBack.Name = "btnBack";
            this.btnBack.Text = "←  Back to rooms";
            this.btnBack.Location = new Point(1160, 23);
            this.btnBack.Size = new Size(220, 43);
            this.btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnBack.BackColor = Color.White;
            this.btnBack.ForeColor = Color.FromArgb(255, 90, 77);
            this.btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnBack.FlatStyle = FlatStyle.Flat;
            this.btnBack.UseVisualStyleBackColor = false;

            // footer
            this.footer.Name = "footer";
            this.footer.Dock = DockStyle.Bottom;
            this.footer.Size = new Size(1460, 88);
            this.footer.BackColor = Color.White;

            // lblFooterNote
            this.lblFooterNote.Name = "lblFooterNote";
            this.lblFooterNote.Text = "GCash reservation fee required. Your booking stays Pending until the hotel confirms it.";
            this.lblFooterNote.Location = new Point(35, 22);
            this.lblFooterNote.Size = new Size(880, 44);
            this.lblFooterNote.Font = new Font("Segoe UI", 10F);
            this.lblFooterNote.ForeColor = Color.FromArgb(100, 99, 117);
            this.lblFooterNote.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
            this.lblFooterNote.AutoSize = false;

            // btnSubmit
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Text = "Submit reservation  →";
            this.btnSubmit.Location = new Point(1125, 21);
            this.btnSubmit.Size = new Size(280, 47);
            this.btnSubmit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnSubmit.BackColor = Color.FromArgb(255, 90, 77);
            this.btnSubmit.ForeColor = Color.White;
            this.btnSubmit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnSubmit.FlatStyle = FlatStyle.Flat;
            this.btnSubmit.UseVisualStyleBackColor = false;

            // split
            this.split.Name = "split";
            this.split.Dock = DockStyle.Fill;
            this.split.Size = new Size(1460, 700);
            this.split.SplitterWidth = 8;
            this.split.SplitterDistance = 675;
            this.split.BackColor = Color.FromArgb(246, 246, 250);

            // roomSummary
            this.roomSummary.Name = "roomSummary";
            this.roomSummary.Dock = DockStyle.Fill;
            this.roomSummary.BackColor = Color.White;
            this.roomSummary.AutoScroll = true;
            this.roomSummary.Padding = new Padding(20);
            this.roomSummary.AutoScrollMinSize = new Size(0, 775);

            // guestPanel
            this.guestPanel.Name = "guestPanel";
            this.guestPanel.Dock = DockStyle.Fill;
            this.guestPanel.BackColor = Color.White;
            this.guestPanel.AutoScroll = true;
            this.guestPanel.Padding = new Padding(20);
            this.guestPanel.AutoScrollMinSize = new Size(0, 910);

            // lblRoomTitle
            this.lblRoomTitle.Name = "lblRoomTitle";
            this.lblRoomTitle.Text = "Selected accommodation";
            this.lblRoomTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblRoomTitle.ForeColor = Color.FromArgb(39, 37, 55);
            this.lblRoomTitle.Location = new Point(19, 12);
            this.lblRoomTitle.Size = new Size(590, 43);
            this.lblRoomTitle.AutoSize = false;
            this.lblRoomTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // photo
            this.photo.Name = "photo";
            this.photo.Location = new Point(19, 60);
            this.photo.Size = new Size(590, 265);
            this.photo.SizeMode = PictureBoxSizeMode.Zoom;
            this.photo.BackColor = Color.FromArgb(235, 233, 253);
            this.photo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // lblSpecs
            this.lblSpecs.Name = "lblSpecs";
            this.lblSpecs.Text = "";
            this.lblSpecs.Font = new Font("Segoe UI", 10F);
            this.lblSpecs.ForeColor = Color.FromArgb(39, 37, 55);
            this.lblSpecs.Location = new Point(20, 341);
            this.lblSpecs.Size = new Size(590, 30);
            this.lblSpecs.AutoSize = false;

            // lblDescription
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Text = "";
            this.lblDescription.Font = new Font("Segoe UI", 10F);
            this.lblDescription.ForeColor = Color.FromArgb(100, 99, 117);
            this.lblDescription.Location = new Point(20, 377);
            this.lblDescription.Size = new Size(590, 57);
            this.lblDescription.AutoSize = false;
            this.lblDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // lblDates
            this.lblDates.Name = "lblDates";
            this.lblDates.Text = "";
            this.lblDates.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblDates.ForeColor = Color.FromArgb(39, 37, 55);
            this.lblDates.Location = new Point(20, 440);
            this.lblDates.Size = new Size(590, 33);
            this.lblDates.AutoSize = false;

            // lblRoomsHeading
            this.lblRoomsHeading.Name = "lblRoomsHeading";
            this.lblRoomsHeading.Text = "Selected room numbers";
            this.lblRoomsHeading.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblRoomsHeading.ForeColor = Color.FromArgb(39, 37, 55);
            this.lblRoomsHeading.Location = new Point(20, 478);
            this.lblRoomsHeading.Size = new Size(570, 25);
            this.lblRoomsHeading.AutoSize = false;

            // lbRooms
            this.lbRooms.Name = "lbRooms";
            this.lbRooms.Location = new Point(20, 508);
            this.lbRooms.Size = new Size(590, 103);
            this.lbRooms.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lbRooms.BorderStyle = BorderStyle.FixedSingle;
            this.lbRooms.Font = new Font("Segoe UI", 10F);

            // lblCost
            this.lblCost.Name = "lblCost";
            this.lblCost.Text = "";
            this.lblCost.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblCost.ForeColor = Color.FromArgb(39, 37, 55);
            this.lblCost.Location = new Point(20, 620);
            this.lblCost.Size = new Size(590, 42);
            this.lblCost.AutoSize = false;

            // lblDeposit
            this.lblDeposit.Name = "lblDeposit";
            this.lblDeposit.Text = "";
            this.lblDeposit.Font = new Font("Segoe UI", 10F);
            this.lblDeposit.ForeColor = Color.FromArgb(100, 99, 117);
            this.lblDeposit.Location = new Point(20, 662);
            this.lblDeposit.Size = new Size(590, 35);
            this.lblDeposit.AutoSize = false;

            // lblBeds
            this.lblBeds.Name = "lblBeds";
            this.lblBeds.Text = "";
            this.lblBeds.Font = new Font("Segoe UI", 10F);
            this.lblBeds.ForeColor = Color.FromArgb(39, 37, 55);
            this.lblBeds.Location = new Point(20, 701);
            this.lblBeds.Size = new Size(590, 32);
            this.lblBeds.AutoSize = false;

            // lblGuestHeading
            this.lblGuestHeading.Name = "lblGuestHeading";
            this.lblGuestHeading.Text = "Your guest information";
            this.lblGuestHeading.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            this.lblGuestHeading.ForeColor = Color.FromArgb(39, 37, 55);
            this.lblGuestHeading.Location = new Point(24, 15);
            this.lblGuestHeading.Size = new Size(590, 47);
            this.lblGuestHeading.AutoSize = false;

            // lblGuestHelper
            this.lblGuestHelper.Name = "lblGuestHelper";
            this.lblGuestHelper.Text = "Enter the primary guest's details. Your room selection is already saved above.";
            this.lblGuestHelper.Font = new Font("Segoe UI", 10F);
            this.lblGuestHelper.ForeColor = Color.FromArgb(100, 99, 117);
            this.lblGuestHelper.Location = new Point(24, 65);
            this.lblGuestHelper.Size = new Size(590, 39);
            this.lblGuestHelper.AutoSize = false;

            // lblTxtName
            this.lblTxtName.Name = "lblTxtName";
            this.lblTxtName.Text = "Full name *";
            this.lblTxtName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblTxtName.ForeColor = Color.FromArgb(39, 37, 55);
            this.lblTxtName.Location = new Point(25, 116);
            this.lblTxtName.Size = new Size(560, 28);
            this.lblTxtName.AutoSize = false;
            this.lblTxtName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // txtName
            this.txtName.Name = "txtName";
            this.txtName.Location = new Point(25, 144);
            this.txtName.Size = new Size(560, 35);
            this.txtName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtName.Font = new Font("Segoe UI", 11F);
            this.txtName.BorderStyle = BorderStyle.FixedSingle;
            this.txtName.MaxLength = 254;

            // lblTxtContact
            this.lblTxtContact.Name = "lblTxtContact";
            this.lblTxtContact.Text = "Contact number *";
            this.lblTxtContact.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblTxtContact.ForeColor = Color.FromArgb(39, 37, 55);
            this.lblTxtContact.Location = new Point(25, 193);
            this.lblTxtContact.Size = new Size(560, 28);
            this.lblTxtContact.AutoSize = false;
            this.lblTxtContact.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // txtContact
            this.txtContact.Name = "txtContact";
            this.txtContact.Location = new Point(25, 221);
            this.txtContact.Size = new Size(560, 35);
            this.txtContact.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtContact.Font = new Font("Segoe UI", 11F);
            this.txtContact.BorderStyle = BorderStyle.FixedSingle;
            this.txtContact.MaxLength = 50;

            // lblTxtEmail
            this.lblTxtEmail.Name = "lblTxtEmail";
            this.lblTxtEmail.Text = "Email address *";
            this.lblTxtEmail.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblTxtEmail.ForeColor = Color.FromArgb(39, 37, 55);
            this.lblTxtEmail.Location = new Point(25, 270);
            this.lblTxtEmail.Size = new Size(560, 28);
            this.lblTxtEmail.AutoSize = false;
            this.lblTxtEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // txtEmail
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Location = new Point(25, 298);
            this.txtEmail.Size = new Size(560, 35);
            this.txtEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtEmail.Font = new Font("Segoe UI", 11F);
            this.txtEmail.BorderStyle = BorderStyle.FixedSingle;
            this.txtEmail.MaxLength = 254;

            // lblTxtAddress
            this.lblTxtAddress.Name = "lblTxtAddress";
            this.lblTxtAddress.Text = "Home address";
            this.lblTxtAddress.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblTxtAddress.ForeColor = Color.FromArgb(39, 37, 55);
            this.lblTxtAddress.Location = new Point(25, 347);
            this.lblTxtAddress.Size = new Size(560, 28);
            this.lblTxtAddress.AutoSize = false;
            this.lblTxtAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // txtAddress
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Location = new Point(25, 375);
            this.txtAddress.Size = new Size(560, 35);
            this.txtAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtAddress.Font = new Font("Segoe UI", 11F);
            this.txtAddress.BorderStyle = BorderStyle.FixedSingle;
            this.txtAddress.MaxLength = 500;

            // lblCmbIdType
            this.lblCmbIdType.Name = "lblCmbIdType";
            this.lblCmbIdType.Text = "ID type *";
            this.lblCmbIdType.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblCmbIdType.ForeColor = Color.FromArgb(39, 37, 55);
            this.lblCmbIdType.Location = new Point(25, 424);
            this.lblCmbIdType.Size = new Size(560, 28);
            this.lblCmbIdType.AutoSize = false;
            this.lblCmbIdType.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // cmbIdType
            this.cmbIdType.Name = "cmbIdType";
            this.cmbIdType.Location = new Point(25, 452);
            this.cmbIdType.Size = new Size(560, 35);
            this.cmbIdType.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.cmbIdType.Font = new Font("Segoe UI", 11F);
            this.cmbIdType.DropDownStyle = ComboBoxStyle.DropDownList;

            // lblTxtIdNumber
            this.lblTxtIdNumber.Name = "lblTxtIdNumber";
            this.lblTxtIdNumber.Text = "ID number *";
            this.lblTxtIdNumber.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblTxtIdNumber.ForeColor = Color.FromArgb(39, 37, 55);
            this.lblTxtIdNumber.Location = new Point(25, 501);
            this.lblTxtIdNumber.Size = new Size(560, 28);
            this.lblTxtIdNumber.AutoSize = false;
            this.lblTxtIdNumber.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // txtIdNumber
            this.txtIdNumber.Name = "txtIdNumber";
            this.txtIdNumber.Location = new Point(25, 529);
            this.txtIdNumber.Size = new Size(560, 35);
            this.txtIdNumber.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtIdNumber.Font = new Font("Segoe UI", 11F);
            this.txtIdNumber.BorderStyle = BorderStyle.FixedSingle;
            this.txtIdNumber.MaxLength = 100;

            // lblTxtRequest
            this.lblTxtRequest.Name = "lblTxtRequest";
            this.lblTxtRequest.Text = "Special requests (optional)";
            this.lblTxtRequest.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblTxtRequest.ForeColor = Color.FromArgb(39, 37, 55);
            this.lblTxtRequest.Location = new Point(25, 578);
            this.lblTxtRequest.Size = new Size(560, 28);
            this.lblTxtRequest.AutoSize = false;
            this.lblTxtRequest.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // txtRequest
            this.txtRequest.Name = "txtRequest";
            this.txtRequest.Location = new Point(25, 606);
            this.txtRequest.Size = new Size(560, 35);
            this.txtRequest.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtRequest.Font = new Font("Segoe UI", 11F);
            this.txtRequest.BorderStyle = BorderStyle.FixedSingle;
            this.txtRequest.MaxLength = 1000;

            // Guest reservations require a GCash reference, subject to staff verification.
            this.lblPaymentMethod.Name="lblPaymentMethod";
            this.lblPaymentMethod.Text="Reservation fee payment";
            this.lblPaymentMethod.Font=new Font("Segoe UI",10F,FontStyle.Bold);
            this.lblPaymentMethod.Location=new Point(25,655);
            this.lblPaymentMethod.Size=new Size(560,28);
            this.cmbPaymentMethod.Name="cmbPaymentMethod";
            this.cmbPaymentMethod.Location=new Point(25,684);
            this.cmbPaymentMethod.Size=new Size(560,33);
            this.cmbPaymentMethod.Anchor=AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right;
            this.cmbPaymentMethod.DropDownStyle=ComboBoxStyle.DropDownList;
            this.cmbPaymentMethod.Items.AddRange(new object[]{"GCash - submit reference for verification"});
            this.cmbPaymentMethod.SelectedIndex=0;
            this.cmbPaymentMethod.Enabled=false;

            // chkConsent
            this.chkConsent.Name = "chkConsent";
            this.chkConsent.Text = "I understand this reservation stays Pending until the hotel confirms it; GCash receipts are staff-verified.";
            this.chkConsent.Font = new Font("Segoe UI", 9.3F);
            this.chkConsent.ForeColor = Color.FromArgb(39, 37, 55);
            this.chkConsent.AutoSize = false;
            this.chkConsent.Location = new Point(25, 754);
            this.chkConsent.Size = new Size(560, 64);
            this.chkConsent.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;

            this.header.Controls.Add(this.lblBrand);
            this.header.Controls.Add(this.lblHeaderSubtitle);
            this.header.Controls.Add(this.btnBack);
            this.footer.Controls.Add(this.lblFooterNote);
            this.footer.Controls.Add(this.btnSubmit);
            this.split.Panel1.Controls.Add(this.roomSummary);
            this.split.Panel2.Controls.Add(this.guestPanel);
            this.roomSummary.Controls.Add(this.lblRoomTitle);
            this.roomSummary.Controls.Add(this.photo);
            this.roomSummary.Controls.Add(this.lblSpecs);
            this.roomSummary.Controls.Add(this.lblDescription);
            this.roomSummary.Controls.Add(this.lblDates);
            this.roomSummary.Controls.Add(this.lblRoomsHeading);
            this.roomSummary.Controls.Add(this.lbRooms);
            this.roomSummary.Controls.Add(this.lblCost);
            this.roomSummary.Controls.Add(this.lblDeposit);
            this.roomSummary.Controls.Add(this.lblBeds);
            this.guestPanel.Controls.Add(this.lblGuestHeading);
            this.guestPanel.Controls.Add(this.lblGuestHelper);
            this.guestPanel.Controls.Add(this.lblTxtName);
            this.guestPanel.Controls.Add(this.txtName);
            this.guestPanel.Controls.Add(this.lblTxtContact);
            this.guestPanel.Controls.Add(this.txtContact);
            this.guestPanel.Controls.Add(this.lblTxtEmail);
            this.guestPanel.Controls.Add(this.txtEmail);
            this.guestPanel.Controls.Add(this.lblTxtAddress);
            this.guestPanel.Controls.Add(this.txtAddress);
            this.guestPanel.Controls.Add(this.lblCmbIdType);
            this.guestPanel.Controls.Add(this.cmbIdType);
            this.guestPanel.Controls.Add(this.lblTxtIdNumber);
            this.guestPanel.Controls.Add(this.txtIdNumber);
            this.guestPanel.Controls.Add(this.lblTxtRequest);
            this.guestPanel.Controls.Add(this.txtRequest);
            this.guestPanel.Controls.Add(this.chkConsent);
            this.guestPanel.Controls.Add(this.lblPaymentMethod);
            this.guestPanel.Controls.Add(this.cmbPaymentMethod);
            this.Controls.Add(this.split);
            this.Controls.Add(this.footer);
            this.Controls.Add(this.header);
            this.split.Panel1.Padding = new Padding(25, 22, 8, 18);
            this.split.Panel2.Padding = new Padding(8, 22, 25, 18);
            this.cmbIdType.Items.AddRange(new object[] { "National ID", "Passport", "Driver's License", "Student ID", "Other" });
            this.Name = "GuestBookingDetailsForm";
            this.Text = "Beyond Just Place - Reservation Details";
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.Font = new Font("Segoe UI", 10F);
            this.ClientSize = new Size(1460, 880);
            this.MinimumSize = new Size(1020, 700);
            this.BackColor = Color.FromArgb(246, 246, 250);
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterParent;
            this.split.Panel1.ResumeLayout(false);
            this.split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.split)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.photo)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
