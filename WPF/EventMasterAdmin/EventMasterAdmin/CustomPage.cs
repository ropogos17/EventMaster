using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace EventMasterAdmin;

/// <summary>
/// Base class for all pages in the EventMaster admin application.
/// Provides common functionality such as header controls and title management.
/// Maintains a reference to the main window for easy access from derived pages.
/// </summary>
public class CustomPage : Page
{
    /// <summary>
    /// Reference to the main application window.
    /// </summary>
    protected readonly MainWindow _window;

    /// <summary>
    /// Dependency property for header controls.
    /// Allows pages to add custom controls to the header area.
    /// </summary>
    public static readonly DependencyProperty HeaderControlsProperty =
        DependencyProperty.Register(
            nameof(HeaderControls),
            typeof(ObservableCollection<UIElement>),
            typeof(CustomPage),
            new PropertyMetadata(null));

    /// <summary>
    /// Initializes a new instance of the CustomPage class.
    /// Sets up the reference to the main window and initializes header controls.
    /// </summary>
    protected CustomPage()
    {
        _window = (MainWindow)Application.Current.MainWindow!;
        SetValue(HeaderControlsProperty, new ObservableCollection<UIElement>());
    }


    /// <summary>
    /// Gets or sets the collection of UI elements displayed in the page header.
    /// </summary>
    public ObservableCollection<UIElement> HeaderControls
    {
        get => (ObservableCollection<UIElement>)GetValue(HeaderControlsProperty);
        set => SetValue(HeaderControlsProperty, value);
    }

    /// <summary>
    /// Changes the title displayed in the breadcrumb navigation for this page.
    /// Updates the last item in the breadcrumb path with the new title.
    /// </summary>
    /// <param name="title">The new title to display.</param>
    protected void ChangeTitle(string title)
    {
        ObservableCollection<object> newItemSource = new((IEnumerable<object>)_window.BreadcrumbBar.ItemsSource);
        newItemSource.RemoveAt(newItemSource.Count - 1);
        newItemSource.Add(new CustomBreadcrumbItem(title));
        _window.BreadcrumbBar.ItemsSource = newItemSource;
    }
}

/// <summary>
/// Represents an item in the breadcrumb navigation.
/// Wraps a title string for display in the navigation bar.
/// </summary>
internal class CustomBreadcrumbItem(string title)
{
    public object Content { get; set; } = title;
}