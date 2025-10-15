using Microsoft.AspNetCore.Components.Web;

namespace Seguro.Models.administrador
{
    public class Permissao
    {
        public int Id { get; set; }
        public required string Nome { get; set; }
        public bool Ativo { get; set; }

        public int ModuloId { get; set; }
        public Modulo? Modulo { get; }
            
        //public List<NivelAcesso> NiveisAcessos { get; } = [];
        public List<Perfil> Perfis { get; } = [];
        
    }
}
