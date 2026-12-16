namespace HotelManagementSystem
{
    partial class DashboardForm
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
            this.pnlsidebar = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.BtnLogout = new System.Windows.Forms.Button();
            this.BtnPayments = new System.Windows.Forms.Button();
            this.BtnReservation = new System.Windows.Forms.Button();
            this.btnDahboard = new System.Windows.Forms.Button();
            this.BtnGuests = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.pnlTotalRooms = new System.Windows.Forms.Panel();
            this.lblTotalRooms = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.pnlBookings = new System.Windows.Forms.Panel();
            this.lblTotalBookings = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblRecentReservations = new System.Windows.Forms.Label();
            this.dgvReservations = new System.Windows.Forms.DataGridView();
            this.colGuest = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRoom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel5 = new System.Windows.Forms.Panel();
            this.lblAvailableRooms = new System.Windows.Forms.Label();
            this.lblAvailableRoom = new System.Windows.Forms.Label();
            this.panel6 = new System.Windows.Forms.Panel();
            this.lblOccupiedRooms = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.pnlsidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            this.pnlTotalRooms.SuspendLayout();
            this.pnlBookings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservations)).BeginInit();
            this.panel5.SuspendLayout();
            this.panel6.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlsidebar
            // 
            this.pnlsidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(40)))), ((int)(((byte)(65)))));
            this.pnlsidebar.Controls.Add(this.pictureBox1);
            this.pnlsidebar.Controls.Add(this.panel3);
            this.pnlsidebar.Controls.Add(this.panel1);
            this.pnlsidebar.Controls.Add(this.BtnLogout);
            this.pnlsidebar.Controls.Add(this.BtnPayments);
            this.pnlsidebar.Controls.Add(this.BtnReservation);
            this.pnlsidebar.Controls.Add(this.btnDahboard);
            this.pnlsidebar.Controls.Add(this.BtnGuests);
            this.pnlsidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlsidebar.Name = "pnlsidebar";
            this.pnlsidebar.Size = new System.Drawing.Size(230, 700);
            this.pnlsidebar.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Image = global::HotelManagementSystem.Properties.Resources.Screenshot_2026_11_14_190728;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(227, 120);
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // panel3
            // 
            this.panel3.Location = new System.Drawing.Point(226, 106);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(200, 100);
            this.panel3.TabIndex = 2;
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(226, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(748, 100);
            this.panel1.TabIndex = 1;
            // 
            // BtnLogout
            // 
            this.BtnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(40)))), ((int)(((byte)(65)))));
            this.BtnLogout.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnLogout.ForeColor = System.Drawing.Color.White;
            this.BtnLogout.Location = new System.Drawing.Point(0, 431);
            this.BtnLogout.Name = "BtnLogout";
            this.BtnLogout.Size = new System.Drawing.Size(230, 30);
            this.BtnLogout.TabIndex = 3;
            this.BtnLogout.Text = "Logout";
            this.BtnLogout.UseVisualStyleBackColor = false;
            this.BtnLogout.Click += new System.EventHandler(this.BtnLogout_Click4);
            // 
            // BtnPayments
            // 
            this.BtnPayments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(40)))), ((int)(((byte)(65)))));
            this.BtnPayments.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnPayments.ForeColor = System.Drawing.Color.White;
            this.BtnPayments.Location = new System.Drawing.Point(0, 363);
            this.BtnPayments.Name = "BtnPayments";
            this.BtnPayments.Size = new System.Drawing.Size(230, 33);
            this.BtnPayments.TabIndex = 4;
            this.BtnPayments.Text = "Payments";
            this.BtnPayments.UseVisualStyleBackColor = false;
            this.BtnPayments.Click += new System.EventHandler(this.BtnPayments_Click);
            // 
            // BtnReservation
            // 
            this.BtnReservation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(40)))), ((int)(((byte)(65)))));
            this.BtnReservation.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnReservation.ForeColor = System.Drawing.Color.White;
            this.BtnReservation.Location = new System.Drawing.Point(0, 230);
            this.BtnReservation.Name = "BtnReservation";
            this.BtnReservation.Size = new System.Drawing.Size(230, 36);
            this.BtnReservation.TabIndex = 1;
            this.BtnReservation.Text = "Reservations";
            this.BtnReservation.UseVisualStyleBackColor = false;
            this.BtnReservation.Click += new System.EventHandler(this.BtnRooms_Click);
            // 
            // btnDahboard
            // 
            this.btnDahboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(40)))), ((int)(((byte)(65)))));
            this.btnDahboard.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDahboard.ForeColor = System.Drawing.Color.White;
            this.btnDahboard.Location = new System.Drawing.Point(0, 173);
            this.btnDahboard.Name = "btnDahboard";
            this.btnDahboard.Size = new System.Drawing.Size(227, 38);
            this.btnDahboard.TabIndex = 1;
            this.btnDahboard.Text = "Dashboard";
            this.btnDahboard.UseVisualStyleBackColor = false;
            // 
            // BtnGuests
            // 
            this.BtnGuests.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(40)))), ((int)(((byte)(65)))));
            this.BtnGuests.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnGuests.ForeColor = System.Drawing.Color.White;
            this.BtnGuests.Location = new System.Drawing.Point(0, 290);
            this.BtnGuests.Name = "BtnGuests";
            this.BtnGuests.Size = new System.Drawing.Size(230, 34);
            this.BtnGuests.TabIndex = 1;
            this.BtnGuests.Text = "Guest Managment";
            this.BtnGuests.UseVisualStyleBackColor = false;
            this.BtnGuests.Click += new System.EventHandler(this.BtnGuests_Click);
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(40)))), ((int)(((byte)(65)))));
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.panel4);
            this.panel2.Location = new System.Drawing.Point(229, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(779, 103);
            this.panel2.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(23, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(198, 25);
            this.label1.TabIndex = 3;
            this.label1.Text = "Admin Dashboard";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // panel4
            // 
            this.panel4.Location = new System.Drawing.Point(0, 103);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(754, 64);
            this.panel4.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(357, 170);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 16);
            this.label2.TabIndex = 2;
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // pnlTotalRooms
            // 
            this.pnlTotalRooms.BackColor = System.Drawing.Color.White;
            this.pnlTotalRooms.Controls.Add(this.lblTotalRooms);
            this.pnlTotalRooms.Controls.Add(this.label3);
            this.pnlTotalRooms.Location = new System.Drawing.Point(257, 157);
            this.pnlTotalRooms.Name = "pnlTotalRooms";
            this.pnlTotalRooms.Size = new System.Drawing.Size(197, 123);
            this.pnlTotalRooms.TabIndex = 3;
            // 
            // lblTotalRooms
            // 
            this.lblTotalRooms.AutoSize = true;
            this.lblTotalRooms.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalRooms.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(55)))), ((int)(((byte)(88)))));
            this.lblTotalRooms.Location = new System.Drawing.Point(74, 42);
            this.lblTotalRooms.Name = "lblTotalRooms";
            this.lblTotalRooms.Size = new System.Drawing.Size(49, 37);
            this.lblTotalRooms.TabIndex = 1;
            this.lblTotalRooms.Text = "48";
            this.lblTotalRooms.Click += new System.EventHandler(this.BtnLogout_Click4);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(55)))), ((int)(((byte)(88)))));
            this.label3.Location = new System.Drawing.Point(53, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(97, 20);
            this.label3.TabIndex = 0;
            this.label3.Text = "Total Rooms";
            // 
            // pnlBookings
            // 
            this.pnlBookings.BackColor = System.Drawing.Color.White;
            this.pnlBookings.Controls.Add(this.lblTotalBookings);
            this.pnlBookings.Controls.Add(this.label6);
            this.pnlBookings.Location = new System.Drawing.Point(693, 338);
            this.pnlBookings.Name = "pnlBookings";
            this.pnlBookings.Size = new System.Drawing.Size(197, 123);
            this.pnlBookings.TabIndex = 4;
            this.pnlBookings.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlBookings_Paint);
            // 
            // lblTotalBookings
            // 
            this.lblTotalBookings.AutoSize = true;
            this.lblTotalBookings.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalBookings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(55)))), ((int)(((byte)(88)))));
            this.lblTotalBookings.Location = new System.Drawing.Point(76, 42);
            this.lblTotalBookings.Name = "lblTotalBookings";
            this.lblTotalBookings.Size = new System.Drawing.Size(49, 37);
            this.lblTotalBookings.TabIndex = 1;
            this.lblTotalBookings.Text = "08";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(55)))), ((int)(((byte)(88)))));
            this.label6.Location = new System.Drawing.Point(64, 9);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(74, 20);
            this.label6.TabIndex = 0;
            this.label6.Text = "Bookings";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // lblRecentReservations
            // 
            this.lblRecentReservations.AutoSize = true;
            this.lblRecentReservations.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecentReservations.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(55)))), ((int)(((byte)(88)))));
            this.lblRecentReservations.Location = new System.Drawing.Point(336, 293);
            this.lblRecentReservations.Name = "lblRecentReservations";
            this.lblRecentReservations.Size = new System.Drawing.Size(231, 25);
            this.lblRecentReservations.TabIndex = 5;
            this.lblRecentReservations.Text = "Recent Reservations";
            // 
            // dgvReservations
            // 
            this.dgvReservations.BackgroundColor = System.Drawing.Color.White;
            this.dgvReservations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReservations.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colGuest,
            this.colRoom,
            this.colDate,
            this.colStatus});
            this.dgvReservations.Location = new System.Drawing.Point(257, 321);
            this.dgvReservations.Name = "dgvReservations";
            this.dgvReservations.Size = new System.Drawing.Size(398, 180);
            this.dgvReservations.TabIndex = 6;
            this.dgvReservations.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvReservations_CellContentClick);
            // 
            // colGuest
            // 
            this.colGuest.HeaderText = "Guest  Name";
            this.colGuest.Name = "colGuest";
            // 
            // colRoom
            // 
            this.colRoom.HeaderText = "Room Number";
            this.colRoom.Name = "colRoom";
            // 
            // colDate
            // 
            this.colDate.HeaderText = "Check in Date";
            this.colDate.Name = "colDate";
            // 
            // colStatus
            // 
            this.colStatus.HeaderText = "booking Status";
            this.colStatus.Name = "colStatus";
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.White;
            this.panel5.Controls.Add(this.lblAvailableRooms);
            this.panel5.Controls.Add(this.lblAvailableRoom);
            this.panel5.Location = new System.Drawing.Point(483, 157);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(197, 123);
            this.panel5.TabIndex = 7;
            // 
            // lblAvailableRooms
            // 
            this.lblAvailableRooms.AutoSize = true;
            this.lblAvailableRooms.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvailableRooms.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(55)))), ((int)(((byte)(88)))));
            this.lblAvailableRooms.Location = new System.Drawing.Point(76, 47);
            this.lblAvailableRooms.Name = "lblAvailableRooms";
            this.lblAvailableRooms.Size = new System.Drawing.Size(33, 37);
            this.lblAvailableRooms.TabIndex = 1;
            this.lblAvailableRooms.Text = "0";
            // 
            // lblAvailableRoom
            // 
            this.lblAvailableRoom.AutoSize = true;
            this.lblAvailableRoom.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvailableRoom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(55)))), ((int)(((byte)(88)))));
            this.lblAvailableRoom.Location = new System.Drawing.Point(38, 11);
            this.lblAvailableRoom.Name = "lblAvailableRoom";
            this.lblAvailableRoom.Size = new System.Drawing.Size(126, 20);
            this.lblAvailableRoom.TabIndex = 0;
            this.lblAvailableRoom.Text = "Available Rooms";
            this.lblAvailableRoom.Click += new System.EventHandler(this.label5_Click);
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.White;
            this.panel6.Controls.Add(this.lblOccupiedRooms);
            this.panel6.Controls.Add(this.label5);
            this.panel6.Location = new System.Drawing.Point(704, 157);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(197, 123);
            this.panel6.TabIndex = 8;
            // 
            // lblOccupiedRooms
            // 
            this.lblOccupiedRooms.AutoSize = true;
            this.lblOccupiedRooms.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOccupiedRooms.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(55)))), ((int)(((byte)(88)))));
            this.lblOccupiedRooms.Location = new System.Drawing.Point(76, 47);
            this.lblOccupiedRooms.Name = "lblOccupiedRooms";
            this.lblOccupiedRooms.Size = new System.Drawing.Size(33, 37);
            this.lblOccupiedRooms.TabIndex = 1;
            this.lblOccupiedRooms.Text = "0";
            this.lblOccupiedRooms.Click += new System.EventHandler(this.lblOccupiedRooms_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(55)))), ((int)(((byte)(88)))));
            this.label5.Location = new System.Drawing.Point(38, 11);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(126, 20);
            this.label5.TabIndex = 0;
            this.label5.Text = "Occupied Rooms";
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(40)))), ((int)(((byte)(65)))));
            this.btnRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(739, 479);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(129, 34);
            this.btnRefresh.TabIndex = 39;
            this.btnRefresh.Text = "Refresh Dashboard";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // DashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(918, 538);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.panel6);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.dgvReservations);
            this.Controls.Add(this.lblRecentReservations);
            this.Controls.Add(this.pnlBookings);
            this.Controls.Add(this.pnlTotalRooms);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.pnlsidebar);
            this.Name = "DashboardForm";
            this.Text = "SunHotel";
            this.Load += new System.EventHandler(this.DashboardForm_Load);
            this.pnlsidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.pnlTotalRooms.ResumeLayout(false);
            this.pnlTotalRooms.PerformLayout();
            this.pnlBookings.ResumeLayout(false);
            this.pnlBookings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservations)).EndInit();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlsidebar;
        private System.Windows.Forms.Button BtnLogout;
        private System.Windows.Forms.Button BtnPayments;
        private System.Windows.Forms.Button BtnReservation;
        private System.Windows.Forms.Button BtnGuests;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel pnlTotalRooms;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblTotalRooms;
        private System.Windows.Forms.Panel pnlBookings;
        private System.Windows.Forms.Label lblTotalBookings;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblRecentReservations;
        private System.Windows.Forms.DataGridView dgvReservations;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGuest;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnDahboard;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label lblAvailableRoom;
        private System.Windows.Forms.Label lblAvailableRooms;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Label lblOccupiedRooms;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnRefresh;
    }
}