// Models/Empleado.cs
namespace ApplicacionWeb_Bran.Models
{
    public class Empleado
    {
        public int id { get; set; }
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public string Email { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Departamento { get; set; }
    }
}