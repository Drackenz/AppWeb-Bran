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
    public class ListarEmpleadosContablesModel : PageModel
    {
        private readonly ApplicacionWeb_Bran.Data.ApplicacionWeb_BranContext _context;

        public ListarEmpleadosContablesModel(ApplicacionWeb_Bran.Data.ApplicacionWeb_BranContext context)
        {
            _context = context;
        }

        public IList<EmpleadosContables> EmpleadosContables { get;set; } = default!;

        public async Task OnGetAsync()
        {
            EmpleadosContables = await _context.EmpleadosContables.ToListAsync();
        }
    }
}
