using ClosedXML.Excel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CreditManager.DataAccess;
using CreditManager.Utilities;
using ExcelDataReader;
using System.Data;

namespace CreditManager.ViewModels.Configuracionu
{
    public partial class DataManagementViewModel : ObservableObject
    {
        private readonly ClienteDA _clienteDA;
        private readonly CreditoDA _creditoDA;

        public DataManagementViewModel(ClienteDA clienteDA, CreditoDA creditoDA)
        {
            _clienteDA = clienteDA;
            _creditoDA = creditoDA;
        }


        [RelayCommand]
        private async Task Importar()
        {
            FilePickerFileType customFileType = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
            {
                { DevicePlatform.iOS, new[] { "com.microsoft.excel.xls", "org.openxmlformats.spreadsheetml.sheet" } },
                { DevicePlatform.Android, new[] { "application/vnd.ms-excel", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" } },
                { DevicePlatform.WinUI, new[] { ".xls", ".xlsx" } },
                { DevicePlatform.MacCatalyst, new[] { "com.microsoft.excel.xls", "org.openxmlformats.spreadsheetml.sheet" } }
            });

            FileResult file = await FilePicker.PickAsync(new PickOptions
            {
                PickerTitle = "Selecciona un archivo Excel",
                FileTypes = customFileType,
            });

            if (file != null)
            {
                using var stream = await file.OpenReadAsync();

                // Importante: ExcelDataReader requiere registrar los proveedores de codificación
                System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

                using var reader = ExcelReaderFactory.CreateReader(stream);
                DataSet dataSet = reader.AsDataSet(new ExcelDataSetConfiguration
                {
                    ConfigureDataTable = _ => new ExcelDataTableConfiguration
                    {
                        UseHeaderRow = true
                    }
                });


                List<Entities.Cliente> clientes = ConverterExcelToData.ConvertExcelToData<Entities.Cliente>(dataSet, "Clientes");
                List<Entities.Credito> creditos = ConverterExcelToData.ConvertExcelToData<Entities.Credito>(dataSet, "Creditos");

                foreach (var cliente in clientes)
                {
                    await _clienteDA.SaveCliente(cliente);

                    bool tieneCredito = creditos.Any(c => c.ClienteRFC.Equals(cliente.RFC));

                    if (tieneCredito)
                    {
                        List<Entities.Credito> credito = creditos.Where(c => c.ClienteRFC == cliente.RFC).ToList();

                        foreach (var c in credito)
                        {
                            List<FechasPago> pagosSimulados = GenerarPagos(c.Monto, c.Interes, c.PeriodoPago, c.Plazos, c.FechaInicio);
                            Entities.Cliente clientenew = _clienteDA.GetClientesByRFC(c.ClienteRFC);
                            c.ClienteID = clientenew.ClienteID;

                            await _creditoDA.SaveCreditoFromExcel(null, c, pagosSimulados);
                        }
                    }

                }

                await Application.Current.MainPage.DisplayAlert("Alert", "Informacion Procesada Correctamente.", "OK");
                // Aquí leerías el excel y lo cargas en la BD
            }
        }

        [RelayCommand]
        private async Task Exportar()
        {
            try
            {
                using var workbook = new XLWorkbook();

                #region Hola de Clientes

                List<Entities.Cliente> listaClientes = await _clienteDA.GetClientes(null);

                var worksheetClientes = workbook.Worksheets.Add("Clientes");

                // Encabezados
                worksheetClientes.Cell(1, 1).Value = "Nombre";
                worksheetClientes.Cell(1, 2).Value = "ApellidoPaterno";
                worksheetClientes.Cell(1, 3).Value = "ApellidoMaterno";
                worksheetClientes.Cell(1, 4).Value = "Correo";
                worksheetClientes.Cell(1, 5).Value = "RFC";
                worksheetClientes.Cell(1, 6).Value = "Curp";
                worksheetClientes.Cell(1, 7).Value = "Telefono";
                worksheetClientes.Cell(1, 8).Value = "Calle";
                worksheetClientes.Cell(1, 9).Value = "NumExt";
                worksheetClientes.Cell(1, 10).Value = "NumInt";
                worksheetClientes.Cell(1, 11).Value = "CodigoPostal";
                worksheetClientes.Cell(1, 12).Value = "Colonia";
                worksheetClientes.Cell(1, 13).Value = "Ciudad";
                worksheetClientes.Cell(1, 14).Value = "Estado";
                worksheetClientes.Cell(1, 15).Value = "Observación";

                // Datos
                for (int i = 0; i < listaClientes.Count; i++)
                {
                    var cliente = listaClientes[i];
                    worksheetClientes.Cell(i + 2, 1).Value = cliente.Nombre;
                    worksheetClientes.Cell(i + 2, 2).Value = cliente.ApellidoPaterno;
                    worksheetClientes.Cell(i + 2, 3).Value = cliente.ApellidoMaterno;
                    worksheetClientes.Cell(i + 2, 4).Value = cliente.Correo;
                    worksheetClientes.Cell(i + 2, 5).Value = cliente.RFC;
                    worksheetClientes.Cell(i + 2, 6).Value = cliente.Curp;
                    worksheetClientes.Cell(i + 2, 7).Value = cliente.Telefono;
                    worksheetClientes.Cell(i + 2, 8).Value = cliente.Calle;
                    worksheetClientes.Cell(i + 2, 9).Value = cliente.NumExt;
                    worksheetClientes.Cell(i + 2, 10).Value = cliente.NumInt;
                    worksheetClientes.Cell(i + 2, 11).Value = cliente.CodigoPostal;
                    worksheetClientes.Cell(i + 2, 12).Value = cliente.Colonia;
                    worksheetClientes.Cell(i + 2, 13).Value = cliente.Ciudad;
                    worksheetClientes.Cell(i + 2, 14).Value = cliente.Estado;
                    worksheetClientes.Cell(i + 2, 15).Value = cliente.Observacion;
                }

                worksheetClientes.Columns().AdjustToContents();

                #endregion

                #region Hoja de Creditos

                List<Entities.Credito> listaCreditos = await _creditoDA.GetCredito("AllRecord", default);

                var worksheeCreditos = workbook.Worksheets.Add("Creditos");

                // Encabezados
                worksheeCreditos.Cell(1, 1).Value = "ClienteRFC";
                worksheeCreditos.Cell(1, 2).Value = "Monto";
                worksheeCreditos.Cell(1, 3).Value = "Interes";
                worksheeCreditos.Cell(1, 4).Value = "PeriodoPago";
                worksheeCreditos.Cell(1, 5).Value = "Plazos";
                worksheeCreditos.Cell(1, 6).Value = "FechaInicio";

                // Datos
                for (int i = 0; i < listaCreditos.Count; i++)
                {
                    var credito = listaCreditos[i];
                    worksheeCreditos.Cell(i + 2, 1).Value = credito.Cliente.RFC;
                    worksheeCreditos.Cell(i + 2, 2).Value = credito.Monto;
                    worksheeCreditos.Cell(i + 2, 3).Value = credito.Interes;
                    worksheeCreditos.Cell(i + 2, 4).Value = credito.PeriodoPago;
                    worksheeCreditos.Cell(i + 2, 5).Value = credito.Plazos;
                    worksheeCreditos.Cell(i + 2, 6).Value = credito.FechaInicio;
                }

                worksheeCreditos.Columns().AdjustToContents();

                #endregion 

                // GAURDADO

                // Ruta en Documentos
                var documentosPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                var carpetaPath = Path.Combine(documentosPath, "CreditManager_Documents");

                // Crear carpeta si no existe
                if (!Directory.Exists(carpetaPath))
                    Directory.CreateDirectory(carpetaPath);

                // Nombre fijo con timestamp para evitar sobrescribir
                var filePath = Path.Combine(carpetaPath, $"CreditManager_DataExport_{DateTime.Now:yyyyMMddHHmmss}.xlsx");

                // Guardar archivo
                workbook.SaveAs(filePath);

                await Application.Current.MainPage.DisplayAlert("Éxito", $"Archivo exportado en:\n{filePath}", "OK");
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Error", $"No se pudo exportar: {ex.Message}", "OK");
            }
        }

        [RelayCommand]
        private async Task DescargarFormato()
        {
            try
            {
                using var workbook = new XLWorkbook();

                #region Hola de Clientes                

                var worksheetClientes = workbook.Worksheets.Add("Clientes");

                // Encabezados
                worksheetClientes.Cell(1, 1).Value = "Nombre";
                worksheetClientes.Cell(1, 2).Value = "ApellidoPaterno";
                worksheetClientes.Cell(1, 3).Value = "ApellidoMaterno";
                worksheetClientes.Cell(1, 4).Value = "Correo";
                worksheetClientes.Cell(1, 5).Value = "RFC";
                worksheetClientes.Cell(1, 6).Value = "Curp";
                worksheetClientes.Cell(1, 7).Value = "Telefono";
                worksheetClientes.Cell(1, 8).Value = "Calle";
                worksheetClientes.Cell(1, 9).Value = "NumExt";
                worksheetClientes.Cell(1, 10).Value = "NumInt";
                worksheetClientes.Cell(1, 11).Value = "CodigoPostal";
                worksheetClientes.Cell(1, 12).Value = "Colonia";
                worksheetClientes.Cell(1, 13).Value = "Ciudad";
                worksheetClientes.Cell(1, 14).Value = "Estado";
                worksheetClientes.Cell(1, 15).Value = "Observación";

                #endregion

                #region Hoja de Creditos

                var worksheeCreditos = workbook.Worksheets.Add("Creditos");

                // Encabezados
                worksheeCreditos.Cell(1, 1).Value = "ClienteRFC";
                worksheeCreditos.Cell(1, 2).Value = "Monto";
                worksheeCreditos.Cell(1, 3).Value = "Interes";
                worksheeCreditos.Cell(1, 4).Value = "PeriodoPago";
                worksheeCreditos.Cell(1, 5).Value = "Plazos";
                worksheeCreditos.Cell(1, 6).Value = "FechaInicio";             

                #endregion 

                // GAURDADO

                // Ruta en Documentos
                var documentosPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                var carpetaPath = Path.Combine(documentosPath, "CreditManager_Documents");

                // Crear carpeta si no existe
                if (!Directory.Exists(carpetaPath))
                    Directory.CreateDirectory(carpetaPath);

                // Nombre fijo con timestamp para evitar sobrescribir
                var filePath = Path.Combine(carpetaPath, $"CreditManager_FormatImport.xlsx");

                // Guardar archivo
                workbook.SaveAs(filePath);

                await Application.Current.MainPage.DisplayAlert("Éxito", $"Archivo exportado en:\n{filePath}", "OK");
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Error", $"No se pudo exportar: {ex.Message}", "OK");
            }
        }

        private List<FechasPago> GenerarPagos(decimal Monto, decimal Interes, string PeriodoPago, int Plazos, DateTime FechaInicio)
        {
            int CantidadPagos_calc = 0;
            decimal PagoPeriodo_calc = 0;
            decimal MontoCredito_Interes_calc = 0;

            switch (PeriodoPago)
            {
                case "Semanal":
                    CantidadPagos_calc = Plazos * 4;
                    break;
                case "Quincenal":
                    CantidadPagos_calc = Plazos * 2;
                    break;
                case "Mensual":
                    CantidadPagos_calc = Plazos;
                    break;
            }

            decimal interesMensual = Monto * (Interes / 100);
            decimal interesTotal = interesMensual * Plazos;
            MontoCredito_Interes_calc = Monto + interesTotal;

            PagoPeriodo_calc = MontoCredito_Interes_calc / CantidadPagos_calc;

            List<FechasPago> PagosSimulados = new List<FechasPago>();

            switch (PeriodoPago)
            {
                case "Semanal":
                    for (int i = 0; i < CantidadPagos_calc; i++)
                    {
                        PagosSimulados.Add(new FechasPago
                        {
                            NumeroPago = i + 1,
                            FechaPago = FechaInicio.AddDays(7 * i),
                            MontoPago = PagoPeriodo_calc
                        });
                    }
                    break;

                case "Quincenal":
                    for (int i = 0; i < CantidadPagos_calc; i++)
                    {
                        PagosSimulados.Add(new FechasPago
                        {
                            NumeroPago = i + 1,
                            FechaPago = FechaInicio.AddDays(15 * i),
                            MontoPago = PagoPeriodo_calc
                        });
                    }
                    break;

                case "Mensual":
                    for (int i = 0; i < CantidadPagos_calc; i++)
                    {
                        PagosSimulados.Add(new FechasPago
                        {
                            NumeroPago = i + 1,
                            FechaPago = FechaInicio.AddMonths(i),
                            MontoPago = PagoPeriodo_calc
                        });
                    }
                    break;
            }

            return PagosSimulados;
        }
    }
}
