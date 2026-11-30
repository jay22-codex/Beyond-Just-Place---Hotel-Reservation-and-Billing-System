using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class WalkInCheckInForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel header;
        private Label lblWalkInHeader;
        private Panel bottom;
        private Button btnCheckIn;
        private Button btnClose;
        private SplitContainer split;
        private GroupBox roomPanel;
        private Panel inputArea;
        private Label lblCheckInDate;
        private DateTimePicker dtpIn;
        private Label lblCheckOutDate;
        private DateTimePicker dtpOut;
        private TextBox txtInTime;
        private TextBox txtOutTime;
        private Label lblInTime;
        private Label lblOutTime;
        private Label lblRoomType;
        private ComboBox cmbRoomType;
        private Label lblRoomCount;
        private NumericUpDown numRoomCount;
        private Label lblAdults;
        private NumericUpDown numAdults;
        private Label lblChildren;
        private NumericUpDown numChildren;
        private Button btnCheck;
        private Button btnRecommended;
        private DataGridView dgvRooms;
        private DataGridViewTextBoxColumn columnRoomNumber;
        private DataGridViewTextBoxColumn columnRoomType;
        private DataGridViewTextBoxColumn columnCapacity;
        private DataGridViewTextBoxColumn columnBedCount;
        private DataGridViewTextBoxColumn columnRate;
        private DataGridViewTextBoxColumn columnDescription;
        private Label lblSelection;
        private GroupBox details;
        private Panel fields;
        private Label lblTxtName;
        private TextBox txtName;
        private Label lblTxtContact;
        private TextBox txtContact;
        private Label lblTxtEmail;
        private TextBox txtEmail;
        private Label lblTxtAddress;
        private TextBox txtAddress;
        private Label lblTxtIdNumber;
        private TextBox txtIdNumber;
        private Label lblTxtNotes;
        private TextBox txtNotes;
        private Label lblIdType;
        private ComboBox cmbIdType;
        private CheckBox chkPhysicalId;
        private Label lblPayment;
        private ComboBox cmbPayment;
        private Label lblPaymentNote;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.header = new Panel();
            this.lblWalkInHeader = new Label();
            this.bottom = new Panel();
            this.btnCheckIn = new Button();
            this.btnClose = new Button();
            this.split = new SplitContainer();
            this.roomPanel = new GroupBox();
            this.inputArea = new Panel();
            this.lblCheckInDate = new Label();
            this.dtpIn = new DateTimePicker();
            this.lblCheckOutDate = new Label();
            this.dtpOut = new DateTimePicker();
            this.txtInTime = new TextBox();
            this.txtOutTime = new TextBox();
            this.lblInTime = new Label();
            this.lblOutTime = new Label();
            this.lblRoomType = new Label();
            this.cmbRoomType = new ComboBox();
            this.lblRoomCount = new Label();
            this.numRoomCount = new NumericUpDown();
            this.lblAdults = new Label();
            this.numAdults = new NumericUpDown();
            this.lblChildren = new Label();
            this.numChildren = new NumericUpDown();
            this.btnCheck = new Button();
            this.btnRecommended = new Button();
            this.dgvRooms = new DataGridView();
            this.columnRoomNumber = new DataGridViewTextBoxColumn();
            this.columnRoomType = new DataGridViewTextBoxColumn();
            this.columnCapacity = new DataGridViewTextBoxColumn();
            this.columnBedCount = new DataGridViewTextBoxColumn();
            this.columnRate = new DataGridViewTextBoxColumn();
            this.columnDescription = new DataGridViewTextBoxColumn();
            this.lblSelection = new Label();
            this.details = new GroupBox();
            this.fields = new Panel();
            this.lblTxtName = new Label();
            this.txtName = new TextBox();
            this.lblTxtContact = new Label();
            this.txtContact = new TextBox();
            this.lblTxtEmail = new Label();
            this.txtEmail = new TextBox();
            this.lblTxtAddress = new Label();
            this.txtAddress = new TextBox();
            this.lblTxtIdNumber = new Label();
            this.txtIdNumber = new TextBox();
            this.lblTxtNotes = new Label();
            this.txtNotes = new TextBox();
            this.lblIdType = new Label();
            this.cmbIdType = new ComboBox();
            this.chkPhysicalId = new CheckBox();
            this.lblPayment = new Label();
            this.cmbPayment = new ComboBox();
            this.lblPaymentNote = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.split)).BeginInit();
            this.split.Panel1.SuspendLayout();
            this.split.Panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRoomCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAdults)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numChildren)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRooms)).BeginInit();
            this.SuspendLayout();

            // header
            this.header.Name = "header";
            this.header.Dock = DockStyle.Top;
            this.header.Size = new Size(1320, 79);
            this.header.BackColor = Color.FromArgb(76,61,135);

            // lblWalkInHeader
            this.lblWalkInHeader.Name = "lblWalkInHeader";
            this.lblWalkInHeader.Text = "WALK-IN GUEST  /  REGISTRATION & CHECK-IN";
            this.lblWalkInHeader.Font = new Font("Arial", 18F, FontStyle.Bold);
            this.lblWalkInHeader.ForeColor = Color.White;
            this.lblWalkInHeader.Dock = DockStyle.Fill;
            this.lblWalkInHeader.Padding = new Padding(23, 0, 0, 0);
            this.lblWalkInHeader.TextAlign = ContentAlignment.MiddleLeft;
            this.lblWalkInHeader.AutoSize = false;

            // bottom
            this.bottom.Name = "bottom";
            this.bottom.Dock = DockStyle.Bottom;
            this.bottom.Size = new Size(1320, 76);
            this.bottom.BackColor = Color.White;

            // btnCheckIn
            this.btnCheckIn.Name = "btnCheckIn";
            this.btnCheckIn.Text = "Complete Walk-In Check-In";
            this.btnCheckIn.Location = new Point(1030, 15);
            this.btnCheckIn.Size = new Size(258, 44);
            this.btnCheckIn.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.btnCheckIn.BackColor = Color.FromArgb(128,128,255);
            this.btnCheckIn.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnCheckIn.UseVisualStyleBackColor = false;

            // btnClose
            this.btnClose.Name = "btnClose";
            this.btnClose.Text = "Cancel";
            this.btnClose.Location = new Point(864, 15);
            this.btnClose.Size = new Size(150, 44);
            this.btnClose.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.btnClose.BackColor = Color.Gainsboro;
            this.btnClose.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnClose.UseVisualStyleBackColor = false;

            // split
            this.split.Name = "split";
            this.split.Dock = DockStyle.Fill;
            this.split.Size = new Size(1320, 695);
            this.split.SplitterWidth = 8;
            this.split.SplitterDistance = 650;
            this.split.BackColor = Color.FromArgb(241,241,246);

            // roomPanel
            this.roomPanel.Name = "roomPanel";
            this.roomPanel.Text = "1. Available Rooms for Walk-In";
            this.roomPanel.Dock = DockStyle.Fill;
            this.roomPanel.BackColor = Color.White;
            this.roomPanel.Font = new Font("Arial", 11F, FontStyle.Bold);

            // inputArea
            this.inputArea.Name = "inputArea";
            this.inputArea.Dock = DockStyle.Top;
            this.inputArea.Size = new Size(650, 258);
            this.inputArea.BackColor = Color.White;

            // lblCheckInDate
            this.lblCheckInDate.Name = "lblCheckInDate";
            this.lblCheckInDate.Text = "Check-in date";
            this.lblCheckInDate.Location = new Point(18, 25);
            this.lblCheckInDate.Size = new Size(192, 23);
            this.lblCheckInDate.Font = new Font("Arial", 9.5F, FontStyle.Bold);
            this.lblCheckInDate.AutoSize = false;

            // dtpIn
            this.dtpIn.Name = "dtpIn";
            this.dtpIn.Location = new Point(17, 50);
            this.dtpIn.Size = new Size(212, 26);
            this.dtpIn.Format = DateTimePickerFormat.Short;

            // lblCheckOutDate
            this.lblCheckOutDate.Name = "lblCheckOutDate";
            this.lblCheckOutDate.Text = "Check-out date";
            this.lblCheckOutDate.Location = new Point(247, 25);
            this.lblCheckOutDate.Size = new Size(192, 23);
            this.lblCheckOutDate.Font = new Font("Arial", 9.5F, FontStyle.Bold);
            this.lblCheckOutDate.AutoSize = false;

            // dtpOut
            this.dtpOut.Name = "dtpOut";
            this.dtpOut.Location = new Point(247, 50);
            this.dtpOut.Size = new Size(212, 26);
            this.dtpOut.Format = DateTimePickerFormat.Short;

            // Fixed hotel times (matching the Designer and runtime).
            this.lblInTime.Name = "lblInTime";
            this.lblInTime.Text = "Check-in time";
            this.lblInTime.Location = new Point(18, 88);
            this.lblInTime.Size = new Size(192, 23);
            this.lblInTime.Font = new Font("Arial", 9.5F, FontStyle.Bold);
            this.lblOutTime.Name = "lblOutTime";
            this.lblOutTime.Text = "Check-out time";
            this.lblOutTime.Location = new Point(247, 88);
            this.lblOutTime.Size = new Size(192, 23);
            this.lblOutTime.Font = new Font("Arial", 9.5F, FontStyle.Bold);
            this.txtInTime.Name = "txtInTime";
            this.txtInTime.Location = new Point(17, 114);
            this.txtInTime.Size = new Size(212, 27);
            this.txtInTime.Text = "02:00 PM";
            this.txtInTime.ReadOnly = true;
            this.txtInTime.TabStop = false;
            this.txtInTime.BackColor = SystemColors.Window;
            this.txtInTime.ForeColor = SystemColors.WindowText;
            this.txtOutTime.Name = "txtOutTime";
            this.txtOutTime.Location = new Point(247, 114);
            this.txtOutTime.Size = new Size(212, 27);
            this.txtOutTime.Text = "12:00 PM";
            this.txtOutTime.ReadOnly = true;
            this.txtOutTime.TabStop = false;
            this.txtOutTime.BackColor = SystemColors.Window;
            this.txtOutTime.ForeColor = SystemColors.WindowText;

            // lblRoomType
            this.lblRoomType.Name = "lblRoomType";
            this.lblRoomType.Text = "Room type";
            this.lblRoomType.Location = new Point(17, 164);
            this.lblRoomType.Size = new Size(150, 23);
            this.lblRoomType.Font = new Font("Arial", 9.5F, FontStyle.Bold);
            this.lblRoomType.AutoSize = false;

            // cmbRoomType
            this.cmbRoomType.Name = "cmbRoomType";
            this.cmbRoomType.Location = new Point(17, 188);
            this.cmbRoomType.Size = new Size(215, 27);
            this.cmbRoomType.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbRoomType.Items.AddRange(new object[] { "All room types" });
            this.cmbRoomType.SelectedIndex = 0;

            // lblRoomCount
            this.lblRoomCount.Name = "lblRoomCount";
            this.lblRoomCount.Text = "Room count";
            this.lblRoomCount.Location = new Point(250, 164);
            this.lblRoomCount.Size = new Size(120, 23);
            this.lblRoomCount.Font = new Font("Arial", 9.5F, FontStyle.Bold);
            this.lblRoomCount.AutoSize = false;

            // numRoomCount
            this.numRoomCount.Name = "numRoomCount";
            this.numRoomCount.Location = new Point(250, 188);
            this.numRoomCount.Size = new Size(97, 26);
            this.numRoomCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numRoomCount.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            this.numRoomCount.Value = new decimal(new int[] { 1, 0, 0, 0 });

            // lblAdults
            this.lblAdults.Name = "lblAdults";
            this.lblAdults.Text = "Adults";
            this.lblAdults.Location = new Point(373, 164);
            this.lblAdults.Size = new Size(100, 23);
            this.lblAdults.Font = new Font("Arial", 9.5F, FontStyle.Bold);
            this.lblAdults.AutoSize = false;

            // numAdults
            this.numAdults.Name = "numAdults";
            this.numAdults.Location = new Point(373, 188);
            this.numAdults.Size = new Size(97, 26);
            this.numAdults.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numAdults.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            this.numAdults.Value = new decimal(new int[] { 1, 0, 0, 0 });

            // lblChildren
            this.lblChildren.Name = "lblChildren";
            this.lblChildren.Text = "Children";
            this.lblChildren.Location = new Point(485, 164);
            this.lblChildren.Size = new Size(120, 23);
            this.lblChildren.Font = new Font("Arial", 9.5F, FontStyle.Bold);
            this.lblChildren.AutoSize = false;

            // numChildren
            this.numChildren.Name = "numChildren";
            this.numChildren.Location = new Point(485, 188);
            this.numChildren.Size = new Size(97, 26);
            this.numChildren.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.numChildren.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            this.numChildren.Value = new decimal(new int[] { 0, 0, 0, 0 });

            // btnCheck
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Text = "Check Available Rooms";
            this.btnCheck.Location = new Point(16, 221);
            this.btnCheck.Size = new Size(210, 30);
            this.btnCheck.BackColor = Color.FromArgb(128,128,255);
            this.btnCheck.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnCheck.UseVisualStyleBackColor = false;

            // btnRecommended
            this.btnRecommended.Name = "btnRecommended";
            this.btnRecommended.Text = "Select recommended rooms";
            this.btnRecommended.Location = new Point(237, 221);
            this.btnRecommended.Size = new Size(260, 30);
            this.btnRecommended.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnRecommended.BackColor = Color.Gainsboro;
            this.btnRecommended.UseVisualStyleBackColor = false;
            this.btnRecommended.Enabled = false;

            // dgvRooms
            this.dgvRooms.Name = "dgvRooms";
            this.dgvRooms.Dock = DockStyle.Fill;
            this.dgvRooms.ReadOnly = true;
            this.dgvRooms.MultiSelect = true;
            this.dgvRooms.AllowUserToAddRows = false;
            this.dgvRooms.AllowUserToDeleteRows = false;
            this.dgvRooms.RowHeadersVisible = false;
            this.dgvRooms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvRooms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRooms.BackgroundColor = Color.White;

            // columnRoomNumber
            this.columnRoomNumber.HeaderText = "Room";
            this.columnRoomNumber.Name = "RoomNumber";

            // columnRoomType
            this.columnRoomType.HeaderText = "Room type";
            this.columnRoomType.Name = "RoomType";

            // columnCapacity
            this.columnCapacity.HeaderText = "Capacity";
            this.columnCapacity.Name = "Capacity";

            // columnBedCount
            this.columnBedCount.HeaderText = "Beds";
            this.columnBedCount.Name = "BedCount";

            // columnRate
            this.columnRate.HeaderText = "Rate/night";
            this.columnRate.Name = "Rate";

            // columnDescription
            this.columnDescription.HeaderText = "Description";
            this.columnDescription.Name = "Description";

            // lblSelection
            this.lblSelection.Name = "lblSelection";
            this.lblSelection.Dock = DockStyle.Bottom;
            this.lblSelection.Size = new Size(650, 120);
            this.lblSelection.Text = "Room options update automatically. Hold Ctrl to select multiple rooms.";
            this.lblSelection.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.lblSelection.Padding = new Padding(15,10,15,0);
            this.lblSelection.BackColor = Color.FromArgb(237,234,251);
            this.lblSelection.AutoSize = false;

            // details
            this.details.Name = "details";
            this.details.Text = "2. Walk-In Guest Identity & Payment";
            this.details.Dock = DockStyle.Fill;
            this.details.BackColor = Color.White;
            this.details.Font = new Font("Arial", 11F, FontStyle.Bold);

            // fields
            this.fields.Name = "fields";
            this.fields.Dock = DockStyle.Fill;
            this.fields.AutoScroll = true;
            this.fields.BackColor = Color.White;
            this.fields.AutoScrollMinSize = new Size(0, 780);

            // lblTxtName
            this.lblTxtName.Name = "lblTxtName";
            this.lblTxtName.Text = "Full name *";
            this.lblTxtName.Location = new Point(20, 25);
            this.lblTxtName.Size = new Size(475, 23);
            this.lblTxtName.Font = new Font("Arial", 9.5F, FontStyle.Bold);
            this.lblTxtName.AutoSize = false;

            // txtName
            this.txtName.Name = "txtName";
            this.txtName.Location = new Point(20, 54);
            this.txtName.Size = new Size(455, 27);
            this.txtName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtName.Font = new Font("Arial", 11F);

            // lblTxtContact
            this.lblTxtContact.Name = "lblTxtContact";
            this.lblTxtContact.Text = "Contact number *";
            this.lblTxtContact.Location = new Point(20, 102);
            this.lblTxtContact.Size = new Size(475, 23);
            this.lblTxtContact.Font = new Font("Arial", 9.5F, FontStyle.Bold);
            this.lblTxtContact.AutoSize = false;

            // txtContact
            this.txtContact.Name = "txtContact";
            this.txtContact.Location = new Point(20, 131);
            this.txtContact.Size = new Size(455, 27);
            this.txtContact.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtContact.Font = new Font("Arial", 11F);

            // lblTxtEmail
            this.lblTxtEmail.Name = "lblTxtEmail";
            this.lblTxtEmail.Text = "Email *";
            this.lblTxtEmail.Location = new Point(20, 179);
            this.lblTxtEmail.Size = new Size(475, 23);
            this.lblTxtEmail.Font = new Font("Arial", 9.5F, FontStyle.Bold);
            this.lblTxtEmail.AutoSize = false;

            // txtEmail
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Location = new Point(20, 208);
            this.txtEmail.Size = new Size(455, 27);
            this.txtEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtEmail.Font = new Font("Arial", 11F);

            // lblTxtAddress
            this.lblTxtAddress.Name = "lblTxtAddress";
            this.lblTxtAddress.Text = "Address";
            this.lblTxtAddress.Location = new Point(20, 256);
            this.lblTxtAddress.Size = new Size(475, 23);
            this.lblTxtAddress.Font = new Font("Arial", 9.5F, FontStyle.Bold);
            this.lblTxtAddress.AutoSize = false;

            // txtAddress
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Location = new Point(20, 285);
            this.txtAddress.Size = new Size(455, 27);
            this.txtAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtAddress.Font = new Font("Arial", 11F);

            // lblTxtIdNumber
            this.lblTxtIdNumber.Name = "lblTxtIdNumber";
            this.lblTxtIdNumber.Text = "Physical ID number *";
            this.lblTxtIdNumber.Location = new Point(20, 407);
            this.lblTxtIdNumber.Size = new Size(475, 23);
            this.lblTxtIdNumber.Font = new Font("Arial", 9.5F, FontStyle.Bold);
            this.lblTxtIdNumber.AutoSize = false;

            // txtIdNumber
            this.txtIdNumber.Name = "txtIdNumber";
            this.txtIdNumber.Location = new Point(20, 436);
            this.txtIdNumber.Size = new Size(455, 27);
            this.txtIdNumber.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtIdNumber.Font = new Font("Arial", 11F);

            // lblTxtNotes
            this.lblTxtNotes.Name = "lblTxtNotes";
            this.lblTxtNotes.Text = "Special requests (optional)";
            this.lblTxtNotes.Location = new Point(20, 616);
            this.lblTxtNotes.Size = new Size(475, 23);
            this.lblTxtNotes.Font = new Font("Arial", 9.5F, FontStyle.Bold);
            this.lblTxtNotes.AutoSize = false;

            // txtNotes
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Location = new Point(20, 645);
            this.txtNotes.Size = new Size(455, 27);
            this.txtNotes.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtNotes.Font = new Font("Arial", 11F);

            // lblIdType
            this.lblIdType.Name = "lblIdType";
            this.lblIdType.Text = "ID type *";
            this.lblIdType.Location = new Point(20, 333);
            this.lblIdType.Size = new Size(475, 23);
            this.lblIdType.Font = new Font("Arial", 9.5F, FontStyle.Bold);
            this.lblIdType.AutoSize = false;

            // cmbIdType
            this.cmbIdType.Name = "cmbIdType";
            this.cmbIdType.Location = new Point(20, 362);
            this.cmbIdType.Size = new Size(455, 27);
            this.cmbIdType.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.cmbIdType.DropDownStyle = ComboBoxStyle.DropDownList;

            // chkPhysicalId
            this.chkPhysicalId.Name = "chkPhysicalId";
            this.chkPhysicalId.Text = "I physically checked the guest's ID and the number matches.";
            this.chkPhysicalId.Location = new Point(20, 481);
            this.chkPhysicalId.Size = new Size(530, 43);
            this.chkPhysicalId.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.chkPhysicalId.Font = new Font("Arial", 9.5F);

            // lblPayment
            this.lblPayment.Name = "lblPayment";
            this.lblPayment.Text = "Deposit payment method (if fee applies)";
            this.lblPayment.Location = new Point(20, 536);
            this.lblPayment.Size = new Size(475, 23);
            this.lblPayment.Font = new Font("Arial", 9.5F, FontStyle.Bold);
            this.lblPayment.AutoSize = false;

            // cmbPayment
            this.cmbPayment.Name = "cmbPayment";
            this.cmbPayment.Location = new Point(20, 565);
            this.cmbPayment.Size = new Size(455, 27);
            this.cmbPayment.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.cmbPayment.DropDownStyle = ComboBoxStyle.DropDownList;

            // lblPaymentNote
            this.lblPaymentNote.Name = "lblPaymentNote";
            this.lblPaymentNote.Text = "GCash deposits display the hotel's actual QR, then request the transaction reference.\r\nThe receptionist must verify the payment and ID before issuing room keys.";
            this.lblPaymentNote.Location = new Point(20, 701);
            this.lblPaymentNote.Size = new Size(500, 61);
            this.lblPaymentNote.Font = new Font("Arial", 9F);
            this.lblPaymentNote.ForeColor = Color.FromArgb(76,61,135);
            this.lblPaymentNote.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblPaymentNote.AutoSize = false;

            this.header.Controls.Add(this.lblWalkInHeader);
            this.bottom.Controls.Add(this.btnClose);
            this.bottom.Controls.Add(this.btnCheckIn);
            this.split.Panel1.Controls.Add(this.roomPanel);
            this.roomPanel.Controls.Add(this.dgvRooms);
            this.roomPanel.Controls.Add(this.lblSelection);
            this.roomPanel.Controls.Add(this.inputArea);
            this.inputArea.Controls.Add(this.lblCheckInDate);
            this.inputArea.Controls.Add(this.dtpIn);
            this.inputArea.Controls.Add(this.lblCheckOutDate);
            this.inputArea.Controls.Add(this.dtpOut);
            this.inputArea.Controls.Add(this.lblInTime);
            this.inputArea.Controls.Add(this.lblOutTime);
            this.inputArea.Controls.Add(this.txtInTime);
            this.inputArea.Controls.Add(this.txtOutTime);
            this.inputArea.Controls.Add(this.lblRoomType);
            this.inputArea.Controls.Add(this.cmbRoomType);
            this.inputArea.Controls.Add(this.lblRoomCount);
            this.inputArea.Controls.Add(this.numRoomCount);
            this.inputArea.Controls.Add(this.lblAdults);
            this.inputArea.Controls.Add(this.numAdults);
            this.inputArea.Controls.Add(this.lblChildren);
            this.inputArea.Controls.Add(this.numChildren);
            this.inputArea.Controls.Add(this.btnCheck);
            this.inputArea.Controls.Add(this.btnRecommended);
            this.split.Panel2.Controls.Add(this.details);
            this.details.Controls.Add(this.fields);
            this.fields.Controls.Add(this.lblTxtName);
            this.fields.Controls.Add(this.txtName);
            this.fields.Controls.Add(this.lblTxtContact);
            this.fields.Controls.Add(this.txtContact);
            this.fields.Controls.Add(this.lblTxtEmail);
            this.fields.Controls.Add(this.txtEmail);
            this.fields.Controls.Add(this.lblTxtAddress);
            this.fields.Controls.Add(this.txtAddress);
            this.fields.Controls.Add(this.lblTxtIdNumber);
            this.fields.Controls.Add(this.txtIdNumber);
            this.fields.Controls.Add(this.lblTxtNotes);
            this.fields.Controls.Add(this.txtNotes);
            this.fields.Controls.Add(this.lblIdType);
            this.fields.Controls.Add(this.cmbIdType);
            this.fields.Controls.Add(this.chkPhysicalId);
            this.fields.Controls.Add(this.lblPayment);
            this.fields.Controls.Add(this.cmbPayment);
            this.fields.Controls.Add(this.lblPaymentNote);
            this.Controls.Add(this.split);
            this.Controls.Add(this.bottom);
            this.Controls.Add(this.header);
            this.split.Panel1.Padding = new Padding(17);
            this.split.Panel2.Padding = new Padding(17);
            this.dgvRooms.Columns.AddRange(new DataGridViewColumn[] { this.columnRoomNumber, this.columnRoomType, this.columnCapacity, this.columnBedCount, this.columnRate, this.columnDescription });
            this.BackColor = Color.FromArgb(241, 241, 246);
            this.ClientSize = new Size(1320, 850);
            this.MinimumSize = new Size(1080, 760);
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterParent;
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.Text = "Beyond Just Place - Walk-In Check-In";
            this.Name = "WalkInCheckInForm";
            this.split.Panel1.ResumeLayout(false);
            this.split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.split)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRoomCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAdults)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numChildren)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRooms)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
