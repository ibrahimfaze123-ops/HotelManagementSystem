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
    public partial class PaymentsForm : Form
    {
        public PaymentsForm()
        {
            InitializeComponent();
            LoadPayments();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblGuestName_Click(object sender, EventArgs e)
        {

        }

        private void dtpCheckIn_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtGuestId_TextChanged(object sender, EventArgs e)
        {

        }

        private void LoadPayments()
        {
            try
            {
                Database db = new Database();

                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = @"
                SELECT 
                    p.PaymentID,
                    p.BookingID,
                    g.FullName AS GuestName,
                    p.Amount,
                    p.PaymentMethod,
                    p.PaymentDate,
                    p.PaymentStatus
                FROM Payments p
                INNER JOIN Bookings b ON p.BookingID = b.BookingID
                INNER JOIN Guests g ON b.GuestID = g.GuestID";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        dgvPayments.DataSource = table;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading payments: " + ex.Message);
            }
        }

        private void btnAddPayment_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtReservationID.Text) ||
                string.IsNullOrWhiteSpace(txtPaymentAmount.Text) ||
                cmbPaymentMethod.SelectedIndex == -1 ||
                comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Please complete all payment details.");
                return;
            }

            int bookingId;
            decimal amount;

            if (!int.TryParse(txtReservationID.Text, out bookingId) ||
                !decimal.TryParse(txtPaymentAmount.Text, out amount) ||
                amount <= 0)
            {
                MessageBox.Show("Enter a valid reservation ID and payment amount.");
                return;
            }

            try
            {
                Database db = new Database();

                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = @"INSERT INTO Payments
                         (BookingID, Amount, PaymentMethod, PaymentDate, PaymentStatus)
                         VALUES
                         (@BookingID, @Amount, @PaymentMethod, @PaymentDate, @PaymentStatus)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BookingID", bookingId);
                        command.Parameters.AddWithValue("@Amount", amount);
                        command.Parameters.AddWithValue("@PaymentMethod", cmbPaymentMethod.Text);
                        command.Parameters.AddWithValue("@PaymentDate", dtpPaymentDate.Value.Date);
                        command.Parameters.AddWithValue("@PaymentStatus", comboBox1.Text);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Payment added successfully!");
                LoadPayments();

                txtPaymentID.Clear();
                txtReservationID.Clear();
                txtGuestName.Clear();
                txtPaymentAmount.Clear();
                cmbPaymentMethod.SelectedIndex = -1;
                comboBox1.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding payment: " + ex.Message);
            }

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

            if (dgvPayments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a payment from the table.");
                return;
            }

            int paymentId = Convert.ToInt32(
    dgvPayments.SelectedRows[0].Cells["PaymentID"].Value);

            int bookingId;
            decimal amount;

            if (!int.TryParse(txtReservationID.Text, out bookingId) ||
                !decimal.TryParse(txtPaymentAmount.Text, out amount) ||
                amount <= 0 ||
                cmbPaymentMethod.SelectedIndex == -1 ||
                comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Please enter valid payment details.");
                return;
            }

            try
            {
                Database db = new Database();

                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = @"UPDATE Payments
                         SET BookingID = @BookingID,
                             Amount = @Amount,
                             PaymentMethod = @PaymentMethod,
                             PaymentDate = @PaymentDate,
                             PaymentStatus = @PaymentStatus
                         WHERE PaymentID = @PaymentID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@BookingID", bookingId);
                        command.Parameters.AddWithValue("@Amount", amount);
                        command.Parameters.AddWithValue("@PaymentMethod", cmbPaymentMethod.Text);
                        command.Parameters.AddWithValue("@PaymentDate", dtpPaymentDate.Value.Date);
                        command.Parameters.AddWithValue("@PaymentStatus", comboBox1.Text);
                        command.Parameters.AddWithValue("@PaymentID", paymentId);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Payment updated successfully!");
                            LoadPayments();
                        }
                        else
                        {
                            MessageBox.Show("Payment was not found.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating payment: " + ex.Message);
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            if (dgvPayments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a payment from the table.");
                return;
            }

            int paymentId = Convert.ToInt32(
                dgvPayments.SelectedRows[0].Cells["PaymentID"].Value);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this payment?",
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

                        string query = "DELETE FROM Payments WHERE PaymentID = @PaymentID";

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@PaymentID", paymentId);

                            int rowsAffected = command.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Payment deleted successfully!");
                                LoadPayments();
                            }
                            else
                            {
                                MessageBox.Show("Payment was not found.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting payment: " + ex.Message);
                }
            }

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPaymentID.Clear();
            txtReservationID.Clear();
            txtGuestName.Clear();
            txtPaymentAmount.Clear();

            cmbPaymentMethod.SelectedIndex = -1;
            comboBox1.SelectedIndex = -1;

            dtpPaymentDate.Value = DateTime.Today;

            dgvPayments.ClearSelection();

            MessageBox.Show("Payment fields cleared successfully!");
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            DashboardForm dashboard = new DashboardForm();
            dashboard.Show();
            this.Hide();
        }

        private void btnReservations_Click(object sender, EventArgs e)
        {
            ReservationsForm reservations = new ReservationsForm();
            reservations.Show();
            this.Hide();
        }

        private void btnGuestManagement_Click(object sender, EventArgs e)
        {
            GuestManagementForm guests = new GuestManagementForm();
            guests.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Close();
        }
    }
}
