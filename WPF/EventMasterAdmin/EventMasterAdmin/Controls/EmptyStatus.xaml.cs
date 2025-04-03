using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace EventMasterAdmin.Controls;

/// <summary>
/// A control that displays an empty state with icon, title, and description.
/// Used to provide feedback when a container has no items or when data is not available.
/// Supports click interaction to trigger related actions.
/// </summary>
public partial class EmptyStatus
{
    /// <summary>
    /// Initializes a new instance of the EmptyStatus control.
    /// </summary>
    public EmptyStatus()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Dependency property for the Title displayed in the empty status.
    /// </summary>
    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(EmptyStatus), new PropertyMetadata("Title"));

    /// <summary>
    /// Gets or sets the title text displayed in the empty status.
    /// Default value is "Title".
    /// </summary>
    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>
    /// Dependency property for the Description displayed in the empty status.
    /// </summary>
    public static readonly DependencyProperty DescriptionProperty =
        DependencyProperty.Register(nameof(Description), typeof(string), typeof(EmptyStatus), new PropertyMetadata(""));

    /// <summary>
    /// Gets or sets the description text displayed in the empty status.
    /// Default value is an empty string.
    /// </summary>
    public string Description
    {
        get => (string)GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    /// <summary>
    /// Dependency property for the Icon displayed in the empty status.
    /// </summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(nameof(Icon),
        typeof(string), typeof(EmptyStatus), new PropertyMetadata(""));

    /// <summary>
    /// Gets or sets the icon displayed in the empty status.
    /// The value should be a string representing the icon to display.
    /// Default value is an empty string.
    /// </summary>
    public string Icon
    {
        get => (string)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>
    /// Delegate for handling click events on the empty status control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">Event data.</param>
    public delegate void StatusClickHandler(object sender, EventArgs e);

    /// <summary>
    /// Event raised when the empty status control is clicked.
    /// </summary>
    public event StatusClickHandler? Click;

    /// <summary>
    /// Handles the mouse left button up event to trigger the Click event.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">Event data.</param>
    private void EmptyStatus_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        Click?.Invoke(this, EventArgs.Empty);
    }
}