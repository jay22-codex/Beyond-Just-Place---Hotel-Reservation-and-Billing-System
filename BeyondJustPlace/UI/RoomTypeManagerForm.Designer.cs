using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class RoomTypeManagerForm
    {
        private System.ComponentModel.IContainer components = null;
        private SplitContainer split;
        private DataGridView grid;
        private TableLayoutPanel table;
        private Label lblType;
        private Label lblRate;
        private Label lblCapacity;
        private Label lblBeds;
        private Label lblSize;
        private Label lblFee;
        private Label lblDescription;
        private Label lblAmenities;
        private Label lblStatus;
        private TextBox name;
        private NumericUpDown rate;
        private NumericUpDown capacity;
        private NumericUpDown beds;
        private NumericUpDown size;
        private NumericUpDown fee;
        private TextBox description;
        private TextBox amenities;
        private CheckBox active;
        private FlowLayoutPanel actions;
        private Button btnNew;
        private Button btnSave;
        private Button btnToggle;
        private Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.split = new SplitContainer();
            this.grid = new DataGridView();
            this.table = new TableLayoutPanel();
            this.lblType = new Label();
            this.lblRate = new Label();
            this.lblCapacity = new Label();
            this.lblBeds = new Label();
            this.lblSize = new Label();
            this.lblFee = new Label();
            this.lblDescription = new Label();
            this.lblAmenities = new Label();
            this.lblStatus = new Label();
            this.name = new TextBox();
            this.rate = new NumericUpDown();
            this.capacity = new NumericUpDown();
            this.beds = new NumericUpDown();
            this.size = new NumericUpDown();
            this.fee = new NumericUpDown();
            this.description = new TextBox();
            this.amenities = new TextBox();
            this.active = new CheckBox();
            this.actions = new FlowLayoutPanel();
            this.btnNew = new Button();
            this.btnSave = new Button();
            this.btnToggle = new Button();
            this.btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.split)).BeginInit();
            this.split.Panel1.SuspendLayout();
            this.split.Panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.capacity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.beds)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.size)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fee)).BeginInit();
            this.SuspendLayout();

            // split
            this.split.Name = "split";
            this.split.Dock = DockStyle.Fill;
            this.split.Size = new Size(1320, 630);
            this.split.SplitterDistance = 770;
            this.split.SplitterWidth = 6;

            // grid
            this.grid.Name = "grid";
            this.grid.Dock = DockStyle.Fill;
            this.grid.ReadOnly = true;
            this.grid.MultiSelect = false;
            this.grid.AutoGenerateColumns = true;
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.BackgroundColor = Color.White;
            this.grid.RowHeadersVisible = false;
            this.grid.ColumnHeadersHeight = 38;

            // table
            this.table.Name = "table";
            this.table.Dock = DockStyle.Fill;
            this.table.ColumnCount = 2;
            this.table.RowCount = 9;
            this.table.Padding = new Padding(15);

            // lblType
            this.lblType.Name = "lblType";
            this.lblType.Text = "Room Type";
            this.lblType.AutoSize = false;
            this.lblType.Dock = DockStyle.Fill;
            this.lblType.TextAlign = ContentAlignment.MiddleLeft;
            this.lblType.Font = new Font("Arial", 10F, FontStyle.Bold);

            // lblRate
            this.lblRate.Name = "lblRate";
            this.lblRate.Text = "Rate / Night (PHP)";
            this.lblRate.AutoSize = false;
            this.lblRate.Dock = DockStyle.Fill;
            this.lblRate.TextAlign = ContentAlignment.MiddleLeft;
            this.lblRate.Font = new Font("Arial", 10F, FontStyle.Bold);

            // lblCapacity
            this.lblCapacity.Name = "lblCapacity";
            this.lblCapacity.Text = "Guest Capacity";
            this.lblCapacity.AutoSize = false;
            this.lblCapacity.Dock = DockStyle.Fill;
            this.lblCapacity.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCapacity.Font = new Font("Arial", 10F, FontStyle.Bold);

            // lblBeds
            this.lblBeds.Name = "lblBeds";
            this.lblBeds.Text = "Number of Beds";
            this.lblBeds.AutoSize = false;
            this.lblBeds.Dock = DockStyle.Fill;
            this.lblBeds.TextAlign = ContentAlignment.MiddleLeft;
            this.lblBeds.Font = new Font("Arial", 10F, FontStyle.Bold);

            // lblSize
            this.lblSize.Name = "lblSize";
            this.lblSize.Text = "Size (m²)";
            this.lblSize.AutoSize = false;
            this.lblSize.Dock = DockStyle.Fill;
            this.lblSize.TextAlign = ContentAlignment.MiddleLeft;
            this.lblSize.Font = new Font("Arial", 10F, FontStyle.Bold);

            // lblFee
            this.lblFee.Name = "lblFee";
            this.lblFee.Text = "Reservation Fee";
            this.lblFee.AutoSize = false;
            this.lblFee.Dock = DockStyle.Fill;
            this.lblFee.TextAlign = ContentAlignment.MiddleLeft;
            this.lblFee.Font = new Font("Arial", 10F, FontStyle.Bold);

            // lblDescription
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Text = "Description";
            this.lblDescription.AutoSize = false;
            this.lblDescription.Dock = DockStyle.Fill;
            this.lblDescription.TextAlign = ContentAlignment.MiddleLeft;
            this.lblDescription.Font = new Font("Arial", 10F, FontStyle.Bold);

            // Amenities are comma-separated and entered by hotel administration.
            this.lblAmenities.Name = "lblAmenities";
            this.lblAmenities.Text = "Amenities (comma-separated)";
            this.lblAmenities.Dock = DockStyle.Fill;
            this.lblAmenities.TextAlign = ContentAlignment.MiddleLeft;
            this.lblAmenities.Font = new Font("Arial", 9F, FontStyle.Bold);
            this.amenities.Name = "amenities";
            this.amenities.Dock = DockStyle.Fill;
            this.amenities.MaxLength = 1000;
            this.amenities.Multiline = true;
            this.amenities.ScrollBars = ScrollBars.Vertical;

            // lblStatus
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "Status";
            this.lblStatus.AutoSize = false;
            this.lblStatus.Dock = DockStyle.Fill;
            this.lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            this.lblStatus.Font = new Font("Arial", 10F, FontStyle.Bold);

            // name
            this.name.Name = "name";
            this.name.Dock = DockStyle.Fill;
            this.name.MaxLength = 100;

            // rate
            this.rate.Name = "rate";
            this.rate.Dock = DockStyle.Fill;
            this.rate.Maximum = new decimal(new int[] {10000000, 0, 0, 0});
            this.rate.Minimum = new decimal(new int[] {0,0,0,0});
            this.rate.DecimalPlaces = 2;
            this.rate.ThousandsSeparator = true;
            this.rate.Font = new Font("Arial", 11F);

            // capacity
            this.capacity.Name = "capacity";
            this.capacity.Dock = DockStyle.Fill;
            this.capacity.Maximum = new decimal(new int[] {50, 0, 0, 0});
            this.capacity.Minimum = new decimal(new int[] {0,0,0,0});
            this.capacity.DecimalPlaces = 0;
            this.capacity.ThousandsSeparator = false;
            this.capacity.Font = new Font("Arial", 11F);

            // beds
            this.beds.Name = "beds";
            this.beds.Dock = DockStyle.Fill;
            this.beds.Maximum = new decimal(new int[] {30, 0, 0, 0});
            this.beds.Minimum = new decimal(new int[] {0,0,0,0});
            this.beds.DecimalPlaces = 0;
            this.beds.ThousandsSeparator = false;
            this.beds.Font = new Font("Arial", 11F);

            // size
            this.size.Name = "size";
            this.size.Dock = DockStyle.Fill;
            this.size.Maximum = new decimal(new int[] {1000, 0, 0, 0});
            this.size.Minimum = new decimal(new int[] {0,0,0,0});
            this.size.DecimalPlaces = 0;
            this.size.ThousandsSeparator = false;
            this.size.Font = new Font("Arial", 11F);

            // fee
            this.fee.Name = "fee";
            this.fee.Dock = DockStyle.Fill;
            this.fee.Maximum = new decimal(new int[] {1000000, 0, 0, 0});
            this.fee.Minimum = new decimal(new int[] {0,0,0,0});
            this.fee.DecimalPlaces = 2;
            this.fee.Value = new decimal(new int[] {1000, 0, 0, 0});
            this.fee.Enabled = false;
            this.fee.ThousandsSeparator = true;
            this.fee.Font = new Font("Arial", 11F);

            // description
            this.description.Name = "description";
            this.description.Dock = DockStyle.Fill;
            this.description.MaxLength = 500;
            this.description.Multiline = true;
            this.description.ScrollBars = ScrollBars.Vertical;

            // active
            this.active.Name = "active";
            this.active.Text = "Active / bookable";
            this.active.Checked = true;
            this.active.AutoSize = true;

            // actions
            this.actions.Name = "actions";
            this.actions.Dock = DockStyle.Bottom;
            this.actions.Size = new Size(1320, 60);
            this.actions.BackColor = Color.FromArgb(128,128,255);
            this.actions.Padding = new Padding(7);

            // btnNew
            this.btnNew.Name = "btnNew";
            this.btnNew.Text = "New Type";
            this.btnNew.Size = new Size(140, 38);
            this.btnNew.Font = new Font("Arial",10F,FontStyle.Bold);
            this.btnNew.BackColor = Color.FromArgb(224,224,224);
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Margin = new Padding(5);

            // btnSave
            this.btnSave.Name = "btnSave";
            this.btnSave.Text = "Save Type";
            this.btnSave.Size = new Size(140, 38);
            this.btnSave.Font = new Font("Arial",10F,FontStyle.Bold);
            this.btnSave.BackColor = Color.FromArgb(224,224,224);
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Margin = new Padding(5);

            // btnToggle
            this.btnToggle.Name = "btnToggle";
            this.btnToggle.Text = "Activate / Deactivate";
            this.btnToggle.Size = new Size(190, 38);
            this.btnToggle.Font = new Font("Arial",10F,FontStyle.Bold);
            this.btnToggle.BackColor = Color.FromArgb(224,224,224);
            this.btnToggle.UseVisualStyleBackColor = false;
            this.btnToggle.Margin = new Padding(5);

            // btnClose
            this.btnClose.Name = "btnClose";
            this.btnClose.Text = "Close";
            this.btnClose.Size = new Size(140, 38);
            this.btnClose.Font = new Font("Arial",10F,FontStyle.Bold);
            this.btnClose.BackColor = Color.FromArgb(224,224,224);
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Margin = new Padding(5);

            this.split.Panel1.Controls.Add(this.grid);
            this.split.Panel2.Controls.Add(this.table);
            this.actions.Controls.Add(this.btnNew);
            this.actions.Controls.Add(this.btnSave);
            this.actions.Controls.Add(this.btnToggle);
            this.actions.Controls.Add(this.btnClose);
            this.Controls.Add(this.split);
            this.Controls.Add(this.actions);
            this.table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145F));
            this.table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.table.RowStyles.Add(new RowStyle(SizeType.Percent, 11.111F));
            this.table.RowStyles.Add(new RowStyle(SizeType.Percent, 11.111F));
            this.table.RowStyles.Add(new RowStyle(SizeType.Percent, 11.111F));
            this.table.RowStyles.Add(new RowStyle(SizeType.Percent, 11.111F));
            this.table.RowStyles.Add(new RowStyle(SizeType.Percent, 11.111F));
            this.table.RowStyles.Add(new RowStyle(SizeType.Percent, 11.111F));
            this.table.RowStyles.Add(new RowStyle(SizeType.Percent, 11.111F));
            this.table.RowStyles.Add(new RowStyle(SizeType.Percent, 11.111F));
            this.table.Controls.Add(this.lblType, 0, 0);
            this.table.Controls.Add(this.name, 1, 0);
            this.table.Controls.Add(this.lblRate, 0, 1);
            this.table.Controls.Add(this.rate, 1, 1);
            this.table.Controls.Add(this.lblCapacity, 0, 2);
            this.table.Controls.Add(this.capacity, 1, 2);
            this.table.Controls.Add(this.lblBeds, 0, 3);
            this.table.Controls.Add(this.beds, 1, 3);
            this.table.Controls.Add(this.lblSize, 0, 4);
            this.table.Controls.Add(this.size, 1, 4);
            this.table.Controls.Add(this.lblFee, 0, 5);
            this.table.Controls.Add(this.fee, 1, 5);
            this.table.Controls.Add(this.lblDescription, 0, 6);
            this.table.Controls.Add(this.description, 1, 6);
            this.table.RowStyles.Add(new RowStyle(SizeType.Percent, 11.112F));
            this.table.Controls.Add(this.lblAmenities, 0, 7);
            this.table.Controls.Add(this.amenities, 1, 7);
            this.table.Controls.Add(this.lblStatus, 0, 8);
            this.table.Controls.Add(this.active, 1, 8);
            this.Text = "Beyond Just Place - Room Types / Rate Setup";
            this.ClientSize = new Size(1320,690);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(241,239,249);
            this.Font = new Font("Arial",10F);
            this.MinimumSize = new Size(780,510);
            this.Name = "RoomTypeManagerForm";
            this.split.Panel1.ResumeLayout(false);
            this.split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.split)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.capacity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.beds)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.size)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fee)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
