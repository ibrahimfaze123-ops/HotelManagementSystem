
namespace HotelManagementSystem.Models
{
    public class Guest
    {
        public int GuestID { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }

        public void RegisterGuest()
        {
        }

        public void UpdateDetails()
        {
        }
        public bool IsValidGuest()
        {
            return !string.IsNullOrWhiteSpace(FullName)
                && !string.IsNullOrWhiteSpace(Phone)
                && !string.IsNullOrWhiteSpace(Email)
                && Email.Contains("@")
                && Email.Contains(".")
                && !string.IsNullOrWhiteSpace(Address);
        }

    }
    }

