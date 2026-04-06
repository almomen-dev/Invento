namespace inventory_management_system.Models.ViewModels
{
    public class ProfileVM
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string? CurrentPassword { get; set; }
        public string? NewPassword { get; set; }
        public string? ConfirmPassword { get; set; }
    }
}
