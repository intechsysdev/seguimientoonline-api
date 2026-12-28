using Microsoft.EntityFrameworkCore;
using SeguimientoOnline.Models;

namespace SeguimientoOnline.DataBase
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options
    )
        : base(options)
        {

        }

        public ApplicationDbContext()
        {

        }

        public DbSet<ReportE> Reports { get; set; }
        public DbSet<DatosFormularioE> datos_formulario { get; set; }
        
    }
}
