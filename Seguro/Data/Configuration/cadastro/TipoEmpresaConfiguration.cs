using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Seguro.Models.cadastro;

namespace Seguro.Data.Configuration.cadastro
{
    public class TipoEmpresaConfiguration : IEntityTypeConfiguration<TipoEmpresa>
    {

        public void Configure(EntityTypeBuilder<TipoEmpresa> builder)
        {
            builder.ToTable("TipoEmpresa");
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Nome).HasColumnType("VARCHAR(250)").HasComment("Nome do Tipo de Empresa ").IsRequired();
            builder.Property(p => p.DataCadastro).HasDefaultValueSql("NOW()").ValueGeneratedOnAdd().HasComment("Data de Cadastro do Tipo Empresa na base de Dados");
            builder.Property(p => p.DataExclusao).HasColumnType("TIMESTAMP").HasComment("Data de Exclusão Lógica do Tipo Empresa");
            builder.Property(p => p.Ativo).HasConversion<int>().HasDefaultValueSql("1").HasComment("Status do Registro da Tipo Empresa. Se estiver sido excluído estará como Registro como false(0)");

            builder.HasMany(e => e.EscritoriosNegocio)
                .WithOne(e => e.TipoEmpresa)
                .HasForeignKey(e => e.TipoEmpresaId)
                .IsRequired(false);            
        }

    }
}
