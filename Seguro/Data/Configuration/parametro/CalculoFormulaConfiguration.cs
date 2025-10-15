using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Seguro.Models.parametro;

namespace Seguro.Data.Configuration.parametro
{
    public class CalculoFormulaConfiguration : IEntityTypeConfiguration<CalculoFormula>
    {
        public void Configure(EntityTypeBuilder<CalculoFormula> builder)
        {
            builder.ToTable("CalculoFormula");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Formula).HasColumnType("TEXT").HasComment("Fórmula do Calculo para a situação(Tipo, Versao, Cobertura e Modalidade)").IsRequired();
            builder.Property(p => p.Tipo).HasConversion<int>().HasComment("Tipo :  EX: 1 = cotador, 2 = premio cheio endosso, 3 = pro rata endosso, 4 = cancelamento apolice e endosso e exclusao de item (endosso), 5 = premio cheio faturamento, 6 = pro rata faturamento, 7 = cancelamento apolice e endosso");
            builder.Property(p => p.DataCadastro).HasDefaultValueSql("NOW()").ValueGeneratedOnAdd().HasComment("Data de Cadastro da Versão do Cálculo na base de Dados");
            builder.Property(p => p.DataExclusao).HasColumnType("TIMESTAMP").HasComment("Data de Exclusão Lógica da Versão do Cálculo");
            builder.Property(p => p.ModalidadeId).HasColumnType("INT").HasComment("Modalidade na Formula do Cálculo");
            builder.Property(p => p.Ativo).HasConversion<int>().HasDefaultValueSql("1").HasComment("Status do Registro do Item. Se estiver sido excluído estará como Registro como false(0)");

            builder.HasOne(e => e.CalculoVersao)
               .WithMany(u => u.CalculoFormulas)
               .HasForeignKey(e => e.CalculoVersaoId)
               .IsRequired();

            builder.HasOne(e => e.Cobertura)
               .WithMany(u => u.CalculoFormulas)
               .HasForeignKey(e => e.CoberturaId)
               .IsRequired();

        }
    }
}
