using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Password_Manager.Services;
using Password_Manager.Views.Auth;

namespace Password_Manager.Views
{
    public sealed partial class CasilleroPage : Page
    {
        // Título del encabezado según la página que se esté mostrando.
        // Cada página nueva de Casillero agrega una línea aquí.
        private static readonly Dictionary<Type, string> Titles = new()
        {
            [typeof(LoginPage)] = "Inicia sesión",
            [typeof(RegisterPage)] = "Crear cuenta",
            [typeof(RecoverPage)] = "¿Olvidaste tu contraseña?",
            [typeof(ResetPasswordPage)] = "Crear nueva contraseña",
            [typeof(PlatformsPage)] = "Plataformas"
        };

        public CasilleroPage()
        {
            InitializeComponent();

            ShowPageForSession();

            // SessionChanged es un evento estático: vive tanto como la app.
            // Hay que dejar de escucharlo al salir; si no, cada visita a Casillero
            // dejaría una página "fantasma" escuchando y reaccionando.
            Loaded += (_, _) => SessionService.SessionChanged += OnSessionChanged;
            Unloaded += (_, _) => SessionService.SessionChanged -= OnSessionChanged;
        }

        // El aviso puede llegar desde un hilo de segundo plano (el inicio de sesión se ejecuta allí),
        // y solo el hilo de la interfaz puede cambiar de página. Por eso se le pide el cambio.
        private void OnSessionChanged()
        {
            DispatcherQueue.TryEnqueue(ShowPageForSession);
        }

        // Con la sesión abierta se muestra Plataformas; sin sesión, la pantalla de acceso.
        private void ShowPageForSession()
        {
            Type page = SessionService.IsLoggedIn ? typeof(PlatformsPage) : typeof(LoginPage);

            CasilleroFrame.Navigate(page);

            // Sin historial: la flecha no debe llevar del interior de vuelta al registro.
            CasilleroFrame.BackStack.Clear();

            UpdateHeader(page);
        }

        private void CasilleroFrame_Navigated(object sender, NavigationEventArgs e)
        {
            UpdateHeader(e.SourcePageType);
        }

        private void UpdateHeader(Type page)
        {
            TitleText.Text = Titles.GetValueOrDefault(page, string.Empty);

            // La flecha solo aparece si hay una página anterior a la que volver.
            bool canGoBack = CasilleroFrame.CanGoBack;

            BackButton.Visibility = canGoBack ? Visibility.Visible : Visibility.Collapsed;

            // Con flecha, el encabezado queda más cerca del borde; sin flecha, se le da más aire al título.
            HeaderPanel.Margin = canGoBack
                ? new Thickness(10, 14, 10, 14)
                : new Thickness(24, 14, 24, 14);
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (CasilleroFrame.CanGoBack)
            {
                CasilleroFrame.GoBack();
            }
        }
    }
}
