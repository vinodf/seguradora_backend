using Seguro.Models.cadastro;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;

namespace Seguro.Models.administrador
{
    public class Usuario
    {
        public int Id { get; set; }
        public required string Email { get; set; }
        public required string Nome { get; set; }
        public string? Apelido { get; set; }
        public required string Senha { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataExclusao { get; set; }
        public bool Ativo { get; set; }

        public required int PerfilId { get; set; }
        public Perfil? Perfil { get; }
        
        public required int EscritorioNegocioId { get; set; }
        public EscritorioNegocio? EscritorioNegocio { get; }


        //public List<EscritorioNegocio>? EscritoriosNegocio { get; } = [];


    }
}
