using Seguro.Models.administrador;

namespace Seguro.Models.cadastro
{
    public class Legislacao
    {
        public string Id { get; set; }
        public required string Nome { get; set; }
        public bool Ativo { get; set; }
        public string RamoId { get; set; }
        public Ramo? Ramo { get; }

        public List<OrgaoRegulador>? OrgaosReguladores { get; } = [];
    }
}
