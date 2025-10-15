using Microsoft.Extensions.Hosting;
using Seguro.Models.cadastro;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;
using System.Text.Json.Serialization;

namespace Seguro.Models.administrador
{
    public class Perfil
    {
        public int Id { get; set; }
        public required string Nome { get; set; }
        public bool Interno { get; set; }

        public bool Ativo { get; set; }

        public List<Permissao>? Permissoes{ get; } = [];
        //public ICollection<NivelAcesso>? NiveisAcessos { get; } = new List<NivelAcesso>();
        
        //[JsonIgnore]
        public List<Usuario>? Usuarios { get; } = [];
        //public ICollection<Usuario> Usuarios { get; } = new List<Usuario>();
        
        //[JsonIgnore]
        public List<Status> Status { get; } = [];

    }
}
