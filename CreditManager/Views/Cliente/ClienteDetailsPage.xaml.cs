using CommunityToolkit.Maui.Views;
using CreditManager.DataAccess;

namespace CreditManager.Views.Cliente;

public partial class ClienteDetailsPage : Popup
{
	public ClienteDetailsPage(Entities.Cliente cliente)
	{
		InitializeComponent();
        BindingContext = cliente;
    }

    void OnAceptarClicked(object sender, EventArgs e)
    {
        CloseAsync();
    }
}