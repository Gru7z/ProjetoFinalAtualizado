using Desapeguei.Models;
using Desapeguei.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Desapeguei.Controllers
{
    [ApiController]
    [Route("api/produtos")]
    public class ProdutosApiController : ControllerBase
    {
        private readonly ProdutoService _service;

        public ProdutosApiController(ProdutoService service)
        {
            _service = service;
        }

        // GET /api/produtos
        // GET /api/produtos?categoria=Moveis
        [HttpGet]
        public async Task<ActionResult<List<Produto>>> GetAll(
            [FromQuery] string? categoria)
        {
            var produtos = await _service.GetAllAsync(categoria);

            return Ok(produtos);
        }

        // GET /api/produtos/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Produto>> GetById(int id)
        {
            var produto = await _service.GetByIdAsync(id);

            if (produto == null)
            {
                return NotFound(new
                {
                    mensagem =
                        $"Produto com Id '{id}' não foi encontrado."
                });
            }

            return Ok(produto);
        }

        // POST /api/produtos
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<Produto>> Create(
            [FromForm] ProdutoInput input)
        {
            try
            {
                var usuario = User.Identity?.Name;

                var produto = await _service.CreateAsync(
                    input,
                    usuario);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = produto.Id },
                    produto);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    mensagem = ex.Message
                });
            }
        }

        // PUT /api/produtos/{id}
        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<Produto>> Update(
            int id,
            [FromForm] ProdutoInput input)
        {
            try
            {
                var produto = await _service.UpdateAsync(
                    id,
                    input);

                if (produto == null)
                {
                    return NotFound(new
                    {
                        mensagem =
                            $"Produto com Id '{id}' não foi encontrado."
                    });
                }

                return Ok(produto);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    mensagem = ex.Message
                });
            }
        }

        // DELETE /api/produtos/{id}
        // Apenas o administrador pode apagar produtos.
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var removido = await _service.DeleteAsync(id);

            if (!removido)
            {
                return NotFound(new
                {
                    mensagem =
                        $"Produto com Id '{id}' não foi encontrado."
                });
            }

            return NoContent();
        }
    }

    public class ProdutoInput
    {
        public string Titulo { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public string Categoria { get; set; } = string.Empty;

        public decimal Preco { get; set; }

        public IFormFile? Imagem { get; set; }
    }
}
