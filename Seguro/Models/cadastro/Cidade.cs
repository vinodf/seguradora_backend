using System.Text.Json.Serialization;

namespace Seguro.Models.cadastro
{
    public class Cidade
    {
        public int Id { get; set; }
        public required string Nome { get; set; }
        
        public required int EstadoId { get; set; }
        public Estado? Estado { get; }

        [JsonIgnore]
        public ICollection<EscritorioNegocio> EscritoriosNegocio{ get; } = new List<EscritorioNegocio>();

        //public ICollection<CensoCidade> CensosCidade { get; } = new List<CensoCidade>();


    }
}
