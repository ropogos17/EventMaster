using EventMasterAdmin.Models;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using Wpf.Ui.Controls;

namespace EventMasterAdmin
{
    /// <summary>
    /// Page for adding new event types or modifying existing ones in the EventMaster system.
    /// Provides input validation and API integration for event type management.
    /// Supports both creation mode (when no event type is provided) and edit mode (when an event type is provided).
    /// </summary>
    public partial class AddNewEventTypePage
    {
        private readonly MainWindow _window;
        private EventType EventType = null!;
        private User User = null!;

        /// <summary>
        /// Initializes a new instance of the AddNewEventTypePage class.
        /// Sets up event handlers and references to the main application window.
        /// </summary>
        public AddNewEventTypePage()
        {
            InitializeComponent();

            _window = (MainWindow)Application.Current.MainWindow!;
            Loaded += AddNewEventTypePage_Loaded;
        }

        /// <summary>
        /// Handles the page load event.
        /// Configures the UI based on whether the page is in creation or edit mode.
        /// If in edit mode, populates the form with the existing event type data.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private async void AddNewEventTypePage_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is not EventType eventType)
            {
                return;
            }
            EventType = eventType;
            //User = await _window.AdminClient.GetUserAsync();
            btnSave.Content = TranslationSource.T("Update");
            ChangeTitle(TranslationSource.Instance.WithParam("ModifyEventTypesPage.Title", EventType.Name));
            tbEventTypeName.Text = EventType.Name;
        }

        /// <summary>
        /// Handles the save button click event.
        /// Validates user input and calls the appropriate API method to create or update an event type.
        /// Provides user feedback through notifications and navigates back on success.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private async void btnSave_Click(object sender, RoutedEventArgs e)
        {
            tbEventTypeName.Text = tbEventTypeName.Text.Trim();
            tbEventTypeName.BorderBrush = (Brush)TextBox.BorderBrushProperty.DefaultMetadata.DefaultValue;
            if (string.IsNullOrEmpty(tbEventTypeName.Text))
            {
                _window.RootSnackbarService.Show(TranslationSource.T("Errors.Error"),
                    TranslationSource.T("Errors.MissingFields"), ControlAppearance.Danger,
                    new SymbolIcon(SymbolRegular.Warning24), TimeSpan.FromSeconds(10));
                tbEventTypeName.BorderBrush = new SolidColorBrush(Colors.Red);
                tbEventTypeName.Focus();
                return;
            }

            string newEventType = tbEventTypeName.Text.Trim();
            while (newEventType.Contains("  "))
                newEventType = newEventType.Replace("  ", " ");
            newEventType = char.ToUpper(newEventType[0]) + newEventType[1..];

            try
            {
                BaseResponse? res = null;
                if (EventType != null)
                {
                    res = await _window.AdminClient.ModifyEventTypeAsync(EventType, newEventType);
                }
                else
                {
                    res = await _window.AdminClient.AddEventTypeAsync(newEventType);
                }

                if (res is null || res.Type != "Success")
                    throw new Exception(res?.Message);

                _window.RootSnackbarService.Show(
                    TranslationSource.T("Success"),
                    TranslationSource.Instance.WithParam($"{(EventType != null ? "ModifyEventType" : "AddEventType")}.Success.Text", newEventType),
                    ControlAppearance.Success,
                    new SymbolIcon { Symbol = SymbolRegular.Checkmark24 },
                    TimeSpan.FromSeconds(10));
                _window.RootNavigation.GoBack();
            }
            catch (Exception ex)
            {
                _window.RootSnackbarService.Show(
                    TranslationSource.T("Errors.Error"),
                    string.IsNullOrEmpty(ex.Message) ? TranslationSource.Instance.WithParam($"{(EventType != null ? "ModifyEventType": "AddEventType")}.Error.Text", newEventType) : ex.Message,
                    ControlAppearance.Danger,
                    new SymbolIcon { Symbol = SymbolRegular.Warning24 },
                    TimeSpan.FromSeconds(10)
                );
                tbEventTypeName.Focus();
                return;
            }
        }
    }
}