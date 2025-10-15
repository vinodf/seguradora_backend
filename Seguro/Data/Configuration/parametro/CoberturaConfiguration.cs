using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Seguro.Models.parametro;

namespace Seguro.Data.Configuration.parametro
{
    public class CoberturaConfiguration : IEntityTypeConfiguration<Cobertura>
    {

        public void Configure(EntityTypeBuilder<Cobertura> builder)
        {
            builder.ToTable("Cobertura");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Nome).HasColumnType("VARCHAR(250)").HasComment("Nome da Cobertura").IsRequired();
            builder.Property(p => p.Ordem).HasColumnType("INT").HasComment("Ordem da Cobertura");
            builder.Property(p => p.Visualiza).HasColumnType("VARCHAR(250)").HasComment("Quem visualiza a cobertura");
            builder.Property(p => p.DataCadastro).HasDefaultValueSql("NOW()").ValueGeneratedOnAdd().HasComment("Data de Cadastro da Cobertura na base de Dados");
            builder.Property(p => p.DataExclusao).HasColumnType("TIMESTAMP").HasComment("Data de Exclusão Lógica da Cobertura");
            builder.Property(p => p.Servico).HasConversion<int>().HasDefaultValueSql("0").HasComment("Status para saber se é ou não Serviço.");
            builder.Property(p => p.Ativo).HasConversion<int>().HasDefaultValueSql("1").HasComment("Status do Registro do Item. Se estiver sido excluído estará como Registro como false(0)");
        }

    }
}
