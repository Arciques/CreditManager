using CreditManager.Entities;
using System.Data;
using System.Reflection;
using System.Text.RegularExpressions;

namespace CreditManager.Utilities
{
    public static class DateTimeExtensions
    {
        public static DateTime StartOfWeek(this DateTime dt, DayOfWeek startOfWeek)
        {
            int diff = (7 + (dt.DayOfWeek - startOfWeek)) % 7;
            return dt.Date.AddDays(-1 * diff);
        }
    }

    public static class DecimalExtensions
    {
        public static decimal TruncateDecimal(this decimal valor, int decimales)
        {
            decimal factor = (decimal)Math.Pow(10, decimales);
            return Math.Truncate(valor * factor) / factor;
        }
    }

    public class ValidarCliente
    {
        public static bool ValidarRFC(string rfc, out string mensajeError)
        {
            mensajeError = string.Empty;

            if (string.IsNullOrWhiteSpace(rfc))
            {
                mensajeError = "Debe ingresar un RFC.";
                return false;
            }

            // Expresión regular: 3 o 4 letras, 6 dígitos de fecha, 3 alfanuméricos
            string patron = @"^([A-Z&Ñ]{3,4})([0-9]{2})([0-9]{2})([0-9]{2})([A-Z0-9]{3})$";
            var match = Regex.Match(rfc.ToUpper(), patron);

            if (!match.Success)
            {
                mensajeError = "El RFC no tiene un formato válido.";
                return false;
            }

            // Extraer la fecha (yyMMdd)
            string yy = match.Groups[2].Value;
            string mm = match.Groups[3].Value;
            string dd = match.Groups[4].Value;

            // Convertir a fecha real
            int year = int.Parse(yy);
            int month = int.Parse(mm);
            int day = int.Parse(dd);

            // Ajustar siglo: RFC normalmente es de 1900 a 2099
            year += (year >= 0 && year <= DateTime.Now.Year % 100) ? 2000 : 1900;

            try
            {
                DateTime fecha = new DateTime(year, month, day);
            }
            catch
            {
                mensajeError = "El RFC contiene una fecha inválida.";
                return false;
            }

            return true;
        }

        public static bool ValidarCURP(string curp, out string mensajeError)
        {
            mensajeError = string.Empty;

            if (string.IsNullOrWhiteSpace(curp))
            {
                mensajeError = "Debe ingresar un CURP.";
                return false;
            }

            curp = curp.ToUpper().Trim();

            // Regex simplificado
            string patron = @"^[A-Z]{4}\d{2}(0[1-9]|1[0-2])(0[1-9]|[12]\d|3[01])[A-Z0-9]{8}$";
            var match = Regex.Match(curp, patron);

            if (!match.Success)
            {
                mensajeError = "El CURP no tiene un formato válido.";
                return false;
            }

            // Validar fecha de nacimiento
            string fechaStr = curp.Substring(4, 6); // YYMMDD
            int year = int.Parse(fechaStr.Substring(0, 2));
            int month = int.Parse(fechaStr.Substring(2, 2));
            int day = int.Parse(fechaStr.Substring(4, 2));

            // Siglo: si es mayor al año actual, es 1900s, si no, 2000s
            year += (year + 2000 <= DateTime.Now.Year) ? 2000 : 1900;

            try
            {
                DateTime fecha = new DateTime(year, month, day);
            }
            catch
            {
                mensajeError = "El CURP contiene una fecha inválida.";
                return false;
            }

            return true;
        }
    }

    public static class ConverterExcelToData
    {
        public static List<T> ConvertExcelToData<T>(DataSet dataSet, string tableName) where T : new()
        {
            if (!dataSet.Tables.Contains(tableName))
                return null;

            DataTable table = dataSet.Tables[tableName];
            var lista = new List<T>();
            var propiedades = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (DataRow row in table.Rows)
            {
                T obj = new T();

                foreach (var prop in propiedades)
                {
                    if (table.Columns.Contains(prop.Name) && prop.CanWrite)
                    {
                        var valor = row[prop.Name];
                        if (valor != DBNull.Value)
                        {
                            try
                            {
                                // Intentar convertir al tipo de la propiedad
                                prop.SetValue(obj, Convert.ChangeType(valor, prop.PropertyType));
                            }
                            catch
                            {
                                // Si no se puede convertir, ignorar o manejar error
                            }
                        }
                    }
                }

                lista.Add(obj);
            }

            return lista;
        }

    }

    public static class FormatCredito
    {
        public static async Task FormatearCredito()
        {

        }
    }
}
