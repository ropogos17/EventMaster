using EventMasterAdmin.Models;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using Wpf.Ui.Controls;

namespace EventMasterAdmin
{
    /// <summary>
    /// Page for modifying user roles in the EventMaster admin application.
    /// Allows administrators to change the role assigned to a user.
    /// Implements property change notification for data binding.
    /// </summary>
    public partial class ModifyUserPage : INotifyPropertyChanged
    {
        /// <summary>
        /// The user being modified.
        /// </summary>
        public User User { get; set; } = null!;

        /// <summary>
        /// List of available roles in the system.
        /// </summary>
        public List<Role> Roles = [];

        /// <summary>
        /// Event raised when a property value changes to support data binding.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;


        /// <summary>
        /// Initializes a new instance of the ModifyUserPage class.
        /// Sets up event handlers for page loading.
        /// </summary>
        public ModifyUserPage()
        {
            InitializeComponent();
            Loaded += ModifyUserPage_Loaded;
        }

        /// <summary>
        /// Handles the page load event.
        /// Verifies admin privileges, loads user data and available roles.
        /// Configures the UI with the current user role.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private async void ModifyUserPage_Loaded(object sender, RoutedEventArgs e)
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

            if (DataContext is not User user)
            {
                _window.RootNavigation.GoBack();
                return;
            }
            User = user;
            var roles = await _window.AdminClient.GetRolesAsync();
            Roles = roles.Roles;

            ChangeTitle(TranslationSource.Instance.WithParam("ModifyUserPage.Title", User.UserName));
            cbRole.ItemsSource = Roles;
            cbRole.SelectedIndex = Roles.FindIndex(x => x.Name == User.Role);

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(User)));
        }

        /// <summary>
        /// Handles the save button click event.
        /// Validates the selected role and submits the change to the server.
        /// Shows appropriate success or error messages.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private async void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cbRole.SelectedIndex == -1)
            {
                _window.RootSnackbarService.Show(
                    TranslationSource.T("Errors.Error"),
                    TranslationSource.T("Errors.MissingFields"),
                    ControlAppearance.Danger,
                    new SymbolIcon { Symbol = SymbolRegular.Warning24 },
                    TimeSpan.FromSeconds(10)
                );
                return;
            }

            try
            {
                var result = await _window.AdminClient.ChangeUserRole(User.Id, (cbRole.SelectedItem as Role).Name);
                if (result != null)
                {
                    _window.RootSnackbarService.Show(
                        TranslationSource.T("Success"),
                        $"{User.UserName}{TranslationSource.T("ModifyUserPage.Success.Text")}",
                        ControlAppearance.Success,
                        new SymbolIcon { Symbol = SymbolRegular.Checkmark24 },
                        TimeSpan.FromSeconds(10)
                    );
                    _window.RootNavigation.GoBack();
                }
            }
            catch (Exception ex)
            {
                _window.RootSnackbarService.Show(
                    TranslationSource.T("Errors.Error"),
                    ex.Message,
                    ControlAppearance.Danger,
                    new SymbolIcon { Symbol = SymbolRegular.Warning24 },
                    TimeSpan.FromSeconds(10)
                );
            }
        }

        /// <summary>
        /// Handles the role selection change event.
        /// Enables or disables the save button based on whether the role has been changed.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void cbRole_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            btnSave.IsEnabled = cbRole.SelectedIndex != Roles.FindIndex(x => x.Name == User.Role);
        }
    }
}