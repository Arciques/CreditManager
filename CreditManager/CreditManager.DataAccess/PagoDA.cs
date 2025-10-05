using CreditManager.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditManager.DataAccess
{
    public class PagoDA
    {
        private readonly CreditDbContext _db;
        public PagoDA(CreditDbContext db)
        {
            _db = db;
        }

        public List<Pago> GetPagoByCreditoID(int creditoID)
        {
            List<Pago> pagos = new List<Pago>();
            pagos = _db.Pagos.Where(p => p.CreditoID == creditoID).ToList();

            return pagos;
        }

        public Pago GetPagoByWeek(int creditoID, DateTime inicioSemana, DateTime finSemana)
        {
            Pago pago = new Pago();
            pago = _db.Pagos.Where(p => p.CreditoID == creditoID && p.FechaCompromiso >= inicioSemana && p.FechaCompromiso <= finSemana).FirstOrDefault();

            return pago;
        }

        public async Task SavePago(int pagoID, int creditoID, DateTime fechaPago)
        {
            Pago pago = await _db.Pagos.FindAsync(pagoID);
            pago.FechaPago = fechaPago;
            pago.Estatus = "Pagado";

            await _db.SaveChangesAsync();

            await ValidarPagosPendientesCredito(creditoID);
        }

        public async Task SavePagos(int pagoID, int creditoID, DateTime fechaPago, bool estatus)
        {
            Pago pagoDB = await _db.Pagos.FindAsync(pagoID);

            if (pagoDB != null)
            {
                pagoDB.FechaPago = fechaPago;
                pagoDB.Estatus = estatus == true ? "Pagado" : "Pendiente";
            }

            await _db.SaveChangesAsync();

            await ValidarPagosPendientesCredito(creditoID);
        }

        public async Task ValidarPagosPendientesCredito(int creditoID)
        {
            bool tienePendientes = await _db.Pagos
                .AnyAsync(p => p.CreditoID == creditoID && p.Estatus == "Pendiente");

            if (!tienePendientes)
            {
                Credito credito = await _db.Creditos.FindAsync(creditoID);
                credito.Estatus = "Finalizado";
                await _db.SaveChangesAsync();
            }
        }
    }
}
