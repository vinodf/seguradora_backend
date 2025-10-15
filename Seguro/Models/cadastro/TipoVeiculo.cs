namespace Seguro.Models.cadastro
{
    public class TipoVeiculo
    {
        public int Id { get; set; }
        public required string Nome { get; set; }
        public int? Codigoi4pro { get; set; }
        public string CodigoChar { get; set; }
        public Boolean Ativo { get; set; }
    }
}
