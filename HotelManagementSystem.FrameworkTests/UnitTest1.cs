using Microsoft.VisualStudio.TestTools.UnitTesting;
using HotelManagementSystem.Models;
using System;

namespace HotelManagementSystem.FrameworkTests
{
    [TestClass]
    public class HotelTests
    {
        [TestMethod]
        public void ValidBooking_ReturnsTrue()
        {
            Booking booking = new Booking
            {
                CheckInDate = new DateTime(2026, 12, 15),
                CheckOutDate = new DateTime(2026, 12, 17),
                NumberOfGuests = 2
            };

            Assert.IsTrue(booking.IsValidBooking());
        }

        [TestMethod]
        public void CheckOutBeforeCheckIn_ReturnsFalse()
        {
            Booking booking = new Booking
            {
                CheckInDate = new DateTime(2026, 12, 17),
                CheckOutDate = new DateTime(2026, 12, 15),
                NumberOfGuests = 2
            };

            Assert.IsFalse(booking.IsValidBooking());
        }

        [TestMethod]
        public void ZeroGuests_ReturnsFalse()
        {
            Booking booking = new Booking
            {
                CheckInDate = new DateTime(2026, 12, 15),
                CheckOutDate = new DateTime(2026, 12, 17),
                NumberOfGuests = 0
            };

            Assert.IsFalse(booking.IsValidBooking());
        }
        [TestMethod]
        public void SameDayBooking_ReturnsFalse()
        {
            Booking booking = new Booking
            {
                CheckInDate = new DateTime(2026, 12, 15),
                CheckOutDate = new DateTime(2026, 12, 15),
                NumberOfGuests = 2
            };

            Assert.IsFalse(booking.IsValidBooking());
        }
        [TestMethod]
        public void NegativeGuests_ReturnsFalse()
        {
            Booking booking = new Booking
            {
                CheckInDate = new DateTime(2026, 12, 15),
                CheckOutDate = new DateTime(2026, 12, 17),
                NumberOfGuests = -1
            };

            Assert.IsFalse(booking.IsValidBooking());
        }
    }
}