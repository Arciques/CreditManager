using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CreditManager.Entities
{
    public class Credito
    {
        [Key]
        public int CreditoID { get; set; }
        public int ClienteID { get; set; }
        public DateTime FechaRegistro { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFinal { get; set; }
        public decimal Monto { get; set; }
        public int Plazos { get; set; }
        public string PeriodoPago { get; set; }
        public decimal Interes { get; set; }
        public int UsuarioID { get; set; }
        public string Estatus { get; set; }
        public bool Activo { get; set; } = true;

        // Relación: este crédito pertenece a un cliente
        public Cliente Cliente { get; set; }

        // Relación: este crédito puede tener muchos pagos
        public ICollection<Pago> Pagos { get; set; }

        // Relación: este crédito solo puede ser creado por un usuario
        public Usuario Usuario { get; set; }

        #region Utilidades y Campos Calculados

        [NotMapped]
        public string ClienteRFC { get; set; }
        public decimal InteresTotal;
        public int CantidadPagos;

        public string NombreCompletoCliente => Cliente != null ? $"{Cliente.Nombre} {Cliente.ApellidoPaterno}" : "";
        public decimal MontoACobrar => TruncarDosDecimales(CalcularMontoACobrar());
        public decimal PagoDeLaSemana => TruncarDosDecimales(CalcularPagoSemanal());
        public decimal InteresCalculado => TruncarDosDecimales(Interes / 100);
        public int PagosFaltantes => CalcularPagosFaltantes();
        public decimal PorCobrar => TruncarDosDecimales(CalcularPorCobrar());
        public decimal UtilidadCredito => TruncarDosDecimales(CalcularUtilidadCredito());
        public decimal CapitalCredito => TruncarDosDecimales(CalcularCapitalCredito());

        private decimal CalcularMontoACobrar()
        {
            decimal interesMensual = Monto * (Interes / 100);
            decimal interesTotal = interesMensual * Plazos;
            decimal montoCredito_Interes = Monto + interesTotal;

            InteresTotal = interesTotal;

            return montoCredito_Interes;
        }

        private decimal CalcularPagoSemanal()
        {
            int CantidadPagos_calc = 0;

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

            CantidadPagos = CantidadPagos_calc;

            return MontoACobrar / CantidadPagos_calc;
        }

        private int CalcularPagosFaltantes()
        {
            int pagosFaltantes = Pagos.Count(p => p.Estatus.Equals("Pendiente", StringComparison.OrdinalIgnoreCase));

            return pagosFaltantes;
        }

        private decimal CalcularPorCobrar()
        {
            decimal porCobrar = Pagos.Where(p => p.Estatus.Equals("Pendiente", StringComparison.OrdinalIgnoreCase)).Sum(p => p.Monto);

            return porCobrar;
        }

        private decimal CalcularUtilidadCredito()
        {
            decimal utilidadCredito = InteresTotal / CantidadPagos;

            return utilidadCredito;
        }

        private decimal CalcularCapitalCredito()
        {
            decimal capitalCredito = Monto / CantidadPagos;

            return capitalCredito;
        }

        private decimal TruncarDosDecimales(decimal valor)
        {
            return Math.Truncate(valor * 100) / 100;
        }

        #endregion

    }
}