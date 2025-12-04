using SIGA_PROJECT_MANAGEMENT.Models;

namespace SIGA_PROJECT_MANAGEMENT.ViewModels
{
    public class RegisterViewModel
    {
        public string? Name { get; set; }
        public string Email { get; set; }
        public string? Password { get; set; }
        public string? ConfirmPassword { get; set; }
        public string? NewPassword { get; set; }
        public string? Role { get; set; }
        public string? ProfilePic { get; set; }
        public string? MobileNo { get; set; }
        public string? Description { get; set; }
        public IFormFile? File { get; set; }
        public string? OrganizationName { get; set; }
        public UserType? userType { get; set; }

    }
}
