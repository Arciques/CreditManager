using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditManager.Entities
{
    public class Cliente
    {
        [Key]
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

        // Relación: un cliente tiene muchos créditos
        public ICollection<Credito> Creditos { get; set; }

        #region Utilidades y Campos Calculados

        public string NombreCompletoCliente => Nombre + " " + ApellidoPaterno + " " + ApellidoMaterno;

        #endregion
    }
}
