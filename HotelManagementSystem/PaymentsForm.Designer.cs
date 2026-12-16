namespace HotelManagementSystem
{
    partial class PaymentsForm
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
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.lblPayments = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.dtpPaymentDate = new System.Windows.Forms.DateTimePicker();
            this.cmbPaymentMethod = new System.Windows.Forms.ComboBox();
            this.lblPaymentStatus = new System.Windows.Forms.Label();
            this.lblPaymentDate = new System.Windows.Forms.Label();
            this.lblPaymentMethod = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnAddPayment = new System.Windows.Forms.Button();
            this.lblGuestName = new System.Windows.Forms.Label();
            this.lblReservationID = new System.Windows.Forms.Label();
            this.pnlEmailAddress = new System.Windows.Forms.Panel();
            this.txtPaymentAmount = new System.Windows.Forms.TextBox();
            this.lblPaymentAmlount = new System.Windows.Forms.Label();
            this.pnlGuestPhoneNumber = new System.Windows.Forms.Panel();
            this.txtGuestName = new System.Windows.Forms.TextBox();
            this.pnlGuestName = new System.Windows.Forms.Panel();
            this.txtReservationID = new System.Windows.Forms.TextBox();
            this.pnlGuestID = new System.Windows.Forms.Panel();
            this.txtPaymentID = new System.Windows.Forms.TextBox();
            this.lblPaymentID = new System.Windows.Forms.Label();
            this.lblPaymentDetails = new System.Windows.Forms.Label();
            this.dgvPayments = new System.Windows.Forms.DataGridView();
            this.cdPaymentID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cdReservationID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cdGuestName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cdAmlount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cdMethod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cdDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cdStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.flowLayoutPanel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.pnlEmailAddress.SuspendLayout();
            this.pnlGuestPhoneNumber.SuspendLayout();
            this.pnlGuestName.SuspendLayout();
            this.pnlGuestID.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayments)).BeginInit();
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
            this.panel1.Location = new System.Drawing.Point(2, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(214, 531);
            this.panel1.TabIndex = 1;
            // 
            // btnPayments
            // 
            this.btnPayments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPayments.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPayments.ForeColor = System.Drawing.Color.White;
            this.btnPayments.Location = new System.Drawing.Point(0, 356);
            this.btnPayments.Name = "btnPayments";
            this.btnPayments.Size = new System.Drawing.Size(214, 34);
            this.btnPayments.TabIndex = 6;
            this.btnPayments.Text = "Payments";
            this.btnPayments.UseVisualStyleBackColor = true;
            // 
            // btnLogout
            // 
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(0, 427);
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
            this.btnGuestManagement.Click += new System.EventHandler(this.btnGuestManagement_Click);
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
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(40)))), ((int)(((byte)(65)))));
            this.flowLayoutPanel1.Controls.Add(this.lblPayments);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(216, 0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(686, 100);
            this.flowLayoutPanel1.TabIndex = 26;
            // 
            // lblPayments
            // 
            this.lblPayments.AutoSize = true;
            this.lblPayments.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPayments.ForeColor = System.Drawing.Color.White;
            this.lblPayments.Location = new System.Drawing.Point(3, 0);
            this.lblPayments.Name = "lblPayments";
            this.lblPayments.Size = new System.Drawing.Size(151, 40);
            this.lblPayments.TabIndex = 1;
            this.lblPayments.Text = "Payments";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.comboBox1);
            this.panel2.Controls.Add(this.dtpPaymentDate);
            this.panel2.Controls.Add(this.cmbPaymentMethod);
            this.panel2.Controls.Add(this.lblPaymentStatus);
            this.panel2.Controls.Add(this.lblPaymentDate);
            this.panel2.Controls.Add(this.lblPaymentMethod);
            this.panel2.Controls.Add(this.btnClear);
            this.panel2.Controls.Add(this.btnDelete);
            this.panel2.Controls.Add(this.btnUpdate);
            this.panel2.Controls.Add(this.btnAddPayment);
            this.panel2.Controls.Add(this.lblGuestName);
            this.panel2.Controls.Add(this.lblReservationID);
            this.panel2.Controls.Add(this.pnlEmailAddress);
            this.panel2.Controls.Add(this.lblPaymentAmlount);
            this.panel2.Controls.Add(this.pnlGuestPhoneNumber);
            this.panel2.Controls.Add(this.pnlGuestName);
            this.panel2.Controls.Add(this.pnlGuestID);
            this.panel2.Controls.Add(this.lblPaymentID);
            this.panel2.Controls.Add(this.lblPaymentDetails);
            this.panel2.Location = new System.Drawing.Point(226, 123);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(671, 231);
            this.panel2.TabIndex = 29;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "Paid",
            "Pending",
            "Redunded",
            "",
            "",
            "",
            "",
            "",
            "",
            ""});
            this.comboBox1.Location = new System.Drawing.Point(445, 136);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 21);
            this.comboBox1.TabIndex = 45;
            // 
            // dtpPaymentDate
            // 
            this.dtpPaymentDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpPaymentDate.Location = new System.Drawing.Point(445, 94);
            this.dtpPaymentDate.Name = "dtpPaymentDate";
            this.dtpPaymentDate.Size = new System.Drawing.Size(175, 20);
            this.dtpPaymentDate.TabIndex = 44;
            this.dtpPaymentDate.ValueChanged += new System.EventHandler(this.dtpCheckIn_ValueChanged);
            // 
            // cmbPaymentMethod
            // 
            this.cmbPaymentMethod.FormattingEnabled = true;
            this.cmbPaymentMethod.Items.AddRange(new object[] {
            "Cash",
            "Card",
            "Bank Transfer"});
            this.cmbPaymentMethod.Location = new System.Drawing.Point(445, 55);
            this.cmbPaymentMethod.Name = "cmbPaymentMethod";
            this.cmbPaymentMethod.Size = new System.Drawing.Size(121, 21);
            this.cmbPaymentMethod.TabIndex = 43;
            // 
            // lblPaymentStatus
            // 
            this.lblPaymentStatus.AutoSize = true;
            this.lblPaymentStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaymentStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(40)))), ((int)(((byte)(65)))));
            this.lblPaymentStatus.Location = new System.Drawing.Point(333, 133);
            this.lblPaymentStatus.Name = "lblPaymentStatus";
            this.lblPaymentStatus.Size = new System.Drawing.Size(97, 15);
            this.lblPaymentStatus.TabIndex = 42;
            this.lblPaymentStatus.Text = "Payment Status:";
            this.lblPaymentStatus.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblPaymentDate
            // 
            this.lblPaymentDate.AutoSize = true;
            this.lblPaymentDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaymentDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(40)))), ((int)(((byte)(65)))));
            this.lblPaymentDate.Location = new System.Drawing.Point(333, 99);
            this.lblPaymentDate.Name = "lblPaymentDate";
            this.lblPaymentDate.Size = new System.Drawing.Size(89, 15);
            this.lblPaymentDate.TabIndex = 41;
            this.lblPaymentDate.Text = "Payment Date:";
            this.lblPaymentDate.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblPaymentMethod
            // 
            this.lblPaymentMethod.AutoSize = true;
            this.lblPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaymentMethod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(40)))), ((int)(((byte)(65)))));
            this.lblPaymentMethod.Location = new System.Drawing.Point(333, 58);
            this.lblPaymentMethod.Name = "lblPaymentMethod";
            this.lblPaymentMethod.Size = new System.Drawing.Size(106, 15);
            this.lblPaymentMethod.TabIndex = 40;
            this.lblPaymentMethod.Text = "Payment Method:";
            this.lblPaymentMethod.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(40)))), ((int)(((byte)(65)))));
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(480, 197);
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
            this.btnDelete.Location = new System.Drawing.Point(480, 168);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(214, 34);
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
            this.btnUpdate.Location = new System.Drawing.Point(344, 197);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(98, 23);
            this.btnUpdate.TabIndex = 37;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnAddPayment
            // 
            this.btnAddPayment.BackColor = System.Drawing.Color.Goldenrod;
            this.btnAddPayment.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddPayment.ForeColor = System.Drawing.Color.White;
            this.btnAddPayment.Location = new System.Drawing.Point(344, 168);
            this.btnAddPayment.Name = "btnAddPayment";
            this.btnAddPayment.Size = new System.Drawing.Size(110, 23);
            this.btnAddPayment.TabIndex = 36;
            this.btnAddPayment.Text = "Add Payment";
            this.btnAddPayment.UseVisualStyleBackColor = false;
            this.btnAddPayment.Click += new System.EventHandler(this.btnAddPayment_Click);
            // 
            // lblGuestName
            // 
            this.lblGuestName.AutoSize = true;
            this.lblGuestName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGuestName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(40)))), ((int)(((byte)(65)))));
            this.lblGuestName.Location = new System.Drawing.Point(21, 136);
            this.lblGuestName.Name = "lblGuestName";
            this.lblGuestName.Size = new System.Drawing.Size(79, 15);
            this.lblGuestName.TabIndex = 33;
            this.lblGuestName.Text = "Guest Name:";
            this.lblGuestName.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblGuestName.Click += new System.EventHandler(this.lblGuestName_Click);
            // 
            // lblReservationID
            // 
            this.lblReservationID.AutoSize = true;
            this.lblReservationID.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReservationID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(40)))), ((int)(((byte)(65)))));
            this.lblReservationID.Location = new System.Drawing.Point(14, 100);
            this.lblReservationID.Name = "lblReservationID";
            this.lblReservationID.Size = new System.Drawing.Size(93, 15);
            this.lblReservationID.TabIndex = 32;
            this.lblReservationID.Text = "Reservation ID:";
            this.lblReservationID.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // pnlEmailAddress
            // 
            this.pnlEmailAddress.Controls.Add(this.txtPaymentAmount);
            this.pnlEmailAddress.Location = new System.Drawing.Point(116, 168);
            this.pnlEmailAddress.Name = "pnlEmailAddress";
            this.pnlEmailAddress.Size = new System.Drawing.Size(180, 27);
            this.pnlEmailAddress.TabIndex = 31;
            // 
            // txtPaymentAmount
            // 
            this.txtPaymentAmount.Location = new System.Drawing.Point(3, 4);
            this.txtPaymentAmount.Name = "txtPaymentAmount";
            this.txtPaymentAmount.Size = new System.Drawing.Size(174, 20);
            this.txtPaymentAmount.TabIndex = 0;
            // 
            // lblPaymentAmlount
            // 
            this.lblPaymentAmlount.AutoSize = true;
            this.lblPaymentAmlount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaymentAmlount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(40)))), ((int)(((byte)(65)))));
            this.lblPaymentAmlount.Location = new System.Drawing.Point(3, 177);
            this.lblPaymentAmlount.Name = "lblPaymentAmlount";
            this.lblPaymentAmlount.Size = new System.Drawing.Size(107, 15);
            this.lblPaymentAmlount.TabIndex = 30;
            this.lblPaymentAmlount.Text = "Payment Amount:";
            this.lblPaymentAmlount.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // pnlGuestPhoneNumber
            // 
            this.pnlGuestPhoneNumber.Controls.Add(this.txtGuestName);
            this.pnlGuestPhoneNumber.Location = new System.Drawing.Point(116, 127);
            this.pnlGuestPhoneNumber.Name = "pnlGuestPhoneNumber";
            this.pnlGuestPhoneNumber.Size = new System.Drawing.Size(180, 27);
            this.pnlGuestPhoneNumber.TabIndex = 29;
            // 
            // txtGuestName
            // 
            this.txtGuestName.Location = new System.Drawing.Point(3, 4);
            this.txtGuestName.Name = "txtGuestName";
            this.txtGuestName.Size = new System.Drawing.Size(174, 20);
            this.txtGuestName.TabIndex = 0;
            // 
            // pnlGuestName
            // 
            this.pnlGuestName.Controls.Add(this.txtReservationID);
            this.pnlGuestName.Location = new System.Drawing.Point(116, 94);
            this.pnlGuestName.Name = "pnlGuestName";
            this.pnlGuestName.Size = new System.Drawing.Size(180, 27);
            this.pnlGuestName.TabIndex = 29;
            // 
            // txtReservationID
            // 
            this.txtReservationID.Location = new System.Drawing.Point(3, 4);
            this.txtReservationID.Name = "txtReservationID";
            this.txtReservationID.Size = new System.Drawing.Size(174, 20);
            this.txtReservationID.TabIndex = 0;
            // 
            // pnlGuestID
            // 
            this.pnlGuestID.Controls.Add(this.txtPaymentID);
            this.pnlGuestID.Location = new System.Drawing.Point(116, 58);
            this.pnlGuestID.Name = "pnlGuestID";
            this.pnlGuestID.Size = new System.Drawing.Size(180, 27);
            this.pnlGuestID.TabIndex = 7;
            // 
            // txtPaymentID
            // 
            this.txtPaymentID.Location = new System.Drawing.Point(3, 4);
            this.txtPaymentID.Name = "txtPaymentID";
            this.txtPaymentID.Size = new System.Drawing.Size(174, 20);
            this.txtPaymentID.TabIndex = 0;
            this.txtPaymentID.TextChanged += new System.EventHandler(this.txtGuestId_TextChanged);
            // 
            // lblPaymentID
            // 
            this.lblPaymentID.AutoSize = true;
            this.lblPaymentID.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaymentID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(40)))), ((int)(((byte)(65)))));
            this.lblPaymentID.Location = new System.Drawing.Point(21, 61);
            this.lblPaymentID.Name = "lblPaymentID";
            this.lblPaymentID.Size = new System.Drawing.Size(75, 15);
            this.lblPaymentID.TabIndex = 4;
            this.lblPaymentID.Text = "Payment ID:";
            this.lblPaymentID.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblPaymentDetails
            // 
            this.lblPaymentDetails.AutoSize = true;
            this.lblPaymentDetails.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaymentDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(40)))), ((int)(((byte)(65)))));
            this.lblPaymentDetails.Location = new System.Drawing.Point(13, 9);
            this.lblPaymentDetails.Name = "lblPaymentDetails";
            this.lblPaymentDetails.Size = new System.Drawing.Size(123, 20);
            this.lblPaymentDetails.TabIndex = 3;
            this.lblPaymentDetails.Text = "Payment Details";
            this.lblPaymentDetails.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // dgvPayments
            // 
            this.dgvPayments.AllowUserToAddRows = false;
            this.dgvPayments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPayments.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgvPayments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPayments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.cdPaymentID,
            this.cdReservationID,
            this.cdGuestName,
            this.cdAmlount,
            this.cdMethod,
            this.cdDate,
            this.cdStatus});
            this.dgvPayments.Location = new System.Drawing.Point(232, 370);
            this.dgvPayments.Name = "dgvPayments";
            this.dgvPayments.ReadOnly = true;
            this.dgvPayments.RowHeadersVisible = false;
            this.dgvPayments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPayments.Size = new System.Drawing.Size(670, 150);
            this.dgvPayments.TabIndex = 30;
            // 
            // cdPaymentID
            // 
            this.cdPaymentID.HeaderText = "Payment ID";
            this.cdPaymentID.Name = "cdPaymentID";
            this.cdPaymentID.ReadOnly = true;
            // 
            // cdReservationID
            // 
            this.cdReservationID.HeaderText = "Reservation ID";
            this.cdReservationID.Name = "cdReservationID";
            this.cdReservationID.ReadOnly = true;
            // 
            // cdGuestName
            // 
            this.cdGuestName.HeaderText = "Guest Name";
            this.cdGuestName.Name = "cdGuestName";
            this.cdGuestName.ReadOnly = true;
            // 
            // cdAmlount
            // 
            this.cdAmlount.HeaderText = "Amount";
            this.cdAmlount.Name = "cdAmlount";
            this.cdAmlount.ReadOnly = true;
            // 
            // cdMethod
            // 
            this.cdMethod.HeaderText = "Payment Method";
            this.cdMethod.Name = "cdMethod";
            this.cdMethod.ReadOnly = true;
            // 
            // cdDate
            // 
            this.cdDate.HeaderText = "Payment Dtae";
            this.cdDate.Name = "cdDate";
            this.cdDate.ReadOnly = true;
            // 
            // cdStatus
            // 
            this.cdStatus.HeaderText = "Status";
            this.cdStatus.Name = "cdStatus";
            this.cdStatus.ReadOnly = true;
            // 
            // PaymentsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(893, 528);
            this.Controls.Add(this.dgvPayments);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.panel1);
            this.Name = "PaymentsForm";
            this.Text = "SunHotel - Payments";
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.pnlEmailAddress.ResumeLayout(false);
            this.pnlEmailAddress.PerformLayout();
            this.pnlGuestPhoneNumber.ResumeLayout(false);
            this.pnlGuestPhoneNumber.PerformLayout();
            this.pnlGuestName.ResumeLayout(false);
            this.pnlGuestName.PerformLayout();
            this.pnlGuestID.ResumeLayout(false);
            this.pnlGuestID.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayments)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnPayments;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnGuestManagement;
        private System.Windows.Forms.Button btnReservations;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Label lblPayments;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnAddPayment;
        private System.Windows.Forms.Label lblGuestName;
        private System.Windows.Forms.Label lblReservationID;
        private System.Windows.Forms.Panel pnlEmailAddress;
        private System.Windows.Forms.TextBox txtPaymentAmount;
        private System.Windows.Forms.Label lblPaymentAmlount;
        private System.Windows.Forms.Panel pnlGuestPhoneNumber;
        private System.Windows.Forms.TextBox txtGuestName;
        private System.Windows.Forms.Panel pnlGuestName;
        private System.Windows.Forms.TextBox txtReservationID;
        private System.Windows.Forms.Panel pnlGuestID;
        private System.Windows.Forms.TextBox txtPaymentID;
        private System.Windows.Forms.Label lblPaymentID;
        private System.Windows.Forms.Label lblPaymentDetails;
        private System.Windows.Forms.Label lblPaymentMethod;
        private System.Windows.Forms.Label lblPaymentStatus;
        private System.Windows.Forms.Label lblPaymentDate;
        private System.Windows.Forms.ComboBox cmbPaymentMethod;
        private System.Windows.Forms.DateTimePicker dtpPaymentDate;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.DataGridView dgvPayments;
        private System.Windows.Forms.DataGridViewTextBoxColumn cdPaymentID;
        private System.Windows.Forms.DataGridViewTextBoxColumn cdReservationID;
        private System.Windows.Forms.DataGridViewTextBoxColumn cdGuestName;
        private System.Windows.Forms.DataGridViewTextBoxColumn cdAmlount;
        private System.Windows.Forms.DataGridViewTextBoxColumn cdMethod;
        private System.Windows.Forms.DataGridViewTextBoxColumn cdDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn cdStatus;
    }
}