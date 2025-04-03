using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Linq;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.Themes;
using Microsoft.Win32;
using SkiaSharp;
using Wpf.Ui;
using Wpf.Ui.Controls;
using MessageBox = Wpf.Ui.Controls.MessageBox;
using System.Threading.Tasks;
using EventMasterAdmin.Models;

namespace EventMasterAdmin
{
    /// <summary>
    /// Main application window for the EventMaster Admin application.
    /// Manages navigation, theme settings, API clients, and user session.
    /// Acts as the container for all pages and maintains application state.
    /// </summary>
    public partial class MainWindow : INotifyPropertyChanged
    {
        /// <summary>
        /// Gets or sets the application's base path.
        /// </summary>
        public static string EventMasterAdminPath { get; set; } = "";

        /// <summary>
        /// Gets the root snackbar service for displaying notifications.
        /// </summary>
        public SnackbarService RootSnackbarService { get; private set; }

        private bool _darkMode;

        /// <summary>
        /// Gets or sets whether the application is in dark mode.
        /// Changes the application theme and persists the setting.
        /// </summary>
        public bool DarkMode
        {
            get => _darkMode;
            set
            {
                _darkMode = value;

                Wpf.Ui.Appearance.ApplicationThemeManager.Apply(
                    _darkMode ? Wpf.Ui.Appearance.ApplicationTheme.Dark : Wpf.Ui.Appearance.ApplicationTheme.Light,
                    WindowBackdropType.None
                );
                LiveCharts.Configure(config =>
                {
                    if (_darkMode) config.AddDarkTheme(theme => theme.Colors = ColorPalletes.MaterialDesign500);
                    else
                    {
                        config.AddLightTheme();
                        config.LegendTextPaint = new SolidColorPaint(new SKColor(35, 35, 35));
                    }
                });

                Registry.SetValue(SETTINGS_KEY, "darkMode", _darkMode);

                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(DarkMode)));
            }
        }

        /// <summary>
        /// Registry key for storing application settings.
        /// </summary>
        public const string SETTINGS_KEY = @"HKEY_CURRENT_USER\SOFTWARE\EventMaster\EventMasterAdmin\";

        private IEnumerable originalBreadcrumbs = null!;


        /// <summary>
        /// Event raised when a property value changes.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        private readonly AuthApiClient _authClient;
        private readonly AdminApiClient _adminClient;
        private readonly ActivityTrackingService _activityService;
        private readonly string _apiBaseUrl = "https://localhost:7204";

        public AuthApiClient AuthClient { get => _authClient; }
        public AdminApiClient AdminClient { get => _adminClient; }
        public UserProfile User { get; set; } = null!;

        /// <summary>
        /// Initializes a new instance of the MainWindow class.
        /// Sets up services, API clients, and event handlers.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();

            RootSnackbarService = new SnackbarService();
            RootSnackbarService.SetSnackbarPresenter(RootSnackbarPresenter);

            var dialogService = new ContentDialogService();
            dialogService.SetDialogHost(RootContentDialog);

            _authClient = new AuthApiClient(_apiBaseUrl);
            _adminClient = new AdminApiClient(_apiBaseUrl, AuthClient);
            _activityService = new ActivityTrackingService(_apiBaseUrl);

            Loaded += MainWindow_Loaded;
            Log.WriteLog([], LogType.OpenApplication);
        }

        /// <summary>
        /// Toggles the enabled state of navigation items based on authentication status.
        /// Shows or hides authentication-specific navigation items.
        /// </summary>
        /// <param name="toAuth">If true, enables authentication navigation; otherwise, enables app navigation.</param>
        public void ToggleEnableNavigationItems(bool toAuth = true)
        {
            List<object> menuItems = RootNavigation.FooterMenuItems.Cast<object>().ToList().Concat(RootNavigation.MenuItems.Cast<object>()).ToList();
            foreach (object? item in menuItems)
            {
                if (item is NavigationViewItem navItem && navItem.Tag is not "alwaysEnabled")
                {
                    bool toEnable = toAuth && navItem.Tag is "authenticationNav" || !toAuth && navItem.Tag is not "authenticationNav";
                    navItem.IsEnabled = toEnable;
                    if (navItem.Tag is "authenticationNav")
                    {
                        navItem.Visibility = toAuth ? Visibility.Visible : Visibility.Collapsed;
                    }
                    if (toEnable)
                        navItem.ClearValue(NavigationViewItem.ForegroundProperty);
                    else
                        navItem.Foreground = new SolidColorBrush(Colors.Gray);
                }
            }
        }

        /// <summary>
        /// Enables or disables all navigation items.
        /// Used during loading or processing operations.
        /// </summary>
        /// <param name="IsEnabled">Whether to enable or disable navigation items.</param>
        public void ToggleAllNavigationItems(bool IsEnabled)
        {
            List<object> menuItems = RootNavigation.FooterMenuItems.Cast<object>().ToList().Concat(RootNavigation.MenuItems.Cast<object>()).ToList();
            foreach (object? item in menuItems)
            {
                if (item is NavigationViewItem navItem && navItem.Tag is not "alwaysEnabled")
                {
                    navItem.IsEnabled = IsEnabled;
                    if (IsEnabled)
                        navItem.ClearValue(NavigationViewItem.ForegroundProperty);
                    else
                        navItem.Foreground = new SolidColorBrush(Colors.Gray);
                }
            }
        }

        /// <summary>
        /// Handles the window loaded event.
        /// Applies saved settings for theme and language, and navigates to the loading page.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            bool savedDarkMode = Registry.GetValue(SETTINGS_KEY, "darkMode", false) is "True";
            DarkMode = savedDarkMode;

            object? languageSetting = Registry.GetValue(SETTINGS_KEY, "language", "hu-HU");
            if (languageSetting is string savedLanguage)
            {
                TranslationSource.Instance.CurrentCulture = new CultureInfo(savedLanguage);
            }
            else
            {
                TranslationSource.Instance.CurrentCulture = new CultureInfo("hu-HU");
            }

            RootNavigation.Navigated += RootNavigationOnNavigated;

            originalBreadcrumbs = BreadcrumbBar.ItemsSource;

            RootNavigation.Navigate(typeof(LoadingPage));
            RootNavigation.ClearJournal();
        }

        /// <summary>
        /// Handles navigation events.
        /// Updates breadcrumbs and header controls when navigation occurs.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="args">The navigation event data.</param>
        private void RootNavigationOnNavigated(NavigationView sender, NavigatedEventArgs args)
        {
            BreadcrumbBar.ItemsSource = originalBreadcrumbs;

            if (args.Page is CustomPage page && page.HeaderControls.Any())
            {
                icHeaderControls.ItemsSource = page.HeaderControls;
            }
            else
            {
                icHeaderControls.ItemsSource = null;
            }
        }

        /// <summary>
        /// Handles the window closed event.
        /// Logs application closure.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void FluentWindow_Closed(object sender, EventArgs e)
        {
            Log.WriteLog([], LogType.CloseApplication);
        }
    }
}