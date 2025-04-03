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
    /// Loading page that handles authentication validation during application startup.
    /// Attempts to refresh the authentication token and redirects to the appropriate page based on result.
    /// Disables navigation items during loading process.
    /// </summary>
    public partial class LoadingPage : Page
    {
        MainWindow _window;
        /// <summary>
        /// Initializes a new instance of the LoadingPage class.
        /// Sets up event handlers and disables navigation items during loading.
        /// </summary>
        public LoadingPage()
        {
            InitializeComponent();
            Loaded += LoadingPage_Loaded;
            _window = (MainWindow)Application.Current.MainWindow!;
            _window.ToggleAllNavigationItems(false);
        }

        /// <summary>
        /// Handles the page load event.
        /// Attempts to refresh the authentication token and validates admin privileges.
        /// Navigates to either the dashboard or login page based on authentication results.
        /// Shows appropriate error messages for authentication failures.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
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
