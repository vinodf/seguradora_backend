using Seguro.Models.cadastro;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Seguro.Data.Configuration.cadastro
{
    public class EscritorioNegocioConfiguration : IEntityTypeConfiguration<EscritorioNegocio>
    {
        public void Configure(EntityTypeBuilder<EscritorioNegocio> builder)
        {
            builder.ToTable("EscritorioNegocio").HasComment("Tabela de Cadastro de Escritorio de Negócio");
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Nome).HasColumnType("VARCHAR(250)").HasComment("Nome do Corretor ").IsRequired();
            builder.Property(a => a.Susep).HasColumnType("VARCHAR(50)").HasComment("Código SUSEP ");
            builder.Property(a => a.SusepAntigo).HasColumnType("VARCHAR(50)").HasComment("Código SUSEP ANTIGO ");
            builder.Property(a => a.Ativo).HasConversion<int>().HasComment("Status de rtegistro Ativo doEscritorio de Negocio ").HasDefaultValueSql("1");
            builder.Property(a => a.Email).HasColumnType("VARCHAR(250)").HasComment("Email de contato do Escritorio de Negócio");
            builder.Property(a => a.Telefone).HasColumnType("VARCHAR(15)").HasComment("Telefone do Escritório de Negócio ");
            builder.Property(a => a.Cnpj).HasColumnType("VARCHAR(18)").HasComment("Número do CNPJ do Escritório ");
            builder.Property(a => a.Cep).HasColumnType("VARCHAR(10)").HasComment("Código do Endereçamento Postal - CEP");
            builder.Property(a => a.Bairro).HasColumnType("VARCHAR(100)").HasComment("Bairro onde fica localizado o Endereço do Escritorio");
            builder.Property(a => a.Endereco).HasColumnType("VARCHAR(250)").HasComment("Endereço do Escritório");
            builder.Property(a => a.Numero).HasColumnType("CHAR(5)").HasComment("Número do Endereço");
            builder.Property(a => a.Complemento).HasColumnType("VARCHAR(100)").HasComment("Complemento do Endereço do Escritório");
            builder.Property(a => a.InscricaoMunicipal).HasColumnType("VARCHAR(50)").HasComment("Número da Inscrição Municipal do Escritório");
            builder.Property(a => a.CoCorretor).HasColumnType("VARCHAR(250)").HasComment("CoCorretor do Escritório");
            builder.Property(a => a.Sublicenciado).HasColumnType("VARCHAR(100)").HasComment("SubLicenciado do Escritório");
            builder.Property(a => a.Observacao).HasColumnType("TEXT").HasComment("Observações");
            builder.Property(a => a.Celular).HasColumnType("VARCHAR(15)").HasComment("Número do Telefone Celular do Escritório");
            builder.Property(a => a.DescricaoReceita).HasColumnType("VARCHAR(250)").HasComment("Descrição do nome na Receita Federal");
            builder.Property(a => a.DataCadastro).HasColumnType("TIMESTAMP").HasDefaultValueSql("NOW()").ValueGeneratedOnAdd().HasComment("Data de Cadastro do Escritório no Sistema");
            builder.Property(a => a.DataExclusao).HasColumnType("TIMESTAMP").HasComment("Data de Esclusão do Escritório do Sistema");
            builder.Property(a => a.MotivoStatus).HasColumnType("VARCHAR(250)").HasComment("Motivo da Exclusão do Escritorio do Sistema");
            builder.Property(a => a.Duplicado).HasConversion<int>().HasComment("Campo para saber se o registro está duplicado ou não");
            builder.Property(a => a.Apelido).HasColumnType("VARCHAR(150)").HasComment("Apelido para o Escritório");

            /*
            builder.HasOne(e => e.TipoPessoa)
                .WithMany(u => u.EscritoriosNegocio)
                .HasForeignKey(e => e.TipoPessoaId)
                .IsRequired();
            */
            builder.HasOne(e => e.Cidade)
                .WithMany(u => u.EscritoriosNegocio)
                .HasForeignKey(e => e.CidadeId)
                .IsRequired();

            builder.HasOne(e => e.TipoEmpresa)
                .WithMany(u => u.EscritoriosNegocio)
                .HasForeignKey(e => e.TipoEmpresaId)
                .IsRequired();

            /*
            builder.HasMany(a => a.Assessorias)
              .WithOne(e => e.EscritorioNegocio)
              .HasForeignKey(e => e.EscritorioNegocioId)
              .IsRequired(false);

            builder.HasMany(a => a.Corretores)
              .WithOne(e => e.EscritorioNegocio)
              .HasForeignKey(e => e.EscritorioNegocioId)
              .IsRequired(false);
            */
        }
    }
}
