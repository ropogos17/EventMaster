using EventMasterAdmin.Models;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Navigation;
using Wpf.Ui.Controls;
using TextBox = Wpf.Ui.Controls.TextBox;

namespace EventMasterAdmin
{
    /// <summary>
    /// Interaction logic for LoginPage.xaml
    /// </summary>
    public partial class LoginPage
    {
        MainWindow _window;
        public LoginPage()
        {
            InitializeComponent();
            _window = (MainWindow)Application.Current.MainWindow!;
            Loaded += LoginPage_Loaded;
        }

        private void LoginPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is bool isRetry)
            {
                RetryButton.Visibility = isRetry ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        private void Retry_Click(object sender, RoutedEventArgs e)
        {
            _window.RootNavigation.Navigate(typeof(LoadingPage));
            _window.ToggleEnableNavigationItems(true);
            _window.RootNavigation.ClearJournal();
        }

        /// <summary>
        /// Open the EventMasterAdmin selection dialog
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void EmptyStatus_OnClick(object sender, EventArgs e)
        {
            _window = (MainWindow)Application.Current.MainWindow!;

        }

        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            // Validate user input
            if (string.IsNullOrEmpty(tbEmail.Text) || string.IsNullOrEmpty(pbPassword.Password))
            {
                _window.RootSnackbarService.Show("Error", "Please fill in all fields.", ControlAppearance.Danger, new SymbolIcon(SymbolRegular.Warning24), TimeSpan.FromSeconds(10));
                tbEmail.BorderBrush = new SolidColorBrush(Colors.Red);
                pbPassword.BorderBrush = new SolidColorBrush(Colors.Red);
                tbEmail.Focus();
                return;
            }

            string email = tbEmail.Text.Trim();
            string password = pbPassword.Password.Trim();

            tbEmail.BorderBrush = (Brush)TextBox.BorderBrushProperty.DefaultMetadata.DefaultValue;
            pbPassword.BorderBrush = (Brush)TextBox.BorderBrushProperty.DefaultMetadata.DefaultValue;

            ProgressRing.Visibility = Visibility.Visible;
            LoginButton.Visibility = Visibility.Collapsed;
            try
            {
                var response = await _window.AuthClient.LoginAsync(
                    email,
                    password);

                if (response.Type == "Success")
                {
                    // Get user profile data
                    UserProfileResponse userData = await _window.AuthClient.GetUserProfileAsync();
                    string? role = userData.Roles.FirstOrDefault();
                    if (role == null)
                    {
                        _window.RootSnackbarService.Show("Error", "User has no role assigned.", ControlAppearance.Danger, new SymbolIcon(SymbolRegular.ErrorCircle24), TimeSpan.FromSeconds(10));
                        return;
                    }
                    if (role.ToLower() != "admin" && role.ToLower() != "superadmin")
                    {
                        _window.RootSnackbarService.Show("Error", $"{role} has no permission to access this application.", ControlAppearance.Danger, new SymbolIcon(SymbolRegular.ErrorCircle24), TimeSpan.FromSeconds(10));
                        return;
                    }

                    _window.User = userData.User;

                    _window.ToggleEnableNavigationItems(false);
                    _window.RootSnackbarPresenter.ClearValue(VisibilityProperty);
                    _window.RootSnackbarService.Show("Success", "Login successful.", ControlAppearance.Success, new SymbolIcon(SymbolRegular.Checkmark24), TimeSpan.FromSeconds(10));
                    _window.RootNavigation.Navigate(typeof(DashboardPage));

                }
                else
                {
                    _window.RootSnackbarService.Show("Error", "Invalid email or password.", ControlAppearance.Danger, new SymbolIcon(SymbolRegular.ErrorCircle24), TimeSpan.FromSeconds(10));
                }
            }
            catch (Exception ex)
            {
                _window.RootSnackbarService.Show("Error", ex.Message, ControlAppearance.Danger, new SymbolIcon(SymbolRegular.ErrorCircle24), TimeSpan.FromSeconds(10));
            }
            finally
            {
                ProgressRing.Visibility = Visibility.Collapsed;
                LoginButton.Visibility = Visibility.Visible;
            }
        }
    }
}