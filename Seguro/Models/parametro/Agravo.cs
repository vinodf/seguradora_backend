using Seguro.Models.administrador;

namespace Seguro.Models.parametro
{
    public class Agravo
    {
        public int Id { get; set; }
        public int Ano { get; set; }
        public decimal Aumento { get; set; }
        public decimal Percentual { get; set; }
        public string? Observacao { get; set; }
        public decimal Inflacao { get; set; }
        public decimal Ipca { get; set; }
        public bool Ativo { get; set; }
        public decimal AgravoItens { get; set; }
        public int QtdItensDe { get; set; }
        public int QtdItensAte { get; set; }
        public decimal AgravoItensDm { get; set; }
        public int QtdItensDeDm { get; set; }
        public int QtdItensAteDm { get; set; }
        public int AnttCol { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataExclusao { get; set; }
        public int CalculoVersaoId { get; set; }

        public CalculoVersao? CalculoVersao { get; }

    }
}
