using CreditManager.Entities;
using Microsoft.EntityFrameworkCore;

namespace CreditManager.DataAccess
{
    public class ClienteDA
    {
        private readonly CreditDbContext _db;

        public ClienteDA(CreditDbContext db)
        {
            _db = db;
        }

        public async Task<List<Cliente>> GetClientes(string? filtro)
        {
            IQueryable<Cliente> query = _db.Clientes.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                filtro = filtro.ToLower();
                query = query.Where(c =>
                    c.Nombre.ToLower().Contains(filtro) ||
                    c.ApellidoPaterno.ToLower().Contains(filtro) ||
                    c.ApellidoMaterno.ToLower().Contains(filtro));
            }

            return await query.OrderBy(c => c.Nombre).ToListAsync();
        }

        public List<Cliente> GetClientesActivos()
        {
            List<Cliente> cliente = new List<Cliente>();
            cliente = _db.Clientes.Where(c => c.Activo == true).ToList();

            return cliente;
        }

        public Cliente GetClientesByRFC(string RFC)
        {
            Cliente cliente = new Cliente();
            cliente = _db.Clientes.Where(c => c.RFC == RFC).FirstOrDefault();

            return cliente;
        }

        public async Task SaveCliente(Cliente cliente)
        {
            var existente = await _db.Clientes
                .FirstOrDefaultAsync(c => c.RFC == cliente.RFC);

            if (existente is null)
            {
                _db.Clientes.Add(cliente);
                await _db.SaveChangesAsync();
            }           
        }

        public async Task SaveChanceCliente(Cliente cliente)
        {
            var clienteDb = await _db.Clientes.FindAsync(cliente.ClienteID);

            if (clienteDb != null)
            {
                _db.Entry(clienteDb).CurrentValues.SetValues(cliente);
                await _db.SaveChangesAsync();
            }
        }

        public bool ValidateCliente(Cliente cliente, out string mensajeError)
        {
            bool isExists = false;

            if (isExists = _db.Clientes.Any(c => c.RFC == cliente.RFC))
            {
                mensajeError = "El RFC ya a sido registrado anteriormente.";
                return true;
            }

            if (isExists = _db.Clientes.Any(c => c.Curp == cliente.Curp))
            {
                mensajeError = "El Curp ya a sido registrado anteriormente.";
                return true;
            }

            if (isExists = _db.Clientes.Any(c => c.Correo == cliente.Correo) && (!cliente.Correo.Equals("NA", StringComparison.OrdinalIgnoreCase)))
            {
                mensajeError = "El Correo ya a sido registrado anteriormente.";
                return true;
            }

            if (isExists = _db.Clientes.Any(c => c.Telefono.Trim() == cliente.Telefono.Trim()))
            {
                mensajeError = "El Telefono ya a sido registrado anteriormente.";
                return true;
            }

            mensajeError = string.Empty;
            return isExists;
        }

    }
}
