using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PasswordManager.Data;
using PasswordManager.Models;

namespace PasswordManager.ViewModels
{
    public partial class DashboardViewModel : ViewModelBase
    {
        private readonly AppDatabase _db = new();

        [ObservableProperty]
        private int _totalPasswords;

        [ObservableProperty]
        private int _totalAccesses;

        [ObservableProperty]
        private string _mostAccessedSite = string.Empty;

        [ObservableProperty]
        private ObservableCollection<PasswordEntry> _topEntries = new();

        public DashboardViewModel()
        {
            LoadData();
        }

        [RelayCommand]
        public void Refresh()
        {
            LoadData();
        }

        private void LoadData()
        {
            var entries = _db.GetAll_WithAccessCount();
            TotalPasswords = entries.Count;
            TotalAccesses = entries.Sum(e => e.AccessCount);
            MostAccessedSite = entries.FirstOrDefault()?.SiteName ?? "None";
            TopEntries = new ObservableCollection<PasswordEntry>(entries.Take(5));
        }
    }
}