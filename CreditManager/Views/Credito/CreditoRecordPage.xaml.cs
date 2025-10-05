using CreditManager.ViewModels.Credito;

namespace CreditManager.Views.Credito;

public partial class CreditoRecordPage : ContentPage
{
    private readonly CreditoRecordViewModel _vm;

    public CreditoRecordPage(CreditoRecordViewModel vm)
	{
		InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.CargarCreditosAsync();
    }
}