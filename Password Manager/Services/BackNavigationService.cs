using Microsoft.UI.Xaml.Controls;

namespace Password_Manager.Services;

// Conecta la flecha de la barra de título con la sección que esté abierta.
public static class BackNavigationService
{
    // El Frame de la sección actual, o null si la sección no tiene "atrás".
    private static Frame? _frame;

    // Avisa a la ventana para que muestre u oculte la flecha.
    public static event Action? Changed;

    public static bool CanGoBack => _frame?.CanGoBack == true;

    // La sección se anuncia al abrirse.
    public static void Register(Frame frame)
    {
        _frame = frame;
        Refresh();
    }

    // La sección se retira al cerrarse.
    public static void Unregister(Frame frame)
    {
        // Solo si sigue siendo la actual, para no borrar a la que llegó después.
        if (_frame != frame) return;

        _frame = null;
        Refresh();
    }

    // Se llama cuando cambia la pantalla dentro de la sección.
    public static void Refresh() => Changed?.Invoke();

    public static void GoBack()
    {
        if (CanGoBack) _frame!.GoBack();
    }
}
