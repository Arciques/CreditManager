using CreditManager.DataAccess;
using CreditManager.Utilities;
using CreditManager.ViewModels;

namespace CreditManager.Views;

public partial class LoginPage
{
    public LoginPage(UsuarioDA usuarioDA, UserSession userSession)
    {
        InitializeComponent();
        BindingContext = new LoginViewModel(usuarioDA, userSession);
    }

    private void OnTogglePasswordClicked(object sender, EventArgs e)
    {
        PasswordEntry.IsPassword = !PasswordEntry.IsPassword;

        // Cambiar el ícono según estado
        if (PasswordEntry.IsPassword)
            EyeIcon.Glyph = "\ue8f5"; //  ojo abierto (mostrar)
        else
            EyeIcon.Glyph = "\ue8f4"; //  tachado (ocultar)
    }
}