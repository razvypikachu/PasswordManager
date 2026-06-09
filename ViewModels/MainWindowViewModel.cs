using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PasswordManager.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        [ObservableProperty]
        private ViewModelBase _currentView;

        private readonly AddPasswordViewModel _addPasswordViewModel = new();
        private readonly VaultViewModel _vaultViewModel = new();
        private readonly DashboardViewModel _dashboardViewModel = new();
        private readonly SettingsViewModel _settingsViewModel = new();

        public MainWindowViewModel()
        {
            _currentView = _vaultViewModel;
        }

        [RelayCommand]
        private void NavigateToVault()
        {
            _vaultViewModel.Refresh();
            CurrentView = _vaultViewModel;
        }

        [RelayCommand]
        private void NavigateToAdd()
        {
            CurrentView = _addPasswordViewModel;
        }

        [RelayCommand]
        private void NavigateToDashboard()
        {
            _dashboardViewModel.Refresh();
            CurrentView = _dashboardViewModel;
        }

        [RelayCommand]
        private void NavigateToSettings()
        {
            CurrentView = _settingsViewModel;
        }
    }
}