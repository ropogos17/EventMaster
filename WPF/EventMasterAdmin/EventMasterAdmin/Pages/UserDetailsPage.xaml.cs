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
    public partial class UserDetailsPage : INotifyPropertyChanged
    {
        public User User { get; set; } = null!;
        public SymbolRegular DeleteIcon => User.IsDeleted ? SymbolRegular.Checkmark24 : SymbolRegular.Delete24;

        public event PropertyChangedEventHandler? PropertyChanged;

        public UserDetailsPage()
        {
            InitializeComponent();
            Loaded += OnLoaded;

            _window.PropertyChanged += _window_PropertyChanged;
        }

        /// <summary>
        /// Sets the data of the page if the DataContext is a Computer
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            bool isAdmin = await DashboardPage.IsAdminUserAsync(_window);
            if (!isAdmin)
            {
                _window.RootSnackbarService.Show("Error", "You are not authorized to view this page.", ControlAppearance.Danger,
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
        /// Changing values of the charts
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void _window_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(MainWindow.DarkMode))
            {
                //throw new NotImplementedException();
            }
        }

        /// <summary>
        /// Sets the data of the page
        /// </summary>
        /// <param name="user">Instance of a computer</param>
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
        ///  Navigate to ModifyUserRole page
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Edit_OnClick(object sender, RoutedEventArgs e)
        {
            _window.RootNavigation.GoBack();
            _window.RootNavigation.NavigateWithHierarchy(typeof(ModifyUserPage), User);
        }

        /// <summary>
        /// Deleting computer or outsourcing programs
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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

        private void Coupons_OnClick(object sender, RoutedEventArgs e)
        {
            _window.RootNavigation.GoBack();
            _window.RootNavigation.NavigateWithHierarchy(typeof(CouponsPage), User);
        }

        /// <summary>
        /// Set data with the right computers
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        //private void ProcessCard_OnProcessChange(object sender, EventArgs e)
        //{
        //    SetData(Computer.GetComputers(MainWindow.EventMasterAdminPath).Find(x => x.Name == PageComputer.Name)!);
        //}
    }

    public class DateTimeConverter : IValueConverter
    {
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

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class ContractSignedConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool IsContractSigned)
            {
                return IsContractSigned ? TranslationSource.T("Event.IsContractSigned") : TranslationSource.T("Event.IsNotContractSigned");
            }

            return "Unknown";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string status)
            {
                return status == TranslationSource.T("Event.IsContractSigned");
            }

            return false;
        }
    }

    public class IsPaidConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool IsPaid)
            {
                return IsPaid ? TranslationSource.T("Event.Paid") : TranslationSource.T("Event.NotPaid");
            }

            return "Unknown";
        }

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

