using CommunityToolkit.Maui.Views;
using CreditManager.DataAccess;
using CreditManager.Entities;
using CreditManager.ViewModels;
using CreditManager.ViewModels.Configuracion;

namespace CreditManager.Views.Configuracion;

public partial class UserConfigPage : Popup
{
    public UserConfigPage(UsuarioDA usuarioDA, ShellViewModel parentVm, Usuario usuario)
	{
		InitializeComponent();
        UserConfigViewModel vm = new UserConfigViewModel(usuarioDA, parentVm, usuario);
        BindingContext = vm;

        vm.UsuarioConfigurado += async () => CloseAsync();
    }

    void OnCancelarClicked(object sender, EventArgs e)
    {
        CloseAsync();
    }
}