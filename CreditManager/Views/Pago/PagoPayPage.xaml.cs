using CommunityToolkit.Maui.Views;
using CreditManager.DataAccess;
using CreditManager.ViewModels.Credito;
using CreditManager.ViewModels.Pago;

namespace CreditManager.Views.Pago;

public partial class PagoPayPage : Popup
{
	public PagoPayPage(PagoDA pagoDA, CreditoWeekViewModel parentVm, Entities.Pago cliente)
	{
		InitializeComponent();
        PagoPayViewModel vm = new PagoPayViewModel(pagoDA, parentVm, cliente);
        BindingContext = vm;

        vm.PagoRegistrado += async () => await CloseAsync();
    }

    void OnCancelarClicked(object sender, EventArgs e)
    {
        CloseAsync();
    }
}