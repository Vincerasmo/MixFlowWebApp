using System.ComponentModel.DataAnnotations;

namespace MixFlowWebApp.DTOs.AuthDTOs
{
    public class EmailSignupDto
    {
        // \p{L} = any Unicode letter (so accented letters like é/ñ pass), \p{M} =
        // combining marks (decomposed accents), plus periods for "Ma." / "Jr.".
        [Required(ErrorMessage = "Full name is required.")]
        [RegularExpression(@"^[\p{L}][\p{L}\p{M}\s.'’-]*$",
            ErrorMessage = "Name can only contain letters, spaces, hyphens, apostrophes, and periods — no numbers.")]
        public string FullName { get; set; } = string.Empty;

        // Deliberately NOT using [RegularExpression] here for the email-format check —
        // that validation now lives explicitly inside AuthController.EmailSignup, so it
        // can never be silently skipped by a model-binding/validation-pipeline quirk and
        // always returns this app's normal { error: "..." } shape instead of ASP.NET's
        // separate ValidationProblem format.
        [Required(ErrorMessage = "Email is required.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "Password must be at least 8 characters.")]
        public string Password { get; set; } = string.Empty;
    }
}