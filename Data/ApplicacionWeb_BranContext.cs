using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ApplicacionWeb_Bran.Models;

namespace ApplicacionWeb_Bran.Data
{
    public class ApplicacionWeb_BranContext : DbContext
    {
        public ApplicacionWeb_BranContext (DbContextOptions<ApplicacionWeb_BranContext> options)
            : base(options)
        {
        }

        public DbSet<ApplicacionWeb_Bran.Models.Cliente> Cliente { get; set; } = default!;
        public DbSet<ApplicacionWeb_Bran.Models.Oficina> Oficina { get; set; } = default!;
        public DbSet<ApplicacionWeb_Bran.Models.EmpleadosContables> EmpleadosContables { get; set; } = default!;
        public DbSet<ApplicacionWeb_Bran.Models.EmpleadoDeveloper> EmpleadoDeveloper { get; set; } = default!;
    }
}
