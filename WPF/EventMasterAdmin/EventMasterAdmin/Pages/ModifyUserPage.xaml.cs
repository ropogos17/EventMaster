using EventMasterAdmin.Models;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using Wpf.Ui.Controls;

namespace EventMasterAdmin
{
    /// <summary>
    /// Interaction logic for ModifyProgram.xaml
    /// </summary>
    public partial class ModifyUserPage : INotifyPropertyChanged
    {
        public User User { get; set; } = null!;
        public List<Role> Roles = [];

        public event PropertyChangedEventHandler? PropertyChanged;

        public ModifyUserPage()
        {
            InitializeComponent();
            Loaded += ModifyUserPage_Loaded;
        }

        /// <summary>
        /// If page loaded get computer data and set it to the page
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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

        private void cbRole_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            btnSave.IsEnabled = cbRole.SelectedIndex != Roles.FindIndex(x => x.Name == User.Role);
        }
    }
}