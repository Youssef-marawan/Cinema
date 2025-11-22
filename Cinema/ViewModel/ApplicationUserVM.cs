using System.ComponentModel.DataAnnotations;

namespace Cinema.ViewModel
{
    public class ApplicationUserVM
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string UserName { get; set; } = string.Empty;
        [Required , DataType(DataType.EmailAddress)]
        public string Email { get; set; } = string.Empty;
        public string? Address { get; set; }
        [Required, DataType(DataType.Password)]
        public string password { get; set; } = string.Empty;
        [Required, DataType(DataType.Password), Compare(nameof(password))]
        public string confirmPassword { get; set; } = string.Empty;
    }
}
