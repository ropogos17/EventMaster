using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace EventMasterAdmin
{
    /// <summary>
    /// Settings page for configuring application preferences.
    /// Provides options for changing language and toggling dark mode.
    /// Persists settings using the Windows Registry.
    /// </summary>
    public partial class SettingsPage
    {
        /// <summary>
        /// Initializes a new instance of the SettingsPage class.
        /// Sets up the UI with current settings values and event handlers.
        /// </summary>
        public SettingsPage()
        {
            InitializeComponent();

            int index = cbLanguage.Items.Cast<ComboBoxItem>().ToList()
                .FindIndex(x => x.Tag.ToString() == TranslationSource.Instance.CurrentCulture.Name);
            cbLanguage.SelectedIndex = index == -1 ? 0 : index;
            cbLanguage.SelectionChanged += cbLanguage_SelectionChanged;

            tsDarkmode.IsChecked = _window.DarkMode;
        }


        /// <summary>
        /// Handles the language selection change event.
        /// Updates the application's current culture and persists the setting.
        /// Updates the page title to reflect the new language.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void cbLanguage_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string newLanguage = (string)((ComboBoxItem)cbLanguage.SelectedItem).Tag;
            TranslationSource.Instance.CurrentCulture = new CultureInfo(newLanguage);

            Registry.SetValue(MainWindow.SETTINGS_KEY, "language", newLanguage);

            ChangeTitle(TranslationSource.T("Settings.Title"));
        }

        /// <summary>
        /// Handles the dark mode toggle click event.
        /// Updates the application's theme setting based on the toggle state.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void tsDarkmode_Click(object sender, RoutedEventArgs e)
        {
            _window.DarkMode = tsDarkmode.IsChecked == true;
        }
    }
}