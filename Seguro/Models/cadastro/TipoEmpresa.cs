using Seguro.Models.administrador;

namespace Seguro.Models.cadastro
{
    public class TipoEmpresa
    {
        public int Id { get; set; }
        public required string Nome { get; set; }
        public bool Ativo { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataExclusao { get; set; }

        public List<EscritorioNegocio>? EscritoriosNegocio { get; } = [];

    }
}
