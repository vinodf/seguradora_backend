using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Seguro.Migrations
{
    /// <inheritdoc />
    public partial class INICIO : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CalculoVersao",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nome = table.Column<string>(type: "VARCHAR(250)", nullable: false, comment: "Nome da Versão do Cálculo"),
                    Descricao = table.Column<string>(type: "VARCHAR(250)", nullable: false, comment: "Descrição da Versão do Cálculo"),
                    QtdDiasAplicacao = table.Column<int>(type: "INT", nullable: false, defaultValueSql: "0", comment: "Número de dias para que o cálculo entre em atividade. "),
                    DescricaoInterna = table.Column<string>(type: "VARCHAR(250)", nullable: true, comment: "Descrição da Interna da empresa para a Versão do Cálculo"),
                    DataConferido = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, comment: "Data de Conferido da Versão do Cálculo na base de Dados"),
                    DataCadastro = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()", comment: "Data de Cadastro da Versão do Cálculo na base de Dados"),
                    DataExclusao = table.Column<DateTime>(type: "TIMESTAMP", nullable: true, comment: "Data de Exclusão Lógica da Versão do Cálculo"),
                    DataAlteracao = table.Column<DateTime>(type: "TIMESTAMP", nullable: true, comment: "Data de Aletração da Versão do Cálculo"),
                    Ativo = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "1", comment: "Status do Registro do Item. Se estiver sido excluído estará como Registro como false(0)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CalculoVersao", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cobertura",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nome = table.Column<string>(type: "VARCHAR(250)", nullable: false, comment: "Nome da Cobertura"),
                    Servico = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "0", comment: "Status para saber se é ou não Serviço."),
                    Visualiza = table.Column<string>(type: "VARCHAR(250)", nullable: true, comment: "Quem visualiza a cobertura"),
                    Ordem = table.Column<int>(type: "INT", nullable: false, comment: "Ordem da Cobertura"),
                    Ativo = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "1", comment: "Status do Registro do Item. Se estiver sido excluído estará como Registro como false(0)"),
                    DataCadastro = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()", comment: "Data de Cadastro da Cobertura na base de Dados"),
                    DataExclusao = table.Column<DateTime>(type: "TIMESTAMP", nullable: true, comment: "Data de Exclusão Lógica da Cobertura")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cobertura", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Estado",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nome = table.Column<string>(type: "VARCHAR(250)", nullable: false, comment: "Nome do Estado "),
                    Sigla = table.Column<string>(type: "CHAR(2)", nullable: false, comment: "Sigla do Estado")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estado", x => x.Id);
                },
                comment: "Tabela de Cadastro de Estado");

            migrationBuilder.CreateTable(
                name: "Modulo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nome = table.Column<string>(type: "VARCHAR(80)", nullable: false, comment: "Nome do módulo"),
                    Ativo = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "1", comment: "Status do Registro Ativo do Módulo"),
                    Grupo = table.Column<string>(type: "VARCHAR(80)", nullable: false, comment: "Grupo ao qual o módulo pertence"),
                    Icone = table.Column<string>(type: "VARCHAR(80)", nullable: true, comment: "ìcone para representação do módulo"),
                    URL = table.Column<string>(type: "VARCHAR(80)", nullable: true, comment: "URL do módulo"),
                    ModuloPaiId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Modulo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Modulo_Modulo_ModuloPaiId",
                        column: x => x.ModuloPaiId,
                        principalTable: "Modulo",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "OrgaoRegulador",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nome = table.Column<string>(type: "VARCHAR(250)", nullable: false, comment: "Nome do Órgão Regulador "),
                    Codigoi4pro = table.Column<int>(type: "INT", nullable: false, comment: "Código CodigoI4Pro"),
                    Ativo = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "1", comment: "Status do Registro do Órgão Regulador. Se estiver sido excluído estará como Registro como false(0)"),
                    LegislacaoId = table.Column<int>(type: "INT", nullable: false, comment: "ID do registro da Legislação")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrgaoRegulador", x => x.Id);
                },
                comment: "Tabela de Cadastro de Órgão Regulador");

            migrationBuilder.CreateTable(
                name: "Perfil",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nome = table.Column<string>(type: "VARCHAR(50)", nullable: false, comment: "Nome do Perfil"),
                    Interno = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "1", comment: "Se o Perfil é Interno da empresa"),
                    Ativo = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "1", comment: "Status do registro Ativo ")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Perfil", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Produto",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nome = table.Column<string>(type: "VARCHAR(250)", nullable: false, comment: "Nome do Produto "),
                    Ativo = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "1", comment: "Status do Registro do Produto. Se estiver sido excluído estará como Registro como false(0)"),
                    Ordem = table.Column<int>(type: "INT", nullable: false, comment: "Ordem do Produto")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Produto", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoEmpresa",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nome = table.Column<string>(type: "VARCHAR(250)", nullable: false, comment: "Nome do Tipo de Empresa "),
                    Ativo = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "1", comment: "Status do Registro da Tipo Empresa. Se estiver sido excluído estará como Registro como false(0)"),
                    DataCadastro = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()", comment: "Data de Cadastro do Tipo Empresa na base de Dados"),
                    DataExclusao = table.Column<DateTime>(type: "TIMESTAMP", nullable: true, comment: "Data de Exclusão Lógica do Tipo Empresa")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoEmpresa", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoVeiculo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nome = table.Column<string>(type: "VARCHAR(250)", nullable: false, comment: "Nome do Tipo de Veículo "),
                    Codigoi4pro = table.Column<int>(type: "INT", nullable: true, comment: "Código I4 pro"),
                    CodigoChar = table.Column<string>(type: "CHAR(5)", nullable: false, comment: "Código Char"),
                    Ativo = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "1", comment: "Status do Registro do Tipo de Veículos. Se estiver sido excluído estará como Registro como false(0)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoVeiculo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Agravo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Ano = table.Column<int>(type: "INT", nullable: false, comment: "Ano de referência das Taxas"),
                    Aumento = table.Column<decimal>(type: "numeric(11,6)", nullable: false, comment: "Percentual de Aumento ANTT"),
                    Percentual = table.Column<decimal>(type: "numeric(11,6)", nullable: false, comment: "Percentual de Agravo. "),
                    Observacao = table.Column<string>(type: "VARCHAR(250)", nullable: true, comment: "Observação do Agravo"),
                    Inflacao = table.Column<decimal>(type: "numeric(11,6)", nullable: false, comment: "Percentual da Inflação"),
                    Ipca = table.Column<decimal>(type: "numeric(11,6)", nullable: false, comment: "Percentual de IPCA"),
                    Ativo = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "1", comment: "Status do Registro do Item. Se estiver sido excluído estará como Registro como false(0)"),
                    AgravoItens = table.Column<decimal>(type: "numeric(11,6)", nullable: false, comment: "Percentual do Agravo de Itens"),
                    QtdItensDe = table.Column<int>(type: "INT", nullable: false, comment: "Quantide inicial de Itens"),
                    QtdItensAte = table.Column<int>(type: "INT", nullable: false, comment: "Quantide final de Itens"),
                    AgravoItensDm = table.Column<decimal>(type: "numeric(11,6)", nullable: false, comment: "Percentual do Agravo de Itens DM"),
                    QtdItensDeDm = table.Column<int>(type: "INT", nullable: false, comment: "Quantide inicial de Itens DM"),
                    QtdItensAteDm = table.Column<int>(type: "INT", nullable: false, comment: "Quantide final de Itens DM"),
                    AnttCol = table.Column<int>(type: "INT", nullable: false, comment: "ANTT Col (???????)"),
                    DataCadastro = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()", comment: "Data de Cadastro do Item na base de Dados"),
                    DataExclusao = table.Column<DateTime>(type: "TIMESTAMP", nullable: true, comment: "Data de Exclusão Lógica do Item"),
                    CalculoVersaoId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Agravo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Agravo_CalculoVersao_CalculoVersaoId",
                        column: x => x.CalculoVersaoId,
                        principalTable: "CalculoVersao",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CalculoFormula",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Formula = table.Column<string>(type: "TEXT", nullable: false, comment: "Fórmula do Calculo para a situação(Tipo, Versao, Cobertura e Modalidade)"),
                    Tipo = table.Column<string>(type: "VARCHAR(100)", nullable: false, comment: "Tipo :  EX: 1 = cotador, 2 = premio cheio endosso, 3 = pro rata endosso, 4 = cancelamento apolice e endosso e exclusao de item (endosso), 5 = premio cheio faturamento, 6 = pro rata faturamento, 7 = cancelamento apolice e endosso"),
                    DataCadastro = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()", comment: "Data de Cadastro da Versão do Cálculo na base de Dados"),
                    DataExclusao = table.Column<DateTime>(type: "TIMESTAMP", nullable: true, comment: "Data de Exclusão Lógica da Versão do Cálculo"),
                    Ativo = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "1", comment: "Status do Registro do Item. Se estiver sido excluído estará como Registro como false(0)"),
                    CalculoVersaoId = table.Column<int>(type: "integer", nullable: false),
                    CoberturaId = table.Column<int>(type: "integer", nullable: false),
                    ModalidadeId = table.Column<int>(type: "INT", nullable: false, comment: "Modalidade na Formula do Cálculo")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CalculoFormula", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CalculoFormula_CalculoVersao_CalculoVersaoId",
                        column: x => x.CalculoVersaoId,
                        principalTable: "CalculoVersao",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CalculoFormula_Cobertura_CoberturaId",
                        column: x => x.CoberturaId,
                        principalTable: "Cobertura",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Cidade",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nome = table.Column<string>(type: "VARCHAR(250)", nullable: false, comment: "Nome da Cidade "),
                    EstadoId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cidade", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cidade_Estado_EstadoId",
                        column: x => x.EstadoId,
                        principalTable: "Estado",
                        principalColumn: "Id");
                },
                comment: "Tabela de Cadastro de Cidade");

            migrationBuilder.CreateTable(
                name: "Permissao",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nome = table.Column<string>(type: "VARCHAR(80)", nullable: false, comment: "Nome da Permissão"),
                    Ativo = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "1", comment: "Status de registro de Permissão Ativo"),
                    ModuloId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissao", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Permissao_Modulo_ModuloId",
                        column: x => x.ModuloId,
                        principalTable: "Modulo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Status",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nome = table.Column<string>(type: "VARCHAR(250)", nullable: false, comment: "Nome do Status"),
                    Ativo = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "1", comment: "Status do Registro do Item. Se estiver sido excluído estará como Registro como false(0)"),
                    DataCadastro = table.Column<DateTime>(type: "TIMESTAMP", nullable: false, defaultValueSql: "NOW()", comment: "Data de Cadastro do item na base de Dados"),
                    DataExclusao = table.Column<DateTime>(type: "TIMESTAMP", nullable: true, comment: "Data de Exclusão Lógica do Item"),
                    ModuloId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Status", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Status_Modulo_ModuloId",
                        column: x => x.ModuloId,
                        principalTable: "Modulo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EscritorioNegocio",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nome = table.Column<string>(type: "VARCHAR(250)", nullable: false, comment: "Nome do Corretor "),
                    Susep = table.Column<string>(type: "VARCHAR(50)", nullable: true, comment: "Código SUSEP "),
                    SusepAntigo = table.Column<string>(type: "VARCHAR(50)", nullable: true, comment: "Código SUSEP ANTIGO "),
                    Ativo = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "1", comment: "Status de rtegistro Ativo doEscritorio de Negocio "),
                    Email = table.Column<string>(type: "VARCHAR(250)", nullable: true, comment: "Email de contato do Escritorio de Negócio"),
                    Telefone = table.Column<string>(type: "VARCHAR(15)", nullable: true, comment: "Telefone do Escritório de Negócio "),
                    Cnpj = table.Column<string>(type: "VARCHAR(18)", nullable: true, comment: "Número do CNPJ do Escritório "),
                    Cep = table.Column<string>(type: "VARCHAR(10)", nullable: true, comment: "Código do Endereçamento Postal - CEP"),
                    Bairro = table.Column<string>(type: "VARCHAR(100)", nullable: true, comment: "Bairro onde fica localizado o Endereço do Escritorio"),
                    Endereco = table.Column<string>(type: "VARCHAR(250)", nullable: true, comment: "Endereço do Escritório"),
                    Numero = table.Column<string>(type: "CHAR(5)", nullable: true, comment: "Número do Endereço"),
                    DataCadastro = table.Column<DateTime>(type: "TIMESTAMP", nullable: false, defaultValueSql: "NOW()", comment: "Data de Cadastro do Escritório no Sistema"),
                    InscricaoMunicipal = table.Column<string>(type: "VARCHAR(50)", nullable: true, comment: "Número da Inscrição Municipal do Escritório"),
                    CoCorretor = table.Column<string>(type: "VARCHAR(250)", nullable: true, comment: "CoCorretor do Escritório"),
                    Sublicenciado = table.Column<string>(type: "VARCHAR(100)", nullable: true, comment: "SubLicenciado do Escritório"),
                    Observacao = table.Column<string>(type: "TEXT", nullable: true, comment: "Observações"),
                    Complemento = table.Column<string>(type: "VARCHAR(100)", nullable: true, comment: "Complemento do Endereço do Escritório"),
                    Celular = table.Column<string>(type: "VARCHAR(15)", nullable: true, comment: "Número do Telefone Celular do Escritório"),
                    DescricaoReceita = table.Column<string>(type: "VARCHAR(250)", nullable: true, comment: "Descrição do nome na Receita Federal"),
                    DataExclusao = table.Column<DateTime>(type: "TIMESTAMP", nullable: true, comment: "Data de Esclusão do Escritório do Sistema"),
                    MotivoStatus = table.Column<string>(type: "VARCHAR(250)", nullable: true, comment: "Motivo da Exclusão do Escritorio do Sistema"),
                    Duplicado = table.Column<int>(type: "integer", nullable: true, comment: "Campo para saber se o registro está duplicado ou não"),
                    Apelido = table.Column<string>(type: "VARCHAR(150)", nullable: true, comment: "Apelido para o Escritório"),
                    TipoEmpresaId = table.Column<int>(type: "integer", nullable: true),
                    CidadeId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EscritorioNegocio", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EscritorioNegocio_Cidade_CidadeId",
                        column: x => x.CidadeId,
                        principalTable: "Cidade",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EscritorioNegocio_TipoEmpresa_TipoEmpresaId",
                        column: x => x.TipoEmpresaId,
                        principalTable: "TipoEmpresa",
                        principalColumn: "Id");
                },
                comment: "Tabela de Cadastro de Escritorio de Negócio");

            migrationBuilder.CreateTable(
                name: "PerfilPermissao",
                columns: table => new
                {
                    PerfisId = table.Column<int>(type: "integer", nullable: false),
                    PermissoesId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PerfilPermissao", x => new { x.PerfisId, x.PermissoesId });
                    table.ForeignKey(
                        name: "FK_PerfilPermissao_Perfil_PerfisId",
                        column: x => x.PerfisId,
                        principalTable: "Perfil",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PerfilPermissao_Permissao_PermissoesId",
                        column: x => x.PermissoesId,
                        principalTable: "Permissao",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StatusPerfil",
                columns: table => new
                {
                    PerfisId = table.Column<int>(type: "integer", nullable: false),
                    StatusId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StatusPerfil", x => new { x.PerfisId, x.StatusId });
                    table.ForeignKey(
                        name: "FK_StatusPerfil_Perfil_PerfisId",
                        column: x => x.PerfisId,
                        principalTable: "Perfil",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StatusPerfil_Status_StatusId",
                        column: x => x.StatusId,
                        principalTable: "Status",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Usuario",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Email = table.Column<string>(type: "VARCHAR(200)", nullable: false, comment: "E-mail do usuário que será usado para fazer login no sistema"),
                    Nome = table.Column<string>(type: "VARCHAR(100)", nullable: false, comment: "Nome do Usuário cadastrado "),
                    Apelido = table.Column<string>(type: "VARCHAR(50)", nullable: true, comment: "Apelido o qual o usuário gostaria de ser chamado"),
                    Senha = table.Column<string>(type: "VARCHAR(500)", nullable: false, comment: "Senha encriptografada do usuário"),
                    DataCadastro = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()", comment: "Data de Cadastro do Usuário na base de Dados"),
                    DataExclusao = table.Column<DateTime>(type: "TIMESTAMP", nullable: true, comment: "Data de Exclusão Lógica do Usuário"),
                    Ativo = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "1", comment: "Status do Registro do Usuário. Se estiver sido excluído estarácomo Registro como false(0)"),
                    PerfilId = table.Column<int>(type: "integer", nullable: false),
                    EscritorioNegocioId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuario", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Usuario_EscritorioNegocio_EscritorioNegocioId",
                        column: x => x.EscritorioNegocioId,
                        principalTable: "EscritorioNegocio",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Usuario_Perfil_PerfilId",
                        column: x => x.PerfilId,
                        principalTable: "Perfil",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Agravo_CalculoVersaoId",
                table: "Agravo",
                column: "CalculoVersaoId");

            migrationBuilder.CreateIndex(
                name: "IX_CalculoFormula_CalculoVersaoId",
                table: "CalculoFormula",
                column: "CalculoVersaoId");

            migrationBuilder.CreateIndex(
                name: "IX_CalculoFormula_CoberturaId",
                table: "CalculoFormula",
                column: "CoberturaId");

            migrationBuilder.CreateIndex(
                name: "IX_Cidade_EstadoId",
                table: "Cidade",
                column: "EstadoId");

            migrationBuilder.CreateIndex(
                name: "IX_EscritorioNegocio_CidadeId",
                table: "EscritorioNegocio",
                column: "CidadeId");

            migrationBuilder.CreateIndex(
                name: "IX_EscritorioNegocio_TipoEmpresaId",
                table: "EscritorioNegocio",
                column: "TipoEmpresaId");

            migrationBuilder.CreateIndex(
                name: "IX_Modulo_ModuloPaiId",
                table: "Modulo",
                column: "ModuloPaiId");

            migrationBuilder.CreateIndex(
                name: "IX_PerfilPermissao_PermissoesId",
                table: "PerfilPermissao",
                column: "PermissoesId");

            migrationBuilder.CreateIndex(
                name: "IX_Permissao_ModuloId",
                table: "Permissao",
                column: "ModuloId");

            migrationBuilder.CreateIndex(
                name: "IX_Status_ModuloId",
                table: "Status",
                column: "ModuloId");

            migrationBuilder.CreateIndex(
                name: "IX_StatusPerfil_StatusId",
                table: "StatusPerfil",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_EscritorioNegocioId",
                table: "Usuario",
                column: "EscritorioNegocioId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_PerfilId",
                table: "Usuario",
                column: "PerfilId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Agravo");

            migrationBuilder.DropTable(
                name: "CalculoFormula");

            migrationBuilder.DropTable(
                name: "OrgaoRegulador");

            migrationBuilder.DropTable(
                name: "PerfilPermissao");

            migrationBuilder.DropTable(
                name: "Produto");

            migrationBuilder.DropTable(
                name: "StatusPerfil");

            migrationBuilder.DropTable(
                name: "TipoVeiculo");

            migrationBuilder.DropTable(
                name: "Usuario");

            migrationBuilder.DropTable(
                name: "CalculoVersao");

            migrationBuilder.DropTable(
                name: "Cobertura");

            migrationBuilder.DropTable(
                name: "Permissao");

            migrationBuilder.DropTable(
                name: "Status");

            migrationBuilder.DropTable(
                name: "EscritorioNegocio");

            migrationBuilder.DropTable(
                name: "Perfil");

            migrationBuilder.DropTable(
                name: "Modulo");

            migrationBuilder.DropTable(
                name: "Cidade");

            migrationBuilder.DropTable(
                name: "TipoEmpresa");

            migrationBuilder.DropTable(
                name: "Estado");
        }
    }
}
