using System.Data.Entity;

namespace ControlAsistencia.Models
{
    public class ControlAsistenciaContext : DbContext
    {
        public ControlAsistenciaContext() : base("name=ControlAsistenciaDB")
        {
            Database.SetInitializer<ControlAsistenciaContext>(null);
        }

        public DbSet<Persona> Personas { get; set; }
        public DbSet<Asistencia> Asistencias { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Asistencia>()
                .HasRequired(a => a.Persona)
                .WithMany(p => (System.Collections.Generic.ICollection<Asistencia>)p.Asistencias)
                .HasForeignKey(a => a.PersonaId)
                .WillCascadeOnDelete(true);

            base.OnModelCreating(modelBuilder);
        }
    }
}