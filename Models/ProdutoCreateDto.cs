namespace MinhaApi.Models
{
    public class ProdutoCreateDto
    {
        public string Nome { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public int AlunoId { get; set; }
    }
}
