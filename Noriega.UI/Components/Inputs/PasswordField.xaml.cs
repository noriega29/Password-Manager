using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;

namespace Noriega.UI.Components.Inputs;

// Campo de contraseña con un ojito propio: siempre visible, se alterna con un clic
// y la contraseña se vuelve a ocultar sola cuando el usuario sale del campo.
public sealed partial class PasswordField : UserControl
{
    private readonly PointerEventHandler _outsideClickHandler;
    private UIElement? _root;

    public PasswordField()
    {
        InitializeComponent();

        _outsideClickHandler = Root_PointerPressed;

        // Si el control sale de la pantalla con la contraseña visible, hay que dejar de escuchar.
        Unloaded += (_, _) => StopListeningForOutsideClicks();
    }

    // Se dispara cada vez que cambia la contraseña escrita.
    public event RoutedEventHandler? PasswordChanged;

    public string Header
    {
        get => HeaderRun.Text;
        set
        {
            HeaderRun.Text = value;
            HeaderText.Visibility = string.IsNullOrEmpty(value) ? Visibility.Collapsed : Visibility.Visible;
        }
    }

    // Muestra un asterisco rojo junto al encabezado.
    public bool IsRequired
    {
        get => RequiredRun.Text.Length > 0;
        set => RequiredRun.Text = value ? "*" : string.Empty;
    }

    public string PlaceholderText
    {
        get => InnerBox.PlaceholderText;
        set => InnerBox.PlaceholderText = value;
    }

    public string Password
    {
        get => InnerBox.Password;
        set
        {
            InnerBox.Password = value;
            UpdateRevealButton(); // El evento puede no llegar si la pantalla aún está cargando.
        }
    }

    // Pone el cursor dentro del campo. Se usa este método y no Focus(), que enfocaría el contenedor.
    public bool FocusInput(FocusState state = FocusState.Programmatic)
    {
        return InnerBox.Focus(state);
    }

    private void InnerBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        UpdateRevealButton();
        PasswordChanged?.Invoke(this, e);
    }

    // El ojito solo se ve si hay algo que mostrar.
    private void UpdateRevealButton()
    {
        bool hasPassword = !string.IsNullOrEmpty(InnerBox.Password);

        RevealButton.Visibility = hasPassword ? Visibility.Visible : Visibility.Collapsed;

        if (!hasPassword)
        {
            SetRevealed(false);
        }
    }

    // Un clic en el encabezado pone el cursor en el campo.
    private void HeaderText_Tapped(object sender, TappedRoutedEventArgs e)
    {
        InnerBox.Focus(FocusState.Pointer);
    }

    private void RevealButton_Click(object sender, RoutedEventArgs e)
    {
        SetRevealed(InnerBox.PasswordRevealMode == PasswordRevealMode.Hidden);
    }

    // La contraseña se oculta sola al salir del campo o del botón (por ejemplo, con Tab).
    private void InnerBox_LostFocus(object sender, RoutedEventArgs e)
    {
        SetRevealed(false);
    }

    private void RevealButton_LostFocus(object sender, RoutedEventArgs e)
    {
        SetRevealed(false);
    }

    private void SetRevealed(bool revealed)
    {
        InnerBox.PasswordRevealMode = revealed ? PasswordRevealMode.Visible : PasswordRevealMode.Hidden;

        EyeIcon.Visibility = revealed ? Visibility.Collapsed : Visibility.Visible;
        EyeSlashIcon.Visibility = revealed ? Visibility.Visible : Visibility.Collapsed;

        string text = revealed ? "Ocultar contraseña" : "Mostrar contraseña";

        ToolTipService.SetToolTip(RevealButton, text);
        AutomationProperties.SetName(RevealButton, text);

        // Mientras la contraseña está visible, cualquier clic fuera del control la oculta.
        if (revealed)
        {
            ListenForOutsideClicks();
        }
        else
        {
            StopListeningForOutsideClicks();
        }
    }

    private void ListenForOutsideClicks()
    {
        if (_root is not null || XamlRoot?.Content is not UIElement root) return;

        _root = root;

        // handledEventsToo: true => también recibe los clics que otro control ya "gestionó".
        _root.AddHandler(PointerPressedEvent, _outsideClickHandler, handledEventsToo: true);
    }

    private void StopListeningForOutsideClicks()
    {
        if (_root is null) return;

        _root.RemoveHandler(PointerPressedEvent, _outsideClickHandler);
        _root = null;
    }

    private void Root_PointerPressed(object sender, PointerRoutedEventArgs e)
    {
        if (!IsInsideThisControl(e.OriginalSource as DependencyObject))
        {
            SetRevealed(false);
        }
    }

    // Sube por el árbol de la pantalla desde el elemento pulsado para ver si pertenece a este control.
    private bool IsInsideThisControl(DependencyObject? element)
    {
        while (element is not null)
        {
            if (ReferenceEquals(element, this)) return true;

            element = VisualTreeHelper.GetParent(element);
        }

        return false;
    }
}
