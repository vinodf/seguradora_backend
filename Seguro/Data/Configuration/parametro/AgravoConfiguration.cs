using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Seguro.Models.parametro;

namespace Seguro.Data.Configuration.parametro
{
    public class AgravoConfiguration : IEntityTypeConfiguration<Agravo>
    {

        public void Configure(EntityTypeBuilder<Agravo> builder)
        {
            builder.ToTable("Agravo");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Ano).HasColumnType("INT").HasComment("Ano de referência das Taxas").IsRequired();
            builder.Property(p => p.Aumento).HasColumnType("DECIMAL(11,6)").HasComment("Percentual de Aumento ANTT");
            builder.Property(p => p.Percentual).HasColumnType("DECIMAL(11,6)").HasComment("Percentual de Agravo. ");
            builder.Property(p => p.Observacao).HasColumnType("VARCHAR(250)").HasComment("Observação do Agravo");
            builder.Property(p => p.Inflacao).HasColumnType("DECIMAL(11,6)").HasComment("Percentual da Inflação");
            builder.Property(p => p.Ipca).HasColumnType("DECIMAL(11,6)").HasComment("Percentual de IPCA");
            builder.Property(p => p.AgravoItens).HasColumnType("DECIMAL(11,6)").HasComment("Percentual do Agravo de Itens");
            builder.Property(p => p.QtdItensDe).HasColumnType("INT").HasComment("Quantide inicial de Itens");
            builder.Property(p => p.QtdItensAte).HasColumnType("INT").HasComment("Quantide final de Itens");
            builder.Property(p => p.AgravoItensDm).HasColumnType("DECIMAL(11,6)").HasComment("Percentual do Agravo de Itens DM");
            builder.Property(p => p.QtdItensDeDm).HasColumnType("INT").HasComment("Quantide inicial de Itens DM");
            builder.Property(p => p.QtdItensAteDm).HasColumnType("INT").HasComment("Quantide final de Itens DM");
            builder.Property(p => p.AnttCol).HasColumnType("INT").HasComment("ANTT Col (???????)"); 
            builder.Property(p => p.Ativo).HasConversion<int>().HasDefaultValueSql("1").HasComment("Status do Registro do Item. Se estiver sido excluído estará como Registro como false(0)");
            builder.Property(p => p.DataCadastro).HasDefaultValueSql("NOW()").ValueGeneratedOnAdd().HasComment("Data de Cadastro do Item na base de Dados");
            builder.Property(p => p.DataExclusao).HasColumnType("TIMESTAMP").HasComment("Data de Exclusão Lógica do Item");

            builder.HasOne(e => e.CalculoVersao)
                .WithMany(a => a.Agravos)
                .HasForeignKey(e => e.CalculoVersaoId)
                .IsRequired();

        }

    }
}
