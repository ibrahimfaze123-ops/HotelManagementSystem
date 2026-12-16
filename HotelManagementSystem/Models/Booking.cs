
using System;

namespace HotelManagementSystem.Models
{
    public class Booking
    {
        public int BookingID { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int NumberOfGuests { get; set; }
        public string BookingStatus { get; set; }

        public void CreateBooking()
        {
        }

        public void ModifyBooking()
        {
        }

        public void CancelBooking()
        {
        }

        public void CheckIn()
        {
        }

        public void CheckOut()
        {
        }
        public bool IsValidBooking()
        {
            return CheckOutDate > CheckInDate
                   && NumberOfGuests > 0;
        }
        public bool HasDateOverlap(DateTime existingCheckIn, DateTime existingCheckOut)
        {
            return CheckInDate < existingCheckOut
                && CheckOutDate > existingCheckIn;
        }
    }
}
