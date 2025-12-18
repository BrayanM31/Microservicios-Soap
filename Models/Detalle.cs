using System.Runtime.Serialization;

namespace ventasSOAP.Models
{
    [DataContract]
    public class Detalle
    {
        [DataMember]
        public int IdDetalle { get; set; }
        
        [DataMember]
        public int IdFactura { get; set; }
        
        [DataMember]
        public string Producto { get; set; } = string.Empty;
        
        [DataMember]
        public int Cantidad { get; set; }
        
        [DataMember]
        public decimal PrecioUnitario { get; set; }
        
        [DataMember]
        public decimal Subtotal { get; set; }

        public Detalle()
        {
            Cantidad = 0;
            PrecioUnitario = 0;
            Subtotal = 0;
        }

        public void CalcularSubtotal()
        {
            Subtotal = Cantidad * PrecioUnitario;
        }
    }
}