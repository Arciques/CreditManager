using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CreditManager.DataAccess;
using CreditManager.Entities;

namespace CreditManager.ViewModels.Configuracion
{
    public partial class UserConfigViewModel : ObservableObject
    {
        private readonly UsuarioDA _usuarioDA;
        private readonly ShellViewModel _parentVm;
        private readonly Usuario _usuario;
        UsuarioVM usuarioVM = new UsuarioVM();

        public UserConfigViewModel(UsuarioDA usuarioDA, ShellViewModel parentVm, Usuario usuario)
        {
            _usuarioDA = usuarioDA;
            _parentVm = parentVm;
            _usuario = usuario;

            usuarioVM = new UsuarioVM()
            {
                UsuarioID = usuario.UsuarioID,
                Username = usuario.Username,
                Password = usuario.Password,
                NombreCompleto = usuario.NombreCompleto,
                Tipo = usuario.Tipo,
                Activo = usuario.Activo,
            };

            UsuarioID = usuarioVM.UsuarioID;
            UserName = usuarioVM.Username;
            Password = usuarioVM.Password;
            NombreCompleto = usuarioVM.NombreCompleto;
            Tipo = usuarioVM.Tipo;
            Activo = usuarioVM.Activo;
        }

        [ObservableProperty] private int usuarioID;
        [ObservableProperty] private string userName;
        [ObservableProperty] private string password;
        [ObservableProperty] private string nombreCompleto;
        [ObservableProperty] private string tipo;
        [ObservableProperty] private bool activo;

        public class UsuarioVM
        {
            public int UsuarioID { get; set; }
            public string Username { get; set; }
            public string Password { get; set; }
            public string NombreCompleto { get; set; }
            public string Tipo { get; set; }
            public bool Activo { get; set; }
        }

        public event Action UsuarioConfigurado;


        [RelayCommand]
        public async Task GuardarUsuarioAsync()
        {
            Usuario usuario = new Usuario()
            {
                UsuarioID = UsuarioID,
                Username = UserName, 
                Password = Password,
                NombreCompleto = NombreCompleto,
                Tipo = Tipo,
                Activo = Activo
            };

            await _usuarioDA.SaveChanceUsuario(usuario);
            UsuarioConfigurado?.Invoke();
        }
    }
}
