using System.Security.Cryptography;
using System.Text;

namespace ETicaret.Models
{
    public class User
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; }
        public string? PasswordSalt { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }

        // Şifreyi Hashleme (güvenlik)
        public static string HashPassword(string password, string salt)
        {
            var saltBytes = Convert.FromBase64String(salt);
            using (var hmac = new HMACSHA256(saltBytes))
            {
                var passwordBytes = Encoding.UTF8.GetBytes(password);
                var hashBytes = hmac.ComputeHash(passwordBytes);
                return Convert.ToBase64String(hashBytes); // Şifreyi Base64 formatında döndürüyoruz
            }
        }

        // Şifreyi doğrulama (hashlenmiş şifreyle karşılaştırma)
        public static bool VerifyPassword(string storedHash, string enteredPassword, string salt)
        {
            var hash = HashPassword(enteredPassword, salt);
            return storedHash == hash;
        }
    }
}
