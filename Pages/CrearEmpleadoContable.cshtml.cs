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
    public class CrearEmpleadoContableModel : PageModel
    {
        private readonly ApplicacionWeb_Bran.Data.ApplicacionWeb_BranContext _context;

        public CrearEmpleadoContableModel(ApplicacionWeb_Bran.Data.ApplicacionWeb_BranContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public EmpleadosContables EmpleadosContables { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.EmpleadosContables.Add(EmpleadosContables);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
