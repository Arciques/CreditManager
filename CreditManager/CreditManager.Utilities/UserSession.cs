using CreditManager.Entities;

namespace CreditManager.Utilities
{
    public class UserSession
    {
        // Propiedad para almacenar el usuario logeado
        public UsuarioLogin UsuarioLogin { get; private set; }

        // Método para iniciar sesión
        public void SetUsuario(int UsuarioID, string Username, string Password, string NombreCompleto, string Tipo, bool Activo)
        {
            UsuarioLogin ul = new UsuarioLogin()
            {
                UsuarioID = UsuarioID,
                Username = Username,
                Password = Password,
                NombreCompleto = NombreCompleto,
                Tipo = Tipo,
                Activo = Activo
            };

            UsuarioLogin = ul;
        }

        // Método para cerrar sesión
        public void Clear()
        {
            UsuarioLogin = null;
        }

        // Verifica si hay usuario logeado
        public bool EsLogeado => UsuarioLogin != null;
    }
}
