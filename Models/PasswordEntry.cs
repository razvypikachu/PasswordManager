//parola salvata
using System;

namespace PasswordManager.Models
{
    public class PasswordEntry
    {
        public int Id { get; set; }
        public string SiteName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int AccessCount { get; set; }
        public override string ToString() => $"{SiteName} — {Username}";
    }
}