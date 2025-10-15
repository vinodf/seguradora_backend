using Microsoft.Extensions.Hosting;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;
using System.Text.Json.Serialization;

namespace Seguro.Models.cadastro
{
    public class Produto
    {
        public int Id { get; set; }
        public required string Nome { get; set; }
        public bool Ativo { get; set; }
        public int Ordem { get; set; }

    }
}
