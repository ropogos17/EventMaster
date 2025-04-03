using System;
using System.Collections.Generic;
using System.ComponentModel;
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

namespace EventMasterAdmin
{
    /// <summary>
    /// Interaction logic for ProfilePage.xaml
    /// </summary>
    public partial class ProfilePage : CustomPage
    {
        readonly MainWindow _window;
        public ProfilePage()
        {
            InitializeComponent();
            _window = (MainWindow)Application.Current.MainWindow!;

            DataContext = this;
            Loaded += ProfilePage_Loaded;
        }

        private async void ProfilePage_Loaded(object sender, RoutedEventArgs e)
        {
            bool isAdmin = await DashboardPage.IsAdminUserAsync(_window);
            if (!isAdmin)
            {
                _window.RootSnackbarService.Show(TranslationSource.T("Errors.Error"), TranslationSource.T("not_authorized"), ControlAppearance.Danger,
                    new SymbolIcon(SymbolRegular.Warning24), TimeSpan.FromSeconds(10));
                _window.RootNavigation.Navigate(typeof(LoginPage));
                _window.ToggleEnableNavigationItems(true);
                _window.RootNavigation.ClearJournal();
                return;
            }
            var currentUser = await _window.AuthClient.GetUserProfileAsync();
            string phone = !string.IsNullOrEmpty(currentUser.User.PhoneNumber) ? currentUser.User.PhoneNumber : TranslationSource.T("NotSet");
            tbName.Text = currentUser.User.UserName;
            tbEmail.Text = currentUser.User.Email;
            tbRole.Text = currentUser.Roles.FirstOrDefault() ?? throw new Exception("User has no role assigned.");
            tbCreatedAt.Text = currentUser.User.CreatedAt.ToString(TranslationSource.Instance.CurrentCulture);
            tbPhone.Text = phone;

        }

        private async void Logout_Click(object sender, RoutedEventArgs e)
        {
            LogoutButton.Visibility = Visibility.Collapsed;
            ProgressRing.Visibility = Visibility.Visible;

            LogoutResponse logoutResponse = new();
            // Logout
            try
            {
                logoutResponse = await _window.AuthClient.LogoutAsync();
            }
            catch
            {
                logoutResponse.Type = "Error";
            }
            finally
            {
                _window.RootNavigation.Navigate(typeof(LoginPage));
                _window.ToggleEnableNavigationItems(true);
                _window.RootNavigation.ClearJournal();
                if (logoutResponse.Type == "logout_success")
                    _window.RootSnackbarService.Show(TranslationSource.T("Success"), TranslationSource.T("logged_out"), ControlAppearance.Success, new SymbolIcon(SymbolRegular.Checkmark24), TimeSpan.FromSeconds(10));
                else
                    _window.RootSnackbarService.Show("Info", TranslationSource.T("logged_out_locally"), ControlAppearance.Info, new SymbolIcon(SymbolRegular.Info24), TimeSpan.FromSeconds(10));
                LogoutButton.Visibility = Visibility.Visible;
                ProgressRing.Visibility = Visibility.Collapsed;
            }

        }
    }
}
