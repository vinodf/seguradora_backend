using Seguro.Models.administrador;

namespace Seguro.Models.parametro
{
    public class CalculoVersao
    {
        public int Id { get; set; }
        public required string Nome { get; set; }
        public required string Descricao { get; set; }
        public int QtdDiasAplicacao {  get; set; }
        public string? DescricaoInterna {  get; set; }
        public DateTime? DataConferido { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataExclusao { get; set; }
        public DateTime? DataAlteracao { get; set; }
        public bool Ativo { get; set; }

        public List<Agravo>? Agravos { get; } = [];

        public List<CalculoFormula>? CalculoFormulas { get; } = [];

    }
}
