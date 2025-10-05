using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CreditManager.DataAccess;
using CreditManager.Entities;
using CreditManager.Utilities;
using System.Text.RegularExpressions;

namespace CreditManager.ViewModels
{
    public partial class ClienteEditViewModel : ObservableObject
    {
        private readonly ClienteDA _clienteDA;
        private readonly ClienteViewModel _parentVm;
        ClienteVM clienteVM = new ClienteVM();

        public ClienteEditViewModel(ClienteDA clienteDA, ClienteViewModel parentVm, Cliente cliente)
        {
            _clienteDA = clienteDA;
            _parentVm = parentVm;

            clienteVM = new ClienteVM()
            {
                ClienteID = cliente.ClienteID,
                Nombre = cliente.Nombre,
                ApellidoPaterno = cliente.ApellidoPaterno,
                ApellidoMaterno = cliente.ApellidoMaterno,
                Correo = cliente.Correo,
                RFC = cliente.RFC,
                Curp = cliente.Curp,
                Telefono = cliente.Telefono,
                Calle = cliente.Calle,
                NumExt = cliente.NumExt,
                NumInt = cliente.NumInt,
                CodigoPostal = cliente.CodigoPostal,
                Colonia = cliente.Colonia,
                Ciudad = cliente.Ciudad,
                Estado = cliente.Estado,
                Observacion = cliente.Observacion,
                Activo = cliente.Activo,
            };

            // Inicializa las propiedades del formulario con los valores del cliente
            ClienteID = clienteVM.ClienteID;
            Nombre = clienteVM.Nombre;
            ApellidoPaterno = clienteVM.ApellidoPaterno;
            ApellidoMaterno = clienteVM.ApellidoMaterno;
            Correo = clienteVM.Correo;
            Rfc = clienteVM.RFC;
            Curp = clienteVM.Curp;
            Telefono = clienteVM.Telefono;
            Calle = clienteVM.Calle;
            NumeroExterior = clienteVM.NumExt;
            NumeroInterior = clienteVM.NumInt;
            CodigoPostal = clienteVM.CodigoPostal;
            Colonia = clienteVM.Colonia;
            Ciudad = clienteVM.Ciudad;
            Estado = clienteVM.Estado;
            Observacion = clienteVM.Observacion;
            Activo = clienteVM.Activo;
        }

        // Propiedades para el formulario
        [ObservableProperty] private int clienteID;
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
        [ObservableProperty] private bool activo;
        [ObservableProperty] private string observacion;

        public class ClienteVM
        {
            public int ClienteID { get; set; }
            public string Nombre { get; set; }
            public string ApellidoPaterno { get; set; }
            public string ApellidoMaterno { get; set; }
            public string Correo { get; set; }
            public string RFC { get; set; }
            public string Curp { get; set; }
            public string Telefono { get; set; }
            public string Calle { get; set; }
            public string NumExt { get; set; }
            public string NumInt { get; set; }
            public string CodigoPostal { get; set; }
            public string Colonia { get; set; }
            public string Ciudad { get; set; }
            public string Estado { get; set; }
            public string Observacion { get; set; }
            public bool Activo { get; set; } = true;
        }

        public event Action ClienteCreado;

        // Comando para guardar
        [RelayCommand]
        public async Task GuardarCambiosClienteAsync()
        {
            if (!ValidarFormulario(out var error))
            {
                await Application.Current.MainPage.DisplayAlert("Error", error, "OK");
                return;
            }

            Cliente cliente = new Cliente()
            {
                ClienteID = ClienteID,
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
                Observacion = Observacion,
                Activo = Activo,
            };   
            
            await _clienteDA.SaveChanceCliente(cliente);           

            var index = _parentVm.Clientes.IndexOf(cliente);
            if (index >= 0)
            {
                _parentVm.Clientes[index] = cliente;
            }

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
    }
}
