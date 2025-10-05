using CreditManager.ViewModels.Credito;

namespace CreditManager.Views.Credito;

public partial class CreditoFormPage : ContentPage
{
    private readonly CreditoFormViewModel _vm;

    public CreditoFormPage(CreditoFormViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
        _vm = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.CargarClientes();
    }

    private void MontoEntry_Unfocused(object sender, FocusEventArgs e)
    {
        MontoEntry.Text = MontoEntry.Text.Replace("$", string.Empty);

        if (decimal.TryParse(MontoEntry.Text, out var value))
            MontoEntry.Text = value.ToString("C");
    }

    private void InteresCreditoEntry_Unfocused(object sender, FocusEventArgs e)
    {
        InteresCreditoEntry.Text = InteresCreditoEntry.Text.Replace("%", string.Empty);

        if (decimal.TryParse(InteresCreditoEntry.Text, out var value))
        {
            // Si el usuario escribe 10, lo tomamos como 10% (0.10)
            value = value / 100m;

            // Formatear como porcentaje con 2 decimales
            InteresCreditoEntry.Text = value.ToString("P2"); // Ejemplo: "10.00 %"
        }
    }
}   