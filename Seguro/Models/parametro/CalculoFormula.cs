using Seguro.Models.cadastro;

namespace Seguro.Models.parametro
{
    public class CalculoFormula
    {
        public int Id { get; set; }
        public required string Formula { get; set; }
        public required string Tipo { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataExclusao { get; set; }
        public bool Ativo { get; set; }

        public int CalculoVersaoId { get; set; }
        public CalculoVersao? CalculoVersao { get; }

        public int CoberturaId { get; set; }
        public Cobertura? Cobertura { get; }

        public int ModalidadeId { get; set; }
        public Modalidade? Modalidade { get; }

    }
}
