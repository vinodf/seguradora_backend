using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Seguro.Models.cadastro;

namespace Seguro.Data.Configuration.cadastro
{
    public class StatusConfiguration : IEntityTypeConfiguration<Status>
    {
        public void Configure(EntityTypeBuilder<Status> builder)
        {
            builder.ToTable("Status");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Nome).HasColumnType("VARCHAR(250)").HasComment("Nome do Status").IsRequired();
            builder.Property(p => p.Ativo).HasConversion<int>().HasDefaultValueSql("1").HasComment("Status do Registro do Item. Se estiver sido excluído estará como Registro como false(0)");
            builder.Property(p => p.DataCadastro).HasColumnType("TIMESTAMP").HasDefaultValueSql("NOW()").ValueGeneratedOnAdd().HasComment("Data de Cadastro do item na base de Dados");
            builder.Property(p => p.DataExclusao).HasColumnType("TIMESTAMP").HasComment("Data de Exclusão Lógica do Item");

            builder.HasMany(p => p.Perfis)
               .WithMany(p => p.Status)
               .UsingEntity(p => p.ToTable("StatusPerfil"));

            builder.HasOne(e => e.Modulo)
               .WithMany(u => u.Status)
               .HasForeignKey(e => e.ModuloId)
               .IsRequired();
        }
    }
}
