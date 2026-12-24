using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;

namespace Noriega.UI.Components.Navigation;

// Pone a una opción de menú su ícono normal, o el relleno cuando está abierta.
public static class NavigationIcon
{
    public static readonly DependencyProperty NormalProperty =
        DependencyProperty.RegisterAttached(
            "Normal", typeof(string), typeof(NavigationIcon),
            new PropertyMetadata(null, OnIconChanged));

    public static readonly DependencyProperty FilledProperty =
        DependencyProperty.RegisterAttached(
            "Filled", typeof(string), typeof(NavigationIcon),
            new PropertyMetadata(null, OnIconChanged));

    // Recuerda si ya estamos vigilando la opción, para no hacerlo dos veces.
    private static readonly DependencyProperty IsTrackedProperty =
        DependencyProperty.RegisterAttached(
            "IsTracked", typeof(bool), typeof(NavigationIcon),
            new PropertyMetadata(false));

    public static string GetNormal(DependencyObject item) => (string)item.GetValue(NormalProperty);
    public static void SetNormal(DependencyObject item, string value) => item.SetValue(NormalProperty, value);

    public static string GetFilled(DependencyObject item) => (string)item.GetValue(FilledProperty);
    public static void SetFilled(DependencyObject item, string value) => item.SetValue(FilledProperty, value);

    private static void OnIconChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        if (sender is not NavigationViewItem item) return;

        if (!(bool)item.GetValue(IsTrackedProperty))
        {
            item.SetValue(IsTrackedProperty, true);

            // Avisa cada vez que la opción se abre o se cierra.
            item.RegisterPropertyChangedCallback(
                NavigationViewItemBase.IsSelectedProperty, (_, _) => Update(item));
        }

        Update(item);
    }

    private static void Update(NavigationViewItem item)
    {
        string data = item.IsSelected ? GetFilled(item) : GetNormal(item);

        if (string.IsNullOrWhiteSpace(data)) return;

        // Convierte el texto del ícono en un dibujo.
        var geometry = (Geometry)XamlBindingHelper.ConvertValue(typeof(Geometry), data);

        item.Icon = new PathIcon { Data = geometry };
    }
}
