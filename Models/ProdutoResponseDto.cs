public class ProdutoResponseDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int AlunoId { get; set; }
    public string AlunoNome { get; set; } = string.Empty;  
}
