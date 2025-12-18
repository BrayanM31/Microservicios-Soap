using System;
using System.Collections.Generic;
using System.Linq;
using ventasSOAP.Models;

namespace ventasSOAP.Services
{
    public class FacturaService : IFactura
    {
        private static readonly List<Factura> listaFacturas = new List<Factura>();
        private static int contadorId = 1;

        public string RegistrarFactura(Factura factura)
        {
            try
            {
                if (factura == null)
                    return "Error: Factura es nula";

                factura.IdFactura = contadorId++;
                
                if (factura.Detalles == null)
                {
                    factura.Detalles = new List<Detalle>();
                }
                
                decimal total = 0;
                int itemsCount = 0;
                
                foreach (var detalle in factura.Detalles)
                {
                    if (detalle != null)
                    {
                        detalle.IdFactura = factura.IdFactura;
                        detalle.CalcularSubtotal();
                        total += detalle.Subtotal;
                        itemsCount++;
                    }
                }
                
                factura.Total = total;
                listaFacturas.Add(factura);
                
                return $"Factura registrada exitosamente. ID: {factura.IdFactura}, Total: ${factura.Total:F2}, Items: {itemsCount}";
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        public List<Factura> ObtenerFacturas()
        {
            return listaFacturas;
        }

        public Factura ObtenerFacturaPorId(int idFactura) // Quitado el ?
{
    return listaFacturas.FirstOrDefault(f => f.IdFactura == idFactura);
}

        public int ContarFacturas()
        {
            return listaFacturas.Count;
        }
    }
}