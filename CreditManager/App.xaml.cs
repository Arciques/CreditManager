using CreditManager.DataAccess;
using CreditManager.Utilities;
using CreditManager.Views;

namespace CreditManager
{
    public partial class App : Application
    {
        private readonly UsuarioDA _usuarioDA;
        private readonly UserSession _session;

        public App(UsuarioDA usuarioDA, UserSession session)
        {
            InitializeComponent();
            _usuarioDA = usuarioDA;
            _session = session;

            MainPage = new NavigationPage(new LoginPage(_usuarioDA, _session));
        }

        protected override Window CreateWindow(IActivationState activationState)
        {
            var windows = base.CreateWindow(activationState);

            windows.MinimumWidth = 1400;
            windows.MinimumHeight = 750;

            windows.MaximumWidth = 1400;
            windows.MaximumHeight = 850;

            return windows;
        }

    }
}