
namespace ApplicacionWeb_Bran.Models
{
    public class Oficina
    {
        public int id { get; set; }
        public string ubicacion { get; set; }
        public int cantidadMaximaEmpleados { get; set; }
        public bool atencionClientes { get; set; }
    }
}