using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ApplicacionWeb_Bran.Data;
using ApplicacionWeb_Bran.Models;

namespace ApplicacionWeb_Bran.Pages
{
    public class ListarEmpleadosDeveloperModel : PageModel
    {
        private readonly ApplicacionWeb_Bran.Data.ApplicacionWeb_BranContext _context;

        public ListarEmpleadosDeveloperModel(ApplicacionWeb_Bran.Data.ApplicacionWeb_BranContext context)
        {
            _context = context;
        }

        public IList<EmpleadoDeveloper> EmpleadoDeveloper { get;set; } = default!;

        public async Task OnGetAsync()
        {
            EmpleadoDeveloper = await _context.EmpleadoDeveloper.ToListAsync();
        }
    }
}
