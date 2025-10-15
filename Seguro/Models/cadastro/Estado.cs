using Seguro.Models.administrador;
//using Seguro.Models.CadastroParam.desconto;
using System.Text.Json.Serialization;

namespace Seguro.Models.cadastro
{
    public class Estado
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Sigla { get; set; }

        [JsonIgnore]
        public List<Cidade>? Cidades { get; } = [];
        
        //[JsonIgnore]
        //public List<Franquia>? Franquias { get; } = [];

        //[JsonIgnore]
        //public ICollection<CensoCidade>? CensosCidade { get; } = new List<CensoCidade>();

    }
}
