using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Seguro.Models.cadastro;

namespace Seguro.Data.Configuration.cadastro
{
    public class ProdutoConfiguration : IEntityTypeConfiguration<Produto>
    {

        public void Configure(EntityTypeBuilder<Produto> builder)
        {
            builder.ToTable("Produto");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Nome).HasColumnType("VARCHAR(250)").HasComment("Nome do Produto ").IsRequired();
            builder.Property(p => p.Ordem).HasColumnType("INT").HasComment("Ordem do Produto");
            builder.Property(p => p.Ativo).HasConversion<int>().HasDefaultValueSql("1").HasComment("Status do Registro do Produto. Se estiver sido excluído estará como Registro como false(0)");
            
        }

    }
}
