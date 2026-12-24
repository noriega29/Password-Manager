using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Password_Manager.Services;
using Password_Manager.Views.Auth;

namespace Password_Manager.Views
{
    public sealed partial class VaultPage : Page
    {
        // Título del encabezado según la página que se esté mostrando.
        // Cada página nueva de Bóveda agrega una línea aquí.
        private static readonly Dictionary<Type, string> Titles = new()
        {
            [typeof(LoginPage)] = "Inicia sesión",
            [typeof(RegisterPage)] = "Crear cuenta",
            [typeof(RecoverPage)] = "¿Olvidaste tu contraseña?",
            [typeof(ResetPasswordPage)] = "Crear nueva contraseña",
            [typeof(PlatformsPage)] = "Plataformas"
        };

        public VaultPage()
        {
            InitializeComponent();

            ShowPageForSession();

            // SessionChanged es un evento estático: vive tanto como la app.
            // Hay que dejar de escucharlo al salir; si no, cada visita a Bóveda
            // dejaría una página "fantasma" escuchando y reaccionando.
            Loaded += (_, _) => SessionService.SessionChanged += OnSessionChanged;
            Unloaded += (_, _) => SessionService.SessionChanged -= OnSessionChanged;

            // Bóveda se anuncia al abrirse y se retira al cerrarse.
            Loaded += (_, _) => BackNavigationService.Register(VaultFrame);
            Unloaded += (_, _) => BackNavigationService.Unregister(VaultFrame);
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

            VaultFrame.Navigate(page);

            // Sin historial: la flecha no debe llevar del interior de vuelta al registro.
            VaultFrame.BackStack.Clear();

            UpdateHeader(page);
        }

        private void VaultFrame_Navigated(object sender, NavigationEventArgs e)
        {
            UpdateHeader(e.SourcePageType);
        }

        private void UpdateHeader(Type page)
        {
            TitleText.Text = Titles.GetValueOrDefault(page, string.Empty);

            // La barra de título decide si muestra la flecha.
            BackNavigationService.Refresh();
        }
    }
}
