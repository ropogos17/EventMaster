using System.ComponentModel;
using System.Globalization;
using System.Resources;
using System.Windows.Data;
using System.Windows.Markup;

namespace EventMasterAdmin
{
    /// <summary>
    /// Manages application translations and culture settings.
    /// Provides access to localized strings through a singleton instance.
    /// Notifies the UI when the culture changes to update translations.
    /// </summary>
    public class TranslationSource : INotifyPropertyChanged
    {
        private readonly ResourceManager _resourceManager;
        private CultureInfo _currentCulture;

        /// <summary>
        /// Gets the singleton instance of the TranslationSource.
        /// </summary>
        public static TranslationSource Instance { get; } = new();

        /// <summary>
        /// Gets or sets the current culture for translations.
        /// Updates the UI culture and notifies bindings when changed.
        /// </summary>
        public CultureInfo CurrentCulture
        {
            get => _currentCulture;
            set
            {
                if (!Equals(_currentCulture, value))
                {
                    _currentCulture = value;
                    CultureInfo.CurrentUICulture = value;
                    OnCurrentCultureChanged();
                }
            }
        }

        /// <summary>
        /// Private constructor to prevent external instantiation.
        /// Initializes the resource manager and sets the initial culture.
        /// </summary>
        private TranslationSource()
        {
            _resourceManager = new ResourceManager("EventMasterAdmin.Resources.Strings", typeof(TranslationSource).Assembly);
            _currentCulture = CultureInfo.CurrentUICulture;
        }

        /// <summary>
        /// Gets the translated string for the specified key.
        /// Returns a placeholder if the key is not found.
        /// </summary>
        /// <param name="key">The resource key to look up.</param>
        /// <returns>The translated string or a placeholder.</returns>
        public string this[string key]
            => _resourceManager.GetString(key, _currentCulture) ?? $"#{key}#";

        /// <summary>
        /// Gets a translated string with parameter substitution.
        /// Replaces {0}, {1}, etc. with the provided parameters.
        /// </summary>
        /// <param name="key">The resource key to look up.</param>
        /// <param name="vars">The values to substitute into the string.</param>
        /// <returns>The formatted translated string.</returns>
        public string WithParam(string key, params string[] vars)
        {
            string text = this[key];
            for (int i = 0; i < vars.Length; i++)
            {
                text = text.Replace("{" + i + "}", vars[i]);
            }

            return text;
        }

        /// <summary>
        /// Static helper method to get a translated string.
        /// </summary>
        /// <param name="key">The resource key to look up.</param>
        /// <returns>The translated string.</returns>
        public static string T(string key) => Instance[key];

        /// <summary>
        /// Event raised when a property value changes.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Called when the current culture is changed.
        /// Clears cached data and notifies all bindings to update.
        /// </summary>
        private void OnCurrentCultureChanged()
        {
            CultureInfo.CurrentCulture.ClearCachedData();
            CultureInfo.CurrentUICulture.ClearCachedData();
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
        }
    }


    /// <summary>
    /// XAML markup extension for dynamic translation binding.
    /// Binds to the TranslationSource instance to update when culture changes.
    /// </summary>
    public class TranslateExtension(string key) : MarkupExtension
    {
        /// <summary>
        /// Provides a binding to the translated resource.
        /// The binding updates when the culture changes.
        /// </summary>
        /// <param name="serviceProvider">The service provider for the markup extension.</param>
        /// <returns>A binding to the translated string.</returns>
        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            var binding = new Binding($"[{key}]")
            {
                Source = TranslationSource.Instance,
                Mode = BindingMode.OneWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            };
            return binding.ProvideValue(serviceProvider);
        }
    }

    /// <summary>
    /// XAML markup extension for static translation lookup.
    /// Gets the current translation without updating when culture changes.
    /// </summary>
    public class TranslateStaticExtension(string key) : MarkupExtension
    {
        /// <summary>
        /// Provides the current translated value for the key.
        /// </summary>
        /// <param name="serviceProvider">The service provider for the markup extension.</param>
        /// <returns>The translated string.</returns>
        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return TranslationSource.Instance[key];
        }
    }
}