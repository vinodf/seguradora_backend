using Seguro.Models.administrador;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Extensions.Hosting;
using System.Reflection.Emit;

namespace Seguro.Data.Configuration.administrador
{
    public class PermissaoConfiguration : IEntityTypeConfiguration<Permissao>
    {
        public void Configure(EntityTypeBuilder<Permissao> builder)
        {
            builder.ToTable("Permissao");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Nome).HasColumnType("VARCHAR(80)").HasComment("Nome da Permissão").IsRequired();
            builder.Property(p => p.Ativo).HasConversion<int>().HasDefaultValueSql("1").HasComment("Status de registro de Permissão Ativo");

            builder.HasMany(p => p.Perfis)
               .WithMany(p => p.Permissoes)
               .UsingEntity(p => p.ToTable("PerfilPermissao"));

            builder.HasOne(e => e.Modulo)
                .WithMany(u => u.Permissoes)
                .HasForeignKey(e => e.ModuloId)
                .IsRequired();
        }


    }
}
