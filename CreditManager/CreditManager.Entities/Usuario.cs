using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditManager.Entities
{
    public class Usuario
    {
        [Key]
        public int UsuarioID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string NombreCompleto { get; set; }
        public string Tipo { get; set; }
        public bool Activo { get; set; } = true;

        // Relación: un usuario puede crear muchos creditos
        public ICollection<Credito> Creditos { get; set; }

    }
}
