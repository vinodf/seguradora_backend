using Seguro.Models.cadastro;

namespace Seguro.Models.administrador
{
    public class Modulo
    {
        public int Id { get; set; }
        public required string Nome { get; set; }
        public bool Ativo { get; set; }
        public string Grupo { get; set; }
        public string? Icone { get; set; }
        public string? URL { get; set; }
        public int? ModuloPaiId { get; set; }
        public Modulo? ModuloPai { get; }

        public List<Permissao>? Permissoes { get; } = [];
        public List<Modulo>? Modulos { get; } = [];

        public List<Status>? Status { get; } = [];
    }
}
