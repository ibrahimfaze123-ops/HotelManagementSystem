namespace HotelManagementSystem
{
    partial class GuestManagementForm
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnPayments = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnGuestManagement = new System.Windows.Forms.Button();
            this.btnReservations = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pnlGuestManagment = new System.Windows.Forms.FlowLayoutPanel();
            this.lblGuestManagment = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblGuestDetails = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnAddGuest = new System.Windows.Forms.Button();
            this.pnlAddress = new System.Windows.Forms.Panel();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblPhoneNumber = new System.Windows.Forms.Label();
            this.lblGuestName = new System.Windows.Forms.Label();
            this.pnlEmailAddress = new System.Windows.Forms.Panel();
            this.txtEmailAddress = new System.Windows.Forms.TextBox();
            this.lblEmailAddress = new System.Windows.Forms.Label();
            this.pnlGuestPhoneNumber = new System.Windows.Forms.Panel();
            this.txtGuestPhoneNumber = new System.Windows.Forms.TextBox();
            this.pnlGuestName = new System.Windows.Forms.Panel();
            this.txtGuestNames = new System.Windows.Forms.TextBox();
            this.pnlGuestID = new System.Windows.Forms.Panel();
            this.txtGuestId = new System.Windows.Forms.TextBox();
            this.lblGuestID = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnlGuestManagment.SuspendLayout();
            this.panel2.SuspendLayout();
            this.pnlAddress.SuspendLayout();
            this.pnlEmailAddress.SuspendLayout();
            this.pnlGuestPhoneNumber.SuspendLayout();
            this.pnlGuestName.SuspendLayout();
            this.pnlGuestID.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(40)))), ((int)(((byte)(65)))));
            this.panel1.Controls.Add(this.btnPayments);
            this.panel1.Controls.Add(this.btnLogout);
            this.panel1.Controls.Add(this.btnGuestManagement);
            this.panel1.Controls.Add(this.btnReservations);
            this.panel1.Controls.Add(this.btnDashboard);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(214, 661);
            this.panel1.TabIndex = 1;
            // 
            // btnPayments
            // 
            this.btnPayments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPayments.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPayments.ForeColor = System.Drawing.Color.White;
            this.btnPayments.Location = new System.Drawing.Point(0, 352);
            this.btnPayments.Name = "btnPayments";
            this.btnPayments.Size = new System.Drawing.Size(214, 34);
            this.btnPayments.TabIndex = 5;
            this.btnPayments.Text = "Payments";
            this.btnPayments.UseVisualStyleBackColor = true;
            this.btnPayments.Click += new System.EventHandler(this.btnPayments_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(0, 424);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(214, 34);
            this.btnLogout.TabIndex = 4;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnGuestManagement
            // 
            this.btnGuestManagement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuestManagement.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuestManagement.ForeColor = System.Drawing.Color.White;
            this.btnGuestManagement.Location = new System.Drawing.Point(0, 284);
            this.btnGuestManagement.Name = "btnGuestManagement";
            this.btnGuestManagement.Size = new System.Drawing.Size(214, 34);
            this.btnGuestManagement.TabIndex = 3;
            this.btnGuestManagement.Text = "Guest Management";
            this.btnGuestManagement.UseVisualStyleBackColor = true;
            // 
            // btnReservations
            // 
            this.btnReservations.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReservations.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReservations.ForeColor = System.Drawing.Color.White;
            this.btnReservations.Location = new System.Drawing.Point(0, 217);
            this.btnReservations.Name = "btnReservations";
            this.btnReservations.Size = new System.Drawing.Size(214, 34);
            this.btnReservations.TabIndex = 2;
            this.btnReservations.Text = "Reservations";
            this.btnReservations.UseVisualStyleBackColor = true;
            this.btnReservations.Click += new System.EventHandler(this.btnReservations_Click);
            // 
            // btnDashboard
            // 
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(0, 156);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(214, 34);
            this.btnDashboard.TabIndex = 1;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.UseVisualStyleBackColor = true;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Image = global::HotelManagementSystem.Properties.Resources.Screenshot_2026_11_14_190728;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(214, 116);
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // pnlGuestManagment
            // 
            this.pnlGuestManagment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(40)))), ((int)(((byte)(65)))));
            this.pnlGuestManagment.Controls.Add(this.lblGuestManagment);
            this.pnlGuestManagment.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGuestManagment.Location = new System.Drawing.Point(214, 0);
            this.pnlGuestManagment.Name = "pnlGuestManagment";
            this.pnlGuestManagment.Size = new System.Drawing.Size(970, 100);
            this.pnlGuestManagment.TabIndex = 26;
            // 
            // lblGuestManagment
            // 
            this.lblGuestManagment.AutoSize = true;
            this.lblGuestManagment.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGuestManagment.ForeColor = System.Drawing.Color.White;
            this.lblGuestManagment.Location = new System.Drawing.Point(3, 0);
            this.lblGuestManagment.Name = "lblGuestManagment";
            this.lblGuestManagment.Size = new System.Drawing.Size(288, 40);
            this.lblGuestManagment.TabIndex = 2;
            this.lblGuestManagment.Text = "Guest Management";
            this.lblGuestManagment.Click += new System.EventHandler(this.lblTitle_Click);
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitle.Location = new System.Drawing.Point(229, 104);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(273, 21);
            this.lblSubtitle.TabIndex = 27;
            this.lblSubtitle.Text = "Register And Manage Hotel Guests";
            this.lblSubtitle.Click += new System.EventHandler(this.lblSubtitle_Click);
            // 
            // lblGuestDetails
            // 
            this.lblGuestDetails.AutoSize = true;
            this.lblGuestDetails.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGuestDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(40)))), ((int)(((byte)(65)))));
            this.lblGuestDetails.Location = new System.Drawing.Point(13, 9);
            this.lblGuestDetails.Name = "lblGuestDetails";
            this.lblGuestDetails.Size = new System.Drawing.Size(102, 20);
            this.lblGuestDetails.TabIndex = 3;
            this.lblGuestDetails.Text = "Guest Details";
            this.lblGuestDetails.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblGuestDetails.Click += new System.EventHandler(this.label1_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.btnClear);
            this.panel2.Controls.Add(this.btnDelete);
            this.panel2.Controls.Add(this.btnUpdate);
            this.panel2.Controls.Add(this.btnAddGuest);
            this.panel2.Controls.Add(this.pnlAddress);
            this.panel2.Controls.Add(this.lblAddress);
            this.panel2.Controls.Add(this.lblPhoneNumber);
            this.panel2.Controls.Add(this.lblGuestName);
            this.panel2.Controls.Add(this.pnlEmailAddress);
            this.panel2.Controls.Add(this.lblEmailAddress);
            this.panel2.Controls.Add(this.pnlGuestPhoneNumber);
            this.panel2.Controls.Add(this.pnlGuestName);
            this.panel2.Controls.Add(this.pnlGuestID);
            this.panel2.Controls.Add(this.lblGuestID);
            this.panel2.Controls.Add(this.lblGuestDetails);
            this.panel2.Location = new System.Drawing.Point(233, 191);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(653, 283);
            this.panel2.TabIndex = 28;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(40)))), ((int)(((byte)(65)))));
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(511, 234);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(98, 23);
            this.btnClear.TabIndex = 39;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(40)))), ((int)(((byte)(65)))));
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(362, 234);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(98, 23);
            this.btnDelete.TabIndex = 38;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(40)))), ((int)(((byte)(65)))));
            this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(511, 205);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(98, 23);
            this.btnUpdate.TabIndex = 37;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnAddGuest
            // 
            this.btnAddGuest.BackColor = System.Drawing.Color.Goldenrod;
            this.btnAddGuest.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddGuest.ForeColor = System.Drawing.Color.White;
            this.btnAddGuest.Location = new System.Drawing.Point(362, 205);
            this.btnAddGuest.Name = "btnAddGuest";
            this.btnAddGuest.Size = new System.Drawing.Size(110, 23);
            this.btnAddGuest.TabIndex = 36;
            this.btnAddGuest.Text = "Add Guest";
            this.btnAddGuest.UseVisualStyleBackColor = false;
            this.btnAddGuest.Click += new System.EventHandler(this.btnAddGuest_Click);
            // 
            // pnlAddress
            // 
            this.pnlAddress.BackColor = System.Drawing.Color.Gainsboro;
            this.pnlAddress.Controls.Add(this.txtAddress);
            this.pnlAddress.Location = new System.Drawing.Point(359, 56);
            this.pnlAddress.Name = "pnlAddress";
            this.pnlAddress.Size = new System.Drawing.Size(253, 143);
            this.pnlAddress.TabIndex = 35;
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(3, 3);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(247, 137);
            this.txtAddress.TabIndex = 0;
            this.txtAddress.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(40)))), ((int)(((byte)(65)))));
            this.lblAddress.Location = new System.Drawing.Point(356, 38);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(54, 15);
            this.lblAddress.TabIndex = 34;
            this.lblAddress.Text = "Address:";
            this.lblAddress.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblAddress.Click += new System.EventHandler(this.lblAddress_Click);
            // 
            // lblPhoneNumber
            // 
            this.lblPhoneNumber.AutoSize = true;
            this.lblPhoneNumber.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhoneNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(40)))), ((int)(((byte)(65)))));
            this.lblPhoneNumber.Location = new System.Drawing.Point(3, 147);
            this.lblPhoneNumber.Name = "lblPhoneNumber";
            this.lblPhoneNumber.Size = new System.Drawing.Size(94, 15);
            this.lblPhoneNumber.TabIndex = 33;
            this.lblPhoneNumber.Text = "Phone Number:";
            this.lblPhoneNumber.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblPhoneNumber.Click += new System.EventHandler(this.lblPhoneNumber_Click);
            // 
            // lblGuestName
            // 
            this.lblGuestName.AutoSize = true;
            this.lblGuestName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGuestName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(40)))), ((int)(((byte)(65)))));
            this.lblGuestName.Location = new System.Drawing.Point(11, 100);
            this.lblGuestName.Name = "lblGuestName";
            this.lblGuestName.Size = new System.Drawing.Size(79, 15);
            this.lblGuestName.TabIndex = 32;
            this.lblGuestName.Text = "Guest Name:";
            this.lblGuestName.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblGuestName.Click += new System.EventHandler(this.label1_Click_2);
            // 
            // pnlEmailAddress
            // 
            this.pnlEmailAddress.Controls.Add(this.txtEmailAddress);
            this.pnlEmailAddress.Location = new System.Drawing.Point(102, 181);
            this.pnlEmailAddress.Name = "pnlEmailAddress";
            this.pnlEmailAddress.Size = new System.Drawing.Size(180, 27);
            this.pnlEmailAddress.TabIndex = 31;
            // 
            // txtEmailAddress
            // 
            this.txtEmailAddress.Location = new System.Drawing.Point(3, 4);
            this.txtEmailAddress.Name = "txtEmailAddress";
            this.txtEmailAddress.Size = new System.Drawing.Size(174, 20);
            this.txtEmailAddress.TabIndex = 0;
            // 
            // lblEmailAddress
            // 
            this.lblEmailAddress.AutoSize = true;
            this.lblEmailAddress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmailAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(40)))), ((int)(((byte)(65)))));
            this.lblEmailAddress.Location = new System.Drawing.Point(10, 187);
            this.lblEmailAddress.Name = "lblEmailAddress";
            this.lblEmailAddress.Size = new System.Drawing.Size(86, 15);
            this.lblEmailAddress.TabIndex = 30;
            this.lblEmailAddress.Text = "Email Address:";
            this.lblEmailAddress.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblEmailAddress.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // pnlGuestPhoneNumber
            // 
            this.pnlGuestPhoneNumber.Controls.Add(this.txtGuestPhoneNumber);
            this.pnlGuestPhoneNumber.Location = new System.Drawing.Point(102, 141);
            this.pnlGuestPhoneNumber.Name = "pnlGuestPhoneNumber";
            this.pnlGuestPhoneNumber.Size = new System.Drawing.Size(180, 27);
            this.pnlGuestPhoneNumber.TabIndex = 29;
            // 
            // txtGuestPhoneNumber
            // 
            this.txtGuestPhoneNumber.Location = new System.Drawing.Point(3, 4);
            this.txtGuestPhoneNumber.Name = "txtGuestPhoneNumber";
            this.txtGuestPhoneNumber.Size = new System.Drawing.Size(174, 20);
            this.txtGuestPhoneNumber.TabIndex = 0;
            // 
            // pnlGuestName
            // 
            this.pnlGuestName.Controls.Add(this.txtGuestNames);
            this.pnlGuestName.Location = new System.Drawing.Point(102, 94);
            this.pnlGuestName.Name = "pnlGuestName";
            this.pnlGuestName.Size = new System.Drawing.Size(180, 27);
            this.pnlGuestName.TabIndex = 29;
            // 
            // txtGuestNames
            // 
            this.txtGuestNames.Location = new System.Drawing.Point(3, 3);
            this.txtGuestNames.Name = "txtGuestNames";
            this.txtGuestNames.Size = new System.Drawing.Size(174, 20);
            this.txtGuestNames.TabIndex = 0;
            // 
            // pnlGuestID
            // 
            this.pnlGuestID.Controls.Add(this.txtGuestId);
            this.pnlGuestID.Location = new System.Drawing.Point(102, 54);
            this.pnlGuestID.Name = "pnlGuestID";
            this.pnlGuestID.Size = new System.Drawing.Size(180, 27);
            this.pnlGuestID.TabIndex = 7;
            // 
            // txtGuestId
            // 
            this.txtGuestId.Location = new System.Drawing.Point(3, 4);
            this.txtGuestId.Name = "txtGuestId";
            this.txtGuestId.Size = new System.Drawing.Size(174, 20);
            this.txtGuestId.TabIndex = 0;
            // 
            // lblGuestID
            // 
            this.lblGuestID.AutoSize = true;
            this.lblGuestID.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGuestID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(40)))), ((int)(((byte)(65)))));
            this.lblGuestID.Location = new System.Drawing.Point(28, 54);
            this.lblGuestID.Name = "lblGuestID";
            this.lblGuestID.Size = new System.Drawing.Size(59, 15);
            this.lblGuestID.TabIndex = 4;
            this.lblGuestID.Text = "Guest ID:";
            this.lblGuestID.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblGuestID.Click += new System.EventHandler(this.lblGuestID_Click);
            // 
            // GuestManagementForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.ClientSize = new System.Drawing.Size(1184, 661);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.pnlGuestManagment);
            this.Controls.Add(this.panel1);
            this.MinimumSize = new System.Drawing.Size(1200, 700);
            this.Name = "GuestManagementForm";
            this.Text = "SunHotel-GuestManagment";
            this.Load += new System.EventHandler(this.GuestManagmentForm_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pnlGuestManagment.ResumeLayout(false);
            this.pnlGuestManagment.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.pnlAddress.ResumeLayout(false);
            this.pnlAddress.PerformLayout();
            this.pnlEmailAddress.ResumeLayout(false);
            this.pnlEmailAddress.PerformLayout();
            this.pnlGuestPhoneNumber.ResumeLayout(false);
            this.pnlGuestPhoneNumber.PerformLayout();
            this.pnlGuestName.ResumeLayout(false);
            this.pnlGuestName.PerformLayout();
            this.pnlGuestID.ResumeLayout(false);
            this.pnlGuestID.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnGuestManagement;
        private System.Windows.Forms.Button btnReservations;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.FlowLayoutPanel pnlGuestManagment;
        private System.Windows.Forms.Label lblGuestManagment;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblGuestDetails;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblGuestID;
        private System.Windows.Forms.Panel pnlGuestID;
        private System.Windows.Forms.TextBox txtGuestId;
        private System.Windows.Forms.Panel pnlGuestPhoneNumber;
        private System.Windows.Forms.TextBox txtGuestPhoneNumber;
        private System.Windows.Forms.Panel pnlGuestName;
        private System.Windows.Forms.TextBox txtGuestNames;
        private System.Windows.Forms.Label lblEmailAddress;
        private System.Windows.Forms.Label lblGuestName;
        private System.Windows.Forms.Panel pnlEmailAddress;
        private System.Windows.Forms.TextBox txtEmailAddress;
        private System.Windows.Forms.Label lblPhoneNumber;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Panel pnlAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Button btnAddGuest;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnPayments;
    }
}