using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class GuestRoomAvailabilityForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel header;
        private Label lblBrand;
        private Label lblHeaderSubtitle;
        private Button btnClose;
        private Button btnGuestAccount;
        private Panel searchPanel;
        private Label lblSearchTitle;
        private Label lblCheckIn;
        private Label lblCheckOut;
        private Label lblAdults;
        private Label lblChildren;
        private Label lblRoomsWanted;
        private DateTimePicker dtpArrival;
        private DateTimePicker dtpDeparture;
        private TextBox txtArrivalTime;
        private TextBox txtDepartureTime;
        private Label lblArrivalTime;
        private Label lblDepartureTime;
        private NumericUpDown numAdults;
        private NumericUpDown numChildren;
        private NumericUpDown numRooms;
        private Button btnSearch;
        private SplitContainer mainSplit;
        private Label lblResults;
        private Panel filterPanel;
        private Label lblFilterRoomType, lblFilterAmenity, lblFilterSort, lblFilterBeds, lblFilterRate, lblFilterHeading;
        private Button btnResetFilters;
        private ComboBox cmbFilterRoomType, cmbFilterAmenity, cmbSort;
        private NumericUpDown numMinBeds, numMaxRate;
        private FlowLayoutPanel availableList;
        private Label lblAvailableHint;
        private Panel selectedHeader;
        private Label lblSelectionStatus;
        private Panel selectedFooter;
        private Label lblTotal;
        private Label lblCapacity;
        private Button btnContinue;
        private FlowLayoutPanel selectedList;
        private Label lblSelectedHint;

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
            this.btnClose = new Button();
            this.btnGuestAccount = new Button();
            this.searchPanel = new Panel();
            this.lblSearchTitle = new Label();
            this.lblCheckIn = new Label();
            this.lblCheckOut = new Label();
            this.lblAdults = new Label();
            this.lblChildren = new Label();
            this.lblRoomsWanted = new Label();
            this.dtpArrival = new DateTimePicker();
            this.dtpDeparture = new DateTimePicker();
            this.txtArrivalTime = new TextBox();
            this.txtDepartureTime = new TextBox();
            this.lblArrivalTime = new Label();
            this.lblDepartureTime = new Label();
            this.numAdults = new NumericUpDown();
            this.numChildren = new NumericUpDown();
            this.numRooms = new NumericUpDown();
            this.btnSearch = new Button();
            this.mainSplit = new SplitContainer();
            this.lblResults = new Label();
            this.filterPanel = new Panel();
            this.lblFilterRoomType = new Label();
            this.lblFilterAmenity = new Label();
            this.lblFilterSort = new Label();
            this.lblFilterBeds = new Label();
            this.lblFilterRate = new Label();
            this.lblFilterHeading = new Label();
            this.btnResetFilters = new Button();
            this.cmbFilterRoomType = new ComboBox();
            this.cmbFilterAmenity = new ComboBox();
            this.cmbSort = new ComboBox();
            this.numMinBeds = new NumericUpDown();
            this.numMaxRate = new NumericUpDown();
            this.availableList = new FlowLayoutPanel();
            this.lblAvailableHint = new Label();
            this.selectedHeader = new Panel();
            this.lblSelectionStatus = new Label();
            this.selectedFooter = new Panel();
            this.lblTotal = new Label();
            this.lblCapacity = new Label();
            this.btnContinue = new Button();
            this.selectedList = new FlowLayoutPanel();
            this.lblSelectedHint = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.numAdults)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numChildren)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRooms)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinBeds)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mainSplit)).BeginInit();
            this.mainSplit.Panel1.SuspendLayout();
            this.mainSplit.Panel2.SuspendLayout();
            this.SuspendLayout();

            // header
            this.header.Name = "header";
            this.header.Dock = DockStyle.Top;
            this.header.Size = new Size(1460, 86);
            this.header.BackColor = Color.White;

            // lblBrand
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Text = "BEYOND JUST PLACE";
            this.lblBrand.ForeColor = Color.FromArgb(27, 42, 64);
            this.lblBrand.BackColor = Color.Transparent;
            this.lblBrand.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.lblBrand.Location = new Point(35, 11);
            this.lblBrand.Size = new Size(640, 43);
            this.lblBrand.AutoSize = false;

            // lblHeaderSubtitle
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Text = "Discover your stay  /  Browse rooms  /  Book with confidence";
            this.lblHeaderSubtitle.ForeColor = Color.FromArgb(94, 106, 122);
            this.lblHeaderSubtitle.BackColor = Color.Transparent;
            this.lblHeaderSubtitle.Font = new Font("Segoe UI", 10F);
            this.lblHeaderSubtitle.Location = new Point(39, 55);
            this.lblHeaderSubtitle.Size = new Size(650, 24);
            this.lblHeaderSubtitle.AutoSize = false;

            // btnClose
            this.btnClose.Name = "btnClose";
            this.btnClose.Text = "Staff login";
            this.btnClose.Location = new Point(1160, 23);
            this.btnClose.Size = new Size(220, 43);
            this.btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnClose.BackColor = Color.FromArgb(246, 248, 251);
            this.btnClose.ForeColor = Color.FromArgb(27, 42, 64);
            this.btnClose.FlatStyle = FlatStyle.Flat;
            this.btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnClose.UseVisualStyleBackColor = false;

            // Customer account is separate from hotel staff authentication.
            this.btnGuestAccount.Name = "btnGuestAccount";
            this.btnGuestAccount.Text = "Log in / Sign up";
            this.btnGuestAccount.Location = new Point(895, 23);
            this.btnGuestAccount.Size = new Size(240, 43);
            this.btnGuestAccount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnGuestAccount.BackColor = Color.FromArgb(255, 90, 77);
            this.btnGuestAccount.ForeColor = Color.White;
            this.btnGuestAccount.FlatStyle = FlatStyle.Flat;
            this.btnGuestAccount.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnGuestAccount.UseVisualStyleBackColor = false;

            // searchPanel
            this.searchPanel.Name = "searchPanel";
            this.searchPanel.Dock = DockStyle.Top;
            this.searchPanel.Size = new Size(1460, 195);
            this.searchPanel.BackColor = Color.White;
            this.searchPanel.Padding = new Padding(22, 10, 22, 10);

            // lblSearchTitle
            this.lblSearchTitle.Name = "lblSearchTitle";
            this.lblSearchTitle.Text = "Find your perfect stay";
            this.lblSearchTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            this.lblSearchTitle.ForeColor = Color.FromArgb(39, 37, 55);
            this.lblSearchTitle.Location = new Point(34, 9);
            this.lblSearchTitle.Size = new Size(760, 37);
            this.lblSearchTitle.AutoSize = false;

            // lblCheckIn
            this.lblCheckIn.Name = "lblCheckIn";
            this.lblCheckIn.Text = "Check-in";
            this.lblCheckIn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblCheckIn.ForeColor = Color.FromArgb(39, 37, 55);
            this.lblCheckIn.Location = new Point(34, 54);
            this.lblCheckIn.Size = new Size(194, 24);
            this.lblCheckIn.AutoSize = false;

            // lblCheckOut
            this.lblCheckOut.Name = "lblCheckOut";
            this.lblCheckOut.Text = "Check-out";
            this.lblCheckOut.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblCheckOut.ForeColor = Color.FromArgb(39, 37, 55);
            this.lblCheckOut.Location = new Point(258, 54);
            this.lblCheckOut.Size = new Size(194, 24);
            this.lblCheckOut.AutoSize = false;

            // lblAdults
            this.lblAdults.Name = "lblAdults";
            this.lblAdults.Text = "Adults";
            this.lblAdults.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblAdults.ForeColor = Color.FromArgb(39, 37, 55);
            this.lblAdults.Location = new Point(482, 54);
            this.lblAdults.Size = new Size(115, 24);
            this.lblAdults.AutoSize = false;

            // lblChildren
            this.lblChildren.Name = "lblChildren";
            this.lblChildren.Text = "Children";
            this.lblChildren.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblChildren.ForeColor = Color.FromArgb(39, 37, 55);
            this.lblChildren.Location = new Point(620, 54);
            this.lblChildren.Size = new Size(115, 24);
            this.lblChildren.AutoSize = false;

            // lblRoomsWanted
            this.lblRoomsWanted.Name = "lblRoomsWanted";
            this.lblRoomsWanted.Text = "Rooms wanted";
            this.lblRoomsWanted.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblRoomsWanted.ForeColor = Color.FromArgb(39, 37, 55);
            this.lblRoomsWanted.Location = new Point(758, 54);
            this.lblRoomsWanted.Size = new Size(194, 24);
            this.lblRoomsWanted.AutoSize = false;

            // dtpArrival
            this.dtpArrival.Name = "dtpArrival";
            this.dtpArrival.Format = DateTimePickerFormat.Custom;
            this.dtpArrival.CustomFormat = "MMM dd, yyyy";
            this.dtpArrival.Location = new Point(34, 82);
            this.dtpArrival.Size = new Size(203, 37);
            this.dtpArrival.Font = new Font("Segoe UI", 11F);

            // dtpDeparture
            this.dtpDeparture.Name = "dtpDeparture";
            this.dtpDeparture.Format = DateTimePickerFormat.Custom;
            this.dtpDeparture.CustomFormat = "MMM dd, yyyy";
            this.dtpDeparture.Location = new Point(258, 82);
            this.dtpDeparture.Size = new Size(203, 37);
            this.dtpDeparture.Font = new Font("Segoe UI", 11F);

            // Fixed hotel check-in/check-out times; visible in Designer and at runtime.
            this.lblArrivalTime.Name = "lblArrivalTime";
            this.lblArrivalTime.Text = "Check-in time";
            this.lblArrivalTime.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblArrivalTime.ForeColor = Color.FromArgb(39, 37, 55);
            this.lblArrivalTime.Location = new Point(34, 125);
            this.lblArrivalTime.Size = new Size(203, 24);
            this.lblDepartureTime.Name = "lblDepartureTime";
            this.lblDepartureTime.Text = "Check-out time";
            this.lblDepartureTime.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblDepartureTime.ForeColor = Color.FromArgb(39, 37, 55);
            this.lblDepartureTime.Location = new Point(258, 125);
            this.lblDepartureTime.Size = new Size(203, 24);
            this.txtArrivalTime.Name = "txtArrivalTime";
            this.txtArrivalTime.Text = "02:00 PM";
            this.txtArrivalTime.ReadOnly = true;
            this.txtArrivalTime.TabStop = false;
            this.txtArrivalTime.BackColor = SystemColors.Window;
            this.txtArrivalTime.ForeColor = SystemColors.WindowText;
            this.txtArrivalTime.Font = new Font("Segoe UI", 11F);
            this.txtArrivalTime.Location = new Point(34, 148);
            this.txtArrivalTime.Size = new Size(203, 35);
            this.txtDepartureTime.Name = "txtDepartureTime";
            this.txtDepartureTime.Text = "12:00 PM";
            this.txtDepartureTime.ReadOnly = true;
            this.txtDepartureTime.TabStop = false;
            this.txtDepartureTime.BackColor = SystemColors.Window;
            this.txtDepartureTime.ForeColor = SystemColors.WindowText;
            this.txtDepartureTime.Font = new Font("Segoe UI", 11F);
            this.txtDepartureTime.Location = new Point(258, 148);
            this.txtDepartureTime.Size = new Size(203, 35);

            // numAdults
            this.numAdults.Name = "numAdults";
            this.numAdults.Location = new Point(482, 82);
            this.numAdults.Size = new Size(114, 37);
            this.numAdults.Font = new Font("Segoe UI", 11F);
            this.numAdults.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.numAdults.Maximum = new decimal(new int[] {50, 0, 0, 0});
            this.numAdults.Value = new decimal(new int[] {2, 0, 0, 0});

            // numChildren
            this.numChildren.Name = "numChildren";
            this.numChildren.Location = new Point(620, 82);
            this.numChildren.Size = new Size(114, 37);
            this.numChildren.Font = new Font("Segoe UI", 11F);
            this.numChildren.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numChildren.Maximum = new decimal(new int[] {50, 0, 0, 0});
            this.numChildren.Value = new decimal(new int[] {0, 0, 0, 0});

            // numRooms
            this.numRooms.Name = "numRooms";
            this.numRooms.Location = new Point(758, 82);
            this.numRooms.Size = new Size(114, 37);
            this.numRooms.Font = new Font("Segoe UI", 11F);
            this.numRooms.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.numRooms.Maximum = new decimal(new int[] {10, 0, 0, 0});
            this.numRooms.Value = new decimal(new int[] {1, 0, 0, 0});

            // btnSearch
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Text = "Search rooms  →";
            this.btnSearch.Location = new Point(942, 80);
            this.btnSearch.Size = new Size(236, 43);
            this.btnSearch.BackColor = Color.FromArgb(255, 90, 77);
            this.btnSearch.ForeColor = Color.White;
            this.btnSearch.FlatStyle = FlatStyle.Flat;
            this.btnSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnSearch.UseVisualStyleBackColor = false;

            // mainSplit
            this.mainSplit.Name = "mainSplit";
            this.mainSplit.Dock = DockStyle.Fill;
            this.mainSplit.Size = new Size(1460, 637);
            this.mainSplit.SplitterWidth = 8;
            this.mainSplit.SplitterDistance = 975;
            this.mainSplit.BackColor = Color.FromArgb(246, 246, 250);

            // lblResults
            this.lblResults.Name = "lblResults";
            this.lblResults.Text = "Explore available rooms";
            this.lblResults.ForeColor = Color.FromArgb(39, 37, 55);
            this.lblResults.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.lblResults.Dock = DockStyle.Top;
            this.lblResults.Size = new Size(975, 41);
            this.lblResults.AutoSize = false;

            // availableList
            this.availableList.Name = "availableList";
            this.availableList.Dock = DockStyle.Fill;
            this.availableList.AutoScroll = true;
            this.availableList.WrapContents = false;
            this.availableList.FlowDirection = FlowDirection.TopDown;
            this.availableList.BackColor = Color.FromArgb(246, 246, 250);
            this.availableList.Padding = new Padding(0, 0, 14, 0);

            // lblAvailableHint
            this.lblAvailableHint.Name = "lblAvailableHint";
            this.lblAvailableHint.Text = "Room photos, rates and availability appear here after you check dates.";
            this.lblAvailableHint.ForeColor = Color.FromArgb(100, 99, 117);
            this.lblAvailableHint.Font = new Font("Segoe UI", 11F);
            this.lblAvailableHint.Size = new Size(700, 90);
            this.lblAvailableHint.AutoSize = false;
            this.lblAvailableHint.Padding = new Padding(14, 15, 0, 0);

            // Search filters: all controls are native Designer-editable WinForms controls.
            this.filterPanel.Name = "filterPanel";
            this.filterPanel.Dock = DockStyle.Top;
            this.filterPanel.Height = 114;
            this.filterPanel.BackColor = Color.White;
            this.lblFilterHeading.Name = "lblFilterHeading";
            this.lblFilterHeading.Text = "FILTER & SORT ROOMS";
            this.lblFilterHeading.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblFilterHeading.ForeColor = Color.FromArgb(27, 42, 64);
            this.lblFilterHeading.SetBounds(16, 7, 255, 26);
            this.btnResetFilters.Name = "btnResetFilters";
            this.btnResetFilters.Text = "Clear filters";
            this.btnResetFilters.FlatStyle = FlatStyle.Flat;
            this.btnResetFilters.ForeColor = Color.FromArgb(255, 90, 77);
            this.btnResetFilters.BackColor = Color.White;
            this.btnResetFilters.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnResetFilters.SetBounds(888, 64, 128, 33);
            this.lblFilterRoomType.Name="lblFilterRoomType";
            this.lblFilterRoomType.Text="Room type";
            this.lblFilterRoomType.SetBounds(15,11,165,24);
            this.lblFilterAmenity.Name="lblFilterAmenity";
            this.lblFilterAmenity.Text="Amenities";
            this.lblFilterAmenity.SetBounds(190,11,177,24);
            this.lblFilterSort.Name="lblFilterSort";
            this.lblFilterSort.Text="Sort by";
            this.lblFilterSort.SetBounds(380,11,180,24);
            this.lblFilterBeds.Name="lblFilterBeds";
            this.lblFilterBeds.Text="Min beds";
            this.lblFilterBeds.SetBounds(574,11,100,24);
            this.lblFilterRate.Name="lblFilterRate";
            this.lblFilterRate.Text="Max PHP / night (0 = any)";
            this.lblFilterRate.SetBounds(687,11,208,24);
            this.cmbFilterRoomType.Name="cmbFilterRoomType";
            this.cmbFilterRoomType.DropDownStyle=ComboBoxStyle.DropDownList;
            this.cmbFilterRoomType.SetBounds(15,42,166,33);
            this.cmbFilterAmenity.Name="cmbFilterAmenity";
            this.cmbFilterAmenity.DropDownStyle=ComboBoxStyle.DropDownList;
            this.cmbFilterAmenity.SetBounds(190,42,180,33);
            this.cmbSort.Name="cmbSort";
            this.cmbSort.DropDownStyle=ComboBoxStyle.DropDownList;
            this.cmbSort.SetBounds(380,42,183,33);
            this.numMinBeds.Name="numMinBeds";
            this.numMinBeds.Minimum=0;
            this.numMinBeds.Maximum=30;
            this.numMinBeds.SetBounds(574,42,95,33);
            this.numMaxRate.Name="numMaxRate";
            this.numMaxRate.Minimum=0;
            this.numMaxRate.Maximum=1000000;
            this.numMaxRate.Increment=500;
            this.numMaxRate.ThousandsSeparator=true;
            this.numMaxRate.SetBounds(687,42,192,33);
            this.filterPanel.Controls.Add(this.lblFilterHeading);
            this.filterPanel.Controls.Add(this.btnResetFilters);
            this.filterPanel.Controls.Add(this.lblFilterRoomType);
            this.filterPanel.Controls.Add(this.lblFilterAmenity);
            this.filterPanel.Controls.Add(this.lblFilterSort);
            this.filterPanel.Controls.Add(this.lblFilterBeds);
            this.filterPanel.Controls.Add(this.lblFilterRate);
            this.filterPanel.Controls.Add(this.cmbFilterRoomType);
            this.filterPanel.Controls.Add(this.cmbFilterAmenity);
            this.filterPanel.Controls.Add(this.cmbSort);
            this.filterPanel.Controls.Add(this.numMinBeds);
            this.filterPanel.Controls.Add(this.numMaxRate);

            // selectedHeader
            this.selectedHeader.Name = "selectedHeader";
            this.selectedHeader.Dock = DockStyle.Top;
            this.selectedHeader.Size = new Size(460, 52);
            this.selectedHeader.BackColor = Color.White;

            // lblSelectionStatus
            this.lblSelectionStatus.Name = "lblSelectionStatus";
            this.lblSelectionStatus.Text = "Your booking (0)";
            this.lblSelectionStatus.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblSelectionStatus.ForeColor = Color.FromArgb(39, 37, 55);
            this.lblSelectionStatus.Dock = DockStyle.Fill;
            this.lblSelectionStatus.Padding = new Padding(13, 0, 0, 0);
            this.lblSelectionStatus.AutoSize = false;

            // selectedFooter
            this.selectedFooter.Name = "selectedFooter";
            this.selectedFooter.Dock = DockStyle.Bottom;
            this.selectedFooter.Size = new Size(460, 185);
            this.selectedFooter.BackColor = Color.White;
            this.selectedFooter.Padding = new Padding(14, 5, 14, 16);

            // lblTotal
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Text = "Estimated total: ₱0.00";
            this.lblTotal.Dock = DockStyle.Top;
            this.lblTotal.Size = new Size(460, 57);
            this.lblTotal.Padding = new Padding(14, 7, 0, 0);
            this.lblTotal.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTotal.AutoSize = false;

            // lblCapacity
            this.lblCapacity.Name = "lblCapacity";
            this.lblCapacity.Text = "Select your rooms to continue";
            this.lblCapacity.Dock = DockStyle.Top;
            this.lblCapacity.Size = new Size(460, 41);
            this.lblCapacity.Padding = new Padding(14, 0, 0, 0);
            this.lblCapacity.Font = new Font("Segoe UI", 9F);
            this.lblCapacity.AutoSize = false;

            // btnContinue
            this.btnContinue.Name = "btnContinue";
            this.btnContinue.Text = "Log in & continue  →";
            this.btnContinue.Dock = DockStyle.Bottom;
            this.btnContinue.Size = new Size(420, 49);
            this.btnContinue.Enabled = false;
            this.btnContinue.BackColor = Color.FromArgb(255, 90, 77);
            this.btnContinue.ForeColor = Color.White;
            this.btnContinue.FlatStyle = FlatStyle.Flat;
            this.btnContinue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnContinue.UseVisualStyleBackColor = false;

            // selectedList
            this.selectedList.Name = "selectedList";
            this.selectedList.Dock = DockStyle.Fill;
            this.selectedList.AutoScroll = true;
            this.selectedList.WrapContents = false;
            this.selectedList.FlowDirection = FlowDirection.TopDown;
            this.selectedList.BackColor = Color.White;
            this.selectedList.Padding = new Padding(11, 15, 8, 10);

            // lblSelectedHint
            this.lblSelectedHint.Name = "lblSelectedHint";
            this.lblSelectedHint.Text = "Choose a room on the left to see your selection here.";
            this.lblSelectedHint.ForeColor = Color.FromArgb(100, 99, 117);
            this.lblSelectedHint.Font = new Font("Segoe UI", 10F);
            this.lblSelectedHint.Size = new Size(350, 70);
            this.lblSelectedHint.AutoSize = false;

            this.header.Controls.Add(this.lblBrand);
            this.header.Controls.Add(this.lblHeaderSubtitle);
            this.header.Controls.Add(this.btnClose);
            this.header.Controls.Add(this.btnGuestAccount);
            this.searchPanel.Controls.Add(this.lblSearchTitle);
            this.searchPanel.Controls.Add(this.lblCheckIn);
            this.searchPanel.Controls.Add(this.lblCheckOut);
            this.searchPanel.Controls.Add(this.lblAdults);
            this.searchPanel.Controls.Add(this.lblChildren);
            this.searchPanel.Controls.Add(this.lblRoomsWanted);
            this.searchPanel.Controls.Add(this.dtpArrival);
            this.searchPanel.Controls.Add(this.dtpDeparture);
            this.searchPanel.Controls.Add(this.lblArrivalTime);
            this.searchPanel.Controls.Add(this.lblDepartureTime);
            this.searchPanel.Controls.Add(this.txtArrivalTime);
            this.searchPanel.Controls.Add(this.txtDepartureTime);
            this.searchPanel.Controls.Add(this.numAdults);
            this.searchPanel.Controls.Add(this.numChildren);
            this.searchPanel.Controls.Add(this.numRooms);
            this.searchPanel.Controls.Add(this.btnSearch);
            this.mainSplit.Panel1.Controls.Add(this.availableList);
            this.mainSplit.Panel1.Controls.Add(this.lblResults);
            this.mainSplit.Panel1.Controls.Add(this.filterPanel);
            this.availableList.Controls.Add(this.lblAvailableHint);
            this.selectedHeader.Controls.Add(this.lblSelectionStatus);
            this.selectedFooter.Controls.Add(this.btnContinue);
            this.selectedFooter.Controls.Add(this.lblCapacity);
            this.selectedFooter.Controls.Add(this.lblTotal);
            this.mainSplit.Panel2.Controls.Add(this.selectedList);
            this.mainSplit.Panel2.Controls.Add(this.selectedFooter);
            this.mainSplit.Panel2.Controls.Add(this.selectedHeader);
            this.selectedList.Controls.Add(this.lblSelectedHint);
            this.Controls.Add(this.mainSplit);
            this.Controls.Add(this.searchPanel);
            this.Controls.Add(this.header);
            this.mainSplit.Panel1.Padding = new Padding(21, 19, 9, 14);
            this.mainSplit.Panel2.Padding = new Padding(9, 19, 21, 14);
            this.mainSplit.Panel1.BackColor = Color.FromArgb(246, 246, 250);
            this.mainSplit.Panel2.BackColor = Color.FromArgb(246, 246, 250);
            this.Name = "GuestRoomAvailabilityForm";
            this.Text = "Beyond Just Place  |  Browse rooms & reservations";
            this.BackColor = Color.FromArgb(247, 249, 252);
            this.Font = new Font("Segoe UI", 10F);
            this.ClientSize = new Size(1460, 880);
            this.MinimumSize = new Size(1150, 740);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.AutoScaleMode = AutoScaleMode.Dpi;
            ((System.ComponentModel.ISupportInitialize)(this.numAdults)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numChildren)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRooms)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinBeds)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxRate)).EndInit();
            this.mainSplit.Panel1.ResumeLayout(false);
            this.mainSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.mainSplit)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
