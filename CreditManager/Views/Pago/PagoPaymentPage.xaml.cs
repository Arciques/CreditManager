using CommunityToolkit.Maui.Views;
using CreditManager.DataAccess;
using CreditManager.ViewModels.Credito;
using CreditManager.ViewModels.Pago;

namespace CreditManager.Views.Pago;

public partial class PagoPaymentPage : Popup
{
	public PagoPaymentPage(PagoDA pagoDA, CreditoCurrentViewModel parentVm, List<Entities.Pago> pagos)
	{
		InitializeComponent();
        PagoPaymentViewModel vm = new PagoPaymentViewModel(pagoDA, parentVm, pagos);
        BindingContext = vm;

        vm.PagosRegistrado += async () => await CloseAsync();
    }

    void OnCancelarClicked(object sender, EventArgs e)
    {
        CloseAsync();
    }
}