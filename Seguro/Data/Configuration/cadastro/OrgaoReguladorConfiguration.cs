using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Seguro.Models.cadastro;

namespace Seguro.Data.Configuration.cadastro
{
    public class OrgaoReguladorConfiguration : IEntityTypeConfiguration<OrgaoRegulador>
    {

        public void Configure(EntityTypeBuilder<OrgaoRegulador> builder)
        {
            builder.ToTable("OrgaoRegulador").HasComment("Tabela de Cadastro de Órgão Regulador");
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Nome).HasColumnType("VARCHAR(250)").HasComment("Nome do Órgão Regulador ").IsRequired();
            builder.Property(p => p.Codigoi4pro).HasColumnType("INT").HasComment("Código CodigoI4Pro");
            builder.Property(p => p.Ativo).HasConversion<int>().HasDefaultValueSql("1").HasComment("Status do Registro do Órgão Regulador. Se estiver sido excluído estará como Registro como false(0)");
            builder.Property(p => p.LegislacaoId).HasColumnType("INT").HasComment("ID do registro da Legislação");
//            builder.Property(p => p.LegislacaoId).HasColumnType("VARCHAR(100)").HasComment("Nome da Legislação");

        }

    }
}
