using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Wpf.Ui.Controls;
using Wpf.Ui.Extensions;

namespace EventMasterAdmin
{
    /// <summary>
    /// Interaction logic for LoadingPage.xaml
    /// </summary>
    public partial class LoadingPage : Page
    {
        MainWindow _window;
        public LoadingPage()
        {
            InitializeComponent();
            Loaded += LoadingPage_Loaded;
            _window = (MainWindow)Application.Current.MainWindow!;
            _window.ToggleAllNavigationItems(false);
        }

        private async void LoadingPage_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                var res = await _window.AuthClient.RefreshTokenAsync();
                if (res == null)
                {
                    _window.RootNavigation.Navigate(typeof(LoginPage));
                    _window?.ToggleAllNavigationItems(false);
                    _window?.ToggleEnableNavigationItems(true);
                    return;
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                _window.RootNavigation.Navigate(typeof(LoginPage), true);
                _window?.RootSnackbarService.Show(TranslationSource.T("Errors.Error"), ex.InnerException != null && ex.InnerException.Message.Contains("Invalid token: Invalid refresh token") ? "Invalid refresh token. Login!" : "Nem sikerült kapcsolatot létesíteni a szerverrel.", ControlAppearance.Danger,
                    new SymbolIcon(SymbolRegular.Warning24), TimeSpan.FromSeconds(10));
                _window?.ToggleAllNavigationItems(false);
                _window?.ToggleEnableNavigationItems(true);
                return;
            }
            catch
            {
                _window.RootNavigation.Navigate(typeof(LoginPage));
                _window?.ToggleAllNavigationItems(false);
                _window?.ToggleEnableNavigationItems(true);
                return;
            }

            bool isAdmin = await DashboardPage.IsAdminUserAsync(_window);
            if (isAdmin)
            {
                _window.RootNavigation.Navigate(typeof(DashboardPage));
                _window.ToggleAllNavigationItems(true);
                _window.ToggleEnableNavigationItems(false);
            }
            else
            {
                _window?.RootNavigation.Navigate(typeof(LoginPage), true);
                _window?.RootSnackbarService.Show(TranslationSource.T("Errors.Error"), TranslationSource.T("LoadingPage.Error"), ControlAppearance.Danger,
                    new SymbolIcon(SymbolRegular.Warning24), TimeSpan.FromSeconds(10));
                _window?.ToggleAllNavigationItems(false);
                _window?.ToggleEnableNavigationItems(true);
            }
        }
    }
}
