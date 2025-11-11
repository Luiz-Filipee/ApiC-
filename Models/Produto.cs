using System.Text.Json.Serialization;

namespace MinhaApi.Models

{
    public class Produto 
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public int AlunoId { get; set; }  // FK
        [JsonIgnore]
        public Aluno Aluno { get; set; } = null!;
    }
}