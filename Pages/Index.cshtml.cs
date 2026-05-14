using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ApplicacionWeb_Bran.Pages
{
    public class IndexModel : PageModel
    {
        // Lo del capítulo anterior
        public List<string> visitantes = new List<string>();

        // NUEVO: para el ejercicio pág. 40
        public DateTime FechaCreacion { get; set; }
        public int DiasTranscurridos { get; set; }

        public void OnGet()
        {
            visitantes.Add("Matias");
            visitantes.Add("Micaela");
            visitantes.Add("Andres");
            visitantes.Add("Marta");

          
            FechaCreacion = new DateTime(2025, 5, 13);
            DateTime hoy = DateTime.Now;
            DiasTranscurridos = (int)(hoy - FechaCreacion).TotalDays;
        }
    }
}