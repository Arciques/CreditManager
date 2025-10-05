using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditManager.DataAccess
{
    public class FechasPago
    {
        public int NumeroPago { get; set; }
        public DateTime FechaPago { get; set; }
        public decimal MontoPago { get; set; }

        public string DescripcionPago =>
            $"Pago {NumeroPago:D2} .- El {FechaPago:dd/MM/yyyy} por ${MontoPago:N2}";
    }
}
