using System.ComponentModel;
using System.Globalization;
using System.Text.Json;
using System.Windows;
using System.Windows.Data;
using EventMasterAdmin.Models;
using LiveChartsCore;
using LiveChartsCore.Kernel;
using LiveChartsCore.SkiaSharpView.Painting;
using Wpf.Ui.Controls;
using MessageBox = Wpf.Ui.Controls.MessageBox;
using MessageBoxResult = Wpf.Ui.Controls.MessageBoxResult;

namespace EventMasterAdmin
{
    /// <summary>
    /// Page displaying detailed information about a specific user.
    /// Shows user profile data, events, and provides management actions.
    /// Implements property change notification for data binding.
    /// </summary>
    public partial class UserDetailsPage : INotifyPropertyChanged
    {
        /// <summary>
        /// The user being displayed.
        /// </summary>
        public User User { get; set; } = null!;
        /// <summary>
        /// Gets the appropriate icon for the delete/restore button based on user state.
        /// </summary>
        public SymbolRegular DeleteIcon => User.IsDeleted ? SymbolRegular.Checkmark24 : SymbolRegular.Delete24;

        /// <summary>
        /// Event raised when a property value changes to support data binding.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Initializes a new instance of the UserDetailsPage class.
        /// Sets up event handlers for the page and window property changes.
        /// </summary>
        public UserDetailsPage()
        {
            InitializeComponent();
            Loaded += OnLoaded;

            _window.PropertyChanged += _window_PropertyChanged;
        }

        /// <summary>
        /// Handles the page load event.
        /// Verifies admin privileges and loads user data if available.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private async void OnLoaded(object sender, RoutedEventArgs e)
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

            SetData(user);
        }

        /// <summary>
        /// Handles property changes from the main window.
        /// Primarily used for theme changes.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void _window_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(MainWindow.DarkMode))
            {
                //throw new NotImplementedException();
            }
        }

        /// <summary>
        /// Sets up the page data with user information.
        /// Configures UI elements based on user properties.
        /// </summary>
        /// <param name="user">The user to display.</param>
        private async void SetData(User user)
        {
            User = user;
            menuCouponsPage.Visibility = user.Role != "Client" ? Visibility.Collapsed : Visibility.Visible;
            tbPhone.Text = !string.IsNullOrEmpty(User.PhoneNumber) ? User.PhoneNumber : TranslationSource.T("NotSet");
            ChangeTitle(User.UserName);

            try
            {
                tbEventsCount.Text = user.Events.Count.ToString();
                icUserEvents.ItemsSource = user.Events;
                BanButton.Visibility = user.IsDeleted ? Visibility.Collapsed : Visibility.Visible;
                UnbanButton.Visibility = user.IsDeleted ? Visibility.Visible : Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                _window.RootSnackbarService.Show(TranslationSource.T("Errors.Error"), ex.Message, ControlAppearance.Danger,
                    new SymbolIcon(SymbolRegular.Warning24), TimeSpan.FromSeconds(10));
                _window.RootNavigation.GoBack();
            }

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(User)));
        }

        /// <summary>
        /// Handles the edit button click event.
        /// Navigates to the user modification page.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void Edit_OnClick(object sender, RoutedEventArgs e)
        {
            _window.RootNavigation.GoBack();
            _window.RootNavigation.NavigateWithHierarchy(typeof(ModifyUserPage), User);
        }

        /// <summary>
        /// Handles the delete/restore button click event.
        /// Performs deletion or restoration of the user account based on current state.
        /// Confirms deletion if the user has active events.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private async void Delete_OnClick(object sender, RoutedEventArgs e)
        {
            e.Handled = true;

            if (User.IsDeleted)
            {
                try
                {
                    var restoreRes = await _window.AdminClient.RestoreUserAsync(User.Id);
                }
                catch (Exception)
                {
                    _window.RootSnackbarService.Show(TranslationSource.T("Errors.Error"), TranslationSource.Instance.WithParam("Errors.RestoreError", User.UserName), ControlAppearance.Danger,
                        new SymbolIcon(SymbolRegular.Warning24), TimeSpan.FromSeconds(10));
                    return;
                }
                _window.RootSnackbarService.Show(TranslationSource.T("Success"), TranslationSource.Instance.WithParam("Success.Restored", User.UserName), ControlAppearance.Success,
                    new SymbolIcon(SymbolRegular.Checkmark24), TimeSpan.FromSeconds(10));
                SetData(User);
                _window.RootNavigation.GoBack();
                return;
            }

            if (User.Events != null && User.Events.Any(x => x.IsContractSigned && x.Date >= DateTime.Now))
            {
                MessageBox msgbox = new()
                {
                    Title = TranslationSource.T("Alert"),
                    Content = TranslationSource.Instance.WithParam("Alerts.User.HasActiveEvents", User.UserName),
                    IsPrimaryButtonEnabled = true,
                    PrimaryButtonText = TranslationSource.T("Continue"),
                    IsSecondaryButtonEnabled = false,
                    CloseButtonText = TranslationSource.T("Cancel")
                };
                var res = await msgbox.ShowDialogAsync();
                if (res != MessageBoxResult.Primary)
                    return;
            }
            try
            {
                var deleteRes = await _window.AdminClient.DeleteUserAsync(User.Id);
            }
            catch (Exception)
            {
                _window.RootSnackbarService.Show(TranslationSource.T("Errors.Error"), TranslationSource.Instance.WithParam("Errors.DeleteError", User.UserName), ControlAppearance.Danger,
                    new SymbolIcon(SymbolRegular.Warning24), TimeSpan.FromSeconds(10));
                return;
            }
            _window.RootSnackbarService.Show(TranslationSource.T("Success"), TranslationSource.Instance.WithParam("Success.Deleted", User.UserName), ControlAppearance.Success,
                new SymbolIcon(SymbolRegular.Checkmark24), TimeSpan.FromSeconds(10));
            _window.RootNavigation.GoBack();

            SetData(User);
        }

        /// <summary>
        /// Handles the coupons button click event.
        /// Navigates to the coupons management page for the user.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void Coupons_OnClick(object sender, RoutedEventArgs e)
        {
            _window.RootNavigation.GoBack();
            _window.RootNavigation.NavigateWithHierarchy(typeof(CouponsPage), User);
        }

    }

    /// <summary>
    /// Converter to format DateTime values for display.
    /// Converts DateTime objects to localized strings and handles null/unset values.
    /// </summary>
    public class DateTimeConverter : IValueConverter
    {
        /// <summary>
        /// Converts a DateTime value to a formatted string.
        /// Returns a localized "NotSet" message for null, unset, or min values.
        /// </summary>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || value == DependencyProperty.UnsetValue)
                return TranslationSource.T("NotSet");

            if (value is DateTime dateTime)
            {
                if (dateTime == DateTime.MinValue)
                    return TranslationSource.T("NotSet");
                return dateTime.ToString(TranslationSource.Instance.CurrentCulture);
            }
            return string.Empty;
        }


        /// <summary>
        /// Not implemented as conversion is only needed in one direction.
        /// </summary>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Converter to transform contract signed status to display text.
    /// Converts boolean values to localized status descriptions.
    /// </summary>
    public class ContractSignedConverter : IValueConverter
    {
        /// <summary>
        /// Converts a boolean contract signed status to a localized string.
        /// </summary>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool IsContractSigned)
            {
                return IsContractSigned ? TranslationSource.T("Event.IsContractSigned") : TranslationSource.T("Event.IsNotContractSigned");
            }

            return "Unknown";
        }


        /// <summary>
        /// Converts a status string back to a boolean value.
        /// </summary>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string status)
            {
                return status == TranslationSource.T("Event.IsContractSigned");
            }

            return false;
        }
    }

    /// <summary>
    /// Converter to transform payment status to display text.
    /// Converts boolean values to localized payment status descriptions.
    /// </summary>
    public class IsPaidConverter : IValueConverter
    {
        /// <summary>
        /// Converts a boolean payment status to a localized string.
        /// </summary>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool IsPaid)
            {
                return IsPaid ? TranslationSource.T("Event.Paid") : TranslationSource.T("Event.NotPaid");
            }

            return "Unknown";
        }

        /// <summary>
        /// Converts a status string back to a boolean value.
        /// </summary>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string status)
            {
                return status == TranslationSource.T("Event.Paid");
            }

            return false;
        }
    }
}

