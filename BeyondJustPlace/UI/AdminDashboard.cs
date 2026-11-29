using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BusinessLogic;

namespace UI
{
    public partial class AdminDashboard : Form
    {
        private readonly AdminDataService adminService = new AdminDataService();
        private readonly ReservationOverviewService reservationOverview = new ReservationOverviewService();
        private readonly Timer refreshTimer = new Timer();
        private bool loadingDashboard;
        private MdiClient adminMdiClient;
        private Form currentAdminPage;
        private bool changingAdminPage;

        public AdminDashboard()
        {
            InitializeComponent();

            WindowState = FormWindowState.Maximized;
            refreshTimer.Interval = 5000;
            refreshTimer.Tick += (s, e) => RefreshDashboard(false);

            Resize += (s, e) => ArrangeAdminDashboard();
            btnAdminSearch.Click += (s, e) => RefreshDashboard(true);
            txtAdminSearch.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    RefreshDashboard(true);
                }
            };
            UiPolish.Apply(this);
            ArrangeAdminDashboard();
            btnDashboard.Click -= BtnDashboard_Click;
            btnDashboard.Click += BtnDashboard_Click;
            btnRoomTypes.Click += (s,e) =>
            {
                if (!CurrentUserSession.RequireAdmin(this)) return;
                ShowAdminPage(new RoomTypeManagerForm());
            };
            btnGuestRecords.Click += (s,e) =>
            {
                if (!CurrentUserSession.RequireAdmin(this)) return;
                ShowAdminPage(new GuestMaintenanceForm());
            };
            btnAvailability.Click += (s,e)=>ShowAvailability();
            btnAuditHistory.Click += (s,e) =>
            {
                if(!CurrentUserSession.RequireAdmin(this))return;
                try { ShowReadOnlyTable("Audit History - Read Only",
                    new HotelAuditAndBackupService().GetRecentAuditEvents()); }
                catch(Exception ex){MessageBox.Show(ex.Message,"Audit History",MessageBoxButtons.OK,MessageBoxIcon.Error);}
            };
            btnBackupDatabase.Click += (s,e) =>
            {
                if(!CurrentUserSession.RequireAdmin(this))return;
                using(SaveFileDialog dialog=new SaveFileDialog())
                {
                    dialog.Title="Save LocalDB Backup";
                    dialog.Filter="SQL Server Backup (*.bak)|*.bak";
                    dialog.FileName="BeyondJustPlace_"+DateTime.Today.ToString("yyyyMMdd")+".bak";
                    if(dialog.ShowDialog(this)!=DialogResult.OK)return;
                    try
                    {
                        new HotelAuditAndBackupService().BackupDatabase(dialog.FileName,CurrentUserSession.Username);
                        MessageBox.Show(this,"Database backup saved. Keep it in a secure location and test restoration using SQL Server Management Studio.",
                            "Backup Created",MessageBoxButtons.OK,MessageBoxIcon.Information);
                    }
                    catch(Exception ex){MessageBox.Show(this,ex.Message,"Backup Failed",MessageBoxButtons.OK,MessageBoxIcon.Error);}
                }
            };
            btnDeactivatedRecords.Click += (s, e) =>
            {
                if (!CurrentUserSession.RequireAdmin(this)) return;
                ShowAdminPage(new DeactivatedRecordsForm());
            };
            try { this.Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            button1.Click -= ManageRooms_Click;
            button1.Click += ManageRooms_Click;
            button2.Click -= ManageUsers_Click;
            button2.Click += ManageUsers_Click;
            button3.Text = "View Reservations (Read Only)";
            button3.Click -= ViewReservations_Click;
            button3.Click += ViewReservations_Click;
            button4.Click -= ViewBillingRecords_Click;
            button4.Click += ViewBillingRecords_Click;

            // The admin navigation stays visible while its pages open as
            // genuine Windows Forms MDI children in the main content area.
            InitializeAdminMdi();
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            RefreshDashboard(true);
            refreshTimer.Start();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            refreshTimer.Stop();
            refreshTimer.Dispose();
            base.OnFormClosed(e);
        }

        private void BtnDashboard_Click(object sender, EventArgs e)
        {
            ShowAdminDashboard();
        }

        private void InitializeAdminMdi()
        {
            IsMdiContainer = true;
            foreach (Control control in Controls)
            {
                adminMdiClient = control as MdiClient;
                if (adminMdiClient != null) break;
            }
            if (adminMdiClient == null)
                throw new InvalidOperationException("Could not initialize the Admin MDI workspace.");

            adminMdiClient.Dock = DockStyle.None;
            adminMdiClient.BackColor = Color.FromArgb(241, 239, 249);
            adminMdiClient.Visible = false;
            Resize += (s, e) => ArrangeAdminMdi();
            ArrangeAdminMdi();
        }

        private void ArrangeAdminMdi()
        {
            if (adminMdiClient == null) return;
            int left = Math.Max(splitter1.Right, btnDashboard.Right) + 5;
            adminMdiClient.SetBounds(left, 0,
                Math.Max(100, ClientSize.Width - left), Math.Max(100, ClientSize.Height));
        }

        private void SetDashboardContentVisible(bool visible)
        {
            label2.Visible = visible;
            groupBoxTotalReservation.Visible = visible;
            groupBox1.Visible = visible;
            groupBox2.Visible = visible;
            groupBox3.Visible = visible;
            groupBox4.Visible = visible;
            groupBox5.Visible = visible;
        }

        private bool CloseAdminMdiPages()
        {
            foreach (Form page in MdiChildren)
            {
                page.Close();
                // Do not discard a page if it rejected a close request.
                if (!page.IsDisposed) return false;
            }
            return true;
        }

        private void ShowAdminDashboard()
        {
            changingAdminPage = true;
            try
            {
                if (!CloseAdminMdiPages()) return;
                currentAdminPage = null;
                if (adminMdiClient != null) adminMdiClient.Visible = false;
                SetDashboardContentVisible(true);
                RefreshDashboard(true);
            }
            finally { changingAdminPage = false; }
        }

        private void ShowAdminPage(Form page)
        {
            if (page == null) return;
            if (!CurrentUserSession.RequireAdmin(this))
            {
                page.Dispose();
                return;
            }
            changingAdminPage = true;
            try
            {
                if (!CloseAdminMdiPages())
                {
                    page.Dispose();
                    return;
                }
                currentAdminPage = null;
                SetDashboardContentVisible(false);
                ArrangeAdminMdi();
                adminMdiClient.Visible = true;
                adminMdiClient.BringToFront();

                // Dynamic tables/managers need an in-page title because MDI
                // pages are borderless; existing designer pages have headers.
                if (page.GetType() == typeof(Form))
                {
                    Panel heading = new Panel
                    {
                        Dock = DockStyle.Top, Height = 59,
                        BackColor = Color.FromArgb(76, 61, 135)
                    };
                    heading.Controls.Add(new Label
                    {
                        Text = page.Text, Dock = DockStyle.Fill,
                        ForeColor = Color.White, Font = new Font("Arial", 16F, FontStyle.Bold),
                        Padding = new Padding(17, 0, 0, 0),
                        TextAlign = ContentAlignment.MiddleLeft
                    });
                    page.Controls.Add(heading);
                    heading.BringToFront();
                }

                page.MdiParent = this;
                page.FormBorderStyle = FormBorderStyle.None;
                page.ControlBox = false;
                page.MinimumSize = Size.Empty;
                page.StartPosition = FormStartPosition.Manual;
                page.FormClosed += (s, e) =>
                {
                    if (!changingAdminPage && !IsDisposed && ReferenceEquals(currentAdminPage, page))
                        ShowAdminDashboard();
                };
                currentAdminPage = page;
                page.Show();
                page.WindowState = FormWindowState.Maximized;
                page.BringToFront();
            }
            catch (Exception ex)
            {
                page.Dispose();
                if (adminMdiClient != null) adminMdiClient.Visible = false;
                SetDashboardContentVisible(true);
                ShowAdminError(ex);
            }
            finally { changingAdminPage = false; }
        }

        private void RefreshDashboard(bool showError)
        {
            if (loadingDashboard || IsDisposed) return;
            loadingDashboard = true;
            try
            {
                AdminDashboardSnapshot snapshot = adminService.GetDashboardSnapshot();
                label3.Text = snapshot.TotalReservations.ToString();
                label4.Text = snapshot.CheckedIn.ToString();
                label5.Text = snapshot.PendingReservations.ToString();
                label6.Text = "PHP " + snapshot.TotalRevenue.ToString("N2");

                int selectedId = 0;
                if (dgvAdminReservations.CurrentRow != null)
                {
                    DataRowView previous = dgvAdminReservations.CurrentRow.DataBoundItem as DataRowView;
                    if (previous != null)
                        selectedId = Convert.ToInt32(previous["ReservationId"]);
                }
                DataTable table = reservationOverview.GetReservations(txtAdminSearch.Text.Trim(), includeInactiveGuests: true);
                dgvAdminReservations.DataSource = table;
                string[] columns = {
                    "ReservationId", "GuestName", "ContactNumber", "Email", "RoomNumbers",
                    "RoomCount", "BedCount", "NumberOfGuests", "Adults", "Children",
                    "CheckInDisplay", "CheckOutDisplay", "IdVerified", "DepositStatus",
                    "ReservationStatus"
                };
                foreach (DataGridViewColumn column in dgvAdminReservations.Columns)
                    column.Visible = Array.IndexOf(columns, column.Name) >= 0;
                SetAdminHeader("ReservationId", "Booking #");
                SetAdminHeader("GuestName", "Guest");
                SetAdminHeader("ContactNumber", "Contact");
                SetAdminHeader("RoomNumbers", "Room(s)");
                SetAdminHeader("RoomCount", "Room qty");
                SetAdminHeader("NumberOfGuests", "Guests");
                SetAdminHeader("BedCount", "Beds");
                SetAdminHeader("CheckInDisplay", "Check-in");
                SetAdminHeader("CheckOutDisplay", "Check-out");
                SetAdminHeader("IdVerified", "ID checked");
                SetAdminHeader("DepositStatus", "Deposit");
                SetAdminHeader("ReservationStatus", "Status");
                foreach (DataGridViewColumn column in dgvAdminReservations.Columns)
                {
                    if (!column.Visible) continue;
                    column.FillWeight = 76;
                    column.MinimumWidth = 60;
                }
                SetAdminColumn("GuestName", 150, 130);
                SetAdminColumn("ContactNumber", 115, 100);
                SetAdminColumn("Email", 135, 120);
                SetAdminColumn("RoomNumbers", 110, 95);
                SetAdminColumn("CheckInDisplay", 125, 118);
                SetAdminColumn("CheckOutDisplay", 125, 118);
                SetAdminColumn("ReservationStatus", 100, 88);
                if (selectedId > 0)
                {
                    foreach (DataGridViewRow gridRow in dgvAdminReservations.Rows)
                    {
                        DataRowView record = gridRow.DataBoundItem as DataRowView;
                        if (record != null && Convert.ToInt32(record["ReservationId"]) == selectedId)
                        {
                            dgvAdminReservations.CurrentCell = gridRow.Cells["GuestName"];
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (showError)
                    MessageBox.Show(ex.Message, "Admin Dashboard Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { loadingDashboard = false; }
        }

        private void SetAdminHeader(string column, string caption)
        {
            if (dgvAdminReservations.Columns.Contains(column))
                dgvAdminReservations.Columns[column].HeaderText = caption;
        }
        private void SetAdminColumn(string column, float weight, int minimumWidth)
        {
            if (dgvAdminReservations.Columns.Contains(column))
            {
                dgvAdminReservations.Columns[column].FillWeight = weight;
                dgvAdminReservations.Columns[column].MinimumWidth = minimumWidth;
            }
        }
        private void ArrangeAdminDashboard()
        {
            if (ClientSize.Width < 720) return;
            int x = 253;
            int width = Math.Max(700, ClientSize.Width - x - 27);
            int gap = 15;
            int cardWidth = (width - gap * 3) / 4;
            GroupBox[] cards = {groupBoxTotalReservation, groupBox1, groupBox2, groupBox3};
            Label[] totals = {label3, label4, label5, label6};
            for (int i = 0; i < cards.Length; i++)
            {
                cards[i].SetBounds(x + i * (cardWidth + gap), 88, cardWidth, 154);
                totals[i].SetBounds(10, 45, cardWidth - 20, 87);
                totals[i].Font = new Font("Arial", i == 3 ? 21F : 29F, FontStyle.Bold);
            }
            groupBox5.SetBounds(x, 257, width, 117);
            groupBox4.SetBounds(x, 386, width, Math.Max(235, ClientSize.Height - 408));
            Button[] buttons = {button1, button2, button3, button4};
            int buttonWidth = Math.Max(115, (width - 65) / 4);
            for (int i = 0; i < buttons.Length; i++)
                buttons[i].SetBounds(16 + i * (buttonWidth + 11), 34, buttonWidth, 60);
            txtAdminSearch.SetBounds(110, 35, Math.Max(200, width - 295), 27);
            btnAdminSearch.SetBounds(width - 170, 31, 146, 32);
            dgvAdminReservations.SetBounds(16, 73, width - 32,
                Math.Max(120, groupBox4.Height - 90));
        }

        private void ManageRooms_Click(object sender, EventArgs e)
        {
            ShowRoomManager();
        }

        private void ManageUsers_Click(object sender, EventArgs e)
        {
            ShowUserManager();
        }

        private void ViewReservations_Click(object sender, EventArgs e)
        {
            ShowReservationManager();
        }

        private void ViewBillingRecords_Click(object sender, EventArgs e)
        {
            ShowReadOnlyTable("Billing Records", adminService.GetPayments());
        }

        private void ShowReservationManager()
        {
            // Administration may inspect reservation records but cannot verify
            // guest identity, confirm/cancel bookings, or verify payments.
            // All of those actions are on Front Desk screens.
            ShowReadOnlyTable("Reservation Records - Read Only", adminService.GetReservations());
        }

        private void ShowAvailability()
        {
            {
                Form form=CreateDialog("Room Availability",1050,680);
                DateTimePicker date=new DateTimePicker{Dock=DockStyle.Top,Format=DateTimePickerFormat.Long,Height=37};
                DataGridView grid=CreateGrid();
                Button refresh=CreateActionButton("Refresh Date");
                FlowLayoutPanel actions=CreateActionBar();
                actions.Controls.Add(refresh);
                Action load=()=>{grid.DataSource=new HotelEnhancementService().GetAvailabilityForDate(date.Value);};
                date.ValueChanged+=(s,e)=>{try{load();}catch(Exception ex){ShowAdminError(ex);}};
                refresh.Click+=(s,e)=>{try{load();}catch(Exception ex){ShowAdminError(ex);}};
                form.Controls.Add(grid);form.Controls.Add(actions);form.Controls.Add(date);
                try{load();}catch(Exception ex){ShowAdminError(ex);}
                ShowAdminPage(form);
            }
        }

        private void ShowRoomManager()
        {
            if (!CurrentUserSession.RequireAdmin(this)) return;
            Form form = CreateDialog("Manage Rooms", 1050, 620);
            DataGridView grid = CreateGrid();
            grid.Dock = DockStyle.Fill;

            FlowLayoutPanel actions = CreateActionBar();
            Button add = CreateActionButton("Add Room");
            Button edit = CreateActionButton("Edit Selected");
            Button delete = CreateActionButton("Activate / Deactivate");
            Button refresh = CreateActionButton("Refresh");
            Button close = CreateActionButton("Close");
            actions.Controls.AddRange(new Control[] { add, edit, delete, refresh, close });

            form.Controls.Add(grid);
            form.Controls.Add(actions);

            Action load = () => {grid.DataSource = adminService.GetRooms();
                if(grid.Columns.Contains("RoomId"))grid.Columns["RoomId"].Visible=false;
                if(grid.Columns.Contains("Description"))grid.Columns["Description"].Visible=false;
                if(grid.Columns.Contains("SizeSqm"))grid.Columns["SizeSqm"].Visible=false;};
            add.Click += (s, e) =>
            {
                RoomEditorData data = ShowRoomEditor(null);
                if (data == null) return;
                try
                {
                    int roomId=adminService.AddRoom(data.RoomNumber, data.RoomType, data.Rate,
                        data.Capacity, data.ReservationFee, data.Status);
                    new HotelEnhancementService().SetRoomDetails(roomId,data.BedCount,data.SizeSqm,data.Description);
                    load(); RefreshDashboard(false);
                }
                catch (Exception ex) { ShowAdminError(ex); }
            };
            edit.Click += (s, e) =>
            {
                if (grid.CurrentRow == null) { MessageBox.Show("Select a room first.", "Beyond Just Place"); return; }
                DataRowView view = grid.CurrentRow.DataBoundItem as DataRowView;
                if (view == null) return;
                RoomEditorData existing = new RoomEditorData
                {
                    RoomId = Convert.ToInt32(view["RoomId"]),
                    RoomNumber = Convert.ToString(view["RoomNumber"]),
                    RoomType = Convert.ToString(view["RoomType"]),
                    Rate = Convert.ToDecimal(view["RoomRate"]),
                    Capacity = view["RoomCapacity"] == DBNull.Value ? 1 : Convert.ToInt32(view["RoomCapacity"]),
                    ReservationFee = view["ReservationFee"] == DBNull.Value ? 0m : Convert.ToDecimal(view["ReservationFee"]),
                    Status = Convert.ToString(view["RoomStatus"]),
                    BedCount=view["BedCount"]==DBNull.Value?1:Convert.ToInt32(view["BedCount"]),
                    SizeSqm=view["SizeSqm"]==DBNull.Value?24:Convert.ToInt32(view["SizeSqm"]),
                    Description=Convert.ToString(view["Description"]),
                    IsActive=Convert.ToBoolean(view["IsActive"])
                };
                RoomEditorData data = ShowRoomEditor(existing);
                if (data == null) return;
                try
                {
                    adminService.UpdateRoom(existing.RoomId, data.RoomNumber, data.RoomType,
                        data.Rate, data.Capacity, data.ReservationFee, data.Status);
                    new HotelEnhancementService().SetRoomDetails(existing.RoomId,data.BedCount,data.SizeSqm,data.Description);
                    load(); RefreshDashboard(false);
                }
                catch (Exception ex) { ShowAdminError(ex); }
            };
            delete.Click += (s, e) =>
            {
                if (grid.CurrentRow == null) { MessageBox.Show("Select a room first.", "Beyond Just Place"); return; }
                DataRowView view = grid.CurrentRow.DataBoundItem as DataRowView;
                if (view == null) return;
                bool wasActive=Convert.ToBoolean(view["IsActive"]);
                if (MessageBox.Show((wasActive?"Deactivate ":"Reactivate ")+"room " + view["RoomNumber"] + "?", "Room Status",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                try
                {
                    new HotelEnhancementService().SetRoomActive(Convert.ToInt32(view["RoomId"]),!wasActive);
                    load(); RefreshDashboard(false);
                }
                catch (Exception ex) { ShowAdminError(ex); }
            };
            refresh.Click += (s, e) => load();
            close.Click += (s, e) => form.Close();
            load();
            ShowAdminPage(form);
        }

        private void ShowUserManager()
        {
            if (!CurrentUserSession.RequireAdmin(this)) return;
            Form form = CreateDialog("Manage Users", 850, 560);
            DataGridView grid = CreateGrid();
            grid.Dock = DockStyle.Fill;

            FlowLayoutPanel actions = CreateActionBar();
            Button add = CreateActionButton("Add User");
            Button edit = CreateActionButton("Edit Selected");
            Button delete = CreateActionButton("Activate / Deactivate");
            Button refresh = CreateActionButton("Refresh");
            Button close = CreateActionButton("Close");
            actions.Controls.AddRange(new Control[] { add, edit, delete, refresh, close });
            form.Controls.Add(grid); form.Controls.Add(actions);

            Action load = () => {grid.DataSource = adminService.GetUsers();
                if(grid.Columns.Contains("UserId"))grid.Columns["UserId"].Visible=false;};
            add.Click += (s, e) =>
            {
                UserEditorData data = ShowUserEditor(null);
                if (data == null) return;
                try { adminService.AddUser(data.Username, data.Password, data.Role); load(); }
                catch (Exception ex) { ShowAdminError(ex); }
            };
            edit.Click += (s, e) =>
            {
                if (grid.CurrentRow == null) { MessageBox.Show("Select a user first.", "Beyond Just Place"); return; }
                DataRowView view = grid.CurrentRow.DataBoundItem as DataRowView;
                if (view == null) return;
                UserEditorData existing = new UserEditorData
                {
                    UserId = Convert.ToInt32(view["UserId"]),
                    Username = Convert.ToString(view["Username"]),
                    Role = Convert.ToString(view["Role"])
                };
                UserEditorData data = ShowUserEditor(existing);
                if (data == null) return;
                try { adminService.UpdateUser(existing.UserId, data.Username, data.Password, data.Role); load(); }
                catch (Exception ex) { ShowAdminError(ex); }
            };
            delete.Click += (s, e) =>
            {
                if (grid.CurrentRow == null) { MessageBox.Show("Select a user first.", "Beyond Just Place"); return; }
                DataRowView view = grid.CurrentRow.DataBoundItem as DataRowView;
                if (view == null) return;
                bool wasActive=Convert.ToBoolean(view["IsActive"]);
                if (MessageBox.Show((wasActive?"Deactivate ":"Reactivate ")+"user " + view["Username"] + "?", "User Status",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                try { new HotelEnhancementService().SetUserActive(Convert.ToInt32(view["UserId"]),!wasActive,CurrentUserSession.Username); load(); }
                catch (Exception ex) { ShowAdminError(ex); }
            };
            refresh.Click += (s, e) => load();
            close.Click += (s, e) => form.Close();
            load();
            ShowAdminPage(form);
        }

        private RoomEditorData ShowRoomEditor(RoomEditorData existing)
        {
            Form form = CreateDialog(existing == null ? "Add Room" : "Edit Room", 550, 650);
            TableLayoutPanel table = CreateEditorTable(9);
            TextBox number = AddEditorText(table, 0, "Room Number:", existing == null ? "" : existing.RoomNumber);
            ComboBox type = new ComboBox{Dock=DockStyle.Fill,DropDownStyle=ComboBoxStyle.DropDownList,Font=new Font("Arial",11F)};
            DataTable types=new HotelEnhancementService().GetRoomTypes(true);
            foreach(DataRow r in types.Rows)
                if(Convert.ToBoolean(r["IsActive"]) || (existing!=null && Convert.ToString(r["TypeName"])==existing.RoomType))
                    type.Items.Add(Convert.ToString(r["TypeName"]));
            if(existing!=null)type.SelectedItem=existing.RoomType;
            AddEditorControl(table,1,"Room Type:",type);
            NumericUpDown rate = AddEditorMoney(table, 2, "Room Rate:", existing == null ? 0m : existing.Rate);
            NumericUpDown capacity = AddEditorNumber(table, 3, "Capacity:", existing == null ? 2 : existing.Capacity);
            NumericUpDown fee = AddEditorMoney(table, 4, "Reservation Fee (fixed):", ReservationDetailsService.FixedReservationFee);
            fee.Enabled = false;
            ComboBox status = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Arial", 11F) };
            status.Items.AddRange(new object[] { "Available", "Maintenance", "Unavailable" });
            status.SelectedItem = existing == null ? "Available" : existing.Status;
            AddEditorControl(table, 5, "Status:", status);
            NumericUpDown beds=AddEditorNumber(table,6,"Number of Beds:",existing==null?1:existing.BedCount);
            NumericUpDown size=AddEditorNumber(table,7,"Size (sqm):",existing==null?24:existing.SizeSqm);
            TextBox description=AddEditorText(table,8,"Description:",existing==null?"":existing.Description);

            FlowLayoutPanel actions = CreateActionBar();
            Button save = CreateActionButton("Save");
            Button cancel = CreateActionButton("Cancel");
            actions.Controls.AddRange(new Control[] { save, cancel });
            form.Controls.Add(table); form.Controls.Add(actions);
            RoomEditorData result = null;
            save.Click += (s, e) =>
            {
                result = new RoomEditorData
                {
                    RoomNumber = number.Text.Trim(), RoomType = type.Text.Trim(),
                    Rate = rate.Value, Capacity = Convert.ToInt32(capacity.Value),
                    ReservationFee = fee.Value, Status = Convert.ToString(status.SelectedItem),
                    BedCount=Convert.ToInt32(beds.Value),SizeSqm=Convert.ToInt32(size.Value),
                    Description=description.Text.Trim()
                };
                form.DialogResult = DialogResult.OK; form.Close();
            };
            cancel.Click += (s, e) => { form.DialogResult = DialogResult.Cancel; form.Close(); };
            return form.ShowDialog(this) == DialogResult.OK ? result : null;
        }

        private UserEditorData ShowUserEditor(UserEditorData existing)
        {
            Form form = CreateDialog(existing == null ? "Add User Account" : "Edit User Account", 530, 382);
            form.MinimumSize = new Size(530, 382);
            TableLayoutPanel table = CreateEditorTable(4);
            TextBox username = AddEditorText(table, 0, "Username:", existing == null ? "" : existing.Username);
            TextBox password = AddEditorText(table, 1,
                existing == null ? "Password:" : "New Password:", "");
            password.UseSystemPasswordChar = true;
            TextBox confirmPassword = AddEditorText(table, 2, "Confirm Password:", "");
            confirmPassword.Name = "txtConfirmPassword";
            confirmPassword.UseSystemPasswordChar = true;
            ComboBox role = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Arial", 11F) };
            role.Items.AddRange(new object[] { "Admin", "FrontDesk" });
            role.SelectedItem = existing == null ? "FrontDesk" : existing.Role;
            AddEditorControl(table, 3, "Role:", role);

            Label help = new Label
            {
                Dock = DockStyle.Bottom, Height = 37,
                Padding = new Padding(20, 7, 15, 0),
                Font = new Font("Arial", 9F),
                ForeColor = Color.FromArgb(76, 61, 135),
                Text = existing == null
                    ? "Enter the same password in both fields (at least 8 characters)."
                    : "Leave BOTH password fields blank to keep the current password."
            };
            FlowLayoutPanel actions = CreateActionBar();
            Button save = CreateActionButton("Save User"); Button cancel = CreateActionButton("Cancel");
            actions.Controls.AddRange(new Control[] { save, cancel });
            form.Controls.Add(table); form.Controls.Add(help); form.Controls.Add(actions);
            form.AcceptButton = save;
            form.CancelButton = cancel;
            UserEditorData result = null;
            save.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(username.Text))
                {
                    MessageBox.Show(form, "Username is required.", "Account Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    username.Focus();
                    return;
                }
                if (existing == null && string.IsNullOrWhiteSpace(password.Text))
                {
                    MessageBox.Show(form, "Password is required for a new account.", "Account Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    password.Focus();
                    return;
                }
                if (!string.Equals(password.Text, confirmPassword.Text, StringComparison.Ordinal))
                {
                    MessageBox.Show(form, "The password and confirmation do not match.", "Account Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    confirmPassword.SelectAll();
                    confirmPassword.Focus();
                    return;
                }
                if (password.Text.Length > 0 && password.Text.Length < 8)
                {
                    MessageBox.Show(form, "Use at least 8 characters for the password.", "Account Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    password.Focus();
                    return;
                }
                result = new UserEditorData
                {
                    Username = username.Text.Trim(), Password = password.Text,
                    Role = Convert.ToString(role.SelectedItem)
                };
                form.DialogResult = DialogResult.OK; form.Close();
            };
            cancel.Click += (s, e) => { form.DialogResult = DialogResult.Cancel; form.Close(); };
            return form.ShowDialog(this) == DialogResult.OK ? result : null;
        }

        private void ShowReadOnlyTable(string title, DataTable table)
        {
            Form form = CreateDialog(title, 1200, 680);
            DataGridView grid = CreateGrid();
            grid.ReadOnly = true; grid.DataSource = table; grid.Dock = DockStyle.Fill;
            if(title.StartsWith("Reservation Records",StringComparison.Ordinal))
            {
                string[] keep={"ReservationId","GuestName","RoomNumber","RoomCount",
                    "NumberOfGuests","CheckInDisplay","CheckOutDisplay","ReservationStatus",
                    "ReservationFeeAmount","ReservationFeeStatus"};
                foreach(DataGridViewColumn column in grid.Columns)
                    column.Visible=Array.IndexOf(keep,column.Name)>=0;
                if(grid.Columns.Contains("ReservationId"))
                    grid.Columns["ReservationId"].HeaderText="Booking #";
            }
            FlowLayoutPanel actions = CreateActionBar();
            Button close = CreateActionButton("Close");
            actions.Controls.Add(close); close.Click += (s, e) => form.Close();
            form.Controls.Add(grid); form.Controls.Add(actions);
            ShowAdminPage(form);
        }

        private static Form CreateDialog(string title, int width, int height)
        {
            return new Form
            {
                Text = title, Width = width, Height = height,
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.FromArgb(224, 224, 224),
                Font = new Font("Arial", 10F), MinimizeBox = false, MaximizeBox = false
            };
        }

        private static DataGridView CreateGrid()
        {
            return new DataGridView
            {
                ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None,
                RowHeadersVisible = false,
                RowTemplate = { Height = 30 },
                ColumnHeadersHeight = 38,
                BackgroundColor = Color.White,
                EnableHeadersVisualStyles = false,
                ColumnHeadersDefaultCellStyle = {
                    BackColor = Color.FromArgb(82, 66, 140), ForeColor = Color.White,
                    Font = new Font("Arial", 9.5F, FontStyle.Bold) },
                DefaultCellStyle = { SelectionBackColor = Color.FromArgb(215, 205, 247),
                    SelectionForeColor = Color.FromArgb(37, 28, 71) },
                AlternatingRowsDefaultCellStyle = { BackColor = Color.FromArgb(246, 245, 252) },
                Dock = DockStyle.Fill
            };
        }

        private static FlowLayoutPanel CreateActionBar()
        {
            return new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom, Height = 60, Padding = new Padding(10),
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.FromArgb(128, 128, 255)
            };
        }

        private static Button CreateActionButton(string text)
        {
            return new Button
            {
                Text = text, Width = 145, Height = 36,
                Font = new Font("Arial", 10F, FontStyle.Bold),
                BackColor = Color.FromArgb(224, 224, 224), UseVisualStyleBackColor = false
            };
        }

        private static TableLayoutPanel CreateEditorTable(int rows)
        {
            TableLayoutPanel table = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 2, RowCount = rows
            };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < rows; i++) table.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            return table;
        }

        private static TextBox AddEditorText(TableLayoutPanel table, int row, string caption, string value)
        {
            TextBox control = new TextBox { Dock = DockStyle.Fill, Text = value, Font = new Font("Arial", 11F) };
            AddEditorControl(table, row, caption, control); return control;
        }

        private static NumericUpDown AddEditorMoney(TableLayoutPanel table, int row, string caption, decimal value)
        {
            NumericUpDown control = new NumericUpDown
            {
                Dock = DockStyle.Fill, DecimalPlaces = 2, Maximum = 1000000, Value = Math.Max(0, value),
                ThousandsSeparator = true, Font = new Font("Arial", 11F)
            };
            AddEditorControl(table, row, caption, control); return control;
        }

        private static NumericUpDown AddEditorNumber(TableLayoutPanel table, int row, string caption, int value)
        {
            NumericUpDown control = new NumericUpDown
            {
                Dock = DockStyle.Fill, Minimum = 1, Maximum = 50, Value = Math.Max(1, value),
                Font = new Font("Arial", 11F)
            };
            AddEditorControl(table, row, caption, control); return control;
        }

        private static void AddEditorControl(TableLayoutPanel table, int row, string caption, Control control)
        {
            Label label = new Label
            {
                Text = caption, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Arial", 10F, FontStyle.Bold)
            };
            table.Controls.Add(label, 0, row); table.Controls.Add(control, 1, row);
        }

        private static void ShowAdminError(Exception ex)
        {
            MessageBox.Show(ex.Message, "Admin Operation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to log out?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Close();
            }
        }

        private sealed class RoomEditorData
        {
            public int RoomId { get; set; }
            public string RoomNumber { get; set; }
            public string RoomType { get; set; }
            public decimal Rate { get; set; }
            public int Capacity { get; set; }
            public decimal ReservationFee { get; set; }
            public string Status { get; set; }
            public int BedCount { get; set; }
            public int SizeSqm { get; set; }
            public string Description { get; set; }
            public bool IsActive { get; set; }
        }

        private sealed class UserEditorData
        {
            public int UserId { get; set; }
            public string Username { get; set; }
            public string Password { get; set; }
            public string Role { get; set; }
        }
    }
}
