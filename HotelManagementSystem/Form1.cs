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
using System.Security.Cryptography;

namespace HotelManagementSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter your username and password.");
                return;
            }

            using (SqlConnection con = new SqlConnection(
                @"Data Source=(localdb)\ProjectModels;Initial Catalog=SunHotelDB;Integrated Security=True;TrustServerCertificate=True;"))
            {
                con.Open();

                string query = "SELECT PasswordHash FROM Users WHERE Username = @Username";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Username", username);

                    object result = cmd.ExecuteScalar();

                    if (result == null)
                    {
                        MessageBox.Show("Invalid username or password.");
                        return;
                    }

                    string storedHash = result.ToString();
                    string[] parts = storedHash.Split('$');

                    if (parts.Length != 4 || parts[0] != "PBKDF2")
                    {
                        MessageBox.Show("Invalid username or password.");
                        return;
                    }

                    int iterations = int.Parse(parts[1]);
                    byte[] salt = Convert.FromBase64String(parts[2]);
                    byte[] savedHash = Convert.FromBase64String(parts[3]);

                    byte[] enteredHash;

                    using (var pbkdf2 = new Rfc2898DeriveBytes(
                        password, salt, iterations, HashAlgorithmName.SHA256))
                    {
                        enteredHash = pbkdf2.GetBytes(savedHash.Length);
                    }

                    bool passwordMatches = true;

                    for (int i = 0; i < savedHash.Length; i++)
                    {
                        if (savedHash[i] != enteredHash[i])
                        {
                            passwordMatches = false;
                            break;
                        }
                    }

                    if (!passwordMatches)
                    {
                        MessageBox.Show("Invalid username or password.");
                        return;
                    }

                    MessageBox.Show("Login successful!");

                    DashboardForm dashboard = new DashboardForm();
                    dashboard.Show();
                    this.Hide();
                }
            }
        }

        private void btnCreateAdmin_Click(object sender, EventArgs e)
        {
            string username = "ibss";
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter a password.");
                return;
            }

            byte[] salt = new byte[16];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password, salt, 100000, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(32);

                string passwordHash =
                    "PBKDF2$100000$" +
                    Convert.ToBase64String(salt) + "$" +
                    Convert.ToBase64String(hash);

                using (SqlConnection con = new SqlConnection(
                    @"Data Source=(localdb)\ProjectModels;Initial Catalog=SunHotelDB;Integrated Security=True;TrustServerCertificate=True;"))
                {
                    con.Open();

                    SqlCommand check = new SqlCommand(
                        "SELECT COUNT(*) FROM Users WHERE Username = @Username", con);

                    check.Parameters.AddWithValue("@Username", username);

                    if ((int)check.ExecuteScalar() > 0)
                    {
                        MessageBox.Show("Administrator account already exists.");
                        return;
                    }

                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Users (Username, PasswordHash, Role) VALUES (@Username, @PasswordHash, @Role)", con);

                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
                    cmd.Parameters.AddWithValue("@Role", "Administrator");

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Administrator account created successfully!");
                    txtPassword.Clear();
                }
            }
        }
        public static bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(storedHash))
                return false;

            string[] parts = storedHash.Split('$');

            if (parts.Length != 4 || parts[0] != "PBKDF2")
                return false;

            int iterations = int.Parse(parts[1]);
            byte[] salt = Convert.FromBase64String(parts[2]);
            byte[] savedHash = Convert.FromBase64String(parts[3]);

            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password, salt, iterations, HashAlgorithmName.SHA256))
            {
                byte[] enteredHash = pbkdf2.GetBytes(savedHash.Length);
                bool passwordMatches = true;

                for (int i = 0; i < savedHash.Length; i++)
                {
                    if (savedHash[i] != enteredHash[i])
                    {
                        passwordMatches = false;
                        break;
                    }
                }

                return passwordMatches;
            }
        }
    }
    }

