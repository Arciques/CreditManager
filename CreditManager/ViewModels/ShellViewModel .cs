using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CreditManager.DataAccess;
using CreditManager.Entities;
using CreditManager.Utilities;
using CreditManager.Views.Configuracion;

namespace CreditManager.ViewModels
{

    public partial class ShellViewModel : ObservableObject
    {

        private readonly UsuarioDA _usuarioDA;
        private readonly UserSession _session;

        [ObservableProperty]
        private string usuarioNombre;

        public ShellViewModel(UsuarioDA usuarioDA, UserSession session)
        {
            _usuarioDA = usuarioDA;
            _session = session;
            ActualizarUsuario();
        }

        [RelayCommand]
        private async Task UserConfig()
        {
            Usuario usuario = await _usuarioDA.GetUsuarioByIdAsync(_session.UsuarioLogin.UsuarioID); 

            UserConfigPage popup = new UserConfigPage(_usuarioDA, this, usuario);
            await App.Current.MainPage.ShowPopupAsync(popup);
        }

        public void ActualizarUsuario()
        {
            UsuarioNombre = _session.EsLogeado
                ? $"Usuario: {_session.UsuarioLogin.NombreCompleto}"
                : "No hay usuario logeado";
        }
    }
}

