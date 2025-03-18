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
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : INotifyPropertyChanged
    {
        public static string EventMasterAdminPath { get; set; } = "";

        public SnackbarService RootSnackbarService { get; private set; }

        private bool _darkMode;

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


        public const string SETTINGS_KEY = @"HKEY_CURRENT_USER\SOFTWARE\EventMaster\EventMasterAdmin\";

        private IEnumerable originalBreadcrumbs = null!;

        public event PropertyChangedEventHandler? PropertyChanged;

        private readonly AuthApiClient _authClient;
        private readonly AdminApiClient _adminClient;
        private readonly ActivityTrackingService _activityService;
        private readonly string _apiBaseUrl = "https://localhost:7204";

        public AuthApiClient AuthClient { get => _authClient; }
        public AdminApiClient AdminClient { get => _adminClient; }
        public UserProfile User { get; set; } = null!;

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
        /// Refreshes the label that shows the path of the currently loaded EventMasterAdmin
        /// </summary>
        public void RefreshLblPath()
        {
            //lblPath.Text = Path.GetFileName(EventMasterAdminPath);
            //loadNavItem.Content = TranslationSource.T("Menu.LoadAnother");
        }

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
        /// If MainWindow loaded sets light or dark mode then switches to the last opened EventMasterAdmin
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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
        /// Sets the header controls and the breadcrumbs for the current page
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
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
        /// Closes the program
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FluentWindow_Closed(object sender, EventArgs e)
        {
            Log.WriteLog([], LogType.CloseApplication);
        }

        /// <summary>
        /// Opening file explorer at the EventMasterAdmin path with mouse
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void LblPath_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (EventMasterAdminPath != "")
            {
                System.Diagnostics.Process.Start("explorer.exe", EventMasterAdminPath);
            }
        }

        /// <summary>
        /// Opening file explorer at the EventMasterAdmin path with keyboard
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void LblPath_OnKeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key is Key.Enter or Key.Space && EventMasterAdminPath != "")
            {
                System.Diagnostics.Process.Start("explorer.exe", EventMasterAdminPath);
            }
        }
    }
}