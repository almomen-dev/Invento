using System.Net.Mail;

namespace inventory_management_system.Models
{
    public class User: Auditable
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public MailAddress Email { get; set;  }
        public string Password { get; set; }
        public bool IsActive { get; set; }
        public UserRole Role { get; set; }
        public int RoleId { get; set; }

    }
}
