using Seguro.Models.cadastro;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Seguro.Data.Configuration.cadastro
{
    public class EstadoConfiguration : IEntityTypeConfiguration<Estado>
    {
        public void Configure(EntityTypeBuilder<Estado> builder)
        {
            builder.ToTable("Estado").HasComment("Tabela de Cadastro de Estado");
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Nome).HasColumnType("VARCHAR(250)").HasComment("Nome do Estado ").IsRequired();
            builder.Property(a => a.Sigla).HasColumnType("CHAR(2)").HasComment("Sigla do Estado");

            builder.HasMany(a => a.Cidades)
              .WithOne(e => e.Estado)
              .HasForeignKey(e => e.EstadoId)
              .IsRequired(false);

            /*
            builder.HasMany(a => a.CensosCidade)
              .WithOne(e => e.Estado)
              .HasForeignKey(e => e.EstadoId)
              .IsRequired(false);

            builder.HasMany(p => p.Franquias)
                .WithMany(p => p.Estados);
            */
        }
    }
}
