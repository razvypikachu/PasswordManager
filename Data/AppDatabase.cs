using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Sqlite;
using PasswordManager.Models;
using PasswordManager.Services;

namespace PasswordManager.Data
{
    public class AppDatabase
    {
        private static string DbPath =>
            Path.Combine(AppContext.BaseDirectory, "passwords.db");

        private static string ConnStr =>
            $"Data Source={DbPath}";

        public static void Initialize()
        {
            using var conn = new SqliteConnection(ConnStr);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Passwords (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    SiteName TEXT NOT NULL,
                    Username TEXT NOT NULL,
                    Password TEXT NOT NULL,
                    Category TEXT NOT NULL,
                    AccessCount INTEGER NOT NULL DEFAULT 0,
                    CreatedAt TEXT NOT NULL
                )";
            cmd.ExecuteNonQuery();
        }

        public List<PasswordEntry> GetAll()
        {
            var list = new List<PasswordEntry>();
            using var conn = new SqliteConnection(ConnStr);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Passwords ORDER BY SiteName";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(new PasswordEntry
                {
                    Id = reader.GetInt32(0),
                    SiteName = reader.GetString(1),
                    Username = reader.GetString(2),
                    Password = EncryptionService.Decrypt(reader.GetString(3)),
                    Category = reader.GetString(4),
                    AccessCount = reader.GetInt32(5),
                    CreatedAt = DateTime.Parse(reader.GetString(6))
                });
            return list;
        }

        public List<PasswordEntry> Search(string text)
        {
            var list = new List<PasswordEntry>();
            using var conn = new SqliteConnection(ConnStr);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT * FROM Passwords
                WHERE SiteName LIKE @Text OR Username LIKE @Text OR Category LIKE @Text
                ORDER BY SiteName";
            cmd.Parameters.AddWithValue("@Text", $"%{text}%");
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(new PasswordEntry
                {
                    Id = reader.GetInt32(0),
                    SiteName = reader.GetString(1),
                    Username = reader.GetString(2),
                    Password = EncryptionService.Decrypt(reader.GetString(3)),
                    Category = reader.GetString(4),
                    AccessCount = reader.GetInt32(5),
                    CreatedAt = DateTime.Parse(reader.GetString(6))
                });
            return list;
        }

        public void Add(PasswordEntry entry)
        {
            using var conn = new SqliteConnection(ConnStr);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Passwords (SiteName, Username, Password, Category, AccessCount, CreatedAt)
                VALUES (@Site, @User, @Pass, @Cat, 0, @Date)";
            cmd.Parameters.AddWithValue("@Site", entry.SiteName);
            cmd.Parameters.AddWithValue("@User", entry.Username);
            cmd.Parameters.AddWithValue("@Pass", EncryptionService.Encrypt(entry.Password));
            cmd.Parameters.AddWithValue("@Cat", entry.Category);
            cmd.Parameters.AddWithValue("@Date", entry.CreatedAt.ToString("o"));
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = new SqliteConnection(ConnStr);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Passwords WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
        }

        public void IncrementAccessCount(int id)
        {
            using var conn = new SqliteConnection(ConnStr);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Passwords SET AccessCount = AccessCount + 1 WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
        }

        public List<PasswordEntry> GetAll_WithAccessCount()
        {
            var list = new List<PasswordEntry>();
            using var conn = new SqliteConnection(ConnStr);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Passwords ORDER BY AccessCount DESC";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(new PasswordEntry
                {
                    Id = reader.GetInt32(0),
                    SiteName = reader.GetString(1),
                    Username = reader.GetString(2),
                    Password = reader.GetString(3),
                    Category = reader.GetString(4),
                    AccessCount = reader.GetInt32(5),
                    CreatedAt = DateTime.Parse(reader.GetString(6))
                });
            return list;
        }
    }
}