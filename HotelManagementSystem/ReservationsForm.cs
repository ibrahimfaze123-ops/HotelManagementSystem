using HotelManagementSystem.Models;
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
using HotelManagementSystem.Models;

namespace HotelManagementSystem
{
    public partial class ReservationsForm : Form
    {
        public ReservationsForm()
        {
            InitializeComponent();
            LoadRoomTypes();
            LoadReservations();
        }
        private void LoadRoomTypes()
        {
            try
            {
                Database db = new Database();

                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = "SELECT DISTINCT RoomType FROM Rooms WHERE Status = 'Available'";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            comboBox1.Items.Clear();

                            while (reader.Read())
                            {
                                comboBox1.Items.Add(reader["RoomType"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading room types: " + ex.Message);
            }
        }
       
        


private void button1_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtGuestName.Text) ||
                string.IsNullOrWhiteSpace(txtPhoneNumber.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Please complete all reservation details.");
                return;
            }

            if (dateTimePicker2.Value.Date <= dtpCheckIn.Value.Date)
            {
                MessageBox.Show("Check-out date must be after check-in date.");
                return;
            }

            try
            {
                Database db = new Database();

                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    // Find the registered guest
                    string guestQuery = @"SELECT GuestID FROM Guests
                                  WHERE FullName = @Name
                                  AND Phone = @Phone
                                  AND Email = @Email";

                    int guestId;

                    using (SqlCommand guestCommand =
                           new SqlCommand(guestQuery, connection))
                    {
                        guestCommand.Parameters.AddWithValue("@Name", txtGuestName.Text);
                        guestCommand.Parameters.AddWithValue("@Phone", txtPhoneNumber.Text);
                        guestCommand.Parameters.AddWithValue("@Email", txtEmail.Text);

                        object guestResult = guestCommand.ExecuteScalar();

                        if (guestResult == null)
                        {
                            MessageBox.Show("Guest is not registered. Please register them first.");
                            return;
                        }

                        guestId = Convert.ToInt32(guestResult);
                    }

                    // Find an available room


                    // Find an available room
                    string roomQuery = @"
    SELECT TOP 1 RoomID
    FROM Rooms
    WHERE RoomType = @RoomType
    AND Status = 'Available'
    AND NOT EXISTS
    (
        SELECT 1
        FROM Bookings
        WHERE Bookings.RoomID = Rooms.RoomID
        AND BookingStatus <> 'Cancelled'
        AND CheckInDate < @CheckOut
        AND CheckOutDate > @CheckIn
    )
    ORDER BY RoomID";

                    int roomId;

                    using (SqlCommand roomCommand =
                           new SqlCommand(roomQuery, connection))
                    {
                        roomCommand.Parameters.AddWithValue("@RoomType", comboBox1.Text);
                        roomCommand.Parameters.AddWithValue("@CheckIn", dtpCheckIn.Value.Date);
                        roomCommand.Parameters.AddWithValue("@CheckOut", dateTimePicker2.Value.Date);

                        object roomResult = roomCommand.ExecuteScalar();

                        if (roomResult == null)
                        {
                            MessageBox.Show("No available room for the selected dates.");
                            return;
                        }

                        roomId = Convert.ToInt32(roomResult);
                    }


                    // Save the reservation
                    string bookingQuery = @"INSERT INTO Bookings
                (GuestID, RoomID, CheckInDate, CheckOutDate,
                 NumberOfGuests, BookingStatus)
                VALUES
                (@GuestID, @RoomID, @CheckIn, @CheckOut,
                 @NumberOfGuests, @Status)";

                    using (SqlCommand bookingCommand =
                           new SqlCommand(bookingQuery, connection))
                    {
                        bookingCommand.Parameters.AddWithValue("@GuestID", guestId);
                        bookingCommand.Parameters.AddWithValue("@RoomID", roomId);
                        bookingCommand.Parameters.AddWithValue("@CheckIn", dtpCheckIn.Value.Date);
                        bookingCommand.Parameters.AddWithValue("@CheckOut", dateTimePicker2.Value.Date);
                        bookingCommand.Parameters.AddWithValue("@NumberOfGuests", numericUpDown1.Value);
                        bookingCommand.Parameters.AddWithValue("@Status", "Confirmed");

                        bookingCommand.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Reservation added successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void LoadReservations()
        {
            try
            {
                Database db = new Database();

                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = @"
                SELECT
                    B.BookingID,
                    G.FullName AS GuestName,
                    R.RoomType,
                    B.CheckInDate,
                    B.CheckOutDate,
                    B.BookingStatus
                FROM Bookings B
                INNER JOIN Guests G ON B.GuestID = G.GuestID
                INNER JOIN Rooms R ON B.RoomID = R.RoomID
                ORDER BY B.BookingID DESC";

                    using (SqlDataAdapter adapter =
                           new SqlDataAdapter(query, connection))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        colID.DataPropertyName = "BookingID";
                        colGuest.DataPropertyName = "GuestName";
                        colRoom.DataPropertyName = "RoomType";
                        colCheckIn.DataPropertyName = "CheckInDate";
                        colCheckOut.DataPropertyName = "CheckOutDate";
                        dgvReservations.Columns[5].DataPropertyName = "BookingStatus";

                        dgvReservations.DataSource = table;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading reservations: " + ex.Message);
            }
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

            if (dgvReservations.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a reservation from the table.");
                return;
            }

            int bookingId = Convert.ToInt32(
                dgvReservations.SelectedRows[0].Cells[0].Value);

            if (string.IsNullOrWhiteSpace(txtGuestName.Text) ||
                string.IsNullOrWhiteSpace(txtPhoneNumber.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Please complete all reservation details.");
                return;
            }

            try
            {
                Database db = new Database();

                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = @"
            UPDATE Bookings
            SET CheckInDate = @CheckIn,
                CheckOutDate = @CheckOut,
                NumberOfGuests = @NumberOfGuests
            WHERE BookingID = @BookingID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@CheckIn", dtpCheckIn.Value.Date);
                        command.Parameters.AddWithValue("@CheckOut", dateTimePicker2.Value.Date);
                        command.Parameters.AddWithValue("@NumberOfGuests", numericUpDown1.Value);
                        command.Parameters.AddWithValue("@BookingID", bookingId);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Reservation updated successfully!");
                            LoadReservations();
                        }
                        else
                        {
                            MessageBox.Show("Reservation was not found.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating reservation: " + ex.Message);
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {

            if (dgvReservations.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a reservation to delete.");
                return;
            }

            int bookingId = Convert.ToInt32(
                dgvReservations.SelectedRows[0].Cells[0].Value);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this reservation?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    Database db = new Database();

                    using (SqlConnection connection = db.GetConnection())
                    {
                        connection.Open();

                        string query = "DELETE FROM Bookings WHERE BookingID = @BookingID";

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@BookingID", bookingId);

                            command.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Reservation deleted successfully!");
                    LoadReservations();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting reservation: " + ex.Message);
                }
            }

        }

        private void b_Click(object sender, EventArgs e)
        {

            txtGuestName.Clear();
            txtPhoneNumber.Clear();
            txtEmail.Clear();

            comboBox1.SelectedIndex = -1;

            dtpCheckIn.Value = DateTime.Today;
            dateTimePicker2.Value = DateTime.Today;

            numericUpDown1.Value = 1;

            dgvReservations.ClearSelection();

            MessageBox.Show("Fields cleared successfully!");

        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            DashboardForm dashboard = new DashboardForm();
            dashboard.Show();
            this.Hide();
        }

        private void btnGuestManagement_Click(object sender, EventArgs e)
        {
            GuestManagementForm guests = new GuestManagementForm();
            guests.Show();
            this.Hide();
        }

        private void btnPayments_Click(object sender, EventArgs e)
        {
            PaymentsForm payments = new PaymentsForm();
            payments.Show();
            this.Hide();
        }
    }
    }

