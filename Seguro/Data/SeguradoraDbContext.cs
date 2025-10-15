using Seguro.Models.administrador;
using Seguro.Models.cadastro;
//using Seguro.Models.cadastroAux;
//using Seguro.Models.CadastroParam;
using Microsoft.EntityFrameworkCore;
using Seguro.Models.parametro;

namespace Seguro.Data
{
    public class SeguradoraDbContext : DbContext
    {
        public SeguradoraDbContext(DbContextOptions<SeguradoraDbContext> options) : base(options)
        {

        }

        #region 'Administrador - Usuário'

        public DbSet<Usuario> USUARIO => Set<Usuario>();
        public DbSet<Perfil> PERFIL => Set<Perfil>();
        public DbSet<Modulo> MODULO => Set<Modulo>();
        public DbSet<Permissao> PERMISSAO => Set<Permissao>();

        #endregion
        

        #region 'Cadastro'

        //public DbSet<Assessoria> ASSESSORIA{ get; set; }
        //public DbSet<Censo> CENSO { get; set; }
        //public DbSet<CensoCidade> CENSOCIDADE { get; set; }
        public DbSet<Cidade> CIDADE { get; set; }
        //public DbSet<Corretor> CORRETOR { get; set; }
        public DbSet<EscritorioNegocio> ESCRITORIONEGOCIO { get; set; }
        public DbSet<TipoEmpresa> TIPOEMPRESA { get; set; }
        public DbSet<Estado> ESTADO { get; set; }
        public DbSet<OrgaoRegulador> ORGAOREGULADOR { get; set; }
        public DbSet<Produto> PRODUTO { get; set; }
        public DbSet<TipoVeiculo> TIPOVEICULO { get; set; }
        public DbSet<Status> STATUS { get; set; }

        #endregion

        #region 'Parâmetros'

        public DbSet<Cobertura> COBERTURA { get; set; }
        public DbSet<CalculoVersao> CALCULOVERSAO { get; set; }
        public DbSet<CalculoFormula> CALCULOFORMULA { get; set; }
        public DbSet<Agravo> AGRAVO { get; set; }

        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SeguradoraDbContext).Assembly);
            MapearPropriedadesEsquecidas(modelBuilder);
        }

        private void MapearPropriedadesEsquecidas(ModelBuilder modelBuilder)
        {
            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                var properties = entity.GetProperties().Where(p => p.ClrType == typeof(string));

                foreach (var property in properties)
                {
                    if (string.IsNullOrEmpty(property.GetColumnType())
                        && !property.GetMaxLength().HasValue)
                    {
                        //property.SetMaxLength(100);
                        property.SetColumnType("VARCHAR(100)");
                    }
                }
            }
        }
        

    }
}