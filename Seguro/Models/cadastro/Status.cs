using Seguro.Models.administrador;

namespace Seguro.Models.cadastro
{
    public class Status
    {
        public int Id { get; set; }
        public required string Nome { get; set; }
        public bool Ativo { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataExclusao { get; set; }

        public int ModuloId { get; set; }
        public Modulo?  Modulo { get; }

        public List<Perfil> Perfis { get; } = [];
        
    }
}
