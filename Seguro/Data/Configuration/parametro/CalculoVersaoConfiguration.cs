using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Seguro.Models.parametro;

namespace Seguro.Data.Configuration.parametro
{
    public class CalculoVersaoConfiguration : IEntityTypeConfiguration<CalculoVersao>
    {
        public void Configure(EntityTypeBuilder<CalculoVersao> builder)
        {
            builder.ToTable("CalculoVersao");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Nome).HasColumnType("VARCHAR(250)").HasComment("Nome da Versão do Cálculo").IsRequired();
            builder.Property(p => p.Descricao).HasColumnType("VARCHAR(250)").HasComment("Descrição da Versão do Cálculo");
            builder.Property(p => p.QtdDiasAplicacao).HasColumnType("INT").HasDefaultValueSql("0").ValueGeneratedOnAdd().HasComment("Número de dias para que o cálculo entre em atividade. ");
            builder.Property(p => p.DescricaoInterna).HasColumnType("VARCHAR(250)").HasComment("Descrição da Interna da empresa para a Versão do Cálculo");
            builder.Property(p => p.DataConferido).HasComment("Data de Conferido da Versão do Cálculo na base de Dados");
            builder.Property(p => p.DataCadastro).HasDefaultValueSql("NOW()").ValueGeneratedOnAdd().HasComment("Data de Cadastro da Versão do Cálculo na base de Dados");
            builder.Property(p => p.DataExclusao).HasColumnType("TIMESTAMP").HasComment("Data de Exclusão Lógica da Versão do Cálculo");
            builder.Property(p => p.DataAlteracao).HasColumnType("TIMESTAMP").HasComment("Data de Aletração da Versão do Cálculo");
            builder.Property(p => p.Ativo).HasConversion<int>().HasDefaultValueSql("1").HasComment("Status do Registro do Item. Se estiver sido excluído estará como Registro como false(0)");

            builder.HasMany(e => e.Agravos)
                .WithOne(e => e.CalculoVersao)
                .HasForeignKey(e => e.CalculoVersaoId)
                .IsRequired(false);

        }
    }
}
