using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using Wpf.Ui.Controls;
using TextBlock = Wpf.Ui.Controls.TextBlock;

namespace EventMasterAdmin.Controls;

/// <summary>
/// A customizable card control that displays content with an optional icon, title, and description.
/// Provides a styled container for content with a consistent appearance throughout the application.
/// Can be used as a container in XAML by placing content directly inside the element.
/// </summary>
[ContentProperty(nameof(Content))]
public class CustomCard : Control
{
    static CustomCard()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(CustomCard), new FrameworkPropertyMetadata(typeof(CustomCard)));
    }

    /// <summary>
    /// Called when the template is applied to the control.
    /// Handles visibility of the description element based on whether Description is set.
    /// </summary>
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        if (Description == null)
        {
            var descriptionElement = GetTemplateChild("desc");
            if (descriptionElement is TextBlock descriptionTextBlock)
            {
                descriptionTextBlock.Visibility = Visibility.Collapsed;
            }
        }
    }

    /// <summary>
    /// Dependency property for the Icon displayed in the card.
    /// </summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(nameof(Icon),
        typeof(IconElement), typeof(CustomCard), new PropertyMetadata(null));

    /// <summary>
    /// Gets or sets the icon displayed in the card.
    /// </summary>
    public IconElement? Icon
    {
        get => (IconElement?)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>
    /// Dependency property for the Title displayed in the card.
    /// </summary>
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(nameof(Title), typeof(string),
        typeof(CustomCard), new PropertyMetadata(default(string)));

    /// <summary>
    /// Gets or sets the title text displayed in the card.
    /// </summary>
    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>
    /// Dependency property for the Description displayed in the card.
    /// </summary>
    public static readonly DependencyProperty DescriptionProperty = DependencyProperty.Register(nameof(Description),
        typeof(string), typeof(CustomCard), new PropertyMetadata(default(string)));

    /// <summary>
    /// Gets or sets the description text displayed in the card.
    /// If null, the description element will be collapsed.
    /// </summary>
    public string? Description
    {
        get => (string?)GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    /// <summary>
    /// Dependency property for the Content displayed in the card.
    /// </summary>
    public static readonly DependencyProperty ContentProperty =
        DependencyProperty.Register(nameof(Content), typeof(object), typeof(CustomCard));

    /// <summary>
    /// Gets or sets the main content displayed in the card.
    /// </summary>
    public object Content
    {
        get => GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }

    /// <summary>
    /// Dependency property for the Background brush of the card.
    /// </summary>
    public static readonly DependencyProperty BackgroundProperty = DependencyProperty.Register(nameof(Background),
        typeof(Brush), typeof(CustomCard), new PropertyMetadata(default(Brush)));

    /// <summary>
    /// Gets or sets the background brush used to paint the card.
    /// </summary>
    public Brush Background
    {
        get => (Brush)GetValue(BackgroundProperty);
        set => SetValue(BackgroundProperty, value);
    }
}