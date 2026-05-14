namespace ApplicacionWeb_Bran.Models
{
    public class EmpleadosContables : Empleado  
    {
        public int RegistrosCreados { get; set; }
        public int FacturasCreadas { get; set; }
    }
}