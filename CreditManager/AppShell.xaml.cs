using CreditManager.DataAccess;
using CreditManager.Utilities;
using CreditManager.ViewModels;

namespace CreditManager
{
    public partial class AppShell : Shell
    {
        private readonly UsuarioDA _usuarioDA;
        private readonly UserSession _session;
        private readonly ShellViewModel _vm;

        public AppShell(UsuarioDA usuarioDA, UserSession session)
        {
            InitializeComponent();
            _usuarioDA = usuarioDA;
            _session = session;

            _vm = new ShellViewModel(_usuarioDA, _session);
            BindingContext = _vm;
        }

        private async void OnCerrarSesionClicked(object sender, EventArgs e)
        {
            _session.Clear();
            App.Current.MainPage = new NavigationPage(new Views.LoginPage(_usuarioDA, _session));
        }

        public void ActualizarUsuarioLogeado()
        {
            _vm.ActualizarUsuario();
        }
    }
}
