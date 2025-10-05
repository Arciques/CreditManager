using CommunityToolkit.Maui.Views;
using CreditManager.DataAccess;
using CreditManager.Entities;
using CreditManager.ViewModels;


namespace CreditManager.Views.Cliente;

public partial class ClienteEditPage : Popup
{
	public ClienteEditPage(ClienteDA clienteDA, ClienteViewModel parentVm, Entities.Cliente cliente)
	{
		InitializeComponent();
        var vm = new ClienteEditViewModel(clienteDA, parentVm, cliente);
        BindingContext = vm;

        vm.ClienteCreado += async () => await CloseAsync();
    }

    void OnCancelarClicked(object sender, EventArgs e)
    {
        CloseAsync();
    }

    private void Name_TextChanged(object sender, TextChangedEventArgs e)
    {
        var entry = (Entry)sender;

        if (string.IsNullOrWhiteSpace(entry.Text))
            return;

        // Normalizamos el texto
        string nuevoTexto = System.Globalization.CultureInfo.CurrentCulture
            .TextInfo.ToTitleCase(entry.Text.ToLower());

        // Solo reasignamos si realmente cambió
        if (entry.Text != nuevoTexto)
        {
            int cursorPos = entry.CursorPosition; // Guardar posición del cursor
            entry.Text = nuevoTexto;
            entry.CursorPosition = cursorPos;     // Restaurar posición
        }
    }

    private void RfcEntry_TextChanged(object sender, TextChangedEventArgs e)
    {
        var entry = (Entry)sender;
        if (!string.IsNullOrEmpty(entry.Text))
            entry.Text = entry.Text.ToUpper();
    }

    private void CurpEntry_TextChanged(object sender, TextChangedEventArgs e)
    {
        var entry = (Entry)sender;
        if (!string.IsNullOrEmpty(entry.Text))
            entry.Text = entry.Text.ToUpper();
    }
}