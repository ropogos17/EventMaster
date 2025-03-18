using EventMasterAdmin.Models;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using Wpf.Ui.Controls;

namespace EventMasterAdmin
{
    /// <summary>
    /// Interaction logic for AddNewEventTypePage.xaml
    /// </summary>
    public partial class AddNewEventTypePage
    {
        private readonly MainWindow _window;
        private EventType EventType = null!;
        private User User = null!;

        public AddNewEventTypePage()
        {
            InitializeComponent();

            _window = (MainWindow)Application.Current.MainWindow!;
            Loaded += AddNewEventTypePage_Loaded;
        }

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
        /// Saves the new program to the EventMasterAdmin.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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