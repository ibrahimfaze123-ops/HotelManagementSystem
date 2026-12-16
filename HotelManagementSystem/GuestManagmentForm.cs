using HotelManagementSystem.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelManagementSystem
{
    public partial class GuestManagementForm : Form
    {
        public GuestManagementForm()
        {
            InitializeComponent();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblGuestID_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label1_Click_2(object sender, EventArgs e)
        {

        }

        private void lblPhoneNumber_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblAddress_Click(object sender, EventArgs e)
        {

        }

        private void GuestManagmentForm_Load(object sender, EventArgs e)
        {

        }

        private void btnAddGuest_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtGuestNames.Text))
            {
                MessageBox.Show("Please enter the guest name.");
                return;
            }

            try
            {
                Database db = new Database();

                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = @"INSERT INTO Guests
                         (FullName, Phone, Email, Address)
                         VALUES
                         (@FullName, @Phone, @Email, @Address)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FullName", txtGuestNames.Text);
                        command.Parameters.AddWithValue("@Phone", txtGuestPhoneNumber.Text);
                        command.Parameters.AddWithValue("@Email", txtEmailAddress.Text);
                        command.Parameters.AddWithValue("@Address", txtAddress.Text);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Guest added successfully!");

                txtGuestNames.Clear();
                txtGuestPhoneNumber.Clear();
                txtEmailAddress.Clear();
                txtAddress.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtGuestId.Text, out int guestId))
            {
                MessageBox.Show("Please enter a valid Guest ID.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtGuestNames.Text))
            {
                MessageBox.Show("Please enter the guest name.");
                return;
            }

            try
            {
                Database db = new Database();

                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = @"UPDATE Guests
                         SET FullName = @FullName,
                             Phone = @Phone,
                             Email = @Email,
                             Address = @Address
                         WHERE GuestID = @GuestID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@GuestID", guestId);
                        command.Parameters.AddWithValue("@FullName", txtGuestNames.Text);
                        command.Parameters.AddWithValue("@Phone", txtGuestPhoneNumber.Text);
                        command.Parameters.AddWithValue("@Email", txtEmailAddress.Text);
                        command.Parameters.AddWithValue("@Address", txtAddress.Text);

                        int rows = command.ExecuteNonQuery();

                        if (rows > 0)
                            MessageBox.Show("Guest updated successfully!");
                        else
                            MessageBox.Show("Guest ID not found.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtGuestId.Text, out int guestId))
            {
                MessageBox.Show("Please enter a valid Guest ID.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this guest?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.No)
            {
                return;
            }

            try
            {
                Database db = new Database();

                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = "DELETE FROM Guests WHERE GuestID = @GuestID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@GuestID", guestId);

                        int rows = command.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show("Guest deleted successfully!");
                            txtGuestId.Clear();
                            txtGuestNames.Clear();
                            txtGuestPhoneNumber.Clear();
                            txtEmailAddress.Clear();
                            txtAddress.Clear();
                        }
                        else
                        {
                            MessageBox.Show("Guest ID not found.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtGuestId.Clear();
            txtGuestNames.Clear();
            txtGuestPhoneNumber.Clear();
            txtEmailAddress.Clear();
            txtAddress.Clear();

            MessageBox.Show("Guest fields cleared successfully!");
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

        private void btnPayments_Click(object sender, EventArgs e)
        {
            PaymentsForm payments = new PaymentsForm();
            payments.Show();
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
