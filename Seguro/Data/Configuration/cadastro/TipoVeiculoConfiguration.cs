using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Seguro.Models.cadastro;

namespace Seguro.Data.Configuration.cadastro
{
    public class TipoVeiculoConfiguration : IEntityTypeConfiguration<TipoVeiculo>
    {

        public void Configure(EntityTypeBuilder<TipoVeiculo> builder)
        {
            builder.ToTable("TipoVeiculo");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Nome).HasColumnType("VARCHAR(250)").HasComment("Nome do Tipo de Veículo ").IsRequired();
            builder.Property(p => p.Codigoi4pro).HasColumnType("INT").HasComment("Código I4 pro");
            builder.Property(p => p.CodigoChar).HasColumnType("CHAR(5)").HasComment("Código Char");
            builder.Property(p => p.Ativo).HasConversion<int>().HasDefaultValueSql("1").HasComment("Status do Registro do Tipo de Veículos. Se estiver sido excluído estará como Registro como false(0)");

        }
    }
}
