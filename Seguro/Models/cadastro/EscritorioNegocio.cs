using Seguro.Models.administrador;
//using Seguro.Models.cadastroAux;

namespace Seguro.Models.cadastro
{
    public class EscritorioNegocio
    {
        public int Id { get; set; }
        public string? Nome { get; set; }
        public string? Susep { get; set; }
        public string? SusepAntigo { get; set; }
        public bool Ativo { get; set; }
        public string? Email { get; set; }        
        public string? Telefone { get; set; }
        public string? Cnpj { get; set; }
        public string? Cep { get; set; }        
        public string? Bairro { get; set; }
        public string? Endereco { get; set; }
        public string? Numero { get; set; }
        public DateTime DataCadastro { get; set; }
        public string? InscricaoMunicipal { get; set; }
        public string? CoCorretor { get; set; }
        public string? Sublicenciado { get; set; }
        public string? Observacao { get; set; }
        public string? Complemento { get; set; }
        public string? Celular { get; set; }
        public string? DescricaoReceita { get; set; }
        public DateTime? DataExclusao { get; set; }
        public string? MotivoStatus { get; set; }
        public short? Duplicado { get; set; }
        public string? Apelido { get; set; }
        public int? TipoEmpresaId { get; set; }
        public TipoEmpresa? TipoEmpresa { get; }

        public int? CidadeId { get; set; }
        public Cidade? Cidade { get;  }
        

        public List<Usuario>? Usuarios { get; } = [];

    }
}
