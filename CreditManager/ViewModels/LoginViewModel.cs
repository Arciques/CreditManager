using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CreditManager.DataAccess;
using CreditManager.Utilities;
using Microsoft.EntityFrameworkCore;

namespace CreditManager.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly UsuarioDA _usuarioDA;

        private readonly UserSession _session;

        [ObservableProperty]
        private string usuario;

        [ObservableProperty]
        private string contrasena;

        [ObservableProperty]
        private string mensajeError;

        [ObservableProperty]
        private bool tieneError;

        [ObservableProperty]
        private string versionApp;

        public event Func<Task> LoginExitoso;

        public LoginViewModel(UsuarioDA usuarioDA, UserSession userSession)
        {
            _usuarioDA = usuarioDA;
            _session = userSession;
            VersionApp = $"Versión {AppInfo.Current.VersionString}";
        }

        [RelayCommand]
        public async Task IniciarSesionAsync()
        {
            // Lógica de validación (ejemplo simple)
            var usuario = await _usuarioDA.GetUsuarioAsync(Usuario, Contrasena);

            if (usuario == null)
            {
                MensajeError = "Usuario o contraseña incorrectos";
                TieneError = true;
                return;
            }            

            _session.SetUsuario(usuario.UsuarioID, usuario.Username, usuario.Password, usuario.NombreCompleto, usuario.Tipo, usuario.Activo);
            App.Current.MainPage = new AppShell(_usuarioDA, _session);
        }
    }
}
