using System;
using System.Text;

namespace PasswordManager.Services
{
    public static class PasswordGenerator
    {
        private static readonly Random Random = new();

        private const string Lowercase = "abcdefghijklmnopqrstuvwxyz";
        private const string Uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string Digits = "0123456789";
        private const string Special = "!@#$%^&*()_+-=[]{}";

        public static string Generate(int length, bool useSpecialChars)
        {
            var pool = Lowercase + Uppercase + Digits;
            if (useSpecialChars)
                pool += Special;

            var result = new StringBuilder();
            for (int i = 0; i < length; i++)
                result.Append(pool[Random.Next(pool.Length)]);

            return result.ToString();
        }

        public static int CalculateStrength(string password)
        {
            if (string.IsNullOrEmpty(password)) return 0;

            int score = 0;

            if (password.Length >= 8) score += 20;
            if (password.Length >= 12) score += 20;
            if (password.Length >= 16) score += 10;

            bool hasLower = false, hasUpper = false, hasDigit = false, hasSpecial = false;

            foreach (char c in password)
            {
                if (char.IsLower(c)) hasLower = true;
                else if (char.IsUpper(c)) hasUpper = true;
                else if (char.IsDigit(c)) hasDigit = true;
                else hasSpecial = true;
            }

            if (hasLower) score += 10;
            if (hasUpper) score += 15;
            if (hasDigit) score += 15;
            if (hasSpecial) score += 10;

            return Math.Min(score, 100);
        }
    }
}