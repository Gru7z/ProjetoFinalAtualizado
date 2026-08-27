using Desapeguei.Data;
using Desapeguei.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Desapeguei.Controllers
{
    // API usada pela página "Quero Vender" para o usuário cadastrar um produto,
    // e pela página inicial para listar os produtos já cadastrados.
    [ApiController]
    [Route("api/produtos")]
    public class ProdutosApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _ambiente;

        public ProdutosApiController(ApplicationDbContext context, IWebHostEnvironment ambiente)
        {
            _context = context;
            _ambiente = ambiente;
        }

        // GET /api/produtos
        // GET /api/produtos?categoria=Moveis
        [HttpGet]
        public async Task<ActionResult<List<Produto>>> GetAll([FromQuery] string? categoria)
        {
            var query = _context.Produtos.Where(p => p.Disponivel);

            if (!string.IsNullOrWhiteSpace(categoria))
                query = query.Where(p => p.Categoria.ToLower() == categoria.ToLower());

            var produtos = await query
                .OrderByDescending(p => p.DataCriacao)
                .ToListAsync();

            return Ok(produtos);
        }

        // GET /api/produtos/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Produto>> GetById(int id)
        {
            var produto = await _context.Produtos.FindAsync(id);
            if (produto == null)
                return NotFound(new { mensagem = $"Produto com Id '{id}' não foi encontrado." });

            return Ok(produto);
        }

        // POST /api/produtos
        // Recebe multipart/form-data: titulo, descricao, categoria, preco, imagem (arquivo, opcional)
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<Produto>> Create([FromForm] ProdutoInput input)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var produto = new Produto
            {
                Titulo = input.Titulo,
                Descricao = input.Descricao,
                Categoria = input.Categoria,
                Preco = input.Preco,
                CriadoPor = User.Identity?.Name,
                DataCriacao = DateTime.UtcNow,
                Disponivel = true
            };

            // Salva a imagem enviada (se houver) em wwwroot/img/produtos
            if (input.Imagem != null && input.Imagem.Length > 0)
            {
                var pastaDestino = Path.Combine(_ambiente.WebRootPath, "img", "produtos");
                Directory.CreateDirectory(pastaDestino);

                var extensao = Path.GetExtension(input.Imagem.FileName);
                var nomeArquivo = $"{Guid.NewGuid()}{extensao}";
                var caminhoCompleto = Path.Combine(pastaDestino, nomeArquivo);

                using (var stream = new FileStream(caminhoCompleto, FileMode.Create))
                {
                    await input.Imagem.CopyToAsync(stream);
                }

                produto.ImagemUrl = $"/img/produtos/{nomeArquivo}";
            }

            _context.Produtos.Add(produto);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = produto.Id }, produto);
        }

        // DELETE /api/produtos/{id}
        // Apenas o administrador pode apagar produtos por aqui.
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var produto = await _context.Produtos.FindAsync(id);
            if (produto == null)
                return NotFound(new { mensagem = $"Produto com Id '{id}' não foi encontrado." });

            _context.Produtos.Remove(produto);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }

    // Modelo de entrada do formulário (multipart/form-data) usado no POST /api/produtos
    public class ProdutoInput
    {
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public IFormFile? Imagem { get; set; }
    }
}
