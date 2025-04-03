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
    /// Login page that handles user authentication for the EventMaster admin application.
    /// Validates user credentials, checks user roles, and navigates to the dashboard on successful login.
    /// Supports retry functionality for token refresh attempts.
    /// </summary>
    public partial class LoginPage
    {
        MainWindow _window;
        /// <summary>
        /// Initializes a new instance of the LoginPage class.
        /// Sets up event handlers and references to the main window.
        /// </summary>
        public LoginPage()
        {
            InitializeComponent();
            _window = (MainWindow)Application.Current.MainWindow!;
            Loaded += LoginPage_Loaded;
        }

        /// <summary>
        /// Handles the page load event.
        /// Configures the retry button visibility based on whether this is a retry attempt.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void LoginPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is bool isRetry)
            {
                RetryButton.Visibility = isRetry ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        /// <summary>
        /// Handles the retry button click event.
        /// Navigates back to the loading page to attempt token refresh.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void Retry_Click(object sender, RoutedEventArgs e)
        {
            _window.RootNavigation.Navigate(typeof(LoadingPage));
            _window.ToggleEnableNavigationItems(true);
            _window.RootNavigation.ClearJournal();
        }

        /// <summary>
        /// Handles the empty status click event.
        /// Updates the reference to the main application window.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void EmptyStatus_OnClick(object sender, EventArgs e)
        {
            _window = (MainWindow)Application.Current.MainWindow!;

        }

        /// <summary>
        /// Handles the login button click event.
        /// Validates user input, authenticates credentials, and verifies admin privileges.
        /// Shows appropriate messages for various authentication scenarios.
        /// Navigates to the dashboard on successful login.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            // Validate user input
            if (string.IsNullOrEmpty(tbEmail.Text) || string.IsNullOrEmpty(pbPassword.Password))
            {
                _window.RootSnackbarService.Show(TranslationSource.T("Errors.Error"), TranslationSource.T("fill_all_fields"), ControlAppearance.Danger, new SymbolIcon(SymbolRegular.Warning24), TimeSpan.FromSeconds(10));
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

                if (response.Type == "login_success_exclamation")
                {
                    // Get user profile data
                    UserProfileResponse userData = await _window.AuthClient.GetUserProfileAsync();
                    string? role = userData.Roles.FirstOrDefault();
                    if (role == null)
                    {
                        _window.RootSnackbarService.Show(TranslationSource.T("Errors.Error"), TranslationSource.T("no_role"), ControlAppearance.Danger, new SymbolIcon(SymbolRegular.ErrorCircle24), TimeSpan.FromSeconds(10));
                        return;
                    }
                    if (role.ToLower() != "admin" && role.ToLower() != "superadmin")
                    {
                        _window.RootSnackbarService.Show(TranslationSource.T("Errors.Error"), role + " " + TranslationSource.T("role_no_permission"), ControlAppearance.Danger, new SymbolIcon(SymbolRegular.ErrorCircle24), TimeSpan.FromSeconds(10));
                        return;
                    }

                    _window.User = userData.User;

                    _window.ToggleEnableNavigationItems(false);
                    _window.RootSnackbarPresenter.ClearValue(VisibilityProperty);
                    _window.RootSnackbarService.Show(TranslationSource.T("Success"), TranslationSource.T("login_success"), ControlAppearance.Success, new SymbolIcon(SymbolRegular.Checkmark24), TimeSpan.FromSeconds(10));
                    _window.RootNavigation.Navigate(typeof(DashboardPage));

                }
                else if (response.Type == "2fa_required")
                {
                    _window.RootSnackbarService.Show(TranslationSource.T("Errors.Error"), TranslationSource.T("2fa_required"), ControlAppearance.Danger, new SymbolIcon(SymbolRegular.ErrorCircle24), TimeSpan.FromSeconds(10));
                }
                else
                {
                    _window.RootSnackbarService.Show(TranslationSource.T("Errors.Error"), TranslationSource.T("invalid_credentials"), ControlAppearance.Danger, new SymbolIcon(SymbolRegular.ErrorCircle24), TimeSpan.FromSeconds(10));
                }
            }
            catch (Exception ex)
            {
                _window.RootSnackbarService.Show(TranslationSource.T("Errors.Error"), TranslationSource.T("invalid_credentials"), ControlAppearance.Danger, new SymbolIcon(SymbolRegular.ErrorCircle24), TimeSpan.FromSeconds(10));
            }
            finally
            {
                ProgressRing.Visibility = Visibility.Collapsed;
                LoginButton.Visibility = Visibility.Visible;
            }
        }
    }
}