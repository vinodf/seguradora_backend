using Seguro.Models.cadastro;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Seguro.Data.Configuration.cadastro
{
    public class CidadeConfiguration : IEntityTypeConfiguration<Cidade>
    {
        public void Configure(EntityTypeBuilder<Cidade> builder)
        {
            builder.ToTable("Cidade").HasComment("Tabela de Cadastro de Cidade");
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Nome).HasColumnType("VARCHAR(250)").HasComment("Nome da Cidade ").IsRequired();
            
            builder.HasOne(e => e.Estado)
               .WithMany(u => u.Cidades)
               .HasForeignKey(e => e.EstadoId)
               .IsRequired();
            /*
            builder.HasMany(a => a.CensosCidade)
              .WithOne(e => e.Cidade)
              .HasForeignKey(e => e.CidadeId)
              .IsRequired(false);
            */
        }
    }
}
