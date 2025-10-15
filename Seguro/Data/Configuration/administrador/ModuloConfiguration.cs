using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Extensions.Hosting;
using Seguro.Models.administrador;

namespace Seguro.Data.Configuration.administrador
{
    public class ModuloConfiguration : IEntityTypeConfiguration<Modulo>
    {
        public void Configure(EntityTypeBuilder<Modulo> builder)
        {
            builder.ToTable("Modulo");
            builder.HasKey(m => m.Id);
            builder.Property(m => m.Nome).HasColumnType("VARCHAR(80)").HasComment("Nome do módulo").IsRequired();
            builder.Property(m => m.Grupo).HasColumnType("VARCHAR(80)").HasComment("Grupo ao qual o módulo pertence");
            builder.Property(m => m.Icone).HasColumnType("VARCHAR(80)").HasComment("ìcone para representação do módulo");
            builder.Property(m => m.URL).HasColumnType("VARCHAR(80)").HasComment("URL do módulo");
            builder.Property(m => m.Ativo).HasConversion<int>().HasDefaultValueSql("1").HasComment("Status do Registro Ativo do Módulo");

            builder.HasOne(e => e.ModuloPai)
                .WithMany(u => u.Modulos)
                .HasForeignKey(e => e.ModuloPaiId)
                .IsRequired(false);

            builder.HasMany(e => e.Permissoes)
                .WithOne(e => e.Modulo)
                .HasForeignKey(e => e.ModuloId)
                .IsRequired(false);

            builder.HasMany(e => e.Status)
                .WithOne(e => e.Modulo)
                .HasForeignKey(e => e.ModuloId)
                .IsRequired(false);

        }
    }
}
