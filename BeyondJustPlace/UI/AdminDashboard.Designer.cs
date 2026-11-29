namespace UI
{
    partial class AdminDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.splitter1 = new System.Windows.Forms.Splitter();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnRoomTypes = new System.Windows.Forms.Button();
            this.btnGuestRecords = new System.Windows.Forms.Button();
            this.btnAvailability = new System.Windows.Forms.Button();
            this.btnDeactivatedRecords = new System.Windows.Forms.Button();
            this.btnAuditHistory = new System.Windows.Forms.Button();
            this.btnBackupDatabase = new System.Windows.Forms.Button();
            this.btnLogin = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBoxTotalReservation = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.dgvAdminReservations = new System.Windows.Forms.DataGridView();
            this.txtAdminSearch = new System.Windows.Forms.TextBox();
            this.btnAdminSearch = new System.Windows.Forms.Button();
            this.lblAdminSearch = new System.Windows.Forms.Label();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.button4 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBoxTotalReservation.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdminReservations)).BeginInit();
            this.groupBox5.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitter1
            // 
            this.splitter1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.splitter1.Location = new System.Drawing.Point(0, 0);
            this.splitter1.Name = "splitter1";
            this.splitter1.Size = new System.Drawing.Size(224, 1040);
            this.splitter1.TabIndex = 3;
            this.splitter1.TabStop = false;
            // 
            // btnDashboard
            // 
            this.btnDashboard.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashboard.Location = new System.Drawing.Point(15, 74);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(194, 47);
            this.btnDashboard.TabIndex = 4;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.UseVisualStyleBackColor = true;
            // 
            // Additional Admin navigation: same purple-and-gray design
            // 
            this.btnRoomTypes.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.btnRoomTypes.Location = new System.Drawing.Point(15, 137);
            this.btnRoomTypes.Name = "btnRoomTypes";
            this.btnRoomTypes.Size = new System.Drawing.Size(194, 47);
            this.btnRoomTypes.TabIndex = 21;
            this.btnRoomTypes.Text = "Room Type Setup";
            this.btnRoomTypes.UseVisualStyleBackColor = true;
            this.btnGuestRecords.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.btnGuestRecords.Location = new System.Drawing.Point(15, 197);
            this.btnGuestRecords.Name = "btnGuestRecords";
            this.btnGuestRecords.Size = new System.Drawing.Size(194, 47);
            this.btnGuestRecords.TabIndex = 22;
            this.btnGuestRecords.Text = "Guest Maintenance";
            this.btnGuestRecords.UseVisualStyleBackColor = true;
            this.btnAvailability.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.btnAvailability.Location = new System.Drawing.Point(15, 257);
            this.btnAvailability.Name = "btnAvailability";
            this.btnAvailability.Size = new System.Drawing.Size(194, 47);
            this.btnAvailability.TabIndex = 23;
            this.btnAvailability.Text = "Availability View";
            this.btnAvailability.UseVisualStyleBackColor = true;
            //
            // btnDeactivatedRecords
            //
            this.btnDeactivatedRecords.Font = new System.Drawing.Font("Arial", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnDeactivatedRecords.Location = new System.Drawing.Point(15, 317);
            this.btnDeactivatedRecords.Name = "btnDeactivatedRecords";
            this.btnDeactivatedRecords.Size = new System.Drawing.Size(194, 47);
            this.btnDeactivatedRecords.TabIndex = 24;
            this.btnDeactivatedRecords.Text = "Deactivated Accounts";
            this.btnDeactivatedRecords.UseVisualStyleBackColor = true;
            // btnAuditHistory
            this.btnAuditHistory.Name = "btnAuditHistory";
            this.btnAuditHistory.Text = "Audit History";
            this.btnAuditHistory.Location = new System.Drawing.Point(15, 377);
            this.btnAuditHistory.Size = new System.Drawing.Size(194, 47);
            this.btnAuditHistory.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.btnAuditHistory.UseVisualStyleBackColor = true;
            // btnBackupDatabase
            this.btnBackupDatabase.Name = "btnBackupDatabase";
            this.btnBackupDatabase.Text = "Backup Local Database";
            this.btnBackupDatabase.Location = new System.Drawing.Point(15, 437);
            this.btnBackupDatabase.Size = new System.Drawing.Size(194, 47);
            this.btnBackupDatabase.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnBackupDatabase.UseVisualStyleBackColor = true;
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnLogin.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogin.Location = new System.Drawing.Point(15, 966);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(194, 45);
            this.btnLogin.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left);
            this.btnLogin.TabIndex = 6;
            this.btnLogin.Text = "Logout";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(30, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 16);
            this.label1.TabIndex = 7;
            this.label1.Text = "ROLE: ";
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.lblRole.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRole.Location = new System.Drawing.Point(93, 30);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(55, 16);
            this.lblRole.TabIndex = 8;
            this.lblRole.Text = "ADMIN";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.label2.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(253, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(276, 24);
            this.label2.TabIndex = 9;
            this.label2.Text = "Dashboard - Administrator";
            // 
            // groupBoxTotalReservation
            // 
            this.groupBoxTotalReservation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.groupBoxTotalReservation.Controls.Add(this.label3);
            this.groupBoxTotalReservation.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxTotalReservation.Location = new System.Drawing.Point(253, 88);
            this.groupBoxTotalReservation.Name = "groupBoxTotalReservation";
            this.groupBoxTotalReservation.Size = new System.Drawing.Size(390, 190);
            this.groupBoxTotalReservation.TabIndex = 10;
            this.groupBoxTotalReservation.TabStop = false;
            this.groupBoxTotalReservation.Text = "Total Reservation";
            // 
            // label3
            // 
            this.label3.AutoSize = false;
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.label3.Font = new System.Drawing.Font("Arial", 32F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(20, 65);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(348, 85);
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label3.TabIndex = 13;
            this.label3.Text = "0";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(664, 88);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(390, 190);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Checked In";
            // 
            // label4
            // 
            this.label4.AutoSize = false;
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.label4.Font = new System.Drawing.Font("Arial", 32F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(20, 65);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(348, 85);
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label4.TabIndex = 14;
            this.label4.Text = "0";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(1075, 88);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(390, 190);
            this.groupBox2.TabIndex = 11;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Pending Reservation";
            // 
            // label5
            // 
            this.label5.AutoSize = false;
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.label5.Font = new System.Drawing.Font("Arial", 32F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(20, 65);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(348, 85);
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label5.TabIndex = 15;
            this.label5.Text = "0";
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(1486, 88);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(390, 190);
            this.groupBox3.TabIndex = 11;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Total Revenue";
            // 
            // label6
            // 
            this.label6.AutoSize = false;
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.label6.Font = new System.Drawing.Font("Arial", 32F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(20, 65);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(348, 85);
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label6.TabIndex = 16;
            this.label6.Text = "0";
            // 
            // groupBox4
            // 
            this.groupBox4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.groupBox4.Controls.Add(this.dgvAdminReservations);
            this.groupBox4.Controls.Add(this.txtAdminSearch);
            this.groupBox4.Controls.Add(this.btnAdminSearch);
            this.groupBox4.Controls.Add(this.lblAdminSearch);
            this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.Location = new System.Drawing.Point(253, 308);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(790, 650);
            this.groupBox4.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.groupBox4.TabIndex = 11;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Reservation Records - Guest & Booking Details";
            // 
            // dgvAdminReservations
            //
            this.dgvAdminReservations.AllowUserToAddRows = false;
            this.dgvAdminReservations.AllowUserToDeleteRows = false;
            this.dgvAdminReservations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAdminReservations.BackgroundColor = System.Drawing.Color.White;
            this.dgvAdminReservations.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvAdminReservations.ColumnHeadersHeight = 37;
            this.dgvAdminReservations.Dock = System.Windows.Forms.DockStyle.None;
            this.dgvAdminReservations.Location = new System.Drawing.Point(17, 70);
            this.dgvAdminReservations.MultiSelect = false;
            this.dgvAdminReservations.Name = "dgvAdminReservations";
            this.dgvAdminReservations.ReadOnly = true;
            this.dgvAdminReservations.RowHeadersVisible = false;
            this.dgvAdminReservations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAdminReservations.Size = new System.Drawing.Size(747, 562);
            this.dgvAdminReservations.TabIndex = 0;
            //
            // lblAdminSearch
            //
            this.lblAdminSearch.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblAdminSearch.Location = new System.Drawing.Point(20, 33);
            this.lblAdminSearch.Name = "lblAdminSearch";
            this.lblAdminSearch.Size = new System.Drawing.Size(89, 29);
            this.lblAdminSearch.Text = "Search:";
            this.lblAdminSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtAdminSearch
            //
            this.txtAdminSearch.Font = new System.Drawing.Font("Arial", 11F);
            this.txtAdminSearch.Location = new System.Drawing.Point(110, 35);
            this.txtAdminSearch.Name = "txtAdminSearch";
            this.txtAdminSearch.Size = new System.Drawing.Size(410, 24);
            this.txtAdminSearch.TabIndex = 1;
            //
            // btnAdminSearch
            //
            this.btnAdminSearch.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
            this.btnAdminSearch.Location = new System.Drawing.Point(530, 31);
            this.btnAdminSearch.Name = "btnAdminSearch";
            this.btnAdminSearch.Size = new System.Drawing.Size(110, 30);
            this.btnAdminSearch.TabIndex = 2;
            this.btnAdminSearch.Text = "Search / Refresh";
            this.btnAdminSearch.UseVisualStyleBackColor = false;
            //
            // groupBox5
            // 
            this.groupBox5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.groupBox5.Controls.Add(this.button4);
            this.groupBox5.Controls.Add(this.button3);
            this.groupBox5.Controls.Add(this.button2);
            this.groupBox5.Controls.Add(this.button1);
            this.groupBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox5.Location = new System.Drawing.Point(1065, 308);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(811, 650);
            this.groupBox5.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right);
            this.groupBox5.TabIndex = 12;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Quick Links";
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.button4.Location = new System.Drawing.Point(405, 335);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(345, 210);
            this.button4.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.button4.TabIndex = 3;
            this.button4.Text = "View Billing Records";
            this.button4.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.button3.Location = new System.Drawing.Point(34, 335);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(345, 210);
            this.button3.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.button3.TabIndex = 2;
            this.button3.Text = "View Reservation";
            this.button3.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.button2.Location = new System.Drawing.Point(405, 70);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(345, 210);
            this.button2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.button2.TabIndex = 1;
            this.button2.Text = "Manage User";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.button1.Location = new System.Drawing.Point(34, 70);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(345, 210);
            this.button1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.button1.TabIndex = 0;
            this.button1.Text = "Manage Room";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // AdminDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.ClientSize = new System.Drawing.Size(1920, 1040);
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBoxTotalReservation);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblRole);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnDashboard);
            this.Controls.Add(this.btnRoomTypes);
            this.Controls.Add(this.btnGuestRecords);
            this.Controls.Add(this.btnAvailability);
            this.Controls.Add(this.btnDeactivatedRecords);
            this.Controls.Add(this.btnAuditHistory);
            this.Controls.Add(this.btnBackupDatabase);
            this.Controls.Add(this.splitter1);
            this.Name = "AdminDashboard";
            this.Text = "Beyond Just Place - Admin Dashboard";
            this.Load += new System.EventHandler(this.AdminDashboard_Load);
            this.groupBoxTotalReservation.ResumeLayout(false);
            this.groupBoxTotalReservation.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdminReservations)).EndInit();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Splitter splitter1;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnRoomTypes;
        private System.Windows.Forms.Button btnGuestRecords;
        private System.Windows.Forms.Button btnAvailability;
        private System.Windows.Forms.Button btnDeactivatedRecords;
        private System.Windows.Forms.Button btnAuditHistory;
        private System.Windows.Forms.Button btnBackupDatabase;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBoxTotalReservation;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.DataGridView dgvAdminReservations;
        private System.Windows.Forms.TextBox txtAdminSearch;
        private System.Windows.Forms.Button btnAdminSearch;
        private System.Windows.Forms.Label lblAdminSearch;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
    }
}