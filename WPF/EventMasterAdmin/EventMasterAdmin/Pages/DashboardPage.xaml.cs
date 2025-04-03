using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using EventMasterAdmin.Controls;
using EventMasterAdmin.Models;
using Microsoft.Win32;
using Wpf.Ui.Controls;
using Button = Wpf.Ui.Controls.Button;
using MenuItem = Wpf.Ui.Controls.MenuItem;
using MessageBox = Wpf.Ui.Controls.MessageBox;
using MessageBoxResult = Wpf.Ui.Controls.MessageBoxResult;

namespace EventMasterAdmin
{
    /// <summary>
    /// Main dashboard page showing a list of users with management options.
    /// Provides user filtering, sorting, and actions like edit, delete, restore, and view coupons.
    /// Acts as the central hub for user administration in the application.
    /// </summary>
    public partial class DashboardPage
    {
        private readonly MainWindow _window;
        private List<User> Users;
        private UserProfile User;

        /// <summary>
        /// Initializes a new instance of the DashboardPage class.
        /// Sets up references to the main window and loads user data.
        /// </summary>
        public DashboardPage()
        {
            InitializeComponent();
            _window = (MainWindow)Application.Current.MainWindow!;
            icUsers.ItemsSource = Users;

            LoadUsers();
        }

        private DashboardPageSort sort = DashboardPageSort.Name;
        private UserStatus statusFilter = UserStatus.All;


        /// <summary>
        /// Checks if the current user has administrator privileges.
        /// </summary>
        /// <param name="window">The main application window.</param>
        /// <returns>True if the user is an administrator, false otherwise.</returns>
        public static async Task<bool> IsAdminUserAsync(MainWindow window)
        {
            try
            {
                UserProfileResponse userData = await window.AuthClient.GetUserProfileAsync();
                return userData.Roles.Contains("Admin") || userData.Roles.Contains("SuperAdmin");
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Loads the list of users from the server.
        /// Verifies admin privileges, fetches user data, and processes event information.
        /// </summary>
        private async void LoadUsers()
        {
            bool isAdmin = await IsAdminUserAsync(_window);
            if (!isAdmin)
            {
                _window.RootSnackbarService.Show(TranslationSource.T("Errors.Error"), TranslationSource.T("not_authorized"), ControlAppearance.Danger,
                    new SymbolIcon(SymbolRegular.Warning24), TimeSpan.FromSeconds(10));
                _window.RootNavigation.Navigate(typeof(LoginPage));
                _window.ToggleEnableNavigationItems(true);
                _window.RootNavigation.ClearJournal();
                return;
            }
            UserProfileResponse userData = await _window.AuthClient.GetUserProfileAsync();
            if (userData != null)
            {
                User = userData.User;
                _window.User = userData.User;
            } else
            {
                _window.RootSnackbarService.Show(TranslationSource.T("Errors.Error"), TranslationSource.T("not_authorized"), ControlAppearance.Danger,
                    new SymbolIcon(SymbolRegular.Warning24), TimeSpan.FromSeconds(10));
                _window.RootNavigation.Navigate(typeof(LoginPage));
                _window.ToggleEnableNavigationItems(true);
                _window.RootNavigation.ClearJournal();
                return;
            }
            Users = [];
            UsersListResponse response = await _window.AdminClient.GetUsersAsync();
            if (response.Type == "users_fetched")
            {
                Users = response.Users.Select(u =>
                {
                    UserProfile up = u.UserData;
                    User user = new User
                    {
                        Id = up.Id,
                        Email = up.Email,
                        Role = u.Roles.FirstOrDefault(),
                        UserName = up.UserName,
                        CreatedAt = up.CreatedAt,
                        HasAvatar = up.HasAvatar,
                        PhoneNumber = up.PhoneNumber,
                        IsAuthenticated = up.IsAuthenticated,
                        IsDeleted = up.IsDeleted,
                        Coupons = [],
                        Billing = new Billing()
                        {
                            Id = up.Billing.Id,
                            UserId = up.Billing.UserId,
                            Name = up.Billing.Name,
                            Address = up.Billing.Address,
                            City = up.Billing.City,
                            Country = up.Billing.Country,
                            Zip = up.Billing.Zip,
                        },
                        BillingId = up.Billing.Id
                    };
                    foreach (var coupon in u.Coupons)
                    {
                        user.Coupons.Add(new Models.Coupon
                        {
                            Id = coupon.Id,
                            Name = coupon.Name,
                            ClientId = coupon.ClientId,
                            Value = coupon.Value
                        });
                    }
                    return user;
                }).ToList();
                for (int i = 0; i < Users.Count; i++)
                {
                    Users[i].Events = await GetUserEvents(Users[i].Id);
                }
                UpdateFiltering();
            }
            else
            {
                _window.RootSnackbarService.Show(TranslationSource.T("Errors.Error"), response.Message, ControlAppearance.Danger,
                    new SymbolIcon(SymbolRegular.Warning24), TimeSpan.FromSeconds(10));
            }
            UpdateFiltering();
        }

        /// <summary>
        /// Retrieves events associated with a specific user.
        /// Processes the event JSON data and creates Event objects with related information.
        /// </summary>
        /// <param name="userId">The ID of the user to get events for.</param>
        /// <returns>A list of Event objects associated with the user.</returns>
        private async Task<List<Event>> GetUserEvents(string userId)
        {
            var userEventListResponse = await _window.AdminClient.GetUserEventsAsync(userId);
            var usersResponse = await _window.AdminClient.GetUsersAsync();
            var users = usersResponse.Users;
            var organizers = users.Where(x => x.UserData.Organizer != null || x.OrganizerData != null).ToList();
            List<Event> userEvents = userEventListResponse.Events.Select(x =>
            {
                Dictionary<string, object> dict = JsonSerializer.Deserialize<Dictionary<string, object>>(x.ToString()) ?? throw new Exception("Event is not a dictionary");
                bool IsContractSigned = dict.TryGetValue("isContractSigned", out object? iCSignedObj) && bool.TryParse(iCSignedObj.ToString(), out bool iCSigned) ? iCSigned : throw new Exception("Event isContractSigned is not a boolean");
                Dictionary<string, object> locationDict = !IsContractSigned ? null : (JsonSerializer.Deserialize<Dictionary<string, object>>(dict["location"].ToString()) ?? throw new Exception("Event location is not a dictionary"));
                List<object> eventServices = JsonSerializer.Deserialize<List<object>>(dict["eventServices"].ToString()) ?? throw new Exception("Event eventServices is not a list");
                Dictionary<string, object> eventTypeDict = JsonSerializer.Deserialize<Dictionary<string, object>>(dict["eventType"].ToString()) ?? throw new Exception("Event eventType is not a dictionary");
                int? organizerId = !IsContractSigned ? null : (dict.TryGetValue("organizerId", out object? organizerIdObj) && int.TryParse(organizerIdObj.ToString(), out int oId) ? oId : throw new Exception("Event organizerId is not an integer"));
                string? organizerUserId = null;
                if (organizerId != null)
                {
                    organizerUserId = organizers.FirstOrDefault(x => x.OrganizerData.Id == organizerId)?.UserData.Id ?? throw new Exception("Event organizer is not found");
                }
                Event @event = new()
                {
                    Id = dict.TryGetValue("id", out object? idObj) && int.TryParse(idObj.ToString(), out int id) ? id : throw new Exception("Event id is not an integer"),
                    Name = (dict.TryGetValue("name", out object? nameObj) && nameObj.ToString() != "null" ? nameObj.ToString() : null) ?? throw new Exception("Event name is not a string"),
                    Date = dict.TryGetValue("date", out object? dateObj) && DateTime.TryParse(dateObj.ToString(), out DateTime date) ? date : throw new Exception("Event date is not a datetime"),
                    IsPaid = dict.TryGetValue("isPaid", out object? isPaidObj) && bool.TryParse(isPaidObj.ToString(), out bool isPaid) ? isPaid : throw new Exception("Event isPaid is not a boolean"),
                    IsContractSigned = IsContractSigned,
                    IsDeleted = dict.TryGetValue("isDeleted", out object? isDeletedObj) && bool.TryParse(isDeletedObj.ToString(), out bool isDeleted) ? isDeleted : throw new Exception("Event isDeleted is not a boolean"),
                    RequestedCancel = dict.TryGetValue("requestedCancel", out object? requestedCancelObj) && bool.TryParse(requestedCancelObj.ToString(), out bool requestedCancel) ? requestedCancel : throw new Exception("Event requestedCancel is not a boolean"),
                    Location = (IsContractSigned ? (locationDict.TryGetValue("name", out object? locationNameObj) && locationNameObj.ToString() != "null" ? locationNameObj.ToString() : null) : TranslationSource.T("NotSet")) ?? throw new Exception("Event location name is not a string"),
                    EventServiceCount = eventServices.Count,
                    ClientId = (dict.TryGetValue("clientId", out object? clientIdObj) && clientIdObj.ToString() != "null" ? clientIdObj.ToString() : null) ?? throw new Exception("Event clientId is not a string"),
                    OrganizerId = organizerUserId,
                    EventTypeId = dict.TryGetValue("eventTypeId", out object? eventTypeIdObj) && int.TryParse(eventTypeIdObj.ToString(), out int eventTypeId) ? eventTypeId : throw new Exception("Event eventTypeId is not an integer"),
                    EventType = (eventTypeDict.TryGetValue("name", out object? eventTypeNameObj) && eventTypeNameObj.ToString() != "null" ? new EventType { Name = eventTypeNameObj.ToString() } : null) ?? throw new Exception("Event eventType name is not a string"),
                };
                var client = users.FirstOrDefault(x => x.UserData.Id == @event.ClientId)?.UserData ?? throw new Exception("Event client is not found");
                @event.Client = new User
                {
                    Id = client.Id,
                    UserName = client.UserName,
                    Email = client.Email,
                    PhoneNumber = client.PhoneNumber,
                    Role = users.FirstOrDefault(x => x.UserData.Id == @event.ClientId)?.Roles.FirstOrDefault() ?? throw new Exception("Event client role is not found"),
                    CreatedAt = client.CreatedAt,
                    IsDeleted = client.IsDeleted,
                    Billing = new Billing
                    {
                        Id = client.Billing.Id,
                        UserId = client.Billing.UserId,
                        Name = client.Billing.Name,
                        Address = client.Billing.Address,
                        City = client.Billing.City,
                        Country = client.Billing.Country,
                        Zip = client.Billing.Zip,
                    },
                    BillingId = client.Billing.Id
                };
                if (IsContractSigned)
                {
                    var organizer = organizers.FirstOrDefault(x => x.UserData.Id == @event.OrganizerId)?.UserData ?? throw new Exception("Event organizer is not found");
                    @event.Organizer = new User
                    {
                        Id = organizer.Id,
                        UserName = organizer.UserName,
                        Email = organizer.Email,
                        PhoneNumber = organizer.PhoneNumber,
                        Role = organizers.FirstOrDefault(x => x.UserData.Id == @event.OrganizerId)?.Roles.FirstOrDefault() ?? throw new Exception("Event organizer role is not found"),
                        CreatedAt = organizer.CreatedAt,
                        IsDeleted = organizer.IsDeleted,
                        Billing = new Billing
                        {
                            Id = organizer.Billing.Id,
                            UserId = organizer.Billing.UserId,
                            Name = organizer.Billing.Name,
                            Address = organizer.Billing.Address,
                            City = organizer.Billing.City,
                            Country = organizer.Billing.Country,
                            Zip = organizer.Billing.Zip,
                        },
                        BillingId = organizer.Billing.Id
                    };
                } else
                {
                    @event.Organizer = new User
                    {
                        UserName = "-",
                    };
                }
                    return @event;
            }).ToList();
            return userEvents;
        }

        /// <summary>
        /// Enum defining the possible sort options for the dashboard.
        /// </summary>
        internal enum DashboardPageSort
        {
            Name,
            Email,
            CreatedAt,
            EventCount
        }

        /// <summary>
        /// Enum defining the possible user status filters for the dashboard.
        /// </summary>
        internal enum UserStatus
        {
            All,
            Active,
            Banned
        }

        /// <summary>
        /// Updates the filtered view of users based on current filter settings.
        /// Applies filters for status, text search, and sorting.
        /// </summary>
        private void UpdateFiltering()
        {
            IEnumerable<User> filtered = [.. Users];

            filtered = filtered.Where(x =>
                tbFilter.Text == "" || x.UserName.Contains(tbFilter.Text, StringComparison.InvariantCultureIgnoreCase));

            filtered = statusFilter switch
            {
                UserStatus.All => filtered,
                UserStatus.Active => filtered.Where(x => !x.IsDeleted),
                UserStatus.Banned => filtered.Where(x => x.IsDeleted),
                _ => throw new NotImplementedException()
            };

            filtered = sort switch
            {
                DashboardPageSort.Name => filtered.OrderBy(x => x.UserName),
                DashboardPageSort.Email => filtered.OrderBy(x => x.Email),
                DashboardPageSort.CreatedAt => filtered.OrderBy(x => x.CreatedAt),
                DashboardPageSort.EventCount => filtered.OrderBy(x => x.Events.Count),
                _ => throw new NotImplementedException(),
            };

            if (MenuItemSortOrder.IsChecked)
                filtered = filtered.Reverse();

            icUsers.ItemsSource = filtered;
        }

        /// <summary>
        /// Handles the user card click event.
        /// Navigates to the user details page for the selected user.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void UserCard_OnClick(object sender, RoutedEventArgs e)
        {
            var cardControl = (CardAction)sender;
            var user = (User)cardControl.DataContext;

            _window.RootNavigation.NavigateWithHierarchy(typeof(UserDetailsPage), user);
        }

        /// <summary>
        /// Handles the coupons button click event.
        /// Navigates to the coupons management page for the selected user.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void Coupons_OnClick(object sender, RoutedEventArgs e)
        {
            e.Handled = true;

            Button button = (Button)sender;
            User user = (User)button.DataContext;

            _window.RootNavigation.NavigateWithHierarchy(typeof(CouponsPage), user);
        }


        /// <summary>
        /// Handles the edit button click event.
        /// Navigates to the user modification page for the selected user.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void Edit_OnClick(object sender, RoutedEventArgs e)
        {
            e.Handled = true;

            Button button = (Button)sender;
            User user = (User)button.DataContext;
            
            _window.RootNavigation.NavigateWithHierarchy(typeof(ModifyUserPage), user);
        }


        /// <summary>
        /// Handles the delete/restore button click event.
        /// Performs either deletion or restoration of a user account based on current state.
        /// Confirms deletion if the user has active events.
        /// Shows appropriate feedback messages.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private async void Delete_OnClick(object sender, RoutedEventArgs e)
        {
            e.Handled = true;

            var button = (Button)sender;
            var user = (User)button.DataContext;
            if (user.IsDeleted)
            {
                try
                {
                    var restoreRes = await _window.AdminClient.RestoreUserAsync(user.Id);
                }
                catch (Exception)
                {
                    _window.RootSnackbarService.Show(TranslationSource.T("Errors.Error"), TranslationSource.Instance.WithParam("Errors.RestoreError", user.UserName), ControlAppearance.Danger,
                        new SymbolIcon(SymbolRegular.Warning24), TimeSpan.FromSeconds(10));
                    return;
                }
                _window.RootSnackbarService.Show(TranslationSource.T("Success"), TranslationSource.Instance.WithParam("Success.Restored", user.UserName), ControlAppearance.Success,
                    new SymbolIcon(SymbolRegular.Checkmark24), TimeSpan.FromSeconds(10));
                LoadUsers();
                return;
            }

            if (user.Events != null && user.Events.Any(x => x.IsContractSigned && x.Date >= DateTime.Now))
            {
                MessageBox msgbox = new()
                {
                    Title = TranslationSource.T("Alert"),
                    Content = TranslationSource.Instance.WithParam("Alerts.User.HasActiveEvents", user.UserName),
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
                var deleteRes = await _window.AdminClient.DeleteUserAsync(user.Id);
            }
            catch (Exception)
            {
                _window.RootSnackbarService.Show(TranslationSource.T("Errors.Error"), TranslationSource.Instance.WithParam("Errors.DeleteError", user.UserName), ControlAppearance.Danger,
                    new SymbolIcon(SymbolRegular.Warning24), TimeSpan.FromSeconds(10));
                return;
            }
            _window.RootSnackbarService.Show(TranslationSource.T("Success"), TranslationSource.Instance.WithParam("Success.Deleted", user.UserName), ControlAppearance.Success,
                new SymbolIcon(SymbolRegular.Checkmark24), TimeSpan.FromSeconds(10));

            LoadUsers();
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
        /// Handles the status menu item click.
        /// Updates the status filter and regenerates the view.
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

            statusFilter = (UserStatus)Enum.Parse(typeof(UserStatus), (string)menuItem.Tag);
            UpdateFiltering();
        }


        /// <summary>
        /// Handles the filter text change event.
        /// Updates the filtered user list based on the search text.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void tbFilter_TextChanged(object sender, TextChangedEventArgs e)
        {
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
        /// Handles the export menu item click.
        /// Exports the user list to a CSV file with appropriate logging.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void MenuItemExport_Click(object sender, RoutedEventArgs e)
        {
            var sfd = new SaveFileDialog
            {
                Filter = "CSV Files | *.csv",
                DefaultExt = "csv",
                FileName = $"{TranslationSource.T("Export.Users")}.csv"
            };
            if (sfd.ShowDialog() == true)
            {
                string[] lines =
                [
                    TranslationSource.Instance.WithParam("Export.ExportedAt", DateTime.Now.ToString(TranslationSource.Instance.CurrentCulture)),TranslationSource.Instance.WithParam("Export.ExportedBy", $"\"{User.Id} {User.UserName}\""), "", "Id;UserName;Email;PhoneNumber;Role;RegistrationDate;IsDeleted;EventCount;CouponCount;BillingName;BillingCountry;BillingZip;BillingCity;BillingAddress", .. Users.Select(u => $"{u.Id};{u.UserName};{u.Email};{u.PhoneNumber ?? "-"};{u.Role};{u.CreatedAt};{u.IsDeleted};{u.Events?.Count ?? 0};{u.Coupons?.Count ?? 0};{u.Billing?.Name ?? "-"};{u.Billing?.Country ?? "-"};{u.Billing?.Zip ?? "-"};{u.Billing?.City ?? "-"};{u.Billing?.Address ?? "-"}")
                ];
                try
                {
                    File.WriteAllLines(sfd.FileName, lines);
                    Log.WriteLog([_window.User.Email, TranslationSource.T("Success").Replace("!", ""), sfd.FileName], LogType.ExportUsersCSV);
                    _window.RootSnackbarService.Show(TranslationSource.T("Export.Success.Title"),
                        TranslationSource.Instance.WithParam("Export.Success.Text", sfd.FileName),
                        ControlAppearance.Success, new SymbolIcon(SymbolRegular.Checkmark24), TimeSpan.FromSeconds(10));
                }
                catch (Exception)
                {
                    Log.WriteLog([_window.User.Email, TranslationSource.T("Error"), sfd.FileName], LogType.ExportUsersCSV);
                    _window.RootSnackbarService.Show(TranslationSource.T("Errors.Error"),
                        TranslationSource.T("Export.Error.Text"),
                        ControlAppearance.Danger, new SymbolIcon(SymbolRegular.ErrorCircle24), TimeSpan.FromSeconds(10));
                }
            }
        }


    }

    /// <summary>
    /// Converter to transform boolean values to status text.
    /// Converts IsDeleted property to "Active" or "Deleted" display text.
    /// </summary>
    public class BoolToStatusConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isDeleted)
            {
                return isDeleted ? TranslationSource.T("ProfilePage.Deleted") : TranslationSource.T("ProfilePage.Active");
            }

            return "Unknown";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string status)
            {
                return status == TranslationSource.T("ProfilePage.Deleted");
            }

            return false;
        }
    }

    /// <summary>
    /// Converter to transform boolean values to visibility.
    /// Used to show or hide UI elements based on a boolean value and parameter.
    /// </summary>
    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isDeleted && bool.TryParse(parameter?.ToString(), out bool isDeletedParam))
            {
                return isDeleted == isDeletedParam ? Visibility.Visible : Visibility.Collapsed;
            }
            return Visibility.Collapsed;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Visibility visibility)
            {
                return visibility == Visibility.Visible;
            }
            return false;
        }
    }

    /// <summary>
    /// Converter to show or hide UI elements based on a user's role.
    /// Specifically shows elements only for users with the "Client" role.
    /// </summary>
    public class RoleToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string role && role == "Client")
            {
                return Visibility.Visible;
            }
            return Visibility.Collapsed;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Visibility visibility)
            {
                return visibility == Visibility.Visible ? parameter : null;
            }
            return null;
        }
    }
}

