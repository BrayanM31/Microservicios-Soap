using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace ventasSOAP.Models
{
    [DataContract]
    public class Factura
    {
        [DataMember]
        public int IdFactura { get; set; }
        
        [DataMember]
        public string NumeroFactura { get; set; } = string.Empty;
        
        [DataMember]
        public DateTime Fecha { get; set; }
        
        [DataMember]
        public string Cliente { get; set; } = string.Empty;
        
        [DataMember]
        public string RucCliente { get; set; } = string.Empty;
        
        [DataMember]
        public decimal Total { get; set; }
        
        [DataMember(Name = "Detalles")] // Cambiado: eliminado IsRequired
        public List<Detalle> Detalles { get; set; } // Cambiado: eliminado el nullable ?

        public Factura()
        {
            Detalles = new List<Detalle>();
            Fecha = DateTime.Now;
        }
    }
}