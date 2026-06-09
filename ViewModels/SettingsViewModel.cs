using Avalonia;
using Avalonia.Styling;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PasswordManager.ViewModels
{
    public partial class SettingsViewModel : ViewModelBase
    {
        [ObservableProperty]
        private bool _isDarkTheme = true;

        [ObservableProperty]
        private string _statusMessage = string.Empty;

        [RelayCommand]
        private void ApplyTheme()
        {
            if (Application.Current != null)
                Application.Current.RequestedThemeVariant =
                    IsDarkTheme ? ThemeVariant.Dark : ThemeVariant.Light;

            StatusMessage = IsDarkTheme ? "Dark theme applied." : "Light theme applied.";
        }
    }
}