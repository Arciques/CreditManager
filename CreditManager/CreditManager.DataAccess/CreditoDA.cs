using CreditManager.Entities;
using CreditManager.Utilities;
using Microsoft.EntityFrameworkCore;

namespace CreditManager.DataAccess
{
    public class CreditoDA
    {
        private readonly CreditDbContext _db;

        public CreditoDA(CreditDbContext db)
        {
            _db = db;
        }

        public async Task<List<Credito>> GetCredito(string filtro, DateTime FechaSeleccionada)
        {
            List<Credito> creditos = new List<Credito>();

            switch (filtro)
            {
                case "AllRecord":
                    creditos = await _db.Creditos
                        .AsNoTracking()
                        .Include(c => c.Cliente)
                        .Include(c => c.Pagos)
                        .OrderBy(c => c.FechaRegistro)
                        .OrderByDescending(c => c.Estatus)
                        .ToListAsync();
                    break;
                case "Record":
                    DateTime inicioMes = new DateTime(FechaSeleccionada.Year, FechaSeleccionada.Month, 1);
                    DateTime finMes = inicioMes.AddMonths(1).AddDays(-1);
                    creditos = await _db.Creditos
                        .AsNoTracking()
                        .Include(c => c.Cliente)
                        .Include(c => c.Pagos)
                        .Where(c => c.FechaRegistro >= inicioMes && c.FechaRegistro <= finMes)
                        .OrderBy(c => c.FechaRegistro)
                        .OrderByDescending(c => c.Estatus)
                        .ToListAsync();
                    break;
                case "Current":
                    creditos = await _db.Creditos
                        .AsNoTracking()
                        .Include(c => c.Cliente)
                        .Include(c => c.Pagos)
                        .Where(c => c.Estatus == "Vigente")
                        .ToListAsync();
                    break;
                case "Week":
                    DateTime inicioSemana = FechaSeleccionada.StartOfWeek(DayOfWeek.Monday);
                    DateTime finSemana = inicioSemana.AddDays(6);
                    creditos = await _db.Creditos
                        .AsNoTracking()
                        .Include(c => c.Cliente)
                        .Include(c => c.Pagos)
                        .Where(c => c.Pagos.Any(p => p.FechaCompromiso >= inicioSemana && p.FechaCompromiso <= finSemana) && c.Estatus == "Vigente")
                        .ToListAsync();

                    break;
            }

            return creditos;

        }

        public async Task SaveCredito(UserSession? session, Credito credito, List<FechasPago> pagosSimulados)
        {
            Credito creditonew = new Credito()
            {
                ClienteID = credito.ClienteID,
                FechaRegistro = DateTime.Now,
                FechaInicio = pagosSimulados.First().FechaPago,
                FechaFinal = pagosSimulados.Last().FechaPago,
                Monto = credito.Monto,
                Plazos = credito.Plazos,
                PeriodoPago = credito.PeriodoPago,
                Interes = credito.Interes,
                UsuarioID = session == null ? 1 : session.UsuarioLogin.UsuarioID,
                Estatus = "Vigente",
                Activo = true,
                Pagos = new List<Pago>()
            };

            foreach (var ps in pagosSimulados)
            {
                var pagonew = new Pago()
                {
                    Credito = creditonew,
                    FechaCompromiso = ps.FechaPago,
                    FechaPago = ps.FechaPago,
                    Monto = ps.MontoPago,
                    NumCuota = ps.NumeroPago,
                    Estatus = "Pendiente"
                };
                creditonew.Pagos.Add(pagonew);
            }

            _db.Creditos.Add(creditonew);
            _db.SaveChanges();
        }

        public async Task SaveCreditoFromExcel(UserSession? session, Credito credito, List<FechasPago> pagosSimulados)
        {
            Credito creditonew = new Credito()
            {
                ClienteID = credito.ClienteID,
                FechaRegistro = credito.FechaInicio,
                FechaInicio = pagosSimulados.First().FechaPago,
                FechaFinal = pagosSimulados.Last().FechaPago,
                Monto = credito.Monto,
                Plazos = credito.Plazos,
                PeriodoPago = credito.PeriodoPago,
                Interes = credito.Interes,
                UsuarioID = session == null ? 1 : session.UsuarioLogin.UsuarioID,
                Estatus = "Vigente",
                Activo = true,
                Pagos = new List<Pago>()
            };

            foreach (var ps in pagosSimulados)
            {
                var pagonew = new Pago()
                {
                    Credito = creditonew,
                    FechaCompromiso = ps.FechaPago,
                    FechaPago = ps.FechaPago,
                    Monto = ps.MontoPago,
                    NumCuota = ps.NumeroPago,
                    Estatus = "Pendiente"
                };
                creditonew.Pagos.Add(pagonew);
            }

            _db.Creditos.Add(creditonew);
            _db.SaveChanges();
        }
    }
}
