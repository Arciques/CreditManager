using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CreditManager.DataAccess;
using CreditManager.Entities;
using CreditManager.Utilities;
using System.Text.RegularExpressions;

namespace CreditManager.ViewModels
{
    public partial class ClienteFormViewModel : ObservableObject
    {
        private readonly ClienteDA _clienteDA;
        private readonly ClienteViewModel _parentVm;

        public ClienteFormViewModel(ClienteDA clienteDA, ClienteViewModel parentVm)
        {
            _clienteDA = clienteDA;
            _parentVm = parentVm;
        }

        // Propiedades para el formulario
        [ObservableProperty] private string nombre;
        [ObservableProperty] private string apellidoPaterno;
        [ObservableProperty] private string apellidoMaterno;
        [ObservableProperty] private string correo;
        [ObservableProperty] private string rfc;
        [ObservableProperty] private string curp;
        [ObservableProperty] private string telefono;
        [ObservableProperty] private string calle;
        [ObservableProperty] private string numeroExterior;
        [ObservableProperty] private string numeroInterior;
        [ObservableProperty] private string codigoPostal;
        [ObservableProperty] private string colonia;
        [ObservableProperty] private string ciudad;
        [ObservableProperty] private string estado;
        [ObservableProperty] private string observacion;

        public event Action ClienteCreado;

        // Comando para guardar
        [RelayCommand]
        public async Task CrearClienteAsync()
        {
            if (!ValidarFormulario(out var error))
            {
                await Application.Current.MainPage.DisplayAlert("Error", error, "OK");
                return;
            }

            Cliente cliente = new Cliente
            {
                Nombre = Nombre,
                ApellidoPaterno = ApellidoPaterno,
                ApellidoMaterno = ApellidoMaterno,
                Correo = Correo,
                RFC = Rfc,
                Curp = Curp,
                Telefono = Telefono,
                Calle = Calle,
                NumExt = NumeroExterior,
                NumInt = NumeroInterior,
                CodigoPostal = CodigoPostal,
                Colonia = Colonia,
                Ciudad = Ciudad,
                Estado = Estado,
                Observacion = Observacion
            };

            if (ValidarClienDB(cliente, out var errorDB))
            {
                await Application.Current.MainPage.DisplayAlert("Error", errorDB, "OK");
                return;
            }

            await _clienteDA.SaveCliente(cliente);

            _parentVm.Clientes.Add(cliente);
            ClienteCreado?.Invoke();
        }

        private bool ValidarFormulario(out string mensajeError)
        {
            if (Nombre == null) { mensajeError = "Debe ingresar un nombre."; return false; }
            if (ApellidoPaterno == null) { mensajeError = "Debe ingresar el apellido paterno."; return false; }
            if (ApellidoMaterno == null) { mensajeError = "Debe ingresar el apellido materno."; return false; }

            if (string.IsNullOrWhiteSpace(Correo) ||
                (!Correo.Equals("NA", StringComparison.OrdinalIgnoreCase) && !Regex.IsMatch(Correo, @"^[^@\s]+@[^@\s]+$")))
            {
                mensajeError = "Debe ingresar un correo válido.";
                return false;
            }

            if (!ValidarCliente.ValidarRFC(Rfc, out string errorRFC))
            {
                mensajeError = errorRFC; return false;
            }

            if (!ValidarCliente.ValidarCURP(Curp, out string errorsCURP))
            {
                mensajeError = errorsCURP; return false;
            }

            if (string.IsNullOrWhiteSpace(Telefono) ||
                !Regex.IsMatch(Telefono, @"^\d{10}$"))
            {
                mensajeError = "Debe ingresar un teléfono válido de 10 dígitos.";
                return false;
            }

            if (Calle == null) { mensajeError = "Debe ingresar una calle."; return false; }
            if (NumeroExterior == null) { mensajeError = "Debe ingresar un numero exterior."; return false; }
            if (NumeroInterior == null) { NumeroInterior = "0"; }
            if (CodigoPostal == null) { mensajeError = "Debe ingresar un codigo postal valido."; return false; }
            if (Colonia == null) { mensajeError = "Debe ingresar una colonia."; return false; }
            if (Ciudad == null) { mensajeError = "Debe ingresar una ciudad."; return false; }
            if (Estado == null) { mensajeError = "Debe ingresar una estado."; return false; }
            if (string.IsNullOrWhiteSpace(Observacion)) { Observacion = "Sin Observaciones."; }

            mensajeError = string.Empty; return true;
        }

        private bool ValidarClienDB(Cliente cliente, out string mensajeError)
        {

            if (_clienteDA.ValidateCliente(cliente, out var errorDB))
            {
                mensajeError = errorDB;
                return true;
            }

            mensajeError = string.Empty;

            return false;
        }
    }
}
