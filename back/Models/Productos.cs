using System.Runtime.Serialization;

namespace ProductosTest.Models
{
    [DataContract]
    public class Producto
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int IdTipo { get; set; } // FK
        [DataMember]
        public string Descripcion { get; set; }
        [DataMember]
        public double Valor { get; set; }
        [DataMember]
        public double Costo { get; set; }
    }
}