using CreditManager.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditManager.DataAccess
{
    public class UsuarioDA
    {
        private readonly CreditDbContext _db;

        public UsuarioDA(CreditDbContext db)
        {
            _db = db;
        }

        public async Task<Usuario> GetUsuarioAsync(string usuario, string contrasena)
        {
            Usuario usuarioLogin = await _db.Usuarios.FirstOrDefaultAsync(u => u.Username == usuario && u.Password == contrasena);
            return usuarioLogin;
        }

        public async Task<Usuario> GetUsuarioByIdAsync(int idUsusario)
        {
            Usuario usuarioLogin = await _db.Usuarios.FirstOrDefaultAsync(u => u.UsuarioID == idUsusario);
            return usuarioLogin;
        }

        public async Task SaveChanceUsuario(Usuario usuario)
        {

        }
    }
}
