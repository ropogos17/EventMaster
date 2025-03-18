using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using EventMasterAdmin.Controls;
using EventMasterAdmin.Models;
using LiveChartsCore;
using LiveChartsCore.Kernel;
using LiveChartsCore.SkiaSharpView.Painting;
using Wpf.Ui.Controls;
using Button = Wpf.Ui.Controls.Button;
using MenuItem = Wpf.Ui.Controls.MenuItem;
using MessageBox = Wpf.Ui.Controls.MessageBox;
using MessageBoxResult = Wpf.Ui.Controls.MessageBoxResult;
using TextBlock = Wpf.Ui.Controls.TextBlock;

namespace EventMasterAdmin
{
	public partial class EventTypesPage
	{
		private UserProfile _user;
        private List<EventType> EventTypes = null!;
		private EventTypesPageSort sort = EventTypesPageSort.Name;

		public EventTypesPage()
		{
			InitializeComponent();
			LoadData();

			_window.PropertyChanged += _window_PropertyChanged;
		}

		/// <summary>
		/// Updates charts if window loaded
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private async void _window_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
		{
			if (e.PropertyName == nameof(MainWindow.DarkMode))
			{
			}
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
		}

		/// <summary>
		/// Loading the programs of the EventMasterAdmin
		/// </summary>
		private async void LoadData()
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
            var userRes = await _window.AuthClient.GetUserProfileAsync();
            if (userRes.User != null)
                _user = userRes.User;
			else
			{
                _window.RootSnackbarService.Show("Error", "You are not authorized to view this page.", ControlAppearance.Danger,
                    new SymbolIcon(SymbolRegular.Warning24), TimeSpan.FromSeconds(10));
                _window.RootNavigation.Navigate(typeof(LoginPage));
                _window.ToggleEnableNavigationItems(true);
                _window.RootNavigation.ClearJournal();
                return;
            }

            EventTypes = [];
			try
			{
				var res = await _window.AdminClient.GetEventTypesAsync();
                EventTypes = res.EventTypes;
			}
			catch (Exception)
			{
				_window.RootSnackbarService.Show(TranslationSource.T("Errors.Error"), TranslationSource.T("Errors.EventTypeLoadError"), ControlAppearance.Danger,
					new SymbolIcon(SymbolRegular.Warning24), TimeSpan.FromSeconds(10));
			}
			UpdateFiltering();
		}

		internal enum EventTypesPageSort
		{
			Name,
			EventCount
		}

		/// <summary>
		/// Updates the filtering of the programs
		/// </summary>
		/// <exception cref="NotImplementedException">If filtering is not implemented</exception>
		private void UpdateFiltering()
		{
			IEnumerable<EventType> filtered = [.. EventTypes];

			filtered = filtered.Where(x =>
				tbFilter.Text == "" ||
				x.Name.Contains(tbFilter.Text, StringComparison.InvariantCultureIgnoreCase));

			filtered = sort switch
			{
				EventTypesPageSort.Name => filtered.OrderBy(x => x.Name),
				EventTypesPageSort.EventCount => filtered.OrderBy(x => x.EventCount),
				_ => throw new NotImplementedException(),
			};

			if (MenuItemSortOrder.IsChecked)
				filtered = filtered.Reverse();

			icEventTypes.ItemsSource = filtered;
		}

		/// <summary>
		/// Opens the AddNewEventTypePage
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void MenuItemNew_Click(object sender, RoutedEventArgs e)
		{
			_window.RootNavigation.NavigateWithHierarchy(typeof(AddNewEventTypePage));
		}

		/// <summary>
		/// Opens the ModifyProgramPage based on the program
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void btnEdit_Click(object sender, RoutedEventArgs e)
		{
			e.Handled = true;

			var card = (Button)sender;
			var eventType = (EventType)card.DataContext;
			_window.RootNavigation.NavigateWithHierarchy(typeof(AddNewEventTypePage), eventType);
		}

		/// <summary>
		/// Shuts down the program
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private async void btnDelete_Click(object sender, RoutedEventArgs e)
		{
			e.Handled = true;

			var card = (Button)sender;
			var eventType = (EventType)card.DataContext;

			string? eventTypeName = null;

			if (eventType.EventCount > 0)
			{
				if (EventTypes.Count == 1)
				{
					_window.RootSnackbarService.Show(TranslationSource.T("Errors.Error"), 
						TranslationSource.Instance.WithParam("Errors.OneEventTypeDeleteError", eventType.Name), ControlAppearance.Danger,
						new SymbolIcon(SymbolRegular.Warning24), TimeSpan.FromSeconds(10));
					return;
				}

				StackPanel msgContent = new()
				{
					MinHeight = 100,
					MaxWidth = 500,
				};

				TextBlock tbMessage = new()
				{
					Text = TranslationSource.T("DeleteEventType.DeleteMessage"),
					FontSize = 16,
					FontWeight = FontWeights.Bold,
					Width = 400,
					TextAlignment = TextAlignment.Center,
					TextWrapping = TextWrapping.Wrap,
				};

				ComboBox cbOtherEventTypes = new()
				{
					ItemsSource = EventTypes.Where(x => x.Id != eventType.Id).OrderBy(x => x.Name),
					DisplayMemberPath = "Name",
					SelectedValuePath = "Id",
					SelectedIndex = 0,
					HorizontalAlignment = HorizontalAlignment.Center,
					MaxWidth = 300,
					Background = this.Background,
				};

				CustomCard customCard = new()
				{
					Title = TranslationSource.T("Menu.EventTypes"),
					Content = cbOtherEventTypes,
					Background = new SolidColorBrush(new Color { A = 30, R = 0, G = 140, B = 255 }),
					Margin = new Thickness(0, 15, 0, 10),
				};

				msgContent.Children.Add(tbMessage);
				msgContent.Children.Add(customCard);

				var messageBox = new MessageBox()
				{
					Title = TranslationSource.T("Alert"),
					Content = msgContent,
					PrimaryButtonText = TranslationSource.T("Delete"),
					CloseButtonText = TranslationSource.T("Cancel"),
					PrimaryButtonAppearance = ControlAppearance.Danger,
				};

				MessageBoxResult result = await messageBox.ShowDialogAsync();
				if (result != MessageBoxResult.Primary)
					return;
				eventTypeName = (cbOtherEventTypes.SelectedItem as EventType)?.Name;
			}


			try
			{
				var res = await _window.AdminClient.RemoveEventTypeAsync(eventType, eventTypeName);
				if (res != null)
				{
					_window.RootSnackbarService.Show(TranslationSource.T("Success"), TranslationSource.T("Success.EventTypeDeleted"), ControlAppearance.Success,
						new SymbolIcon(SymbolRegular.Checkmark24), TimeSpan.FromSeconds(10));
				}
			}
			catch (Exception)
			{
				_window.RootSnackbarService.Show(TranslationSource.T("Errors.Error"), TranslationSource.T("Errors.EventTypeDeleteError"), ControlAppearance.Danger,
					new SymbolIcon(SymbolRegular.Warning24), TimeSpan.FromSeconds(10));
			}
			finally
			{
				LoadData();
			}
		}

		/// <summary>
		/// Filter updating
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void tbFilter_TextChanged(object sender, TextChangedEventArgs e)
		{
			UpdateFiltering();
		}

		/// <summary>
		/// Sorting the menu items by program name
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void MenuItemSort_Click(object sender, RoutedEventArgs e)
		{
			foreach (object item in MenuItemSort.Items)
			{
				if (item is MenuItem { Tag: not null } otherItem)
				{
					otherItem.FontWeight = FontWeights.Normal;
				}
			}

			MenuItem menuItem = (MenuItem)sender;
			menuItem.FontWeight = FontWeights.Bold;

			sort = (EventTypesPageSort)Enum.Parse(typeof(EventTypesPageSort), (string)menuItem.Tag);
			UpdateFiltering();
		}

		/// <summary>
		/// Sorting the menu items by program name
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void MenuItemSortOrder_Click(object sender, RoutedEventArgs e)
		{
			UpdateFiltering();
		}
	}
}