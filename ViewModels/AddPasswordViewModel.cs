
using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PasswordManager.Data;
using PasswordManager.Models;
using PasswordManager.Services;
using System.Threading.Tasks;
namespace PasswordManager.ViewModels
{
    public partial class AddPasswordViewModel : ViewModelBase
    {
        private readonly AppDatabase _db = new();

        [ObservableProperty]
        private string _siteName = string.Empty;

        [ObservableProperty]
        private string _username = string.Empty;

        [ObservableProperty]
        private string _password = string.Empty;

        [ObservableProperty]
        private string _category = string.Empty;

        [ObservableProperty]
        private int _passwordStrength;

        [ObservableProperty]
        private string _strengthLabel = string.Empty;

        [ObservableProperty]
        private bool _useSpecialChars = true;

        [ObservableProperty]
        private int _passwordLength = 16;

        [ObservableProperty]
        private string _statusMessage = string.Empty;

        public ObservableCollection<string> Categories { get; } = new()
        {
            "Social", "Work", "Banking", "Shopping", "Gaming", "Other"
        };

        partial void OnPasswordChanged(string value)
        {
            PasswordStrength = PasswordGenerator.CalculateStrength(value);
            StrengthLabel = PasswordStrength switch
            {
                < 40 => "Weak",
                < 70 => "Medium",
                _ => "Strong"
            };
        }

        [RelayCommand]
        private void GeneratePassword()
        {
            Password = PasswordGenerator.Generate(PasswordLength, UseSpecialChars);
        }

        [RelayCommand]
private async Task Save()
{
    if (string.IsNullOrWhiteSpace(SiteName) ||
        string.IsNullOrWhiteSpace(Username) ||
        string.IsNullOrWhiteSpace(Password))
    {
        StatusMessage = "Please fill in all fields.";
        return;
    }

    _db.Add(new PasswordEntry
    {
        SiteName = SiteName,
        Username = Username,
        Password = Password,
        Category = string.IsNullOrWhiteSpace(Category) ? "Other" : Category,
        CreatedAt = DateTime.Now
    });

    SiteName = string.Empty;
    Username = string.Empty;
    Password = string.Empty;
    Category = string.Empty;
    StatusMessage = "Password saved successfully.";

    await Task.Delay(3000);
    StatusMessage = string.Empty;
        }
    }
}