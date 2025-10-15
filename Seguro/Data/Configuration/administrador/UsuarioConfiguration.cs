using Seguro.Models.administrador;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Metadata;

namespace Seguro.Data.Configuration.administrador
{
    public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.ToTable("Usuario");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Nome).HasColumnType("VARCHAR(100)").HasComment("Nome do Usuário cadastrado ").IsRequired();
            builder.Property(p => p.Email).HasColumnType("VARCHAR(200)").HasComment("E-mail do usuário que será usado para fazer login no sistema").IsRequired();
            builder.Property(p => p.Apelido).HasColumnType("VARCHAR(50)").HasComment("Apelido o qual o usuário gostaria de ser chamado");
            builder.Property(p => p.Senha).HasColumnType("VARCHAR(500)").HasComment("Senha encriptografada do usuário").IsRequired();
            builder.Property(p => p.DataCadastro).HasDefaultValueSql("NOW()").ValueGeneratedOnAdd().HasComment("Data de Cadastro do Usuário na base de Dados");
            builder.Property(p => p.DataExclusao).HasColumnType("TIMESTAMP").HasComment("Data de Exclusão Lógica do Usuário");
            builder.Property(p => p.Ativo).HasConversion<int>().HasDefaultValueSql("1").HasComment("Status do Registro do Usuário. Se estiver sido excluído estarácomo Registro como false(0)");
            
            builder.HasOne(e => e.Perfil)
                .WithMany(u => u.Usuarios)
                .HasForeignKey(e => e.PerfilId)
                .IsRequired();

            builder.HasOne(e => e.EscritorioNegocio)
               .WithMany(u => u.Usuarios)
               .HasForeignKey(e => e.EscritorioNegocioId)
               .IsRequired();

        }
    }
}
