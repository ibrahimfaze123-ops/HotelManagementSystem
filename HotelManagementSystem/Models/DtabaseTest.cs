
using System;
using HotelManagementSystem.Models;

namespace HotelManagementSystem
{
    public class DatabaseTest
    {
        public static void TestConnection()
        {
            try
            {
                Database db = new Database();

                using (var connection = db.GetConnection())
                {
                    connection.Open();

                    System.Windows.Forms.MessageBox.Show(
                        "Connected to SunHotelDB successfully!"
                    );
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }
        }
    }
}

