using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace HotelManagementSystem
{
    public partial class DashboardForm : Form
    {

        public DashboardForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;

            LoadDashboardData();
            LoadRecentReservations();
        }
        private void DashboardForm_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void pnlBookings_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvReservations_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void BtnPayments_Click(object sender, EventArgs e)
        {
            PaymentsForm payments = new PaymentsForm();
            payments.Show();
            this.Hide();
        }

        private void BtnGuests_Click(object sender, EventArgs e)
        {
            GuestManagementForm guests = new GuestManagementForm();
            guests.Show();
            this.Hide();
        }
        private void BtnReservations_Click(object sender, EventArgs e)
        {
            ReservationsForm reservations = new ReservationsForm();
            reservations.Show();
            this.Hide();
        }

        private void BtnRooms_Click(object sender, EventArgs e)
        {
            ReservationsForm reservations = new ReservationsForm();
            reservations.Show();
            this.Hide();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Close();
        }

        private void BtnLogout_Click4(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Close();
        }
        private void LoadDashboardData()
        {
            using (SqlConnection con = new SqlConnection(
                @"Data Source=(localdb)\ProjectModels;Initial Catalog=SunHotelDB;Integrated Security=True;TrustServerCertificate=True;"))
            {
                con.Open();

                SqlCommand roomCommand = new SqlCommand(
                    "SELECT COUNT(*) FROM Rooms", con);

                lblTotalRooms.Text = roomCommand.ExecuteScalar().ToString();

                SqlCommand bookingCommand = new SqlCommand(
                    "SELECT COUNT(*) FROM Bookings", con);

                lblTotalBookings.Text = bookingCommand.ExecuteScalar().ToString();
                SqlCommand availableCommand = new SqlCommand(
         @"SELECT COUNT(*)
      FROM Rooms R
      WHERE NOT EXISTS (
          SELECT 1
          FROM Bookings B
          WHERE B.RoomID = R.RoomID
          AND B.BookingStatus <> 'Cancelled'
          AND B.CheckInDate <= GETDATE()
          AND B.CheckOutDate > GETDATE()
      )", con);

                lblAvailableRooms.Text = availableCommand.ExecuteScalar().ToString();
                SqlCommand occupiedCommand = new SqlCommand(
         @"SELECT COUNT(*)
      FROM Rooms R
      WHERE EXISTS (
          SELECT 1
          FROM Bookings B
          WHERE B.RoomID = R.RoomID
          AND B.BookingStatus <> 'Cancelled'
          AND B.CheckInDate <= GETDATE()
          AND B.CheckOutDate > GETDATE()
      )", con);

                lblOccupiedRooms.Text = occupiedCommand.ExecuteScalar().ToString();
            }
        }
        private void LoadRecentReservations()
        {
            using (SqlConnection con = new SqlConnection(
                @"Data Source=(localdb)\ProjectModels;Initial Catalog=SunHotelDB;Integrated Security=True;TrustServerCertificate=True;"))
            {
                string query = @"
            SELECT TOP 5
                G.FullName AS GuestName,
                R.RoomNumber AS RoomNumber,
                B.CheckInDate AS CheckInDate,
                B.BookingStatus AS BookingStatus
            FROM Bookings B
            INNER JOIN Guests G ON B.GuestID = G.GuestID
            INNER JOIN Rooms R ON B.RoomID = R.RoomID
            ORDER BY B.BookingID DESC";

                SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                DataTable table = new DataTable();
                adapter.Fill(table);

                dgvReservations.Columns[0].DataPropertyName = "GuestName";
                dgvReservations.Columns[1].DataPropertyName = "RoomNumber";
                dgvReservations.Columns[2].DataPropertyName = "CheckInDate";
                dgvReservations.Columns[3].DataPropertyName = "BookingStatus";

                dgvReservations.DataSource = table;
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void lblOccupiedRooms_Click(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            LoadDashboardData();
            LoadRecentReservations();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDashboardData();
            LoadRecentReservations();
        }
    }
    }


