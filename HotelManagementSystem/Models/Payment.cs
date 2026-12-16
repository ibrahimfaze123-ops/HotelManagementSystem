
using System;

namespace HotelManagementSystem.Models
{
    public class Payment
    {
        public int PaymentID { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentStatus { get; set; }

        public void RecordPayment()
        {
        }

        public void UpdatePayment()
        {
        }
        public bool IsValidPayment()
        {
            return Amount > 0
                && !string.IsNullOrWhiteSpace(PaymentMethod)
                && !string.IsNullOrWhiteSpace(PaymentStatus);
        }
    }
}
