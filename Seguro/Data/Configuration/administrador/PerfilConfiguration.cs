using Seguro.Models.administrador;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Seguro.Data.Configuration.administrador
{
    public class PerfilConfiguration : IEntityTypeConfiguration<Perfil>
    {
        public void Configure(EntityTypeBuilder<Perfil> builder)
        {
            builder.ToTable("Perfil");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Nome).HasColumnType("VARCHAR(50)").HasComment("Nome do Perfil");
            builder.Property(p => p.Interno).HasConversion<int>().HasDefaultValueSql("1").HasComment("Se o Perfil é Interno da empresa");
            builder.Property(p => p.Ativo).HasConversion<int>().HasDefaultValueSql("1").HasComment("Status do registro Ativo ");

            builder.HasMany(e => e.Usuarios)
                .WithOne(e => e.Perfil)
                .HasForeignKey(e => e.PerfilId)
                .IsRequired(false);

        }

    }
}
