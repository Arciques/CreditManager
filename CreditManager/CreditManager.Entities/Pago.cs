using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditManager.Entities
{
    public class Pago
    {
        [Key]
        public int PagoID { get; set; }
        public int CreditoID { get; set; }
        public DateTime FechaCompromiso { get; set; }
        public DateTime FechaPago { get; set; }
        public decimal Monto { get; set; }
        public int NumCuota { get; set; }
        public string Estatus { get; set; }

        // Relación: este pago solo puede ir a un credito
        public Credito Credito { get; set; }
    }
}
