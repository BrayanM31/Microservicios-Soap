using System.Collections.Generic;
using CoreWCF;
using ventasSOAP.Models;

namespace ventasSOAP.Services
{
    [ServiceContract]
    public interface IFactura
    {
        [OperationContract]
        string RegistrarFactura(Factura factura);
        
        [OperationContract]
        List<Factura> ObtenerFacturas();
        
        [OperationContract]
        Factura ObtenerFacturaPorId(int idFactura); // Quitado el ?
        
        [OperationContract]
        int ContarFacturas();
    }
}