using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using Universidade.Domain.Entities;

namespace Universidade.Infrastructure.Contexts
{
    public class UniversidadeContext : DbContext
    {
        public UniversidadeContext() { }

        public DbSet<EnderecoEntities> Enderecos { get; set; }
        public DbSet<DepartamentoEntities> Departamentos { get; set; }
        public DbSet<CursoEntities> Cursos { get; set; }
        public DbSet<UsuarioEntities> Usuarios { get; set; }
        public DbSet<PerfilEntities> Perfis { get; set; }

        public UniversidadeContext(DbContextOptions<UniversidadeContext> options) : base(options) { }

/*        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EnderecoEntities>(new EnderecoEntitiesMap().Configure);
            modelBuilder.Entity<DepartamentoEntities>(new DepartamentoEntitiesMap().Configure);
            modelBuilder.Entity<ProfessorEntities>(new ProfessorEntitiesMap().Configure);
            modelBuilder.Entity<CursoEntities>(new CursoEntitiesMap().Configure);
            modelBuilder.Entity<AlunoEntities>(new AlunoEntitiesMap().Configure);
            modelBuilder.Entity<UsuarioEntities>(new UsuarioEntitiesMap().Configure);
            modelBuilder.Entity<PerfilEntities>(new PerfilEntitiesMap().Configure);
        }*/
    }
}