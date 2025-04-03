using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using Wpf.Ui.Controls;
using static EventMasterAdmin.DashboardPage;
using EventMasterAdmin.Models;
using Coupon = EventMasterAdmin.Models.Coupon;
using System.Globalization;
using System.Windows.Data;
using System.Collections.ObjectModel;
using Wpf.Ui.Extensions;
using Wpf.Ui;

namespace EventMasterAdmin
{
    /// <summary>
    /// Page for managing coupons assigned to a specific user.
    /// Provides functionality to add, edit, delete, and save coupons with validation.
    /// Includes filtering, sorting, and search capabilities.
    /// </summary>
    public partial class CouponsPage : INotifyPropertyChanged
    {
        public User User { get; set; } = null!;
        public List<Role> Roles = [];
        public List<CouponExtended> Coupons = [];

        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Initializes a new instance of the CouponsPage class.
        /// Sets up event handlers and initial state.
        /// </summary>
        public CouponsPage()
        {
            InitializeComponent();
            Loaded += CouponsPage_Loaded;
        }

        private DashboardPageSort sort = DashboardPageSort.Name;
        private CouponStatus statusFilter = CouponStatus.All;

        /// <summary>
        /// Handles the page load event.
        /// Verifies admin privileges, loads user coupons, and configures the UI.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private async void CouponsPage_Loaded(object sender, RoutedEventArgs e)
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
            Coupons = new List<CouponExtended>(User.Coupons.Select(x => new CouponExtended(x)));
            icCoupons.ItemsSource = Coupons;
            var roles = await _window.AdminClient.GetRolesAsync();
            Roles = roles.Roles;

            ChangeTitle(TranslationSource.Instance.WithParam("CouponsPage.Title", User.UserName));

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(User)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Coupons)));
            UpdateFiltering();
        }

        /// <summary>
        /// Checks if the current coupon list differs from the original user coupons.
        /// Enables or disables the save button based on whether changes have been made.
        /// </summary>
        private void CheckIfCouponsAreTheSame()
        {
            if (Coupons.Count != User.Coupons.Count)
            {
                btnSave.IsEnabled = true;
                return;
            }
            foreach (var coupon in User.Coupons)
            {
                if (Coupons.FirstOrDefault(x => x.Coupon.Id == coupon.Id) == null ||
                    Coupons.First(x => x.Coupon.Id == coupon.Id).Coupon.Name != coupon.Name ||
                    Coupons.First(x => x.Coupon.Id == coupon.Id).Coupon.Value != coupon.Value ||
                    Coupons.First(x => x.Coupon.Id == coupon.Id).Coupon.ValueString != coupon.ValueString)
                {
                    btnSave.IsEnabled = true;
                    return;
                }
            }
            btnSave.IsEnabled = false;
        }

        /// <summary>
        /// Handles the save button click event.
        /// Validates coupon data and sends updates to the server.
        /// Shows feedback messages based on the operation result.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private async void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (Coupons.Any(x => x.IsEditMode))
            {
                _window.RootSnackbarService.Show(TranslationSource.T("Errors.Error"), TranslationSource.T("CouponsPage.IsEditModeError"), ControlAppearance.Danger, new SymbolIcon(SymbolRegular.Warning24), TimeSpan.FromSeconds(10));
                return;
            }

            try
            {
                var res = await _window.AdminClient.UpdateUserCouponsAsync(User.Id, Coupons.Select(x => new CouponDto { Name = x.Coupon.Name, Value = x.Coupon.Value }).ToList());
                _window.RootSnackbarService.Show(TranslationSource.T("Success"), TranslationSource.T("CouponsPage.UpdateSuccess"), ControlAppearance.Success, new SymbolIcon(SymbolRegular.Checkmark24), TimeSpan.FromSeconds(10));
                _window.RootNavigation.GoBack();
            }
            catch (Exception)
            {
                _window.RootSnackbarService.Show(TranslationSource.T("Errors.Error"), TranslationSource.T("CouponsPage.UpdateError"), ControlAppearance.Danger, new SymbolIcon(SymbolRegular.Warning24), TimeSpan.FromSeconds(10));
                throw;
            }
        }

        /// <summary>
        /// Enum defining the possible coupon filter statuses.
        /// </summary>
        internal enum CouponStatus
        {
            All,
            IsEditing,
            IsCompleted
        }
        /// <summary>
        /// Enum defining the possible sorting options for the dashboard page.
        /// </summary>
        internal enum DashboardPageSort
        {
            Name,
            ValueString
        }

        /// <summary>
        /// Handles the status filter menu item click.
        /// Updates the filter type and regenerates the view.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void MenuItemStatus_Click(object sender, RoutedEventArgs e)
        {
            foreach (object item in MenuItemStatus.Items)
            {
                if (item is MenuItem { Tag: not null } otherItem)
                {
                    otherItem.FontWeight = FontWeights.Normal;
                }
            }

            var menuItem = (MenuItem)sender;
            menuItem.FontWeight = FontWeights.Bold;

            statusFilter = (CouponStatus)Enum.Parse(typeof(CouponStatus), (string)menuItem.Tag);
            UpdateFiltering();
        }

        /// <summary>
        /// Handles the delete coupon button click.
        /// Removes the selected coupon from the list and updates the UI.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void btnDeleteCoupon_Click(object sender, RoutedEventArgs e)
        {
            e.Handled = true;

            var button = (Button)sender;
            var user = (CouponExtended)button.DataContext;

            Coupons = Coupons.Where(x => x.Coupon.Id != user.Coupon.Id).ToList();
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Coupons)));
            CheckIfCouponsAreTheSame();
            UpdateFiltering();
        }

        /// <summary>
        /// Handles the edit coupon button click.
        /// Toggles the edit mode for the selected coupon.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void btnEditCoupon_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var coupon = button.DataContext as CouponExtended;

            // Toggle the edit mode for this specific coupon
            coupon.IsEditMode = !coupon.IsEditMode;
        }

        /// <summary>
        /// Handles the filter text change event.
        /// Updates the filtered coupon list based on the search text.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void tbFilter_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            UpdateFiltering();
        }

        /// <summary>
        /// Updates the filtered view of coupons based on current filter settings.
        /// Applies filters for status, text search, and sorting.
        /// </summary>
        private void UpdateFiltering()
        {
            IEnumerable<CouponExtended> filtered = [.. Coupons];

            filtered = filtered.Where(x => x.Coupon.Name != null);
            filtered = filtered.Where(x =>
                tbFilter.Text == "" || x.Coupon.Name.Contains(tbFilter.Text, StringComparison.InvariantCultureIgnoreCase));

            filtered = statusFilter switch
            {
                CouponStatus.All => filtered,
                CouponStatus.IsEditing => filtered.Where(x => x.IsEditMode),
                CouponStatus.IsCompleted => filtered.Where(x => !x.IsEditMode),
                _ => throw new NotImplementedException()
            };

            filtered = sort switch
            {
                DashboardPageSort.Name => filtered.OrderBy(x => x.Coupon.Name),
                DashboardPageSort.ValueString => filtered.OrderBy(x => x.Coupon.ValueString),
                _ => throw new NotImplementedException(),
            };

            if (MenuItemSortOrder.IsChecked)
                filtered = filtered.Reverse();
            filtered = [.. Coupons.Where(x => x.Coupon.Name == null), .. filtered];

            icCoupons.ItemsSource = filtered;
        }

        /// <summary>
        /// Handles the sort menu item click.
        /// Updates the sort type and regenerates the view.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void MenuItemSort_Click(object sender, RoutedEventArgs e)
        {
            foreach (object item in MenuItemSort.Items)
            {
                if (item is MenuItem { Tag: not null } otherItem)
                {
                    otherItem.FontWeight = FontWeights.Normal;
                }
            }

            var menuItem = (MenuItem)sender;
            menuItem.FontWeight = FontWeights.Bold;

            sort = (DashboardPageSort)Enum.Parse(typeof(DashboardPageSort), (string)menuItem.Tag);
            UpdateFiltering();
        }

        /// <summary>
        /// Handles the sort order menu item click.
        /// Toggles ascending/descending sort order and regenerates the view.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void MenuItemSortOrder_Click(object sender, RoutedEventArgs e)
        {
            UpdateFiltering();
        }

        /// <summary>
        /// Handles the save coupon button click from the edit mode.
        /// Validates coupon data, adds or updates the coupon, and refreshes the UI.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void btnSaveCoupon_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            var coupon = button.DataContext as CouponExtended;

            if (coupon == null || coupon.Coupon.Name == null || coupon.Coupon.Name.Trim() == "")
            {
                _window.RootSnackbarService.Show(TranslationSource.T("Errors.Error"), TranslationSource.T("Errors.MissingFields"), ControlAppearance.Danger, new SymbolIcon(SymbolRegular.Warning24), TimeSpan.FromSeconds(10));
                return;
            }
            coupon.Coupon.Name = coupon.Coupon.Name.Trim();
            coupon.Coupon.Name = char.ToUpper(coupon.Coupon.Name[0]) + coupon.Coupon.Name[1..].ToLower();
            while (coupon.Coupon.Name.Contains("  "))
            {
                coupon.Coupon.Name = coupon.Coupon.Name.Replace("  ", " ");
            }

            if (coupon.Coupon.Value < 0)
            {
                _window.RootSnackbarService.Show(TranslationSource.T("Errors.Error"), TranslationSource.T("Errors.GreaterThanZero"), ControlAppearance.Danger, new SymbolIcon(SymbolRegular.Warning24), TimeSpan.FromSeconds(10));
                return;
            }

            Coupons = Coupons.Where(x => x.Coupon.Id != coupon.Coupon.Id).ToList();
            if (coupon.Coupon.Id == null || coupon.Coupon.Id == 0)
            {
                coupon.Coupon.Id = Coupons.Count == 0 ? 1 : Coupons.Max(x => x.Coupon.Id) + 1;
            }
            Coupons.Add(coupon);

            coupon.IsEditMode = !coupon.IsEditMode;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Coupons)));

            CheckIfCouponsAreTheSame();
            UpdateFiltering();
        }

        /// <summary>
        /// Handles the new coupon menu item click.
        /// Creates a new coupon in edit mode and adds it to the list.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void MenuItemNew_Click(object sender, RoutedEventArgs e)
        {
            if (Coupons.Any(x => x.IsEditMode && x.Coupon.Name == null))
            {
                return;
            }
            CouponExtended newCoupon = new(new Models.Coupon() { ClientId = User.Id })
            {
                IsEditMode = true
            };
            Coupons.Add(newCoupon);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Coupons)));
            UpdateFiltering();
        }
    }

    /// <summary>
    /// Extended coupon class that implements property change notification.
    /// Used to track edit state and manage coupon properties in the UI.
    /// </summary>
    public class CouponExtended : INotifyPropertyChanged
    {
        public Models.Coupon Coupon { get; set; }

        private bool _isEditMode = false;

        /// <summary>
        /// Gets or sets whether the coupon is currently in edit mode.
        /// Notifies UI when the value changes.
        /// </summary>
        public bool IsEditMode
        {
            get => _isEditMode;
            set
            {
                _isEditMode = value;
                OnPropertyChanged(nameof(IsEditMode));
            }
        }

        /// <summary>
        /// Creates a new CouponExtended instance from a Coupon model.
        /// Makes a deep copy of the coupon data.
        /// </summary>
        /// <param name="coupon">The coupon to extend.</param>
        public CouponExtended(Models.Coupon coupon)
        {
            this.Coupon = new()
            {
                Id = coupon.Id,
                Name = coupon.Name,
                Value = coupon.Value,
                ClientId = coupon.ClientId,
            };
        }

        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Raises the PropertyChanged event for a property.
        /// </summary>
        /// <param name="propertyName">The name of the property that changed.</param>
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    /// <summary>
    /// Converter to transform boolean values to visibility, with optional inversion.
    /// Used for showing/hiding UI elements based on boolean properties.
    /// </summary>
    public class BoolToInverseVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (parameter is string str && str == "inverse")
                return (bool)value ? Visibility.Visible : Visibility.Collapsed;
            return (bool)value ? Visibility.Collapsed : Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (parameter is string str && str == "inverse")
                return (Visibility)value != Visibility.Collapsed;
            return (Visibility)value != Visibility.Visible;
        }
    }

    /// <summary>
    /// Converter to determine the background color for coupon items based on their name.
    /// Returns different colors for new coupons vs. existing ones.
    /// </summary>
    public class CouponNameToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
            {
                return new SolidColorBrush(new Color { A = 30, R = 0, G = 140, B = 255 });
            }

            CardAction card = new();
            card.ApplyTemplate();
            return Application.Current.Resources["ControlFillColorDefaultBrush"] as Brush;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}