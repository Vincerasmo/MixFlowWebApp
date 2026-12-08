using System.Security.Cryptography;

namespace MixFlowWebApp.Services
{
    /// <summary>
    /// Hashes and verifies organizer passwords with PBKDF2-SHA256 (built into .NET —
    /// no extra package needed). Stored format:
    ///   pbkdf2-sha256$&lt;iterations&gt;$&lt;base64 salt&gt;$&lt;base64 hash&gt;
    /// Keeping the algorithm + iteration count in the stored string means they can be
    /// raised later without invalidating hashes created today.
    /// </summary>
    public static class PasswordHashService
    {
        private const string AlgorithmId = "pbkdf2-sha256";
        private const int SaltSizeBytes = 16;
        private const int HashSizeBytes = 32;

        // OWASP recommendation for PBKDF2-HMAC-SHA256 (2023).
        private const int Iterations = 600_000;

        public static string HashPassword(string password)
        {
            var salt = RandomNumberGenerator.GetBytes(SaltSizeBytes);
            var hash = Rfc2898DeriveBytes.Pbkdf2(
                password, salt, Iterations, HashAlgorithmName.SHA256, HashSizeBytes);

            return $"{AlgorithmId}${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        public static bool VerifyPassword(string? password, string? storedHash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash))
                return false;

            try
            {
                var parts = storedHash.Split('$');
                if (parts.Length != 4 || parts[0] != AlgorithmId)
                    return false;

                if (!int.TryParse(parts[1], out var iterations) || iterations <= 0)
                    return false;

                var salt = Convert.FromBase64String(parts[2]);
                var expectedHash = Convert.FromBase64String(parts[3]);
                if (expectedHash.Length == 0)
                    return false;

                var actualHash = Rfc2898DeriveBytes.Pbkdf2(
                    password, salt, iterations, HashAlgorithmName.SHA256, expectedHash.Length);

                // Constant-time comparison so the result doesn't leak how many
                // leading bytes matched.
                return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
