
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Input.Platform;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PasswordManager.Data;
using PasswordManager.Models;
using Avalonia.Controls;

namespace PasswordManager.ViewModels
{
    public partial class VaultViewModel : ViewModelBase
    {
        private readonly AppDatabase _db = new();

        [ObservableProperty]
        private ObservableCollection<PasswordEntry> _entries = new();

        [ObservableProperty]
        private PasswordEntry? _selectedEntry;

        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
        private string _statusMessage = string.Empty;

        public VaultViewModel()
        {
            LoadEntries();
        }

        private void LoadEntries()
        {
            Entries = new ObservableCollection<PasswordEntry>(_db.GetAll());
        }

        partial void OnSearchTextChanged(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                Entries = new ObservableCollection<PasswordEntry>(_db.GetAll());
            else
                Entries = new ObservableCollection<PasswordEntry>(_db.Search(value));
        }
        [RelayCommand]
private async Task CopyPassword()
{
    if (SelectedEntry == null) return;

    _db.IncrementAccessCount(SelectedEntry.Id);

    if (Application.Current?.ApplicationLifetime is
        Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
    {
        var clipboard = desktop.MainWindow?.Clipboard;
        if (clipboard == null) return;

        await clipboard.SetTextAsync(SelectedEntry.Password);
        StatusMessage = "Password copied. Clearing in 30 seconds...";

        await Task.Delay(30000);
        await clipboard.ClearAsync();
        StatusMessage = "Clipboard cleared.";
    }
}

        [RelayCommand]
        private void Delete()
        {
            if (SelectedEntry == null) return;
            _db.Delete(SelectedEntry.Id);
            LoadEntries();
            StatusMessage = "Entry deleted.";
        }

        [RelayCommand]
        public void Refresh()
        {
            LoadEntries();
        }
    }
}