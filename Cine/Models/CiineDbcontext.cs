using Microsoft.EntityFrameworkCore;
using Cine.Models;
namespace Cine.Models
{
    using Microsoft.EntityFrameworkCore;
    public class CiineDbcontext: DbContext

    {
        public CiineDbcontext(DbContextOptions db): base(db)
        {
            
        }
        public DbSet<PeliculaModel> Peliculas { get; set; }
        public DbSet<SalaModel> Salas { get; set; }
        public DbSet<FuncionModel> Funciones { get; set; }
        public DbSet<ClienteModel> Clientes { get; set; }
        public DbSet<Cine.Models.AdministradorModel> AdministradorModel { get; set; }


    }
}
