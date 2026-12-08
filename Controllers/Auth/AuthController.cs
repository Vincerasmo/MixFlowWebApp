using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using MixFlowWebApp.DTOs.AuthDTOs;
using MixFlowWebApp.DTOs.OrganizerDTOs;
using MixFlowWebApp.Interfaces.Services;
using MixFlowWebApp.Interfaces.Services.Auth;
using MixFlowWebApp.Services;
using System.Text.RegularExpressions;

namespace MixFlowWebApp.Controllers.Auth
{
    [ApiController]
    [Route("api/auth")]
    // Rate-limited per IP (see Program.cs) so login/signup can't be brute-forced.
    [EnableRateLimiting("Auth")]
    public class AuthController : ControllerBase
    {
        private readonly IOrganizerService _organizerService;
        private readonly IJwtService _jwtService;
        private readonly IMapper _mapper;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IOrganizerService organizerService, IJwtService jwtService, IMapper mapper, ILogger<AuthController> logger)
        {
            _organizerService = organizerService;
            _jwtService = jwtService;
            _mapper = mapper;
            _logger = logger;
        }

        /// Sign up: creates a brand-new organizer account from Google identity.
        /// Fails with 409 Conflict if an organizer already exists for this UserId/Email.
        [HttpPost("signup")]
        public async Task<ActionResult<AuthResponseDto>> Signup([FromBody] GoogleLoginDto dto)
        {
            if (string.IsNullOrEmpty(dto.UserId) || string.IsNullOrEmpty(dto.Email))
                return BadRequest(new { error = "Invalid Google token data" });

            var organizer = await _organizerService.CreateOrganizerAsync(
                dto.UserId, dto.FullName ?? dto.Email.Split('@')[0], dto.Email);

            if (organizer == null)
            {
                return Conflict(new { error = "An account with this Google identity already exists. Please log in instead." });
            }

            var token = _jwtService.GenerateToken(organizer);
            var organizerDto = _mapper.Map<OrganizerDto>(organizer);

            _logger.LogInformation("New organizer {OrganizerId} signed up", organizer.OrganizerId);

            return Ok(new AuthResponseDto
            {
                Token = token,
                Organizer = organizerDto,
                Message = "Signup successful"
            });
        }

        /// Log in: looks up an existing organizer only — never creates one.
        /// Fails with 404 if no organizer exists yet for this Google identity.
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login([FromBody] GoogleLoginDto dto)
        {
            if (string.IsNullOrEmpty(dto.UserId) || string.IsNullOrEmpty(dto.Email))
                return BadRequest(new { error = "Invalid Google token data" });

            var organizer = await _organizerService.GetOrganizerForLoginAsync(dto.UserId, dto.Email);

            if (organizer == null)
            {
                return NotFound(new { error = "No account found for this Google identity. Please sign up first." });
            }

            var token = _jwtService.GenerateToken(organizer);
            var organizerDto = _mapper.Map<OrganizerDto>(organizer);

            return Ok(new AuthResponseDto
            {
                Token = token,
                Organizer = organizerDto,
                Message = "Login successful"
            });
        }

        /// Log in with email + password. The password is verified against the stored
        /// PBKDF2 hash — knowing someone's email alone no longer grants a token.
        /// Unknown email, wrong password, and legacy accounts with no password set
        /// all fail with the same generic 401, so the response doesn't reveal
        /// whether an account exists. (Legacy/Gmail-Google accounts sign in via
        /// Google instead, which matches organizers by email.)
        [HttpPost("email-login")]
        public async Task<ActionResult<AuthResponseDto>> EmailLogin([FromBody] EmailLoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest(new { error = "Email and password are required" });

            var organizer = await _organizerService.GetOrganizerForLoginAsync(string.Empty, dto.Email.Trim());

            if (organizer == null || !PasswordHashService.VerifyPassword(dto.Password, organizer.PasswordHash))
            {
                return Unauthorized(new { error = "Invalid email or password." });
            }

            var token = _jwtService.GenerateToken(organizer);
            var organizerDto = _mapper.Map<OrganizerDto>(organizer);

            return Ok(new AuthResponseDto
            {
                Token = token,
                Organizer = organizerDto,
                Message = "Login successful"
            });
        }

        /// Signup with full name + email + password. Only the PBKDF2 hash of the
        /// password is stored. A UserId is still generated automatically since
        /// Organizer.UserId is required.
        [HttpPost("email-signup")]
        public async Task<ActionResult<AuthResponseDto>> EmailSignup([FromBody] EmailSignupDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.FullName)
                || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest(new { error = "Full name, email, and password are required" });

            if (dto.Password.Length < 8)
                return BadRequest(new { error = "Password must be at least 8 characters." });

            var email = dto.Email.Trim();
            var fullName = dto.FullName.Trim();

            // 🐛 FIX: this check lives here, in the method body, on purpose — not as a
            // [RegularExpression] on EmailSignupDto. A DataAnnotation only runs if
            // [ApiController]'s automatic model-validation pipeline actually fires for
            // this request; doing it explicitly here guarantees it runs every time,
            // with this app's normal { error: "..." } response shape.
            if (!Regex.IsMatch(email, @"^[^\s@]+@[^\s@]+\.[^\s@]+$"))
                return BadRequest(new { error = "Please enter a valid email address." });

            var syntheticUserId = $"email-{Guid.NewGuid()}";
            var organizer = await _organizerService.CreateOrganizerAsync(
                syntheticUserId, fullName, email, PasswordHashService.HashPassword(dto.Password));

            if (organizer == null)
                return Conflict(new { error = "An account with this email already exists. Please log in instead." });

            var token = _jwtService.GenerateToken(organizer);
            var organizerDto = _mapper.Map<OrganizerDto>(organizer);

            _logger.LogInformation("New organizer {OrganizerId} signed up with email + password", organizer.OrganizerId);

            return Ok(new AuthResponseDto
            {
                Token = token,
                Organizer = organizerDto,
                Message = "Signup successful!"
            });
        }
    }
}