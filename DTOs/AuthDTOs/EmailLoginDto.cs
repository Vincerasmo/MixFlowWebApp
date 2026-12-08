using System.ComponentModel.DataAnnotations;

namespace MixFlowWebApp.DTOs.AuthDTOs
{
    public class EmailLoginDto
    {
        [Required(ErrorMessage = "Email is required.")]
        [RegularExpression(@"^[^\s@]+@[^\s@]+\.[^\s@]+$",
            ErrorMessage = "Email must be a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; } = string.Empty;
    }
}
