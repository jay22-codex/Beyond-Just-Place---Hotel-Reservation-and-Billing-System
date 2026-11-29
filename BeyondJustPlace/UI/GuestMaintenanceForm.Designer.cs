using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class GuestMaintenanceForm
    {
        private System.ComponentModel.IContainer components = null;
        private FlowLayoutPanel searchbar;
        private Label lblSearch;
        private TextBox search;
        private Button btnSearch;
        private Button btnRefresh;
        private SplitContainer split;
        private DataGridView grid;
        private TableLayoutPanel editor;
        private Label lblName;
        private Label lblContact;
        private Label lblEmail;
        private Label lblAddress;
        private Label lblIdType;
        private Label lblIdNumber;
        private Label lblIdVerified;
        private TextBox name;
        private TextBox contact;
        private TextBox email;
        private TextBox address;
        private TextBox idNumber;
        private ComboBox idType;
        private TextBox idVerified;
        private FlowLayoutPanel actions;
        private Button btnNew;
        private Button btnSave;
        private Button btnToggle;
        private Button btnDemo;
        private Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.searchbar = new FlowLayoutPanel();
            this.lblSearch = new Label();
            this.search = new TextBox();
            this.btnSearch = new Button();
            this.btnRefresh = new Button();
            this.split = new SplitContainer();
            this.grid = new DataGridView();
            this.editor = new TableLayoutPanel();
            this.lblName = new Label();
            this.lblContact = new Label();
            this.lblEmail = new Label();
            this.lblAddress = new Label();
            this.lblIdType = new Label();
            this.lblIdNumber = new Label();
            this.lblIdVerified = new Label();
            this.name = new TextBox();
            this.contact = new TextBox();
            this.email = new TextBox();
            this.address = new TextBox();
            this.idNumber = new TextBox();
            this.idType = new ComboBox();
            this.idVerified = new TextBox();
            this.actions = new FlowLayoutPanel();
            this.btnNew = new Button();
            this.btnSave = new Button();
            this.btnToggle = new Button();
            this.btnDemo = new Button();
            this.btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.split)).BeginInit();
            this.split.Panel1.SuspendLayout();
            this.split.Panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();

            // searchbar
            this.searchbar.Name = "searchbar";
            this.searchbar.Dock = DockStyle.Top;
            this.searchbar.Size = new Size(1330, 53);
            this.searchbar.Padding = new Padding(8);
            this.searchbar.BackColor = Color.FromArgb(128,128,255);

            // lblSearch
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Text = "Search Guest:";
            this.lblSearch.AutoSize = true;
            this.lblSearch.Margin = new Padding(8,9,8,4);
            this.lblSearch.Font = new Font("Arial",11F,FontStyle.Bold);

            // search
            this.search.Name = "search";
            this.search.Size = new Size(280, 28);

            // btnSearch
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Text = "Search";
            this.btnSearch.Size = new Size(140, 38);
            this.btnSearch.Font = new Font("Arial",10F,FontStyle.Bold);
            this.btnSearch.BackColor = Color.FromArgb(224,224,224);
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Margin = new Padding(5);

            // btnRefresh
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Size = new Size(140, 38);
            this.btnRefresh.Font = new Font("Arial",10F,FontStyle.Bold);
            this.btnRefresh.BackColor = Color.FromArgb(224,224,224);
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Margin = new Padding(5);

            // split
            this.split.Name = "split";
            this.split.Dock = DockStyle.Fill;
            this.split.Size = new Size(1330, 635);
            this.split.SplitterDistance = 760;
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

            // editor
            this.editor.Name = "editor";
            this.editor.Dock = DockStyle.Fill;
            this.editor.ColumnCount = 2;
            this.editor.RowCount = 7;
            this.editor.Padding = new Padding(12);

            // lblName
            this.lblName.Name = "lblName";
            this.lblName.Text = "Guest Name";
            this.lblName.AutoSize = false;
            this.lblName.Dock = DockStyle.Fill;
            this.lblName.TextAlign = ContentAlignment.MiddleLeft;
            this.lblName.Font = new Font("Arial",10F,FontStyle.Bold);

            // lblContact
            this.lblContact.Name = "lblContact";
            this.lblContact.Text = "Contact";
            this.lblContact.AutoSize = false;
            this.lblContact.Dock = DockStyle.Fill;
            this.lblContact.TextAlign = ContentAlignment.MiddleLeft;
            this.lblContact.Font = new Font("Arial",10F,FontStyle.Bold);

            // lblEmail
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Text = "Email";
            this.lblEmail.AutoSize = false;
            this.lblEmail.Dock = DockStyle.Fill;
            this.lblEmail.TextAlign = ContentAlignment.MiddleLeft;
            this.lblEmail.Font = new Font("Arial",10F,FontStyle.Bold);

            // lblAddress
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Text = "Address";
            this.lblAddress.AutoSize = false;
            this.lblAddress.Dock = DockStyle.Fill;
            this.lblAddress.TextAlign = ContentAlignment.MiddleLeft;
            this.lblAddress.Font = new Font("Arial",10F,FontStyle.Bold);

            // lblIdType
            this.lblIdType.Name = "lblIdType";
            this.lblIdType.Text = "ID Type";
            this.lblIdType.AutoSize = false;
            this.lblIdType.Dock = DockStyle.Fill;
            this.lblIdType.TextAlign = ContentAlignment.MiddleLeft;
            this.lblIdType.Font = new Font("Arial",10F,FontStyle.Bold);

            // lblIdNumber
            this.lblIdNumber.Name = "lblIdNumber";
            this.lblIdNumber.Text = "ID Number";
            this.lblIdNumber.AutoSize = false;
            this.lblIdNumber.Dock = DockStyle.Fill;
            this.lblIdNumber.TextAlign = ContentAlignment.MiddleLeft;
            this.lblIdNumber.Font = new Font("Arial",10F,FontStyle.Bold);

            // lblIdVerified
            this.lblIdVerified.Name = "lblIdVerified";
            this.lblIdVerified.Text = "ID Status";
            this.lblIdVerified.AutoSize = false;
            this.lblIdVerified.Dock = DockStyle.Fill;
            this.lblIdVerified.TextAlign = ContentAlignment.MiddleLeft;
            this.lblIdVerified.Font = new Font("Arial",10F,FontStyle.Bold);

            // name
            this.name.Name = "name";
            this.name.Dock = DockStyle.Fill;

            // contact
            this.contact.Name = "contact";
            this.contact.Dock = DockStyle.Fill;

            // email
            this.email.Name = "email";
            this.email.Dock = DockStyle.Fill;

            // address
            this.address.Name = "address";
            this.address.Dock = DockStyle.Fill;

            // idNumber
            this.idNumber.Name = "idNumber";
            this.idNumber.Dock = DockStyle.Fill;

            // idType
            this.idType.Name = "idType";
            this.idType.Dock = DockStyle.Fill;
            this.idType.DropDownStyle = ComboBoxStyle.DropDownList;

            // idVerified
            this.idVerified.Name = "idVerified";
            this.idVerified.Dock = DockStyle.Fill;
            this.idVerified.ReadOnly = true;
            this.idVerified.Text = "Not verified - Front Desk only";
            this.idVerified.BackColor = Color.FromArgb(235,234,246);

            // actions
            this.actions.Name = "actions";
            this.actions.Dock = DockStyle.Bottom;
            this.actions.Size = new Size(1330, 62);
            this.actions.Padding = new Padding(6);
            this.actions.BackColor = Color.FromArgb(128,128,255);

            // btnNew
            this.btnNew.Name = "btnNew";
            this.btnNew.Text = "New Guest";
            this.btnNew.Size = new Size(140, 38);
            this.btnNew.Font = new Font("Arial",10F,FontStyle.Bold);
            this.btnNew.BackColor = Color.FromArgb(224,224,224);
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Margin = new Padding(5);

            // btnSave
            this.btnSave.Name = "btnSave";
            this.btnSave.Text = "Save / Update";
            this.btnSave.Size = new Size(150, 38);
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

            // btnDemo
            this.btnDemo.Name = "btnDemo";
            this.btnDemo.Text = "Create 50 DEMO Guests";
            this.btnDemo.Size = new Size(190, 38);
            this.btnDemo.Font = new Font("Arial",10F,FontStyle.Bold);
            this.btnDemo.BackColor = Color.FromArgb(224,224,224);
            this.btnDemo.UseVisualStyleBackColor = false;
            this.btnDemo.Margin = new Padding(5);

            // btnClose
            this.btnClose.Name = "btnClose";
            this.btnClose.Text = "Close";
            this.btnClose.Size = new Size(140, 38);
            this.btnClose.Font = new Font("Arial",10F,FontStyle.Bold);
            this.btnClose.BackColor = Color.FromArgb(224,224,224);
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Margin = new Padding(5);

            this.searchbar.Controls.Add(this.lblSearch);
            this.searchbar.Controls.Add(this.search);
            this.searchbar.Controls.Add(this.btnSearch);
            this.searchbar.Controls.Add(this.btnRefresh);
            this.split.Panel1.Controls.Add(this.grid);
            this.split.Panel2.Controls.Add(this.editor);
            this.actions.Controls.Add(this.btnNew);
            this.actions.Controls.Add(this.btnSave);
            this.actions.Controls.Add(this.btnToggle);
            this.actions.Controls.Add(this.btnDemo);
            this.actions.Controls.Add(this.btnClose);
            this.Controls.Add(this.split);
            this.Controls.Add(this.actions);
            this.Controls.Add(this.searchbar);
            this.editor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 135F));
            this.editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.editor.RowStyles.Add(new RowStyle(SizeType.Percent, 14.285714F));
            this.editor.RowStyles.Add(new RowStyle(SizeType.Percent, 14.285714F));
            this.editor.RowStyles.Add(new RowStyle(SizeType.Percent, 14.285714F));
            this.editor.RowStyles.Add(new RowStyle(SizeType.Percent, 14.285714F));
            this.editor.RowStyles.Add(new RowStyle(SizeType.Percent, 14.285714F));
            this.editor.RowStyles.Add(new RowStyle(SizeType.Percent, 14.285714F));
            this.editor.RowStyles.Add(new RowStyle(SizeType.Percent, 14.285714F));
            this.editor.Controls.Add(this.lblName, 0, 0);
            this.editor.Controls.Add(this.name, 1, 0);
            this.editor.Controls.Add(this.lblContact, 0, 1);
            this.editor.Controls.Add(this.contact, 1, 1);
            this.editor.Controls.Add(this.lblEmail, 0, 2);
            this.editor.Controls.Add(this.email, 1, 2);
            this.editor.Controls.Add(this.lblAddress, 0, 3);
            this.editor.Controls.Add(this.address, 1, 3);
            this.editor.Controls.Add(this.lblIdType, 0, 4);
            this.editor.Controls.Add(this.idType, 1, 4);
            this.editor.Controls.Add(this.lblIdNumber, 0, 5);
            this.editor.Controls.Add(this.idNumber, 1, 5);
            this.editor.Controls.Add(this.lblIdVerified, 0, 6);
            this.editor.Controls.Add(this.idVerified, 1, 6);
            this.idType.Items.AddRange(new object[] { "National ID", "Passport", "Driver's License", "Student ID", "Other" });
            this.Text = "Beyond Just Place - Guest Maintenance / 50 Records";
            this.ClientSize = new Size(1330,750);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(241,239,249);
            this.Font = new Font("Arial",10F);
            this.MinimumSize = new Size(780,510);
            this.Name = "GuestMaintenanceForm";
            this.split.Panel1.ResumeLayout(false);
            this.split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.split)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
