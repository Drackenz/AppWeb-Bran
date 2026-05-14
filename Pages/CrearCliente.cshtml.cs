using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ApplicacionWeb_Bran.Data;
using ApplicacionWeb_Bran.Models;

namespace ApplicacionWeb_Bran.Pages
{
    public class CrearClienteModel : PageModel
    {
        private readonly ApplicacionWeb_Bran.Data.ApplicacionWeb_BranContext _context;

        public CrearClienteModel(ApplicacionWeb_Bran.Data.ApplicacionWeb_BranContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Cliente Cliente { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Cliente.Add(Cliente);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
