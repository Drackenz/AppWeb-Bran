using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ApplicacionWeb_Bran.Pages
{
    public class ClientesModel : PageModel
    {
        public List<string> Clientes { get; set; }

        public void OnGet()
        {
            Clientes = new List<string>
            {
                "Ana García",
                "Pedro Martínez",
                "Lucía Fernández",
                "Roberto Silva"
            };
        }
    }
}