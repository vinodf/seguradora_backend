namespace Seguro.Models.cadastro
{
    public class OrgaoRegulador
    {
        public int Id { get; set; }
        public required string Nome { get; set; }
        public int Codigoi4pro { get; set; }
        public bool Ativo { get; set; }
        public int LegislacaoId { get; set; }
        //public string LegislacaoNome { get; set; }
        //public Legislacao? Legislacao { get; }
    }
}
