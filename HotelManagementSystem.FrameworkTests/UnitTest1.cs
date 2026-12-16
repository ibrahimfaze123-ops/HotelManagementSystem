using Microsoft.VisualStudio.TestTools.UnitTesting;
using HotelManagementSystem.Models;
using System;
using HotelManagementSystem;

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
        [TestMethod]
        public void ValidGuest_ReturnsTrue()
        {
            Guest guest = new Guest
            {
                FullName = "John Smith",
                Phone = "0501234567",
                Email = "john@example.com",
                Address = "Dubai, UAE"
            };

            Assert.IsTrue(guest.IsValidGuest());
        }
        [TestMethod]
        public void ValidPayment_ReturnsTrue()
        {
            Payment payment = new Payment
            {
                Amount = 200,
                PaymentMethod = "Cash",
                PaymentStatus = "Paid"
            };

            Assert.IsTrue(payment.IsValidPayment());
        }

        [TestMethod]
        public void ZeroAmountPayment_ReturnsFalse()
        {
            Payment payment = new Payment
            {
                Amount = 0,
                PaymentMethod = "Cash",
                PaymentStatus = "Paid"
            };

            Assert.IsFalse(payment.IsValidPayment());
        }
        [TestMethod]
        public void AvailableRoom_ReturnsTrue()
        {
            Room room = new Room
            {
                RoomNumber = "101",
                RoomType = "Single",
                Status = "Available"
            };

            Assert.IsTrue(room.CheckAvailability());
        }

        [TestMethod]
        public void OccupiedRoom_ReturnsFalse()
        {
            Room room = new Room
            {
                RoomNumber = "102",
                RoomType = "Double",
                Status = "Occupied"
            };

            Assert.IsFalse(room.CheckAvailability());
        }
        [TestMethod]
        public void InvalidPassword_ReturnsFalse()
        {
            string correctPassword = "CorrectPassword123";
            byte[] salt = new byte[16];

            using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            int iterations = 100000;
            byte[] hash;

            using (var pbkdf2 = new System.Security.Cryptography.Rfc2898DeriveBytes(
                correctPassword, salt, iterations,
                System.Security.Cryptography.HashAlgorithmName.SHA256))
            {
                hash = pbkdf2.GetBytes(32);
            }

            string storedHash = "PBKDF2$" + iterations + "$" +
                Convert.ToBase64String(salt) + "$" +
                Convert.ToBase64String(hash);

            bool result = Form1.VerifyPassword("WrongPassword123", storedHash);

            Assert.IsFalse(result);
        }
        [TestMethod]
        public void MissingGuestEmail_ReturnsFalse()
        {
            Guest guest = new Guest
            {
                FullName = "John Smith",
                Phone = "0501234567",
                Email = "",
                Address = "Dubai, UAE"
            };

            Assert.IsFalse(guest.IsValidGuest());
        }
        [TestMethod]
        public void InvalidGuestEmail_ReturnsFalse()
        {
            Guest guest = new Guest
            {
                FullName = "John Smith",
                Phone = "0501234567",
                Email = "john123",
                Address = "Dubai, UAE"
            };

            Assert.IsFalse(guest.IsValidGuest());
        }
        [TestMethod]
        public void EmptyPaymentMethod_ReturnsFalse()
        {
            Payment payment = new Payment
            {
                Amount = 200,
                PaymentMethod = "",
                PaymentStatus = "Paid"
            };

            Assert.IsFalse(payment.IsValidPayment());
        }
        [TestMethod]
        public void OverlappingBooking_ReturnsTrue()
        {
            Booking booking = new Booking
            {
                CheckInDate = new DateTime(2026, 12, 20),
                CheckOutDate = new DateTime(2026, 12, 25)
            };

            bool result = booking.HasDateOverlap(
                new DateTime(2026, 12, 22),
                new DateTime(2026, 12, 27)
            );

            Assert.IsTrue(result);
        }
    }
}
