namespace Seguro.Models.parametro
{
    public class Cobertura
    {
        public int Id { get; set; }
        public required string Nome { get; set; }
        public bool Servico { get; set; }
        public string? Visualiza { get; set; }
        public int Ordem { get; set; }
        public bool Ativo { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataExclusao { get; set; }

        public List<CalculoFormula>? CalculoFormulas { get; } = [];
    }
}
