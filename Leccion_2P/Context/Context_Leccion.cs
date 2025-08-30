using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

namespace Leccion_CarmenQuijije.Context
{
    public class Context_Leccion : DbContext
    {
        public DbSet<Models.Empleado> Empleados => Set<Models.Empleado>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=PC15_LAB1;Database=BASE_DATOS;Trusted_Connection=True;TrustServerCertificate=True;");
        }

    }
}