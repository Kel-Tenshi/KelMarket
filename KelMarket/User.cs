using System.Security.Cryptography;
using System.Text;

namespace KelMarket
{
    public enum UserRole
    {
        User,
        Admin
    }

    public class User
    {
        public string Login { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.User;
        public double Balance { get; set; } = 0.0;
        public List<string> OwnedGames { get; set; } = new List<string>();
    }

    public static class Security
    {
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password)) return string.Empty;

            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                var sb = new StringBuilder();
                foreach (var b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}