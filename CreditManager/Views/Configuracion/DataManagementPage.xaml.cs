using CreditManager.ViewModels.Configuracion;

namespace CreditManager.Views.Configuracion;

public partial class DataManagementPage : ContentPage
{
	private readonly DataManagementViewModel _vm;
	public DataManagementPage(DataManagementViewModel vm)
	{
		InitializeComponent();
		BindingContext = _vm = vm;
	}
}