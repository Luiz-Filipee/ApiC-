using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MinhaApi.Data;
using MinhaApi.Models;

namespace MinhaApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutosController : ControllerBase
    {
        private readonly EscolaContext _context;

        public ProdutosController(EscolaContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetProdutos()
        {
            var produtos = await _context.Produtos
                .Include(p => p.Aluno)
                .Select(p => new ProdutoResponseDto
                {
                    Id = p.Id,
                    Nome = p.Nome,
                    Preco = p.Preco,
                    AlunoId = p.AlunoId,
                    AlunoNome = p.Aluno.Nome
                })
                .ToListAsync();

            return Ok(produtos);
        }

        [HttpPost]
        public async Task<IActionResult> AddProduto([FromBody] ProdutoCreateDto dto)
        {
            var aluno = await _context.Alunos.FindAsync(dto.AlunoId);
            if (aluno == null)
            {
                return BadRequest($"Aluno com Id {dto.AlunoId} não encontrado.");
            }

            var produto = new Produto
            {
                Nome = dto.Nome,
                Preco = dto.Preco,
                AlunoId = dto.AlunoId
            };

            _context.Produtos.Add(produto);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProdutos), new { id = produto.Id }, produto);
        }
    }
}
